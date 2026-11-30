#define UNICODE
#define _UNICODE

#include <windows.h>
#include <commdlg.h>
#include <archive.h>
#include <archive_entry.h>

#include <algorithm>
#include <array>
#include <cstdint>
#include <string>

namespace {

constexpr int ID_OPEN_BUTTON = 1001;
constexpr int ID_KML_TEXT = 1002;
constexpr std::uint64_t MAX_KML_SIZE = 256ULL * 1024ULL * 1024ULL;

HWND g_textBox = nullptr;

std::wstring Utf8ToWide(const std::string& text) {
    if (text.empty()) return {};

    int count = MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS,
                                    text.data(), static_cast<int>(text.size()),
                                    nullptr, 0);
    UINT codePage = CP_UTF8;
    DWORD flags = MB_ERR_INVALID_CHARS;
    if (count == 0) {
        codePage = CP_ACP;
        flags = 0;
        count = MultiByteToWideChar(codePage, flags, text.data(),
                                    static_cast<int>(text.size()), nullptr, 0);
    }
    if (count <= 0) return L"Could not decode the KML text.";

    std::wstring result(static_cast<std::size_t>(count), L'\0');
    MultiByteToWideChar(codePage, flags, text.data(),
                        static_cast<int>(text.size()), result.data(), count);
    return result;
}

bool HasKmlExtension(const char* name) {
    if (!name) return false;
    std::string lower(name);
    std::transform(lower.begin(), lower.end(), lower.begin(), [](unsigned char c) {
        return static_cast<char>(c >= 'A' && c <= 'Z' ? c - 'A' + 'a' : c);
    });
    return lower.size() >= 4 && lower.compare(lower.size() - 4, 4, ".kml") == 0;
}

bool ReadFirstKml(const std::wstring& kmzPath, std::wstring& kmlText,
                  std::wstring& error) {
    archive* reader = archive_read_new();
    if (!reader) {
        error = L"Could not create the KMZ reader.";
        return false;
    }

    archive_read_support_format_zip(reader);
    if (archive_read_open_filename_w(reader, kmzPath.c_str(), 10240) != ARCHIVE_OK) {
        const char* message = archive_error_string(reader);
        error = L"Could not open the KMZ file.";
        if (message) error += L"\n\n" + Utf8ToWide(message);
        archive_read_free(reader);
        return false;
    }

    bool foundKml = false;
    archive_entry* entry = nullptr;
    int status = ARCHIVE_OK;
    std::string bytes;
    std::array<char, 16384> buffer{};

    while ((status = archive_read_next_header(reader, &entry)) == ARCHIVE_OK) {
        const char* entryName = archive_entry_pathname_utf8(entry);
        if (!entryName) entryName = archive_entry_pathname(entry);

        if (archive_entry_filetype(entry) == AE_IFREG && HasKmlExtension(entryName)) {
            const la_int64_t declaredSize = archive_entry_size(entry);
            if (declaredSize > static_cast<la_int64_t>(MAX_KML_SIZE)) {
                error = L"The KML file is larger than the 256 MB limit.";
                break;
            }

            foundKml = true;
            for (;;) {
                const la_ssize_t count = archive_read_data(reader, buffer.data(), buffer.size());
                if (count == 0) break;
                if (count < 0) {
                    const char* message = archive_error_string(reader);
                    error = L"Could not read the KML file from the KMZ archive.";
                    if (message) error += L"\n\n" + Utf8ToWide(message);
                    break;
                }
                if (bytes.size() + static_cast<std::size_t>(count) > MAX_KML_SIZE) {
                    error = L"The KML file is larger than the 256 MB limit.";
                    break;
                }
                bytes.append(buffer.data(), static_cast<std::size_t>(count));
            }
            break;
        }

        status = archive_read_data_skip(reader);
        if (status != ARCHIVE_OK) break;
    }

    if (!foundKml && error.empty()) {
        if (status != ARCHIVE_EOF) {
            const char* message = archive_error_string(reader);
            error = L"Could not read the KMZ archive.";
            if (message) error += L"\n\n" + Utf8ToWide(message);
        } else {
            error = L"This KMZ archive does not contain a KML file.";
        }
    }

    archive_read_free(reader);
    if (!error.empty()) return false;

    // Handle UTF-16 KML documents as well as the usual UTF-8 documents.
    if (bytes.size() >= 2 && static_cast<unsigned char>(bytes[0]) == 0xFF &&
        static_cast<unsigned char>(bytes[1]) == 0xFE) {
        const std::size_t chars = (bytes.size() - 2) / 2;
        kmlText.resize(chars);
        for (std::size_t i = 0; i < chars; ++i) {
            kmlText[i] = static_cast<wchar_t>(
                static_cast<unsigned char>(bytes[2 + i * 2]) |
                (static_cast<unsigned char>(bytes[3 + i * 2]) << 8));
        }
    } else if (bytes.size() >= 2 && static_cast<unsigned char>(bytes[0]) == 0xFE &&
               static_cast<unsigned char>(bytes[1]) == 0xFF) {
        const std::size_t chars = (bytes.size() - 2) / 2;
        kmlText.resize(chars);
        for (std::size_t i = 0; i < chars; ++i) {
            kmlText[i] = static_cast<wchar_t>(
                (static_cast<unsigned char>(bytes[2 + i * 2]) << 8) |
                static_cast<unsigned char>(bytes[3 + i * 2]));
        }
    } else {
        if (bytes.size() >= 3 && static_cast<unsigned char>(bytes[0]) == 0xEF &&
            static_cast<unsigned char>(bytes[1]) == 0xBB &&
            static_cast<unsigned char>(bytes[2]) == 0xBF) {
            bytes.erase(0, 3);
        }
        kmlText = Utf8ToWide(bytes);
    }
    return true;
}

void OpenKmz(HWND owner) {
    wchar_t path[MAX_PATH] = {};
    OPENFILENAMEW dialog{};
    dialog.lStructSize = sizeof(dialog);
    dialog.hwndOwner = owner;
    dialog.lpstrFilter = L"KMZ files (*.kmz)\0*.kmz\0All files (*.*)\0*.*\0\0";
    dialog.lpstrFile = path;
    dialog.nMaxFile = MAX_PATH;
    dialog.lpstrTitle = L"Open a KMZ file";
    dialog.Flags = OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST | OFN_EXPLORER;

    if (!GetOpenFileNameW(&dialog)) return;

    std::wstring kmlText;
    std::wstring error;
    if (!ReadFirstKml(path, kmlText, error)) {
        MessageBoxW(owner, error.c_str(), L"KMZ Opener", MB_OK | MB_ICONERROR);
        return;
    }

    SetWindowTextW(g_textBox, kmlText.c_str());
    std::wstring title = L"KMZ Opener - ";
    title += path;
    SetWindowTextW(owner, title.c_str());
}

void ResizeControls(HWND window) {
    RECT client{};
    GetClientRect(window, &client);
    const int margin = 12;
    const int buttonHeight = 30;
    MoveWindow(g_textBox, margin, margin + buttonHeight + 8,
               client.right - margin * 2,
               client.bottom - (margin * 2 + buttonHeight + 8), TRUE);
}

LRESULT CALLBACK WindowProc(HWND window, UINT message, WPARAM wParam, LPARAM lParam) {
    switch (message) {
    case WM_CREATE:
        CreateWindowExW(0, L"BUTTON", L"Open KMZ...",
                        WS_CHILD | WS_VISIBLE | WS_TABSTOP | BS_PUSHBUTTON,
                        12, 12, 120, 30, window,
                        reinterpret_cast<HMENU>(ID_OPEN_BUTTON),
                        GetModuleHandleW(nullptr), nullptr);
        g_textBox = CreateWindowExW(WS_EX_CLIENTEDGE, L"EDIT",
                                    L"Choose a KMZ file to display its embedded KML.",
                                    WS_CHILD | WS_VISIBLE | WS_VSCROLL | WS_HSCROLL |
                                    ES_MULTILINE | ES_AUTOVSCROLL | ES_AUTOHSCROLL |
                                    ES_READONLY,
                                    12, 50, 600, 400, window,
                                    reinterpret_cast<HMENU>(ID_KML_TEXT),
                                    GetModuleHandleW(nullptr), nullptr);
        SendMessageW(g_textBox, EM_SETLIMITTEXT, 0x7ffffffe, 0);
        return 0;

    case WM_SIZE:
        ResizeControls(window);
        return 0;

    case WM_COMMAND:
        if (LOWORD(wParam) == ID_OPEN_BUTTON) {
            OpenKmz(window);
            return 0;
        }
        break;

    case WM_DESTROY:
        PostQuitMessage(0);
        return 0;
    }
    return DefWindowProcW(window, message, wParam, lParam);
}

} // namespace

int WINAPI wWinMain(HINSTANCE instance, HINSTANCE, PWSTR, int showCommand) {
    const wchar_t CLASS_NAME[] = L"KmzOpenerWindow";
    WNDCLASSEXW windowClass{};
    windowClass.cbSize = sizeof(windowClass);
    windowClass.lpfnWndProc = WindowProc;
    windowClass.hInstance = instance;
    windowClass.hCursor = LoadCursorW(nullptr, IDC_ARROW);
    windowClass.hbrBackground = reinterpret_cast<HBRUSH>(COLOR_WINDOW + 1);
    windowClass.lpszClassName = CLASS_NAME;

    if (!RegisterClassExW(&windowClass)) return 1;

    HWND window = CreateWindowExW(0, CLASS_NAME, L"KMZ Opener",
                                  WS_OVERLAPPEDWINDOW,
                                  CW_USEDEFAULT, CW_USEDEFAULT, 900, 650,
                                  nullptr, nullptr, instance, nullptr);
    if (!window) return 1;

    ShowWindow(window, showCommand);
    UpdateWindow(window);

    MSG message{};
    while (GetMessageW(&message, nullptr, 0, 0) > 0) {
        TranslateMessage(&message);
        DispatchMessageW(&message);
    }
    return static_cast<int>(message.wParam);
}

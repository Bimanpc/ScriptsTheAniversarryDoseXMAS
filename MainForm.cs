using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using PdfSharp.Pdf.IO;
using UglyToad.PdfPig;
using PdfDocumentOpenMode = PdfSharp.Pdf.PdfDocumentOpenMode;

namespace PdfMetadataEditor;

internal sealed class MainForm : Form
{
    private readonly HttpClient _httpClient = new();
    private readonly TextBox _filePath = new();
    private readonly TextBox _title = new();
    private readonly TextBox _author = new();
    private readonly TextBox _subject = new();
    private readonly TextBox _keywords = new();
    private readonly TextBox _creator = new();
    private readonly TextBox _documentText = new();
    private readonly TextBox _endpoint = new();
    private readonly TextBox _model = new();
    private readonly TextBox _apiKey = new();
    private readonly Button _suggestButton = new();
    private readonly Button _saveButton = new();
    private string? _openedPath;

    public MainForm()
    {
        Text = "PDF Metadata Editor with AI";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 680);
        Size = new Size(900, 820);

        BuildInterface();
        _endpoint.Text = "https://api.openai.com/v1/chat/completions";
        _model.Text = "gpt-4o-mini";
        _apiKey.Text = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? string.Empty;
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(10)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 204));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 154));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var fileRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
        fileRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var openButton = new Button { Text = "Open PDF…", Dock = DockStyle.Fill, Margin = new Padding(0, 3, 8, 3) };
        openButton.Click += (_, _) => OpenPdf();
        _filePath.ReadOnly = true;
        _filePath.Dock = DockStyle.Fill;
        _filePath.Margin = new Padding(0, 6, 0, 4);
        fileRow.Controls.Add(openButton, 0, 0);
        fileRow.Controls.Add(_filePath, 1, 0);
        root.Controls.Add(fileRow, 0, 0);

        root.Controls.Add(BuildMetadataGroup(), 0, 1);
        root.Controls.Add(BuildAiGroup(), 0, 2);

        var previewGroup = new GroupBox { Text = "Extracted PDF text (used as AI context)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        _documentText.Multiline = true;
        _documentText.ReadOnly = true;
        _documentText.ScrollBars = ScrollBars.Vertical;
        _documentText.Dock = DockStyle.Fill;
        _documentText.WordWrap = true;
        previewGroup.Controls.Add(_documentText);
        root.Controls.Add(previewGroup, 0, 3);

        var bottomRow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 5, 0, 0)
        };
        _saveButton.Text = "Save As…";
        _saveButton.Width = 120;
        _saveButton.Height = 32;
        _saveButton.Enabled = false;
        _saveButton.Click += (_, _) => SavePdfAs();
        bottomRow.Controls.Add(_saveButton);
        root.Controls.Add(bottomRow, 0, 4);

        Controls.Add(root);
    }

    private Control BuildMetadataGroup()
    {
        var group = new GroupBox { Text = "PDF metadata", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(2)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddMetadataRow(table, 0, "Title", _title);
        AddMetadataRow(table, 1, "Author", _author);
        AddMetadataRow(table, 2, "Subject", _subject);
        AddMetadataRow(table, 3, "Keywords", _keywords);
        AddMetadataRow(table, 4, "Creator", _creator);
        group.Controls.Add(table);
        return group;
    }

    private static void AddMetadataRow(TableLayoutPanel table, int row, string label, TextBox box)
    {
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        var caption = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        box.Dock = DockStyle.Fill;
        box.Margin = new Padding(2, 3, 2, 3);
        table.Controls.Add(caption, 0, row);
        table.Controls.Add(box, 1, row);
    }

    private Control BuildAiGroup()
    {
        var group = new GroupBox { Text = "AI metadata suggestions (OpenAI-compatible API)", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 4,
            Padding = new Padding(2)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 26));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 26));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 26));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 22));

        AddAiRow(table, 0, "API URL", _endpoint);
        AddAiRow(table, 1, "Model", _model);
        AddAiRow(table, 2, "API key", _apiKey);
        _apiKey.UseSystemPasswordChar = true;
        _suggestButton.Text = "Suggest metadata";
        _suggestButton.Dock = DockStyle.Fill;
        _suggestButton.Margin = new Padding(8, 3, 0, 3);
        _suggestButton.Click += async (_, _) => await SuggestMetadataAsync();
        table.Controls.Add(_suggestButton, 2, 2);

        var note = new Label
        {
            Text = "The key is kept only in memory. Leave it blank for a local server that does not require authentication.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        table.Controls.Add(note, 0, 3);
        table.SetColumnSpan(note, 3);
        group.Controls.Add(table);
        return group;
    }

    private static void AddAiRow(TableLayoutPanel table, int row, string label, TextBox box)
    {
        var caption = new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        box.Dock = DockStyle.Fill;
        box.Margin = new Padding(2, 3, 2, 3);
        table.Controls.Add(caption, 0, row);
        table.Controls.Add(box, 1, row);
    }

    private void OpenPdf()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Open a PDF",
            Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
            CheckFileExists = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using (var metadataDocument = PdfReader.Open(dialog.FileName, PdfDocumentOpenMode.ReadOnly))
            {
                var info = metadataDocument.Info;
                _title.Text = info.Title ?? string.Empty;
                _author.Text = info.Author ?? string.Empty;
                _subject.Text = info.Subject ?? string.Empty;
                _keywords.Text = info.Keywords ?? string.Empty;
                _creator.Text = info.Creator ?? string.Empty;
            }

            using (var textDocument = PdfDocument.Open(dialog.FileName))
            {
                var extracted = new StringBuilder();
                foreach (var page in textDocument.GetPages().Take(8))
                {
                    if (extracted.Length >= 16000)
                        break;
                    extracted.AppendLine(page.Text);
                    extracted.AppendLine();
                }

                var text = extracted.ToString();
                _documentText.Text = text.Length > 16000 ? text[..16000] : text;
            }

            _openedPath = dialog.FileName;
            _filePath.Text = _openedPath;
            _saveButton.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not open this PDF.\n\n{ex.Message}", "Open PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task SuggestMetadataAsync()
    {
        if (string.IsNullOrWhiteSpace(_openedPath))
        {
            MessageBox.Show(this, "Open a PDF first.", "AI suggestions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (string.IsNullOrWhiteSpace(_documentText.Text))
        {
            MessageBox.Show(this, "No selectable text was extracted. This PDF may contain scanned pages; run OCR first to create a searchable PDF.", "AI suggestions", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!Uri.TryCreate(_endpoint.Text.Trim(), UriKind.Absolute, out var endpoint) ||
            (endpoint.Scheme != Uri.UriSchemeHttps && endpoint.Scheme != Uri.UriSchemeHttp))
        {
            MessageBox.Show(this, "Enter a valid HTTP or HTTPS chat completions URL.", "AI suggestions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(_model.Text))
        {
            MessageBox.Show(this, "Enter a model name.", "AI suggestions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _suggestButton.Enabled = false;
        var oldText = _suggestButton.Text;
        _suggestButton.Text = "Working…";
        Cursor = Cursors.WaitCursor;
        try
        {
            var requestBody = new
            {
                model = _model.Text.Trim(),
                temperature = 0.2,
                response_format = new { type = "json_object" },
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = "Suggest accurate, concise PDF metadata using only the supplied document text. Return a JSON object with string fields title, author, subject, keywords, and creator. Use an empty string when unknown. Do not invent names or facts."
                    },
                    new
                    {
                        role = "user",
                        content = $"Suggest metadata for this PDF. Its current title is: {_title.Text}\n\nDocument text:\n{_documentText.Text}"
                    }
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            var apiKey = _apiKey.Text.Trim();
            if (apiKey.Length > 0)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);
            var responseText = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                var detail = responseText.Length > 900 ? responseText[..900] + "…" : responseText;
                throw new InvalidOperationException($"API returned {(int)response.StatusCode} ({response.ReasonPhrase}).\n{detail}");
            }

            using var responseJson = JsonDocument.Parse(responseText);
            var content = responseJson.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
            if (string.IsNullOrWhiteSpace(content))
                throw new InvalidOperationException("The model returned an empty response.");

            using var metadataJson = JsonDocument.Parse(ExtractJsonObject(content));
            var suggestion = metadataJson.RootElement;
            SetIfPresent(_title, suggestion, "title");
            SetIfPresent(_author, suggestion, "author");
            SetIfPresent(_subject, suggestion, "subject");
            SetIfPresent(_keywords, suggestion, "keywords");
            SetIfPresent(_creator, suggestion, "creator");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not get metadata suggestions.\n\n{ex.Message}", "AI suggestions", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _suggestButton.Enabled = true;
            _suggestButton.Text = oldText;
            Cursor = Cursors.Default;
        }
    }

    private static string ExtractJsonObject(string content)
    {
        var start = content.IndexOf('{');
        var end = content.LastIndexOf('}');
        if (start < 0 || end < start)
            throw new InvalidOperationException("The model response did not contain a JSON object.");
        return content[start..(end + 1)];
    }

    private static void SetIfPresent(TextBox target, JsonElement root, string propertyName)
    {
        if (root.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String)
        {
            var text = value.GetString();
            if (!string.IsNullOrWhiteSpace(text))
                target.Text = text.Trim();
        }
    }

    private void SavePdfAs()
    {
        if (string.IsNullOrWhiteSpace(_openedPath))
            return;

        using var dialog = new SaveFileDialog
        {
            Title = "Save PDF with updated metadata",
            Filter = "PDF files (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            FileName = Path.GetFileNameWithoutExtension(_openedPath) + "-metadata.pdf",
            InitialDirectory = Path.GetDirectoryName(_openedPath)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            if (string.Equals(Path.GetFullPath(dialog.FileName), Path.GetFullPath(_openedPath), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Choose a different output file so the original PDF remains intact.", "Save PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var document = PdfReader.Open(_openedPath, PdfDocumentOpenMode.Modify);
            document.Info.Title = _title.Text.Trim();
            document.Info.Author = _author.Text.Trim();
            document.Info.Subject = _subject.Text.Trim();
            document.Info.Keywords = _keywords.Text.Trim();
            document.Info.Creator = _creator.Text.Trim();
            document.Save(dialog.FileName);
            MessageBox.Show(this, $"Saved PDF with updated metadata:\n{dialog.FileName}", "Save PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not save the PDF.\n\n{ex.Message}", "Save PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}


Option Explicit

Dim objShell, objFSO, objExec
Dim strOutput, strCommand, strLine
Dim objFile, tempFile, result

Set objShell = CreateObject("WScript.Shell")
Set objFSO = CreateObject("Scripting.FileSystemObject")

tempFile = objShell.ExpandEnvironmentStrings("%TEMP%") & "\wifi_info.txt"

strCommand = "cmd /c netsh wlan show interfaces > """ & tempFile & """ 2>&1"
objShell.Run strCommand, 0, True

If objFSO.FileExists(tempFile) Then
    Set objFile = objFSO.OpenTextFile(tempFile, 1)
    strOutput = objFile.ReadAll
    objFile.Close
Else
    strOutput = "Unable to retrieve Wi-Fi information."
End If

result = MsgBox( _
    "       WIFI INFORMATION MANAGER" & vbCrLf & _
    "================================" & vbCrLf & vbCrLf & _
    strOutput & vbCrLf & vbCrLf & _
    "YES = Available Networks" & vbCrLf & _
    "NO = Exit", _
    vbYesNo + vbInformation, _
    "VPSAIDEV - WiFi Info")

If result = vbYes Then

    strCommand = "cmd /c netsh wlan show networks mode=bssid > """ & tempFile & """ 2>&1"
    objShell.Run strCommand, 0, True

    Set objFile = objFSO.OpenTextFile(tempFile, 1)
    strOutput = objFile.ReadAll
    objFile.Close

    MsgBox strOutput, vbInformation, "Available WiFi Networks"

End If

If objFSO.FileExists(tempFile) Then
    objFSO.DeleteFile tempFile, True
End If

Set objFile = Nothing
Set objFSO = Nothing
Set objShell = Nothing

MsgBox "WiFi Information Scan Completed!", vbInformation, "VPSAIDEV"


' ==========================================
' VPSAIDEV CPU INFORMATION TOOL
' Windows 10 / 11
' ==========================================

Option Explicit

Dim WMI, CPUs, CPU
Dim Shell, FSO, Output
Dim Message, i

Set Shell = CreateObject("WScript.Shell")
Set FSO = CreateObject("Scripting.FileSystemObject")

Set WMI = GetObject("winmgmts:\\.\root\cimv2")
Set CPUs = WMI.ExecQuery("SELECT * FROM Win32_Processor")

Message = "==================================" & vbCrLf
Message = Message & "       VPSAIDEV CPU INFO" & vbCrLf
Message = Message & "==================================" & vbCrLf & vbCrLf

For Each CPU In CPUs

    Message = Message & "CPU NAME: " & CPU.Name & vbCrLf
    Message = Message & "MANUFACTURER: " & CPU.Manufacturer & vbCrLf
    Message = Message & "PROCESSOR ID: " & CPU.ProcessorId & vbCrLf
    Message = Message & "ARCHITECTURE: " & CPU.Architecture & vbCrLf
    Message = Message & "CORES: " & CPU.NumberOfCores & vbCrLf
    Message = Message & "LOGICAL PROCESSORS: " & CPU.NumberOfLogicalProcessors & vbCrLf
    Message = Message & "MAX CLOCK SPEED: " & CPU.MaxClockSpeed & " MHz" & vbCrLf
    Message = Message & "CURRENT CLOCK SPEED: " & CPU.CurrentClockSpeed & " MHz" & vbCrLf
    Message = Message & "L2 CACHE: " & CPU.L2CacheSize & " KB" & vbCrLf
    Message = Message & "L3 CACHE: " & CPU.L3CacheSize & " KB" & vbCrLf
    Message = Message & "STATUS: " & CPU.Status & vbCrLf

Next

Message = Message & vbCrLf & "=================================="

Output = MsgBox(Message, vbOKOnly + vbInformation, "VPSAIDEV CPU INFO")

Set CPUs = Nothing
Set WMI = Nothing
Set FSO = Nothing
Set Shell = Nothing

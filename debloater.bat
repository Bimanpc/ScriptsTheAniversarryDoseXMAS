@echo off
title Windows 11 Debloater
color 0A

echo ==========================
echo Windows 11 Debloater
echo ==========================
echo.

echo Removing Xbox Apps...
powershell -Command "Get-AppxPackage *Xbox* | Remove-AppxPackage"

echo Removing Skype...
powershell -Command "Get-AppxPackage *Skype* | Remove-AppxPackage"

echo Removing Clipchamp...
powershell -Command "Get-AppxPackage *Clipchamp* | Remove-AppxPackage"

echo Removing Teams Personal...
powershell -Command "Get-AppxPackage *Teams* | Remove-AppxPackage"

echo Removing Bing News...
powershell -Command "Get-AppxPackage *BingNews* | Remove-AppxPackage"

echo Removing Weather...
powershell -Command "Get-AppxPackage *BingWeather* | Remove-AppxPackage"

echo.
echo Cleaning Temp Files...
del /s /q "%temp%\*" >nul 2>&1

echo.
echo Debloat Complete!
pause

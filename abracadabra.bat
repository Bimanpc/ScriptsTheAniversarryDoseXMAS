
@echo off
title VPSAIDEV - SSD TRIMMER TOOL
color 0B
mode con: cols=85 lines=30

:MENU
cls
echo.
echo  =========================================================
echo             VPSAIDEV - SSD TRIMMER APP
echo  =========================================================
echo.
echo       [1] Check TRIM Status
echo.
echo       [2] Enable TRIM
echo.
echo       [3] Disable TRIM
echo.
echo       [4] Run SSD TRIM Optimization
echo.
echo       [5] Analyze SSD
echo.
echo       [6] Display SSD Information
echo.
echo       [7] Exit
echo.
echo  =========================================================
echo.

set /p choice= Select Option: 

if "%choice%"=="1" goto CHECK
if "%choice%"=="2" goto ENABLE
if "%choice%"=="3" goto DISABLE
if "%choice%"=="4" goto TRIM
if "%choice%"=="5" goto ANALYZE
if "%choice%"=="6" goto INFO
if "%choice%"=="7" exit

echo Invalid selection!
pause
goto MENU

:CHECK
cls
echo Checking TRIM configuration...
echo.
fsutil behavior query DisableDeleteNotify
echo.
echo 0 = TRIM enabled
echo 1 = TRIM disabled
pause
goto MENU

:ENABLE
cls
echo Enabling TRIM...
fsutil behavior set DisableDeleteNotify 0
echo.
echo TRIM enable command completed.
pause
goto MENU

:DISABLE
cls
echo Disabling TRIM...
echo WARNING: Disabling TRIM is not recommended.
fsutil behavior set DisableDeleteNotify 1
pause
goto MENU

:TRIM
cls
echo Running SSD optimization...
echo.
echo This operation uses Windows Optimize Drives.
echo.
defrag C: /L
echo.
echo SSD optimization command completed.
pause
goto MENU

:ANALYZE
cls
echo Analyzing drive C:
echo.
defrag C: /A /V
pause
goto MENU

:INFO
cls
echo SSD / DRIVE INFORMATION
echo.
wmic diskdrive get Model,MediaType,Size,Status
echo.
echo TRIM CONFIGURATION:
fsutil behavior query DisableDeleteNotify
pause
goto MENU

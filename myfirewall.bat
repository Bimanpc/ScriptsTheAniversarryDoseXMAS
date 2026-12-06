
@echo off
title VPSAIDEV - FIREWALL CHECKER
color 0A
mode con: cols=90 lines=35

:MENU
cls
echo ==========================================================
echo              VPSAIDEV FIREWALL CHECKER
echo ==========================================================
echo.
echo  [1] Check Firewall Status
echo  [2] Check Firewall Profiles
echo  [3] Check Firewall Service
echo  [4] Show Firewall Rules
echo  [5] Show Open Listening Ports
echo  [6] Check Firewall Block Rules
echo  [7] Export Firewall Report
echo  [8] Enable Windows Firewall
echo  [9] Disable Windows Firewall
echo  [0] Exit
echo.
echo ==========================================================
set /p choice="Select Option: "

if "%choice%"=="1" goto STATUS
if "%choice%"=="2" goto PROFILES
if "%choice%"=="3" goto SERVICE
if "%choice%"=="4" goto RULES
if "%choice%"=="5" goto PORTS
if "%choice%"=="6" goto BLOCKED
if "%choice%"=="7" goto REPORT
if "%choice%"=="8" goto ENABLE
if "%choice%"=="9" goto DISABLE
if "%choice%"=="0" exit

goto MENU

:STATUS
cls
echo ===== FIREWALL STATUS =====
netsh advfirewall show allprofiles
pause
goto MENU

:PROFILES
cls
echo ===== FIREWALL PROFILES =====
netsh advfirewall show domainprofile
netsh advfirewall show privateprofile
netsh advfirewall show publicprofile
pause
goto MENU

:SERVICE
cls
echo ===== FIREWALL SERVICE =====
sc query MpsSvc
pause
goto MENU

:RULES
cls
echo ===== FIREWALL RULES =====
netsh advfirewall firewall show rule name=all
pause
goto MENU

:PORTS
cls
echo ===== LISTENING PORTS =====
netstat -ano | findstr LISTENING
pause
goto MENU

:BLOCKED
cls
echo ===== BLOCK RULES =====
netsh advfirewall firewall show rule name=all | findstr /i "Block"
pause
goto MENU

:REPORT
cls
echo ===== GENERATING FIREWALL REPORT =====
set "REPORT=%USERPROFILE%\Desktop\Firewall_Report.txt"
(
echo VPSAIDEV FIREWALL REPORT
echo Date: %DATE% %TIME%
echo.
echo FIREWALL STATUS:
netsh advfirewall show allprofiles
echo.
echo FIREWALL SERVICE:
sc query MpsSvc
echo.
echo LISTENING PORTS:
netstat -ano
echo.
echo FIREWALL RULES:
netsh advfirewall firewall show rule name=all
) > "%REPORT%"

echo.
echo Report saved to:
echo %REPORT%
pause
goto MENU

:ENABLE
cls
echo Enabling Windows Firewall...
netsh advfirewall set allprofiles state on
echo.
echo Firewall enable command completed.
pause
goto MENU

:DISABLE
cls
echo WARNING: Disabling firewall reduces system protection!
set /p confirm="Are you sure? Type YES to continue: "
if /i not "%confirm%"=="YES" goto MENU
netsh advfirewall set allprofiles state off
echo Firewall disable command completed.
pause
goto MENU


@echo off
title VPSAIDEV - AI LLM PORT OPENER
color 0B
mode con: cols=85 lines=30

:: Check Administrator privileges
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo.
    echo [!] Please run this application as Administrator.
    pause
    exit /b
)

:MENU
cls
echo ============================================================
echo              VPSAIDEV AI LLM PORT OPENER
echo ============================================================
echo.
echo       [1] Open TCP Port
echo       [2] Open UDP Port
echo       [3] Close TCP Port
echo       [4] Close UDP Port
echo       [5] Check Firewall Rules
echo       [6] Show Listening Ports
echo       [7] Enable Windows Firewall
echo       [8] Disable Windows Firewall
echo       [9] AI LLM Port Assistant
echo       [0] Exit
echo.
echo ============================================================
set /p choice="Select Option: "

if "%choice%"=="1" goto TCP_OPEN
if "%choice%"=="2" goto UDP_OPEN
if "%choice%"=="3" goto TCP_CLOSE
if "%choice%"=="4" goto UDP_CLOSE
if "%choice%"=="5" goto CHECK
if "%choice%"=="6" goto LISTEN
if "%choice%"=="7" goto FW_ON
if "%choice%"=="8" goto FW_OFF
if "%choice%"=="9" goto AI
if "%choice%"=="0" exit

goto MENU

:TCP_OPEN
cls
set /p PORT="Enter TCP Port (1-65535): "
call :VALIDATE
if errorlevel 1 goto MENU

netsh advfirewall firewall add rule name="VPSAIDEV_TCP_%PORT%" dir=in action=allow protocol=TCP localport=%PORT%
echo.
echo TCP Port %PORT% firewall rule added.
pause
goto MENU

:UDP_OPEN
cls
set /p PORT="Enter UDP Port (1-65535): "
call :VALIDATE
if errorlevel 1 goto MENU

netsh advfirewall firewall add rule name="VPSAIDEV_UDP_%PORT%" dir=in action=allow protocol=UDP localport=%PORT%
echo.
echo UDP Port %PORT% firewall rule added.
pause
goto MENU

:TCP_CLOSE
cls
set /p PORT="Enter TCP Port to close: "
call :VALIDATE
if errorlevel 1 goto MENU

netsh advfirewall firewall delete rule name="VPSAIDEV_TCP_%PORT%" protocol=TCP localport=%PORT%
echo TCP rule deleted.
pause
goto MENU

:UDP_CLOSE
cls
set /p PORT="Enter UDP Port to close: "
call :VALIDATE
if errorlevel 1 goto MENU

netsh advfirewall firewall delete rule name="VPSAIDEV_UDP_%PORT%" protocol=UDP localport=%PORT%
echo UDP rule deleted.
pause
goto MENU

:CHECK
cls
echo FIREWALL RULES
echo.
netsh advfirewall firewall show rule name=all
pause
goto MENU

:LISTEN
cls
echo ACTIVE LISTENING PORTS
echo.
netstat -ano | findstr LISTENING
echo.
pause
goto MENU

:FW_ON
netsh advfirewall set allprofiles state on
echo Windows Firewall enabled.
pause
goto MENU

:FW_OFF
echo WARNING: Disabling firewall reduces system protection.
set /p CONFIRM="Type YES to disable firewall: "
if /i "%CONFIRM%"=="YES" (
    netsh advfirewall set allprofiles state off
)
pause
goto MENU

:AI
cls
echo ============================================================
echo                AI LLM PORT ASSISTANT
echo ============================================================
echo.
echo This is a local rule-based assistant.
echo.
echo [1] Recommend HTTP Port 80
echo [2] Recommend HTTPS Port 443
echo [3] Recommend SSH Port 22
echo [4] Recommend FTP Port 21
echo [5] Return
echo.
set /p AIChoice="Select: "

if "%AIChoice%"=="1" set PORT=80
if "%AIChoice%"=="2" set PORT=443
if "%AIChoice%"=="3" set PORT=22
if "%AIChoice%"=="4" set PORT=21
if "%AIChoice%"=="5" goto MENU

if not defined PORT goto AI

echo.
echo Recommended TCP Port: %PORT%
set /p APPLY="Create inbound firewall rule? (Y/N): "
if /i "%APPLY%"=="Y" (
    netsh advfirewall firewall add rule name="VPSAIDEV_AI_TCP_%PORT%" dir=in action=allow protocol=TCP localport=%PORT%
)
set PORT=
pause
goto MENU

:VALIDATE
set "VALID="
echo(%PORT%| findstr /r /x "[1-9][0-9]*" >nul || (
    echo Invalid port number.
    exit /b 1
)
if %PORT% LSS 1 (
    echo Invalid port.
    exit /b 1
)
if %PORT% GTR 65535 (
    echo Port must be between 1 and 65535.
    exit /b 1
)
exit /b 0

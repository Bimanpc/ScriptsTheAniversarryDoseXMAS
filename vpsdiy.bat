@echo off
title VPSAIDEV - AI PORT FORWARDER
color 0B
mode con: cols=85 lines=30

:MENU
cls
echo ============================================================
echo              VPSAIDEV PORT FORWARDER
echo ============================================================
echo.
echo  [1] Add TCP Port Forward
echo  [2] Delete Port Forward
echo  [3] View Active Port Forwarding Rules
echo  [4] Check IP Configuration
echo  [5] Enable IP Helper Service
echo  [6] Flush All Port Forwarding Rules
echo  [0] Exit
echo.
echo ============================================================
set /p choice="Select Option: "

if "%choice%"=="1" goto ADD
if "%choice%"=="2" goto DELETE
if "%choice%"=="3" goto VIEW
if "%choice%"=="4" goto IP
if "%choice%"=="5" goto SERVICE
if "%choice%"=="6" goto FLUSH
if "%choice%"=="0" exit
goto MENU

:ADD
cls
echo === ADD PORT FORWARD ===
set /p listenIP="Listen IP (127.0.0.1): "
set /p listenPort="Listen Port: "
set /p connectIP="Destination IP: "
set /p connectPort="Destination Port: "

if "%listenIP%"=="" set listenIP=127.0.0.1

netsh interface portproxy add v4tov4 ^
listenaddress=%listenIP% ^
listenport=%listenPort% ^
connectaddress=%connectIP% ^
connectport=%connectPort%

echo.
echo Port forwarding command completed.
pause
goto MENU

:DELETE
cls
echo === DELETE PORT FORWARD ===
set /p listenIP="Listen IP: "
set /p listenPort="Listen Port: "

netsh interface portproxy delete v4tov4 ^
listenaddress=%listenIP% ^
listenport=%listenPort%

pause
goto MENU

:VIEW
cls
echo === ACTIVE FORWARDING RULES ===
netsh interface portproxy show all
pause
goto MENU

:IP
cls
ipconfig /all
pause
goto MENU

:SERVICE
cls
sc config iphlpsvc start= auto
net start iphlpsvc
pause
goto MENU

:FLUSH
cls
echo WARNING: This deletes ALL portproxy rules!
set /p confirm="Type YES to continue: "
if /I "%confirm%"=="YES" (
    netsh interface portproxy reset
)
pause
goto MENU

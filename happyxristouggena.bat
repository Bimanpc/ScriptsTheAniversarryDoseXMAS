
@echo off
title XMAS FIREWORKS SIMULATOR 2026
mode con: cols=90 lines=30
color 0C
setlocal EnableDelayedExpansion

:MENU
cls
color 0C
echo.
echo   ==========================================================
echo.
echo              *  X M A S   F I R E W O R K S  *
echo.
echo                   CHRISTMAS EDITION 2026
echo.
echo   ==========================================================
echo.
echo                 1. START FIREWORKS SHOW
echo                 2. CHRISTMAS GREETINGS
echo                 3. ABOUT
echo                 4. EXIT
echo.
set /p choice="                 SELECT OPTION: "

if "%choice%"=="1" goto FIREWORKS
if "%choice%"=="2" goto GREETINGS
if "%choice%"=="3" goto ABOUT
if "%choice%"=="4" exit
goto MENU

:FIREWORKS
cls
echo.
echo          STARTING CHRISTMAS FIREWORKS SHOW...
timeout /t 2 >nul

set /a count=0

:LOOP
cls
set /a count+=1
set /a r=!random! %% 6

if !r!==0 color 0C
if !r!==1 color 0A
if !r!==2 color 0E
if !r!==3 color 09
if !r!==4 color 0D
if !r!==5 color 0B

echo.
echo       =================================================
echo.
echo                   MERRY CHRISTMAS!
echo.
echo                    *       .      *
echo.
echo                 .     \  |  /    .
echo                       \ | /
echo                    --- BOOM ---
echo                       / | \
echo                 .    /  |  \     .
echo.
echo             *  .   *  .  *  .  *  .
echo.
echo                 CHRISTMAS FIREWORKS
echo.
echo       =================================================
echo.
echo                     SHOW: !count!
echo.
echo              Press CTRL+C to stop the show
echo.
timeout /t 1 >nul
goto LOOP

:GREETINGS
cls
color 0E
echo.
echo       ****************************************
echo.
echo                MERRY CHRISTMAS!
echo.
echo                   HAPPY NEW YEAR!
echo.
echo             WISHING YOU JOY AND PEACE
echo.
echo       ****************************************
echo.
pause
goto MENU

:ABOUT
cls
color 0B
echo.
echo       XMAS FIREWORKS SIMULATOR 2026
echo.
echo       Developer: VPSAIDEV
echo       Platform: Windows 10 / 11
echo       Language: Windows Batch
echo       Type: Christmas Fireworks Animation
echo.
pause
goto MENU

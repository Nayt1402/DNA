@echo off
setlocal
cd /d "%~dp0"
echo DNA 1.0.0 Recovery
echo Checking files...
for %%i in (DNA.exe DNA.dll DNA.deps.json DNA.runtimeconfig.json Ribbon.png DNA.ico Microsoft.UI.Xaml.dll Microsoft.UI.Xaml.Controls.pri resources.pri coreclr.dll) do if not exist "%%i" (
 echo Missing %%i - extract the whole archive first.
 pause
 exit /b 1
)
if not exist "%LOCALAPPDATA%\NightDNA" mkdir "%LOCALAPPDATA%\NightDNA"
set "log=%LOCALAPPDATA%\NightDNA\startup.log"
echo %date% %time% Starting from diagnostic launcher>>"%log%"
start "" /wait "%~dp0DNA.exe"
set "result=%errorlevel%"
echo Exit code %result%>>"%log%"
if "%result%"=="0" exit /b 0
echo DNA stopped. Exit code %result%
start "" notepad.exe "%log%"
pause

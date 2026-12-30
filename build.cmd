@echo off
cd /d "%~dp0"
dotnet run --project Tests -c Release || exit /b 1
dotnet publish DNA\DNA.csproj -c Release -r win-x64 -o publish || exit /b 1
copy README.txt publish\
copy Start-DNA.cmd publish\
xcopy notices publish\notices\ /E /I /Y
echo Open publish\DNA.exe
pause

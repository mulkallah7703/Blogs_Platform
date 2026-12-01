@echo off
rem Runs the site with the user-local .NET Core 3.1 SDK. URL: http://localhost:5077
set "DOTNET_ROOT=C:\Users\malak\.dotnet31"
set "PATH=%DOTNET_ROOT%;%PATH%"
set DOTNET_CLI_TELEMETRY_OPTOUT=1
set ASPNETCORE_ENVIRONMENT=Development
cd /d "%~dp0"
start "" /min cmd /c "ping -n 9 127.0.0.1 >nul & start http://localhost:5077"
dotnet run --project ArticlProject --urls http://localhost:5077
pause
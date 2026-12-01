# Runs the site with the user-local .NET Core 3.1 SDK. URL: http://localhost:5077
$env:DOTNET_ROOT = "C:\Users\malak\.dotnet31"
$env:PATH = "$env:DOTNET_ROOT;$env:PATH"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:ASPNETCORE_ENVIRONMENT = "Development"
Set-Location $PSScriptRoot
Start-Job { Start-Sleep 8; Start-Process "http://localhost:5077" } | Out-Null
dotnet run --project ArticlProject --urls http://localhost:5077

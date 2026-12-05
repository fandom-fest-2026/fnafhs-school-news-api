param([ValidateRange(1024, 65535)][int]$Port = 5080)
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    . (Join-Path $PSScriptRoot 'resolve-dotnet.ps1')
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    & $TaskDotnet run --project src/FnafhsSchoolNews.Api --no-launch-profile --urls "http://127.0.0.1:$Port"
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo iniciar la API. Revisa los mensajes anteriores.' }
} finally { Pop-Location }

$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
Push-Location $taskRoot
try {
    . (Join-Path $PSScriptRoot 'resolve-dotnet.ps1')
    & $TaskDotnet test FnafhsSchoolNews.sln
    if ($LASTEXITCODE -ne 0) { throw 'Alguna comprobación falló.' }
} finally { Pop-Location }

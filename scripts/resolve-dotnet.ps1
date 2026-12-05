$ErrorActionPreference = 'Stop'
$taskUserDotnet = Join-Path $HOME '.dotnet/dotnet.exe'
if (Test-Path -LiteralPath $taskUserDotnet) {
    $script:TaskDotnet = $taskUserDotnet
} else {
    $script:TaskDotnet = (Get-Command dotnet -ErrorAction Stop).Source
}
$taskVersion = & $script:TaskDotnet --version
if ($LASTEXITCODE -ne 0 -or $taskVersion -notmatch '^10\.') {
    throw 'Se requiere el SDK de .NET 10. Comprueba dotnet --list-sdks o instala el SDK en tu perfil.'
}
$env:DOTNET_ROOT = Split-Path -Parent $script:TaskDotnet

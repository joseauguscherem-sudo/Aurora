param([string]$Editor)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not $Editor) {
  $Editor = @("$env:ProgramFiles\Unity 6000.7.0f1\Editor\Unity.exe","$env:ProgramFiles\Unity\Editor\Unity.exe","$env:ProgramFiles\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe") | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if(-not $Editor -or -not (Test-Path -LiteralPath $Editor)){throw 'Editor ausente. Informe o caminho com -Editor.'}
& "$PSScriptRoot\Testar.ps1"
$argumentos = '-batchmode -nographics -quit -projectPath "'+$PSScriptRoot+'" -executeMethod Preparar.Compilar -logFile "'+$PSScriptRoot+'\build.log"'
$processo=Start-Process -FilePath $Editor -ArgumentList $argumentos -WindowStyle Hidden -Wait -PassThru
if($processo.ExitCode -or -not (Test-Path -LiteralPath 'BuildPatio\Aurora.exe')){ Get-Content build.log -Tail 25; throw 'Falha do Editor. Veja build.log.'}
Write-Output "Executavel em $PSScriptRoot\BuildPatio\Aurora.exe"

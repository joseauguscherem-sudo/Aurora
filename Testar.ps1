$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$saida = Join-Path $env:TEMP ("Aurora-" + [guid]::NewGuid() + ".exe")
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe "/out:$saida" Assets\Scripts\Core\*.cs Tools\Verificar.cs
if($LASTEXITCODE){throw 'Compilacao falhou'}
& $saida
if($LASTEXITCODE){throw 'Teste falhou'}

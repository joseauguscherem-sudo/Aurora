$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$exe=(Resolve-Path 'BuildURP/Aurora.exe').Path
foreach($modo in 'save-a','save-b','prova-aurora'){
    $log=Join-Path $PSScriptRoot "$modo.log"
    $argsTeste="--$modo -logFile `"$log`""
    if($modo -eq 'prova-aurora'){
        $p=Start-Process -FilePath $exe -ArgumentList "$argsTeste -screen-fullscreen 0 -screen-width 1280 -screen-height 720" -PassThru
    }else{
        $p=Start-Process -FilePath $exe -ArgumentList "$argsTeste -batchmode -nographics" -WindowStyle Hidden -PassThru
    }
    if(!$p.WaitForExit(180000)){throw "Tempo limite no teste $modo"}
    $linhas=Get-Content $log
    if($p.ExitCode -ne 0 -or ($linhas -match 'Exception:|Shader error|NullReferenceException')){throw "Falha em $log"}
    if($modo -eq 'save-b' -and !($linhas -match 'SAVE OK')){throw 'Falha nos saves'}
    if($modo -eq 'prova-aurora' -and (!($linhas -match 'Prova de Aurora conclu') -or @($linhas -match 'Suprema validada').Count -ne 6)){throw 'Prova incompleta'}
}
$ErrorActionPreference='Stop'
if(Get-Process Aurora -ErrorAction SilentlyContinue){throw 'Aurora aberto'}
$src=(Resolve-Path BuildURP).Path
$files=Get-ChildItem -LiteralPath $src -Recurse -File | Where-Object { $_.FullName -notlike '*DoNotShip*' }
$backup=Join-Path $pwd.Path ('BuildBackup-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
$downloads=Join-Path $env:USERPROFILE 'Downloads\Aurora - RPG'
foreach($dir in 'BuildPatio',$downloads){
  if(!(Test-Path -LiteralPath $dir)){New-Item -ItemType Directory -Path $dir | Out-Null}
  $dst=(Resolve-Path -LiteralPath $dir).Path
  Copy-Item -LiteralPath $dst -Destination (Join-Path (New-Item -ItemType Directory -Path $backup -Force).FullName (Split-Path $dst -Leaf)) -Recurse
  foreach($f in $files){
    $target=Join-Path $dst $f.FullName.Substring($src.Length+1)
    [System.IO.Directory]::CreateDirectory((Split-Path $target))|Out-Null
    Copy-Item -LiteralPath $f.FullName -Destination $target -Force
    if((Get-FileHash -LiteralPath $target).Hash -ne (Get-FileHash -LiteralPath $f.FullName).Hash){throw $target}
  }
  Write-Output "$dst OK $($files.Count)"
}
$backup

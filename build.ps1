param([switch]$Shells,[switch]$UI,[switch]$Original,[switch]$Flow,[switch]$WallFilm)
Set-Location -LiteralPath $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /codepage:65001 /resource:reference.png,reference.png /out:BoksilMini-new.exe Mini.cs Motion.cs Friends.cs Playground.cs Validate.cs Shells.cs Steps.cs Rhythm.cs Review.cs Companion.cs Hub.cs DotArt.cs CareArt.cs Actor.cs WallArt.cs Tumble.cs Wall.cs MotionChecks.cs TripFilm.cs Recovery.cs Flow.cs FlowGif.cs WallFilm.cs /resource:벽놀이/오르기-01.png,grip1.png /resource:벽놀이/오르기-02.png,grip2.png /resource:벽놀이/오르기-03.png,grip3.png /resource:넘어지기/착지-01.png,impact1.png /resource:넘어지기/회복-01.png,rise1.png /resource:넘어지기/착지-02.png,impact2.png /resource:넘어지기/회복-02.png,rise2.png /resource:넘어지기/착지-03.png,impact3.png /resource:넘어지기/회복-03.png,rise3.png /resource:벽놀이/00.png,wall0.png /resource:벽놀이/01.png,wall1.png /resource:벽놀이/02.png,wall2.png /resource:벽놀이/03.png,wall3.png /resource:넘어지기/00.png,fall0.png /resource:넘어지기/01.png,fall1.png /resource:넘어지기/02.png,fall2.png /resource:넘어지기/03.png,fall3.png /resource:도트돌봄/01.png,care0.png /resource:도트돌봄/02.png,care1.png /resource:도트돌봄/03.png,care2.png /resource:mini-icons.pack,mini-icons.pack /resource:foods.png,foods.png /resource:catalog.txt,catalog.txt /resource:15종-시안/01.png,pets0.png /resource:15종-시안/02.png,pets1.png /resource:15종-시안/03.png,pets2.png
if($LASTEXITCODE -ne 0){throw "Build failed"}
if($WallFilm){
 $p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--wall-film" -WindowStyle Hidden -PassThru -Wait
 Get-Content wall-film-test.txt
 if($p.ExitCode -ne 0){throw "Wall film failed"}
 return
}
if($Flow){
 $p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--flow" -WindowStyle Hidden -PassThru -Wait
 Get-Content flow-test.txt
 if($p.ExitCode -ne 0){throw "Flow failed"}
 return
}
if($Original){
 $p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--original" -WindowStyle Hidden -PassThru -Wait
 Get-Content art-test.txt
 if($p.ExitCode -ne 0){throw "Originals failed"}
 return
}
if($UI){$p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--ui" -WindowStyle Hidden -PassThru -Wait; if($p.ExitCode -ne 0){throw "UI failed"};return}
if($Shells){$p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--shells" -WindowStyle Hidden -PassThru -Wait; if($p.ExitCode -ne 0){throw "Preview failed"};return}
$p=Start-Process .\BoksilMini-new.exe -ArgumentList '--test' -WindowStyle Hidden -PassThru -Wait
if($p.ExitCode -ne 0){Get-Content test-result.txt;throw "Test failed"}
Get-Content test-result.txt
$target=Join-Path $PSScriptRoot 'BoksilMini.exe'
$active=Get-Process -Name BoksilMini -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $target}
if($active){Write-Output 'BoksilMini is running. Tested build is BoksilMini-new.exe.'}
else{Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'BoksilMini-new.exe') -Destination $target -Force}


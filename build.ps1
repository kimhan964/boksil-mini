param([switch]$Shells,[switch]$UI,[switch]$Original,[switch]$Flow,[switch]$WallFilm,[switch]$Actions)
Set-Location -LiteralPath $PSScriptRoot
$atlas = if (!$Original -and (Test-Path -LiteralPath '동작원화/행동도트.png')) { '/resource:동작원화/행동도트.png,motion.png' }
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /codepage:65001 /resource:reference.png,reference.png /out:BoksilMini-new.exe Mini.cs Motion.cs Friends.cs Playground.cs Validate.cs Shells.cs Steps.cs Rhythm.cs Review.cs Companion.cs FoodDots.cs Unlocks.cs Hub.cs DisplayOptions.cs HubControls.cs Furniture.cs DotColors.cs DotArt.cs PetStyle.cs CareArt.cs Actor.cs WallArt.cs Tumble.cs Wall.cs MotionChecks.cs TripFilm.cs Recovery.cs Flow.cs FlowGif.cs WallFilm.cs Reactions.cs /resource:동작원화/교감-00.png,greet0.png /resource:동작원화/교감-01.png,greet1.png /resource:동작원화/교감-02.png,greet2.png /resource:동작원화/교감-03.png,greet3.png /resource:동작원화/돌봄-01.png,careMove1.png /resource:동작원화/돌봄-02.png,careMove2.png /resource:동작원화/돌봄-03.png,careMove3.png MotionAtlas.cs ActionFilm.cs Activities.cs /resource:동작원화/특기-01.png,trick1.png /resource:동작원화/특기-02.png,trick2.png /resource:동작원화/특기-03.png,trick3.png Somersault.cs /resource:동작원화/구르기-00.png,curl0.png /resource:동작원화/구르기-01.png,curl1.png /resource:동작원화/구르기-02.png,curl2.png /resource:동작원화/구르기-03.png,curl3.png /resource:벽놀이/오르기-01.png,grip1.png /resource:벽놀이/오르기-02.png,grip2.png /resource:벽놀이/오르기-03.png,grip3.png /resource:넘어지기/착지-01.png,impact1.png /resource:넘어지기/회복-01.png,rise1.png /resource:넘어지기/착지-02.png,impact2.png /resource:넘어지기/회복-02.png,rise2.png /resource:넘어지기/착지-03.png,impact3.png /resource:넘어지기/회복-03.png,rise3.png /resource:벽놀이/00.png,wall0.png /resource:벽놀이/01.png,wall1.png /resource:벽놀이/02.png,wall2.png /resource:벽놀이/03.png,wall3.png /resource:넘어지기/00.png,fall0.png /resource:넘어지기/01.png,fall1.png /resource:넘어지기/02.png,fall2.png /resource:넘어지기/03.png,fall3.png /resource:도트돌봄/01.png,care0.png /resource:도트돌봄/02.png,care1.png /resource:도트돌봄/03.png,care2.png /resource:mini-icons.pack,mini-icons.pack /resource:catalog.txt,catalog.txt /resource:15종-시안/01.png,pets0.png /resource:15종-시안/02.png,pets1.png /resource:15종-시안/03.png,pets2.png $atlas
if($LASTEXITCODE -ne 0){throw "Build failed"}
if($Actions){
 $p=Start-Process .\BoksilMini-new.exe -ArgumentList "--test","--actions" -WindowStyle Hidden -PassThru -Wait
 Get-Content action-test.txt
 if($p.ExitCode -ne 0){throw "Action film failed"}
 return
}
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


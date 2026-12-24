$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
New-Item -ItemType Directory -Path work -Force | Out-Null
$data='patches'
if(Test-Path 'work/vn.gz'){$data='work'}
foreach($name in 'vn','ascii','hand'){
    if(!(Test-Path "$data/$name.gz")){throw "Missing $data/$name.gz"}
}
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$opts=@('/nologo','/optimize+','/codepage:65001','/platform:x64',"/r:$fx\WPF\PresentationCore.dll","/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\WindowsBase.dll","/r:$fx\System.Xaml.dll",'/resource:src\Main.xaml,ui','/resource:src\house.png,house','/resource:src\specimen.png,specimen','src\Language.cs','src\Camera.cs',"/resource:$data\vn.gz,vn","/resource:$data\hand.gz,hand","/resource:$data\ascii.gz,ascii",'src\Core.cs','src\Night.cs','src\Launcher.cs')
if(Test-Path 'src\app.ico'){$opts+='/win32icon:src\app.ico'}
& "$fx\csc.exe" /target:winexe /out:PhasmoVN-2.3.exe @opts
if($LASTEXITCODE){throw 'build'}
& "$fx\csc.exe" /target:exe /define:QA /out:work\qa.exe @opts src\Tests.cs
if($LASTEXITCODE){throw 'qa'}

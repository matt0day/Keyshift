$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot\.."
$compiler="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory bin -Force | Out-Null
& $compiler /nologo /out:bin\Target.exe tests\Target.cs
if($LASTEXITCODE){throw 'Target build failed'}
& $compiler /nologo /out:bin\Test.exe /main:TestProgram src\*.cs tests\Test.cs tests\Profiles.cs
if($LASTEXITCODE){throw 'Test build failed'}
$p=Start-Process .\bin\Target.exe -WindowStyle Hidden -RedirectStandardOutput bin\chars.txt -PassThru
try {
    for ($i=0; $i -lt 100; $i++) {
        Start-Sleep -Milliseconds 100
        if ((Get-Content bin\chars.txt -First 1)) { break }
    }
    $handle=Get-Content bin\chars.txt -First 1
    if(!$handle){throw 'Missing test window'}
    & .\bin\Test.exe $handle
    if($LASTEXITCODE){throw "Layout routing failed with exit code $LASTEXITCODE"}
    Start-Sleep -Milliseconds 300
    $chars=Get-Content bin\chars.txt | Select-Object -Skip 1
    if(($chars -join ' ') -ne 'U+003B U+00E7 U+00E7 U+003B U+00E7 U+003B U+00E7 U+003B'){throw 'Character test failed'}
    Write-Output 'All eight character checks passed.'
} finally { if(!$p.HasExited){$p.Kill()} }

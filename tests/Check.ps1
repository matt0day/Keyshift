$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    $compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    New-Item -ItemType Directory bin -Force | Out-Null
    & $compiler /nologo /warnaserror+ /out:bin\Checks.exe /main:IsolatedChecks src\*.cs tests\Isolated.cs
    if ($LASTEXITCODE) { throw 'Compilation failed' }
    & .\bin\Checks.exe
    if ($LASTEXITCODE) { throw 'Isolated checks failed' }
    foreach ($path in 'AGENTS.md','README.md','CONTRIBUTING.md','SECURITY.md','docs/operations.md','docs/verification.md','docs/guide.md') {
        $doc = Get-Item -LiteralPath $path
        $body = Get-Content -Raw -LiteralPath $path
        foreach ($link in [regex]::Matches($body,'\]\((?!https://|#)([^)#]+)')) {
            if (!(Test-Path -LiteralPath (Join-Path $doc.DirectoryName $link.Groups[1].Value))) {
                throw "Broken local reference in $path"
            }
        }
    }
    [xml]$banner = Get-Content -Raw assets/banner.svg
    if (!$banner.svg) {throw 'Expected SVG banner'}
    $tracked = git ls-files
    if ($LASTEXITCODE) {throw 'Cannot inspect tracked paths'}
    if ($tracked -match '(^|/)(keyboards\.xml(\.tmp)?|devices\.txt|rules\.txt|.*\.(pfx|pem|exe))$') {throw 'Private data or binaries tracked'}
    $sensitive = 'SetWindowsHookEx|GetAsyncKeyState|SendInput|keybd_event|System\.Net|HttpClient|WebRequest|RID_INPUT\b|0x10000003'
    if (Select-String -Path src\*.cs -Pattern $sensitive -Quiet) {throw 'Review sensitive input or network API changes before proceeding'}
    Write-Output 'Documentation and policy checks passed.'
} finally { Pop-Location }

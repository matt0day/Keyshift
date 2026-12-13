param(
    [Parameter(Mandatory)][string]$Directory,
    [Parameter(Mandatory)][ValidatePattern('^[0-9a-fA-F]{40}$')][string]$Commit
)
$ErrorActionPreference='Stop'
$source=(Get-Content -LiteralPath (Join-Path $Directory SOURCE.txt) -Raw).Trim()
if ($source -ne $Commit) {throw 'Candidate commit does not match the reviewed revision'}
$manifest=(Get-Content -LiteralPath (Join-Path $Directory SHA256SUMS.txt) -Raw).Trim()
if ($manifest -notmatch '^([0-9a-fA-F]{64})  Keyshift\.exe$') {throw 'Invalid candidate manifest'}
$expected=$Matches[1]
if ((Get-FileHash -LiteralPath (Join-Path $Directory Keyshift.exe)).Hash -ne $expected) {throw 'Candidate checksum mismatch'}
if ((Get-FileHash -LiteralPath (Join-Path $Directory LICENSE.txt)).Hash -ne (Get-FileHash -LiteralPath (Join-Path $PSScriptRoot ..\LICENSE)).Hash) {
    throw 'License differs from the checked-out source'
}
Write-Output 'Candidate commit, executable checksum and license match.'

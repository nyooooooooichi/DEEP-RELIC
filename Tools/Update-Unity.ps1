# Update the linked checkout from GitHub without overwriting local work.
# Close Unity before pulling; then reopen this checkout in Unity Hub.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw 'Git for Windows is required.' }
function Invoke-GitChecked {
    param([Parameter(Mandatory=$true)][string[]]$Arguments)
    $output = & git -C $project @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Git failed (exit $LASTEXITCODE): $($Arguments -join ' ')" }
    return $output
}
$top = Invoke-GitChecked @('rev-parse','--show-toplevel')
if ([IO.Path]::GetFullPath($top).TrimEnd('\') -ne [IO.Path]::GetFullPath($project).TrimEnd('\')) {
    throw 'Run this script from the DEEP-RELIC checkout, not from another repository.'
}
$origin = Invoke-GitChecked @('remote','get-url','origin')
if ($origin -notmatch '^(https://github\.com/nyooooooooichi/DEEP-RELIC(\.git)?|git@github\.com:nyooooooooichi/DEEP-RELIC(\.git)?)$') {
    throw 'Unexpected Git remote. No updates were applied.'
}
$branch = Invoke-GitChecked @('branch','--show-current')
if ($branch -ne 'main') { throw "Current branch is $branch. This updater only updates main." }
$changes = @(Invoke-GitChecked @('status','--porcelain','--untracked-files=all'))
if ($changes.Count -gt 0) {
    $changes | Write-Host
    throw 'Local changes exist. Updates stopped to prevent overwriting work.'
}
Invoke-GitChecked @('pull','--ff-only','origin','main') | Write-Host
Write-Host 'Git update complete. Unity compilation and play testing are separate checks.'

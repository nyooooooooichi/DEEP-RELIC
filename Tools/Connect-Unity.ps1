# One-time, non-destructive import of an existing Unity project into DEEP-RELIC.
# Run in Windows PowerShell 5.1 or later with Git for Windows installed.
[CmdletBinding()]
param(
    [string]$SourceProject,
    [string]$Destination,
    [switch]$Publish
)
$ErrorActionPreference = 'Stop'
$repo = 'https://github.com/nyooooooooichi/DEEP-RELIC.git'
$parts = @('Assets', 'Packages', 'ProjectSettings')

function Invoke-Git {
    param([Parameter(Mandatory=$true)][string[]]$Arguments)
    & git @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Git failed (exit $LASTEXITCODE): $($Arguments -join ' ')" }
}

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'Git for Windows is required. Install Git first; no files have been changed.'
}
if (-not $SourceProject) {
    $SourceProject = (Read-Host 'Enter the existing Unity project folder (not the Assets folder)').Trim('"')
}
$source = (Resolve-Path -LiteralPath $SourceProject).Path
foreach ($part in $parts) {
    if (-not (Test-Path -LiteralPath (Join-Path $source $part) -PathType Container)) {
        throw "Not a complete Unity project: missing $part. No files have been changed."
    }
}
foreach ($required in @('Packages\manifest.json', 'ProjectSettings\ProjectVersion.txt')) {
    if (-not (Test-Path -LiteralPath (Join-Path $source $required) -PathType Leaf)) {
        throw "Missing $required. No files have been changed."
    }
}
if (-not $Destination) {
    $Destination = Join-Path (Split-Path -Parent $source) 'DEEP-RELIC-GitHub'
}
$destination = [System.IO.Path]::GetFullPath($Destination)
$sourceFull = [System.IO.Path]::GetFullPath($source).TrimEnd('\')
if ($destination.TrimEnd('\').Equals($sourceFull, [StringComparison]::OrdinalIgnoreCase) -or
    $destination.StartsWith($sourceFull + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'Destination must be a separate folder outside the existing Unity project.'
}
if (Test-Path -LiteralPath $destination) {
    throw "Destination already exists: $destination. Choose a new empty location; nothing will be overwritten."
}
Write-Host "Source (read-only): $source"
Write-Host "New Git checkout: $destination"
Write-Host 'Close Unity before importing. The original project is not changed.'
if ((Read-Host 'Type COPY to proceed') -cne 'COPY') { Write-Host 'Cancelled.'; return }

Invoke-Git -Arguments @('clone', '--branch', 'main', '--single-branch', $repo, $destination)
foreach ($part in $parts) {
    if (Test-Path -LiteralPath (Join-Path $destination $part)) {
        throw 'GitHub already contains Unity project folders. Import stopped to avoid replacing them.'
    }
}
$branch = 'unity/import-' + (Get-Date -Format 'yyyyMMdd-HHmmss')
Invoke-Git -Arguments @('-C', $destination, 'switch', '-c', $branch)
foreach ($part in $parts) {
    & robocopy (Join-Path $source $part) (Join-Path $destination $part) /E /XJ /R:1 /W:1 /NFL /NDL /NJH /NJS /NP /XD .git Library Temp Obj Logs UserSettings /XF .env .env.* '*.keystore' '*.jks' '*.p12' '*.mobileprovision' '*.pem' '*.key'
    $copyCode = $LASTEXITCODE
    if ($copyCode -ge 8) { throw "Copy failed for $part (robocopy exit $copyCode). Original project unchanged." }
}
Invoke-Git -Arguments @('-C', $destination, 'add', '--', 'Assets', 'Packages', 'ProjectSettings')
Invoke-Git -Arguments @('-C', $destination, 'diff', '--cached', '--stat')
Invoke-Git -Arguments @('-C', $destination, 'status', '--short')
Write-Host ''
Write-Host 'Import prepared LOCALLY; nothing has been uploaded.'
Write-Host "Checkout: $destination"
Write-Host "Branch: $branch"
Write-Warning 'The GitHub repository was public when this helper was written. All uploaded source and assets may be visible to anyone.'
Write-Warning 'Review staged files and contents for credentials, private data, signing keys and asset licenses. Filename exclusions are not a secret scanner.'
if (-not $Publish) {
    Write-Host 'Publish is disabled by default. No commit or push was performed.'
    Write-Host 'After reviewing, commit and push this branch (not main), then open a pull request.'
    return
}
$largeFiles = @(foreach ($part in $parts) {
    Get-ChildItem -LiteralPath (Join-Path $destination $part) -File -Recurse -Force |
        Where-Object { $_.Length -ge 100MB }
})
if ($largeFiles.Count -gt 0) {
    $largeFiles | Format-Table FullName, Length
    throw 'Files at or above 100 MiB require separate review before publishing. No push performed.'
}
if ((Read-Host 'After reviewing the files, type PUBLISH to upload the branch') -cne 'PUBLISH') {
    Write-Host 'Upload cancelled. Your local checkout is preserved.'
    return
}
Invoke-Git -Arguments @('-C', $destination, 'commit', '-m', 'Import existing Unity project')
Invoke-Git -Arguments @('-C', $destination, 'push', '-u', 'origin', $branch)
Write-Host 'Branch uploaded. Open a pull request to main after reviewing it.'
Write-Host "https://github.com/nyooooooooichi/DEEP-RELIC/compare/main...$($branch)?expand=1"

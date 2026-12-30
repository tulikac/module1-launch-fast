<#
.SYNOPSIS
    Applies a ready-made demo change to the portal source (scene 1.3 or 1.5).
.DESCRIPTION
    Copies the files from demo-changes\<Change> over the portal project. Run it against the folder you push to
    GitHub, then commit and push so GitHub Actions deploys the change.
.EXAMPLE
    .\apply-demo-change.ps1 -Change 1.3-delivery-date
.EXAMPLE
    .\apply-demo-change.ps1 -Change 1.5-reorder-button -PortalPath C:\src\caldova-partner-portal
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory)]
    [ValidateSet('1.3-delivery-date', '1.5-reorder-button')]
    [string]$Change,

    [string]$PortalPath = (Join-Path $PSScriptRoot '..\portal')
)

$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot "..\demo-changes\$Change"
$PortalPath = (Resolve-Path $PortalPath).Path

if (-not (Test-Path (Join-Path $PortalPath 'Caldova.PartnerPortal.csproj'))) {
    throw "No Caldova.PartnerPortal.csproj found in '$PortalPath'."
}

Get-ChildItem $source -Recurse -File | ForEach-Object {
    $relative = $_.FullName.Substring((Resolve-Path $source).Path.Length + 1)
    $target = Join-Path $PortalPath $relative
    if ($PSCmdlet.ShouldProcess($target, "Copy $relative")) {
        New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
        Copy-Item $_.FullName $target -Force
        Write-Host "Updated $relative"
    }
}

Write-Host "`nApplied '$Change'. Next: git add . ; git commit -m '<message>' ; git push" -ForegroundColor Green

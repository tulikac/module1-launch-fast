<#
.SYNOPSIS
    Scene 1.3 (ZIP deploy): publishes the portal to a ZIP package and deploys it with az webapp deploy.
.EXAMPLE
    .\zip-deploy.ps1 -AppName caldova-orders-demo -ResourceGroup rg-caldova-module1
.EXAMPLE
    .\zip-deploy.ps1 -AppName caldova-orders-demo -ResourceGroup rg-caldova-module1 -Slot staging
#>
param(
    [Parameter(Mandatory)][string]$AppName,
    [Parameter(Mandatory)][string]$ResourceGroup,
    [string]$Slot,
    [string]$PortalPath = (Join-Path $PSScriptRoot '..\portal')
)

$ErrorActionPreference = 'Stop'
$work = Join-Path ([IO.Path]::GetTempPath()) "caldova-portal-$([guid]::NewGuid().ToString('N'))"
$publishDir = Join-Path $work 'publish'
$zipPath = Join-Path $work 'portal.zip'

try {
    dotnet publish (Join-Path $PortalPath 'Caldova.PartnerPortal.csproj') -c Release -o $publishDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE." }

    # Build the ZIP explicitly with '/' entry separators (instead of Compress-Archive) so the package layout is
    # predictable for Linux App Service regardless of the PowerShell version used.
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
    $root = (Resolve-Path $publishDir).Path.TrimEnd('\', '/')
    $zip = [IO.Compression.ZipFile]::Open($zipPath, [IO.Compression.ZipArchiveMode]::Create)
    try {
        Get-ChildItem $root -Recurse -File | ForEach-Object {
            $entryName = $_.FullName.Substring($root.Length + 1).Replace('\', '/')
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $_.FullName, $entryName, [IO.Compression.CompressionLevel]::Optimal)
        }
    }
    finally { $zip.Dispose() }
    Write-Host "Package: $zipPath ($([math]::Round((Get-Item $zipPath).Length / 1MB, 1)) MB)"

    $slotArgs = if ($Slot) { @('--slot', $Slot) } else { @() }
    az webapp deploy --name $AppName --resource-group $ResourceGroup --src-path $zipPath --type zip @slotArgs
    if ($LASTEXITCODE -ne 0) { throw "az webapp deploy failed with exit code $LASTEXITCODE." }
}
finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}

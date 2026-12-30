<#
.SYNOPSIS
    Scene 1.4: plays the agency, building the catalogue image in Azure Container Registry and pushing a new version.
.DESCRIPTION
    Uses az acr build (no local Docker needed). The image is tagged with the version AND with the tag the
    catalogue web app tracks (default 'latest'), so App Service continuous deployment picks up the push.
    Versions 2.x and later add two "New" products to the catalogue so the update is visible on screen.
.EXAMPLE
    .\push-catalog-image.ps1 -RegistryName caldovaacr -Version 1.0.0
.EXAMPLE
    .\push-catalog-image.ps1 -RegistryName caldovaacr -Version 2.0.0
#>
param(
    [Parameter(Mandatory)][string]$RegistryName,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [string]$Repository = 'caldova-catalog',
    [string]$TrackedTag = 'latest'
)

$ErrorActionPreference = 'Stop'
az acr build `
    --registry $RegistryName `
    --image "${Repository}:$Version" `
    --image "${Repository}:$TrackedTag" `
    --build-arg "CATALOG_VERSION=$Version" `
    --platform linux/amd64 `
    (Join-Path $PSScriptRoot '..\catalog')
if ($LASTEXITCODE -ne 0) { throw "az acr build failed with exit code $LASTEXITCODE." }

Write-Host "Pushed ${Repository}:$Version and ${Repository}:$TrackedTag to $RegistryName.azurecr.io" -ForegroundColor Green

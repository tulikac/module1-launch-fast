<#
.SYNOPSIS
    Deploys Module 1 to Azure: Bicep infrastructure, the catalogue container image and (optionally) the portal code.
.DESCRIPTION
    1. Runs infra/main.bicep at subscription scope (resource group, Premium v3 Linux plan, ACR, portal app + staging
       slot, container-based catalogue app with AcrPull managed identity).
    2. Builds catalogue image v1.0.0 in ACR (az acr build, no local Docker) and restarts the catalogue app.
    3. With -DeployPortalCode, ZIP-deploys the portal to production and the staging slot. Leave it off if you want
       to deploy the portal live from VS Code in scene 1.2.
.EXAMPLE
    .\deploy-azure.ps1
.EXAMPLE
    .\deploy-azure.ps1 -DeployPortalCode
#>
param(
    [string]$Subscription = 'Demo Three Subscription',
    [string]$Location = 'westus3',
    [string]$ParametersFile = (Join-Path $PSScriptRoot '..\infra\main.bicepparam'),
    [string]$CatalogVersion = '1.0.0',
    [switch]$SkipCatalogImage,
    [switch]$DeployPortalCode
)

$ErrorActionPreference = 'Stop'
function Invoke-Az {
    $output = az @args
    if ($LASTEXITCODE -ne 0) { throw "az $($args -join ' ') failed with exit code $LASTEXITCODE." }
    $output
}

Invoke-Az account set --subscription $Subscription | Out-Null
Write-Host "Subscription: $(Invoke-Az account show --query name -o tsv)" -ForegroundColor Cyan

Write-Host "`n[1/3] Deploying infrastructure to $Location..." -ForegroundColor Cyan
$outputs = Invoke-Az deployment sub create `
    --name "caldova-module1-$(Get-Date -Format yyyyMMddHHmmss)" `
    --location $Location `
    --template-file (Join-Path $PSScriptRoot '..\infra\main.bicep') `
    --parameters $ParametersFile `
    --query properties.outputs -o json | ConvertFrom-Json

$rg = $outputs.resourceGroupName.value
$registry = $outputs.registryName.value
$portalApp = $outputs.portalAppName.value
$catalogApp = $outputs.catalogAppName.value

if (-not $SkipCatalogImage) {
    Write-Host "`n[2/3] Building catalogue image $CatalogVersion in $registry..." -ForegroundColor Cyan
    & (Join-Path $PSScriptRoot 'push-catalog-image.ps1') -RegistryName $registry -Version $CatalogVersion
    Invoke-Az webapp restart --name $catalogApp --resource-group $rg | Out-Null
}
else {
    Write-Host "`n[2/3] Skipped catalogue image." -ForegroundColor Yellow
}

if ($DeployPortalCode) {
    Write-Host "`n[3/3] Deploying portal code to production and staging..." -ForegroundColor Cyan
    & (Join-Path $PSScriptRoot 'zip-deploy.ps1') -AppName $portalApp -ResourceGroup $rg
    & (Join-Path $PSScriptRoot 'zip-deploy.ps1') -AppName $portalApp -ResourceGroup $rg -Slot staging
}
else {
    Write-Host "`n[3/3] Portal code not deployed (use -DeployPortalCode, or deploy from VS Code in scene 1.2)." -ForegroundColor Yellow
}

Write-Host "`nDone." -ForegroundColor Green
[pscustomobject]@{
    ResourceGroup    = $rg
    Registry         = $outputs.registryLoginServer.value
    PortalUrl        = $outputs.portalUrl.value
    PortalStagingUrl = $outputs.portalStagingUrl.value
    CatalogUrl       = $outputs.catalogUrl.value
} | Format-List

<#
.SYNOPSIS
    Scene 1.2 (CLI alternative): creates whatever is missing and deploys the portal with a single az webapp up.
.EXAMPLE
    .\deploy-webapp-up.ps1 -AppName caldova-orders-demo -ResourceGroup rg-caldova-module1
#>
param(
    [Parameter(Mandatory)][string]$AppName,
    [Parameter(Mandatory)][string]$ResourceGroup,
    [string]$Location = 'westus3',
    [string]$PlanName = "$AppName-plan",
    [string]$Sku = 'P0V3'
)

$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..\portal')
try {
    az webapp up `
        --name $AppName `
        --resource-group $ResourceGroup `
        --plan $PlanName `
        --location $Location `
        --os-type Linux `
        --runtime 'DOTNETCORE:10.0' `
        --sku $Sku
    if ($LASTEXITCODE -ne 0) { throw "az webapp up failed with exit code $LASTEXITCODE." }
}
finally {
    Pop-Location
}

// Module 1 – Launch Fast with Azure App Service.
// Creates the resource group and everything the Partner Ordering Portal (code) and Product Catalogue (container) need.
targetScope = 'subscription'

@description('Short name used as the prefix for all resources.')
@minLength(3)
@maxLength(12)
param baseName string = 'caldova'

@description('Azure region for all resources.')
param location string = 'westus3'

@description('Resource group to create or update.')
param resourceGroupName string = 'rg-${baseName}-module1'

@description('App Service plan SKU (Premium v3 is needed for deployment slots in the demo).')
param planSku string = 'P0V3'

@description('Number of App Service plan instances. Scene 1.7 scales this to 3 live.')
@minValue(1)
@maxValue(30)
param planInstanceCount int = 1

@description('Repository and tag the catalogue web app runs from in Azure Container Registry.')
param catalogImage string = 'caldova-catalog:latest'

param tags object = {
  demo: 'modernize-with-confidence'
  module: 'module1-launch-fast'
}

resource rg 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: resourceGroupName
  location: location
  tags: tags
}

module resources 'resources.bicep' = {
  name: 'module1-resources'
  scope: rg
  params: {
    baseName: baseName
    location: location
    planSku: planSku
    planInstanceCount: planInstanceCount
    catalogImage: catalogImage
    tags: tags
  }
}

output resourceGroupName string = rg.name
output planName string = resources.outputs.planName
output registryName string = resources.outputs.registryName
output registryLoginServer string = resources.outputs.registryLoginServer
output portalAppName string = resources.outputs.portalAppName
output portalUrl string = resources.outputs.portalUrl
output portalStagingUrl string = resources.outputs.portalStagingUrl
output catalogAppName string = resources.outputs.catalogAppName
output catalogUrl string = resources.outputs.catalogUrl

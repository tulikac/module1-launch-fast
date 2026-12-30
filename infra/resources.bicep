param baseName string
param location string
param planSku string
param planInstanceCount int
param catalogImage string
param tags object

// Web app and registry names must be globally unique.
var suffix = take(uniqueString(subscription().id, resourceGroup().id), 6)
var planName = 'asp-${baseName}-${suffix}'
var registryName = take('acr${replace(baseName, '-', '')}${suffix}', 50)
var portalAppName = 'app-${baseName}-portal-${suffix}'
var catalogAppName = 'app-${baseName}-catalog-${suffix}'
var acrPullRoleId = '7f951dda-4ed3-4680-a7ca-43fe172d538d'

var commonSiteConfig = {
  alwaysOn: true
  ftpsState: 'Disabled'
  minTlsVersion: '1.2'
  scmMinTlsVersion: '1.2'
  http20Enabled: true
  healthCheckPath: '/healthz'
}

resource registry 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: registryName
  location: location
  tags: tags
  sku: {
    name: 'Basic'
  }
  properties: {
    adminUserEnabled: false
  }
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: planName
  location: location
  tags: tags
  kind: 'linux'
  sku: {
    name: planSku
    capacity: planInstanceCount
  }
  properties: {
    reserved: true
  }
}

// Partner Ordering Portal – deployed as code (.NET 10 on Linux).
resource portal 'Microsoft.Web/sites@2024-04-01' = {
  name: portalAppName
  location: location
  tags: union(tags, { app: 'partner-portal' })
  kind: 'app,linux'
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: union(commonSiteConfig, {
      linuxFxVersion: 'DOTNETCORE|10.0'
      appSettings: [
        { name: 'CATALOG_URL', value: 'https://${catalog.properties.defaultHostName}' }
        { name: 'PORTAL_ENVIRONMENT_LABEL', value: 'Production' }
      ]
    })
  }
}

// PORTAL_ENVIRONMENT_LABEL stays with its slot on swap, so the staging banner never reaches production.
resource portalSlotSettings 'Microsoft.Web/sites/config@2024-04-01' = {
  parent: portal
  name: 'slotConfigNames'
  properties: {
    appSettingNames: [
      'PORTAL_ENVIRONMENT_LABEL'
    ]
  }
}

resource portalStaging 'Microsoft.Web/sites/slots@2024-04-01' = {
  parent: portal
  name: 'staging'
  location: location
  tags: union(tags, { app: 'partner-portal' })
  kind: 'app,linux'
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: union(commonSiteConfig, {
      linuxFxVersion: 'DOTNETCORE|10.0'
      appSettings: [
        { name: 'CATALOG_URL', value: 'https://${catalog.properties.defaultHostName}' }
        { name: 'PORTAL_ENVIRONMENT_LABEL', value: 'Staging' }
      ]
    })
  }
}

// Product Catalogue – deployed as a container from Azure Container Registry, pulled with the app's managed identity.
resource catalog 'Microsoft.Web/sites@2024-04-01' = {
  name: catalogAppName
  location: location
  tags: union(tags, { app: 'product-catalogue' })
  kind: 'app,linux,container'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: union(commonSiteConfig, {
      linuxFxVersion: 'DOCKER|${registry.properties.loginServer}/${catalogImage}'
      acrUseManagedIdentityCreds: true
      appSettings: [
        { name: 'WEBSITES_PORT', value: '8080' }
        { name: 'WEBSITES_ENABLE_APP_SERVICE_STORAGE', value: 'false' }
      ]
    })
  }
}

resource catalogAcrPull 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(registry.id, catalog.id, acrPullRoleId)
  scope: registry
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', acrPullRoleId)
    principalId: catalog.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

output planName string = plan.name
output registryName string = registry.name
output registryLoginServer string = registry.properties.loginServer
output portalAppName string = portal.name
output portalUrl string = 'https://${portal.properties.defaultHostName}'
output portalStagingUrl string = 'https://${portalStaging.properties.defaultHostName}'
output catalogAppName string = catalog.name
output catalogUrl string = 'https://${catalog.properties.defaultHostName}'

targetScope = 'resourceGroup'

@allowed([
  'dev'
  'test'
  'prod'
])
param environment string

param location string

@description('VNet address range. Change this if it conflicts with another network.')
param virtualNetworkAddressPrefix string

@description('Dedicated subnet for the Container Apps workload-profile environment.')
param containerAppsSubnetPrefix string

@description('Dedicated subnet delegated to PostgreSQL Flexible Server.')
param postgresqlSubnetPrefix string

@secure()
param postgresqlAdministratorPassword string

param postgresqlAdministratorLogin string = 'sugarlogadmin'
param postgresqlVersion string = '16'
param postgresqlSkuName string = 'Standard_B1ms'
param postgresqlSkuTier string = 'Burstable'
param postgresqlStorageSizeGB int = 32
param postgresqlBackupRetentionDays int = 7

@description('Container image URI. Supply it after the API image is built and pushed to ACR.')
param apiContainerImage string

param frontendOrigin string
param entraTenantId string
param entraApiClientId string
param entraAudience string
param entraInstance string

param postgresqlEntraAdminObjectId string
param postgresqlEntraAdminPrincipalName string

param apiHealthUrl string
param availabilityTestEnabled bool = false

@secure()
param alertEmail string

param availabilityAlertEnabled bool = false

// ACR names must be globally unique and use only lowercase letters and numbers.
// This deterministic name is based on this subscription and environment.
var containerRegistryName = 'acrsugarlog${uniqueString(subscription().id, environment)}'

module network './modules/network.bicep' = {
  name: 'network-${environment}'
  params: {
    environment: environment
    location: location
    virtualNetworkAddressPrefix: virtualNetworkAddressPrefix
    containerAppsSubnetPrefix: containerAppsSubnetPrefix
    postgresqlSubnetPrefix: postgresqlSubnetPrefix
  }
}

module containerAppsEnvironment './modules/container-apps-environment.bicep' = {
  name: 'container-apps-environment-${environment}'
  params: {
    environment: environment
    location: location
    infrastructureSubnetId: network.outputs.containerAppsSubnetId
    logAnalyticsWorkspaceId: monitoring.outputs.workspaceId
  }
}

module containerRegistry './modules/registry.bicep' = {
  name: 'registry-${environment}'
  params: {
    registryName: containerRegistryName
    location: location
    environment: environment
  }
}

module apiContainerApp './modules/api-container-app.bicep' = {
  name: 'api-container-app-${environment}'
  params: {
    environment: environment
    location: location
    managedEnvironmentId: containerAppsEnvironment.outputs.environmentId
    registryName: containerRegistry.outputs.registryName
    registryLoginServer: containerRegistry.outputs.loginServer
    containerImage: apiContainerImage
    frontendOrigin: frontendOrigin
    entraTenantId: entraTenantId
    entraApiClientId: entraApiClientId
    entraAudience: entraAudience
    entraInstance: entraInstance
    keyVaultName: keyVault.outputs.keyVaultName
    postgresqlServerFqdn: postgresql.outputs.serverFqdn
    postgresqlDatabaseName: postgresql.outputs.databaseName
    applicationInsightsName: monitoring.outputs.applicationInsightsName
  }
}

module postgresql './modules/postgresql.bicep' = {
  name: 'postgresql-${environment}'
  params: {
    environment: environment
    location: location
    administratorLogin: postgresqlAdministratorLogin
    administratorLoginPassword: postgresqlAdministratorPassword
    postgresVersion: postgresqlVersion
    skuName: postgresqlSkuName
    skuTier: postgresqlSkuTier
    storageSizeGB: postgresqlStorageSizeGB
    backupRetentionDays: postgresqlBackupRetentionDays
    delegatedSubnetResourceId: network.outputs.postgresqlSubnetId
    privateDnsZoneArmResourceId: network.outputs.postgresqlPrivateDnsZoneId
    entraAdminObjectId: postgresqlEntraAdminObjectId
    entraAdminPrincipalName: postgresqlEntraAdminPrincipalName
  }
}

module keyVault './modules/key-vault.bicep' = {
  name: 'key-vault-${environment}'
  params: {
    environment: environment
    location: location
  }
}

module monitoring './modules/monitoring.bicep' = {
  name: 'monitoring-${environment}'
  params: {
    environment: environment
    location: location
    apiHealthUrl: apiHealthUrl
    alertEmail: alertEmail
    availabilityAlertEnabled: availabilityAlertEnabled
    availabilityTestEnabled: availabilityTestEnabled
  }
}

output virtualNetworkId string = network.outputs.virtualNetworkId
output containerAppsSubnetId string = network.outputs.containerAppsSubnetId
output postgresqlSubnetId string = network.outputs.postgresqlSubnetId
output postgresqlPrivateDnsZoneId string = network.outputs.postgresqlPrivateDnsZoneId

output containerRegistryId string = containerRegistry.outputs.registryId
output containerRegistryName string = containerRegistry.outputs.registryName
output containerRegistryLoginServer string = containerRegistry.outputs.loginServer

output postgresqlServerId string = postgresql.outputs.serverId
output postgresqlServerName string = postgresql.outputs.serverName
output postgresqlServerFqdn string = postgresql.outputs.serverFqdn
output postgresqlDatabaseName string = postgresql.outputs.databaseName

output containerAppsEnvironmentId string = containerAppsEnvironment.outputs.environmentId
output containerAppsEnvironmentName string = containerAppsEnvironment.outputs.environmentName

output apiContainerAppId string = apiContainerApp.outputs.containerAppId
output apiContainerAppName string = apiContainerApp.outputs.containerAppName

output keyVaultId string = keyVault.outputs.keyVaultId
output keyVaultName string = keyVault.outputs.keyVaultName
output keyVaultUri string = keyVault.outputs.keyVaultUri

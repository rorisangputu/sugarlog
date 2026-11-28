param environment string
param location string

param administratorLogin string

@secure()
param administratorLoginPassword string

param postgresVersion string
param skuName string
param skuTier string
param storageSizeGB int
param backupRetentionDays int

param delegatedSubnetResourceId string
param privateDnsZoneArmResourceId string

param entraAdminObjectId string
param entraAdminPrincipalName string

var serverName = 'psql-sugarlog-${environment}-${uniqueString(subscription().id, environment)}'
var databaseName = 'sugarlog'

resource server 'Microsoft.DBforPostgreSQL/flexibleServers@2026-10-01' = {
  name: serverName
  location: location
  sku: {
    name: skuName
    tier: skuTier
  }
  properties: {
    administratorLogin: administratorLogin
    administratorLoginPassword: administratorLoginPassword
    version: postgresVersion
    storage: {
      storageSizeGB: storageSizeGB
    }
    backup: {
      backupRetentionDays: backupRetentionDays
      geoRedundantBackup: 'Disabled'
    }
    highAvailability: {
      mode: 'Disabled'
    }
    network: {
      delegatedSubnetResourceId: delegatedSubnetResourceId
      privateDnsZoneArmResourceId: privateDnsZoneArmResourceId
      publicNetworkAccess: 'Disabled'
    }
    authConfig: {
      activeDirectoryAuth: 'Enabled'
      passwordAuth: 'Enabled'
      tenantId: tenant().tenantId
    }
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource entraAdministrator 'Microsoft.DBforPostgreSQL/flexibleServers/administrators@2025-08-01' = {
  parent: server
  name: entraAdminObjectId
  properties: {
    principalName: entraAdminPrincipalName
    principalType: 'User'
    tenantId: tenant().tenantId
  }
}

resource minimumTlsVersion 'Microsoft.DBforPostgreSQL/flexibleServers/configurations@2025-08-01' = {
  parent: server
  name: 'ssl_min_protocol_version'
  properties: {
    value: 'TLSv1.2'
    source: 'user-override'
  }
}

resource database 'Microsoft.DBforPostgreSQL/flexibleServers/databases@2026-10-01' = {
  parent: server
  name: databaseName
  properties: {
    charset: 'UTF8'
    collation: 'en_US.utf8'
  }
  dependsOn: [
    entraAdministrator
  ]
}

output serverId string = server.id
output serverName string = server.name
output serverFqdn string = '${server.name}.postgres.database.azure.com'
output databaseName string = database.name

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
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource database 'Microsoft.DBforPostgreSQL/flexibleServers/databases@2026-10-01' = {
  parent: server
  name: databaseName
  properties: {
    charset: 'UTF8'
    collation: 'en_US.utf8'
  }
}

output serverId string = server.id
output serverName string = server.name
output serverFqdn string = '${server.name}.postgres.database.azure.com'
output databaseName string = database.name

param environment string
param location string
param virtualNetworkAddressPrefix string
param containerAppsSubnetPrefix string
param postgresqlSubnetPrefix string

var virtualNetworkName = 'vnet-sugarlog-${environment}-${location}'
var containerAppsSubnetName = 'snet-container-apps'
var postgresqlSubnetName = 'snet-postgresql'

// Azure PostgreSQL private-access zones must end in
// .postgres.database.azure.com. This name is separate from the server name.
var postgresqlPrivateDnsZoneName = 'sugarlog-${environment}.postgres.database.azure.com'

resource virtualNetwork 'Microsoft.Network/virtualNetworks@2024-05-01' = {
  name: virtualNetworkName
  location: location
  properties: {
    addressSpace: {
      addressPrefixes: [
        virtualNetworkAddressPrefix
      ]
    }
    subnets: [
      {
        name: containerAppsSubnetName
        properties: {
          addressPrefix: containerAppsSubnetPrefix
          delegations: [
            {
              name: 'containerAppsDelegation'
              properties: {
                serviceName: 'Microsoft.App/environments'
              }
            }
          ]
        }
      }
      {
        name: postgresqlSubnetName
        properties: {
          addressPrefix: postgresqlSubnetPrefix
          delegations: [
            {
              name: 'postgresqlDelegation'
              properties: {
                serviceName: 'Microsoft.DBforPostgreSQL/flexibleServers'
              }
            }
          ]
        }
      }
    ]
  }
}

resource postgresqlPrivateDnsZone 'Microsoft.Network/privateDnsZones@2020-06-01' = {
  name: postgresqlPrivateDnsZoneName
  location: 'global'
}

resource postgresqlPrivateDnsLink 'Microsoft.Network/privateDnsZones/virtualNetworkLinks@2020-06-01' = {
  parent: postgresqlPrivateDnsZone
  name: '${virtualNetworkName}-link'
  location: 'global'
  properties: {
    virtualNetwork: {
      id: virtualNetwork.id
    }
    registrationEnabled: false
  }
}

output virtualNetworkId string = virtualNetwork.id
output containerAppsSubnetId string = resourceId(
  'Microsoft.Network/virtualNetworks/subnets',
  virtualNetwork.name,
  containerAppsSubnetName
)
output postgresqlSubnetId string = resourceId(
  'Microsoft.Network/virtualNetworks/subnets',
  virtualNetwork.name,
  postgresqlSubnetName
)
output postgresqlPrivateDnsZoneId string = postgresqlPrivateDnsZone.id

targetScope = 'resourceGroup'

param environment string
param location string

var registryName = 'acrsugarlog${uniqueString(subscription().id, environment)}'

module registry './modules/registry.bicep' = {
  name: 'registry-${environment}'
  params: {
    registryName: registryName
    location: location
    environment: environment
  }
}

output registryId string = registry.outputs.registryId
output registryName string = registry.outputs.registryName
output loginServer string = registry.outputs.loginServer

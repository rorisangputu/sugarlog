targetScope = 'subscription'

@allowed([
  'dev'
  'test'
  'prod'
])
param environment string

param location string

var resourceGroupName = 'rg-sugarlog-${environment}-${location}'

resource resourceGroup 'Microsoft.Resources/resourceGroups@2025-04-01' = {
  name: resourceGroupName
  location: location
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

output resourceGroupName string = resourceGroup.name
output resourceGroupId string = resourceGroup.id
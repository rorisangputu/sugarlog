param environment string
param location string
param infrastructureSubnetId string

var managedEnvironmentName = 'cae-sugarlog-${environment}-${location}'

resource managedEnvironment 'Microsoft.App/managedEnvironments@2026-07-01' = {
  name: managedEnvironmentName
  location: location
  properties: {
    environmentMode: 'WorkloadProfiles'
    vnetConfiguration: {
      infrastructureSubnetId: infrastructureSubnetId
      internal: false
    }
    workloadProfiles: [
      {
        name: 'Consumption'
        workloadProfileType: 'Consumption'
      }
    ]
    zoneRedundant: false
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

output environmentId string = managedEnvironment.id
output environmentName string = managedEnvironment.name

param environment string
param location string
param infrastructureSubnetId string
param logAnalyticsWorkspaceId string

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
    appLogsConfiguration: {
      destination: 'azure-monitor'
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

resource diagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: 'diag-container-apps-${environment}'
  scope: managedEnvironment
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      {
        category: 'ContainerAppConsoleLogs'
        enabled: true
      }
      {
        category: 'ContainerAppSystemLogs'
        enabled: true
      }
    ]
    metrics: []
  }
}

output environmentId string = managedEnvironment.id
output environmentName string = managedEnvironment.name

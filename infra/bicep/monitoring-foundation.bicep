targetScope = 'resourceGroup'

param environment string
param location string
param apiHealthUrl string
param availabilityTestEnabled bool = false

@secure()
param alertEmail string

param availabilityAlertEnabled bool = false

module monitoring './modules/monitoring.bicep' = {
  name: 'monitoring-${environment}'
  params: {
    environment: environment
    location: location
    apiHealthUrl: apiHealthUrl
    availabilityTestEnabled: availabilityTestEnabled
    alertEmail: alertEmail
    availabilityAlertEnabled: availabilityAlertEnabled
  }
}

output applicationInsightsId string = monitoring.outputs.applicationInsightsId
output applicationInsightsName string = monitoring.outputs.applicationInsightsName
output workspaceId string = monitoring.outputs.workspaceId

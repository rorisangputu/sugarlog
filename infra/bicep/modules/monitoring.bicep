param environment string
param location string

param apiHealthUrl string
param availabilityTestEnabled bool = false

@secure()
param alertEmail string

param availabilityAlertEnabled bool = false

var workspaceName = 'log-sugarlog-${environment}-${uniqueString(resourceGroup().id)}'
var availabilityTestName = 'webtest-sugarlog-api-${environment}'
var applicationInsightsName = 'appi-sugarlog-${environment}-${uniqueString(resourceGroup().id)}'


resource logAnalytics 'Microsoft.OperationalInsights/workspaces@2026-03-01' = {
  name: workspaceName
  location: location

  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
    workspaceCapping: {
      dailyQuotaGb: 1
    }
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource applicationInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: applicationInsightsName
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    Flow_Type: 'Bluefield'
    Request_Source: 'rest'
    IngestionMode: 'LogAnalytics'
    WorkspaceResourceId: logAnalytics.id
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource apiAvailabilityTest 'Microsoft.Insights/webtests@2022-06-15' = {
  name: availabilityTestName
  location: location
  kind: 'standard'
  properties: {
    Name: availabilityTestName
    Description: 'Checks the Sugar Log API health endpoint.'
    Enabled: availabilityTestEnabled
    Frequency: 300
    Timeout: 30
    Kind: 'standard'
    RetryEnabled: true
    SyntheticMonitorId: availabilityTestName
    Locations: [
      {
        Id: 'emea-nl-ams-azr'
      }
    ]
    Request: {
      RequestUrl: apiHealthUrl
      HttpVerb: 'GET'
      FollowRedirects: false
      ParseDependentRequests: false
    }
    ValidationRules: {
      ExpectedHttpStatusCode: 200
      SSLCheck: true
      SSLCertRemainingLifetimeCheck: 7
    }
  }
  tags: {
    'hidden-link:${applicationInsights.id}': 'Resource'
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource opsActionGroup 'Microsoft.Insights/actionGroups@2023-01-01' = {
  name: 'ag-sugarlog-${environment}-ops'
  location: 'global'
  properties: {
    enabled: true
    groupShortName: 'SugarLogOps'
    emailReceivers: [
      {
        name: 'SugarLogAlertEmail'
        emailAddress: alertEmail
        useCommonAlertSchema: true
      }
    ]
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

resource apiAvailabilityAlert 'Microsoft.Insights/metricAlerts@2026-01-01' = {
  name: 'alert-sugarlog-api-health-${environment}'
  location: 'global'
  properties: {
    description: 'The Sugar Log API health check has failed.'
    enabled: availabilityAlertEnabled
    severity: 2
    evaluationFrequency: 'PT5M'
    windowSize: 'PT5M'
    autoMitigate: true
    scopes: [
      applicationInsights.id
      apiAvailabilityTest.id
    ]
    criteria: {
      'odata.type': 'Microsoft.Azure.Monitor.WebtestLocationAvailabilityCriteria'
      componentId: applicationInsights.id
      failedLocationCount: 1
      webTestId: apiAvailabilityTest.id
    }
    actions: [
      {
        actionGroupId: opsActionGroup.id
      }
    ]
  }
  tags: {
    application: 'sugarlog'
    environment: environment
    managedBy: 'bicep'
  }
}

output applicationInsightsId string = applicationInsights.id
output applicationInsightsName string = applicationInsights.name

output workspaceId string = logAnalytics.id

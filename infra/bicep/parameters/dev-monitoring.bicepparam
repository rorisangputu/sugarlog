using '../monitoring-foundation.bicep'

param environment = 'dev'
param location = 'southafricanorth'
param apiHealthUrl = 'https://ca-sugarlog-api-dev.lemonstone-edcbdf50.southafricanorth.azurecontainerapps.io/health'
param availabilityTestEnabled = true
param availabilityAlertEnabled = true
param alertEmail = readEnvironmentVariable('SUGARLOG_ALERT_EMAIL')

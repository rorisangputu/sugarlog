using '../workload.bicep'

param environment = 'dev'
param location = 'southafricanorth'
param virtualNetworkAddressPrefix = '10.40.0.0/16'
param containerAppsSubnetPrefix = '10.40.0.0/23'
param postgresqlSubnetPrefix = '10.40.2.0/28'
param frontendOrigin = 'http://localhost:3000'

param entraTenantId = 'd102c56d-f137-4d1f-930e-8601c9061487'
param entraApiClientId = '8e18dc54-a775-4f2e-81c5-a5b2db8e2a78'
param entraAudience = '8e18dc54-a775-4f2e-81c5-a5b2db8e2a78'
param entraInstance = 'https://sugarlogcustomersdev.ciamlogin.com/'

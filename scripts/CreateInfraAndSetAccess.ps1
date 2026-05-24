#Requires -Modules Az.Accounts, Az.Resources

<#
.SYNOPSIS
    Deploys the Azure infrastructure and assigns the Microsoft Graph User.Read.All
    application permission to the Function App's system-assigned managed identity.
#>

[CmdletBinding()]
param(
    [Parameter()]
    [string]$ResourceGroupName,

    [Parameter()]
    [string]$Location = 'westeurope'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Prompt for resource group name if not supplied
if (-not $ResourceGroupName) {
    $ResourceGroupName = Read-Host 'Enter the resource group name'
}

# Ensure the user is logged in
$context = Get-AzContext
if (-not $context) {
    Write-Host 'Not logged in to Azure. Running Connect-AzAccount...' -ForegroundColor Yellow
    Connect-AzAccount
}

# Create the resource group if it does not already exist
Write-Host "Ensuring resource group '$ResourceGroupName' exists in '$Location'..." -ForegroundColor Cyan
$rg = Get-AzResourceGroup -Name $ResourceGroupName -ErrorAction SilentlyContinue
if (-not $rg) {
    New-AzResourceGroup -Name $ResourceGroupName -Location $Location | Out-Null
    Write-Host "Resource group '$ResourceGroupName' created." -ForegroundColor Green
} else {
    Write-Host "Resource group '$ResourceGroupName' already exists." -ForegroundColor Green
}

# Deploy the Bicep template
$bicepFile = Join-Path $PSScriptRoot '..\infra\main.bicep'
Write-Host 'Deploying Bicep template...' -ForegroundColor Cyan
$deployment = New-AzResourceGroupDeployment `
    -ResourceGroupName $ResourceGroupName `
    -TemplateFile $bicepFile `
    -Verbose

if ($deployment.ProvisioningState -ne 'Succeeded') {
    Write-Error "Deployment failed with state: $($deployment.ProvisioningState)"
}

$principalId    = $deployment.Outputs['managedIdentityPrincipalId'].Value
$functionAppName = $deployment.Outputs['functionAppName'].Value
Write-Host "Deployment succeeded. Function App: $functionAppName" -ForegroundColor Green
Write-Host "Managed identity principal ID: $principalId" -ForegroundColor Green

# Print the command the Entra ID admin needs to run
$adminScriptPath = Join-Path $PSScriptRoot 'GrantGraphPermission.ps1'
Write-Host ''
Write-Host '-------------------------------------------------------------------' -ForegroundColor Yellow
Write-Host ' ACTION REQUIRED: ask your Entra ID admin to run the command below ' -ForegroundColor Yellow
Write-Host '-------------------------------------------------------------------' -ForegroundColor Yellow
Write-Host ''
Write-Host "& '$adminScriptPath' -PrincipalId '$principalId'" -ForegroundColor White
Write-Host ''

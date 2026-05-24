#Requires -Modules Az.Accounts, Az.Resources

<#
.SYNOPSIS
    Grants the Microsoft Graph User.Read.All application permission to a managed identity.

.DESCRIPTION
    This script is intended to be run by an Entra ID admin (Global Administrator or
    Privileged Role Administrator). The PrincipalId is the object ID of the
    system-assigned managed identity of the deployed Azure Function App.

    The deployer will have printed the exact command to run at the end of
    CreateInfraAndSetAccess.ps1, with the PrincipalId already filled in.

.PARAMETER PrincipalId
    The object ID of the managed identity service principal to grant the permission to.

.EXAMPLE
    .\GrantGraphPermission.ps1 -PrincipalId '00000000-0000-0000-0000-000000000000'
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$PrincipalId
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Ensure the admin is logged in
$context = Get-AzContext
if (-not $context) {
    Write-Host 'Not logged in to Azure. Running Connect-AzAccount...' -ForegroundColor Yellow
    Connect-AzAccount
}

# Assign Microsoft Graph User.Read.All application permission
# The well-known AppId for Microsoft Graph is 00000003-0000-0000-c000-000000000000
$graphAppId     = '00000003-0000-0000-c000-000000000000'
$permissionName = 'User.Read.All'

Write-Host 'Looking up Microsoft Graph service principal...' -ForegroundColor Cyan
$graphSp = Get-AzADServicePrincipal -ApplicationId $graphAppId

$appRole = $graphSp.AppRole | Where-Object { $_.Value -eq $permissionName -and $_.AllowedMemberType -contains 'Application' }
if (-not $appRole) {
    Write-Error "Could not find app role '$permissionName' on the Microsoft Graph service principal."
}

Write-Host "Checking for existing '$permissionName' assignment on principal '$PrincipalId'..." -ForegroundColor Cyan
$existing = Get-AzADServicePrincipalAppRoleAssignment -ServicePrincipalId $PrincipalId |
    Where-Object { $_.AppRoleId -eq $appRole.Id }

if ($existing) {
    Write-Host "Role '$permissionName' is already assigned. Nothing to do." -ForegroundColor Yellow
} else {
    Write-Host "Assigning '$permissionName' to principal '$PrincipalId'..." -ForegroundColor Cyan
    New-AzADServicePrincipalAppRoleAssignment `
        -ServicePrincipalId $PrincipalId `
        -ResourceId $graphSp.Id `
        -AppRoleId $appRole.Id | Out-Null
    Write-Host "Successfully assigned '$permissionName' to principal '$PrincipalId'." -ForegroundColor Green
}

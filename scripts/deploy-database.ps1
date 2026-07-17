[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$ConnectionString,

    [switch]$IncludeSeedData
)

$ErrorActionPreference = 'Stop'
$invokeSqlcmd = Get-Command Invoke-Sqlcmd -ErrorAction SilentlyContinue

if (-not $invokeSqlcmd) {
    throw 'Invoke-Sqlcmd is required. Install the SqlServer PowerShell module on the deployment agent.'
}

$scriptDirectory = Split-Path -Parent $PSCommandPath
$schemaScript = Join-Path $scriptDirectory 'database-schema.sql'
$seedScript = Join-Path $scriptDirectory 'seed-data.sql'

Invoke-Sqlcmd -ConnectionString $ConnectionString -InputFile $schemaScript

if ($IncludeSeedData) {
    Invoke-Sqlcmd -ConnectionString $ConnectionString -InputFile $seedScript
}

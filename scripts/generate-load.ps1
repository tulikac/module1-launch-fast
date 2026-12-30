#Requires -Version 7.0
<#
.SYNOPSIS
    Scene 1.7: sends requests to the portal and shows how they were spread across instances.
.DESCRIPTION
    Each request is sent without cookies, so ARR affinity does not pin it to one instance. The portal returns
    the serving instance in the X-Caldova-Instance response header.
.EXAMPLE
    .\generate-load.ps1 -Url https://caldova-orders-demo.azurewebsites.net -Requests 300 -Concurrency 20
#>
param(
    [Parameter(Mandatory)][uri]$Url,
    [ValidateRange(1, 100000)][int]$Requests = 200,
    [ValidateRange(1, 100)][int]$Concurrency = 10,
    [string]$Path = '/Products'
)

$ErrorActionPreference = 'Stop'
$target = [uri]::new($Url, $Path)
Write-Host "Sending $Requests requests to $target with concurrency $Concurrency..."

$results = 1..$Requests | ForEach-Object -ThrottleLimit $Concurrency -Parallel {
    try {
        $response = Invoke-WebRequest -Uri $using:target -Method Get -TimeoutSec 30 -SkipHttpErrorCheck
        [pscustomobject]@{ Instance = "$($response.Headers['X-Caldova-Instance'])"; Status = [int]$response.StatusCode }
    }
    catch {
        [pscustomobject]@{ Instance = '(error)'; Status = 0 }
    }
}

$results | Group-Object Instance | Sort-Object Count -Descending |
    Select-Object @{ n = 'Instance'; e = { $_.Name } }, Count,
                  @{ n = 'Share'; e = { '{0:P0}' -f ($_.Count / $Requests) } } |
    Format-Table -AutoSize

$failed = @($results | Where-Object { $_.Status -lt 200 -or $_.Status -ge 400 }).Count
Write-Host "Done. Non-success responses: $failed"

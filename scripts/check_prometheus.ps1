$ErrorActionPreference = 'Stop'
$uri = 'http://localhost:9090/api/v1/query?query=up'

Write-Host "GET $uri"
try {
    $response = Invoke-RestMethod -Uri $uri -Method Get -TimeoutSec 10
} catch {
    Write-Error "Prometheus API недоступен: $_"
    exit 1
}

if ($response.status -ne 'success') {
    Write-Error "Prometheus вернул status=$($response.status)"
    exit 1
}

$results = @($response.data.result)
if ($results.Count -eq 0) {
    Write-Error 'Нет метрик up (targets не сконфигурированы?)'
    exit 1
}

$failed = @()
foreach ($item in $results) {
    $job = $item.metric.job
    $instance = $item.metric.instance
    $value = [double]$item.value[1]
    Write-Host ("  job={0} instance={1} up={2}" -f $job, $instance, $value)
    if ($value -ne 1) {
        $failed += "$job/$instance"
    }
}

if ($failed.Count -gt 0) {
    Write-Error ("Targets DOWN: {0}" -f ($failed -join ', '))
    exit 1
}

Write-Host 'Все targets UP (up == 1).'
exit 0

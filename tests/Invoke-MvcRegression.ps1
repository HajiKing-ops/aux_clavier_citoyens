[CmdletBinding()]
param(
    [switch]$Browser,
    [string]$Artifacts
)

$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
$project = 'akc-mvc-' + [guid]::NewGuid().ToString('N').Substring(0, 8)
$testDir = Join-Path ([IO.Path]::GetTempPath()) $project
$null = New-Item -ItemType Directory -Path $testDir
$testEnv = Join-Path $testDir 'test.env'
$stack = @('-p', $project, '--env-file', '.env', '--env-file', $testEnv)
$keys = @('MARIADB_ROOT_PASSWORD', 'MARIADB_PASSWORD', 'JWT_KEY', 'MARIADB_DATABASE',
          'MARIADB_USER', 'JWT_ISSUER', 'JWT_AUDIENCE', 'JWT_EXPIRE_MINUTES', 'API_HOST_PORT')
$previous = @{}

try {
    # Give fixture settings precedence over existing shell configuration.
    foreach ($key in $keys) {
        $previous[$key] = [Environment]::GetEnvironmentVariable($key, 'Process')
        Remove-Item -LiteralPath "Env:$key" -ErrorAction SilentlyContinue
    }

    $listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
    $listener.Start()
    try { $port = $listener.LocalEndpoint.Port }
    finally { $listener.Stop() }

    $values = foreach ($key in 'MARIADB_ROOT_PASSWORD', 'MARIADB_PASSWORD', 'JWT_KEY') {
        "$key=$([Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32)))"
    }
    $values + "API_HOST_PORT=$port" + 'MARIADB_DATABASE=akcmvctest' + 'MARIADB_USER=akcmvctest' |
        Set-Content -LiteralPath $testEnv -Encoding utf8

    docker compose @stack config --quiet
    if ($LASTEXITCODE) { throw 'Compose configuration check failed.' }
    docker compose @stack up --build -d --wait --wait-timeout 120
    if ($LASTEXITCODE) { throw 'The disposable Compose project did not start.' }

    $flags = @()
    if ($Browser) {
        $flags += '--browser'
        if (!$Artifacts) { $Artifacts = Join-Path $testDir 'captures' }
        $flags += @('--artifacts', $Artifacts)
    }

    python -B -X utf8 (Join-Path $PSScriptRoot 'mvc_regression.py') $project $testEnv "http://127.0.0.1:$port" @flags
    if ($LASTEXITCODE) { throw 'The regression suite failed.' }
    if ($Browser) { Write-Output "Browser captures: $Artifacts" }
}
finally {
    if (Test-Path -LiteralPath $testEnv) {
        # Only the containers and volume created by this invocation are selected.
        docker compose @stack down --volumes
        $cleanupFailed = $LASTEXITCODE -ne 0
        if (!$cleanupFailed) { Remove-Item -LiteralPath $testEnv }
    }
    foreach ($key in $previous.Keys) {
        if ($null -ne $previous[$key]) { Set-Item -LiteralPath "Env:$key" -Value $previous[$key] }
    }
    Pop-Location
    if ($cleanupFailed) { throw "Compose cleanup failed for test project $project." }
}

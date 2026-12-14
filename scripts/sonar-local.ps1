# Локальний аналіз у SonarQube з Windows (PowerShell).
# Використання: $env:SONAR_TOKEN="squ_xxx"; .\scripts\sonar-local.ps1
if (-not $env:SONAR_TOKEN) { throw "Вкажіть змінну SONAR_TOKEN" }
$hostUrl = if ($env:SONAR_HOST_URL) { $env:SONAR_HOST_URL } else { "http://host.docker.internal:9000" }
$src = (Get-Location).Path
docker run --rm -v "${src}:/src" -w /src -e SONAR_TOKEN -e "SONAR_HOST_URL=$hostUrl" `
  mcr.microsoft.com/dotnet/sdk:10.0 bash /src/scripts/sonar-local.inner.sh

#!/usr/bin/env bash
# Локальний аналіз проєкту в SonarQube (запуск у контейнері .NET SDK).
# Використання: SONAR_TOKEN=squ_xxx ./scripts/sonar-local.sh
set -euo pipefail
: "${SONAR_TOKEN:?Вкажіть SONAR_TOKEN}"
SONAR_HOST_URL="${SONAR_HOST_URL:-http://host.docker.internal:9000}"

docker run --rm -v "$(pwd):/src" -w /src \
  -e SONAR_TOKEN -e SONAR_HOST_URL \
  mcr.microsoft.com/dotnet/sdk:10.0 bash -c '
    set -e
    apt-get update -qq && apt-get install -y -qq openjdk-17-jre-headless >/dev/null
    dotnet tool install --global dotnet-sonarscanner >/dev/null
    export PATH="$PATH:/root/.dotnet/tools"
    dotnet sonarscanner begin /k:"LibraryHub" /n:"LibraryHub" \
      /d:sonar.host.url="$SONAR_HOST_URL" /d:sonar.token="$SONAR_TOKEN" \
      /d:sonar.cs.opencover.reportsPaths="**/TestResults/**/coverage.opencover.xml" \
      /d:sonar.cs.vstest.reportsPaths="**/TestResults/*.trx" \
      /d:sonar.qualitygate.wait=true
    dotnet build LibraryHub.slnx -c Release
    dotnet test LibraryHub.slnx -c Release --no-build --logger trx \
      --results-directory TestResults --collect:"XPlat Code Coverage" \
      --settings coverlet.runsettings
    dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"
  '

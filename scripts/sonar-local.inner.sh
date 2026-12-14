#!/usr/bin/env bash
set -e
apt-get update -qq && apt-get install -y -qq openjdk-17-jre-headless >/dev/null
dotnet tool install --global dotnet-sonarscanner >/dev/null
export PATH="$PATH:/root/.dotnet/tools"
dotnet sonarscanner begin /k:"LibraryHub" /n:"LibraryHub" /v:"${APP_VERSION:-1.0}" \
  /d:sonar.host.url="$SONAR_HOST_URL" /d:sonar.token="$SONAR_TOKEN" \
  /d:sonar.cs.opencover.reportsPaths="**/TestResults/**/coverage.opencover.xml" \
  /d:sonar.cs.vstest.reportsPaths="**/TestResults/*.trx" \
  /d:sonar.qualitygate.wait=true
rm -rf TestResults tests/*/TestResults
dotnet build LibraryHub.slnx -c Release
dotnet test LibraryHub.slnx -c Release --no-build --logger trx \
  --results-directory TestResults --collect:"XPlat Code Coverage" \
  --settings coverlet.runsettings
dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"

# ---------- Етап 1: збирання ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Спочатку копіюємо лише файли проєктів, щоб кешувати restore
COPY src/LibraryHub.Api/LibraryHub.Api.csproj src/LibraryHub.Api/
RUN dotnet restore src/LibraryHub.Api/LibraryHub.Api.csproj

COPY src/ src/
RUN dotnet publish src/LibraryHub.Api/LibraryHub.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- Етап 2: виконання ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ARG APP_VERSION=dev
ENV APP_VERSION=${APP_VERSION} \
    ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .

# Запуск від непривілейованого користувача (вимога SonarQube / Docker best practices)
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "LibraryHub.Api.dll"]

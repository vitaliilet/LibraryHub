# LibraryHub — розгортання ІС на C# з використанням SonarQube

Курсова робота з дисципліни «Розгортання інформаційних систем».
Інформаційна система обліку фонду бібліотеки (ASP.NET Core 10 Web API + PostgreSQL)
з конвеєром CI/CD: **GitHub Actions → SonarQube (Quality Gate) → Docker Hub → Docker Compose + NGINX**.

## Структура
```
src/LibraryHub.Api        — Web API (контролери, сервіси, EF Core)
tests/LibraryHub.Tests    — модульні та інтеграційні тести (xUnit, coverlet)
Dockerfile                — багатоетапне збирання образу
docker-compose.yml        — робоче середовище: db + api + nginx
docker-compose.sonar.yml  — сервер SonarQube + PostgreSQL
nginx/nginx.conf          — reverse proxy
.github/workflows/ci-cd.yml — конвеєр CI/CD
scripts/sonar-local.*     — локальний аналіз у SonarQube
```

## Швидкий старт
```bash
docker compose up -d --build          # застосунок на http://localhost:8080
curl http://localhost:8080/health      # Healthy
curl http://localhost:8080/api/books
```

## SonarQube локально
```bash
docker compose -p libraryhub-sonar -f docker-compose.sonar.yml up -d   # http://localhost:9000 (admin/admin)
# My Account → Security → Generate Token (тип Global Analysis Token)
SONAR_TOKEN=squ_xxx ./scripts/sonar-local.sh
```
На Linux-хості перед запуском SonarQube: `sudo sysctl -w vm.max_map_count=524288`.

## Секрети GitHub Actions
| Секрет | Призначення |
|---|---|
| `SONAR_HOST_URL` | адреса сервера SonarQube, доступна з runner |
| `SONAR_TOKEN` | токен аналізу SonarQube |
| `DOCKERHUB_USERNAME`, `DOCKERHUB_TOKEN` | публікація образу в Docker Hub |
| `DB_PASSWORD` | пароль PostgreSQL на сервері розгортання |

## API
| Метод | Шлях | Опис |
|---|---|---|
| GET | /api/books?search= | список/пошук книг |
| POST | /api/books | додати книгу (перевірка ISBN-13) |
| DELETE | /api/books/{id} | видалити книгу без активних видач |
| GET/POST | /api/readers | читачі |
| POST | /api/readers/{id}/block | заблокувати читача |
| POST | /api/loans | видати книгу |
| POST | /api/loans/{id}/return | повернути книгу (розрахунок штрафу) |
| GET | /api/loans/overdue | прострочені видачі |
| GET | /health, /api/version, /openapi/v1.json | службові |

# MyMes

MES-systeem met een Web API, een WebApp (Blazor Server) en een background service.

## Projecten

| Project                    | Omschrijving                                             |
| -------------------------- | -------------------------------------------------------- |
| `MyMes.Domain`             | Centraal: entities, DTO's en de mapper (geen duplicaten) |
| `MyMes.Infrastructure`     | EF Core: DbContext, repositories, migrations             |
| `MyMes.Core`               | Business logic (services)                                |
| `MyMes.Api`                | Web API                                                  |
| `MyMes.BackgroundServices` | Background worker (verwerkt de `ExternalMessagesQues`)   |
| `MyMes.WebApp`             | Blazor Server webapplicatie                              |

## Architectuur (afhankelijkheden)

```
MyMes.Domain          ← de basis (entities + DTO's + mapper)
      ↑
MyMes.Infrastructure  ←→  MyMes.Core  ←  MyMes.Api
      ↑                        ↑
MyMes.BackgroundServices       (Core gebruikt Domain + Infrastructure)
MyMes.WebApp  →  MyMes.Domain
```

- `MyMes.Domain` → geen project-referenties
- `MyMes.Infrastructure` → `Domain`
- `MyMes.Core` → `Domain` + `Infrastructure`
- `MyMes.Api` → `Domain` + `Core` + `Infrastructure`
- `MyMes.BackgroundServices` → `Domain` + `Infrastructure`
- `MyMes.WebApp` → `Domain`

## Vereisten

- **.NET 10 SDK**
- **Docker Desktop** (voor SQL Server en/of de containers)

## Database

- SQL Server, database **`MyMesDB`**
- Migraties draaien **automatisch** bij opstart van de API (`Database.MigrateAsync()`)
- Connection string komt uit de environment variable **`ConnectionStrings__DefaultConnection`**

## Lokaal draaien

### Optie A — SQL in Docker, apps met `dotnet run`

1. Start SQL Server:
   ```powershell
   docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Wachtwoord12" -p 1433:1433 --name mymes-sql -d mcr.microsoft.com/mssql/server:2022-latest
   ```
2. Start de API / background / webapp vanuit Visual Studio of met `dotnet run`.

### Optie B — alles in Docker

1. Pas `.env` aan (SQL-IP + wachtwoord).
2. Bouw en start:
   ```powershell
   docker compose up -d --build
   ```

## Docker (per service)

| Bestand                         | Wat het draait                          |
| ------------------------------- | --------------------------------------- |
| `docker-compose.yml`            | alles samen (api + background + webapp) |
| `docker-compose.api.yml`        | alleen de API                           |
| `docker-compose.background.yml` | alleen de background service            |
| `docker-compose.web.yml`        | alleen de WebApp                        |

### `.env` (pas hier per omgeving aan)

```env
SQL_SERVER=host.docker.internal      # lokaal: host.docker.internal, deploy: IP van de SQL-server
MSSQL_SA_PASSWORD=Wachtwoord12       # SQL wachtwoord
API_BASE_URL=http://api:8080         # lokaal; deploy: http://<IP-van-de-API>:8080
```

### Commando's

```powershell
# Alles samen
docker compose up -d --build

# Eén specifieke service
docker compose -f docker-compose.api.yml up -d --build
docker compose -f docker-compose.background.yml up -d --build
docker compose -f docker-compose.web.yml up -d --build
```

## Poorten

| Service    | URL                                                            |
| ---------- | -------------------------------------------------------------- |
| API        | http://localhost:8080 (Swagger: http://localhost:8080/swagger) |
| WebApp     | http://localhost:5000                                          |
| SQL Server | localhost:1433                                                 |

## Seed-data

Om testdata in de queue te zetten, draai je `seed_external_messages_que.sql`:

```powershell
Get-Content seed_external_messages_que.sql -Raw | docker exec -i mymes-sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Dikkie_12!@" -C -d MyMesDB
```

Dit vult 300 items in `ExternalMessagesQues` en 1 rij settings in `ExternalMessagesQueSettings`.

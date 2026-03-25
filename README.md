# TaskFlow+ (TaskFlow+)

Backend:
- ASP.NET Core Web API (.NET 7+)
- SQL Server + Entity Framework Core (code-first)

Secondary service:
- FastAPI microservice (Python) that predicts task `priority` from the `deadline`

Communication:
- REST (`POST http://localhost:8000/predict`)

## Requirements

- .NET 7 SDK+
- SQL Server (local or Docker)
- Python 3.10+ (for the FastAPI service)

## Configure

### 1) SQL Server connection

Update `src/TaskFlowPlus.Api/appsettings.json`:
- `ConnectionStrings:TaskFlow`

Or pass environment variables:
- `ConnectionStrings__TaskFlow`

### 2) JWT

`src/TaskFlowPlus.Api/appsettings.json` uses a **base64-encoded** secret under:
- `Jwt:Secret`

Auth demo credentials:
- Username: `admin`
- Password: `admin`

## Local Run (without Docker)

### 1) Start Python FastAPI

```powershell
cd python/taskflow_plus_predictor
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
uvicorn main:app --host 0.0.0.0 --port 8000
```

### 2) Start SQL Server

- Ensure SQL Server is running
- Create an empty database named `TaskFlowPlus` (or update connection string)

### 3) Run EF Core migrations

From repo root:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project src/TaskFlowPlus.Infrastructure --startup-project src/TaskFlowPlus.Api
dotnet ef database update --project src/TaskFlowPlus.Infrastructure --startup-project src/TaskFlowPlus.Api
```

Note: the API also calls `Database.EnsureCreated()` on startup so the app can boot even if you haven't created migrations yet. For production, prefer migrations.

### 4) Run .NET API

```powershell
cd src/TaskFlowPlus.Api
dotnet run
```

API URL:
- `https://localhost:{port}/swagger` (Swagger)

## Docker Run (recommended)

1. From repo root:

```powershell
docker compose up --build
```

2. API:
- `http://localhost:8080/swagger`

## Get a JWT token

```http
POST /auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin"
}
```

Use the returned `accessToken` as:
- `Authorization: Bearer {token}`

## Task endpoints

- `POST /tasks`
- `GET /tasks`
- `GET /tasks/{id}`
- `PUT /tasks/{id}`
- `DELETE /tasks/{id}`

The API computes `priority` by calling the Python service before saving.


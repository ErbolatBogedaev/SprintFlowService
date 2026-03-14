# SprintFlow Task API

A custom ASP.NET Core Web API version of the midterm **Task Management System** microservice.

## What was changed to make it look different
- New project name: **SprintFlow Task API**
- Different folder structure: `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`
- Custom Swagger title, branding, CSS and JavaScript
- Different seeded tasks and more styled API responses
- XML comments added for nicer Swagger descriptions
- Summary response extended with open/completed counters

## Assignment requirements covered
- Abstract base class `BaseTask`
- `Id` and `CreatedAt` are set only during object creation
- Derived classes `BugReportTask` and `FeatureRequestTask`
- Delegate + `OnTaskCompleted` event
- Static `TaskFilterService` using LINQ
- `TasksController`
- DI with `ITaskRepository`
- In-memory repository
- Dockerfile with multi-stage build
- `docker-compose.yml`
- Text explanation for future `NotificationService`

## Run locally
```bash
dotnet restore
dotnet build
dotnet run
```

Swagger:
- `http://localhost:5074/swagger`
- or `https://localhost:7168/swagger`

## Docker
```bash
docker compose up --build
```

## Main endpoints
```http
GET /api/tasks
GET /api/tasks/summary
POST /api/tasks/bug
POST /api/tasks/feature
PUT /api/tasks/{id}/complete
```

## Sample JSON for bug
```json
{
  "title": "Mobile menu blocks screen",
  "severityLevel": 3
}
```

## Sample JSON for feature
```json
{
  "title": "Add team workload widget",
  "estimatedHours": 18
}
```

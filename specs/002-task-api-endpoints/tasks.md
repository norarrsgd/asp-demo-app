````markdown
# Tasks: Task API Endpoints

**Feature**: Task API Endpoints
**Feature dir**: /Users/norarriesgado/Documents/github/demo-app/specs/002-task-api-endpoints
**Scope**: API-only (no UI). Tests are deferred per request (see Complexity Tracking).

## Execution notes
- Follow TDD normally, but tests are intentionally deferred for this run per the user's instruction. Tasks that would normally be test tasks are marked as DEFERRED.
- Migration strategy: Manual SQL scripts will be added under `/Users/norarriesgado/Documents/github/demo-app/features/task/migrations/` and must be applied manually.
- All API routes must be mounted under the `/api/` prefix.

Format: `[ID] [P?] Description (file paths absolute)`

---

## Phase 3.1: Setup (must complete before implementation)

- [ ] T001 Initialize feature project skeleton
  - Create folder: /Users/norarriesgado/Documents/github/demo-app/features/task/
  - Create project file: /Users/norarriesgado/Documents/github/demo-app/features/task/Task.Api.csproj (use SDK style, target net9.0)
  - Create minimal files:
    - /Users/norarriesgado/Documents/github/demo-app/features/task/Program.cs
    - /Users/norarriesgado/Documents/github/demo-app/features/task/GlobalUsings.cs
    - /Users/norarriesgado/Documents/github/demo-app/features/task/appsettings.json
    - Subfolders: Endpoints/, Models/, Services/, Services/Interface/, Migrations/
  - Dependency notes: Project must reference `/Users/norarriesgado/Documents/github/demo-app/common/Common.csproj`, `/Users/norarriesgado/Documents/github/demo-app/models/Models.csproj`, and `/Users/norarriesgado/Documents/github/demo-app/repository/Repository.csproj`.

- [ ] T002 Add NuGet package references (can be run in parallel) [P]
  - Add to Task.Api.csproj: Dapper, Npgsql, Microsoft.AspNetCore.Authentication.JwtBearer, Microsoft.Extensions.Configuration.Binder, Swashbuckle.AspNetCore (optional for Swagger)
  - Files: /Users/norarriesgado/Documents/github/demo-app/features/task/Task.Api.csproj
  - Command example (manual): run in feature folder: `dotnet add package Dapper` etc.

- [ ] T003 Create migrations folder and initial manual SQL script
  - Create folder: /Users/norarriesgado/Documents/github/demo-app/features/task/migrations/
  - Create initial script: /Users/norarriesgado/Documents/github/demo-app/features/task/migrations/001_create_tasks_table.sql
  - Script must create `tasks` table with columns: id uuid primary key, title varchar(200) not null, content text, status varchar(20) not null default 'New', created_at timestamp not null default now(), updated_at timestamp not null default now(), is_deleted boolean not null default false, version int not null default 1
  - Note: Manual migration strategy — record this script in deployment runbook and apply via psql or migration runner during deploy.

---

## Phase 3.3: Core Implementation (models → services → endpoints)

- [ ] T004 Create domain model (feature-scoped) — inherits BaseEntity [P]
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Models/TaskEntity.cs
  - Content: record/class named `TaskEntity` that inherits from the shared `BaseEntity` (located at /Users/norarriesgado/Documents/github/demo-app/models/BaseEntity.cs). Fields: Title (string, max 200), Content (string, max 5000), Status (enum TaskStatus), IsDeleted (bool), Version (int).

- [ ] T005 Create Status enum and DTOs [P]
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Models/TaskStatus.cs (enum: New, InProgress, Done)
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Models/TaskDtos.cs
    - `CreateTaskRequest` (Title, Content?, Status? default New)
    - `UpdateTaskRequest` (full Task payload for PUT: Title, Content, Status, Version)
    - `TaskResponse` (Id, Title, Content, Status, CreatedAt, UpdatedAt, Version)

- [ ] T006 Create repository interface and Dapper implementation
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Services/Interface/ITaskRepository.cs
    - Methods: Task<Guid> CreateAsync(TaskEntity task), Task<TaskEntity?> GetByIdAsync(Guid id), Task<IEnumerable<TaskEntity>> ListAsync(int page, int pageSize, string? status), Task<bool> UpdateAsync(TaskEntity task, int expectedVersion), Task<bool> SoftDeleteAsync(Guid id)
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Services/TaskRepository.cs
    - Use Dapper with injected `IDbConnection` (Npgsql). Respect `is_deleted = false` for reads; implement version check for updates: UPDATE ... WHERE id=@id AND version=@expectedVersion; return success boolean.

- [ ] T007 Create service layer (business logic)
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Services/TaskService.cs
  - Methods: CreateAsync(CreateTaskRequest), UpdateAsync(Guid id, UpdateTaskRequest), DeleteAsync(Guid id), ListAsync(page,pageSize,status)
  - Responsibility: map DTOs → entity, enforce validation rules (Title non-empty, lengths), set audit timestamps, handle errors from repository (version mismatch → conflict)

- [ ] T008 Implement API endpoints (Minimal APIs) under `/api/` prefix
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Endpoints/TaskEndpoints.cs
  - Register endpoints in Program.cs under `/api/tasks`:
    - POST /api/tasks → creates task, returns 201 with TaskResponse
    - PUT /api/tasks/{id} → full replace; client must send `Version` for optimistic concurrency; on version mismatch return 409 Conflict
    - DELETE /api/tasks/{id} → soft-delete (set is_deleted=true) and return 204
    - GET /api/tasks → list with optional query params: page (default 1), pageSize (default 20), status (optional)
  - Ensure endpoints require Authorization (JWT) per spec.

- [ ] T009 Program wiring: DI, DB, Auth, Logging
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Program.cs
  - Register: ITaskRepository/TaskRepository, TaskService, `IDbConnection` factory scoped per request using Npgsql with connection string from appsettings.json, AddAuthentication(JwtBearer), AddAuthorization, configure logging.

- [ ] T010 Add mapping helpers
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Services/TaskMappers.cs
  - Map between TaskEntity and TaskResponse/DTOs.

---

## Phase 3.4: Integration & Ops

- [ ] T011 Add manual migration script to repo and document apply steps
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/migrations/001_create_tasks_table.sql (already created in T003)
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/MIGRATIONS_README.md — describe how to apply script via psql or CI.

- [ ] T012 Healthcheck, logging, and observability
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Endpoints/HealthEndpoints.cs
  - Add simple `/api/health` endpoint that verifies DB connectivity (open a connection and run SELECT 1)
  - Ensure structured logging (use ILogger) and do not log sensitive info.

- [ ] T013 Update quickstart and readme
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/README.md
  - Include steps: apply migrations, run `dotnet run`, obtain JWT from Auth API, exercise endpoints (examples from specs/002-task-api-endpoints/quickstart.md)

---

## Phase 3.5: Polish & Deferred items

- [ ] T014 [DEFERRED] Add contract tests for each endpoint (deferred per request)
  - Intended files (deferred): /Users/norarriesgado/Documents/github/demo-app/tests/contract/test_tasks_*.cs

- [ ] T015 [DEFERRED] Add integration tests for end-to-end flows (deferred per request)

- [ ] T016 Polish: API documentation and Swagger
  - File: /Users/norarriesgado/Documents/github/demo-app/features/task/Program.cs (enable swagger in dev only)
  - Ensure example responses match `specs/002-task-api-endpoints/contracts/openapi.yaml`.

---

## Parallel execution suggestions
- Can run in parallel (different files, no dependency): T002 (packages) [P], T003 (create migration script) [P], T005 (enums & DTOs) [P], T004 (entity) [P].
- Sequential: Repository (T006) must be done before Service (T007) and Endpoints (T008).

## Task IDs and dependencies (summary)
- T001 → T002, T003
- T002 → T004,T005 (packages needed to compile)
- T004,T005 → T006 → T007 → T008
- T008 → T009 (Program wiring concurrent with endpoint implementation but must be committed before run)
- T011 → T009 (migrations must be applied before first run)

---

## How to run (manual steps after implementation)
1. Apply SQL: psql <connection-string> -f /Users/norarriesgado/Documents/github/demo-app/features/task/migrations/001_create_tasks_table.sql
2. Start Auth API (to issue JWT) and note token
3. Start Task API:
   cd /Users/norarriesgado/Documents/github/demo-app/features/task
   dotnet run
4. Exercise endpoints under `/api/tasks` with Authorization header

````

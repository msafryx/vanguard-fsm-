## VanguardFSM — Production Microservices Architecture

### 1) System purpose (inferred)
VanguardFSM is a **Facility Management System** with a dispatcher/admin workflow and a worker workflow:

- **Dispatcher**: views incoming service requests/tasks, updates task lifecycle (kanban), assigns tasks to workers, and sees worker proximity suggestions (geo dispatch).
- **Worker**: receives assignment notifications in real time and updates/finishes assigned work.

### 2) Technologies detected (original) and retained
- **Backend**: ASP.NET Core (C#), .NET \(net10.0\), REST controllers
- **Frontend**: Blazor Server (interactive server components), Bootstrap, Leaflet map integration
- **Mobile**: .NET project under `apps/mobile` (retained; not containerized here)
- **Database**: Microsoft SQL Server via Entity Framework Core (with NetTopologySuite for spatial data)
- **Real-time**: SignalR

This transformation keeps the stack and standards the same \(ASP.NET Core + EF Core + SQL Server + SignalR\) while restructuring into a production-ready microservices monorepo.

### 3) Target architecture (implemented)
The system is now split into **independently deployable services**, each with its own database and a shared API contract layer.

#### Services
- **api-gateway** (`services/gateway`)
  - Single entrypoint for all client traffic
  - Central JWT authentication enforcement
  - Basic global rate limiting
  - Reverse proxy routing to internal services (REST + SignalR)

- **auth-service** (`services/auth-service`)
  - Issues JWT tokens (login)
  - Own database (`mssql-auth`) for auth users

- **user-service** (`services/user-service`)
  - User/worker directory and worker availability/location
  - Own database (`mssql-user`)

- **maintenance-service** (`services/maintenance-service`)
  - “Dispatch” domain: tasks/service requests lifecycle, assignment, status changes, work completion
  - Own database (`mssql-maintenance`)
  - REST calls to `user-service` for worker availability/location
  - Publishes domain events (Redis Pub/Sub) for assignment/completion

- **notification-service** (`services/notification-service`)
  - SignalR hub for real-time client notifications
  - Subscribes to Redis Pub/Sub topics and broadcasts to clients

- **facility-service** (`services/facility-service`) **(stubbed)**
  - Placeholder service boundary for facility inventory, assets, locations, etc.
  - Own database (`mssql-facility`)

- **booking-service** (`services/booking-service`) **(stubbed)**
  - Placeholder service boundary for booking/reservations
  - Own database (`mssql-booking`)
  - Redis ready for booking events

> `maintenance-service`, `facility-service`, `booking-service` are structured for full domain migration; only the currently present domain logic (dispatch/tasks/auth/users/notifications) is migrated end-to-end.

### 4) Repository structure
```
apps/
  web/                       # Blazor Server frontend (client)
  mobile/                    # Mobile project (retained)

services/
  gateway/                   # API gateway (YARP)
  auth-service/              # JWT auth
  user-service/              # Users/workers + locations
  maintenance-service/       # Tasks/dispatch domain
  notification-service/      # SignalR + Redis bridge
  facility-service/          # Stub boundary
  booking-service/           # Stub boundary
  legacy-monolith-api/       # Original API project (retained as reference)

shared/
  types/
    VanguardFSM.Shared/      # Shared DTOs/enums (TaskItem, User, LoginRequest, etc.)
  ui/
    VanguardFSM.RazorLib/    # Shared Blazor components (login form, etc.)
  utils/                     # Reserved for shared utilities
  config/                    # Reserved for shared configuration templates

infrastructure/
  docker/                    # Reserved for infra assets
  nginx/                     # Reserved for edge routing
  scripts/                   # Reserved for operational scripts
```

### 5) Service-to-service communication
#### REST (primary)
- `maintenance-service` calls `user-service` via HTTP to fetch available workers and apply spatial filtering:
  - `GET /api/users/workers/available`

#### Event-driven (optional, implemented)
- Redis Pub/Sub topics:
  - `task.assigned` — emitted by `maintenance-service`
  - `task.completed` — emitted by `maintenance-service`
- `notification-service` subscribes and broadcasts over SignalR:
  - `NewTaskAssigned`
  - `TaskCompleted`

### 6) API Gateway routing contract
All clients **must call only the gateway**:

- **Auth**
  - `POST /api/auth/login` → `auth-service`
- **Users**
  - `GET /api/users/...` → `user-service`
- **Dispatch/Tasks**
  - `GET /api/dispatch/tasks` → `maintenance-service`
  - `PUT /api/dispatch/update-status/{id}` → `maintenance-service`
  - `POST /api/dispatch/assign-task/{taskId}/{workerId}` → `maintenance-service`
  - `POST /api/dispatch/accept-task/{taskId}` → `maintenance-service`
  - `POST /api/dispatch/update-work/{taskId}` → `maintenance-service`
  - `GET /api/dispatch/suggest-workers/{taskId}/{radiusMeters}` → `maintenance-service` (calls `user-service`)
- **SignalR**
  - `/notificationHub` → `notification-service` (proxied through gateway)
- **Future boundaries**
  - `GET /api/facilities` → `facility-service` (stub)
  - `GET /api/bookings` → `booking-service` (stub)

### 7) Database design and isolation
Each service owns its own database instance/container in local development:

- `auth-service` → `mssql-auth` (DB: `VanguardAuthDb`)
- `user-service` → `mssql-user` (DB: `VanguardUserDb`)
- `maintenance-service` → `mssql-maintenance` (DB: `VanguardMaintenanceDb`)
- `facility-service` → `mssql-facility` (DB: `VanguardFacilityDb`)
- `booking-service` → `mssql-booking` (DB: `VanguardBookingDb`)

Spatial data is retained using **NetTopologySuite**.

> For local bootstrap simplicity, services call `Database.EnsureCreated()` at startup. For production, replace with migrations + CI/CD schema management per service.

### 8) Environment management
#### Root environment file
- Copy `/.env.example` → `/.env` and customize:
  - `MSSQL_SA_PASSWORD`
  - `JWT_KEY`

#### Per-service examples
Each service contains a `.env.example` showing the exact variable names used by ASP.NET Core configuration binding.

Common variables:
- `ASPNETCORE_ENVIRONMENT`
- `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`
- `ConnectionStrings__<ServiceDb>`
- `ConnectionStrings__Redis` (where applicable)

### 9) Local run (Docker Compose)
Prerequisites:
- Docker Engine + Docker Compose v2

Run:
```bash
cp .env.example .env
DOCKER_HOST=unix:///var/run/docker.sock docker compose up -d --build
```

Access:
- **Gateway**: `http://localhost:8080`
- **Web app**: `http://localhost:8081`
- **Redis**: `localhost:6379`
- **SQL Server containers**: `localhost:14331` … `14335`

Smoke test:
```bash
curl -fsS http://localhost:8080/health
curl -fsS -X POST http://localhost:8080/api/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"username":"Admin","password":"password"}'
```

### 10) Scalability preparation
#### Stateless service design
- Services are designed to be stateless; state is in their databases and Redis.
- Horizontal scaling is supported by replicating service containers behind the gateway.

#### Scale out example (Compose)
```bash
DOCKER_HOST=unix:///var/run/docker.sock docker compose up -d --scale maintenance-service=3 --no-recreate
```

> For production scaling, replace Compose with Kubernetes and use proper service discovery + load balancing + HPA.

### 11) Kubernetes readiness (future)
Recommended next steps:
- Create Helm charts or Kustomize manifests per service
- Use Kubernetes `Deployment` + `Service` per service
- Replace per-service SQL containers with managed SQL Server or a shared SQL cluster while keeping **logical DB isolation per service**
- Configure:
  - readiness/liveness probes (already available at `/health`)
  - resource limits/requests
  - secrets management (Kubernetes Secrets / external secret store)
  - centralized logging/metrics (OpenTelemetry)

### 12) Professional enhancements included
- **API gateway** enforcing authentication and providing a single ingress point
- **Rate limiting** at gateway level (fixed window limiter)
- **Health checks** for operational readiness
- **Separation of concerns** by domain/service boundary
- **Optional eventing** (Redis Pub/Sub) for notifications and future booking events

### 13) Notes on legacy code
The original monolithic API project is preserved under `services/legacy-monolith-api/` for reference. The active runtime path is now the gateway + microservices.

### 14) Swagger / OpenAPI (Unified + per-service)
#### Per-service OpenAPI
Each microservice registers Swagger and exposes:

- Swagger UI:
  - `http://<service>:8080/swagger`
- OpenAPI JSON:
  - `http://<service>:8080/swagger/v1/swagger.json`

In this repo, Swagger is served by each service’s `Program.cs` using `builder.Services.AddSwaggerGen();` and `app.UseSwagger(); app.UseSwaggerUI();`.

#### Unified Swagger through the API gateway
The gateway provides **one** unified Swagger UI that aggregates all microservices under a single route:

- Unified UI:
  - `http://localhost:8080/docs`
- Individual OpenAPI JSON endpoints behind the gateway:
  - Auth: `http://localhost:8080/docs/auth/swagger/v1/swagger.json`
  - Users: `http://localhost:8080/docs/users/swagger/v1/swagger.json`
  - Dispatch/Tasks (maintenance-service): `http://localhost:8080/docs/dispatch/swagger/v1/swagger.json`
  - Notifications: `http://localhost:8080/docs/notifications/swagger/v1/swagger.json`
  - Facilities: `http://localhost:8080/docs/facilities/swagger/v1/swagger.json`
  - Bookings: `http://localhost:8080/docs/bookings/swagger/v1/swagger.json`

Implementation details:
- Gateway (`services/gateway/Program.cs`) serves `SwaggerUI` with `RoutePrefix = "docs"` and multiple `SwaggerEndpoint(...)` entries pointing to gateway-proxied JSON.
- Gateway routing for `/docs/*` is configured in `services/gateway/appsettings.json`.
- Gateway auth middleware exemptions include `/docs/` so Swagger works without a JWT.

### 15) Docker operational readiness (including disk pruning)
#### Why Docker pruning was necessary
This refactor builds many images (gateway + multiple services + web) using **multi-stage builds** and **BuildKit/buildx caching**. During iterative development, Docker accumulates:
- build cache layers (`~/.docker/buildx`)
- intermediate images
- container layers

Additionally, the local Docker Desktop data directory can become very large. In this environment, Docker Desktop metadata consumed substantial space (`~/.docker/desktop`).

#### What was done (how)
To prevent “no space left on device” build failures, the following cleanup strategy was used:

1. Inspect disk usage:
   - `df -h /`
   - `docker system df`
2. Prune Docker artifacts (safe for local dev):
   - `docker system prune -af`
3. Remove Docker Desktop large data directories (specific to the workstation, used to free space):
   - `rm -rf ~/.docker/desktop`
   - `rm -rf ~/.docker/desktop-build`

After pruning and freeing the Docker Desktop directory, the compose rebuild succeeded.

#### How to keep it stable for rebuilds
- If you rebuild frequently, prefer:
  - `docker compose build --no-cache` only when necessary (it invalidates caches and uses more disk).
- Run:
  - `docker system prune -af`
  occasionally during development.

> Note: pruning may remove images you don’t intend to delete. It is recommended only for local dev workflows.

### 16) Web UI “correctness” (routing/layout + gateway routing)
#### Routes in the final UI
The interactive server UI exposes these routes (matching the original UI flow):
- `/` (Home)
- `/login`
- `/dashboard` (Dispatcher dashboard)
- `/worker-dashboard` (Worker dashboard)

Main UI entry and routing:
- `apps/web/Components/App.razor`
- `apps/web/Components/Routes.razor` (the `Router` uses `MainLayout`)

Page implementations:
- `apps/web/Pages/Index.razor`
- `apps/web/Pages/Login.razor`
- `apps/web/Pages/Dashboard.razor`
- `apps/web/Pages/WorkerDashboard.razor`

#### Layout and navigation
The navigation/sidebar comes from the shared Blazor layout:
- `shared/ui/VanguardFSM.RazorLib/Layouts/MainLayout.razor`
- `shared/ui/VanguardFSM.RazorLib/Layouts/NavMenu.razor`
- `shared/ui/VanguardFSM.RazorLib/Layouts/MainLayout.razor.css` and `NavMenu.razor.css` (styling)

#### Frontend → gateway routing
The web app uses an `HttpClient` that targets the gateway only:
- `apps/web/Program.cs` sets:
  - `BaseAddress = new Uri(Configuration["Gateway:BaseUrl"] ?? "http://localhost:8080/")`

The dashboards call REST endpoints through the gateway, using the exact paths:
- Dispatch/tasks:
  - `api/dispatch/tasks`
  - `api/dispatch/update-status/{id}`
  - `api/dispatch/assign-task/{taskId}/{workerId}`
  - `api/dispatch/accept-task/{taskId}`
  - `api/dispatch/update-work/{taskId}`
- WebSocket/SingalR hub:
  - `notificationHub` (proxied through gateway at `/notificationHub`)

#### Map + worker assign interop
Leaflet integration:
- `apps/web/wwwroot/js/map_interop.js`
- `apps/web/Components/MapView.razor`

The popup “Assign Task” calls back into C#:
- JS calls `dotNetHelper.invokeMethodAsync('HandleAssignTask', workerId)` (based on the stored `DotNetObjectReference`).

### 17) Web UI prerender + JS interop fix (why it mattered)
During the refactor, the web UI was prerendered, but dashboards use:
- `localStorage` (JS interop)
- SignalR setup (which relies on token retrieval and browser state)

Calling JS interop during static/prerender rendering throws:
- `JavaScript interop calls cannot be issued at this time...`

Fix applied:
- `apps/web/Pages/Dashboard.razor`
- `apps/web/Pages/WorkerDashboard.razor`

Changes:
- UI initialization moved to `OnAfterRenderAsync(firstRender: true)` for:
  - retrieving JWT from `localStorage`
  - starting SignalR hub connection
  - loading initial tasks

This ensures JS interop happens only after the interactive circuit is established.

### 18) DataProtection keys persistence (why the UI could break)
The web UI also depends on ASP.NET Core’s DataProtection/antiforgery tokens. In containers, if DataProtection keys are not persisted, you can see:
- antiforgery decrypt/development token errors

Fix applied:
- Web app registers DataProtection with a persisted key directory:
  - `apps/web/Program.cs`:
    - `PersistKeysToFileSystem(new DirectoryInfo("/var/dpkeys"))`
- Docker Compose mounts a persistent volume:
  - `docker-compose.yml`:
    - `web-dpkeys:/var/dpkeys`

This prevents antiforgery/token failures across container restarts.

### 19) Gateway auth enforcement vs docs access
The gateway enforces authentication for all traffic by default. However, Swagger docs must be reachable without a JWT.

Implementation:
- `services/gateway/Program.cs` includes an exemption list for:
  - `/health`
  - `/api/auth/login`
  - `/docs/`

This keeps docs usable while still protecting API endpoints.

### 20) Legacy monolith removal (safe later)
The original monolithic API is preserved under `services/legacy-monolith-api/` as a reference implementation.

It is **okay to remove it later**, but only after:
- you have validated that all required UI flows and service endpoints match production behavior (dispatcher + worker dashboards, JWT login, task assignment/completion, notification hub)
- you no longer need its EF migrations as a historical reference
- you have an archive/backup if you plan to compare behavior during future debugging

If you want a minimal-risk approach, keep it until the system is stable for a full release cycle, then delete once you’re confident.


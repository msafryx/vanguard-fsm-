# VanguardFSM Startup Guide (Docker)

## 1. What you get
Running `docker compose up` starts a containerized microservices backend plus the Blazor web UI and API gateway:

- `gateway`: single entrypoint for REST + SignalR routing
- `auth-service`: `POST /api/auth/login` (JWT)
- `user-service`: user/worker endpoints
- `maintenance-service`: dispatch/tasks endpoints used by the dashboards
- `notification-service`: SignalR hub fed from Redis Pub/Sub
- `redis`: optional event transport for notifications
- `mssql-*`: separate SQL Server databases per service
- `web`: Blazor Server UI (routes: `/`, `/login`, `/dashboard`, `/worker-dashboard`)

## 2. Prerequisites

- Docker Engine + Docker Compose v2
- Sufficient free disk space (building images may require several GB)

## 3. Configure environment

Copy the example environment file:

```bash
cd /home/muhammed_safry/vanguard-fsm
cp .env.example .env
```

Update `.env`:

- `MSSQL_SA_PASSWORD` (must match across the compose file)
- `JWT_KEY` (must be the same for all services; used for validating JWTs)

## 4. Start the system

From the repository root:

```bash
cp .env.example .env
DOCKER_HOST=unix:///var/run/docker.sock docker compose up -d --build
```

Wait 20-60 seconds for SQL Server containers and services to become ready.

## 5. Verify health + reachability

- Gateway health:

```bash
curl -fsS http://localhost:8080/health
```

Expected output:

`Healthy`

- Web UI:

Open:
- `http://localhost:8081/`

## 6. API Swagger (OpenAPI)

Use Swagger through the gateway at:

- Unified Swagger UI:
  - `http://localhost:8080/docs`

OpenAPI JSON endpoints (examples):

- Auth:
  - `http://localhost:8080/docs/auth/swagger/v1/swagger.json`
- Users:
  - `http://localhost:8080/docs/users/swagger/v1/swagger.json`
- Dispatch/Tasks:
  - `http://localhost:8080/docs/dispatch/swagger/v1/swagger.json`
- Notifications:
  - `http://localhost:8080/docs/notifications/swagger/v1/swagger.json`
- Facilities (stub):
  - `http://localhost:8080/docs/facilities/swagger/v1/swagger.json`
- Bookings (stub):
  - `http://localhost:8080/docs/bookings/swagger/v1/swagger.json`

In the Swagger UI page, use the service selector (tabs/dropdown) and then **scroll within the page** to see the endpoint list and try requests.

## 7. UI login (default demo users)

Go to:
- `http://localhost:8081/login`

Use one of the seeded demo users:

- Admin:
  - Username: `Admin`
  - Password: `password`
- Worker:
  - Username: `Close Worker (1km away)`
  - Password: `password`

After login:
- Dispatcher: `/dashboard`
- Worker: `/worker-dashboard`

## 8. Ports summary

- Gateway: `http://localhost:8080`
- Web UI: `http://localhost:8081`
- Redis: `localhost:6379`
- SQL Server:
  - `localhost:14331` (auth)
  - `localhost:14332` (user)
  - `localhost:14333` (maintenance)
  - `localhost:14334` (facility)
  - `localhost:14335` (booking)

## 9. Stop / rebuild

Stop:

```bash
DOCKER_HOST=unix:///var/run/docker.sock docker compose down
```

Rebuild:

```bash
DOCKER_HOST=unix:///var/run/docker.sock docker compose up -d --build
```

## 10. Notes

- The UI calls the gateway only (do not point it at internal service ports).
- Swagger is proxied through the gateway under `/docs`.
- Redis Pub/Sub enables real-time notifications for the worker dashboard.


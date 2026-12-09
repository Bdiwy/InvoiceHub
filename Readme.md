 # Portal Panel 🚀

A generic, business-agnostic portal backend built with **.NET 11 (ASP.NET Core 11)**, **MySQL**, and **Clean Architecture**. It ships the shared building blocks (authentication, users, roles, permissions, multi-tenancy, generic CRUD handlers and a query engine) so any domain can be added on top.

**Frontend:** the Vue 3 + Vite app lives in [`web/`](web/) (imported from [invoice-hub-frontend-vue](https://github.com/Bdiwy/invoice-hub-frontend-vue)). It runs on `http://localhost:5173` and calls this API at `http://localhost:5039`.

## 📁 Repository layout

```
Api/                 ASP.NET Core entry point (controllers, middleware, Program.cs)
src/Domain/          entities, query-engine configs (no dependencies)
src/Application/     MediatR handlers, DTOs, validators, services
src/Infrastructure/  EF Core DbContext, migrations, queries/commands, JWT, seeding
web/                 Vue frontend
PortalPanel.sln
```

## ▶️ Run locally (no Docker)

Needs the .NET 11 SDK, Node 20+ and a MySQL matching `Api/appsettings.json` (localhost:3306).

```bash
./run.sh           # builds, starts API (http://localhost:5039) + frontend (http://localhost:5173)
                   # running it again stops whatever is running on those ports and starts fresh
./run.sh logs      # follow both logs        ./run.sh status | stop
```

Ports: `API_PORT`, `WEB_PORT`; database: `ConnectionStrings__DefaultConnection=...`.

---

## 🏗️ Architecture Overview

This project follows **Clean Architecture** (Onion Architecture) to ensure the core business logic is independent of frameworks, UI, and databases.

### 🧩 Project Layers & Responsibilities

1. **Domain** (Core Layer)
   - **Role:** The heart of the application. Contains enterprise-wide logic and types.
   - **Contents:** Entities (`User`, `Role`, `Permission`), Value Objects, Enums, and Repository Interfaces.
   - **Dependencies:** None.

2. **Application** (Orchestration Layer)
   - **Role:** Contains application-specific business rules. It coordinates the data flow to and from the domain.
   - **Contents:** MediatR Commands/Queries, DTOs, FluentValidation, and Mapping logic.
   - **Logic Note:** This is where "Services" live as **Handlers**. It handles workflows like "When a user registers, assign a default role and send a welcome email."
   - **Dependencies:** Depends only on `Domain`.

3. **Infrastructure** (External Concerns)
   - **Role:** Implements interfaces defined in the core layers. Deals with the "How" of data persistence.
   - **Contents:** `ApplicationDbContext` (EF Core), MySQL Migrations, Repository Implementations, and Identity (JWT) logic.
   - **Dependencies:** Depends on `Application`.

4. **Api** (Presentation Layer)
   - **Role:** The entry point for the user. Handles HTTP requests and returns responses.
   - **Contents:** Controllers, Middleware (Authentication/Logging), and DI (Dependency Injection) Registration.
   - **Dependencies:** Depends on `Infrastructure`.

---

## 💡 Where Does the Logic Go?

- **Domain Logic:** If it's a rule that never changes (e.g., *Total = Price × Quantity*), it goes inside the **Domain Entity**.
- **Application Logic:** If it's a workflow involving multiple steps or external systems (e.g., *Check User → Create Record → Save to DB → Log Activity*), it goes into the **Application Handlers**.

---

## 🐳 Dockerized Environment

The project uses **multi-stage builds** to keep images small (Alpine-based) and fast.

### 🚀 Quick Start

One command builds and starts everything (MySQL, API, frontend, Caddy, phpMyAdmin):

```bash
docker compose up -d --build
```

Open **http://localhost:8080**. Caddy is the only entry point: `/api/*` goes to the API, everything else to the frontend, so both share one origin (no CORS). Set `APP_PORT` to use another port.

### 🔗 Service Endpoints

| Service    | URL                     | Credentials                  |
|------------|-------------------------|------------------------------|
| App (frontend + API) | http://localhost:8080 | register a user in the app |
| phpMyAdmin | http://localhost:8081  | User: root / Pass: rootpassword |
| MySQL DB   | localhost:3307         | User: root / Pass: rootpassword (3307 so it never clashes with a local MySQL) |

### 🛠️ Development Workflow

How to rebuild after code changes:

Whenever you update your C# code, run:

```bash
docker compose up -d --build api      # or: web
```

### Database Migrations

Since the DB is in a container, run migrations through the API container or via the CLI targeting the infrastructure project:

```bash
# Add a new migration
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project Api

# Update database
dotnet ef database update --project src/Infrastructure --startup-project Api
```

### 🔐 Security (JWT)

Authentication is handled via JWT (JSON Web Tokens).

- Configuration is located in `Api/appsettings.json`.
- Validation is wired in `Api/Extensions/ServiceCollectionExtensions.cs` (JWT bearer) and `Api/Middlewares/TokenValidationMiddleware.cs` (token revocation).

### ⚙️ Configuration Note

Inside the Docker network, the API communicates with the database using the service name `db` (e.g., `Server=db;...`) instead of `localhost`. This is configured in the `docker-compose.yml` environment variables.
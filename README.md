# Faas - Feature as a Service

A **production-grade baseline repository** for building full-stack applications using vertical slice architecture. This repo serves as a canonical template optimized for rapid feature delivery with built-in quality gates, observability, and contract-driven development.

## What is this?

Faas is an opinionated starter template that provides:

- **Vertical Slice Architecture** — Features are self-contained units owning their entire stack (API → UI)
- **Contract-Driven Development** — OpenAPI as a first-class artifact, validated in CI
- **Production-Grade Defaults** — Structured logging, health checks, correlation IDs, JWT auth scaffolding
- **Quality Gates** — Automated testing pipeline that blocks broken code from merging
- **Full-Stack TypeScript/C#** — .NET 10 backend + React 19 frontend with shared conventions

## Tech Stack

| Layer | Technology |
|-------|------------|
| **Backend** | .NET 10, ASP.NET Core Minimal APIs, Serilog |
| **Frontend** | React 19, Vite, TypeScript, Tailwind CSS 4 |
| **Testing** | xUnit, FluentAssertions, Playwright |
| **API Contract** | OpenAPI 3.x (auto-generated) |
| **CI/CD** | GitHub Actions |
| **Containerization** | Docker, Docker Compose |

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (preview)
- [Node.js 22+](https://nodejs.org/)

### Run Locally

```bash
# Terminal 1: Backend API
cd src/backend
dotnet run --project Faas.Api

# Terminal 2: Frontend
cd src/frontend
npm install
npm run dev
```

- **Frontend**: http://localhost:5173
- **API**: http://localhost:5000
- **OpenAPI Spec**: http://localhost:5000/openapi/v1.json
- **Health Check**: http://localhost:5000/health/live

### Run Tests

```bash
# Backend unit/integration tests
cd src/backend && dotnet test

# E2E tests (starts both servers automatically)
cd tests/e2e && npm install && npx playwright test
```

## Project Structure

```
├── docs/                           # Architecture decisions & conventions
│   ├── architecture.md
│   ├── conventions.md
│   ├── quality-gates.md
│   └── adr/                        # Architecture Decision Records
│
├── src/
│   ├── backend/                    # .NET 10 API
│   │   ├── Faas.Api/
│   │   │   ├── Common/             # Cross-cutting: logging, errors, auth
│   │   │   │   ├── Observability/  # Correlation ID middleware
│   │   │   │   ├── Errors/         # ProblemDetails helpers
│   │   │   │   └── Security/       # JWT configuration
│   │   │   └── Features/           # Vertical slices
│   │   │       ├── _Template/      # Copy this to create new features
│   │   │       └── Todos/          # Example feature (CRUD)
│   │   └── Faas.Tests/             # Integration tests
│   │
│   └── frontend/                   # React 19 + Vite
│       └── src/
│           ├── features/           # Feature modules (mirrors backend)
│           │   └── todos/
│           └── shared/             # Reusable components & utilities
│
├── tests/e2e/                      # Playwright E2E tests
├── docker/                         # Docker configuration
└── .github/workflows/ci.yml        # CI pipeline
```

## Vertical Slice Architecture

Each feature is a **self-contained unit** with its own:

```
Features/{FeatureName}/
├── Contracts/      # DTOs (request/response types)
├── Endpoints/      # Minimal API route handlers
├── Domain/         # Business entities & logic
├── Persistence/    # Data access
└── Tests/          # Feature-specific tests
```

**Why vertical slices?**
- Change one feature without touching others
- Easy to understand — all related code is co-located
- Simple to delete — remove the folder, remove the feature
- Natural microservice extraction path

## Adding a New Feature

1. Copy `src/backend/Faas.Api/Features/_Template` to `Features/YourFeature`
2. Rename files and update namespaces
3. Register in `Program.cs`:
   ```csharp
   builder.Services.AddYourFeature();
   app.MapYourFeature();
   ```
4. Create matching frontend feature in `src/frontend/src/features/your-feature/`
5. Add E2E tests in `tests/e2e/tests/your-feature.spec.ts`

## API Endpoints

The sample Todo feature provides:

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/todos` | List all todos |
| `GET` | `/api/todos/{id}` | Get single todo |
| `POST` | `/api/todos` | Create todo |
| `PUT` | `/api/todos/{id}` | Update todo |
| `DELETE` | `/api/todos/{id}` | Delete todo |

Health & Infrastructure:

| Endpoint | Purpose |
|----------|---------|
| `/health/live` | Liveness probe (is the app running?) |
| `/health/ready` | Readiness probe (is the app ready to serve?) |
| `/openapi/v1.json` | OpenAPI specification |

## Quality Gates

PRs are **blocked** unless all checks pass:

- ✅ Backend builds with zero warnings
- ✅ All backend tests pass (12 tests)
- ✅ Frontend lints without errors
- ✅ Frontend builds successfully
- ✅ Playwright E2E tests pass
- ✅ OpenAPI spec generates correctly

## Configuration

### Environment Variables

| Variable | Default | Description |
|----------|---------|-------------|
| `ASPNETCORE_ENVIRONMENT` | `Development` | Runtime environment |
| `Jwt__SecretKey` | (see appsettings) | JWT signing key |
| `Jwt__Issuer` | `Faas` | JWT issuer |
| `Jwt__Audience` | `Faas` | JWT audience |

### CORS

Development CORS allows `http://localhost:5173`. Configure for production in `Program.cs`.

## Docker

```bash
cd docker
docker-compose up --build
```

- API: http://localhost:5000
- Frontend: http://localhost:5173

## Documentation

- [Architecture Overview](docs/architecture.md) — System design and patterns
- [Coding Conventions](docs/conventions.md) — Naming, structure, and style
- [Quality Gates](docs/quality-gates.md) — What's required to merge
- [ADR: Vertical Slices](docs/adr/0001-vertical-slice-architecture.md) — Why we chose this architecture

## License

MIT

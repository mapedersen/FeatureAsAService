# Architecture

## Overview

Faas uses **vertical slice architecture** to organize code by feature rather than by technical layer. Each feature is a self-contained unit that owns its entire stack from API contracts to persistence.

## Why Vertical Slices?

Traditional layered architecture (Controllers → Services → Repositories) creates:
- High coupling between layers
- Changes to one feature touch many files across layers
- Difficulty understanding feature boundaries

Vertical slices solve this by:
- Grouping all code for a feature together
- Reducing cognitive load when working on a feature
- Making features independently testable and deployable

## Backend Structure

```
Faas.Api/
├── Common/                    # Cross-cutting concerns
│   ├── Observability/        # Logging, correlation IDs
│   ├── Errors/               # ProblemDetails, error handling
│   └── Security/             # Auth configuration
├── Features/
│   ├── _Template/            # Reference implementation
│   │   ├── Contracts/        # DTOs, request/response types
│   │   ├── Endpoints/        # Minimal API endpoints
│   │   ├── Domain/           # Entities, value objects
│   │   ├── Persistence/      # Data access, queries
│   │   └── Tests/            # Feature-specific tests
│   └── Todos/                # Example feature
└── Infrastructure/           # Database context, migrations
```

### Feature Anatomy

Each feature contains:

| Directory | Purpose |
|-----------|---------|
| `Contracts/` | DTOs for API requests and responses |
| `Endpoints/` | Minimal API endpoint definitions |
| `Domain/` | Business entities and invariants |
| `Persistence/` | Data access and storage |
| `Tests/` | Unit tests for the feature |

### Endpoint Pattern

Endpoints use Minimal APIs with a consistent structure:

```csharp
public static class CreateTodoEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/todos", Handle)
           .WithName("CreateTodo")
           .WithTags("Todos")
           .Produces<TodoResponse>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> Handle(
        CreateTodoRequest request,
        ITodoStore store,
        CancellationToken ct)
    {
        // Validate, execute, return
    }
}
```

## Frontend Structure

```
src/
├── app/                      # App-level configuration
├── features/                 # Feature modules
│   └── todos/
│       ├── components/       # UI components
│       ├── hooks/            # State and logic
│       └── api/              # Backend API calls
└── shared/                   # Reusable utilities
    ├── api/                  # API client
    ├── components/           # Common UI components
    └── hooks/                # Shared hooks
```

## Cross-Cutting Concerns

Code that spans multiple features lives in `Common/`:

- **Observability**: Structured logging, correlation IDs, request tracing
- **Errors**: ProblemDetails factory, global error handling
- **Security**: JWT configuration, authorization policies

## Data Flow

```
Request → Middleware → Endpoint → Domain → Persistence
                          ↓
                     Response
```

1. Request arrives with correlation ID
2. Middleware logs request, validates auth
3. Endpoint validates input, calls domain logic
4. Domain enforces invariants
5. Persistence stores/retrieves data
6. Response returned with consistent structure

## Testing Strategy

| Level | Location | Purpose |
|-------|----------|---------|
| Unit | `Features/*/Tests/` | Domain logic, validators |
| Integration | `Faas.Tests/` | Endpoint behavior |
| E2E | `tests/e2e/` | Full user flows |

## OpenAPI Contract

The API contract is a **first-class artifact**:

- Generated automatically from endpoint definitions
- Validated in CI for breaking changes
- Frontend consumes contract for type safety

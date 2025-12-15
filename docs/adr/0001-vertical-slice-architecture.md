# ADR 0001: Vertical Slice Architecture

## Status

Accepted

## Context

We need to decide on the architectural approach for organizing the backend codebase. The main options are:

1. **Layered Architecture** (Controllers → Services → Repositories)
2. **Clean Architecture** (Domain-centric with dependency inversion)
3. **Vertical Slice Architecture** (Feature-centric organization)

## Decision

We will use **Vertical Slice Architecture** for the backend.

## Rationale

### Benefits

1. **Feature cohesion**: All code for a feature lives together, making it easy to understand and modify.

2. **Reduced coupling**: Features don't depend on shared service classes, reducing ripple effects from changes.

3. **Simpler onboarding**: New developers can understand a feature by reading one directory.

4. **Independent deployment potential**: Features are naturally isolated, enabling future microservice extraction if needed.

5. **Alignment with Minimal APIs**: .NET's Minimal API pattern works naturally with vertical slices.

### Tradeoffs

1. **Cross-cutting concerns require planning**: Shared functionality needs explicit placement in `Common/`.

2. **Potential duplication**: Some patterns may be repeated across features (acceptable tradeoff for isolation).

3. **Team familiarity**: May be unfamiliar to developers used to layered architecture.

## Implementation

Each feature follows this structure:

```
Features/{FeatureName}/
├── Contracts/        # DTOs
├── Endpoints/        # API endpoints
├── Domain/           # Business logic
├── Persistence/      # Data access
└── {Name}Feature.cs  # Registration
```

Cross-cutting concerns live in:

```
Common/
├── Observability/    # Logging, tracing
├── Errors/           # Error handling
└── Security/         # Auth configuration
```

## Consequences

- All new features must follow this structure
- Code reviews should verify feature isolation
- Shared code should be explicitly discussed before adding to `Common/`
- Tests are co-located with features for unit tests

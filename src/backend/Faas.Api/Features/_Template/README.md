# Feature Template

Copy this directory to create a new feature. Replace `Template` with your feature name.

## Structure

```
Features/{FeatureName}/
├── Contracts/           # DTOs for API requests/responses
├── Endpoints/           # Minimal API endpoint definitions
├── Domain/              # Business entities and logic
├── Persistence/         # Data access layer
└── {FeatureName}Feature.cs  # Feature registration
```

## Steps to Create a New Feature

1. Copy this `_Template` directory
2. Rename to your feature name (e.g., `Orders`)
3. Update namespaces in all files
4. Implement your contracts, domain, persistence, and endpoints
5. Register the feature in `Program.cs`:

```csharp
app.MapOrdersFeature();
```

## Endpoint Pattern

```csharp
public static class Create{Feature}Endpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/{features}", Handle)
           .WithName("Create{Feature}")
           .WithTags("{Features}")
           .Produces<{Feature}Response>(StatusCodes.Status201Created)
           .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> Handle(
        Create{Feature}Request request,
        I{Feature}Store store,
        CancellationToken ct)
    {
        // 1. Validate request
        // 2. Create domain entity
        // 3. Persist
        // 4. Return response
    }
}
```

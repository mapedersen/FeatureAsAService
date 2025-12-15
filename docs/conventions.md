# Conventions

## Code Style

### C# (.NET)

- Use `var` when type is apparent
- Prefer expression-bodied members for simple methods
- Private fields: `_camelCase`
- Public members: `PascalCase`
- Async methods: suffix with `Async`
- Use file-scoped namespaces

### TypeScript/React

- Functional components only
- Named exports preferred
- Props interfaces: `{ComponentName}Props`
- Hooks: `use{HookName}`
- Keep components small and focused

## Naming

### Backend

| Item | Convention | Example |
|------|------------|---------|
| Feature folder | PascalCase plural | `Todos/` |
| Request DTO | `{Action}{Feature}Request` | `CreateTodoRequest` |
| Response DTO | `{Feature}Response` | `TodoResponse` |
| Endpoint class | `{Action}{Feature}Endpoint` | `CreateTodoEndpoint` |
| Domain entity | Singular | `Todo` |

### Frontend

| Item | Convention | Example |
|------|------------|---------|
| Component file | PascalCase | `TodoList.tsx` |
| Hook file | camelCase | `useTodos.ts` |
| API file | camelCase | `todoApi.ts` |
| CSS classes | kebab-case (Tailwind) | `bg-blue-500` |

## Feature Structure

Every feature MUST include:

```
Features/{FeatureName}/
├── Contracts/           # Required
├── Endpoints/           # Required
├── Domain/              # Required (even if simple)
├── Persistence/         # Required
└── {FeatureName}Feature.cs  # Registration
```

## Endpoint Requirements

Every endpoint MUST:

1. Validate input server-side
2. Return `ProblemDetails` on failures
3. Include structured logs at start/end
4. Respect `CancellationToken`
5. Document OpenAPI metadata

```csharp
app.MapPost("/api/todos", Handle)
   .WithName("CreateTodo")           // Required
   .WithTags("Todos")                // Required
   .Produces<TodoResponse>(201)      // Required
   .ProducesProblem(400);            // Required for error cases
```

## API Design

### URL Patterns

- Collections: `/api/{resources}` (plural)
- Single item: `/api/{resources}/{id}`
- Actions: `/api/{resources}/{id}/{action}`

### HTTP Methods

| Method | Purpose |
|--------|---------|
| GET | Retrieve resource(s) |
| POST | Create resource |
| PUT | Full update |
| PATCH | Partial update |
| DELETE | Remove resource |

### Response Codes

| Code | Usage |
|------|-------|
| 200 | Success with body |
| 201 | Created (with Location header) |
| 204 | Success, no content |
| 400 | Validation error |
| 401 | Not authenticated |
| 403 | Not authorized |
| 404 | Not found |
| 500 | Server error |

## Git Workflow

### Branch Names

- Feature: `feat/{description}`
- Fix: `fix/{description}`
- Docs: `docs/{description}`

### Commit Messages

Use conventional commits:

```
feat(todos): add todo completion toggle
fix(auth): handle expired JWT gracefully
docs(readme): add quick start guide
refactor(api): extract validation middleware
test(todos): add integration tests for CRUD
```

### PR Titles

Same format as commits:

```
feat(todos): implement todo list feature
```

## Testing

### Backend Tests

- One test class per endpoint
- Test happy path and error cases
- Use `WebApplicationFactory` for integration tests
- Name tests: `{Method}_{Scenario}_{ExpectedResult}`

```csharp
[Fact]
public async Task CreateTodo_WithValidRequest_ReturnsCreated()
```

### E2E Tests

- One spec file per feature
- Test critical user flows
- Use `data-testid` for element selection
- Keep tests independent

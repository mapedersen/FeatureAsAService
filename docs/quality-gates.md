# Quality Gates

## PR Requirements

A pull request is mergeable ONLY when ALL of the following pass:

### 1. Backend Build

```bash
dotnet build --no-restore
```

- Must compile without errors
- Warnings treated as errors (`TreatWarningsAsErrors=true`)

### 2. Backend Tests

```bash
dotnet test --no-build
```

- All unit tests pass
- All integration tests pass

### 3. Frontend Lint

```bash
npm run lint
```

- No ESLint errors
- No TypeScript errors

### 4. Frontend Build

```bash
npm run build
```

- Production build succeeds
- No type errors

### 5. E2E Tests

```bash
npx playwright test
```

- All Playwright tests pass
- Tests run against built backend and frontend

### 6. OpenAPI Validation

- OpenAPI spec generates successfully
- Breaking changes require explicit approval (PR label)

### 7. Feature Structure

- New features follow vertical slice structure
- No code in "misc" dumping grounds

## CI Pipeline

The GitHub Actions workflow enforces these gates:

```yaml
jobs:
  backend:    # Build + test
  frontend:   # Lint + build
  e2e:        # Playwright tests
  openapi:    # Spec validation
```

All jobs must pass before merge is allowed.

## Local Validation

Run all checks locally before pushing:

```bash
# Backend
cd src/backend
dotnet build
dotnet test

# Frontend
cd src/frontend
npm run lint
npm run build

# E2E (requires apps running)
cd tests/e2e
npx playwright test
```

## Breaking Change Policy

### OpenAPI Breaking Changes

The following are considered breaking:

- Removing an endpoint
- Removing a required field from response
- Adding a required field to request
- Changing field types
- Changing URL paths

Breaking changes require:

1. PR label: `breaking-change`
2. Explicit approval from maintainer
3. Documentation of migration path

## Security Checks

- No secrets in code (pre-commit scan)
- Dependencies checked for vulnerabilities
- CORS configuration reviewed for non-dev environments

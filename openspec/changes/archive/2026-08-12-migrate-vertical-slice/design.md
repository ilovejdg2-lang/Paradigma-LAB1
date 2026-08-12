## Context

Commit `50e10d1` migrated the solution from a single-project layout to Clean Architecture + Vertical Slice with MediatR.

## Goals / Non-Goals

**Goals:** Feature slices per library operation, inward dependencies, thin controllers, repository abstractions in Infrastructure.

**Non-Goals:** Completing books CRUD or library DELETE product features in this change.

## Decisions

- MediatR for handler dispatch from API controllers
- Repository interfaces in Application, EF implementations in Infrastructure
- `AddApplication()` / `AddInfrastructure()` extension methods in API `Startup`

## Migration Plan

1. Create four projects and wire references
2. Move entities to Domain, context/repos to Infrastructure
3. Implement library feature handlers
4. Wire controllers to MediatR
5. Verify via Swagger and integration tests

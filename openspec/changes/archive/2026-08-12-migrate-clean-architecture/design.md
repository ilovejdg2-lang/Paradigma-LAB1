## Context

The solution migrated from a single-project layout to four Clean Architecture projects with DI extension methods in the API host.

## Goals / Non-Goals

**Goals:** Enforce inward dependencies, thin controllers, repository abstractions in Application.

**Non-Goals:** Completing books CRUD or library DELETE in this change.

## Decisions

- Repository interfaces in Application, EF implementations in Infrastructure
- `AddApplication()` registers services; `AddInfrastructure()` registers DbContext and repos
- Manual DTO mapping at controller boundary

## Migration Plan

1. Create Domain, Application, Infrastructure, API projects
2. Wire project references per dependency rule
3. Move entities, services, context, controllers
4. Verify via Swagger and integration tests

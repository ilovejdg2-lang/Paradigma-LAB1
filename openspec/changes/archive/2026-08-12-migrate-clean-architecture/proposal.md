## Why

The Library Service needed clear project boundaries so domain rules, use cases, persistence, and HTTP hosting are separated and dependencies point inward.

## What Changes

- Multi-project layout: `LibraryService.Domain`, `LibraryService.Application`, `LibraryService.Infrastructure`, `LibraryService.API`
- Application services + repository abstractions in Application; EF implementations in Infrastructure
- API as composition root with `AddApplication()` / `AddInfrastructure()`
- Preserve library HTTP routes (`GET`/`POST`/`PUT` `/api/libraries`)

## Capabilities

### New Capabilities
- `clean-architecture`: Multi-project dependency rules and composition root
- `library-management`: Public library HTTP behaviors preserved after migration

### Modified Capabilities
- *(none)*

## Impact

- **Solution**: Four Clean Architecture projects; `LibraryService.API` is the HTTP host
- **API**: Same library routes; Swagger in Development
- **Tests**: Integration tests retargeted to new host

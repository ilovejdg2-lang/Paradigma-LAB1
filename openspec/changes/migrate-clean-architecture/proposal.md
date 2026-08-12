## Why

The Library Service currently mixes an older flat layout (`Controllers` / `Services` / `Data`) with a partial in-project N-Layer folder split, so dependency boundaries are unclear and hard to enforce. Migrating to .NET Clean Architecture with separate projects makes the domain the center, keeps infrastructure replaceable, and gives a maintainable structure for the existing library/book API.

## What Changes

- Convert the monolithic `HackerRank1` Web API into a **multi-project Clean Architecture** solution:
  - `LibraryService.Domain`
  - `LibraryService.Application`
  - `LibraryService.Infrastructure`
  - `LibraryService.API` (presentation / composition root; replaces `HackerRank1` as the host)
- Enforce dependency rule: Domain has no outbound project refs; Application → Domain; Infrastructure → Application + Domain; API → Application + Infrastructure (composition only).
- Place entities in Domain; use-case services + repository abstractions in Application; EF Core `LibraryContext`, Npgsql/Supabase wiring, and repository implementations in Infrastructure; controllers/DTOs/Swagger/host in API.
- **BREAKING** (solution/project structure): rename/reproject away from `HackerRank1`; update solution and test project references to the new API host.
- Preserve existing HTTP routes and currently working library behaviors (`GET`/`POST`/`PUT` on `/api/libraries`); relocate incomplete books/delete stubs without expanding product scope in this change.
- Remove duplicate/obsolete flat folders and conflicting in-project layer copies once the multi-project layout compiles.
- Keep .NET 6, EF Core 6, PostgreSQL via Npgsql/Supabase, Swagger, and DI; do not commit secrets.

## Capabilities

### New Capabilities
- `clean-architecture`: Structural and dependency rules for the multi-project Clean Architecture layout and composition root.
- `library-management`: Public library HTTP behaviors that already work today must remain available after the migration.

### Modified Capabilities
- *(none — no archived main specs under `openspec/specs/` for this repo)*

## Impact

- **Solution**: `HackerRank1.sln` gains Domain/Application/Infrastructure/API projects; `HackerRank1` is retired as the host once `LibraryService.API` is wired.
- **Code**: Controllers, services, entities, context, DTOs move across projects; DI registration moves to API (+ Infrastructure extension methods).
- **APIs**: No intentional contract changes for working library endpoints; Swagger remains available in Development.
- **Tests**: `LibraryService.Integration.Test` retargets the new API `Program`/`Startup` and updated namespaces.
- **Out of scope**: Completing books CRUD / library DELETE product features; introducing MediatR/CQRS unless needed for DI clarity; committing credentials; changing Supabase schema intentionally.

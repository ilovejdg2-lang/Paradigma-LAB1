## Why

The Library Service Web API currently mixes controllers, services, EF entities, and DTOs in a flat `HackerRank1` layout, which blurs presentation, application, domain, and infrastructure concerns. A minimal in-project N-Layer folder refactor clarifies dependency direction while preserving today’s working endpoints, .NET 6 / EF Core 6 / PostgreSQL (Supabase) stack, and existing schema usage.

## What Changes

- Reorganize `HackerRank1` into layer folders (Presentation, Application, Domain, Infrastructure) inside the **same** ASP.NET Core project — prefer this over a multi-project rewrite for a safer, smaller change.
- Move `Library` / `Book` into Domain entities; keep them free of ASP.NET and EF Fluent configuration concerns (DataAnnotations keys may remain only if needed for current model compatibility; prefer Fluent API in Infrastructure when touching mapping).
- Keep `LibraryContext`, EF provider wiring, repository implementations, and any migrations under Infrastructure.
- Introduce repository interfaces (Domain or Application abstractions as designed) and concrete async repository implementations; application services depend on those interfaces, not on `LibraryContext`.
- Keep controllers thin: HTTP in/out, basic validation, call application services, map DTOs manually (no AutoMapper).
- Preserve existing route shapes and currently working library behaviors (`GET`/`POST`/`PUT` on `/api/libraries`). Move incomplete book/delete stubs without expanding product scope in this change.
- **Do not** embed Supabase passwords or other secrets in source, docs, logs, or commits; continue loading connection settings from configuration / local env only.
- Migration-preservation strategy: do not recreate/rename/drop Supabase tables; see design.md.

## Capabilities

### New Capabilities
- `library-management`: Public library HTTP behaviors that already work today (list, get by id, create, update) must remain available after the refactor.
- `layered-architecture`: Solution structure and dependency rules for Presentation → Application → Domain ← Infrastructure (via abstractions), with DI registration for context, repositories, and services.

### Modified Capabilities
- *(none — no prior main specs)*

## Impact

- **Code layout**: Files under `LibrariesApiTest-main/HackerRank1/` move into layer folders; namespaces updated accordingly.
- **APIs**: No intentional endpoint/contract changes for working library operations; Swagger remains enabled in Development.
- **Data**: Same `LibraryContext` model against PostgreSQL/Supabase; no intentional schema break.
- **Tests**: Integration test project may need namespace/using updates only; do not expand test expectations beyond preserved behavior in this change.
- **Out of scope**: Completing `BooksController` / `BooksService` / library delete stubs; multi-project split; introducing mapping libraries; committing secrets.

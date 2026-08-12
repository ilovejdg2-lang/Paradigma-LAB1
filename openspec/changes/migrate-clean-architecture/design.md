## Context

See proposal.md for motivation. Current repo state that shapes the approach:

- Solution under `LibrariesApiTest-main` with host project still named `HackerRank1` / namespace `LibraryService.WebAPI`.
- Working tree is a **hybrid**: old flat folders (`Controllers`, `Services`, `Data`, `DTO`) coexist with in-project layer folders (`Application`, `Domain`, `Infrastructure`, `Presentation`). Active `Startup` still wires the **flat** `Data`/`Services` types.
- Stack remains .NET 6, EF Core 6, Npgsql/PostgreSQL (Supabase), Swagger, classic `Program` + `Startup`.
- Working API today: libraries GET/POST/PUT. Books controller and library delete remain incomplete stubs.
- Prior change `migrate-nlayer-architecture` introduced folder layering; this change supersedes that by moving to **true Clean Architecture projects**.

Target dependency graph:

```
                    LibraryService.API
                 (Presentation + composition root)
                           |
           +---------------+---------------+
           v                               v
 LibraryService.Application      LibraryService.Infrastructure
           |                               |
           +---------------+---------------+
                           v
                  LibraryService.Domain
```

## Goals / Non-Goals

**Goals:**
- Enforce Clean Architecture project boundaries and inward dependencies.
- Preserve library HTTP behavior and Swagger.
- Keep Domain free of EF/ASP.NET packages; keep EF/Npgsql confined to Infrastructure.
- Clean up the hybrid duplicate folders so one architecture remains.
- Provide Infrastructure DI extension(s) consumed by the API composition root.

**Non-Goals:**
- Completing books CRUD or library DELETE features.
- Introducing MediatR/CQRS, Vertical Slice folders, or microservices.
- Changing PostgreSQL/Supabase provider, target framework, or intentional schema redesign.
- Committing secrets or connection strings with passwords.

## Decisions

### 1. Multi-project Clean Architecture (not folders-only)
**Choice:** Create four projects under `LibrariesApiTest-main` and update the solution.  
**Why:** Folder-only layering cannot enforce dependency rules at compile time; .NET Clean Architecture best practice uses project references.  
**Alternative:** Keep single-project folders (prior N-Layer approach) — rejected for this change’s goal.

### 2. Repository interfaces live in Application
**Choice:** `ILibraryRepository` / `IBookRepository` (or equivalent) in `LibraryService.Application` (e.g. `Abstractions` / `Interfaces`). Domain holds entities only.  
**Why:** Classic Clean Architecture / Onion: Application owns use-case ports; Domain stays persistence-ignorant.  
**Alternative:** Interfaces in Domain (common in some N-Layer variants) — not chosen here.

### 3. Application services as use cases
**Choice:** Keep explicit `ILibrariesService` / `IBooksService` (+ implementations) in Application coordinating repositories. Controllers call these services.  
**Why:** Minimal step from current code; avoids MediatR ceremony for a small API.  
**Alternative:** MediatR handlers — deferred.

### 4. API project naming and host migration
**Choice:** New host `LibraryService.API` containing controllers, HTTP DTOs (or Application DTOs consumed by API), `Program`/`Startup`, Swagger. Retire `HackerRank1` after cutover.  
**Why:** Clear presentation boundary and removes the HackerRank naming leftover.  
**Alternative:** Rename `HackerRank1` in place — acceptable fallback if rename friction is high; prefer new API project name in tasks.

### 5. DTO + manual mapping
**Choice:** DTOs in Application (shared contracts) or API-specific request/response models with manual mappers; no AutoMapper. Controllers must not return EF entities.  
**Why:** Matches Clean Architecture boundary and existing lab constraints.

### 6. Infrastructure packaging
**Choice:**
- `LibraryContext` + Fluent API configs in Infrastructure
- Repository implementations
- `DependencyInjection` extension: `AddInfrastructure(configuration)` registering DbContext (Npgsql), repositories
- Keep `EnsureCreated()` short-term unless migrations already exist; do not drop/recreate Supabase tables; do not embed credentials

### 7. Cleanup of hybrid leftovers
**Choice:** After the multi-project solution builds and tests compile, delete obsolete flat folders and in-project layer copies inside `HackerRank1` / remove the old project.  
**Why:** Leaving both layouts invites the wrong types to be referenced again (current `Startup` problem).

### 8. DI lifetimes
**Choice:** Scoped DbContext, scoped repositories, scoped application services.  
**Why:** Aligns with EF Core request lifetime.

## Risks / Trade-offs

- **[Risk] Hybrid duplicates cause ambiguous type resolution** → Mitigation: move types project-by-project, update usings, delete old paths only after build is green.
- **[Risk] Integration tests break on host/namespace changes** → Mitigation: retarget `WebApplicationFactory` to new API `Program`; update entity/DTO/context namespaces.
- **[Risk] Accidental schema drift via Fluent API** → Mitigation: keep table names `Libraries`/`Books` and conventional `LibraryId`; no EnsureDeleted; no destructive migrations against Supabase.
- **[Trade-off] More projects than a lab needs** → Accepted to meet Clean Architecture learning/practice goals.

## Migration Plan

1. Create Domain/Application/Infrastructure/API projects; wire references; add to solution.
2. Move Domain entities; move Application interfaces/services/DTOs/mappers; adjust namespaces.
3. Move Infrastructure context/repos + DI extension; register Npgsql from configuration only.
4. Move API controllers/host/Swagger; wire `AddApplication` + `AddInfrastructure`.
5. Retarget integration tests; build; run tests; smoke library endpoints / Swagger.
6. Remove `HackerRank1` and leftover hybrid folders.
7. Rollback: revert git branch; database untouched if no migration applied.

## Verification

- `dotnet build` on the solution
- `dotnet test` (record pre-existing books/delete failures)
- Optional: `dotnet ef migrations list` from API/Infrastructure (expect none unless added)
- Manual/Swagger: library list/get/create/update + 404
- Diff review: no passwords/connection secrets in tracked files

## Open Questions

- Exact final API project name (`LibraryService.API` vs renaming `HackerRank1`) can stay as `LibraryService.API` unless apply reveals tooling friction with test factory entry points.

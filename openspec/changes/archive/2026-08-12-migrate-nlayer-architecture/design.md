## Context

See proposal.md for motivation. Inspection findings that shape this design:

- Single Web project: `LibrariesApiTest-main/HackerRank1` (`LibraryService.WebAPI`), .NET 6, EF Core 6, Npgsql, Swagger, classic `Program` + `Startup`.
- Entities `Library` / `Book` currently live in `Data/LibraryContext.cs` with `[Key]` annotations; `Book.LibraryId` → `Library` navigation exists; `Library` has no `Books` collection yet.
- Working API today: `LibrariesController` GET all, GET by id, POST, PUT. DELETE is not implemented. `BooksController` is an empty stub; `BooksService` methods throw `NotImplementedException`.
- **No EF `Migrations/` folder and no `InitialCreate` class exist in the repository.** Schema is applied via `context.Database.EnsureCreated()` in `Startup`. Supabase connection details are supplied locally (e.g. `.env` / config) and must never be copied into planning or source artifacts.
- Integration tests exist under `LibraryService.Integration.Test` (and a duplicate out-of-solution folder); they expect book/delete behaviors that are **out of scope** for this preserve-behavior refactor.

Preferred structure (adapted from the suggested tree, still **one project**):

```
HackerRank1/
├── Presentation/
│   └── Controllers/
├── Application/
│   ├── DTOs/
│   ├── Interfaces/          # application service interfaces (optional if co-located)
│   ├── Services/
│   └── Mapping/             # manual mappers (optional small helpers)
├── Domain/
│   ├── Entities/
│   └── Interfaces/          # repository interfaces (per user guidance)
├── Infrastructure/
│   ├── Data/                # LibraryContext + Fluent configurations
│   ├── Repositories/
│   └── Migrations/          # only if/when real EF migrations are introduced
├── Program.cs
├── Startup.cs
└── (local config / env — not committed secrets)
```

## Goals / Non-Goals

**Goals:**
- Clear in-project layers with inward dependencies and DI for context, repositories, and services.
- Preserve working library HTTP behavior and Swagger.
- Controllers use DTOs + manual mapping; no direct EF in controllers; services use repository interfaces.
- Safe database strategy that does not accidentally recreate/rename/drop Supabase tables.

**Non-Goals:**
- Multi-project solution split (superseded by this safer folder approach).
- Completing books CRUD or library DELETE in this change.
- Adding AutoMapper or other mapping packages.
- Committing credentials or connection strings with passwords.
- Changing PostgreSQL/Supabase provider or target framework.

## Decisions

### 1. Single-project folder layers (not multi-project)
**Choice:** Keep one `HackerRank1` csproj; enforce layers by folders + namespaces (`LibraryService.WebAPI.Domain.*`, `.Application.*`, `.Infrastructure.*`, `.Presentation.*` or equivalent).  
**Why:** Minimal blast radius, matches “prefer minimal, safe changes,” avoids rewriting the test host project references.  
**Alternative:** Separate class libraries (previous plan) — deferred unless required later.

### 2. Repository interfaces in Domain
**Choice:** `Domain/Interfaces` holds `ILibraryRepository` / `IBookRepository`; Infrastructure implements them; Application services depend on the interfaces.  
**Why:** Matches the requested structure; keeps persistence abstractions near entities for this N-Layer style.  
**Alternative:** Interfaces in Application — also valid; not chosen here to stay aligned with the suggested tree.

### 3. Navigation property completeness
**Choice:** Add `ICollection<Book> Books` on `Library` in Domain if needed for Fluent relationship configuration clarity; keep `Book.LibraryId` + `Library` navigation. Configure relationship + optional cascade in Infrastructure Fluent API **without changing table/column names** from the current model (`Libraries`, `Books`, conventional FK `LibraryId`).  
**Why:** Preserves “library contains many books” in the domain model while avoiding schema rename.

### 4. DTO + manual mapping
**Choice:** Move/adapt `LibraryForm` / `BookForm` into `Application/DTOs` (or Presentation DTOs if preferred — default **Application/DTOs** so services can return them). Controllers map request DTOs → entities/service inputs and entity/service results → response DTOs with small private/static mappers.  
**Why:** Controllers must not expose persistence entities; no new mapping library.

### 5. Preserve incomplete stubs as-is
**Choice:** Relocate `BooksController`, `BooksService`, and library `Delete` stubs into the new folders without implementing new endpoints in this change.  
**Why:** “Preserve current functionality” / “do not modify functionality outside layered refactor scope.”

### 6. Migration-preservation strategy (critical)
Inspection shows **no checked-in `InitialCreate` migration**. Strategy:

1. **Do not** call `EnsureDeleted`, drop database, or rename tables/columns in this refactor.
2. **Keep model property names and DbSet names** (`Libraries`, `Books`) so EF continues to map to the existing Supabase tables.
3. **Short term (default for apply):** leave `EnsureCreated()` behavior as-is for local/dev parity with current code. `EnsureCreated()` does not apply migrations and will not alter an existing compatible database; it also will **not** update an existing database if the model changes — so avoid model/schema drift.
4. **If introducing EF migrations later:**  
   - Add `Infrastructure/Migrations` with the context factory pointing at configuration (no secrets in files).  
   - Prefer `dotnet ef migrations add InitialCreate` only when no migrations exist, then **baseline** against Supabase: ensure the migration snapshot matches the live schema; use `dotnet ef migrations script` / review SQL before apply; on an already-populated Supabase DB, mark history as applied (`dotnet ef database update` only after confirming no destructive diffs) or insert the migration row into `__EFMigrationsHistory` when the schema already matches.  
   - Never run a migration that drops/recreates `Libraries`/`Books` against the shared Supabase instance without an explicit backup/approval.
5. **Verification:** `dotnet ef migrations list` (after any migration work) must show the expected migration set; empty list is the current truthful state until migrations are added.
6. **Secrets:** connection string from configuration/environment only; never paste password into `appsettings.json` committed files, design notes, or tasks.

### 7. DI lifetimes
**Choice:** Register `LibraryContext` scoped; repositories scoped; application services scoped (replace current Transient service registration when wiring repositories).  
**Why:** Aligns with EF DbContext lifetime best practice.

## Risks / Trade-offs

- **[Risk] Folder move breaks usings/tests** → Mitigation: update namespaces systematically; run `dotnet build` and existing tests; fix compile errors only.
- **[Risk] Accidental schema change via Fluent API** → Mitigation: explicit table/column names if needed; review model snapshot; avoid destructive migrations; smoke-test against Supabase carefully.
- **[Risk] EnsureCreated vs future migrations confusion** → Mitigation: document current state (no migrations); do not mix EnsureCreated with Migrate() in the same path without a deliberate cutover.
- **[Trade-off] Incomplete books/delete remain** → Accepted for this change; integration tests that require those endpoints may still fail (pre-existing).

## File inventory (planned)

### Create (new folders/files)
- `HackerRank1/Domain/Entities/Library.cs`
- `HackerRank1/Domain/Entities/Book.cs`
- `HackerRank1/Domain/Interfaces/ILibraryRepository.cs`
- `HackerRank1/Domain/Interfaces/IBookRepository.cs`
- `HackerRank1/Application/DTOs/LibraryForm.cs` (moved/adapted)
- `HackerRank1/Application/DTOs/BookForm.cs` (moved/adapted)
- `HackerRank1/Application/Interfaces/ILibrariesService.cs` (split from current service file if desired)
- `HackerRank1/Application/Interfaces/IBooksService.cs`
- `HackerRank1/Application/Services/LibrariesService.cs`
- `HackerRank1/Application/Services/BooksService.cs`
- `HackerRank1/Application/Mapping/*` (optional manual mappers)
- `HackerRank1/Infrastructure/Data/LibraryContext.cs`
- `HackerRank1/Infrastructure/Data/Configurations/*` (optional Fluent configs)
- `HackerRank1/Infrastructure/Repositories/LibraryRepository.cs`
- `HackerRank1/Infrastructure/Repositories/BookRepository.cs`
- `HackerRank1/Presentation/Controllers/LibrariesController.cs`
- `HackerRank1/Presentation/Controllers/BooksController.cs`
- `HackerRank1/Infrastructure/Migrations/*` — **only if** explicitly adding EF migrations in apply (not required to preserve current EnsureCreated behavior)

### Move / replace (remove old paths after move)
- `HackerRank1/Controllers/*` → `Presentation/Controllers/`
- `HackerRank1/Services/*` → `Application/Services/` (+ interface split)
- `HackerRank1/DTO/*` → `Application/DTOs/`
- `HackerRank1/Data/LibraryContext.cs` → split entities to Domain; context to Infrastructure

### Modify in place
- `HackerRank1/Startup.cs` — DI registrations, usings, possible layer registration helpers
- `HackerRank1/Program.cs` — usings only if needed
- `HackerRank1/HackerRank1.csproj` — only if package refs must move/adjust (prefer keep packages on the single web project)
- `LibraryService.Integration.Test/*` — namespace/using fixes if compile breaks
- Local ignored config / `.env` — **do not commit**; do not rewrite secrets into repo files

### Do not modify (unless compile forces a one-line using fix)
- Unrelated solution projects beyond necessary test reference compile fixes
- Supabase remote schema via ad-hoc SQL
- OpenSpec skills under `.cursor/` 

## Migration Plan

1. Create folder skeleton and move types with namespace updates (no behavior edits).
2. Introduce repository interfaces + implementations wrapping existing EF queries used by library services.
3. Point services at repositories; point controllers at services + DTO mapping.
4. Update `Startup` DI; keep Npgsql + Swagger + non-secret configuration loading.
5. Build; run tests that still apply; manually verify Swagger library endpoints.
6. Rollback: revert the branch/commit; database left untouched if no migration was applied.

## Verification steps (for apply phase)

1. `dotnet build` on the solution / Web API project — must succeed.
2. `dotnet test` on `LibraryService.Integration.Test` — run and record results; failures tied to pre-existing unimplemented books/delete are noted, not expanded in this change unless they are compile breaks from the move.
3. `dotnet ef migrations list` (from the Web project, with startup project set) — document current migration list (expect none until migrations are added).
4. Manual Swagger checks (no secrets in screenshots/docs): `GET/POST/PUT /api/libraries` happy paths + 404 on missing id.
5. Confirm git diff contains **no** password or full credential connection string.

## Open Questions

- None blocking planning: serializer choice stays whatever already works with existing DTO attributes (Newtonsoft attributes present on forms today).

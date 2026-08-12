## Context

See proposal.md for motivation. Starting point:

- Multi-project Clean Architecture already exists: `LibraryService.Domain`, `Application`, `Infrastructure`, `API`.
- Application currently uses horizontal services (`ILibrariesService` / `IBooksService`) and shared DTOs/mappers.
- API currently exposes `LibrariesController` / `BooksController` (books still incomplete).
- Host files (`Program`/`Startup`) may be missing or incomplete in the working tree and must be restored as part of apply if needed.
- Stack remains .NET 6, EF Core 6, Npgsql/Supabase, Swagger.

Target shape (Vertical Slice + Clean):

```
LibraryService.API
  Controllers/Endpoints (thin) ----+
                                   v
LibraryService.Application
  Features/
    Libraries/
      GetAll/
      GetById/
      Create/
      Update/
    Books/   (stub slices only)
  Interfaces/ (ILibraryRepository, IBookRepository)
        |
        v
LibraryService.Domain (Entities)
        ^
        |
LibraryService.Infrastructure (DbContext, Repositories, DI)
```

## Goals / Non-Goals

**Goals:**
- Slice library use cases vertically while keeping Clean dependency direction.
- Preserve working library HTTP behavior and Swagger.
- Keep Domain free of ASP.NET/EF packages; keep EF in Infrastructure.
- Prefer cohesive feature folders over fat application services.

**Non-Goals:**
- Completing books CRUD/delete product behavior.
- Full CQRS read-model separation or event sourcing.
- Rewriting to Minimal APIs unless it simplifies thin endpoints without breaking tests.
- Committing secrets.

## Decisions

### 1. Keep four projects; slice inside Application
**Choice:** Do not collapse to a single project. Put feature slices under `LibraryService.Application/Features/...`; API stays thin.  
**Why:** Honors “Vertical Slice following .NET Clean best practices” — slices for cohesion, projects for dependency enforcement.  
**Alternative:** All slices inside API project — weaker Clean boundaries.

### 2. Handler-per-use-case with optional MediatR
**Choice:** Default to **MediatR** (`IRequest`/`IRequestHandler`) per slice — common .NET VSA practice. If package friction appears during apply, use explicit handler interfaces registered in DI with the same folder layout.  
**Why:** Clear request/handler pipeline and easy thin controllers (`IMediator.Send`).  
**Alternative:** Manual handler classes without MediatR — acceptable fallback recorded above.

### 3. Slice folder convention
**Choice:** `Features/{Area}/{UseCase}/` containing request, handler, response/DTO (or reuse shared DTO only where identical), and optional mapper local to the slice.  
Examples:
- `Features/Libraries/GetAll`
- `Features/Libraries/GetById`
- `Features/Libraries/Create`
- `Features/Libraries/Update`

**Why:** Maximizes vertical cohesion; avoids god-services.

### 4. Shared ports remain
**Choice:** Keep `ILibraryRepository` / `IBookRepository` in Application as shared abstractions; Infrastructure implementations unchanged in responsibility.  
**Why:** Clean Architecture ports/adapters; avoids EF leaking into feature handlers.

### 5. API style
**Choice:** Keep controllers initially, one action per slice dispatch, to minimize route/test churn. Controllers must not contain business rules.  
**Why:** Safest compatibility with existing integration tests and Swagger.

### 6. Incomplete features
**Choice:** Create stub book slices / keep empty books controller wiring without implementing endpoints. Remove or stop using broad `BooksService` once stubs are relocated.  
**Why:** Preserve “do not expand product scope.”

### 7. Host restoration
**Choice:** Ensure `LibraryService.API` has a working composition root registering Application (MediatR/handlers) + Infrastructure + Controllers + Swagger. Recreate `Program`/`Startup` if absent.  
**Why:** Current tree may be missing host files.

## Risks / Trade-offs

- **[Risk] MediatR adds a dependency** → Mitigation: pin a .NET 6-compatible version; fallback to explicit handlers if needed.
- **[Risk] Over-slicing tiny CRUD** → Mitigation: one slice per HTTP operation for libraries only; don’t invent extra slices.
- **[Risk] Broken host/tests during move** → Mitigation: restore host first, migrate one library operation at a time, keep routes stable.
- **[Trade-off] More files than layered services** → Accepted for feature cohesion.

## Migration Plan

1. Confirm/restore API host and solution build.
2. Add MediatR (or handler DI) to Application/API.
3. Introduce `Features/Libraries/*` slices; point controller actions to handlers one-by-one.
4. Remove obsolete `LibrariesService`/`BooksService` facades when unused.
5. Add stub book feature placeholders; keep books incomplete.
6. Update tests; build; smoke library endpoints + Swagger.
7. Rollback via git if needed.

## Verification

- `dotnet build`
- `dotnet test` (expect pre-existing books/delete failures)
- Swagger/HTTP: library list/get/create/update + 404
- Confirm no secrets in tracked source

## Open Questions

- Prefer MediatR vs explicit handlers: default MediatR; switch only if apply hits compatibility issues.

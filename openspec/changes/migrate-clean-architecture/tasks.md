## 1. Solution skeleton

- [x] 1.1 Create `LibraryService.Domain`, `LibraryService.Application`, `LibraryService.Infrastructure`, and `LibraryService.API` projects targeting `net6.0`
- [x] 1.2 Wire project references: Application → Domain; Infrastructure → Application + Domain; API → Application + Infrastructure
- [x] 1.3 Add projects to the solution and place NuGet packages correctly (EF Core/Npgsql only in Infrastructure; ASP.NET/Swagger in API)

## 2. Domain and Application

- [x] 2.1 Move `Library` and `Book` entities into Domain (no EF/ASP.NET package references); preserve `Library`–`Book` relationship
- [x] 2.2 Define repository interfaces in Application and application service interfaces/implementations that depend only on those abstractions
- [x] 2.3 Move/adapt DTOs and manual mappers into Application (or API request models + Application mapping) without adding a mapping library
- [x] 2.4 Preserve library get/add/update behavior; relocate incomplete books/delete stubs without implementing new product features

## 3. Infrastructure and API composition

- [x] 3.1 Move `LibraryContext` + Fluent configuration into Infrastructure without renaming tables/columns; implement repositories with async EF operations
- [x] 3.2 Add Infrastructure DI extension registering DbContext (Npgsql from configuration), repositories; do not embed secrets
- [x] 3.3 Move host (`Program`/`Startup`), controllers, and Swagger into `LibraryService.API`; keep routes `/api/libraries` and nested books route shape
- [x] 3.4 Make controllers thin (DTO in/out, call application services, 404 for missing libraries); register Application + Infrastructure in the composition root (scoped lifetimes)

## 4. Cutover, cleanup, and verification

- [x] 4.1 Retarget `LibraryService.Integration.Test` to the new API host and updated namespaces
- [x] 4.2 Remove obsolete `HackerRank1` host and hybrid leftover folders (`Controllers`/`Services`/`Data`/`DTO` and in-project layer copies) once the new solution builds
- [x] 4.3 Run `dotnet build` and fix compile errors
- [x] 4.4 Run `dotnet test` and record outcomes (note pre-existing books/delete failures)
- [x] 4.5 Verify via Swagger/HTTP: library list/get/create/update and 404 for missing id; confirm no credentials were added to tracked files

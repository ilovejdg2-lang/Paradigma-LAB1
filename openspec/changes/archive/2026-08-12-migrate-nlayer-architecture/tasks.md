## 1. Inspect and scaffold layer folders

- [x] 1.1 Confirm current `HackerRank1` layout (Controllers, Services, Data, DTO) and that no `Infrastructure/Migrations` / `InitialCreate` files exist yet
- [x] 1.2 Create folder skeleton: `Presentation/Controllers`, `Application/{DTOs,Interfaces,Services}`, `Domain/{Entities,Interfaces}`, `Infrastructure/{Data,Repositories,Migrations}`
- [x] 1.3 Choose namespaces for each folder under `LibraryService.WebAPI.*` and keep the single `HackerRank1.csproj`

## 2. Domain and Infrastructure persistence move

- [x] 2.1 Move `Library` and `Book` into `Domain/Entities` (preserve `LibraryId` relationship; add `Library.Books` collection only if needed for clear modeling)
- [x] 2.2 Move `LibraryContext` into `Infrastructure/Data` and add Fluent configuration without renaming tables/columns
- [x] 2.3 Add `ILibraryRepository` / `IBookRepository` under `Domain/Interfaces` and async implementations under `Infrastructure/Repositories` using EF Core (no direct DbContext usage from controllers/services)
- [x] 2.4 Keep schema-safety: do not call `EnsureDeleted`, do not drop/recreate Supabase tables, do not embed credentials in any file

## 3. Application services and DTOs

- [x] 3.1 Move DTOs into `Application/DTOs` and service interfaces into `Application/Interfaces`
- [x] 3.2 Move `LibrariesService` / `BooksService` into `Application/Services` and refactor them to depend on repository interfaces only
- [x] 3.3 Preserve existing library service behavior (get/add/update) and relocate incomplete delete/books stubs without implementing new product behavior
- [x] 3.4 Add manual mapping helpers as needed so controllers/services do not require a mapping library

## 4. Presentation and composition root

- [x] 4.1 Move controllers into `Presentation/Controllers`; keep routes `/api/libraries` and `/api/libraries/{libraryId}/books`
- [x] 4.2 Make controllers thin: accept/return DTOs, call application services, map manually, return 404 for missing libraries on existing flows
- [x] 4.3 Update `Startup` DI to register `LibraryContext` (Npgsql/Supabase via configuration), repositories, and application services (scoped); keep Swagger
- [x] 4.4 Remove obsolete empty folders/`Data`/`Services`/`DTO`/`Controllers` paths after types compile from new locations

## 5. Verification (no secrets in output)

- [x] 5.1 Run `dotnet build` on the solution and fix compile/namespace issues (including test project usings if needed)
- [x] 5.2 Run `dotnet test` for existing test projects and record outcomes (note pre-existing failures from unimplemented books/delete)
- [x] 5.3 Run `dotnet ef migrations list` for the Web project and record the result (expect none until migrations are intentionally added)
- [x] 5.4 Manually verify via Swagger: library list/get/create/update and 404 for missing library id
- [x] 5.5 Review the diff to ensure no Supabase password or credential-bearing connection string was added to tracked files

## 1. Host and tooling baseline

- [x] 1.1 Confirm Clean Architecture projects build; restore `LibraryService.API` `Program`/`Startup` (or equivalent host) if missing
- [x] 1.2 Add MediatR (or explicit handler DI fallback) to Application/API with .NET 6-compatible versions
- [x] 1.3 Register feature handlers + existing Infrastructure/Swagger in the API composition root

## 2. Library feature slices

- [x] 2.1 Create `Features/Libraries/GetAll` request/handler (+ response mapping) and wire `GET /api/libraries`
- [x] 2.2 Create `Features/Libraries/GetById` request/handler and wire `GET /api/libraries/{libraryId}` with 404 when missing
- [x] 2.3 Create `Features/Libraries/Create` request/handler and wire `POST /api/libraries` returning DTO with id
- [x] 2.4 Create `Features/Libraries/Update` request/handler and wire `PUT /api/libraries/{libraryId}` with 204/404
- [x] 2.5 Keep controllers thin (dispatch only); ensure handlers use repository abstractions, not DbContext

## 3. Cleanup and stubs

- [x] 3.1 Remove unused horizontal `LibrariesService` / `BooksService` facades once library slices replace them
- [x] 3.2 Relocate incomplete books/delete behavior into stub slices or keep empty books controller without implementing new product endpoints
- [x] 3.3 Delete obsolete Application folders/files left empty after the move

## 4. Verification

- [x] 4.1 Run `dotnet build` and fix compile/namespace issues (including tests)
- [x] 4.2 Run `dotnet test` and record outcomes (note pre-existing books/delete failures)
- [x] 4.3 Verify via Swagger/HTTP: library list/get/create/update and 404 for missing id
- [x] 4.4 Confirm no credentials were added to tracked source files

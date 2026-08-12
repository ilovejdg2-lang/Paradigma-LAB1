## 1. Solution skeleton

- [x] 1.1 Create Domain, Application, Infrastructure, API projects
- [x] 1.2 Wire references: Application → Domain; Infrastructure → Application + Domain; API → Application + Infrastructure
- [x] 1.3 Add DI extension methods in Application and Infrastructure

## 2. Layer migration

- [x] 2.1 Move entities to Domain; DTOs/services to Application
- [x] 2.2 Move LibraryContext and repositories to Infrastructure
- [x] 2.3 Move controllers to API; register everything in Startup

## 3. Verification

- [x] 3.1 `dotnet build` succeeds
- [x] 3.2 Library endpoints work via Swagger
- [x] 3.3 Controllers use application services, not DbContext

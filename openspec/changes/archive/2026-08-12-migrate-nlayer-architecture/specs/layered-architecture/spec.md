## Purpose

Defines structural and dependency rules for the in-project N-Layer organization of the Library Service Web API without changing the external product scope beyond preserving existing behavior.

## ADDED Requirements

### Requirement: Distinct layer folders inside the Web API project
The `HackerRank1` project MUST organize code into Presentation, Application, Domain, and Infrastructure layer folders (names may match the agreed design), with controllers under Presentation, services/DTOs under Application, entities under Domain, and `LibraryContext` / repository implementations under Infrastructure.

#### Scenario: Layer placement after refactor
- **WHEN** a developer inspects the project tree
- **THEN** entities are not co-located with `LibraryContext` in a flat `Data` folder as the primary layout, and controllers do not live beside infrastructure persistence types

### Requirement: Inward dependency direction
Application services MUST depend on repository abstractions rather than `LibraryContext`. Domain entity types MUST not reference ASP.NET Core MVC types, controllers, or infrastructure repository implementations. Infrastructure MAY reference Domain (and application abstractions as designed) to implement persistence.

#### Scenario: Services use repositories
- **WHEN** application library/book services perform persistence operations
- **THEN** they call repository interfaces and do not reference `LibraryContext` directly

### Requirement: Dependency injection registration
The composition root (`Startup` / equivalent) MUST register `LibraryContext`, repository implementations, and application services for injection.

#### Scenario: Runtime resolution
- **WHEN** the application starts successfully
- **THEN** controllers can resolve their application services, and those services can resolve their repository dependencies

### Requirement: DTO boundary at presentation
HTTP responses and request bodies for library operations MUST use DTO types at the controller boundary rather than returning persistence entity instances as the intentional API contract surface.

#### Scenario: Manual mapping
- **WHEN** a library endpoint returns data to a client
- **THEN** the controller (or a thin mapper used by it) maps from domain/application models to DTOs without introducing a third-party mapping library

### Requirement: Secrets stay out of the repository artifacts
Connection credentials (including Supabase password) MUST NOT be written into source files, OpenSpec artifacts, commit messages, or generated docs. Configuration MUST continue to come from environment / user secrets / ignored local config only.

#### Scenario: No password in tree changes
- **WHEN** the layered refactor is committed
- **THEN** no new file contains the database password or a full connection string with embedded credentials

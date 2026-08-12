## Purpose

Defines structural and dependency rules for the in-project N-Layer organization of the Library Service Web API.

## Requirements

### Requirement: Distinct layer folders inside the Web API project
The `HackerRank1` project MUST organize code into Presentation, Application, Domain, and Infrastructure layer folders, with controllers under Presentation, services/DTOs under Application, entities under Domain, and `LibraryContext` / repository implementations under Infrastructure.

#### Scenario: Layer placement after refactor
- **WHEN** a developer inspects the project tree
- **THEN** entities are not co-located with `LibraryContext` in a flat `Data` folder as the primary layout, and controllers do not live beside infrastructure persistence types

### Requirement: Inward dependency direction
Application services MUST depend on repository abstractions rather than `LibraryContext`. Domain entity types MUST NOT reference ASP.NET Core MVC types, controllers, or infrastructure repository implementations. Infrastructure MAY reference Domain to implement persistence.

#### Scenario: Services use repositories
- **WHEN** application library/book services perform persistence operations
- **THEN** they call repository interfaces and do not reference `LibraryContext` directly

### Requirement: Dependency injection registration
The composition root (`Startup`) MUST register `LibraryContext`, repository implementations, and application services for injection.

#### Scenario: Runtime resolution
- **WHEN** the application starts successfully
- **THEN** controllers can resolve their application services, and those services can resolve their repository dependencies

## Purpose

Defines the multi-project Clean Architecture layout and dependency rules for the Library Service solution.

## ADDED Requirements

### Requirement: Multi-project Clean Architecture layout
The solution MUST organize code into separate Domain, Application, Infrastructure, and API projects, with the API project acting as the sole HTTP host and composition root.

#### Scenario: Solution contains the four layers
- **WHEN** a developer inspects `LibrariesApiTest-main/HackerRank1.sln`
- **THEN** `LibraryService.Domain`, `LibraryService.Application`, `LibraryService.Infrastructure`, and `LibraryService.API` exist as separate projects

### Requirement: Dependency rule points inward
Domain MUST NOT reference Application, Infrastructure, or API. Application MUST reference Domain only. Infrastructure MUST implement Application abstractions and MAY reference Domain. API MUST reference Application and Infrastructure for composition only.

#### Scenario: Application does not depend on Infrastructure
- **WHEN** project references are inspected
- **THEN** Application has no project reference to Infrastructure or API

#### Scenario: Controllers call application services only
- **WHEN** a library HTTP request is handled
- **THEN** the controller invokes an application service and does not query the database context directly

### Requirement: Composition root registers dependencies
The API host MUST register Application and Infrastructure through DI extension methods (`AddApplication`, `AddInfrastructure`) so controllers, services, and repositories resolve at runtime.

#### Scenario: Host starts with DI wired
- **WHEN** the API application starts successfully
- **THEN** controllers can resolve application services and those services can resolve repository abstractions

### Requirement: Abstractions owned by the inner layers
Persistence MUST be consumed by Application through repository interfaces. Concrete EF Core implementations MUST live in Infrastructure.

#### Scenario: Services depend on repository abstractions
- **WHEN** application library/book services perform persistence
- **THEN** they call repository interfaces rather than a concrete DbContext type

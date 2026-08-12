## Purpose

Defines the structural and dependency rules for organizing the Library Service as a .NET Clean Architecture solution with clear project boundaries.

## ADDED Requirements

### Requirement: Multi-project Clean Architecture layout
The solution MUST organize code into separate Domain, Application, Infrastructure, and API projects (names may match the agreed design), with the API project acting as the sole HTTP host and composition root.

#### Scenario: Solution contains the four layers
- **WHEN** a developer inspects the solution projects
- **THEN** Domain, Application, Infrastructure, and API projects exist and the former single-host mixed layout is no longer the active architecture

### Requirement: Dependency rule points inward
Domain MUST NOT reference Application, Infrastructure, or API. Application MUST reference Domain only. Infrastructure MUST implement Application abstractions and MAY reference Domain. API MUST reference Application and Infrastructure for composition and MUST NOT place business rules or persistence code in controllers.

#### Scenario: Application does not depend on Infrastructure
- **WHEN** project references are inspected
- **THEN** Application has no project reference to Infrastructure or API

#### Scenario: Controllers call application services only
- **WHEN** a library HTTP request is handled
- **THEN** the controller invokes an application service (or use-case abstraction) and does not query the database context directly

### Requirement: Abstractions owned by the inner layers
Persistence and other outbound dependencies MUST be consumed by Application through interfaces defined in Application (or Domain when appropriate). Concrete EF Core / PostgreSQL implementations MUST live in Infrastructure.

#### Scenario: Services depend on repository abstractions
- **WHEN** application library/book use cases perform persistence
- **THEN** they call repository (or equivalent) interfaces rather than a concrete DbContext type

### Requirement: Composition root registers dependencies
The API host MUST register application services, repository implementations, and the database context through dependency injection so runtime resolution succeeds for controllers.

#### Scenario: Host starts with DI wired
- **WHEN** the API application starts successfully
- **THEN** controllers can resolve their application services and those services can resolve their abstractions

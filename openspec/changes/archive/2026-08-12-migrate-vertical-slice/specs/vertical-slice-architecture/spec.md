## Purpose

Defines how the Library Service is organized as Vertical Slice features on top of Clean Architecture project boundaries.

## ADDED Requirements

### Requirement: Features organized as vertical slices
Application use cases MUST be organized by feature/operation slices rather than by broad technical service classes that own many unrelated endpoints.

#### Scenario: Library operations live in feature slices
- **WHEN** a developer inspects Application for library operations
- **THEN** list, get-by-id, create, and update library behaviors are represented as distinct slices under `Features/Libraries/` rather than a single catch-all libraries service

### Requirement: One handler path per use case
Each supported library HTTP operation MUST dispatch to a dedicated MediatR request/handler pair, not to a multi-purpose service method.

#### Scenario: Create library uses a dedicated handler path
- **WHEN** a client creates a library via the public API
- **THEN** the API controller sends a `CreateLibraryCommand` through `IMediator` and returns based on the handler result

### Requirement: Clean dependency rule remains
Domain MUST NOT depend on Application, Infrastructure, or API. Application MUST depend on Domain only for entities and MAY depend on repository abstractions. Infrastructure implements Application ports. API is the composition root and MUST NOT contain business rules or direct EF queries.

#### Scenario: Controllers do not query DbContext
- **WHEN** a library endpoint handles a request
- **THEN** the controller uses `IMediator` and does not inject or query the EF database context directly

### Requirement: Shared persistence ports stay outside feature UI
Repository abstractions MUST remain shared Application interfaces implemented in Infrastructure; feature handlers MUST consume those ports instead of embedding EF Core in the API project.

#### Scenario: Handlers use repository abstractions
- **WHEN** a library feature handler needs persistence
- **THEN** it depends on `ILibraryRepository` (or equivalent) abstractions, not on concrete Infrastructure types

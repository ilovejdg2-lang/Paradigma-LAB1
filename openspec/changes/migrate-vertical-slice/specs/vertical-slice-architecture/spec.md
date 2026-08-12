## Purpose

Defines how the Library Service must be organized as Vertical Slice features while preserving Clean Architecture dependency direction.

## ADDED Requirements

### Requirement: Features organized as vertical slices
Application use cases MUST be organized by feature/operation slices rather than by broad technical service classes that own many unrelated endpoints.

#### Scenario: Library operations live in feature slices
- **WHEN** a developer inspects Application for library operations
- **THEN** list, get-by-id, create, and update library behaviors are represented as distinct slices (or clearly separated use-case units) rather than a single catch-all libraries service owning all persistence orchestration for every HTTP verb

### Requirement: One handler path per use case
Each supported library HTTP operation MUST dispatch to a dedicated use-case handler path (request/handler or equivalent), not to a multi-purpose service method mixed with unrelated operations beyond that use case’s orchestration.

#### Scenario: Create library uses a dedicated handler path
- **WHEN** a client creates a library via the public API
- **THEN** the API layer forwards the request to a create-library use-case handler and returns based on that handler’s result

### Requirement: Clean dependency rule remains
Domain MUST NOT depend on Application, Infrastructure, or API. Application MAY depend on Domain only. Infrastructure implements Application ports. API is the composition root and MUST NOT contain business rules or direct EF queries.

#### Scenario: Controllers do not query DbContext
- **WHEN** a library endpoint handles a request
- **THEN** the presentation code does not inject or query the EF database context directly

### Requirement: Shared persistence ports stay outside feature UI
Repository abstractions remain shared Application ports implemented in Infrastructure; feature slices consume those ports instead of embedding EF Core in the API project.

#### Scenario: Handlers use repository abstractions
- **WHEN** a library feature handler needs persistence
- **THEN** it depends on repository (or equivalent) abstractions, not on concrete Infrastructure types

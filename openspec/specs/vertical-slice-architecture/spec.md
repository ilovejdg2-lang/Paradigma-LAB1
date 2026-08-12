## Purpose

Defines how the Library Service is organized using Vertical Slice Architecture: each library operation is a self-contained feature slice with its own request, handler, and persistence orchestration.

## Requirements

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

#### Scenario: Update library uses a dedicated handler path
- **WHEN** a client updates a library via the public API
- **THEN** the API controller sends an `UpdateLibraryCommand` through `IMediator` and returns 204 or 404 based on the handler result

### Requirement: Thin API controllers
API controllers MUST only receive HTTP input, dispatch MediatR requests, and map handler results to HTTP responses. They MUST NOT contain business rules or direct database access.

#### Scenario: Controllers do not query DbContext
- **WHEN** a library endpoint handles a request
- **THEN** the controller uses `IMediator` and does not inject or query the EF database context directly

### Requirement: Handlers use repository abstractions
Feature handlers MUST depend on repository interfaces defined in Application; concrete EF implementations MUST live in Infrastructure.

#### Scenario: Handlers use repository abstractions
- **WHEN** a library feature handler needs persistence
- **THEN** it depends on `ILibraryRepository` (or equivalent) abstractions, not on concrete Infrastructure types

### Requirement: MediatR registered in composition root
The API host MUST register MediatR so all feature handlers in Application are discovered and resolved at runtime.

#### Scenario: Host starts with handlers wired
- **WHEN** the API application starts successfully
- **THEN** controllers can resolve `IMediator` and send library feature requests

### Requirement: Secrets stay out of tracked artifacts
Connection credentials MUST NOT be written into source files, OpenSpec artifacts, commit messages, or generated docs. Configuration MUST come from environment / user secrets / ignored local config only.

#### Scenario: No password in tree changes
- **WHEN** the vertical slice migration is committed
- **THEN** no new file contains the database password or a full connection string with embedded credentials

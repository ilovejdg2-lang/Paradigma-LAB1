## Why

The Library Service is organized by technical layers (controllers → application services → repositories), which scatters each use case across many folders/projects. Converting to **Vertical Slice Architecture** while keeping Clean Architecture dependency rules groups each use case end-to-end, so features stay cohesive and easier to change without breaking the inward dependency model.

## What Changes

- Reorganize use cases into **feature slices** (by capability/operation) instead of horizontal `Controllers` + `Services` packages.
- Keep Clean Architecture project boundaries:
  - `LibraryService.Domain` — entities / domain rules
  - `LibraryService.Application` — feature slices (requests, handlers, feature DTOs)
  - `LibraryService.Infrastructure` — EF Core, repositories, DI
  - `LibraryService.API` — thin HTTP endpoints/composition root only
- Replace broad application services (`ILibrariesService` / `IBooksService`) with **per-use-case handlers** (one slice per operation such as list/get/create/update library).
- Keep API routes and working library behaviors (`GET`/`POST`/`PUT` `/api/libraries`); map HTTP to slice handlers.
- Relocate incomplete books/delete work into slice placeholders without expanding product scope in this change.
- Restore/ensure a working API host (`Program`/`Startup` or equivalent) as composition root if missing during migration.
- **BREAKING** (internal structure): namespaces and Application organization change; external HTTP contracts for working library endpoints stay compatible.

## Capabilities

### New Capabilities
- `vertical-slice-architecture`: Feature-slice organization, handler-per-use-case rules, and Clean dependency boundaries.
- `library-management`: Public library HTTP behaviors that already work must remain available after the migration.

### Modified Capabilities
- *(none — no archived main specs required for this delta set)*

## Impact

- **Application project**: Feature folders replace generic Services/Interfaces service facades; repository abstractions remain shared ports.
- **API project**: Controllers become thin dispatchers (or minimal endpoints) into slice handlers; Swagger remains.
- **Domain / Infrastructure**: Largely preserved; repositories stay the persistence boundary.
- **Tests**: Integration tests retarget namespaces/host as needed; books/delete tests may still fail until those slices are implemented later.
- **Out of scope**: Completing books CRUD/delete product features; introducing full CQRS read models; microservices.

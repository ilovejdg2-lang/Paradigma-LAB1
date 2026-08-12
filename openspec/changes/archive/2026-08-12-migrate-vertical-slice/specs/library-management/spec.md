## Purpose

Defines the library HTTP behaviors that must keep working after migrating the Library Service to Vertical Slice + Clean Architecture.

## ADDED Requirements

### Requirement: List all libraries
The system MUST expose `GET /api/libraries` and return HTTP 200 with the collection of libraries (empty array when none exist).

#### Scenario: Successful list
- **WHEN** a client requests `GET /api/libraries`
- **THEN** the response status is 200 and the body is a JSON array of libraries

### Requirement: Get library by id
The system MUST expose `GET /api/libraries/{libraryId}` and return HTTP 200 with the library when it exists, or HTTP 404 when it does not.

#### Scenario: Library found
- **WHEN** a client requests `GET /api/libraries/{libraryId}` for an existing id
- **THEN** the response status is 200 and the body represents that library

#### Scenario: Library missing
- **WHEN** a client requests `GET /api/libraries/{libraryId}` for an unknown id
- **THEN** the response status is 404

### Requirement: Create library
The system MUST expose `POST /api/libraries` to create a library and return HTTP 200 with the created library including its assigned id.

#### Scenario: Successful create
- **WHEN** a client posts a valid library payload to `POST /api/libraries`
- **THEN** the response status is 200 and the body includes the persisted library with an id

### Requirement: Update library
The system MUST expose `PUT /api/libraries/{libraryId}`. When the library exists, the system MUST update it and return HTTP 204. When it does not exist, the system MUST return HTTP 404.

#### Scenario: Successful update
- **WHEN** a client sends `PUT /api/libraries/{libraryId}` for an existing library with a valid payload
- **THEN** the response status is 204

#### Scenario: Update missing library
- **WHEN** a client sends `PUT /api/libraries/{libraryId}` for an unknown id
- **THEN** the response status is 404

### Requirement: DTO responses at the HTTP boundary
Library endpoints MUST return DTO-shaped payloads (`LibraryForm`) rather than exposing persistence entity types as the intentional API contract.

#### Scenario: List/get/create return DTOs
- **WHEN** library list, get, or create succeeds
- **THEN** the response body uses library DTO field contracts compatible with existing clients/tests

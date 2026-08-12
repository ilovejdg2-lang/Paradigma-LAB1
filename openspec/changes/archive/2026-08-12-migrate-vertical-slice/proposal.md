## Why

The Library Service needed cohesive feature organization per operation. Vertical Slice groups each library use case end-to-end with MediatR handlers under `Features/Libraries/`.

## What Changes

- MediatR feature slices under `Application/Features/Libraries/` (GetAll, GetById, Create, Update, Delete stub)
- Thin API controllers dispatching via `IMediator`
- Preserve working library HTTP routes (`GET`/`POST`/`PUT` `/api/libraries`)

## Capabilities

### New Capabilities
- `vertical-slice-architecture`: Feature-slice organization with MediatR handlers
- `library-management`: Public library HTTP behaviors preserved after migration

### Modified Capabilities
- *(none)*

## Impact

- **Solution**: Retired monolithic `HackerRank1` host in favor of `LibraryService.API`
- **API**: Same library routes; Swagger in Development
- **Tests**: Integration tests retargeted to new host

## Why

The repository had a nested `.gitignore` under `LibrariesApiTest-main/` and temporarily ignored `.cursor/` and `openspec/`. A single root file with trackable OpenSpec artifacts simplifies repo hygiene.

## What Changes

- One `.gitignore` at repository root
- Remove nested `LibrariesApiTest-main/.gitignore`
- Stop ignoring `.cursor/` and `openspec/` so they can be versioned
- Keep ignoring build outputs, IDE metadata, and secrets

## Capabilities

### New Capabilities
- `repo-configuration`: Git ignore rules for the whole repo

### Modified Capabilities
- *(none)*

## Impact

- **Git**: Single root ignore file
- **OpenSpec**: `openspec/specs/` can be committed

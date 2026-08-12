## Why

The repository had duplicate `.gitignore` files (root and `LibrariesApiTest-main/`), which caused confusion about which rules applied repo-wide. Consolidating ignore rules into one root file keeps git hygiene predictable for the whole monorepo-style layout.

## What Changes

- Maintain a **single** `.gitignore` at the repository root (`Paradigma-LAB1/.gitignore`).
- Remove the nested `.gitignore` under `LibrariesApiTest-main/`.
- Keep existing ignore rules for build outputs, IDE folders, secrets (`appsettings.json`, `.env`).
- Verify the Library Service API still starts and exposes Swagger in Development (no API behavior changes).

## Capabilities

### New Capabilities
- `repo-configuration`: Git ignore and repository hygiene rules that apply across the whole repo.

### Modified Capabilities
- *(none — no archived main specs under `openspec/specs/` for this repo)*

## Impact

- **Git**: One authoritative `.gitignore`; `LibrariesApiTest-main/.gitignore` removed.
- **Developer workflow**: Secrets and build artifacts remain untracked; `openspec/` and `.cursor/` may be versioned.
- **API**: No runtime or contract changes; Swagger verification confirms the existing host still works.

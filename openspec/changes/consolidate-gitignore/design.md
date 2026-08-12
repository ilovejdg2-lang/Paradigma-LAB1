## Context

The git repository root is `Paradigma-LAB1`. The .NET solution lives under `LibrariesApiTest-main/`. Previously, ignore rules lived in `LibrariesApiTest-main/.gitignore`, which did not cover repo-root paths consistently.

**Goals:**
- One root `.gitignore` covering the entire repository tree.
- Ignore build outputs, IDE metadata, logs, and secrets.
- Remove the redundant nested `.gitignore`.
- Confirm the API still starts and serves Swagger.

**Non-Goals:**
- Changing API routes, database wiring, or Swagger configuration.
- Committing `appsettings.json` or `.env` files.
- Adding new ignore rules unrelated to repo hygiene (e.g., changing NuGet or OS rules already present).

## Decisions

### Decision: Root-only `.gitignore`
Git applies root ignore rules recursively to all subdirectories. Patterns like `bin/`, `obj/`, and `appsettings.json` match anywhere in the tree, so a nested file is unnecessary.

**Alternatives considered:**
- Keep both files — rejected because it duplicates maintenance.

### Decision: No application code changes
Gitignore consolidation is infrastructure-only; verification uses `dotnet run` and HTTP check on `/swagger/index.html`.

## Risks / Trade-offs

- **Risk**: Developers expecting a nested `.gitignore` in `LibrariesApiTest-main/` may look in the wrong place → **Mitigation**: document root location in this change and README if needed.

## Migration Plan

1. Merge all rules from `LibrariesApiTest-main/.gitignore` into `Paradigma-LAB1/.gitignore`.
2. Delete `LibrariesApiTest-main/.gitignore`.
3. Run `git status` to confirm build outputs are ignored.
4. Run `dotnet run` on `HackerRank1` and open Swagger at `https://localhost:7098/swagger`.

**Rollback:** Restore `LibrariesApiTest-main/.gitignore` from git history and remove root `.gitignore` if needed.

## Open Questions

- None for this change.

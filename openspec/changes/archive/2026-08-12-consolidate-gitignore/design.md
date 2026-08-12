## Context

Git repo root is `Paradigma-LAB1`. Solution lives under `LibrariesApiTest-main/`.

## Goals / Non-Goals

**Goals:** One root `.gitignore`; allow versioning `openspec/` and `.cursor/`.

**Non-Goals:** Changing API behavior.

## Decisions

- Root-only `.gitignore` applies recursively to subfolders
- OpenSpec main specs tracked in git for team visibility

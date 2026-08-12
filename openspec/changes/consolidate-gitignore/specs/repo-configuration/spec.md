## Purpose

Defines repository-level git ignore rules and hygiene expectations so build outputs, IDE metadata, and secrets are not committed across the whole project tree.

## ADDED Requirements

### Requirement: Single root gitignore
The repository MUST maintain exactly one authoritative `.gitignore` file at the repository root. Nested `.gitignore` files under subprojects MUST NOT duplicate or override these rules unless explicitly reintroduced by a future change.

#### Scenario: Only root gitignore exists
- **WHEN** a developer lists `.gitignore` files tracked or present in the repo
- **THEN** the only project-level ignore file is at the repository root

#### Scenario: Subproject build outputs are ignored
- **WHEN** `dotnet build` produces `bin/` or `obj/` under `LibrariesApiTest-main/`
- **THEN** those directories are not shown as untracked by `git status`

### Requirement: Secrets and sensitive config stay untracked
The root `.gitignore` MUST continue to ignore environment files (`.env`, `*.env`) and sensitive ASP.NET configuration (`appsettings.json`, `appsettings.Development.json`) so credentials are not committed.

#### Scenario: Environment file is ignored
- **WHEN** a `.env` file exists anywhere under the repository
- **THEN** `git status` does not list that file as untracked

#### Scenario: App settings with secrets are ignored
- **WHEN** `appsettings.json` or `appsettings.Development.json` exists under the API project
- **THEN** `git status` does not list those files as untracked

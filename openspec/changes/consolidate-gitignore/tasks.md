## 1. Consolidate gitignore

- [x] 1.1 Merge all rules from `LibrariesApiTest-main/.gitignore` into root `Paradigma-LAB1/.gitignore`
- [x] 1.2 Delete `LibrariesApiTest-main/.gitignore`

## 2. Verify repository hygiene

- [x] 2.1 Run `git status` and confirm build output folders (`bin/`, `obj/`) remain ignored
- [x] 2.2 Confirm secret config patterns (`.env`, `appsettings.json`) remain ignored

## 3. Verify API still works

- [x] 3.1 Run `dotnet run` on `LibrariesApiTest-main/HackerRank1/HackerRank1.csproj`
- [x] 3.2 Confirm Swagger UI responds at `https://localhost:7098/swagger` (HTTP 200)

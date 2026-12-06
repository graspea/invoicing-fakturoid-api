## What and why

<!-- What changes, and the reason. Link the issue if there is one. -->

## Checklist

- [ ] `dotnet run Checks/serialization-check.cs` passes; a new or changed request model is covered there.
- [ ] Touches HTTP, auth or async code: the rule IDs of issue #1 it affects are named above and their tests pass (`dotnet test Altairis.Fakturoid.Client.Tests`, DEVELOPMENT.md).
- [ ] After a change of the public API, `API-Reference.md` was regenerated (DEVELOPMENT.md) and `CHANGELOG.md` has an entry under `## [Unreleased]`.
- [ ] No client secrets, tokens or real customer data in code, samples or the description.
- [ ] Commits have short imperative English subjects and no co-author trailers.

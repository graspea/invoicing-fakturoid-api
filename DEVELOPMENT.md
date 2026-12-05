# Development

Notes for contributors. The library is `Altairis.Fakturoid.Client` (package `Graspea.Fakturoid.Client`); the demo and purge tools are in the other two projects of the solution.

## Requirements

- .NET 10 SDK. The library targets .NET Standard 2.0, so the SDK is the only requirement; Visual Studio is optional.

## Build

```
dotnet build Altairis.Fakturoid.sln -c Release
```

The version is never set in the project: it is `0.0.0-local` for local builds, and the release passes `-p:Version=<tag version>`.

## Checks

`Checks/serialization-check.cs` is an offline self-check of request serialization, error parsing and webhook parsing. It never calls the API. Run it from the repository root:

```
dotnet run Checks/serialization-check.cs
```

## API reference

`API-Reference.md` is generated from the assembly by [mddox](https://github.com/loxsmoke/mddox), which is pinned in the local tool manifest. After a change of the public API:

```
dotnet tool restore
dotnet build Altairis.Fakturoid.Client -c Release
dotnet mddox Altairis.Fakturoid.Client/bin/Release/netstandard2.0/Altairis.Fakturoid.Client.dll -o API-Reference.md -f github -n -d -i "{assembly} API documentation"
```

## Repository settings (one time)

The shared release checks and the general checklist for a library repository are in [graspea/.github](https://github.com/graspea/.github#adding-a-library-repository). Before the first `v*` tag, an organisation owner also sets up what this repository needs:

1. The team `invoicing-fakturoid-api-maintainers` with write access. `CODEOWNERS` and the bypass actor of two rulesets name it.
2. In the repository settings: Issues, private vulnerability reporting (`SECURITY.md` and the issue templates point there), and the dependency graph with Dependabot alerts. They start switched off on a fork, and the required `dependency-review` check fails without the dependency graph.
3. The rulesets in `.github/rulesets/`. `master-review.json` and `release-tags.json` hold `"actor_id": null` because the team's id exists only once the team does, and the API refuses them as they are; the commands below fill it in:

   ```
   gh api --method POST repos/graspea/invoicing-fakturoid-api/rulesets --input .github/rulesets/master.json
   team_id=$(gh api orgs/graspea/teams/invoicing-fakturoid-api-maintainers --jq .id)
   for f in master-review release-tags; do
     jq --argjson id "$team_id" '.bypass_actors[0].actor_id = $id' ".github/rulesets/$f.json" \
       | gh api --method POST repos/graspea/invoicing-fakturoid-api/rulesets --input -
   done
   ```

4. The environment `nuget` with the team as required reviewers and the deployment tag rule `v*`. A release run creates a missing environment without reviewers, so it has to exist before the first tag.
5. The repository variable `NUGET_USER` with the nuget.org profile that `NuGet/login` signs in as, and on nuget.org a Trusted Publishing policy for the owner, `graspea/invoicing-fakturoid-api`, `release.yml` and the environment `nuget`.

## Release

1. Add a `## [x.y.z] - YYYY-MM-DD` entry to `CHANGELOG.md` (Keep a Changelog); the release fails when the entry for the tag is missing or empty. The major version is the Fakturoid API version; breaking library changes can land in a minor and are listed in the entry.
2. Merge it into `master`.
3. Create a signed annotated tag `vX.Y.Z` on that commit and push it: `git tag -s vX.Y.Z -m "vX.Y.Z"`.
4. A maintainer checks the tag from an up-to-date clone of this repository with the shared check, `node <path to graspea/.github>/actions/verify-release-tag/main.mjs --tag=vX.Y.Z --default-branch=master`, and only then approves the `nuget` environment deployment; the workflow then packs, records build provenance, publishes to nuget.org and creates the GitHub release from the changelog entry.

## History

`master` keeps a linear, signed history: rebase instead of merge commits, and sign every commit.

# Development

Notes for contributors. The library is `Graspea.Fakturoid.Client` (package `Graspea.Fakturoid.Client`). `Graspea.Fakturoid.Client.OpenTelemetry` (package `Graspea.Fakturoid.Client.OpenTelemetry`) is the optional add-on for traces and metrics; the two are released together with one version. Their tests are `Graspea.Fakturoid.Client.Tests`, and the demo and purge tools are in the other two projects of the solution. The metadata the two packages share is in `build/Package.props`, which both projects import.

## Requirements

- .NET 10 SDK. The library targets .NET 10 and .NET Standard 2.0, so the SDK is the only requirement; Visual Studio is optional. Running the .NET Framework tests needs Windows.

## Build

```
dotnet build Graspea.Fakturoid.sln -c Release
```

The version is never set in the project: it is `0.0.0-local` for local builds, and the release passes `-p:Version=<tag version>` to both packable projects. Package validation checks the target frameworks of both packages and compares each with its baseline, `PackageValidationBaselineVersion` in the project file: the latest published version. When a release ships, bump the baseline of both projects to that version in a following commit. A local pack is below any baseline, so a conditional `NoWarn` of `CP0003` covers the `0.0.0` versions. An intentional break fails `dotnet pack`; record it with `-p:ApiCompatGenerateSuppressionFile=true`, which writes `CompatibilitySuppressions.xml`, and commit that file with the change.

To check the packages, pack both projects and run the check of each:

```
dotnet pack Graspea.Fakturoid.Client -c Release -o artifacts/pack
dotnet pack Graspea.Fakturoid.Client.OpenTelemetry -c Release -o artifacts/pack
scripts/check-nupkg.sh artifacts/pack/Graspea.Fakturoid.Client.0.0.0-local.nupkg 0.0.0-local
scripts/check-nupkg-opentelemetry.sh artifacts/pack/Graspea.Fakturoid.Client.OpenTelemetry.0.0.0-local.nupkg 0.0.0-local
scripts/check-lockstep.sh artifacts/pack 0.0.0-local
```

`check-nupkg.sh` requires System.Text.Json as the only dependency of the core, none on .NET 10. `check-nupkg-opentelemetry.sh` requires the core as the exact range `[version]` in both groups, the core package of that version next to it, and `System.Diagnostics.DiagnosticSource` 9.0.x on .NET Standard 2.0, only the core on .NET 10, and no `Microsoft.Extensions.*`, `System.Net.Http` or `OpenTelemetry*` package. `check-lockstep.sh` requires both packages in the given version. CI runs all three after packing.

The analyzers check the asynchronous code of the library for both target frameworks at build time: CA2007 (every `await` has `ConfigureAwait(false)`) and the banned blocking calls of `BannedSymbols.txt` (RS0030) are errors in both packages, CA2016 (a cancellation token is passed on) and CA1068 (it is the last parameter) everywhere.

## Checks

`Checks/serialization-check.cs` is an offline self-check of request serialization, error parsing, webhook parsing and the OAuth token handling (account discovery, rejected grants, the access-token cache), the last against a fake HTTP handler. It never calls the API. Run it from the repository root:

```
dotnet run Checks/serialization-check.cs
```

## Tests

`Graspea.Fakturoid.Client.Tests` holds the acceptance tests of the HTTP, authentication, retry, timeout, cancellation and logging rules of issue #1 (MSTest). Each test carries the ID of its rule as `TestCategory`, for example `LIFE-05`. They talk only to servers they start on 127.0.0.1 and to fake handlers; while they run, every other HTTPS request goes to a local recording proxy, and a request through it to any host but the test's own fails the run. They never call the API.

The library is tested in four runs, one per assembly and runtime. `FAKTUROID_TEST_LIBRARY_TFM` names the library assembly a run must load; the first test fails when another one is loaded (on CI also when the variable is missing) and is skipped locally without it.

```
# 1. The net10.0 assembly on .NET 10
FAKTUROID_TEST_LIBRARY_TFM=net10.0 dotnet test Graspea.Fakturoid.Client.Tests -c Release -f net10.0

# 2. The netstandard2.0 assembly on .NET 10, built into its own folder
FAKTUROID_TEST_LIBRARY_TFM=netstandard2.0 dotnet test Graspea.Fakturoid.Client.Tests -c Release -f net10.0 -p:LibraryTargetFramework=netstandard2.0 --artifacts-path artifacts/netstandard

# 3. and 4. The netstandard2.0 assembly on .NET Framework 4.6.2 and 4.8, on Windows (PowerShell)
$env:FAKTUROID_TEST_LIBRARY_TFM = "netstandard2.0"
dotnet test Graspea.Fakturoid.Client.Tests -c Release -f net462
dotnet test Graspea.Fakturoid.Client.Tests -c Release -f net48
```

The .NET Framework targets of the test project are built on Windows only; elsewhere `-p:CompileNetFx=true` adds them to a build, which checks that they compile. One rule's tests run with `--filter TestCategory=RETRY-03`. A few tests depend on one runtime and report themselves skipped (inconclusive) on the others. The tests run one after another and take about a quarter of a minute per run; they wait on events, not on long sleeps.

CI runs 1 and 2 in the job `build` (Ubuntu) and runs 3 and 4 in the job `netfx` (Windows); both jobs are required checks of `master`. A pull request that touches HTTP, authentication or asynchronous code names the rule IDs it affects.

## API reference

`API-Reference.md` (the core) and `API-Reference-OpenTelemetry.md` (the add-on) are generated from the assemblies by [mddox](https://github.com/loxsmoke/mddox), which is pinned in the local tool manifest. After a change of the public API of either:

```
dotnet tool restore
dotnet build Graspea.Fakturoid.Client -c Release
dotnet mddox Graspea.Fakturoid.Client/bin/Release/netstandard2.0/Graspea.Fakturoid.Client.dll -o API-Reference.md -f github -n -d -i "{assembly} API documentation"
dotnet build Graspea.Fakturoid.Client.OpenTelemetry -c Release
dotnet mddox Graspea.Fakturoid.Client.OpenTelemetry/bin/Release/netstandard2.0/Graspea.Fakturoid.Client.OpenTelemetry.dll -o API-Reference-OpenTelemetry.md -f github -n -d -i "{assembly} API documentation"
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

   The policy must also cover the add-on. nuget.org applies a policy to all packages of its owner, its scopes decide whether it may publish new packages or only new versions of existing ones, and a glob can limit the package ids it covers. Before the first tag that releases `Graspea.Fakturoid.Client.OpenTelemetry` (`v3.3.0`), the owner confirms on nuget.org that the policy allows new packages and that its glob covers that id; the tag is not pushed before. The scope and glob of the live policy cannot be read from this repository, so record them here once checked. If the add-on's first push is refused after the core went out, fix the policy and re-run the publish job: both pushes use `--skip-duplicate`, so the re-run completes the release.

## Versions in lockstep

The two packages always carry the same version and are released together from one tag, even when only one of them changed. The version has one source, the `Version` property. `build/Package.props` sets it to `0.0.0-local` for local builds, and the release sets it from the tag with `-p:Version`. The add-on depends on the core by the exact range `[x.y.z]`, not on `x.y.z` or later; a target in its project file rewrites the version that the pack task reads from the project reference. Without it, NuGet restores a newer core next to an older add-on without a warning, and a core with another assembly or API breaks the add-on at run time.

CI and the release check this on the packed files. `scripts/check-lockstep.sh` fails unless both packages have the expected version, and `scripts/check-nupkg-opentelemetry.sh` fails unless every dependency group of the add-on names the core as `[version]`. The release runs both checks before it attests or publishes anything.

## Release

1. Add a `## [x.y.z] - YYYY-MM-DD` entry to `CHANGELOG.md` (Keep a Changelog); the release fails when the entry for the tag is missing or empty. In the same commit, update the Supported versions table of `SECURITY.md` when the release starts a new minor line. The major version is the Fakturoid API version; breaking library changes can land in a minor and are listed in the entry.
2. Merge it into `master`.
3. Create an SSH-signed annotated tag `vX.Y.Z` on that commit and push it: `git -c gpg.format=ssh tag -s vX.Y.Z -m "vX.Y.Z"`. The signing key and the tagger e-mail must match a line of `.github/allowed_signers`; an OpenPGP signature fails the release check.
4. A maintainer checks the tag from an up-to-date clone of this repository with the shared check, `node <path to graspea/.github>/actions/verify-release-tag/main.mjs --tag=vX.Y.Z --default-branch=master`, and only then approves the `nuget` environment deployment; the workflow then packs both packages, records build provenance, publishes the core and then the add-on to nuget.org and creates the GitHub release from the changelog entry, with both packages attached. The `netfx` job (the .NET Framework test hosts) must be green on the release commit itself.

## History

`master` keeps a linear, signed history: rebase instead of merge commits, and sign every commit.

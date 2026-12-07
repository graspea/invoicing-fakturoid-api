# Security policy

## Reporting a vulnerability

Please do not report security problems in public issues, discussions or pull requests.

Report them privately through GitHub: on the repository page open **Security**, then **Report a vulnerability** ([direct link](https://github.com/graspea/invoicing-fakturoid-api/security/advisories/new)). Include the affected version, the steps to reproduce and the impact you expect. We acknowledge the report in the advisory, keep you informed there, and agree on a disclosure date with you once a fix is ready.

## Scope

- the `Graspea.Fakturoid.Client` NuGet package;
- the `Graspea.Fakturoid.Client.OpenTelemetry` NuGet package, released with the core in the same version;
- the GitHub Actions workflows of this repository, including the release workflow.

Problems in the Fakturoid service or its API belong to Fakturoid. Never put client secrets or tokens into a report.

## Supported versions

| Version | Supported |
| ------- | --------- |
| 3.5.x   | yes       |
| older   | no        |

Fixes go into the newest release line and are released from `master`. Upgrade to the newest release.

## Verifying a release

Releases are built only by `.github/workflows/release.yml`, from an annotated `v*` tag on `master`, and only after a maintainer approves the `nuget` deployment. The workflow records Sigstore build provenance for the `.nupkg` and `.snupkg` of both packages it builds (`Graspea.Fakturoid.Client` and `Graspea.Fakturoid.Client.OpenTelemetry`), attaches them to the GitHub release and publishes them to nuget.org with Trusted Publishing, which adds its repository signature. There is no author certificate.

- Provenance (the file from the GitHub release, exactly as built):

  ```
  gh attestation verify Graspea.Fakturoid.Client.<version>.nupkg --repo graspea/invoicing-fakturoid-api \
    --signer-workflow graspea/invoicing-fakturoid-api/.github/workflows/release.yml \
    --source-ref refs/tags/v<version> --deny-self-hosted-runners
  ```

  It checks that the file was built by the release workflow, run for the tag `v<version>` on a GitHub-hosted runner. `--repo` alone accepts any workflow of the repository on any branch. The same command works for the `.snupkg` and, with `Graspea.Fakturoid.Client.OpenTelemetry.<version>` as the file, for the add-on. The repository signature that nuget.org adds changes the file's digest, so this command does not match a copy downloaded from nuget.org.

- Repository signature (the file from nuget.org or your package cache):

  ```
  dotnet nuget verify --all $(curl -s https://api.nuget.org/v3-index/repository-signatures/5.0.0/index.json \
    | jq -r '.signingCertificates[].fingerprints["2.16.840.1.101.3.4.2.1"] | "--certificate-fingerprint " + .') \
    Graspea.Fakturoid.Client.<version>.nupkg
  ```

  Without `--certificate-fingerprint`, `dotnet nuget verify --all` accepts any valid signature chain, not only nuget.org's. With the SHA-256 fingerprints of nuget.org's repository certificates it passes only for a package nuget.org signed; the output names `Signature type: Repository`. This shows where the file came from, not how it was built; the provenance check above covers that.

# 15. Releases: an approved dispatch pushes the image CI verified

Date: 2026-12-22

## Status

Accepted. [ADR 0016](0016-release-jobs.md) supersedes "one job holds
credentials" and the consequence about a failed `publish` job.

## Context

Milestone [M01](../milestones/M01.md) must make releases possible. Three
constraints shape them. The security assessment's third threat is a tampered
or vulnerable release, so what is published must be what was tested, and a
user must be able to check where it came from. The repository has one
maintainer, so a release must be a deliberate act of that person and not a
consequence of a merge, including a merge by Renovate. And the ruleset on
`main` refuses direct pushes, while a release writes a changelog commit and a
tag.

Panoptic ships one artifact for now: the container image of the server.

## Decision

- **Merging publishes nothing.** A release is `release.yml`, dispatched by
  hand from `main`; it is a dry run unless asked otherwise, and prints the
  next version and its commits.
- **semantic-release computes the version** from the Conventional Commits on
  `main`, writes `CHANGELOG.md`, creates the tag and the GitHub release.
  Versions stay in 0.x until the API is stable: a breaking change releases a
  minor, and the baseline tag `v0.0.0` on the first commit makes the first
  release 0.1.0. The version lives in tags only; the image build stamps it.
- **The release runs the pull request's jobs** (`ci.yml`, called with the
  version) and publishes their output: the image archive that was built
  without a credential, scanned by Grype and started by the smoke tests is
  the one pushed. The `publish` job builds nothing and refuses an archive
  whose checksum differs from the one the build job reported.
- **One job holds credentials**, `publish`, in the `release` environment:
  limited to `main`, with the maintainer as required reviewer. It alone can
  read the release App's key and write to GHCR.
- **A GitHub App pushes the changelog commit and the tag** (`adcodicem-release`,
  on the bypass list of the `main` ruleset), with a token minted for the run.
  The image is pushed with the run's own token; no registry credential is
  stored.
- **The image is attested twice**, build provenance and SBOM (SPDX, generated
  by Syft from the archive), signed through Sigstore with the workflow's
  identity and stored with the image and with the GitHub release.
- **Draft, attest, publish.** The GitHub release is created as a draft,
  receives the SBOM and the attestation bundles, and is published last;
  releases are immutable.
- **The image is tagged** `<version>`, `<major>.<minor>` and `latest`.

## Consequences

- A user verifies an image with `gh attestation verify`, naming the
  repository and `release.yml` ([SECURITY.md](../../SECURITY.md)).
- A failed `publish` job is rerun: semantic-release is skipped once its tag
  exists, the push and the attestations are repeated on the same digest, and
  the draft is published at the end.
- The release tooling is a root `package.json` with a lock file, a second
  Node.js manifest next to the interface's. `@semantic-release/npm`, a
  dependency of semantic-release that nothing loads here, is replaced by an
  empty local package, because it bundles the npm CLI and every advisory
  against it.
- A release depends on what only the maintainer can set up: the App's
  installation, the environment, the baseline tag, immutable releases, and
  the package's public visibility after the first push
  ([GOVERNANCE.md](../../GOVERNANCE.md)).
- There are no preview releases; they can be added without changing this
  decision.
- With a single maintainer, the person who dispatches a release also
  approves it: the environment protects against a workflow or a bot
  releasing, not against the maintainer.

# 16. Releases: the release tooling and the registry credentials in separate jobs

Date: 2026-12-22

## Status

Accepted. Supersedes two points of
[ADR 0015](0015-release-pipeline.md): "one job holds credentials" and the way
a failed release is resumed.

## Context

[ADR 0015](0015-release-pipeline.md) gave one job, `publish`, every
credential of a release: the release App's token, the right to write to GHCR
and the identity that signs the attestations. That job also installs
semantic-release and its plugins from the npm registry and runs them. The
review of milestone M01 ([F04](../reviews/M01.md)) noted the consequence: a
compromised package of the release tooling could push an image or sign an
attestation in the project's name. semantic-release needs neither right; it
needs the App's token only, to push the changelog commit and the tag and to
create the draft release. The maintainer decided to split the job before the
first release ([#123](https://github.com/AdCodicem/panoptic/issues/123)).

The same review found that the resume path of a failed release did not test
what its description said, and that the archive of the image was kept one
day, less than a release may wait for its approval
([F02](../reviews/M01.md),
[#115](https://github.com/AdCodicem/panoptic/issues/115)).

## Decision

- **Two jobs hold a credential, and they share none but the App's token.**
  `release` installs the release tooling and runs semantic-release with the
  release App's token; its run token is read-only. `publish` holds
  `packages: write`, `id-token: write` and `attestations: write`; it checks
  out nothing and runs nothing installed from a package registry: the
  runner's own tools and actions pinned by SHA. It mints its own App token,
  limited to contents, to add the attestation bundles to the draft release
  and publish it.
- **Both run in the `release` environment**, so a release asks the
  maintainer for two approvals: one before the tag, one before the push.
- **`publish` trusts nothing `release` touched.** It downloads the archive
  again and checks it against the checksum the build job reported, which is
  an output of `verify` that `release` cannot change.
- **A rerun resumes after the tag.** "Re-run failed jobs" runs `release`
  again only if it failed: it asks the remote for the tag (`git ls-remote`)
  and skips semantic-release when it is there. `publish` repeats the push and
  the attestations on the same digest, and publishes the draft unless it is
  published already. A release that failed before its tag is dispatched
  again.
- **The archive of a release run is kept seven days**, a pull request's one
  day: the approvals and a rerun fit in a week.

## Consequences

- A compromised package of the release tooling still holds the App's token
  for the length of the job: it can push to `main` and tag. It cannot push an
  image or sign an attestation, so it cannot produce a release that
  `gh attestation verify` accepts.
- A release costs the maintainer two approvals instead of one.
- A tag without a draft release (semantic-release stopped between the two) is
  not repaired by a rerun: the job says so, and the maintainer creates the
  draft by hand before rerunning.
- The resume path is exercised by rerunning the `publish` job of the first
  release once ([#11](https://github.com/AdCodicem/panoptic/issues/11)):
  until then it is tested only in its parts.

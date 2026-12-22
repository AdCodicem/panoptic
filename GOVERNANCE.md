# Governance

Panoptic is run by a single maintainer. This page says who can change what,
who holds which credential, and how decisions are made.

## Members and roles

| Member | Role | Responsibilities |
| --- | --- | --- |
| [@AdCodicem](https://github.com/AdCodicem) | Maintainer, repository admin | Reviews and merges pull requests, approves releases, triages issues and vulnerability reports, owns the repository settings and the GitHub Apps |
| Contributors | Anyone opening an issue, a discussion or a pull request | Follow [CONTRIBUTING](CONTRIBUTING.md), sign off their commits (DCO) |

## Access to sensitive resources

| Resource | Who has access |
| --- | --- |
| Repository administration, rulesets, settings | @AdCodicem (multi-factor authentication required) |
| Renovate GitHub App `adcodicem-renovate`, ID 5953776 (dependency updates) | Owned by @AdCodicem; exempt from the `main-human-gates` ruleset; its key lives in the `AdCodicem/renovate` runner |
| Release GitHub App `adcodicem-release`, ID 5993342 (pushes the changelog commit and the tag, creates the GitHub release) | Owned by @AdCodicem, shared by the account's repositories; permissions Contents and Pull requests, read and write; on the bypass list of the `main` ruleset; its key is the secret `RELEASE_APP_PRIVATE_KEY` of the `release` environment only |
| `release` environment (the only place a release credential exists) | Limited to `main`; required reviewer @AdCodicem, who approves each release twice (the `release` job, then the `publish` job); holds `RELEASE_APP_CLIENT_ID` (variable) and `RELEASE_APP_PRIVATE_KEY` (secret) |
| Container registry `ghcr.io/adcodicem/panoptic` | Written by the `publish` job of `release.yml` only, with the run's own token (`packages: write`), after approval; no stored registry credential |
| `github-pages` environment (the documentation site) | Deployed by `docs.yml` from `main` only; no secret, the deployment is authorized by the run's OIDC token |
| Codecov (coverage reports), through its GitHub App | Reads the repository and writes pull request comments and commit statuses; receives the coverage reports CI uploads without a stored token (OIDC); none of its statuses is a required check |
| Private vulnerability reports and security advisories | @AdCodicem |

No other person has write access. Access is reviewed when this page changes.

A release is published by `release.yml` only: dispatched from `main` by the
maintainer, approved by the maintainer in the `release` environment. No other
workflow holds a credential that can write to the repository or the registry.

## Granting access

Before anyone receives write access, admin rights, a reviewer role on an
environment, or access to a secret, the maintainer reviews them: a history of
accepted contributions, an account with multi-factor authentication, and a
stated need. Access is granted at the lowest role that meets that need,
recorded in the table above in the same pull request, and removed when it is
no longer used. GitHub Apps follow the same rule: only the permissions they
use, installed only on the repositories they serve.

## Secrets and credentials

- **Storage**: secrets live only in GitHub environment secrets limited to
  `main`; never in repository secrets, files, issues or logs. gitleaks and
  push protection refuse a commit that contains one.
- **Access**: only the jobs that need a secret run in its environment, and no
  job that builds or tests the product holds one. The `release` job of
  `release.yml` installs the release tooling (semantic-release) from its lock
  file, without install scripts, and runs it with the release App's token
  and nothing else; the `publish` job, which writes to the registry and
  signs the attestations, runs nothing installed from a package registry
  ([ADR 0016](docs/adr/0016-release-jobs.md)).
- **Preference**: no long-lived secret when an alternative exists (OIDC,
  trusted publishing, short-lived GitHub App tokens minted per run).
- **Rotation**: GitHub App private keys and API tokens are rotated every
  12 months, and at once when a leak is suspected or a person with access
  leaves: create the new key, update the environment secret, run the
  workflow, then delete the old key.

## Decisions

The maintainer decides. Decisions that are hard to reverse are recorded as
[decision records](docs/adr) and superseded by a new record, never edited.
The scope of the product is in the [requirements](docs/requirements.md) and
its order of delivery in the [roadmap](docs/roadmap.md). Proposals and
questions are welcome in issues and Discussions.

## Continuity

The project has one maintainer and no second administrator. If the maintainer
becomes unavailable, the Apache License 2.0 lets anyone fork the repository
and continue the work; the documents in `docs/` are written so that a
successor does not have to rediscover the reasoning.

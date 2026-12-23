# Architecture

The target shape of Panoptic. **Most of what is described here is not built
yet**: milestone [M01](docs/milestones/M01.md) is laying the skeleton, and the
[Layout](#layout) section says what exists today. This page is the map the
milestones follow, updated by the pull request that makes any part of it real
or different. The reasons behind each choice are in the
[decision records](docs/adr/); the scope is in the
[requirements](docs/requirements.md).

## Overview

Panoptic supervises a portfolio of software projects. It collects facts about
each project (what it is made of, what was found in its code, how it is
built), stores them along an organization tree, evaluates policies on them,
and shows the result to people who each see only what their rights allow.

It writes no analyzer. Facts come from open-source engines that Panoptic runs
as separate processes, and from reports other tools already produce.

```mermaid
flowchart LR
  subgraph people [People]
    user[Browser]
  end
  subgraph platforms [Source platforms]
    scm[GitHub, GitLab, Azure DevOps]
    ci[Project pipeline]
  end
  subgraph panoptic [Panoptic instance]
    web[Web interface]
    api[API server]
    worker[Analysis workers]
    db[(PostgreSQL)]
    blobs[(Report storage)]
  end
  scanner[Scanner]
  engines[Engines, one process each]
  kb[Knowledge bases]
  idp[Identity provider]

  user --> web --> api
  api --> db
  api --> blobs
  api -->|jobs| worker
  worker --> engines
  worker -->|clone| scm
  ci --> scanner --> engines
  scanner -->|results| api
  api -->|comments, statuses| scm
  scm -->|webhooks| api
  api -->|sign-in| idp
  engines --> kb
```

## Main parts

| Part | Role |
| --- | --- |
| API server | The only door to the data: REST API, access control, policy evaluation, ingestion of results, webhooks. Serves the web interface |
| Web interface | Single-page application: dashboards, project pages, administration |
| Analysis workers | Take jobs from a queue, clone repositories, run engines, send results to the API. Scale separately from the server |
| Scanner | The same engine runner as the workers, packaged for a pipeline: runs engines on the checked-out code, pushes results and returns the server's verdict as its exit code |
| Engine runner | The library shared by workers and scanner: starts an engine as a confined child process, with no credentials and no network unless it needs a knowledge base, and reads its report ([ADR 0010](docs/adr/0010-engine-isolation.md)) |
| Engines | Third-party executables, pinned by digest: SBOM generators, vulnerability matchers, static analyzers, secret and configuration scanners |
| Knowledge bases | Vulnerability data, license data, end-of-life dates, rule packs. Reached through a mirror, or loaded by hand in an isolated network |
| PostgreSQL | The only database: organization tree, projects, components, findings, policies, rights, history |
| Report storage | Raw reports and uploaded files, on a volume or an object store |

## Actors and actions

| Actor | What they can do |
| --- | --- |
| Anonymous | Nothing but reach the sign-in page |
| User | Read the projects and classes of data their roles allow; triage findings where permitted; manage their own account (preferences, sessions, personal API tokens, personal data) |
| Project or scope administrator | Manage projects, policies and rights below a node of the organization tree |
| Architect | Publish the technology framework of a node, grant exemptions to it, review architecture dossiers, approve projects, for every project below the node of their role; with a permission of its own, bypass the agreements of other architects |
| Instance administrator | Configure the instance: identity provider, source platforms, engines, knowledge bases |
| Pipeline token | Push results, read the policy verdict and the state of the approval, for one project or one node |
| Source platform | Send webhooks; receive checks, comments and statuses |
| Engine | Read the code it is given and write a report. It holds no credential and reaches nothing else |

## External interfaces

| Interface | Direction | Purpose |
| --- | --- | --- |
| HTTPS, web interface and REST API | In | Everything users and integrations do |
| OpenID Connect | Out | Sign-in |
| Source platform APIs and Git | Out | Repository discovery, cloning, comments, statuses, rights mirroring; one connection per instance of a platform, in the cloud or self-hosted, possibly behind a private certificate authority |
| Source platform webhooks | In | Pushes and pull requests, per connection |
| Knowledge-base sources or mirror | Out | Vulnerability, license and end-of-life data; none in an isolated network |
| Notifications, ticket trackers, webhooks | Out | Slack, Microsoft Teams, email, Jira, Azure Boards, issue trackers |
| Language model provider | Out | Optional, off by default, may be local |

## Data model in one paragraph

A tenant owns an organization tree whose leaves are projects. A project is made
of building blocks (what runs, and what holds its data), publishes services
and consumes those of other projects
([ADR 0017](docs/adr/0017-building-blocks-and-published-services.md)). These
elements and their relations are ordinary tables, a relation being one row per
source that states it
([ADR 0019](docs/adr/0019-map-stored-in-relational-tables.md)). A project maps
to any number of repositories, or to a path of one. Without a repository, it
is known by what is declared about it; with one, it has analyses, each tied to
a revision. An analysis produces components (the inventory, with their
dependency graph and licenses) and findings (with a stable fingerprint, a
location and a lifecycle), each attached to a building block or to the project
itself. Policies attach to any node, down to a building block, and are
inherited, as is every other rule or default value, within the bounds the
upper level sets. Rights attach to any node, are inherited, and are split by class of
data; a right on a trust zone shows the services exposed in it and nothing of
the projects behind them
([ADR 0018](docs/adr/0018-visibility-across-projects.md)). A technology
framework attaches to any node, is inherited and versioned, and gives each
technology a status per zone, which can depend on a condition and change on a
date; a project is compared with it through its inventory and its architecture
dossier. An approval ties a project to the version of each framework that
applied to it, and to the exemptions it rests on.

## Layout

What exists today: a .NET 11 solution (`Panoptic.slnx`), a modular monolith
whose rules are in [ADR 0011](docs/adr/0011-solution-structure.md), and the
web interface with one translated screen
([ADR 0012](docs/adr/0012-interface-foundations.md)). The server answers its
health (`/health/live`, `/health/ready`), its version (`GET /api/v1/version`)
and its OpenAPI description (`/openapi/v1.json`), serves the built interface
from its web root under a strict Content-Security-Policy, and owns one table,
`organization.tenants`, created by the `migrate` command
([ADR 0013](docs/adr/0013-database-migrations.md)). There is no
authentication yet: nothing it serves is business data. The `Dockerfile` builds the one image a deployment runs: the server with the
built interface as its web root, on a chiseled ASP.NET Core base (no shell,
no package manager), as a non-root user, listening on port 8080, with
`migrate` and `healthcheck` as commands of the same binary. CI builds, scans
and starts it on every pull request; a merge publishes nothing.
`deploy/compose` is the smallest deployment, one command on one machine: a
one-shot service generates the database password into a volume, PostgreSQL
starts, `migrate` runs to completion, then the server starts; every container
has a read-only root file system, no capability it does not need and no way
to gain privileges, and the database publishes no port.

A release is `release.yml`, dispatched from `main` and approved in the
`release` environment: in a first job, semantic-release computes the 0.x
version from the Conventional Commits, writes `CHANGELOG.md`, tags and drafts
the GitHub release; in a second one, which runs nothing installed from a
package registry, the image the run's CI jobs built, scanned and started is
pushed to `ghcr.io/adcodicem/panoptic` under that version and attested (build
provenance and SBOM); then the draft is published, immutable.

```text
src/
  Panoptic.AppHost/                     development only: starts PostgreSQL, the migrations, the server and the interface (Aspire)
  Panoptic.Server/                      the server host: composition root, health, version, OpenAPI, the `migrate` command
  Modules/Organization/Panoptic.Organization/   the first module: tenants (then the organization tree, projects), its context and migrations
  Shared/Panoptic.ServiceDefaults/      what every service gets: OpenTelemetry, resilience, service discovery
  Shared/Panoptic.SharedKernel/         domain primitives shared by every module (TenantId, TenantOwned)
  web/                                  the web interface: React, TypeScript, Mantine (pnpm, Vite)
    src/theme.ts                        the one place the look is decided
    src/api/                            the OpenAPI description the server's build writes, and the client generated from it
    src/i18n/                           the catalogs (en.ts is the reference) and language detection
    src/layout/, src/features/<name>/   the shell, then one folder per feature
    e2e/                                end-to-end and accessibility tests (Playwright, axe)
tests/
  Panoptic.SharedKernel.UnitTests/      unit tests
  Panoptic.ArchitectureTests/           the module boundaries and the tenant identifier of every table, as tests
  Panoptic.Server.IntegrationTests/     the server against a real PostgreSQL (Testcontainers)
  Panoptic.AppHost.IntegrationTests/    the whole application started through the AppHost
deploy/
  compose/    the Docker Compose deployment and its instructions
docs/         requirements, benchmark, roadmap, milestones, decision records
  website/    the documentation site: Docusaurus reading docs/ where it is
.github/      workflows, issue forms, labels, the tracking script
```

Dependency rules, enforced by `tests/Panoptic.ArchitectureTests`:

- A module (`src/Modules/<Module>/`) references `src/Shared/` and other
  modules' `Panoptic.<Module>.Contracts` projects only.
- A module's implementation project has one public type, `<Module>Module`;
  the rest is `internal`.
- Only a host references a module's implementation project.

Where a new feature goes: in the module that owns its data, one folder per
use case; a new module only when a milestone brings a new business area, with
its `Add<Module>Module` call in `src/Panoptic.Server/Program.cs`.

## Related repositories

Panoptic is a single repository. It depends on two repositories of the
maintainer's account for its dependency updates only:
`AdCodicem/renovate-config` (the shared Renovate preset) and
`AdCodicem/renovate` (the runner). The preset, followed at its default
branch, holds the three-day release age (waived for security updates) and the
rule that Renovate merges non-major updates itself: a change there reaches
this repository without a pull request here.

## Dependencies

- The documentation site (`docs/website`) is a third Node.js manifest, with
  npm and its lock file: Docusaurus, installed with `npm ci --ignore-scripts`
  by the `docs-build` job and by `docs.yml`. It is published to GitHub Pages
  and never ships with the product. Advisories against its transitive
  packages are fixed with `overrides` in its `package.json`.
- The release tooling (semantic-release and its plugins) is the root
  `package.json`, private, installed from `package-lock.json` with
  `npm ci --ignore-scripts` by `release.yml` only, in jobs that can neither
  push the image nor sign its attestations; nothing of it ships.
  `@semantic-release/npm`, which semantic-release depends on but this
  repository never loads, is replaced by an empty local package
  (`.github/release-tooling/no-npm-plugin`): the real one bundles the whole
  npm CLI and its advisories.
- Third-party code enters through the package managers of each ecosystem
  and is updated by Renovate after a three-day release age.
- NuGet packages come from nuget.org only (`nuget.config`), at exact versions
  held in `Directory.Packages.props`, transitive ones included when pinned.
  The build audits them, transitive ones included, and fails on any known
  vulnerability (`NuGetAudit` with warnings as errors). There is no NuGet
  lock file: the implicit framework references move with the SDK, which
  `global.json` holds to the 11.0 line (`rollForward: latestFeature`), so CI
  and the image's build, whose SDK image is pinned by digest, can use
  different patches of it.
- npm packages come from the npm registry through pnpm, with a lock file
  (`src/web/pnpm-lock.yaml`) that CI installs frozen. pnpm refuses a version
  less than a day old, an install script nobody approved (none is), and a
  package that lost the provenance it had (`trustPolicy: no-downgrade`).
- The integration tests and the development AppHost pull one container
  image, `postgres` from Docker Hub, pinned by tag in
  `tests/Panoptic.Server.IntegrationTests/PostgresFixture.cs` and
  `src/Panoptic.AppHost/AppHost.cs` and updated by Renovate. It runs on the
  test or development machine only and never ships. The image's smoke test
  reads the image, with its digest, from `deploy/compose/compose.yaml`.
- The image's base images (`node` from Docker Hub for the build,
  `dotnet/sdk` and `dotnet/aspnet` from the Microsoft Artifact Registry) are
  pinned by tag and digest in the `Dockerfile` and updated by Renovate. Only
  the ASP.NET Core runtime image and the published server reach the final
  image.
- `deploy/compose/compose.yaml` names the `postgres` image by tag and
  digest; Renovate updates it.
- Development tools are .NET local tools pinned in `dotnet-tools.json`
  (`dotnet-ef`, the Aspire CLI) and restored from nuget.org. Aspire and its
  packages are used by `src/Panoptic.AppHost` only and are not in the image
  ([ADR 0014](docs/adr/0014-local-development-with-aspire.md)).
- The PostgreSQL driver (Npgsql) is under the PostgreSQL license, a
  permissive license on the allow list.
- Five dependencies are exempt by name from the license allow list, none of
  which ships: `caniuse-lite` (CC-BY-4.0, browser compatibility data read at
  build time, never in the bundle), `spdx-license-ids` and `spdx-exceptions`
  (CC0-1.0 and CC-BY-3.0) and `mdn-data` (CC0-1.0), data read by build and
  release tools, and `Microsoft.Testing.Extensions.CodeCoverage` (Microsoft's
  license terms, a test-time coverage tool).
- A pull request that adds a dependency with a known vulnerability, a malware
  advisory or a license outside `.github/dependency-review-config.yml` fails
  the `dependency-review` job.
- Workflow actions are pinned by full commit SHA and locked in
  `.github/workflows/actions.lock`.
- Analysis engines are not dependencies of the code: they are separate works,
  chosen and pinned under the rules of
  [ADR 0002](docs/adr/0002-license-and-third-party-engines.md).

## Where to start

1. [Requirements](docs/requirements.md): what the product must do.
2. [Benchmark](docs/benchmark.md): what exists and what can be reused.
3. [Decision records](docs/adr/), in order.
4. [Roadmap](docs/roadmap.md): what comes next.

## Key decisions

Significant, hard-to-reverse decisions are recorded in [`docs/adr/`](docs/adr/).
This file describes the intended shape; the records explain how it was chosen.

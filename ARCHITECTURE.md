# Architecture

The target shape of Panoptic. **Nothing described here is built yet**: the
repository is at its framing stage, and this page is the map the first
milestones follow. It is updated by the pull request that makes any part of it
real or different. The reasons behind each choice are in the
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
| Architect | Publish the technology framework of a node, grant exemptions to it, review architecture dossiers |
| Instance administrator | Configure the instance: identity provider, source platforms, engines, knowledge bases |
| Pipeline token | Push results and read the policy verdict for one project or one node |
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

A tenant owns an organization tree whose leaves are projects. A project maps
to one or more repositories, or to a path of one, and has analyses, each tied
to a revision. An
analysis produces components (the inventory, with their dependency graph and
licenses) and findings (with a stable fingerprint, a location and a
lifecycle). Policies attach to any node and are inherited. Rights attach to
any node, are inherited, and are split by class of data. A technology
framework attaches to any node, is inherited, and gives each technology a
status per zone; a project is compared with it through its inventory and its
architecture dossier.

## Layout

No source code yet. The layout below is the one milestone
[M01](docs/milestones/M01.md) creates; today only `docs/` and `.github/`
exist.

```text
src/          the server, the workers, the scanner and the web interface
tests/        unit, integration and architecture tests, mirroring src/
deploy/       docker-compose and Helm chart
docs/         requirements, benchmark, roadmap, milestones, decision records
.github/      workflows, issue forms, labels, the tracking script
```

## Related repositories

Panoptic is a single repository. It depends on two repositories of the
maintainer's account for its dependency updates only:
`AdCodicem/renovate-config` (the shared Renovate preset) and
`AdCodicem/renovate` (the runner).

## Dependencies

- Third-party code enters through the package managers of each ecosystem,
  with lock files, and is updated by Renovate after a three-day release age.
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

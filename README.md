# Panoptic

[![ci](https://github.com/AdCodicem/panoptic/actions/workflows/ci.yml/badge.svg)](https://github.com/AdCodicem/panoptic/actions/workflows/ci.yml)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/AdCodicem/panoptic/badge)](https://scorecard.dev/viewer/?uri=github.com/AdCodicem/panoptic)
[![License](https://img.shields.io/github/license/AdCodicem/panoptic)](LICENSE)

Panoptic is a self-hosted platform that gives an IT department one view of its
whole portfolio of software projects, across a company and its subsidiaries:
architecture, technologies, licenses, code quality and security.

> **Status: walking skeleton in progress.** No release exists yet and there is
> nothing to install. The repository holds the competitive benchmark, the
> requirements, the decisions taken so far, the roadmap, and the server and
> web interface that milestone [M01](docs/milestones/M01.md) is turning into
> a first runnable version: today they answer their health and their version.

## Why

The tools that analyze code stop at the repository, and the tools that show a
portfolio do not analyze code. Code quality platforms, application security
platforms, software catalogs and enterprise architecture repositories each
cover a part, most of the useful parts sit behind enterprise editions, and
none connects a subsidiary to the dependencies of the code it runs
([benchmark](docs/benchmark.md)). Panoptic orchestrates proven open-source
analysis engines, normalizes what they find, and adds what is missing: the
organization tree, access rights, policies, architecture documentation and
dashboards for every audience, in one image anyone can run.

## What it will do

For each project, and rolled up along the organization tree:

- **Architecture**: diagrams written as code, generated, drawn in the
  interface or imported; relations with external systems.
- **Inventory**: operating systems, container images, languages, frameworks
  and dependencies; software bills of materials; the dependency graph;
  end-of-life dates.
- **Licenses**: detection, open source or commercial, policies.
- **Code quality**: code smells, duplication, complexity, coverage, with
  rules on all the code or on new code only.
- **Security**: static analysis, secrets, known vulnerabilities,
  infrastructure-as-code misconfiguration, imported dynamic analysis results.
- **Policies**: quality gates inherited from the group down to the project,
  feedback on pull requests (GitHub, GitLab, Azure DevOps), compliance
  reports.
- **Technology framework**: architects state, zone by zone, which
  technologies are recommended, discouraged or forbidden; projects are
  measured against it, and a team can submit an architecture dossier for
  early feedback.
- **Access control**: every user sees only what their roles allow.

Languages and formats in scope: C#, Java, JavaScript, TypeScript, PHP, SQL
dialects, Ruby, Python, Rust, Dockerfile, Kubernetes, Helm and Terraform.

The full list, with the decisions behind it, is in the
[requirements](docs/requirements.md).

## Install

No release exists yet, so there is no image to pull: for now Panoptic is
installed from source. With Docker and its Compose plugin, from a clone of
this repository:

```bash
docker compose --file deploy/compose/compose.yaml up --detach --wait
```

It builds the image, starts PostgreSQL, applies the database migrations and
starts the server, then returns when it is healthy. Open
<http://localhost:8080>: the walking skeleton shows one screen and the
version it runs. A database password is generated at the first start; none
ships. Settings, upgrades and removal are in
[deploy/compose](deploy/compose/README.md).

Panoptic has no sign-in yet: keep it on your machine. A published image, a
Helm chart and a scanner for continuous integration pipelines follow
([roadmap](docs/roadmap.md)).

## Documentation

| Document | What it holds |
| --- | --- |
| [Requirements](docs/requirements.md) | Scope, audiences, constraints and the decisions of the framing |
| [Benchmark](docs/benchmark.md) | Competing products, reusable open-source engines, and the gaps Panoptic fills |
| [Roadmap](docs/roadmap.md) | The milestones, in order, and the open questions |
| [Architecture](ARCHITECTURE.md) | The target shape of the system |
| [Decision records](docs/adr/) | Why each structuring choice was made |

## Versioning

Panoptic will follow [Semantic Versioning](https://semver.org/). Releases and
their notes will be generated from
[Conventional Commits](https://www.conventionalcommits.org/); pull request
titles already follow them, so the history is ready when the release pipeline
arrives with milestone M01. While the version is 0.x, a minor release may
contain breaking changes.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Found a security issue? Follow
[SECURITY.md](SECURITY.md) instead of opening a public issue.

## License

Apache License 2.0: see [LICENSE](LICENSE) and [NOTICE](NOTICE).

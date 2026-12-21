# Requirements

What Panoptic must do, for whom, and under which constraints. This document is
the outcome of the framing held with the product owner on 2026-12-21; the
[benchmark](benchmark.md) is its evidence and the [roadmap](roadmap.md) its
order of delivery. A requirement changes through a pull request on this file.

## Vision

An IT department runs dozens to thousands of software projects, spread over a
company and its subsidiaries, each with its own stack, pipeline and habits.
Panoptic gives one place to answer, for a project or for any part of the
organization:

- What is it made of, and is any of it obsolete, vulnerable or badly licensed?
- How is it built, and what does it depend on outside itself?
- Is its code healthy and safe, and is it getting better or worse?
- Does it respect the rules the organization has set?

Panoptic is open source (Apache-2.0), self-hosted, and delivered as a
container image. It does not write its own analyzers: it orchestrates existing
open-source engines, ingests the reports other tools already produce, and adds
the organization tree, access rights, policies, architecture documentation and
dashboards.

## Audiences

| Audience | What they come for |
| --- | --- |
| IT management (CIO, CTO, executives) | The state of the portfolio: health, risks and trends per subsidiary, comparisons, exports for committees |
| Architects | The map: technologies in use, obsolescence, dependencies between projects and with external systems, architecture documentation |
| Tech leads and developers | Their project: quality and debt, the detail of each finding, results on each pull request |
| Security and legal | Vulnerabilities, secrets, licenses, compliance with policies and standards, audit trails |

## Vocabulary

| Term | Meaning |
| --- | --- |
| Organization tree | The hierarchy a Panoptic instance manages: group, subsidiaries, business units, teams, projects. Its depth is free |
| Project | The unit Panoptic supervises: an application or a service. It maps to one or several repositories, and a repository may hold several projects |
| Engine | A third-party open-source tool Panoptic runs: a scanner, an SBOM generator, a linter |
| Finding | One problem reported by an engine or an imported report, normalized, with a stable fingerprint |
| Component | One element of a project's inventory: a package, a container image, an operating system, a runtime |
| Policy | A set of rules a scope must respect, inherited down the organization tree |
| Knowledge base | Data the engines need and that changes over time: vulnerability databases, license data, end-of-life dates, rule packs |

## Functional requirements

Identifiers are stable: a requirement that is dropped keeps its number.

### Architecture diagrams

- **ARC-1** A project shows diagrams of its technical, software, functional
  and infrastructure architecture.
- **ARC-2** Diagrams written as code in the repository (Structurizr DSL or
  LikeC4 for C4 models, Mermaid, PlantUML, D2) are rendered by Panoptic and
  kept per commit, so their history follows the code's.
- **ARC-3** Diagrams can be generated from what the analysis found: the
  dependency graph, infrastructure as code (Terraform, Kubernetes, Helm,
  docker-compose) and declared relations.
- **ARC-4** Diagrams can be drawn and edited in the interface, and stored by
  Panoptic.
- **ARC-5** Files (images, PDF, draw.io) can be uploaded, and links to
  diagrams kept elsewhere can be attached.

### Technology inventory and SBOM

- **INV-1** A project lists its technologies: operating systems, container
  base images and images built, languages, frameworks, runtimes, package
  dependencies with their versions.
- **INV-2** Panoptic produces a software bill of materials per project and
  version, and ingests one produced elsewhere (CycloneDX, SPDX).
- **INV-3** SBOMs and inventories can be exported (CycloneDX, SPDX).
- **INV-4** The inventory flags components that reached or approach their end
  of support, with the dates.
- **INV-5** Any component can be searched across the portfolio ("where do we
  use this package, in which versions").

### Licenses

- **LIC-1** Each component carries its license, declared or detected, as an
  SPDX identifier or expression where one exists.
- **LIC-2** Licenses are classified (permissive, weak copyleft, strong
  copyleft, network copyleft, commercial, unknown) and the classification is
  editable.
- **LIC-3** Commercial licenses that no scanner can detect (a paid library, a
  database, a SaaS subscription) can be declared on a project.
- **LIC-4** License policies allow, flag or forbid licenses per scope.

### Relations with external systems

- **REL-1** A project shows the systems it interacts with outside itself:
  APIs consumed and exposed, databases, message brokers, SaaS, other projects
  of the portfolio.
- **REL-2** Relations can be declared in a file versioned in the repository.
- **REL-3** Relations are discovered statically from code and configuration
  (API specifications, connection settings, infrastructure as code,
  Kubernetes manifests).
- **REL-4** Systems that have no repository (packaged software, SaaS, partner
  systems) and their relations can be entered in the interface.
- **REL-5** Declared and discovered relations are shown side by side, and
  their differences are visible.
- **REL-6** Relations between projects form a landscape map of the portfolio.

### Code quality

- **QUA-1** Panoptic reports code smells, duplication, complexity and size
  for the languages in scope.
- **QUA-2** Test coverage is imported from the reports the build produces
  (Cobertura, JaCoCo, LCOV, OpenCover, Clover).
- **QUA-3** Findings produced by other tools are imported as SARIF.
- **QUA-4** Every measure exists for the whole code and for new code, where
  new code is defined per project (since a reference branch, a version, a
  date or a number of days).
- **QUA-5** A finding has a lifecycle: open, fixed, false positive, accepted
  risk with an expiry date; decisions are attributed and audited.

### Security

- **SEC-1** Static application security testing for the languages in scope.
- **SEC-2** Secrets detected in the code and its history.
- **SEC-3** Known vulnerabilities (CVE) in dependencies, container images and
  operating system packages, with exploitability data (EPSS, known exploited
  vulnerabilities) and VEX statements.
- **SEC-4** Misconfiguration and anti-patterns in infrastructure as code:
  Dockerfile, Kubernetes, Helm, Terraform.
- **SEC-5** Dynamic analysis results (ZAP, Nuclei) are imported first;
  running the scans from Panoptic comes later.
- **SEC-6** Security findings are classified by recognized taxonomies (CWE,
  OWASP Top 10).

### Dependency graph

- **DEP-1** A project shows the graph of its direct and transitive
  dependencies, and the path that brings each component in.
- **DEP-2** The graph links a vulnerable or forbidden component to the direct
  dependency to update.
- **DEP-3** A project shows the graph of its own code: modules, the calls and
  imports between them, and the clusters they form. The graph is stored in a
  model owned by Panoptic and feeds the generated diagrams (ARC-3) and the
  discovered relations (REL-3). The engine that builds it is under
  evaluation ([benchmark](benchmark.md#graphify)).

### Languages

- **LNG-1** In scope: C#, Java, JavaScript, TypeScript, PHP, SQL dialects,
  Ruby, Python, Rust, Dockerfile, Kubernetes manifests, Helm charts,
  Terraform.
- **LNG-2** Adding a language or an engine does not require changing the
  core: engines plug in through a contract based on standard formats.

### Policies and pull request feedback

- **POL-1** Rules and policies (quality gates) apply either to the whole code
  or to new code only.
- **POL-2** Default policies are defined in the interface at any level of the
  organization tree and inherited downward.
- **POL-3** A project can adjust its policy in a file versioned in its
  repository, within the limits the upper levels allow.
- **POL-4** Exemptions are possible, with a reason, an author and an expiry
  date, and are audited.
- **PRF-1** Panoptic comments on pull requests and reports a status that can
  block the merge: on GitHub first, then GitLab and Azure DevOps.
- **PRF-2** The same evaluation is available to any pipeline as the exit code
  of the scanner.

### Portfolio and dashboards

- **PFO-1** An instance manages an organization tree of free depth: group,
  subsidiaries, business units, teams, projects.
- **PFO-2** Every indicator rolls up along the tree, with its history and
  trend.
- **PFO-3** Dashboards serve the four audiences, and can be filtered, compared
  between scopes and exported.
- **PFO-4** Repository health scorecards give each project a maturity level
  from checks such as: an owner, a README, continuous integration, tests,
  branch protection, up-to-date architecture documentation.
- **PFO-5** Hotspots and knowledge risk are computed from the Git history:
  files that are both complex and often changed, code known by a single
  person, the project's activity.
- **PFO-6** Delivery metrics (deployment frequency, lead time for changes,
  change failure rate, time to restore) are computed from the deployment
  pipelines.

### Access control

- **ACL-1** Users authenticate through OpenID Connect (single sign-on); a
  local administrator account exists for bootstrap and recovery.
- **ACL-2** Roles are granted to a user or a group on a node of the
  organization tree and inherited downward. A project a user has no right on
  is invisible to them, in pages, searches, roll-ups and exports alike.
- **ACL-3** Inside a visible project, sensitive classes of data
  (vulnerabilities, detected secrets, code excerpts, licenses) can be
  restricted to dedicated roles.
- **ACL-4** Rights can mirror the source platform: a user sees a project when
  they have access to its repository on GitHub, GitLab or Azure DevOps.
- **ACL-5** Rights can be granted or removed for one user on one project, as
  an exception to inherited roles.
- **ACL-6** Pipelines and integrations authenticate with tokens scoped to a
  project or a node, never with a user's credentials.
- **ACL-7** Access decisions and administrative actions are recorded in an
  audit log.

### Integrations

- **INT-1** Source platforms: GitHub (cloud and Enterprise Server), GitLab
  (cloud and self-managed), Azure DevOps. They provide repository discovery,
  pull request feedback and, optionally, rights.
- **INT-2** A documented REST API (OpenAPI) covers everything the interface
  does; signed webhooks announce events such as an analysis completed or a
  policy violated.
- **INT-3** Notifications by Slack, Microsoft Teams and email, subscribed per
  scope.
- **INT-4** Tickets created and followed in Jira, Azure Boards, GitHub Issues
  or GitLab Issues from a finding.
- **INT-5** Exports: PDF reports, CSV and JSON data, SBOM and findings in
  their standard formats.
- **INT-6** An optional connector exchanges data with OWASP Dependency-Track
  for organizations that already run it.

### Compliance reports

- **CMP-1** Reports present Panoptic's evidence against recognized
  frameworks: ISO/IEC 27001 (Annex A controls on secure development,
  vulnerability management and assets), OWASP Top 10 and ASVS, CWE Top 25,
  European regulation (Cyber Resilience Act, NIS2, DORA), PCI DSS and SOC 2.
- **CMP-2** A report states what Panoptic can evidence and what it cannot: it
  supports an audit and never claims a certification.

### Optional AI assistance

- **AI-1** Generative AI features are optional and can be switched off for
  the whole instance; nothing else depends on them.
- **AI-2** The model provider is configurable, including a model hosted
  locally, so that no code leaves an isolated network.
- **AI-3** Candidate uses: explaining a finding, suggesting a fix, summarizing
  a project's state, helping to draft a diagram.

## Non-functional requirements

- **OPS-1 Distribution.** A container image for the server; a docker-compose
  file to start in one command; a Helm chart for Kubernetes; a scanner as an
  image and as a command-line tool; ready-made pipeline integrations (GitHub
  Action, GitLab CI component, Azure Pipelines task).
- **OPS-2 Analysis execution.** Hybrid: the scanner runs in a pipeline and
  pushes its results, and the server can also clone and analyze repositories
  on a schedule, for projects without a pipeline.
- **OPS-3 Scale.** More than 5,000 repositories on one instance: analysis
  workers scale separately from the server, and no design choice assumes a
  single machine.
- **OPS-4 Isolated networks.** By default Panoptic reaches its knowledge
  bases over the network, through a configurable proxy or internal mirror. It
  must also run with no outbound access at all, its knowledge bases being
  updated by hand from downloadable bundles.
- **OPS-5 Tenancy.** One instance serves one group (single tenant). The data
  model carries a tenant identifier from the start, so that a hosted
  multi-tenant offer stays possible without a rewrite.
- **OPS-6 Storage.** PostgreSQL only.
- **OPS-7 Stack.** .NET 11 for the server, the workers and the scanner;
  React and TypeScript for the interface.
- **OPS-8 Language.** Code, documentation and interface in English; the
  interface is translatable from the start and ships in English and French.
- **OPS-9 Engine isolation.** Engines analyze code Panoptic does not control:
  each runs as a separate process or container, pinned by digest, without
  credentials and without network access unless it needs a knowledge base.
- **OPS-10 Licensing of what ships.** The default distribution bundles only
  engines whose license allows it, and lists each with its version, license
  and source ([ADR 0002](adr/0002-license-and-third-party-engines.md)).
- **OPS-11 Reproducibility.** A result can be traced to the engine, its
  version, its rules and its knowledge base version; an analysis that feeds a
  policy gives the same result when run again on the same inputs.

## Decisions of the framing

Taken by the product owner on 2026-12-21. Those that are costly to reverse
have a decision record.

| # | Subject | Decision | Record |
| --- | --- | --- | --- |
| D01 | License | Open source, Apache-2.0 | [0002](adr/0002-license-and-third-party-engines.md) |
| D02 | Deployment | Self-hosted single tenant first; data model ready for a later multi-tenant service | [0007](adr/0007-single-tenant-first-tenant-ready-model.md) |
| D03 | Stack | .NET 11, React and TypeScript, PostgreSQL only | [0003](adr/0003-technology-stack.md) |
| D04 | Source platforms | GitHub, GitLab, Azure DevOps; GitHub first | |
| D05 | Access rights | Scoped roles inherited down the tree, restrictions per class of data, rights mirrored from repositories, per-user grants and exceptions | [0008](adr/0008-access-control-model.md) |
| D06 | Authentication | OpenID Connect plus a local administrator | [0008](adr/0008-access-control-model.md) |
| D07 | Where analyses run | Hybrid: scanner in the pipeline and scheduled server-side scans | [0005](adr/0005-hybrid-analysis-execution.md) |
| D08 | Engines | Orchestrate open-source engines and import external reports; no in-house analyzer | [0004](adr/0004-orchestrate-engines-and-normalize.md) |
| D09 | Diagrams | As code, generated, edited in the interface, imported or linked | |
| D10 | External relations | Declared in the repository, discovered statically, entered in the interface | |
| D11 | Policies | Interface and versioned file, with inheritance and bounded overrides | |
| D12 | Dynamic analysis | Import results first, orchestration later | |
| D13 | First functional scope | Inventory, SBOM, licenses and vulnerabilities; code quality and security; portfolio and rights. Architecture mapping follows | |
| D14 | Audiences | IT management, architects, tech leads and developers, security and legal | |
| D15 | Scale | More than 5,000 repositories | |
| D16 | Network | Connected with a configurable mirror; must also run isolated, with manual knowledge-base updates | |
| D17 | Generative AI | Optional, switchable off, configurable provider including local | |
| D18 | Language | English everywhere; interface translatable, English and French | |
| D19 | Distribution | Server image, docker-compose, Helm chart, scanner, pipeline integrations | |
| D20 | Outbound integrations | Webhooks and API, messaging, tickets, exports, standards-based reports | |
| D21 | Compliance frameworks | ISO/IEC 27001, OWASP and CWE, European regulation, PCI DSS and SOC 2 | |
| D22 | Additional indicators | Obsolescence, repository health scorecards, hotspots and knowledge risk, delivery metrics | |
| D23 | SBOM storage | Panoptic's own model, with an optional Dependency-Track connector | [0006](adr/0006-own-inventory-model.md) |

## Assumptions to confirm

Not asked during the framing; taken as defaults until the product owner says
otherwise.

| # | Assumption |
| --- | --- |
| A1 | A project is described in the repository with a Backstage `catalog-info.yaml`, extended by `panoptic.io/*` annotations, rather than a new format ([ADR 0009](adr/0009-project-descriptor.md), proposed) |
| A2 | Panoptic does not keep source code beyond an analysis. It keeps the excerpts around findings, which form a restricted class of data (ACL-3) |
| A3 | The history of analyses is kept to draw trends; the retention period is configurable |
| A4 | The static analysis rules that ship are a pack curated by the project, because no maintained rule set may be redistributed ([benchmark](benchmark.md#rule-content-is-the-gap)); users can load their own rules |
| A5 | The interface targets current evergreen browsers and WCAG 2.2 level AA |
| A6 | The default image contains engines under copyleft licenses run as separate executables; whether a variant without them is needed is an open question of the roadmap |

## Out of scope for now

Each can come back through the roadmap's open questions.

- Bitbucket, as a source platform.
- Relations observed at run time (OpenTelemetry traces, service mesh).
- SAML and SCIM provisioning; LDAP.
- SQL Server or any database other than PostgreSQL.
- In-house analyzers, including for SQL dialects, where open-source coverage
  is weakest.
- IDE plugins.
- A Backstage plugin exposing Panoptic's data.

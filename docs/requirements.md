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
| Technology framework | What architects expect projects to use: for each zone, the status of each technology |
| Zone | A place a project runs in, as the framework names it: an environment, a trust zone or an administration zone |
| Architecture dossier | A standardized description a project team submits: its stack, zones, data, external interfaces and non-functional requirements |
| Connection | A configured link to one instance of a source platform, in the cloud or self-hosted: its address, its credentials and what it discovers there |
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
- **QUA-6** A finding explains its rule: why it matters, a non-compliant and
  a compliant example, and, where the engine provides one, a suggested fix.
- **QUA-7** A code smell that is acceptable in its context can be dismissed
  with a reason: for one occurrence from the interface, or for a file or a
  path pattern in the project's policy file. A suppression written in the
  code with the engine's own syntax is honored and reported. Dismissing is a
  permission, and dismissed findings stay visible and audited.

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
- **POL-5** From a finding, a developer can ask for its rule to be
  re-evaluated: its severity, its parameters or its presence in the policy.
  The request reaches the role that manages the policy where the rule is
  set, is decided with a reason, and is kept and audited.
- **PRF-1** Panoptic comments on pull requests and reports a status that can
  block the merge: on GitHub first, then GitLab and Azure DevOps.
- **PRF-2** The same evaluation is available to any pipeline as the exit code
  of the scanner.
- **PRF-3** Feedback on a pull request combines a status check, one summary
  comment kept up to date, and comments on the changed lines, with the
  rule's explanation and a suggested fix where one exists. Which of these
  are used is configurable per scope.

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

### Technology framework and architecture dossier

- **TEC-1** A technology framework states what projects are expected to use.
  It is written by the roles that hold the right to (architects, typically),
  attached to a node of the organization tree and inherited downward, and
  versioned: a version is drafted, then published. Each entry says what
  lower levels may do with it: nothing, make it stricter, or change it
  freely; lower levels can always add zones and technologies of their own.
- **TEC-2** A framework defines zones of three kinds: environments (for
  example development, production), trust zones (for example exposed to the
  Internet, internal, restricted) and administration zones.
- **TEC-3** In each zone, a technology, or a range of its versions, has one
  status: recommended, discouraged, forbidden, by exemption (allowed only
  with an architect's exemption) or experimental (allowed outside production,
  or with an exemption). Technologies come from a catalog fed by the
  inventory and completed by hand for what no analysis detects.
- **TEC-4** An exemption is asked for by a project and granted or refused by
  an architect, for one technology in one zone, with a reason and an expiry
  date; it is audited.
- **TEC-5** A published version of the framework is what new projects are
  expected to respect. Projects that existed before it are measured against
  it too, and the measure tells the two apart.
- **TEC-6** A project states the zones each of its parts is deployed in.
  Panoptic compares the technologies it found and those the project declared
  with the framework, lists the gaps, and computes a compliance measure that
  rolls up along the organization tree like any other (PFO-2).
- **TEC-7** A project team can submit a standardized architecture dossier: a
  structured file in a format Panoptic publishes, versioned in the repository
  or sent through the API, or the same content entered as a form for a
  project that has no repository yet. It holds the technology stack, the
  zones and the hosting, the data and their classification, the external
  interfaces, and the non-functional requirements.
- **TEC-8** A submitted dossier gets an immediate automatic comparison with
  the framework, then a review by an architect: comments, exemptions granted
  or refused, and an opinion (favorable, favorable with reservations,
  unfavorable) that is dated and audited.
- **TEC-9** Once the project has code, Panoptic shows the differences between
  what the dossier declared and what the analysis found, and an opinion given
  on a dossier the code no longer matches is marked as outdated.
- **TEC-10** A policy can use the framework, for example to fail a pull
  request that introduces a forbidden technology. The default policy does
  not; the condition is set at any level of the tree and inherited with
  bounds, like every other policy condition (POL-2).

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

### User account

- **USR-1** Every user has an account page for what concerns only them:
  their profile, their preferences, the security of their account, their
  rights and their personal data.
- **USR-2** The profile (name, email address, picture) comes from the
  identity provider. Panoptic shows it read-only and refreshes it at each
  sign-in.
- **USR-3** A user chooses the language of the interface, its theme (light,
  dark or the system's), their time zone and their date format. Preferences
  are stored on the server and follow the user from one device to another.
- **USR-4** A user chooses the dashboard and the scope shown when they sign
  in.
- **USR-5** A user chooses which events they are notified of, through which
  channel and how often, among those their scopes subscribe to (INT-3).
- **USR-6** A user sees their own rights: their roles, the nodes they apply
  to, and where each comes from (a group, the source platform, an exception).
  Nothing is said of what they may not see.
- **USR-7** A user sees their active sessions and their recent sign-ins, and
  can end a session. The local administrator changes their password there.
- **USR-8** A user links and unlinks their accounts on source platforms,
  which mirrored rights rely on (ACL-4).
- **USR-9** A user can create personal API tokens for their own scripts. A
  token acts with its owner's rights or a subset of them, expires, is shown
  once and can be revoked by its owner or an administrator. Pipelines keep
  using tokens bound to a project or a node (ACL-6), and an instance can turn
  personal tokens off.
- **USR-10** A user can export the personal data Panoptic holds about them,
  and ask for their account to be deleted. What must be kept, such as the
  audit log, is kept without their identity. Every feature that stores
  personal data takes part in both.

### Integrations

- **INT-1** Source platforms: GitHub (github.com and Enterprise Server),
  GitLab (gitlab.com and self-managed, its free edition included) and Azure
  DevOps Services. They provide repository discovery, pull request feedback
  and, optionally, rights. A self-hosted platform is supported in the
  versions its vendor still maintains.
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
- **INT-7** An instance holds any number of connections to source platforms,
  several to the same platform included: github.com beside an Enterprise
  Server, gitlab.com beside one self-managed GitLab per subsidiary. Each
  connection has its own address, its own credentials and its own
  repositories.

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
- **OPS-12 Private certificate authorities.** Self-hosted platforms and
  identity providers often present certificates signed by an internal
  authority. An administrator adds the authorities Panoptic trusts, for the
  whole instance or for one connection, without rebuilding an image. The
  server, the workers, their clones and the scanner honor them, and nothing
  lets certificate verification be switched off.

## Decisions of the framing

Taken by the product owner on 2026-12-21 (D01 to D23) and on 2026-12-22
(D24 to D55, when the first functional scope, the technology framework, the
user account and the connections to source platforms were specified). Those
that are costly to reverse have a decision record.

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
| D24 | Local development | Aspire: one command starts the server, the interface, PostgreSQL and an identity provider. Production deliverables stay docker-compose and Helm | [0014](adr/0014-local-development-with-aspire.md) |
| D25 | Interface components | Mantine | |
| D26 | Roles | Predefined roles, and custom roles from the first version of access control (M02) | [0008](adr/0008-access-control-model.md) |
| D27 | Identity providers | Keycloak in the automated tests and the demonstration setup; a configuration guide for Microsoft Entra ID | |
| D28 | Placing repositories in the tree | Mapping rules first, then the owner the descriptor declares, then a manual move; what no rule places waits in an "Unassigned" node only administrators see | |
| D29 | Repositories and projects | Many-to-many from the start: one project per repository by default, a project can group repositories, a repository can hold several projects by path | |
| D30 | Engine isolation | Engines are bundled in the worker and scanner images and run as confined child processes; running them as Kubernetes Jobs is added with the Helm chart (M12) | [0010](adr/0010-engine-isolation.md) |
| D31 | Project descriptor | Backstage's `catalog-info.yaml` with `panoptic.io/*` annotations (was assumption A1) | [0009](adr/0009-project-descriptor.md) |
| D32 | Languages of the first scope | Every language of LNG-1 gets dedicated rules in M06; none is postponed | |
| D33 | Language-native linters | In the project's pipeline through the scanner, and also on the server for those that need no build | [0005](adr/0005-hybrid-analysis-execution.md) |
| D34 | License detection depth | Licenses declared by packages by default; full-text detection (ScanCode) on demand, per project or per policy | |
| D35 | Pull request feedback | A status check, a summary comment, comments on lines (configurable), with explanations and suggested fixes (PRF-3, QUA-6) | |
| D36 | Default policy | Blocking on new code: a blocker or critical finding, a secret, a critical or high vulnerability that has a fix, coverage under 80 % or duplication over 3 %. Existing code is measured without blocking | |
| D37 | New code, by default | On a pull request, the difference with the target branch; on the main branch, since the previous version, or the last 30 days when there is none | |
| D38 | Dashboards of the first scope | One predefined dashboard per audience, with filters, comparison and export, plus saved and shared views | |
| D39 | Dismissing findings, questioning rules | Acceptable code smells can be dismissed (QUA-7); developers can ask the policy's managers to re-evaluate a rule (POL-5) | |
| D40 | Source code, rules, accessibility, copyleft engines | Assumptions A2, A4, A5 and A6 confirmed as written below | |
| D41 | Technology framework | Architects define, per zone (environment, trust zone, administration zone), the status of each technology: recommended, discouraged, forbidden, by exemption, experimental. Projects are compared with it and their compliance is measured (TEC-1 to TEC-6) | |
| D42 | Architecture dossier | A standardized, structured file, versioned or sent by API, or a form for a project without a repository; it holds the stack, the zones and hosting, the data, the external interfaces and the non-functional requirements (TEC-7) | |
| D43 | Review of a dossier | Automatic comparison with the framework, then an architect's review ending in an opinion (TEC-8) | |
| D44 | Place of the framework in the roadmap | A milestone of its own, M09, right after the first functional scope | |
| D45 | History of measures (A3) | One point a day for a year, then one a week, then one a month, kept without limit; an administrator can change each period | |
| D46 | Inheritance of the technology framework (A7) | Bounds set by the upper level, entry by entry, as for policies: locked, stricter only, or free. Lower levels add zones and technologies of their own | |
| D47 | Blocking on the technology framework (A8) | Compliance is a measure. Failing a pull request on a forbidden technology is a policy condition, absent from the default policy, that each level of the tree can set within the bounds of POL-2 | |
| D48 | Dossier against analysis (A9) | Differences are shown, and an opinion on a dossier the code no longer matches is marked as outdated | |
| D49 | User account | Every user manages their own account: language, theme and time zone, default dashboard and scope, notification preferences, their rights, sessions and sign-ins, linked accounts, personal API tokens, export and deletion of their personal data (USR-1 to USR-10) | |
| D50 | Source of the profile | Name, email address and picture come from the identity provider, read-only in Panoptic and refreshed at each sign-in | |
| D51 | Personal API tokens | Allowed for a user's own scripts, with the owner's rights or less; pipelines keep project and node tokens (ACL-6) | |
| D52 | Place of the user account in the roadmap | The account page and its base arrive with identity in M02; later milestones add their part: linked accounts (M03, M11), default dashboard (M08), notifications (M16) | |
| D53 | Connections to source platforms | Any number, on every platform and several to the same one, each with its own address, credentials and trusted certificate authorities (INT-7, OPS-12); in the model from M03 | |
| D54 | Self-managed GitLab | Supported like gitlab.com, with M11 as planned; its free edition is enough for every feature, and what the paid editions add is used only where it is present | |
| D55 | Azure DevOps Server | Azure DevOps Services only; the on-premises Server is an open question of the roadmap | |
| D56 | Solution structure | A modular monolith: one module per business area, reached through its contracts only, enforced by architecture tests; Minimal APIs and Mediator | [0011](adr/0011-solution-structure.md) |
| D57 | Interface foundations | Vite and pnpm; Mantine with one theme file; i18next with typed catalogs; Vitest, Playwright and axe for WCAG 2.2 AA; current and previous versions of the evergreen browsers | [0012](adr/0012-interface-foundations.md) |
| D58 | Database migrations | One PostgreSQL schema per module; committed code-first migrations applied by `Panoptic.Server migrate` once per deployment; the server never changes the schema and is not ready while a migration is pending | [0013](adr/0013-database-migrations.md) |
| D59 | Releases | Merging publishes nothing; a dispatch approved in the `release` environment pushes to GHCR the image the run built, scanned and started, attested (provenance and SBOM); semantic-release versions in 0.x, in a job that holds neither the registry write nor the signing identity; immutable releases | [0015](adr/0015-release-pipeline.md), [0016](adr/0016-release-jobs.md) |

## Assumptions of the framing

Taken as defaults during the framing. The product owner confirmed or
replaced all of them on 2026-12-22; none is left to confirm.

| # | Assumption |
| --- | --- |
| A1 | Confirmed (D31). A project is described in the repository with a Backstage `catalog-info.yaml`, extended by `panoptic.io/*` annotations, rather than a new format ([ADR 0009](adr/0009-project-descriptor.md)) |
| A2 | Confirmed. Panoptic does not keep source code beyond an analysis. It keeps the excerpts around findings, which form a restricted class of data (ACL-3) |
| A3 | Confirmed and made precise (D45). The history of analyses is kept to draw trends; the retention period is configurable |
| A4 | Confirmed. The static analysis rules that ship are a pack curated by the project, because no maintained rule set may be redistributed ([benchmark](benchmark.md#rule-content-is-the-gap)); users can load their own rules |
| A5 | Confirmed. The interface targets current evergreen browsers and WCAG 2.2 level AA |
| A6 | Confirmed. The default image contains engines under copyleft licenses run as separate executables; whether a variant without them is needed is an open question of the roadmap |
| A7 | Replaced (D46). The assumption was that a subsidiary could only make the group's framework stricter or complete it; the group now sets, entry by entry, what lower levels may do (TEC-1) |
| A8 | Confirmed (D47). Compliance with the framework is a measure; blocking a pull request on a forbidden technology is a condition a policy can add, absent from the default policy (TEC-10) |
| A9 | Confirmed (D48). Panoptic shows the differences between the dossier and what the analysis found (TEC-9) |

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

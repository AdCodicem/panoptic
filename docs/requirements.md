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
| Project | The unit Panoptic supervises: an application or a service, made of one or several building blocks. It maps to any number of repositories, none included: a project can be known by what is declared about it alone. A repository may hold several projects |
| Building block | One part of a project that runs (an API, a front end, a worker, a batch, a function) or that holds or carries its data (a database, a broker, a cache). The C4 model calls it a container |
| Published service | What a project offers to other projects under a name, such as single sign-on: carried by one of its building blocks, described by a contract when there is one |
| Infrastructure resource | What building blocks run on or are reached through: a managed service, a cluster, a machine, a gateway. Several projects can share one |
| Engine | A third-party open-source tool Panoptic runs: a scanner, an SBOM generator, a linter |
| Finding | One problem reported by an engine or an imported report, normalized, with a stable fingerprint |
| Component | One element of a project's inventory: a package, a container image, an operating system, a runtime. A Backstage Component is something else: it describes a building block |
| Policy | A set of rules a scope must respect, inherited down the organization tree |
| Technology framework | What architects expect projects to use: for each zone, the status of each technology. It is versioned, and each level of the organization tree can have its own |
| Transition | The time during which the previous version of a framework is still accepted, once a new one is published |
| Exemption | A permission to depart from a rule, or from the technology framework, for a stated reason and until a stated date |
| Approval | The decision, by one or several architects, that a project respects given versions of the technology framework, its exemptions included |
| Setting | A policy, a rule or a default value a level of the organization tree can set. The levels below inherit it, or override it when they are allowed to |
| Zone | A place a project runs in, as the framework names it: an environment, a trust zone or an administration zone |
| Architecture dossier | A standardized description a project team submits: its stack, zones, data, external interfaces and non-functional requirements |
| Connection | A configured link to one instance of a source platform, in the cloud or self-hosted: its address, its credentials and what it discovers there |
| Knowledge base | Data the engines need and that changes over time: vulnerability databases, license data, end-of-life dates, rule packs |

## Functional requirements

Identifiers are stable: a requirement that is dropped keeps its number.

### Building blocks and published services

- **BLK-1** A project is made of building blocks. They are declared in the
  project's descriptor, discovered in its code (Dockerfile, docker-compose,
  Kubernetes, Helm, Terraform) or entered in the interface. A project for
  which nothing is declared or found has one, the whole project.
- **BLK-2** Every result and every measure is attached to the building block
  it comes from and rolls up to the project. What belongs to no block stays
  with the project itself.
- **BLK-3** A project publishes the services other projects consume. Each has
  a name, an owner, the building block that carries it, its contract when
  there is one (OpenAPI, AsyncAPI), and the trust zones it is exposed in.
- **BLK-4** A project that consumes another one is linked to the service it
  consumes, never to the building block behind it. The relation exists as
  soon as the consumer declares it or an analysis finds it; the provider sees
  its consumers and can report a relation as wrong.
- **BLK-5** A project can spread over several repositories. A repository joins
  a project held by another one once an administrator of that project, or a
  rule set by an administrator, accepts it; until then it is a project of its
  own.
- **BLK-6** A project can have no repository at all and rest on declarations
  only, such as an off-the-shelf identity server the organization runs. It is
  a project like any other: a place in the organization tree, an owner,
  rights, building blocks, services, relations, infrastructure, technologies,
  licenses and a criticality, entered in the interface, through the API or in
  a descriptor kept in another repository. What only an analysis can measure
  is shown as not measured, never as zero or as healthy. A repository can be
  attached later without losing anything.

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
- **REL-4** Systems outside the portfolio (SaaS, partner systems, software
  somebody else runs) and their relations can be entered in the interface. A
  system the organization runs is a project, with or without a repository
  (BLK-6).
- **REL-5** Declared and discovered relations are shown side by side, and
  their differences are visible.
- **REL-6** Relations between projects form a landscape map of the portfolio
  (MAP-1).

### Application and infrastructure map

- **MAP-1** One map goes from the portfolio to a project, to its building
  blocks, to the infrastructure under them, and from a project to those it is
  related to. Zooming on an element opens it and zooming out closes it; a
  breadcrumb, buttons and the keyboard lead to the same places. Every view has
  an address that can be shared, and a table that says the same thing.
- **MAP-2** At its widest, the map groups projects as the reader chooses: by
  the organization tree, by functional domain or by zone.
- **MAP-3** The map shows the infrastructure of the building blocks: the
  managed services they use, where they run (cluster and namespace, virtual
  machine, cloud service, region) and how they are reached (domains, gateways,
  load balancers, trust zones). A resource several projects share is shown
  once, linked to each. This comes from infrastructure as code, the descriptor
  and the interface; Panoptic does not connect to running environments.
- **MAP-4** The map shows one environment at a time, production by default.
- **MAP-5** The reader can lay on the map, within their rights: health and
  security (policy verdict, vulnerabilities, quality), obsolescence,
  compliance with the technology framework, and business criticality.
- **MAP-6** The map answers three questions: what is affected, directly or in
  cascade, when a service, a building block or an infrastructure resource
  fails or changes; by which relations two projects are linked; and what looks
  wrong (cycles between projects, services nobody consumes, services many
  depend on, relations declared and not found). An answer cut short by what
  the reader may not see says so.
- **MAP-7** From the map, those who have the right add the building blocks,
  services, resources and relations the analysis missed, and set aside a wrong
  relation with a reason. What comes from the code is changed in the code.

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
- **POL-6** A building block can have its own policy settings. It is the
  lowest level of the inheritance, under the project, and obeys the same
  bounds.
- **PRF-1** Panoptic comments on pull requests and reports a status that can
  block the merge: on GitHub first, then GitLab and Azure DevOps.
- **PRF-2** The same evaluation is available to any pipeline as the exit code
  of the scanner.
- **PRF-3** Feedback on a pull request combines a status check, one summary
  comment kept up to date, and comments on the changed lines, with the
  rule's explanation and a suggested fix where one exists. Which of these
  are used is configurable per scope.
- **PRF-4** On a project with several building blocks, a pull request gets one
  status per block, each evaluated with the block's policy, and one for the
  code outside any block; the summary comment covers them all. A block the
  pull request does not touch reports a success, so that every status can be
  required on a branch.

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
- **PFO-7** A project has a business criticality, on a scale of four levels an
  instance can rename. The team declares it in the descriptor or the
  interface; an architect or an administrator of the scope can correct it, and
  every change is audited. Dashboards filter on it.
- **PFO-8** Existing projects are brought in bulk, when Panoptic is installed
  or later: from a CSV file, through the API, or by selecting discovered
  repositories, with their place in the tree and what is known of them. An
  import is previewed, reports its errors line by line, and can be run again
  without creating duplicates.
- **PFO-9** Every policy, rule and default value is a setting of the
  organization tree. Any level can set it and the levels below inherit it;
  the level that sets it says whether they must leave it as it is, may make it
  stricter, or may change it freely. Each value shows the level it comes from,
  and every change is audited. A decision already taken keeps the settings of
  the day it was taken. Only what the whole instance shares is set once: the
  identity provider, connections, engines, knowledge bases, AI assistance, the
  retention of the history and the names of the criticality levels.

### Technology framework and architecture dossier

- **TEC-1** A technology framework states what projects are expected to use.
  It is written by the roles that hold the right to (architects, typically),
  attached to a node of the organization tree and inherited downward, and
  versioned: a version is drafted, then published, and a published version
  never changes. Each entry says what lower levels may do with it: nothing,
  make it stricter, or change it freely; lower levels can always add zones
  and technologies of their own.
- **TEC-2** A framework defines zones of three kinds: environments (for
  example development, production), trust zones (for example exposed to the
  Internet, internal, restricted) and administration zones.
- **TEC-3** In each zone, a technology, or a range of its versions, has one
  status: recommended, discouraged, forbidden, by exemption (allowed only
  with an architect's exemption) or experimental (allowed outside production,
  or with an exemption). Discouraged means allowed with a warning, unless the
  framework says that it needs an exemption. Technologies come from a catalog
  fed by the inventory and completed by hand for what no analysis detects.
- **TEC-4** An exemption is asked for by a project, for one technology or a
  range of its versions, in one or several zones, for the whole project or
  for some of its building blocks. It carries a reason, an expiry date, the
  commitment to come back into the framework, the compensating measures and a
  named owner. It is granted or refused by architects with authority on the
  project, one of them at least with authority at the level that wrote the
  entry. When only that higher level decided, the architects below are told
  and can contest with a reason: the exemption stays in force, and the higher
  level has to answer by keeping, changing or withdrawing it. Its longest
  duration is a setting (PFO-9); renewing it is a new decision with its own
  reason, and the number of renewals is shown. A new version of the framework
  leaves it in force until it expires. Every step is audited.
- **TEC-5** The latest published version of the framework is what a new
  project has to respect. Projects that existed before it are measured against
  it too, and the measure tells the two apart.
- **TEC-6** A project states the zones each of its building blocks is deployed
  in. Panoptic compares the technologies it found and those the project
  declared with the framework, lists the gaps, and computes a compliance
  measure that rolls up along the organization tree like any other (PFO-2).
- **TEC-7** A project team can submit a standardized architecture dossier: a
  structured file in a format Panoptic publishes, versioned in the repository
  or sent through the API, or the same content entered as a form for a
  project that has no repository, or none yet. It holds the technology stack,
  the zones and the hosting, the data and their classification, the external
  interfaces, and the non-functional requirements.
- **TEC-8** A team asks for the approval of its project by submitting its
  dossier. The comparison with the framework gives an automatic opinion at
  once; the architects with authority on the project then decide (TEC-23):
  comments, exemptions granted or refused, and an approval or a refusal, with
  a reason, dated and audited.
- **TEC-9** Once the project has code, Panoptic shows the differences between
  what the dossier declared and what the analysis found, and what changed
  since the project was approved. A change that creates no gap leaves the
  approval in place, and an architect can reopen it.
- **TEC-10** A policy can use the framework, for example to fail a pull
  request that introduces a forbidden technology, or one on a project that is
  not approved. The default policy does neither; the condition is set at any
  level of the tree and inherited with bounds, like every other policy
  condition (POL-2).
- **TEC-11** Publishing a version of the framework sets the date until which
  the previous one is still accepted. After that date the previous version is
  withdrawn, and the approvals given against it are obsolete. Each level of
  the tree publishes at its own pace: an approval names the version of every
  framework that applied to the project, and becomes obsolete as soon as one
  of them is withdrawn.
- **TEC-12** An entry can announce its next statuses with their dates, for
  example recommended, then discouraged from one date and forbidden from
  another, without a new version of the framework.
- **TEC-13** The status of a technology can depend on a condition: one status
  where it holds, another elsewhere, for example recommended on Windows and
  forbidden otherwise. A condition bears on the technical environment
  (operating system, processor architecture, hosting), on the presence or
  absence of another technology, on the nature of the project (criticality,
  classification of its data, type of building block, new or existing), or on
  a requirement in free text that a person confirms.
- **TEC-14** A condition Panoptic cannot evaluate is "to confirm": neither in
  order nor a gap, until the team answers and an architect confirms. What an
  analysis found wins over what was declared; the difference is shown, and
  the team can contest it with a reason.
- **TEC-15** Two versions of a framework can be compared, a draft included,
  and so can the frameworks of two nodes. The comparison lists the
  technologies, zones, statuses, dates, version ranges and conditions added,
  removed or changed, says whether each change is stricter or looser, and
  names the projects, among those the reader may see, that it would put out
  of order or back in order.
- **TEC-16** A framework is written in the interface, as a matrix of
  technologies by zones. It can be exported to a structured file and imported
  from one, and Panoptic can propose a first draft from the technologies
  already in use.
- **TEC-17** An approval covers the whole project, against the latest
  published version of each framework that applies to it. It cannot be given
  while a gap has no exemption or a condition is to confirm. An architect's
  authority comes from their role on a node and is inherited by every project
  below it (ACL-2). An architect can start the approval of any project they
  have authority on, without a dossier.
- **TEC-18** An approval is suspended as soon as one of its exemptions expires
  or a gap appears with the versions it was given against, whether the project
  changed or a date of the framework was reached, and comes back once the gap
  is corrected or exempted. How long an approval is valid is a setting
  (PFO-9), which can depend on the business criticality; there is no limit by
  default.
- **TEC-19** When a version is published, Panoptic lists the approved projects
  it creates no gap for, and an architect moves them to it in one action. The
  others are corrected or exempted before the previous version is withdrawn.
- **TEC-20** Projects that existed before Panoptic are approved in bulk: an
  architect grants, in one action, exemptions that share a reason and an
  expiry date, then approves. Approvals and exemptions given outside Panoptic
  can be imported with their date, their author and their reason, and are
  checked against the framework like any other.
- **TEC-21** Alerts announce what will make a project obsolete: the withdrawal
  of a version it is approved against, a dated change of status of one of its
  technologies, the expiry of an exemption or of its approval, and the end of
  support of a technology, whatever the framework says of it (INV-4). They are
  raised 180, 90, 30 and 7 days ahead and on the day, steps that are a setting
  (PFO-9). A suspension raises one at once.
- **TEC-22** The state of its approval is shown on a project, and the share of
  approved projects rolls up along the organization tree. A pipeline can ask
  for that state, through the scanner or the API, and refuse to deploy.
  Approvals and exemptions form a register, with its history, that can be
  exported for an audit.
- **TEC-23** How many different architects have to agree is a setting (PFO-9):
  one number for approvals, one by default, and one for exemptions, which
  follows the first until a level sets it. Both hold for decisions taken in
  bulk or imported. A refusal, with its reason, blocks the request until its
  author lifts it.
- **TEC-24** A permission of its own lets some architects bypass, with a
  reason, the agreements still missing, a refusal, or the agreement of the
  level that wrote an entry. It never lets a project be approved with a gap
  that has no exemption, or with a condition to confirm. The bypass and its
  reason are shown with the decision, the architects bypassed are told, and
  dashboards count bypasses.

### Access control

- **ACL-1** Users authenticate through OpenID Connect (single sign-on); a
  local administrator account exists for bootstrap and recovery.
- **ACL-2** Roles are granted to a user or a group on a node of the
  organization tree and inherited downward. A project a user has no right on
  is invisible to them, in pages, searches, roll-ups and exports alike, but
  for what ACL-8 and ACL-9 let through.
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
- **ACL-8** A right on a trust zone can be granted to a user or a group. It
  shows the name, the owner and the contract of the services exposed in that
  zone, and nothing of the projects behind them. A provider can mark a service
  private, which hides it from that right.
- **ACL-9** What a reader may not see is shown as missing, not left out. A
  service they may not see is an anonymous node. An infrastructure resource,
  or a service, also used by projects they may not see says that its usage is
  partial, without naming or counting them. Those who administer a project see
  the name and the owner of every project that consumes its services.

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
user account and the connections to source platforms were specified, and D60
to D70, when the application and infrastructure map was framed), then on
2026-12-23 (D71 to D87, when the versions of the technology framework and the
approval of projects were framed, and D88, when the storage of the map was
decided). Those that are costly to reverse have a decision record.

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
| D43 | Review of a dossier | Automatic comparison with the framework, then an architect's review (TEC-8). The review ended in an opinion; it now ends in an approval (D75) | |
| D44 | Place of the framework in the roadmap | A milestone of its own, M09, right after the first functional scope | |
| D45 | History of measures (A3) | One point a day for a year, then one a week, then one a month, kept without limit; an administrator can change each period | |
| D46 | Inheritance of the technology framework (A7) | Bounds set by the upper level, entry by entry, as for policies: locked, stricter only, or free. Lower levels add zones and technologies of their own | |
| D47 | Blocking on the technology framework (A8) | Compliance is a measure. Failing a pull request on a forbidden technology is a policy condition, absent from the default policy, that each level of the tree can set within the bounds of POL-2 | |
| D48 | Dossier against analysis (A9) | Differences are shown. An opinion on a dossier the code no longer matches was marked as outdated; an approval is now suspended by a gap, and only by a gap (D76) | |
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
| D60 | Building blocks | A project is made of building blocks: what runs, and what holds or carries its data. Modules inside a block belong to the code graph, not to the map | [0017](adr/0017-building-blocks-and-published-services.md) |
| D61 | Reading the descriptor | A Backstage System is a project and its Components are its building blocks; a Component without a System is a project with one block. A repository joins a project held by another one by acceptance or by rule, never on its own word | [0017](adr/0017-building-blocks-and-published-services.md) |
| D62 | Projects consumed as services | A consumer is linked to a published service, not to a block. The consumer's declaration, or the analysis, is enough; the provider can report an error and approves nothing | [0017](adr/0017-building-blocks-and-published-services.md) |
| D63 | Seeing across projects | A service's name, owner and contract are visible to those who hold a right on its trust zone, unless it is private; otherwise it is an anonymous node. Shared infrastructure says when its usage is partial. A provider's administrators see the name and owner of its consumers | [0018](adr/0018-visibility-across-projects.md) |
| D64 | Measures and policies per building block | Results are attached to a block from the first analysis (M04); a block can have its own policy settings, and gets its own status on a pull request | [0017](adr/0017-building-blocks-and-published-services.md) |
| D65 | Infrastructure on the map | Managed services, hosting, network exposure and shared resources, read from infrastructure as code, the descriptor and the interface. No connection to running clusters or clouds | |
| D66 | Navigating the map | One map with a continuous zoom and a breadcrumb; projects grouped by organization, functional domain or zone; one environment at a time. No view of a past date | |
| D67 | What the map is for, beyond navigating | Impact, path between two projects, anomalies; layers for health and security, obsolescence, technology compliance and criticality; completing what the analysis missed, without writing to repositories | |
| D68 | Business criticality | Declared per project, corrected by an architect or an administrator of the scope, on a scale of four levels an instance can rename | |
| D69 | Place of the map in the roadmap | Building blocks from M03; a first map of projects, blocks and declared relations in M08, which joins the first functional scope (completes D13); services and infrastructure discovered in M14; the full map in M22. No milestone is renumbered | |
| D70 | Projects without a repository | A project may have no repository and rest on declarations only; it is a project like any other, from M03. What needs code to be measured is shown as not measured | [0017](adr/0017-building-blocks-and-published-services.md) |
| D71 | Versions of the framework | A published version never changes. Publishing one sets the end of the transition during which the previous one is still accepted; a new project is approved against the latest only. Each level publishes at its own pace, and an approval names the version of each. What a new version of the group locks no longer counts in the subsidiary, except, until the end of the transition, for the projects approved before (TEC-5, TEC-11) | |
| D72 | Dated statuses | An entry can carry its next statuses with their dates, so that an alert comes months ahead (TEC-12) | |
| D73 | Conditions | A status can depend on the technical environment, on other technologies, on the nature of the project or on a requirement in free text. What cannot be evaluated is to confirm and holds back the approval; the analysis wins over the declaration (TEC-13, TEC-14) | |
| D74 | Comparing versions | Content and effect on projects, between two versions, a draft and a version, or two nodes (TEC-15) | |
| D75 | Approval of a project | One act, which replaces the opinion of D43: an automatic opinion, then an architect's decision on the whole project. No gap without an exemption: a reservation is an exemption with its commitment and its date. A team supplies a dossier; an architect can approve without one, on their own initiative (TEC-8, TEC-17). How many architects have to agree: D85; refusal and bypass: D87 | |
| D76 | Life of an approval | Suspended at once by an expired exemption or a new gap; kept, with what changed shown, by a change that creates none; valid without limit unless a level sets one (TEC-9, TEC-18) | |
| D77 | Discouraged technologies | Allowed with a warning by default; whether they need an exemption is part of a version of the framework, so that it changes with a transition (TEC-3) | |
| D78 | Exemptions to the framework | For a whole project or some of its building blocks. Granted with the agreement of the level that wrote the entry, whose architect can decide alone; the levels below are then told and can contest. Limited in duration by a setting, renewable without limit, and kept when a version is published (TEC-4) | |
| D79 | Moving to a new version | In bulk, by an architect, for the projects it creates no gap for (TEC-19) | |
| D80 | Projects that existed before Panoptic | Imported in bulk (CSV, API, discovered repositories), then approved in bulk with exemptions that share a reason and a date; approvals given elsewhere can be imported (PFO-8, TEC-20) | |
| D81 | What an approval is for | Shown and rolled up, a policy condition absent from the default policy, a check before a deployment, an exportable register (TEC-10, TEC-22) | |
| D82 | Obsolescence alerts | Four triggers, with steps each level can change; in the interface first (M23), sent outside by M16; the end of support comes with M15 (TEC-21) | |
| D83 | Writing a framework | In the interface, by a structured file, and from a first draft made of the technologies in use. Not from a Git repository (TEC-16) | |
| D84 | Place in the roadmap | M09 keeps the framework: versions, conditions, comparison, compliance and exemptions. M23, right after it, takes the dossier, the approval and the alerts. The import of projects and the settings of the tree join M03. No milestone is renumbered (completes D44) | |
| D85 | Architects' authority | Inherited down the tree, like any role: an architect of the group has it on every project of its subsidiaries. A setting says how many different architects have to agree, one by default; a second one, for exemptions, follows it until it is set (TEC-17, TEC-23) | |
| D86 | Settings along the tree | Every policy, rule and default value is set at any level, inherited, and overridden below within the bound the upper level leaves: locked, stricter only, or free. It extends D11 and D46 to everything but what the whole instance shares, retention, AI and the names of the criticality levels included. Never retroactive on a decision already taken (PFO-9) | |
| D87 | Refusal and bypass | A refusal blocks until its author lifts it. A dedicated permission bypasses missing agreements, a refusal or the higher level, with a reason, and never a gap; those bypassed are told (TEC-23, TEC-24) | |
| D88 | Storage of the map | Ordinary PostgreSQL tables, without a graph database or extension: one table per kind of element, and one row per relation and per source that states it. A relation may be limited to one environment; only the present is stored (D66); a relation set aside stays so when an analysis finds it again | [0019](adr/0019-map-stored-in-relational-tables.md) |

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
| A9 | Confirmed (D48, made precise by D76). Panoptic shows the differences between the dossier and what the analysis found (TEC-9) |

## Out of scope for now

Each can come back through the roadmap's open questions.

- Bitbucket, as a source platform.
- Relations observed at run time (OpenTelemetry traces, service mesh).
- Reading running environments (Kubernetes clusters, cloud providers) for the
  infrastructure map.
- The map as it was at a past date, and the comparison of two dates.
- SAML and SCIM provisioning; LDAP.
- SQL Server or any database other than PostgreSQL.
- In-house analyzers, including for SQL dialects, where open-source coverage
  is weakest.
- IDE plugins.
- A Backstage plugin exposing Panoptic's data.

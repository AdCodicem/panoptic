# Roadmap

An index of milestones. It places a piece of work in the whole; the detailed
specification of each milestone lives in `docs/milestones/`.

> **An intention, not a promise.** This roadmap says what the project means to
> build and in what order. A milestone may be delayed, reshaped, split,
> reordered or dropped; the only features that exist are those a release has
> shipped.

GitHub mirrors this table: the Tracking workflow (`.github/workflows/tracking.yml`)
keeps one milestone per row, titled `M00 — Name`, described by the goal of its
specification, and closed when the row says `done`. Change this file, never the
milestones. A milestone is a scope, not a version: semantic-release numbers the
releases from the commits, whatever milestone they belong to.

A milestone closes when its exit criteria are verified by tests and its last
slice, the adversarial review (`docs/milestone-review.md`), is done.

Indicative size, counted in slices (a slice is one pull request, about one
session of work): **S** up to 5, **M** 6 to 9, **L** 10 to 13, **XL** more
than that, to split into smaller milestones when it is specified. A milestone
without a specification carries an estimate.

| # | Milestone | Size | Depends on | State |
|---|-----------|------|------------|-------|
| M00 | Framing and repository foundations | S | — | in progress |
| M01 | Walking skeleton | M | M00 | done |
| M02 | Identity, organization tree and access control | L | M01 | to do |
| M03 | Source platforms: GitHub | L | M02 | to do |
| M04 | Analysis pipeline and scanner | L | M03 | to do |
| M05 | Inventory, SBOM, vulnerabilities and licenses | L | M04 | to do |
| M06 | Code quality and security findings | L | M04 | to do |
| M07 | Policies, gates and pull request feedback | L | M05, M06 | to do |
| M08 | Portfolio dashboards | L | M05, M06 | to do |
| M09 | Technology framework | L | M07, M08 | to do |
| M10 | Isolated networks and knowledge-base updates | M | M05 | to do |
| M11 | GitLab and Azure DevOps | L | M07 | to do |
| M12 | Kubernetes scale-out | L | M08 | to do |
| M13 | Architecture diagrams and code graph | L | M08 | to do |
| M14 | External systems, services and infrastructure | L | M09, M13, M23 | to do |
| M15 | Obsolescence, scorecards and hotspots | M | M08, M23 | to do |
| M16 | Notifications, tickets and exports | L | M07, M23 | to do |
| M17 | Compliance reports | L | M07, M15 | to do |
| M18 | Dynamic analysis orchestration | M | M06 | to do |
| M19 | Delivery metrics | M | M11 | to do |
| M20 | Optional AI assistance | M | M08 | to do |
| M21 | Multi-tenant hosting | XL | M12 | to do |
| M22 | Application and infrastructure map | L | M14, M15 | to do |
| M23 | Architecture dossier and project approval | L | M09 | to do |

A row's *Depends on* names the milestones whose deliverables it builds on. The
state is `to do`, `in progress` or `done`. A number identifies a milestone and
never changes, so it says nothing of the order: M23 comes right after M09, and
M22 can start as soon as M14 and M15 are done.

M01 to M08 are the **first functional scope**: one instance, connected to
GitHub, that inventories, analyzes and gates projects and shows the portfolio
to people with different rights, with a first map of its projects and their
relations. Everything after M08 widens it, starting with the technology
framework (M09) and the approval of projects against it (M23). The requirement
identifiers below
(`INV-1`, `ACL-2`, ...) are those of the [requirements](requirements.md).

---

## M00 — Framing and repository foundations

**Goal**: the need is framed, the competing solutions are benchmarked, the first decisions are recorded, and any contributor can open a pull request that the repository checks.
**Specification**: [M00](milestones/M00.md).

## M01 — Walking skeleton

**Goal**: one command starts an empty Panoptic (server, interface, database) from an image that the release pipeline built, scanned, signed and published.
**Specification**: [M01](milestones/M01.md).
**Covers**: OPS-1 (image, docker-compose), OPS-6, OPS-7, OPS-8.

## M02 — Identity, organization tree and access control

**Goal**: users sign in, an administrator builds the organization tree and grants roles, and a user sees nothing outside their rights.
**Specification**: [M02](milestones/M02.md).
**Covers**: ACL-1, ACL-2, ACL-3, ACL-5, ACL-6, ACL-7, PFO-1, OPS-5, USR-1, USR-2, USR-3, USR-6, USR-7, USR-9, USR-10.
Access control comes before any data, so that every later feature is written
and tested against it ([ADR 0008](adr/0008-access-control-model.md)).

## M03 — Source platforms: GitHub

**Goal**: an administrator connects GitHub, repositories are discovered and mapped to projects made of building blocks, existing projects are brought in bulk, a project without a repository is declared by hand, and rights can mirror repository access.
**Specification**: [M03](milestones/M03.md).
**Covers**: INT-1 (GitHub cloud and Enterprise Server), INT-7, OPS-12 (server), ACL-4, USR-8 (GitHub), BLK-1, BLK-3 and BLK-4 (declared), BLK-5, BLK-6, PFO-8, PFO-9, the project descriptor ([ADR 0009](adr/0009-project-descriptor.md)).
A project is made of building blocks, publishes services to the others and
may have no repository at all
([ADR 0017](adr/0017-building-blocks-and-published-services.md)). The model
comes first because every later result is attached to it. So do the settings
inherited along the organization tree, which every later policy and default
value uses.

## M04 — Analysis pipeline and scanner

**Goal**: a pipeline or the server analyzes a repository with a sandboxed engine and the results are stored against a revision.
**Specification**: [M04](milestones/M04.md).
**Covers**: OPS-2, OPS-9, OPS-11, OPS-12 (workers, clones and scanner), LNG-2, QUA-3 (SARIF ingestion), INT-2 (API for results), BLK-2.
Delivers the engine contract, the engine runner
([ADR 0010](adr/0010-engine-isolation.md)), the job queue, the scanner as an
image and a command-line tool, and the GitHub Action, with one engine end to
end as proof.

## M05 — Inventory, SBOM, vulnerabilities and licenses

**Goal**: each project shows what it is made of, which known vulnerabilities affect it and under which licenses, and a component can be searched across the portfolio.
**Specification**: [M05](milestones/M05.md).
**Covers**: INV-1, INV-2, INV-3, INV-5, LIC-1, LIC-2, LIC-3, SEC-3, DEP-1, DEP-2.

## M06 — Code quality and security findings

**Goal**: each project shows its code smells, duplication, complexity, coverage, static analysis findings, secrets and infrastructure-as-code misconfiguration, on all the code and on new code, with a triage lifecycle.
**Specification**: [M06](milestones/M06.md).
**Covers**: QUA-1, QUA-2, QUA-4, QUA-5, QUA-6, QUA-7, SEC-1, SEC-2, SEC-4, SEC-5 (import), SEC-6, LNG-1.
Includes the first version of the curated rule pack
([benchmark](benchmark.md#rule-content-is-the-gap)), for every language in
scope, and the language-native linters.

## M07 — Policies, gates and pull request feedback

**Goal**: policies defined on the organization tree and adjusted in the repository gate a pull request, which receives a comment and a status.
**Specification**: [M07](milestones/M07.md).
**Covers**: POL-1, POL-2, POL-3, POL-4, POL-5, POL-6, LIC-4, PRF-1 (GitHub), PRF-2, PRF-3, PRF-4.

## M08 — Portfolio dashboards

**Goal**: every indicator rolls up along the organization tree with its history, in dashboards for the four audiences that show each reader only what they may see, and a first map shows the projects, their building blocks and their declared relations.
**Specification**: [M08](milestones/M08.md).
**Covers**: PFO-2, PFO-3, PFO-7, USR-4, MAP-1 and REL-6 (first version), ACL-9 (services and their consumers).

## M09 — Technology framework

**Goal**: architects define, zone by zone and version after version, the technologies projects are expected to use, compare two versions before publishing one, and every project is measured against the framework in force.
**Specification**: [M09](milestones/M09.md).
**Covers**: TEC-1 to TEC-6, TEC-10 (technologies), TEC-11 to TEC-16, TEC-23 and TEC-24 (exemptions).
The architecture dossier and the approval of projects follow at once, in M23.

## M10 — Isolated networks and knowledge-base updates

**Goal**: Panoptic runs behind a proxy or a mirror, and with no outbound access at all, its knowledge bases being updated from signed bundles.
**Covers**: OPS-4, OPS-10.

## M11 — GitLab and Azure DevOps

**Goal**: GitLab, on gitlab.com and self-managed, and Azure DevOps Services reach parity with GitHub: discovery, rights mirroring, pull request feedback and a ready-made pipeline integration.
**Covers**: INT-1 (GitLab cloud and self-managed on its free edition, Azure DevOps Services), INT-7, ACL-4, PRF-1, USR-8, OPS-1 (GitLab CI component, Azure Pipelines task).

## M12 — Kubernetes scale-out

**Goal**: a Helm chart deploys Panoptic on Kubernetes with workers that scale on their own, and an instance holds 5,000 repositories within stated limits.
**Covers**: OPS-1 (Helm chart), OPS-3.

## M13 — Architecture diagrams and code graph

**Goal**: a project shows its architecture diagrams, written as code, generated from the analysis, drawn in the interface or imported, and the graph of its own code.
**Covers**: ARC-1, ARC-2, ARC-3, ARC-4, ARC-5, DEP-3.
Starts with the spike that decides the code-graph engine
([benchmark](benchmark.md#graphify)).

## M14 — External systems, services and infrastructure

**Goal**: a project shows its building blocks, the services it publishes and consumes, the external systems and the infrastructure it relies on, whether declared, discovered in the code or entered by hand, and a right on a trust zone opens the services exposed in it.
**Covers**: REL-1, REL-2, REL-3, REL-4, REL-5, BLK-1, BLK-3 and BLK-4 (discovered), MAP-3 (the resources), ACL-8, ACL-9 (shared infrastructure).
Starts with the choice of the engines that read building blocks, services and
infrastructure in the code. Trust zones come from the technology framework
(M09), and what a reader sees of a project they have no right on follows
[ADR 0018](adr/0018-visibility-across-projects.md).

## M15 — Obsolescence, scorecards and hotspots

**Goal**: the portfolio shows which components reach their end of support, how mature each repository is, and where the code is both complex, often changed and known by one person.
**Covers**: INV-4, PFO-4, PFO-5, TEC-21 (end of support).

## M16 — Notifications, tickets and exports

**Goal**: events reach people where they work (webhooks, Slack, Microsoft Teams, email, tickets), and data leaves Panoptic in standard formats.
**Covers**: INT-2 (webhooks), INT-3, INT-4, INT-5, INT-6, USR-5, TEC-21 (sent outside).

## M17 — Compliance reports

**Goal**: a report presents Panoptic's evidence against a recognized framework and says what it cannot evidence.
**Covers**: CMP-1, CMP-2.

## M18 — Dynamic analysis orchestration

**Goal**: Panoptic runs dynamic scans against declared targets, on a schedule, inside the limits an administrator sets.
**Covers**: SEC-5 (orchestration).

## M19 — Delivery metrics

**Goal**: each project and each scope shows its deployment frequency, lead time for changes, change failure rate and time to restore.
**Covers**: PFO-6.

## M20 — Optional AI assistance

**Goal**: an administrator who switches AI on, with the provider of their choice, gets findings explained, fixes suggested and projects summarized; an instance with AI off loses nothing else.
**Covers**: AI-1, AI-2, AI-3.

## M21 — Multi-tenant hosting

**Goal**: one deployment serves several isolated organizations.
**Covers**: OPS-5 ([ADR 0007](adr/0007-single-tenant-first-tenant-ready-model.md)).
To be split into smaller milestones when it comes up.

## M22 — Application and infrastructure map

**Goal**: one map goes from the portfolio to a project, its building blocks and their infrastructure, and from one project to the next, and says what a failure or a change would affect.
**Covers**: MAP-1, MAP-2, MAP-3 (on the map), MAP-4, MAP-5, MAP-6, MAP-7, REL-6.
Extends the first map of M08 with the infrastructure and the services of M14:
continuous zoom, grouping by organization, functional domain or zone, one
environment at a time, layers (health and security, obsolescence, technology
compliance, criticality), impact, paths and anomalies, and the completion of
what the analysis missed.

## M23 — Architecture dossier and project approval

**Goal**: a team submits a standardized architecture dossier and gets feedback before it builds, an architect approves a project against given versions of the technology framework, and everyone sees ahead of time what is about to make an approved project obsolete.
**Specification**: [M23](milestones/M23.md).
**Covers**: TEC-7, TEC-8, TEC-9, TEC-10 (approval), TEC-17 to TEC-24.
Comes right after M09, which it completes.

## Open questions

Neither planned nor excluded. Each has a discussion in the Ideas category,
which the Tracking workflow opens once the question is on `main`; real use is
what moves one into a milestone.

| Subject | What would trigger it |
|---------|-----------------------|
| A Backstage plugin that shows Panoptic's data in an existing portal | Users who already run Backstage and will not open a second interface |
| Bitbucket as a source platform | A user whose repositories live there |
| Azure DevOps Server, the on-premises edition of Azure DevOps | A user whose repositories live on one |
| Relations observed at runtime (OpenTelemetry traces, service mesh) | Static discovery (M14) missing too many real interactions |
| Reading the infrastructure of running clusters and cloud accounts | Infrastructure as code and declarations (M14) describing too little of what really runs |
| The map at a past date, and what changed between two dates | Architecture reviews asking how the landscape evolved, once the full map (M22) is in use |
| An image that bundles only permissively licensed engines | A legal department refusing an image that carries GPL or LGPL executables |
| SAML, SCIM and LDAP besides OpenID Connect | An identity provider without OpenID Connect, or a need to provision users |
| Deeper SQL analysis, per dialect | The curated rules proving too shallow for stored procedures |
| SQL Server or another database besides PostgreSQL | An organization that cannot run PostgreSQL |
| IDE extensions showing findings while typing | Developers asking for feedback before the pull request |
| The semantic pass of the code-graph engine, which calls a language model | The code-only graph (M13) proving useful and AI assistance (M20) being in place |

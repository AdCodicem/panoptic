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

Indicative size: **S** ≈ one session, **M** ≈ two or three, **L** ≈ a handful,
**XL** ≈ a program of work to split into smaller milestones.

| # | Milestone | Size | Depends on | State |
|---|-----------|------|------------|-------|
| M00 | Framing and repository foundations | S | — | in progress |
| M01 | Walking skeleton | M | M00 | to do |
| M02 | Identity, organization tree and access control | L | M01 | to do |
| M03 | Source platforms: GitHub | M | M02 | to do |
| M04 | Analysis pipeline and scanner | L | M03 | to do |
| M05 | Inventory, SBOM, vulnerabilities and licenses | L | M04 | to do |
| M06 | Code quality and security findings | L | M04 | to do |
| M07 | Policies, gates and pull request feedback | L | M05, M06 | to do |
| M08 | Portfolio dashboards | M | M05, M06 | to do |
| M09 | Isolated networks and knowledge-base updates | M | M05 | to do |
| M10 | GitLab and Azure DevOps | L | M07 | to do |
| M11 | Kubernetes scale-out | L | M08 | to do |
| M12 | Architecture diagrams and code graph | L | M08 | to do |
| M13 | External systems and landscape map | L | M12 | to do |
| M14 | Obsolescence, scorecards and hotspots | M | M08 | to do |
| M15 | Notifications, tickets and exports | L | M07 | to do |
| M16 | Compliance reports | L | M07, M14 | to do |
| M17 | Dynamic analysis orchestration | M | M06 | to do |
| M18 | Delivery metrics | M | M10 | to do |
| M19 | Optional AI assistance | M | M08 | to do |
| M20 | Multi-tenant hosting | XL | M11 | to do |

A row's *Depends on* names the milestones whose deliverables it builds on. The
state is `to do`, `in progress` or `done`.

M01 to M08 are the **first functional scope**: one instance, connected to
GitHub, that inventories, analyzes and gates projects and shows the portfolio
to people with different rights. Everything after M08 widens it. The
requirement identifiers below (`INV-1`, `ACL-2`, ...) are those of the
[requirements](requirements.md).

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
**Covers**: ACL-1, ACL-2, ACL-3, ACL-5, ACL-6, ACL-7, PFO-1, OPS-5.
Access control comes before any data, so that every later feature is written
and tested against it ([ADR 0008](adr/0008-access-control-model.md)).

## M03 — Source platforms: GitHub

**Goal**: an administrator connects GitHub, repositories are discovered and mapped to projects, and rights can mirror repository access.
**Covers**: INT-1 (GitHub cloud and Enterprise Server), ACL-4, the project descriptor ([ADR 0009](adr/0009-project-descriptor.md)).

## M04 — Analysis pipeline and scanner

**Goal**: a pipeline or the server analyzes a repository with a sandboxed engine and the results are stored against a revision.
**Covers**: OPS-2, OPS-9, OPS-11, LNG-2, QUA-3 (SARIF ingestion), INT-2 (API for results).
Delivers the engine contract, the engine runner, the job queue, the scanner as
an image and a command-line tool, and the GitHub Action, with one engine end
to end as proof.

## M05 — Inventory, SBOM, vulnerabilities and licenses

**Goal**: each project shows what it is made of, which known vulnerabilities affect it and under which licenses, and a component can be searched across the portfolio.
**Covers**: INV-1, INV-2, INV-3, INV-5, LIC-1, LIC-2, LIC-3, SEC-3, DEP-1, DEP-2.

## M06 — Code quality and security findings

**Goal**: each project shows its code smells, duplication, complexity, coverage, static analysis findings, secrets and infrastructure-as-code misconfiguration, on all the code and on new code, with a triage lifecycle.
**Covers**: QUA-1, QUA-2, QUA-4, QUA-5, SEC-1, SEC-2, SEC-4, SEC-5 (import), SEC-6, LNG-1.
Includes the first version of the curated rule pack
([benchmark](benchmark.md#rule-content-is-the-gap)).

## M07 — Policies, gates and pull request feedback

**Goal**: policies defined on the organization tree and adjusted in the repository gate a pull request, which receives a comment and a status.
**Covers**: POL-1, POL-2, POL-3, POL-4, LIC-4, PRF-1 (GitHub), PRF-2.

## M08 — Portfolio dashboards

**Goal**: every indicator rolls up along the organization tree with its history, in dashboards for the four audiences that show each reader only what they may see.
**Covers**: PFO-2, PFO-3.

## M09 — Isolated networks and knowledge-base updates

**Goal**: Panoptic runs behind a proxy or a mirror, and with no outbound access at all, its knowledge bases being updated from signed bundles.
**Covers**: OPS-4, OPS-10.

## M10 — GitLab and Azure DevOps

**Goal**: GitLab and Azure DevOps reach parity with GitHub: discovery, rights mirroring, pull request feedback and a ready-made pipeline integration.
**Covers**: INT-1, ACL-4, PRF-1, OPS-1 (GitLab CI component, Azure Pipelines task).

## M11 — Kubernetes scale-out

**Goal**: a Helm chart deploys Panoptic on Kubernetes with workers that scale on their own, and an instance holds 5,000 repositories within stated limits.
**Covers**: OPS-1 (Helm chart), OPS-3.

## M12 — Architecture diagrams and code graph

**Goal**: a project shows its architecture diagrams, written as code, generated from the analysis, drawn in the interface or imported, and the graph of its own code.
**Covers**: ARC-1, ARC-2, ARC-3, ARC-4, ARC-5, DEP-3.
Starts with the spike that decides the code-graph engine
([benchmark](benchmark.md#graphify)).

## M13 — External systems and landscape map

**Goal**: a project shows its relations with external systems, declared, discovered or entered by hand, and the portfolio shows the map of its systems.
**Covers**: REL-1, REL-2, REL-3, REL-4, REL-5, REL-6.

## M14 — Obsolescence, scorecards and hotspots

**Goal**: the portfolio shows which components reach their end of support, how mature each repository is, and where the code is both complex, often changed and known by one person.
**Covers**: INV-4, PFO-4, PFO-5.

## M15 — Notifications, tickets and exports

**Goal**: events reach people where they work (webhooks, Slack, Microsoft Teams, email, tickets), and data leaves Panoptic in standard formats.
**Covers**: INT-2 (webhooks), INT-3, INT-4, INT-5, INT-6.

## M16 — Compliance reports

**Goal**: a report presents Panoptic's evidence against a recognized framework and says what it cannot evidence.
**Covers**: CMP-1, CMP-2.

## M17 — Dynamic analysis orchestration

**Goal**: Panoptic runs dynamic scans against declared targets, on a schedule, inside the limits an administrator sets.
**Covers**: SEC-5 (orchestration).

## M18 — Delivery metrics

**Goal**: each project and each scope shows its deployment frequency, lead time for changes, change failure rate and time to restore.
**Covers**: PFO-6.

## M19 — Optional AI assistance

**Goal**: an administrator who switches AI on, with the provider of their choice, gets findings explained, fixes suggested and projects summarized; an instance with AI off loses nothing else.
**Covers**: AI-1, AI-2, AI-3.

## M20 — Multi-tenant hosting

**Goal**: one deployment serves several isolated organizations.
**Covers**: OPS-5 ([ADR 0007](adr/0007-single-tenant-first-tenant-ready-model.md)).
To be split into smaller milestones when it comes up.

## Open questions

Neither planned nor excluded. Each has a discussion in the Ideas category,
opened by a manual run of the Tracking workflow; real use is what moves one
into a milestone.

| Subject | What would trigger it |
|---------|-----------------------|
| A Backstage plugin that shows Panoptic's data in an existing portal | Users who already run Backstage and will not open a second interface |
| Bitbucket as a source platform | A user whose repositories live there |
| Relations observed at runtime (OpenTelemetry traces, service mesh) | Static discovery (M13) missing too many real interactions |
| An image that bundles only permissively licensed engines | A legal department refusing an image that carries GPL or LGPL executables |
| SAML, SCIM and LDAP besides OpenID Connect | An identity provider without OpenID Connect, or a need to provision users |
| Deeper SQL analysis, per dialect | The curated rules proving too shallow for stored procedures |
| SQL Server or another database besides PostgreSQL | An organization that cannot run PostgreSQL |
| IDE extensions showing findings while typing | Developers asking for feedback before the pull request |
| The semantic pass of the code-graph engine, which calls a language model | The code-only graph (M12) proving useful and AI assistance (M19) being in place |

# Security assessment

The most likely and most damaging security problems for this project, and
what addresses each. Reviewed at each minor release and whenever a new kind of
component or external interface is added. Last review: 2026-12-23.

The repository holds the walking skeleton of M01: a server that reads no
business data yet, one screen, one table, an image and a Compose deployment.
The threats to the repository itself (1 to 6) are addressed today; the
threats to the software (7 to 15) are design constraints, each with the
milestone that has to implement its controls. A control marked *planned* does
not exist yet. The adversarial review of M01 is in
[reviews/M01.md](reviews/M01.md).

## What is at stake

A Panoptic instance concentrates what an attacker looks for first: read access
to an organization's source code, the list of its vulnerable components, the
secrets its scanners found, and the map of its systems. It also runs
third-party tools against code it does not control, and writes comments and
statuses on pull requests. Compromising it gives a view of every weakness of
the organization at once, and a foothold in its pipelines.

## Threats

| # | Threat | Likelihood, impact | Controls |
| --- | --- | --- | --- |
| 1 | A malicious change reaches `main` (compromised account) | Low, high | Rulesets (pull requests only, required checks, no force push or deletion); multi-factor authentication; CODEOWNERS on `.github/`; DCO sign-off |
| 2 | Supply chain: a compromised action, tool or dependency | Medium, high | Actions pinned by full SHA (enforced by policy) and locked; NuGet packages from nuget.org only, at exact central versions, audited by every build (a known vulnerability, transitive included, fails it); npm packages installed frozen from a lock file, with no install script, no version younger than a day and no loss of provenance; Renovate's three-day release age, least-privilege tokens, no secret where third-party code runs; zizmor and CodeQL on workflows; dependency review |
| 3 | A tampered or vulnerable release | Low, high | Merging publishes nothing. The image is built on every pull request in a job that holds no credential, from base images pinned by digest, scanned by Grype (a critical or high vulnerability fails the gate, results in code scanning) and started as a deployment starts it; it has no shell and no package manager and runs as a non-root user. A release is a dispatch of `release.yml` from `main`, approved by the maintainer in the `release` environment: it runs the same jobs, then a job that builds nothing pushes the very archive they produced (its checksum is verified) to GHCR and attests its build provenance and its SBOM (`gh attestation verify`); the release tooling is installed from a lock file without install scripts and runs in a job of its own, with the release App's token but without the right to push the image or to sign; releases are immutable |
| 4 | Leaked credentials | Low, high | No secret in the repository's files; the only stored secret is the release App's key, in the `release` environment (GOVERNANCE.md); gitleaks; secret scanning with push protection |
| 5 | Workflow injection through pull request metadata | Low, high | No `pull_request_target`; untrusted values through `env:` only; zizmor |
| 6 | A vulnerability reported but left unfixed | Low, medium | Private vulnerability reporting, 14-day first answer, 90-day coordinated disclosure (SECURITY.md) |
| 7 | A hostile repository attacks the engine that analyzes it (crafted files, symbolic links, Git configuration) and through it the worker | High, high | *Planned (M04)*: each engine in its own sandbox, non-root, read-only input, no credentials, no network unless a knowledge base needs it, resource and time limits; clone with hooks and external transports disabled; the project's code is never built or run on the server ([ADR 0010](adr/0010-engine-isolation.md)) |
| 8 | A compromised or backdoored engine release | Medium, high | *Planned (M04)*: engines pinned by digest, provenance verified, mirrored, adopted days after release; the sandbox of threat 7 limits what a bad engine can reach ([ADR 0002](adr/0002-license-and-third-party-engines.md), [ADR 0004](adr/0004-orchestrate-engines-and-normalize.md)) |
| 9 | A user reads data outside their rights, directly or through an aggregate, a search or an export | Medium, high | *Planned (M02)*: rights enforced in the data access layer, aggregates computed over visible data only, an access test for every feature that reads data, an audit log ([ADR 0008](adr/0008-access-control-model.md)). *Planned (M03, M08, M14)*: the few fields of a hidden project that a relation lets through are named in [ADR 0018](adr/0018-visibility-across-projects.md), and the access test refuses any other; a repository joins an existing project only once accepted, so that a descriptor cannot open a project to its repository's readers ([ADR 0017](adr/0017-building-blocks-and-published-services.md)) |
| 10 | Theft of the credentials Panoptic holds for source platforms | Low, high | *Planned (M03)*: GitHub App with short-lived installation tokens and the narrowest permissions; one set of credentials per connection, sent to that connection's host only, redirects included; certificate verification that cannot be switched off, a private authority being trusted by configuration; credentials encrypted at rest; never handed to an engine |
| 11 | Detected secrets and code excerpts leak through Panoptic | Medium, high | *Planned (M06)*: secrets stored masked, never in logs, comments or notifications; excerpts are a restricted class of data |
| 12 | Forged results: a pipeline token pushes results for another project, or hides findings | Medium, medium | *Planned (M04)*: tokens bound to one project or node; results tied to a revision; server-side scans as an independent source |
| 13 | Server-side request forgery through configurable URLs (source platform connections, webhooks, mirrors, identity provider, ticket trackers) | Medium, medium | *Planned (M03)*: the address of a connection, often an internal host, is set by an instance administrator only, audited, and is the only host that connection's requests reach. *Planned (M16)*: other outbound requests through an allow list, private address ranges refused by default |
| 14 | Code sent to a language model provider, or instructions hidden in analyzed content steering the model | Medium, medium | *Planned (M20)*: AI features off by default, provider chosen by the administrator, a local model supported; model output never triggers an action by itself |
| 15 | A stolen session or personal API token acts with its owner's rights | Medium, high | *Planned (M02)*: the browser holds a session cookie and never a token; a user sees and ends their sessions; personal tokens are stored hashed, shown once, always expire, carry their owner's rights or less, are revoked by the owner or an administrator, die with the owner's account, and can be turned off for the instance |

## Attack surface and critical paths

Every way untrusted input reaches code that runs with someone's privileges.

| Entry point | Input | Runs with | Critical path and protection |
| --- | --- | --- | --- |
| Pull requests (`ci.yml`, `lint.yml`, `codeql.yml`) | Untrusted code, titles, branch names; the code is built and its tests run, and built once more under CodeQL's tracing in `codeql.yml`, with packages restored from nuget.org and the npm registry, a browser downloaded by Playwright, the .NET local tools (`dotnet-ef`, the Aspire CLI) restored from nuget.org, a PostgreSQL image pulled from Docker Hub by the integration tests, and the image's build, which pulls its base images from Docker Hub and the Microsoft Artifact Registry and installs pnpm from the npm registry; the documentation site is built with packages from the npm registry and the Markdown files are checked by lychee, downloaded from its GitHub releases; the image scan downloads Grype and its vulnerability database; `lint.yml` runs the pre-commit hooks (fetched from GitHub by tag), pre-commit itself (PyPI, exact version, no hash) and the `gh-actions-lock` extension (by tag) | A token that reads the repository and, in `codeql.yml` and the `container-scan` job, writes code scanning results (read-only for a fork); no secret | No `pull_request_target`; untrusted values through `env:` only; zizmor, CodeQL and dependency review; `gate` required before merge |
| Documentation site (`docs.yml`) | A push to `main` that changes `docs/`: the Markdown files, the site's configuration and its npm packages | `pages: write` and the OIDC token of the `github-pages` environment, in a job that only deploys | The site is built in a job that holds neither; its packages are installed from a lock file without install scripts; the pages are read as CommonMark, not as MDX, so a document cannot run code in the build; the `github-pages` environment accepts deployments from `main` only (a setting: the workflow's own check is a courtesy, since a branch can edit it) |
| Coverage upload (the `coverage` job of `ci.yml`) | The coverage reports the test jobs wrote | An OIDC token, sent to Codecov | The job builds and tests nothing and reads the two reports only; Codecov receives coverage data and file paths of a public repository; a failed upload never fails the gate, and Codecov's statuses are not required checks |
| Scorecard (`scorecards.yml`) | Pushes to `main`, a schedule, ruleset changes | `security-events: write` and an OIDC token, sent to OpenSSF | Reads the repository's public settings; publishes its results to scorecard.dev and to code scanning; no secret |
| Stale issues (`stale.yml`) | A schedule | `issues: write`, `pull-requests: write` | Runs no code from an issue; labels and closes only |
| Pull request title (`pr-title.yml`) | The title, untrusted | `pull-requests: read` | No checkout; one pinned action reads the title through the API |
| Tracking workflow (`tracking.yml`) | Issue bodies; the roadmap, the specifications and the labels of `main` | `issues: write`, and `discussions: write` in a job of its own | Only bodies of issues opened by the owner, a member or a collaborator are read; the script parses them as text and runs nothing from them. The job that opens discussions never runs on an issue: what it publishes comes from the roadmap merged on `main` |
| Renovate | Package registries' metadata | The Renovate App | Three-day release age (waived for security updates), required checks before its merges, dependency review; these rules live in the shared preset `AdCodicem/renovate-config`, followed at its default branch |
| Release (`release.yml`) | A dispatch on `main` by someone with write access; the commit messages since the last release, which decide the version and become the release notes | The release App (changelog commit, tag, GitHub release) and the run's token (`packages: write`, attestations), after approval | Refuses any branch but `main`; a dry run by default; builds, tests and scans in credential-free jobs; two jobs run in `release`, each after the maintainer's approval: `release` runs semantic-release with the App's token and a read-only run token, `publish` holds the package write and the signing identity, checks out nothing, runs nothing installed from a package registry, and checks the archive's checksum again; neither builds anything; a run in which semantic-release released nothing pushes nothing; a compromised package of the release tooling could still push to `main` and tag with the App's token, not publish an image whose attestation verifies ([ADR 0016](adr/0016-release-jobs.md)); attestations, signed through Sigstore; immutable releases |
| Server: health, version, OpenAPI description and the web interface's files | Unauthenticated HTTP requests | The server, which today reads no business data | Only read-only routes that expose no business data: the health routes answer a status and nothing about the cause, the version is public in every release. A Content-Security-Policy with a nonce per request (no inline script or style, no framing), `nosniff`, no referrer; HSTS only on a request the server sees as HTTPS, which behind a reverse proxy means the proxy has to send it (the server reads no forwarded header yet); errors as problem details without a stack trace; the server holds no right to change the schema at run time by design ([ADR 0013](adr/0013-database-migrations.md)). The readiness route asks the database on every call, without a cache or a rate limit: it is published on the loopback address today |
| The Compose deployment (`deploy/compose`) | Its settings: the image, the published address and port, optionally the database password | The operator's container runtime | No default password: one is generated at the first start into a volume that the database, the migrations and the server mount read-only (only the one-shot service that writes the password mounts it writable), and reaches the server as a file (`Database:PasswordFile`), not as an environment variable. Published on the loopback address unless the operator says otherwise; the database publishes no port. Read-only root file systems, capabilities dropped, no privilege escalation. No TLS and no sign-in yet: the instructions say to keep it on the machine |
| `Panoptic.Server migrate` | The connection string of the deployment | A one-shot process run by the operator | Applies only the migrations compiled into the release; listens on no port |
| REST API and web interface beyond those (*planned*) | Requests from users, from pipeline tokens and from personal tokens | The server | Authentication on every route, rights checked in the data access layer, input validated at the boundary; threat 15 |
| Analyzed repositories (*planned*) | Arbitrary files and history | An engine in a sandbox | Threat 7 |
| Imported reports: SARIF, SBOM, coverage, graphs (*planned*) | Files produced outside Panoptic | The server | Size limits, schema validation, parsers that resolve no external reference |
| Webhooks from source platforms (*planned*) | HTTP requests from the network, one endpoint and one secret per connection | The server | Signature verified before the body is parsed |
| Files that steer Panoptic: project descriptors, policy files, architecture dossiers (*planned, M03, M07, M09*) | YAML written by whoever can push to a repository | The server | Parsers guarded against oversized documents and alias expansion; schema validation; the policy file is read from the target branch, so a pull request cannot relax its own gate; a dossier decides nothing by itself; a descriptor cannot attach its repository to someone else's project, cannot claim another repository's code, and cannot tell a restricted name from an unknown one |
| Uploaded diagrams and files (*planned*) | Images, PDF, draw.io, SVG | The browser of whoever views them | Served with a restrictive content type and content security policy, never inline as HTML |

## Residual risks

- A single maintainer reviews their own changes: no second pair of eyes
  before a merge. The required checks and the audit trail of pull requests
  are the compensating controls.
- Engines are trusted to report honestly. A compromised engine confined by
  the sandbox can still produce false results.
- Rights mirrored from a source platform lag behind it by the lifetime of
  their cache.
- The map shows an anonymous node where a relation leads to a service the
  reader may not see: they learn that something exists, not what.

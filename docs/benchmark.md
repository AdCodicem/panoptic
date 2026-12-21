# Competitive benchmark

What already exists, what Panoptic can reuse, and where no product goes. This
benchmark opens the project: the [requirements](requirements.md) and the first
[decision records](adr/) rest on it.

- **Date**: every fact was checked on 2026-12-21 against vendor
  documentation, pricing pages and repositories. Editions, licenses and prices
  in this field changed a lot between 2024 and 2026 and will change again.
- **Unverified**: a point that could not be confirmed on a primary source is
  marked *unverified*, and all of them are listed [at the end](#left-unverified).
- **Not legal advice**: license readings are engineering judgment.

## Criteria

Each product is rated against the ten capabilities Panoptic was asked for.

| # | Capability |
| --- | --- |
| C1 | Architecture diagrams: technical, software, functional, infrastructure |
| C2 | Technology inventory and SBOM: operating systems, images, stacks, dependencies |
| C3 | License analysis: open source or commercial, compliance |
| C4 | Relations and interactions with systems external to the project |
| C5 | Code quality (smells, duplication, coverage, SARIF) with rules on all code or new code |
| C6 | Security: SAST, DAST, secrets, known vulnerabilities, infrastructure as code |
| C7 | Dependency graph |
| C8 | Languages: C#, Java, JavaScript, TypeScript, PHP, SQL dialects, Dockerfile, Kubernetes, Helm, Ruby, Terraform, Python, Rust |
| C9 | Comments on pull requests: GitHub, GitLab, Azure DevOps, Bitbucket |
| C10 | Portfolio views across many projects and organizational units |

## Summary

1. **No product covers the ten capabilities.** Coverage is split between four
   families that do not meet: code quality platforms, application security
   platforms, software catalogs, and enterprise architecture repositories.
2. **Tools that analyze code stop at the repository; tools that show a
   portfolio do not analyze code.** Catalogs (Backstage, Port, Cortex,
   OpsLevel) display what other scanners found. Enterprise architecture tools
   (SAP LeanIX, Ardoq) stop at the application.
3. **SonarQube's free build keeps shrinking**, and everything Panoptic needs
   from Sonar is paid: branches and pull requests (Developer), portfolios,
   reports and monorepos (Enterprise), SBOM and licenses (a further add-on).
   Its analyzers cannot be reused: their license excludes competing products.
4. **Architecture diagrams (C1) and external systems (C4) are empty columns**
   in every code quality and security product. Diagram tools exist, but
   disconnected from any inventory or metric.
5. **Orchestrating open-source engines is a proven product model**: Codacy and
   Qlty do exactly that. Panoptic should not write analyzers.
6. **The engines are there, under usable licenses, for almost everything.**
   The gap is rule content: no maintained static analysis rule set may be
   redistributed.
7. **Self-hosting is rare.** Most catalogs, architecture tools and security
   platforms are SaaS only; the open-source ones each cover a slice.
8. **Fine-grained access with single sign-on is a paid feature almost
   everywhere**, and DefectDojo removed both from its open-source edition in
   2026.
9. **The supply chain of scanners is itself a risk**: Trivy, KICS and reviewdog
   all shipped malicious releases in 2025 and 2026.
10. **The market is unstable**: Atlassian is retiring Compass, Structurizr
    closed its cloud service, Jit was acquired, Roadie closed its portal plans
    to new subscribers. A self-hosted Apache-2.0 product is a durable answer.

## Coverage at a glance

● full, ◐ partial, ○ none, ? unverified. C8 is "–" for products that analyze
no code. The details behind each cell are in the sections below.

| Product | C1 | C2 | C3 | C4 | C5 | C6 | C7 | C8 | C9 | C10 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| SonarQube Community Build | ○ | ○ | ○ | ○ | ◐ | ◐ | ○ | ◐ | ○ | ○ |
| SonarQube Enterprise + Advanced Security | ◐ | ◐ | ● | ◐ | ● | ◐ | ◐ | ● | ● | ● |
| Codacy | ○ | ◐ | ◐ | ○ | ● | ● | ◐ | ● | ◐ | ◐ |
| Qlty | ○ | ◐ | ○ | ○ | ● | ◐ | ○ | ● | ◐ | ◐ |
| DeepSource | ○ | ◐ | ● | ○ | ● | ◐ | ◐ | ◐ | ● | ◐ |
| CodeScene | ◐ | ○ | ○ | ◐ | ◐ | ○ | ◐ | ◐ | ● | ◐ |
| JetBrains Qodana | ○ | ◐ | ● | ○ | ● | ◐ | ○ | ◐ | ◐ | ◐ |
| CAST Highlight | ○ | ● | ● | ○ | ◐ | ◐ | ◐ | ◐ | ○ | ● |
| CAST Imaging | ◐ | ◐ | ○ | ◐ | ◐ | ◐ | ● | ◐ | ○ | ◐ |
| GitHub (Code Security, Secret Protection, Code Quality) | ○ | ◐ | ◐ | ○ | ◐ | ◐ | ● | ◐ | ◐ | ◐ |
| GitLab Ultimate | ○ | ● | ● | ○ | ◐ | ● | ◐ | ◐ | ◐ | ● |
| Semgrep AppSec Platform | ○ | ◐ | ◐ | ○ | ◐ | ◐ | ? | ◐ | ● | ◐ |
| Snyk | ○ | ● | ◐ | ○ | ○ | ● | ? | ◐ | ◐ | ● |
| Aikido Security | ○ | ◐ | ◐ | ○ | ◐ | ● | ? | ◐ | ● | ◐ |
| OWASP Dependency-Track | ○ | ● | ◐ | ◐ | ○ | ◐ | ● | ● | ○ | ● |
| DefectDojo (open source) | ○ | ◐ | ○ | ○ | ◐ | ◐ | ○ | ● | ○ | ◐ |
| Backstage with plugins | ◐ | ◐ | ◐ | ◐ | ◐ | ◐ | ◐ | – | ○ | ◐ |
| Port, Cortex, OpsLevel | ○ | ◐ | ○ | ◐ | ◐ | ◐ | ◐ | – | ○ | ● |
| SAP LeanIX, Ardoq | ◐ | ◐ | ○ | ● | ○ | ◐ | ◐ | – | ○ | ● |
| Structurizr, LikeC4 | ● | ◐ | ○ | ● | ○ | ○ | ◐ | – | ○ | ◐ |

Reading the table by column: C1 and C4 are served only by tools that know
nothing of code quality or security; C3 and C9 are absent from every catalog
and architecture tool; a "full" in C10 for a security platform means a
portfolio of security findings only.

## SonarQube

The reference for code quality, and the product Panoptic will be compared
with first.

### Product lines and licenses

| Line | License | Deployment |
| --- | --- | --- |
| SonarQube Community Build | Server core LGPL-3.0; bundled analyzers under the Sonar Source-Available License v1 (SSALv1) since 2024-11-29 | Self-hosted, official `sonarqube` image |
| SonarQube Server: Developer, Enterprise, Data Center | Proprietary | Self-hosted, same image, Kubernetes for Data Center |
| SonarQube Cloud: Free, Team, Enterprise | Proprietary | SaaS |

SSALv1 grants rights for a "non-competitive purpose" only: it excludes
providing a product or service with the same or substantially similar
functionality, even free of charge. **Panoptic cannot embed Sonar's
analyzers.**

The free build keeps losing ground. Community Build 26.11 (announced
2026-10-15) stopped packaging the Ruby, Scala and Rust analyzers and the
advanced Java and Python reliability rules, which moved to a closed engine
reserved for paid editions; advanced .NET dataflow rules had been removed
earlier. It has no T-SQL or PL/SQL analysis.

### What each edition unlocks

| Capability | Community Build | Developer | Enterprise, Data Center | Cloud Free | Cloud Team | Cloud Enterprise |
| --- | --- | --- | --- | --- | --- | --- |
| Branch analysis | main only | yes | yes | main only | yes | yes |
| Pull request analysis and decoration (GitHub, GitLab, Bitbucket, Azure DevOps) | no | yes | yes | limited, no gate status | yes | yes |
| Monorepo | no | no | yes | yes | yes | yes |
| Portfolios | no | no | yes | no | no | yes |
| Taint analysis | no | yes | yes | yes | yes | yes |
| Secrets detection | yes | yes | plus custom patterns | yes | yes | yes |
| Infrastructure as code (Docker, Kubernetes, Helm, Terraform) | yes | yes, more formats | yes | yes | yes | yes |
| SCA, SBOM, license policies, advanced SAST | no | no | paid add-on | no | paid add-on | paid add-on |
| Compliance and security reports (OWASP, CWE, PCI DSS) | no | no | yes | no | no | yes |
| PDF reports, project and portfolio | no | no | yes | no | no | yes |
| Architecture: current against intended | no | yes | plus cross-project map (open beta) | no | yes | plus cross-project map |

The Advanced Security add-on (generally available since May 2025) brings
software composition analysis with reachability, malicious-package detection,
license policies and SBOM export in CycloneDX and SPDX. Whether it imports
SBOMs, scans container images or draws a dependency graph is *unverified*.

### Pricing

- **Server**: per instance and per year, by the maximum number of lines of
  code analyzed. No public price; above the limit, analyses are rejected.
- **Cloud**: free up to 50,000 private lines and 5 members; Team from $34 a
  month for 100,000 lines, up to $1,260 a month for 1.9 million (AWS
  Marketplace); Enterprise on quote.
- **Advanced Security** (AWS Marketplace, 12 months): $17,600 at 1 million
  lines, $65,000 at 5 million, $96,500 at 10 million.

### The quality model, worth borrowing

- One quality gate per project. The built-in gate applies to **new code**: no
  new issue, every new security hotspot reviewed, coverage of at least 80%,
  duplication of at most 3%. Custom gates mix conditions on new and on
  overall code; a pull request is judged on new-code conditions only.
- **New code** is defined per project or branch: since the previous version,
  a number of days, a reference branch, or a specific analysis.
- Quality profiles select rules per language, with inheritance.
- External reports are accepted (SARIF 2.1.0, a generic issue format,
  coverage in JaCoCo, LCOV, Cobertura, OpenCover, Clover), but external rules
  stay second-class: they never appear in profiles.

### Limits

Prices hidden and tied to lines of code; a free build without branches or
pull requests; SBOM, licenses, portfolios and reports reserved to the top
edition and an add-on; no dynamic analysis; no authored architecture diagrams;
no inventory of operating systems or images; analyzers that cannot be reused.

## Code quality platforms

| Product | What it is | License, deployment | Public price | Pull requests | For Panoptic |
| --- | --- | --- | --- | --- | --- |
| Codacy | SaaS that orchestrates open-source engines (Opengrep, Trivy, Checkov, PMD, ESLint, jscpd) for quality and security, DAST included | Proprietary; SaaS first, self-hosted status *unverified* | Team $18 per developer per month | GitHub, GitLab, Bitbucket; no Azure DevOps | Proves the orchestration model; no architecture, weak portfolio |
| Qlty (ex Code Climate) | A command-line tool running 70+ linters and scanners, plus a cloud for pull requests and coverage | CLI under the Business Source License 1.1; cloud proprietary; no self-hosted server found | Free, then $20 to $30 per contributor per month | GitHub only | The closest analogue to Panoptic's engine layer |
| DeepSource | Static analysis, AI review with autofix, SCA with reachability, license policies | Proprietary; SaaS and self-hosted Enterprise | Team $24 per user per month | GitHub, GitLab, Bitbucket, Azure DevOps | No Kubernetes or Helm, no architecture |
| CodeScene | Behavioral analysis from the Git history: code health, hotspots, knowledge distribution | Proprietary; cloud and on-premises image | €18 to €27 per active author per month | The four platforms | Unique signals worth reproducing (hotspots, knowledge risk); no security or licenses |
| JetBrains Qodana | JetBrains inspections run in pipelines | Linters proprietary, CLI Apache-2.0; cloud and self-hosted | $5 to $15 per contributor per month | Summary comment on GitHub, pipeline widgets elsewhere | No SQL or infrastructure-as-code linters |
| CAST Highlight | Portfolio intelligence from local scans: health, cloud readiness, SCA, licenses, SBOM, obsolescence | Proprietary SaaS | From $33,000 a year for 25 applications | None | The only true portfolio product of the family; no developer loop |
| CAST Imaging | Reverse-engineers an application into an architecture graph | Proprietary; on-premises or cloud | Per application, from about $7,000 a year (*unverified*) | None | The strongest answer to C1, C4 and C7, at a price per application |
| GitHub Code Quality | CodeQL-based quality rules, coverage, gates through rulesets (generally available 2026-07-20) | Proprietary; GitHub cloud only | $10 per committer per month | GitHub only | Seven languages; nothing outside GitHub |
| SIG Sigrid | Portfolio governance against an ISO 25010 benchmark | Proprietary; SaaS and on-premises | Not public | *Unverified* | Consultancy-led |

## Application security, SCA and license platforms

| Product | What it is | License, deployment | Public price | For Panoptic |
| --- | --- | --- | --- | --- |
| Semgrep | Static analysis engine (Community Edition) and a SaaS platform: code, supply chain, secrets | Engine LGPL-2.1; registry rules under a license that forbids redistribution and use in a service; platform SaaS | $30 + $30 + $15 per contributor per month | Engine usable, rules not. Community Edition is single-file |
| Opengrep | Fork of Semgrep Community Edition by a consortium of security vendors | LGPL-2.1; command line only | Free | Cross-file taint analysis in open source; very active (v2.2.0, 2026-12-16); no maintained rules |
| Snyk | Developer security SaaS: code, open source, container, infrastructure as code, DAST | Proprietary; SaaS | Team $25 per developer per month; Enterprise on prepaid credits | Deep hierarchy (tenant, group, organization, project); security only |
| GitHub | Code Security ($30), Secret Protection ($19), Code Quality ($10), per committer per month; license compliance since 2026-10-16 | Proprietary; cloud and Enterprise Server | As listed | Converging on quality + security + licenses, for GitHub repositories only, across four products |
| GitLab Ultimate | SAST, DAST, dependency and container scanning, license scanning, policies, security inventory by group | Proprietary; cloud, self-managed, dedicated | Not listed any more | The closest single platform; GitLab repositories only; quality is import-only |
| Checkmarx One, Veracode | Enterprise security suites | Proprietary | On quote | Security only, heavy |
| Aikido Security | All-in-one developer security SaaS, backer of Opengrep and Betterleaks | Proprietary; SaaS, on-premises on Enterprise | From about $300 a month for 10 users (*unverified*) | Flat organization model, closed |
| Mend, Black Duck, FOSSA | Software composition analysis and license compliance | Proprietary | Mend up to $1,000 per developer per year; FOSSA $20 per project per month | Mature license workflows; nothing on quality or architecture |
| OWASP Dependency-Track | SBOM portfolio server: vulnerabilities, license groups, policies in CEL, VEX | Apache-2.0; self-hosted; version 5 (2026-06-09) needs only PostgreSQL | Free | The strongest candidate for reuse; SBOM scope only, no source platform, no pull request |
| DefectDojo | Findings aggregator with 360+ parsers | BSD-3-Clause; version 3 (2026-06-01) removed single sign-on and role-based access from open source | Pro from $100 a month plus $0.15 per finding | Inspiration for import and deduplication; not a backend |

Equivalent commercial coverage stacks to about $50 to $80 per developer per
month (for example GitHub at $30 + $19 + $10), without architecture, external
systems or a portfolio beyond security.

## Portfolio: catalogs, enterprise architecture, diagram tools

| Product | What it is | License, deployment | Public price | For Panoptic |
| --- | --- | --- | --- | --- |
| Backstage | Framework to build a developer portal: catalog, documentation as code, plugins | Apache-2.0; self-hosted, to assemble and build | Free; a vendor estimates three engineers to run it | The de facto catalog model; analyzes nothing; no scorecards in core |
| Spotify Portal, Roadie | Managed Backstage | Proprietary SaaS | Not public; Roadie's plans closed to new subscribers | |
| Port | Portal with a user-defined data model | Proprietary; SaaS only | $30 to $48 per seat per month | Most flexible model; scorecard results are queryable data |
| Cortex | Catalog, scorecards, initiatives | Proprietary; SaaS or self-managed on Kubernetes | On quote | The most mature scorecards |
| OpsLevel | Catalog with a maturity rubric | Proprietary; SaaS or self-hosted | On quote | Clear rubric model |
| Atlassian Compass | Catalog with scorecards | Proprietary; cloud | End of sale 2026-05-13, support ends 2027-12-31 | Being retired |
| SAP LeanIX, Ardoq | Enterprise architecture repositories: applications, interfaces, capabilities, organizations, lifecycle | Proprietary; SaaS | Per application, on quote | The only tools that model legal entities; stop above the code |
| Structurizr | The reference tooling of the C4 model, with a text language | Language and exporters Apache-2.0; prebuilt server binaries paid since 2026; cloud closed (2026-09-30, *partly verified*) | Server from £300 a month | The language is reusable, the server is not |
| LikeC4 | C4-style architecture as code, embeddable components | MIT | Free | The permissive alternative; younger ecosystem |
| Mermaid, PlantUML, D2, Kroki | Diagram renderers; Kroki exposes them all behind one HTTP API | MIT; PlantUML GPL with permissive builds; D2 MPL-2.0 | Free | Rendering only, no model |

## Open-source engines

What Panoptic can run, per capability. The full reasoning on licenses is in
[ADR 0002](adr/0002-license-and-third-party-engines.md).

### Recommended engines

| Capability | Primary | Fallback | Why |
| --- | --- | --- | --- |
| Multi-language static analysis | Opengrep (LGPL-2.1) with a rule pack curated by Panoptic | Semgrep Community Edition (LGPL-2.1), same rule format | No build needed; covers the languages in scope except SQL and Helm templates; cross-file taint in open source |
| Language-native quality | .NET analyzers, PMD, ESLint, PHPStan, Ruff, RuboCop, Clippy, SQLFluff (all permissive) | SpotBugs, Biome, Psalm, Bandit | The best signal per language; several need the project's build |
| SBOM | Syft for images and file systems, cdxgen for source with the full graph and services (both Apache-2.0) | Trivy (Apache-2.0) | Two independent generators |
| Vulnerability matching | Grype (Apache-2.0) | OSV-Scanner (Apache-2.0) | OpenVEX, EPSS and known-exploited data built in; OSV-Scanner has an offline mode |
| Licenses | Licenses declared in the SBOM, then ScanCode Toolkit (Apache-2.0) for deep detection | OSS Review Toolkit (Apache-2.0) | ScanCode is the reference detector |
| Secrets | Betterleaks (MIT) | Gitleaks (MIT, frozen), Kingfisher (Apache-2.0) | Successor of Gitleaks by the same author, compatible configuration |
| Infrastructure as code | Checkov (Apache-2.0) | Trivy configuration scanning | Terraform, Kubernetes, Helm, Dockerfile |
| Kubernetes posture | Kubescape (Apache-2.0, CNCF) | kube-linter (Apache-2.0) | Framework mappings |
| Dockerfile | Hadolint (GPL-3.0, separate executable) | Checkov and Trivy Dockerfile rules | Best rules |
| Dynamic analysis | ZAP (Apache-2.0) | Nuclei (MIT) | Crawler and API scanning; Nuclei for fast known-issue checks |
| Duplication, complexity, size | jscpd, lizard, scc (all MIT) | PMD CPD, tokei | Language-agnostic |
| Coverage | Panoptic's own parsers for Cobertura, JaCoCo, LCOV, OpenCover, Clover | ReportGenerator (Apache-2.0) as a converter | Simple, stable formats |
| Technology detection | go-enry or Linguist, the SBOM, endoflife.date | | |
| Pull request comments | Native adapters per platform | reviewdog (MIT) | reviewdog has no Azure DevOps reporter; native APIs give a check status |
| Diagram rendering | Mermaid in the browser; Structurizr DSL or LikeC4 for models | Kroki (MIT) as a rendering service | |

Coverage that stays weak whatever the engine:

- **SQL dialects**: no open-source security analysis. SQLFluff checks style;
  injection is only found through taint rules in the host language.
- **Helm**: charts must be rendered before they are scanned, and findings map
  poorly to template lines.
- **Ruby on Rails**: the best scanner, Brakeman, is under a non-commercial
  license.
- **PHP**: no CodeQL; Psalm's taint analysis, PHPStan and Opengrep rules.
- **C#, Java bytecode, Rust**: the native analyzers need a successful build,
  so they run in the project's pipeline, not on the server.
- **Architecture and external systems**: nothing derives them reliably;
  cdxgen finds services for a few languages only.

### License compatibility of the engines

| Class | Engines |
| --- | --- |
| Permissive, can be bundled | Syft, Grype, Trivy, OSV-Scanner, cdxgen, Dependency-Track, ScanCode, OSS Review Toolkit, Betterleaks, Gitleaks, Kingfisher, Checkov, KICS, Kubescape, kube-linter, ZAP, Nuclei, jscpd, lizard, scc, tokei, PMD, ESLint, Biome, PHPStan, Psalm, Ruff, Bandit, RuboCop, Clippy, SQLFluff, .NET analyzers, reviewdog, Mermaid, LikeC4, Kroki |
| Copyleft, bundled only as unmodified separate executables | Opengrep, Semgrep Community Edition and SpotBugs (LGPL-2.1); Hadolint (GPL-3.0); D2 (MPL-2.0); Graphviz (EPL-2.0) |
| Opt-in, not in the default image | TruffleHog and MegaLinter (AGPL-3.0); tflint (binaries carry Business Source License terms); Brakeman (non-commercial); Bearer (Elastic License 2.0) |
| Excluded | CodeQL CLI (no private code, no redistribution without a paid GitHub license); SonarQube analyzers (SSALv1); Semgrep registry and Pro rules; `opengrep-rules` (Commons Clause, archived) |
| Dead, do not adopt | Terrascan (archived 2025-11-20), askalono (archived 2026-05-27), detect-secrets (stale) |

Data has its own licenses: the GitHub Advisory Database, most OSV sources,
ScanCode's license database and deps.dev are CC-BY-4.0 (attribution); some OSV
sources are share-alike, and one (Chainguard) is non-commercial and must be
filtered.

### Rule content is the gap

Opengrep is the best open engine, and it has no rules of its own:
`opengrep-rules` is a fork frozen in December 2024, archived in November 2025,
under a clause that forbids selling. Semgrep's registry rules may be run by a
company for itself but neither shipped nor served by a product. Panoptic
therefore has to curate a rule pack it may distribute, and let each
organization add the rules it is licensed to use. GitLab's `sast-rules` (MIT
by its label; content *unverified*) is a candidate starting point.

### Formats

| Domain | Standard | State on 2026-12-21 |
| --- | --- | --- |
| Findings | SARIF 2.1.0 | The only version platforms accept. GitHub, GitLab (Ultimate, since 19.2) and Azure DevOps ingest it, each with size limits |
| SBOM | CycloneDX 1.7 | Current (ECMA-424); carries components, dependency graph, services, licenses and VEX. Version 2.0 announced, not released |
| SBOM | SPDX 2.3 | What most tools emit; 3.0.1 is the latest stable |
| Exploitability | OpenVEX, CSAF 2.0, CycloneDX VEX | Grype and Trivy consume OpenVEX; vendors publish CSAF |
| Vulnerabilities | OSV schema | Precise package ranges, independent of NVD enrichment |
| Coverage | Cobertura | The common denominator of GitLab, Azure DevOps and Jenkins |

### Supply-chain and data risks

- **Compromised scanners.** Trivy (March 2026: a malicious binary, rewritten
  action tags, malicious image tags), the KICS action and images (March and
  April 2026), reviewdog and tj-actions (March 2025). All went through
  mutable tags. Pin by digest, verify provenance, mirror, wait a few days
  before adopting a release, run engines without network or secrets.
- **Single-vendor projects**: Semgrep, Checkov, KICS, Trivy, Nuclei, Ruff,
  cdxgen (one maintainer). Keep two engines per capability.
- **License drift**: Semgrep's rules and Sonar's analyzers in 2024, the
  Structurizr server in 2026. Record the license of every pinned version and
  fail the build when it changes.
- **Vulnerability data**: since 2026-04-15 NVD enriches only prioritized
  CVEs. Use OSV and GitHub advisories as primary sources, mirror the
  databases, and support manual updates for isolated networks.
- **API deprecations**: the deps.dev dependency-graph endpoint stops on
  2027-05-20. Compute graphs locally from SBOMs.

## Graphify

The product owner asked how graphify could fit into Panoptic. The project
assumed here is `Graphify-Labs/graphify` (PyPI package `graphifyy`), by far
the most prominent of that name (confidence about 90%; to be confirmed by the
product owner).

**What it is.** A Python tool, created in April 2026, that turns a folder of
code, documents and media into a knowledge graph for AI coding assistants.
Apache-2.0 since July 2026, with earlier contributions under MIT. Version
0.9.132 on 2026-12-20: still before 1.0, with ten releases in 23 days.

**How it works.** A deterministic local pass parses about 40 languages with
tree-sitter and resolves calls, imports, inheritance and references across
files, without a compiler: an edge is drawn only when a name resolves to one
declaration, and is labeled `EXTRACTED`, `INFERRED` or `AMBIGUOUS`. An
optional pass sends documents, images and transcripts to a language model,
which can be local. It writes `graph.json`, an HTML view and a Markdown
report, and can run headless with no model and no network
(`graphify extract --code-only`).

**Against Panoptic's languages.** C#, Java, JavaScript, TypeScript, PHP, Ruby,
Python and Rust are supported (the depth of C#, Java and Rust edges is
*unverified*); SQL and Terraform through optional extras; Kubernetes is
shallow; Helm templates yield nothing; Dockerfile is not supported.

**Risks.** A file format that changes between releases; two high-severity
advisories in three months when indexing untrusted repositories, and no
sandbox model of its own; release authority resting on one person; a vendor
whose paid product (repository health, dependencies, findings across
repositories) overlaps with Panoptic. Its behavior on large repositories, or
on thousands of them, is undocumented.

| Option | Feeds | Verdict |
| --- | --- | --- |
| A. One more orchestrated engine, code only, no model | The code-level graph (modules, calls, imports), module maps for generated diagrams, hubs and cycles | **Recommended**, as optional, pinned and sandboxed |
| B. An optional AI feature: the semantic pass and natural-language questions | Links from documents to code | Later, behind the AI switch, with a local model first, and served by Panoptic so that user rights apply |
| C. Import of a `graph.json` a team produced | Same as A | Nearly free once A exists; flagged as team-provided, parsed as hostile input |
| D. Alternatives | | SCIP indexers (Apache-2.0) are compiler-accurate but need a build per repository; code-review-graph (MIT) is the closest permissive equivalent; GitNexus (non-commercial) and CodeQL are excluded; stack-graphs is archived |

**Recommendation.** Integrate graphify as an optional engine in code-only
mode, behind a code-graph model that belongs to Panoptic and is neutral about
the engine, so that SCIP or another tool can feed the same tables. It is the
only permissive tool that covers most of the languages without building the
code, which matters at 5,000 repositories. It is not the system of record:
the dependency graph used for governance stays the SBOM, and graphify's edges
are shown with their confidence label, engine version and commit. It does not
discover external systems.

**First step**: a time-boxed trial on 20 to 30 representative repositories,
run twice to compare outputs, measuring time, memory and graph size, and
sampling the precision of C# and Java edges. Its place in the plan is the
milestone on architecture diagrams ([roadmap](roadmap.md)).

## Design lessons

### Organization and ownership

Portals model teams well (Backstage groups with a parent, Cortex's inherited
ownership); only enterprise architecture tools model legal entities and
business units. Nobody does both. Panoptic keeps three independent axes: the
organization (group, subsidiary, business unit, team), the functional
structure (domain, system, component) and ownership (several owners with
roles, inherited downward).

### Descriptor formats

| Need | Format to adopt |
| --- | --- |
| Declaring a project, its owner, its APIs and relations | Backstage `catalog-info.yaml`, read by every Backstage distribution and imported by Datadog ([ADR 0009](adr/0009-project-descriptor.md)) |
| API contracts | OpenAPI 3.2, AsyncAPI 3.1 |
| Authored architecture | Structurizr DSL (widest renderer support) or LikeC4 (most permissive embedding) |
| Discovered inventory and services | CycloneDX 1.7 |
| Exchange with enterprise architecture tools | ArchiMate Model Exchange File Format, as an import and export bridge |
| Declining or proprietary | `compass.yml`, Datadog's entity file, Cortex's descriptor |

### Policy and scorecard models

Scorecard engines (Cortex, OpsLevel, Port, Spotify's Soundcheck) converge on
the same ideas, worth borrowing: **facts** collected and timestamped, kept
apart from the **checks** that read them and from the **levels** that group
checks; filters that decide where a check applies; exemptions that are
audited; deadlines; results stored as data that dashboards query; rules as
files as well as in the interface.

What they all lack: each scores the current state of an entity on a schedule.
None evaluates a pull request, and none distinguishes new code from overall
code. Panoptic needs one policy language with two evaluation contexts: a
synchronous gate on a change, and a standing evaluation of the portfolio.

## Where Panoptic stands

What no product covers, and Panoptic is built to:

1. Analysis and portfolio in one self-hosted, open-source product.
2. Architecture documentation next to the metrics, with declared, discovered
   and drawn views side by side.
3. A map of external systems and of relations between projects.
4. An organization tree from the legal entity down to the code, with policies
   inherited along it.
5. Vendor-neutral ingestion as a first-class path: SARIF, CycloneDX, SPDX and
   coverage from any tool, under the same triage, new-code baseline and
   gates.
6. Pull request feedback on three platforms in a free, self-hosted edition.
7. Single sign-on and fine-grained access in the open-source edition.
8. License compliance at portfolio level, including commercial licenses no
   scanner sees.

What Panoptic should not rebuild: analysis engines; AI code review and
autofix, where every vendor is investing heavily; IDE plugins; deep reverse
engineering of legacy stacks, which is CAST Imaging's ground.

## Left unverified

- **SonarQube**: current Server prices; SBOM import, container scanning and
  dependency-graph view of the Advanced Security add-on; languages of the
  architecture feature.
- **Codacy**: whether a self-hosted edition is still sold; license scanning.
- **Qlty**: pull requests on GitLab and Bitbucket; Helm.
- **CAST**: Imaging price tiers and its coverage of PHP, Ruby, Rust and
  Terraform.
- **Sigrid**: pricing, pull request comments.
- **Opengrep**: the announced transfer to a foundation; an official image.
- **Semgrep**: whether the platform can be self-hosted.
- **Snyk, Veracode, Black Duck, Checkmarx, Mend**: several details of
  pricing, deployment and platform support; several dependency-graph cells
  of the matrix.
- **Aikido**: exact prices.
- **Structurizr**: the exact end-of-life date of the cloud service.
- **Portals**: the absence of pull request decoration in Port, Cortex,
  OpsLevel and Datadog was not checked exhaustively; prices on quote.
- **Engines**: output formats of several linters; the data licenses of the
  SPDX license list, ClearlyDefined, and the Trivy and Grype databases; the
  content of GitLab's `sast-rules`.
- **Azure DevOps**: pull request annotations from published SARIF.
- **Graphify**: identical output across runs; behavior at scale; depth of
  C#, Java and Rust edges; licenses of its dependencies and grammars;
  release signing.

## Sources

SonarQube:
<https://docs.sonarsource.com/sonarqube-server/discovering/sonarqube-server-editions.md>,
<https://docs.sonarsource.com/sonarqube-community-build/feature-comparison-table>,
<https://www.sonarsource.com/license/ssal-1-0-0/>,
<https://community.sonarsource.com/t/changes-in-community-build-regarding-rust-ruby-scala-and-advanced-bugs-in-java-python/189759>,
<https://www.sonarsource.com/plans-and-pricing/sonarqube-cloud/>,
<https://aws.amazon.com/marketplace/pp/prodview-x55pyolmboyge>,
<https://docs.sonarsource.com/sonarqube-server/advanced-security/introduction>,
<https://docs.sonarsource.com/sonarqube-server/user-guide/about-new-code.md>,
<https://docs.sonarsource.com/sonarqube-server/architecture-analysis/enterprise-architecture>.

Code quality platforms:
<https://www.codacy.com/pricing>,
<https://docs.codacy.com/getting-started/supported-languages-and-tools/>,
<https://qlty.sh/pricing>, <https://qlty.sh/blog/qlty-cli-is-fair-source>,
<https://deepsource.com/pricing>, <https://codescene.com/pricing>,
<https://www.jetbrains.com/qodana/buy/>,
<https://www.castsoftware.com/highlight/pricing>,
<https://www.castsoftware.com/imaging/pricing>,
<https://github.blog/changelog/2026-07-20-github-code-quality-is-now-generally-available>,
<https://docs.sigrid-says.com/>.

Security, SCA and licenses:
<https://semgrep.dev/pricing>, <https://semgrep.dev/legal/rules-license>,
<https://docs.semgrep.dev/semgrep-pro-vs-oss>,
<https://github.com/opengrep/opengrep>,
<https://github.com/opengrep/opengrep-rules>, <https://snyk.io/plans/>,
<https://github.com/security/plans>,
<https://github.blog/changelog/2026-10-16-open-source-license-compliance-generally-available/>,
<https://about.gitlab.com/pricing/feature-comparison/>,
<https://docs.gitlab.com/user/application_security/security_inventory/>,
<https://checkmarx.com/pricing/>, <https://www.aikido.dev/pricing>,
<https://www.mend.io/pricing/>, <https://fossa.com/pricing/>,
<https://owasp.org/blog/2026/06/09/dependency-track-v5>,
<https://github.com/DependencyTrack/dependency-track>,
<https://docs.defectdojo.com/releases/os_upgrading/3.0/>,
<https://defectdojo.com/pricing>.

Portfolio and architecture:
<https://backstage.io/docs/features/software-catalog/descriptor-format>,
<https://roadie.io/blog/the-true-cost-of-self-hosting-backstage/>,
<https://www.port.io/pricing>, <https://docs.port.io/scorecards/overview/>,
<https://docs.cortex.io/standardize/scorecards>,
<https://docs.opslevel.com/docs/getting-started-with-rubrics>,
<https://www.atlassian.com/blog/announcements/the-next-chapter-for-compass>,
<https://docs-eam.leanix.net/docs/meta-model>,
<https://help.ardoq.com/en/articles/44159-what-are-metamodels>,
<https://docs.structurizr.com/server/pricing>,
<https://github.com/likec4/likec4>, <https://github.com/yuzutech/kroki>,
<https://backstage.spotify.com/docs/plugins/soundcheck/core-concepts/>.

Engines and formats:
<https://github.com/anchore/syft>, <https://github.com/anchore/grype>,
<https://github.com/cdxgen/cdxgen>, <https://github.com/google/osv-scanner>,
<https://github.com/aboutcode-org/scancode-toolkit>,
<https://github.com/oss-review-toolkit/ort>,
<https://github.com/betterleaks/betterleaks>,
<https://github.com/bridgecrewio/checkov>,
<https://github.com/kubescape/kubescape>,
<https://github.com/hadolint/hadolint>, <https://github.com/zaproxy/zaproxy>,
<https://github.com/kucherenko/jscpd>, <https://github.com/terryyin/lizard>,
<https://github.com/boyter/scc>, <https://github.com/reviewdog/reviewdog>,
<https://github.com/github/codeql-cli-binaries/blob/main/LICENSE.md>,
<https://cyclonedx.org/news/cyclonedx-v1.7-released>,
<https://github.com/openvex/spec>, <https://google.github.io/osv.dev/data/>,
<https://docs.github.com/en/code-security/code-scanning/integrating-with-code-scanning/sarif-support-for-code-scanning>,
<https://docs.gitlab.com/user/application_security/detect/sarif/>.

Incidents and data:
<https://www.aquasec.com/blog/trivy-supply-chain-attack-what-you-need-to-know/>,
<https://www.wiz.io/blog/teampcp-attack-kics-github-action>,
<https://www.wiz.io/blog/new-github-action-supply-chain-attack-reviewdog-action-setup>,
<https://www.nist.gov/news-events/news/2026/04/nist-updates-nvd-operations-address-record-cve-growth>,
<https://docs.deps.dev/api/v3/>.

Graphify:
<https://github.com/Graphify-Labs/graphify>,
<https://pypi.org/project/graphifyy/>, <https://docs.graphify.com/llms.txt>,
<https://github.com/scip-code/scip>,
<https://github.com/tirth8205/code-review-graph>.

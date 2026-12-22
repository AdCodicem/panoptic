# 4. Orchestrate open-source engines and normalize on standard formats

Date: 2026-12-21

## Status

Accepted

## Context

Panoptic has to cover static analysis, secrets, vulnerabilities, licenses,
infrastructure as code, duplication and coverage for thirteen languages and
formats. Writing analyzers for that scope is out of reach, and the
[benchmark](../benchmark.md) shows it is unnecessary: Codacy and Qlty already
build commercial products by orchestrating open-source engines, and nearly
every engine emits SARIF or CycloneDX.

The benchmark also shows the risks of depending on engines: several were
compromised through mutable tags in 2025 and 2026 (Trivy, KICS, reviewdog),
several are single-vendor projects, and licenses change.

Companies already run scanners, some of them commercial. Their reports are
data Panoptic should show, not competitors to replace.

## Decision

Panoptic writes no analyzer. It does two things with the same data model:

1. **It runs engines** through one contract: an engine is a pinned
   executable that takes a directory or an image and writes a report in a
   standard format.
2. **It imports reports** produced elsewhere, in the same formats, through
   the scanner or the API.

The formats are the contract, and Panoptic's internal model is the union of
what they carry:

| Domain | Format | Use |
| --- | --- | --- |
| Findings | SARIF 2.1.0 | Interchange; mapped to findings with stable fingerprints |
| Inventory | CycloneDX 1.7 (JSON) | Canonical; components keyed by package URL, with the dependency graph, services and licenses. CycloneDX 1.4 to 1.7 and SPDX 2.3 are imported, SPDX is exported |
| Exploitability | OpenVEX | Stored and exported; CycloneDX VEX and CSAF 2.0 imported |
| Vulnerabilities | OSV schema | With CVE and GHSA aliases, EPSS and known-exploited data |
| Coverage | A line and branch model equivalent to Cobertura | Cobertura, JaCoCo, LCOV, OpenCover and Clover parsed into it |
| Licenses | SPDX identifiers and expressions | ScanCode keys for licenses outside the SPDX list |

"New code" is not carried by any of these formats: Panoptic computes it from
the difference between two revisions.

Each capability aims at a primary and a fallback engine, so that one engine
can be dropped without losing the capability. The initial shortlist comes
from the [benchmark](../benchmark.md#recommended-engines) and is confirmed in
the milestone that integrates each engine.

Every engine and every image is pinned by digest, mirrored, and adopted a few
days after its release.

## Consequences

- The value Panoptic adds is above the engines: normalization, deduplication,
  the new-code baseline, triage, policies, the portfolio.
- An engine's weakness becomes Panoptic's: SQL dialects have no open-source
  security analysis, Helm findings map poorly to template lines, and
  analyzers that need a build (C#, Java bytecode, Rust) only run where the
  build runs.
- Rule content has to be curated ([ADR 0002](0002-license-and-third-party-engines.md)).
- Mapping many tools' severities and rule identifiers to one model takes
  continuous work.

## Rejected alternatives

- **In-house analyzers**: years of work to reach the quality of existing
  engines.
- **Import only**, as an aggregator: lighter, but every project would have to
  assemble its own tooling first, and projects without a pipeline would show
  nothing.
- **DefectDojo as the findings store**: its open-source edition lost single
  sign-on and role-based access in version 3, and cross-tool deduplication is
  a paid feature.

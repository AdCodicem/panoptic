# 2. Apache-2.0, and how third-party engines may ship

Date: 2026-12-21

## Status

Accepted

## Context

Panoptic is open source and is meant to be adopted inside companies, some of
which forbid copyleft binaries. It does not analyze code itself: it runs
third-party engines, and ships them in its image.

The [benchmark](../benchmark.md#license-compatibility-of-the-engines) shows
that those engines are not uniformly licensed, and that licenses in this field
drift: Sonar's analyzers moved to a source-available license with a
non-compete clause in 2024, Semgrep's registry rules to an internal-use-only
license the same year, and several tools carry non-commercial or
business-source terms. Rule sets and vulnerability data have their own
licenses, distinct from the engine that reads them.

## Decision

Panoptic is licensed under the Apache License 2.0. Contributions are accepted
under the Developer Certificate of Origin, without a contributor license
agreement.

Every engine is run as a separate, unmodified executable, in its own process
or container. Panoptic never links, imports or patches an engine. Each engine
falls into one class, recorded with its SPDX identifier for the pinned
version:

| Class | Licenses | Examples | Rule |
| --- | --- | --- | --- |
| Bundled | Permissive: Apache-2.0, MIT, BSD | Syft, Grype, cdxgen, Betterleaks, Checkov, Kubescape, ScanCode | Ships in the image; license and notice files kept |
| Bundled as a separate work | Copyleft: LGPL, GPL, MPL, EPL | Opengrep, Hadolint | Ships unmodified with its license text and the location of its source |
| Opt-in | Network copyleft, business-source, non-commercial, managed-service restrictions | TruffleHog (AGPL-3.0), tflint, Brakeman, Bearer | Never in the default image; an administrator may add it under their own responsibility |
| Excluded | Terms that forbid redistribution or competing use | CodeQL CLI, SonarQube analyzers, Semgrep registry rules | Never shipped nor fetched by Panoptic; reports users produce with them can be imported |

The same classification applies to rule sets and to knowledge-base data,
separately from the engine: the source and license of each is recorded, and
attribution is shown where the license asks for it.

The image's own contents are checked in continuous integration: a change in
the license of a pinned engine fails the build.

## Consequences

- No maintained, redistributable rule set exists for the static analysis
  engine: Panoptic has to curate its own rule pack, which is a workstream of
  its own.
- Some of the best tools for a language are opt-in or excluded (Brakeman for
  Rails, CodeQL), so coverage of those cases is weaker by default.
- Whether to publish a second image without the copyleft engines is an open
  question of the roadmap.
- This classification is engineering judgment, not legal advice: it is
  reviewed by someone qualified before the first release that bundles an
  engine.

## Rejected alternatives

- **AGPL-3.0**, to prevent a closed hosted offer: it would keep Panoptic out
  of the companies it is written for.
- **MIT**: no patent grant, which matters for a product companies deploy.
- **Linking engines as libraries**: it would bind Panoptic's license to
  theirs and remove the isolation the security model needs.

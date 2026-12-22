# 6. Panoptic stores the inventory itself; Dependency-Track is an optional connector

Date: 2026-12-21

## Status

Accepted

## Context

OWASP Dependency-Track 5 (Apache-2.0) already does much of what Panoptic
needs for inventory: it ingests CycloneDX, matches vulnerabilities from
several sources, groups licenses, evaluates policies written in CEL,
exchanges VEX, and since version 5 needs only PostgreSQL. The
[benchmark](../benchmark.md) names it the strongest candidate for reuse.

Embedding it would save code. It would also add a second service in another
language with its own users, teams and access rules, to keep in step with
Panoptic's organization tree and with the fine-grained access control the
product owner asked for ([ADR 0008](0008-access-control-model.md)). Its
version 5 was six months old at the time of the decision, it reads CycloneDX
only, and it knows nothing of source platforms, findings or pull requests.

## Decision

Panoptic stores components, vulnerabilities, licenses and their history in
its own model, in its own database, under its own access control.

That model borrows what Dependency-Track got right: a project with versions
and a parent, components identified by package URL, license groups, and
policy conditions expressed over those objects.

An optional connector pushes SBOMs to a Dependency-Track instance and reads
back its findings and policy violations, for organizations that already run
one.

## Consequences

- One image, one identity model, one place where a right is checked.
- Panoptic owns vulnerability matching and knowledge-base mirroring, by
  orchestrating the engines that do it rather than Dependency-Track.
- More to build than with an embedded Dependency-Track, and no benefit from
  its future features unless they are reproduced.

## Rejected alternatives

- **Dependency-Track embedded as the inventory backend**: two access models
  to synchronize, where a mismatch is a data leak.
- **No connector**: would force organizations that rely on Dependency-Track
  to choose.

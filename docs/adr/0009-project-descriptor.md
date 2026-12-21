# 9. Describe a project with Backstage's catalog-info.yaml

Date: 2026-12-21

## Status

Proposed

The product owner has not ruled on this yet: it is recorded as assumption A1
of the [requirements](../requirements.md) and is confirmed, or replaced, in
the milestone that first reads a descriptor.

## Context

Projects have to declare things no analysis can find: their owner, the system
and domain they belong to, the APIs they expose and consume, the external
systems they depend on, where their diagrams are. That declaration lives in
the repository, next to the code.

The [benchmark](../benchmark.md#descriptor-formats) found several descriptor
formats. Backstage's `catalog-info.yaml` is the only one read by more than one
product: every Backstage distribution uses it and Datadog imports it. Its
model already has components, APIs (OpenAPI, AsyncAPI, GraphQL, gRPC),
resources, systems, domains, groups and typed relations between them. The
other formats are proprietary or declining: Atlassian is retiring Compass and
its `compass.yml`.

## Decision

Panoptic reads `catalog-info.yaml` as the project descriptor. What Panoptic
needs beyond Backstage's model is expressed with annotations in a
`panoptic.io/` namespace, not with a new file format.

API contracts are referenced, not copied: OpenAPI and AsyncAPI documents stay
the source for the interfaces a project exposes. Architecture models are
separate files in their own language (Structurizr DSL, LikeC4), referenced
from the descriptor.

A project without a descriptor is still analyzed; the descriptor adds what
cannot be discovered.

## Consequences

- Organizations that use Backstage, or adopt it later, describe a project
  once.
- Panoptic follows a model it does not control: where Backstage's kinds do
  not fit (legal entities, external systems with data flows), annotations
  carry the difference, which is less readable than a dedicated format.
- A thin Backstage plugin that shows Panoptic's data becomes a natural later
  step.

## Rejected alternatives

- **A Panoptic-specific file** (`panoptic.yaml`): the freedom to model
  exactly what is needed, and one more file for every team to learn and
  maintain next to the one they may already have.
- **Building Panoptic as a set of Backstage plugins**: Backstage is a
  framework to assemble and staff, which contradicts a product that runs from
  one image, and its catalog is not a store for findings and inventories.

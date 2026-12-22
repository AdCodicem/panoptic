# 17. A project is made of building blocks and publishes services

Date: 2026-12-22

## Status

Accepted. Completes [ADR 0009](0009-project-descriptor.md), which chose the
descriptor without saying which of its kinds is a project.

## Context

Until now a project was an application or a service with nothing inside it
but its inventory and its findings, and the specification of
[M03](../milestones/M03.md) made one project of every Backstage Component.

The product owner made the need precise on 2026-12-22: a project is made of
several application parts, and a project can consume another one as a
service, an authentication project for example. People must be able to move
on a map from the portfolio to a project, to its parts, to the
infrastructure under them, and from one project to the next. And a project may
have no code at all: an identity server bought or downloaded, then run by the
organization, is known only by what is declared about it.

This is costly to change later. From [M04](../milestones/M04.md) on, every
result is stored against this model, and pipelines, policy files and
required checks carry its names.

Backstage already has the distinction: a System groups Components and
Resources that work together, and exposes APIs that hide what is behind
them.

## Decision

**A project is made of building blocks.** A building block is what runs (an
API, a front end, a worker, a batch, a function) or what holds or carries the
project's data (a database, a broker, a cache, a file store). The C4 model
calls it a container. It belongs to one project. Blocks do not nest: the
modules inside one are the code graph's subject (DEP-3). A project for which
nothing is declared or found has one block, the whole project.

**A project does not need a repository.** It has any number of them, none
included. A project without one is created in the organization tree by someone
who may create projects there, or declared by a descriptor that says it has no
code, in a repository that holds descriptors only. Its blocks, services,
relations and technologies are declared, in the interface, through the API or
in that descriptor. It has the same pages, rights and place on the map as any
other. What only an analysis measures is "not measured", which no figure
counts as zero or as healthy. The same holds for one block without code inside
a project that has some. No right on it is mirrored from a source platform:
reading a repository of descriptors gives no right on what they describe.
Every declared fact carries its source, its author and its date. A repository
attached later adds to the project and replaces nothing: declared and found
are shown side by side.

**A building block is not an infrastructure resource.** The `orders` database
of a project is a block; the PostgreSQL server that hosts it, perhaps with
the databases of other projects, is an infrastructure resource.

**The descriptor maps to it as Backstage means it:**

| Backstage | Panoptic |
| --- | --- |
| System | A project |
| Component of a System | A building block of that project |
| Component without a System | A project with one building block |
| Component of type `library` in a System | No block: it is not deployed, its results stay with the project |
| Resource of a System that holds data (database, broker, cache, storage) | A building block |
| Any other Resource | An infrastructure resource |
| API | A published service, with its contract |
| `providesApis`, `consumesApis`, `dependsOn` | Relations |
| Domain | A functional domain, one way of grouping projects |

**A repository joins a project that already exists only when it is let in.**
A project is held by the repository that declares the System entity, or by
Panoptic when it was created there; a System nobody declares groups the
Components of one repository and no more. When another repository names that
System, it stays a project of its own until an administrator of the project
accepts it, or a rule an administrator wrote does (the same GitHub
organization, for example). Otherwise, anyone who can push to a repository
could give its readers a right on a project, through the rights mirrored from
the source platform (ACL-4). For the same reason, a descriptor never claims
code kept in another repository: that repository names the System itself.

**Every result and measure belongs to a building block**, by the block's path
in its repository, the most specific path first. What is under no block's path
belongs to the project itself. A project's figures are computed from both. A
block can have its own policy settings, as the lowest level of the
inheritance, and its own status on a pull request.

**A project publishes services.** A service has a name, the block that
carries it, a contract when there is one (OpenAPI, AsyncAPI) and the trust
zones it is exposed in. Another project consumes the service, never the block
behind it: the provider can change its inside without breaking the map. A
relation declared to a block of another project is kept as a relation to that
project, whose service is not named.

**The consumer's word is enough.** A relation exists as soon as the consumer
declares it or an analysis finds it. The provider sees who consumes its
services and can report a relation as wrong; it approves nothing. What the
reader may see of either end is [ADR 0018](0018-visibility-across-projects.md).

## Consequences

- An organization that already describes its Systems in Backstage gets its
  projects and their blocks without writing anything more.
- Everything from M04 on carries one more key. Adding it now costs little;
  adding it to a year of history would mean a migration and lost trends.
- A project with many blocks has many statuses on its pull requests, and
  branch protection has to require each. A block a pull request does not
  touch reports a success, otherwise its required status would stay pending
  and block every merge.
- "Component" keeps two meanings: a Backstage Component describes a building
  block, a component of the inventory is a package, an image or a runtime. The
  interface and the documents say "building block" for the first.
- A declaration ages in silence where an analysis is redone at each push. The
  date and the author of a declared fact are shown; nothing checks it.
- Moving a repository from one project to another moves its results with it,
  which [M03](../milestones/M03.md) has to plan for.

## Rejected alternatives

- **A Component is a project, its blocks deduced by the analysis**: it
  contradicts what Backstage users mean by a Component, and leaves nothing to
  group the front end, the API and the worker of one application.
- **The mapping chosen by each instance**: two models to build, document and
  test, and descriptors that mean different things from one company to the
  next.
- **A project always has a repository, the rest being external systems**: an
  external system has no team, no rights, no blocks and no indicators, which
  is wrong for a system the organization runs and others depend on.
- **Consumers linked to the provider's block**: exact, and it exposes the
  inside of a project to all its consumers and breaks when it changes.
- **Relations approved by the provider**: a register of allowed consumers, at
  the price of a workflow, and of a map that stays empty until people have
  answered.

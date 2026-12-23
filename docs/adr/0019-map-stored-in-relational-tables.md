# 19. The map is stored in relational tables, without a graph database

Date: 2026-12-23

## Status

Proposed. Completes
[ADR 0017](0017-building-blocks-and-published-services.md), which chose what
the map is made of without saying how it is stored.

## Context

Projects, building blocks, published services, infrastructure resources and
the relations between them form a graph
([ADR 0017](0017-building-blocks-and-published-services.md)). People walk it
on a map (MAP-1) and ask it what a failure affects in cascade, by which
relations two projects are linked, and where the cycles are (MAP-6).

[M03](../milestones/M03.md) stores the first relations. The map of
[M08](../milestones/M08.md), the discovery of M14 and the analyses of M22 then
read the same rows: the shape chosen now is the one a year of data will be in.

Four things constrain it:

- **One database.** PostgreSQL is the only one
  ([ADR 0003](0003-technology-stack.md)), each module owns its schema
  ([ADR 0013](0013-database-migrations.md)), and every table of business data
  carries a tenant
  ([ADR 0007](0007-single-tenant-first-tenant-ready-model.md)).
- **Rights are checked where data is read**
  ([ADR 0008](0008-access-control-model.md)), and the map has the most
  delicate rules of the product: a hidden service becomes an anonymous node,
  one per relation, and an analysis does not go through it
  ([ADR 0018](0018-visibility-across-projects.md)).
- **Several sources state the same relation**: a descriptor, a user in the
  interface or through the API, a bulk import and, from M14, an analysis. A
  project may have no repository, so no file can be the reference. What is
  declared and what is found are shown side by side (REL-5), and every
  declared fact carries its source, its author and its date.
- **The graph is small.** More than 5,000 repositories (D15) give tens of
  thousands of nodes and edges, not millions.

PostgreSQL offers three ways to treat rows as a graph. At this date:

- **SQL/PGQ** (`CREATE PROPERTY GRAPH` and `GRAPH_TABLE`, from SQL:2023) is
  not in PostgreSQL 19, the version the deployment pins: it was committed
  during the development of that version, then reverted on 2026-09-07
  (commit `b1f106c80cb` of the PostgreSQL repository). What had been committed
  did not match paths of variable length, which is what an impact in cascade
  is.
- **Apache AGE**, an extension that adds openCypher, is not part of the
  official `postgres` image. It supports PostgreSQL 11 to 18, with a release
  candidate for 19.
- **Recursive queries** (`WITH RECURSIVE`, with its `CYCLE` clause) are part
  of every supported version.

Two other graphs exist in the product: the dependencies of a project's
components (DEP-1, M05) and the graph of its code (DEP-3, M13). They are
larger, they are read one project at a time, and each is designed by its
milestone.

## Decision

**No graph database and no graph extension.** The map is stored in ordinary
tables of PostgreSQL, and read through the same data access layer as
everything else.

**One table per kind of element.** Projects, building blocks, published
services and, from M14, infrastructure resources and external systems each
have their table, with typed columns and foreign keys. There is no generic
table of nodes. They belong to one module, the one that owns projects, since a
foreign key does not leave a module's schema
([ADR 0011](0011-solution-structure.md)).

**One table of relations, whose ends are foreign keys.** A relation starts
from a project, and from one of its building blocks when its source names
one. It leads to one of: a published service, a project, an infrastructure
resource, an external system, or nothing yet. Each kind of target is a
nullable foreign key, and a check constraint allows one at most. A pair made
of a kind and an identifier, which no key guards, is not used.

**One row per relation and per source that states it.** The row carries what
states it (a descriptor, with its repository and its path; the interface or
the API; an import; an analysis, with its repository and its revision), its
author when a person did, and its date. Rows that agree are never merged. The
relation the map draws is the group of rows that have the same ends and the
same kind, and "declared and not found" is a group without a row from an
analysis. A source replaces its own rows and no others: reading a descriptor
again, or analyzing a repository again, cannot erase what someone entered.

**The target is kept as it was written.** A row keeps the reference its
source gave, beside the target that reference resolved to. A reference that
leads to nothing known is stored all the same, without a target, and shown as
"restricted or unknown" ([ADR 0018](0018-visibility-across-projects.md)). It
gets its target when the service or the project appears, and loses it when
that one is deleted.

**A relation set aside is marked on the relation, not on a row.** The mark of
BLK-4 and MAP-7 (who, why, when) is keyed by the ends and the kind of the
relation, so that it outlives the rows: an analysis that finds the relation
again finds it set aside.

**A relation may be limited to one environment.** Without one, it holds in
every environment (MAP-4).

**Rights first, then the walk.** An impact, a path or a search for cycles
walks only the edges the data access layer returned for this reader; an
anonymous node ends a walk and never continues one. Whether the walk is a
recursive query or runs in memory over those edges is for M22 to measure at
5,000 projects. Neither needs more than this record allows.

**Only the present is stored.** A row its source no longer states is deleted,
and the audit log says who removed what a person had entered. The map at a
past date stays an open question of the [roadmap](../roadmap.md).

**The other two graphs are not decided here.** M05 and M13 design theirs,
within [ADR 0003](0003-technology-stack.md). If one of them shows a need that
tables do not meet, a new record says so.

## Consequences

- Nothing is added to a deployment: the same image, the same backup, the same
  database role, and the access test kit covers the map like any other data.
- Graph questions are written by hand, as recursive SQL or as code. There is
  no query language to explore the map freely, as Cypher would give.
- A relation is several rows. Every reader groups them, and counting
  relations means counting groups: a rule easy to break, which the tests of
  M03 have to hold.
- Resolving references is a process of its own, run when a service or a
  project is created, renamed, joined or deleted.
- A new kind of target costs a column, a migration and a change to the check
  constraint.
- A relation set aside stays so when it is found again. The map shows it as
  set aside, and those who have the right can restore it.
- The author of a declared relation is personal data: it is declared in the
  personal-data registry of [M02](../milestones/M02.md) (USR-10).
- A property graph of SQL/PGQ is defined over existing tables. Adopting it
  later, once a supported PostgreSQL has it with paths of variable length,
  adds a definition and changes no table.

## Open points

To settle before this record is accepted; this section then goes away.

1. Whether a relation between two projects can differ from one environment
   to the next. Proposed above: it can name one, and holds in all otherwise.
2. Whether the past of the map is kept from the first day, so that a view at
   a past date stays possible. Proposed above: no, as D66 excludes that view.
3. Whether a relation set aside stays so when an analysis finds it again.
   Proposed above: yes.

## Rejected alternatives

- **A graph database** (Neo4j, Memgraph), as the store or as a view rebuilt
  from PostgreSQL: a second place where rights have to hold, and a mismatch
  there is a data leak, the reason
  [ADR 0006](0006-own-inventory-model.md) kept the inventory in one model. It
  is also one more service to deploy, back up and place in a license class.
- **Apache AGE**: an image of PostgreSQL to build and maintain, a version of
  PostgreSQL to wait for, and managed PostgreSQL services that do not offer
  the extension.
- **SQL/PGQ now**: not available in the pinned version, and without the paths
  an impact needs.
- **Versioned files as the reference, the database as a copy**: a project
  without a repository has no file, and what is entered in the interface has
  nowhere to go.
- **A generic table of nodes and one of edges**, with their properties in
  JSON: no foreign key, no typed column, and every rule of the model to
  enforce in code.
- **One row per relation, with a flag per source**: the author and the date
  of each source are lost, and a source cannot replace what it stated without
  knowing what the others did.

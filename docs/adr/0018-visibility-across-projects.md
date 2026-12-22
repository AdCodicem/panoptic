# 18. What a reader sees of projects they have no right on

Date: 2026-12-22

## Status

Accepted. Supersedes two points of
[ADR 0008](0008-access-control-model.md): a project the user may not see "does
not exist for them", for the three cases below, and the four sources of a
user's rights, to which it adds a right on a trust zone.

## Context

[ADR 0008](0008-access-control-model.md) hides a project entirely from whoever
has no right on it, graphs included. Projects now consume each other's
services ([ADR 0017](0017-building-blocks-and-published-services.md)). Applied
to a map, the rule has three effects nobody wants: the map of a project is
incomplete without saying so, an impact analysis gives a false answer, and the
team of an authentication service cannot tell its consumers that it is about
to change.

The product owner decided on 2026-12-22 that the name of a service is public
by default within its trust zone, that it can be made private, and that a
trust zone has its own readers.

## Decision

**A right on a trust zone.** A trust zone, as the technology framework of
[M09](../milestones/M09.md) defines it, can be granted to a user or a group by
those who manage the rights of the node that defines it. It shows, for each
service exposed in that zone, its name, its owner and its contract. It gives
no right on the project behind: not its building blocks, its infrastructure,
its measures or its other services. It is never deduced: a role on a project
deployed in a zone does not give the zone. It is audited, and "why can this
user see this?" names it.

**A private service.** The provider can mark a service private: the right on
the zone then shows nothing of it. A service exposed in no known zone is
treated the same way.

**A restricted service.** Where a relation leads to a service the reader may
not see, the map shows an anonymous node: no name, no owner, no link, no
identifier. There is one per relation, so that nobody can tell that two
projects consume the same hidden service. A declared reference that leads
nowhere is shown the same way, as "restricted or unknown": a descriptor cannot
be used to test which names exist.

**A shared infrastructure resource** lists the projects the reader may see,
and says that its usage is partial when others use it, without naming or
counting them.

**Consumers, for those who administer the provider.** They see the name and
the owner of every project that consumes one of their services, and nothing
else of it. The other readers of the provider are told that the usage is
partial, as for infrastructure.

**Analyses stop at what is hidden.** An impact or a path does not go through
an anonymous node, and says that its result is partial.

Everything else in ADR 0008 stands. These exceptions are enforced in the data
access layer like the rest, each by a query that returns the few fields named
here, and the access test kit knows them by name: any other row or field of a
hidden project fails the test.

## Consequences

- A map says when it is incomplete, and a provider can warn its consumers.
- An anonymous node reveals that something exists. That is accepted.
- The descriptor of a consumer names the service it consumes, and whoever
  reads the repository reads that name there. Panoptic hides it in its own
  pages and cannot do more.
- Declaring that it consumes a service reveals a project's name and owner to
  the provider's administrators. The documentation of the descriptor says so.
- Trust zones become a second axis of rights beside the organization tree:
  one more thing to administer, and to explain in "My account" (USR-6).
- Until trust zones exist (M09) and carry rights (M14), a service of a hidden
  project is always shown as restricted. That is the safe side.

## Rejected alternatives

- **ADR 0008 applied as it is**: the safest, and a map that misleads.
- **A visibility node chosen in the organization tree by the provider**: no
  new mechanism, but the reach of a service follows the network it is exposed
  on, not the structure of the company.
- **The right on a zone deduced from the projects a user can see in it**:
  nothing to administer, and rights that change when a deployment does.
- **Names of consumers visible to every reader of the provider**: more than
  what warning them needs.

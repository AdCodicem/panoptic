# 8. Access control: scoped roles, data classes, mirrored rights and exceptions

Date: 2026-12-21

## Status

Accepted. [ADR 0018](0018-visibility-across-projects.md) supersedes "a project
the user may not see does not exist for them" for services, their consumers
and shared infrastructure, and adds a right on a trust zone to the four
sources.

## Context

Not everyone may see everything. A subsidiary's staff must not see another
subsidiary's projects; a developer may see their project's quality without
seeing the secrets found in it; an auditor may see licenses across the group
and nothing else. The product owner asked for four mechanisms together: roles
granted on a scope and inherited, restrictions per class of data, rights
mirrored from the source platform, and per-user exceptions.

Panoptic aggregates. A number shown at group level is computed from projects
the reader may not be allowed to see, so a roll-up, a search result or an
export can leak what a page would hide.

## Decision

**Authentication.** Users sign in through OpenID Connect. Groups from the
identity provider can be mapped to Panoptic groups. One local administrator
account exists for bootstrap and recovery. Pipelines and integrations use
tokens bound to a project or a node of the tree.

**Authorization.** A user's rights on a project are the result of four
sources, evaluated in this order:

1. **Role assignments**: a role granted to a user or a group on a node of the
   organization tree applies to everything below that node.
2. **Mirrored rights**: when enabled for a node, access to a repository on
   GitHub, GitLab or Azure DevOps grants a configured role on the projects
   mapped to it.
3. **Explicit grants**: a role given to one user on one project.
4. **Explicit denials**: an access removed from one user on one project. A
   denial wins over every grant.

A role is a set of permissions. Permissions are split by **class of data**:
the project's existence and metadata, quality, vulnerabilities, detected
secrets, code excerpts, licenses, architecture, administration. Seeing a
project does not imply seeing each class.

**Enforcement.** Rights are checked on the server, in the data access layer,
never in the interface alone. A project the user may not see does not exist
for them: not in lists, searches, graphs, exports or counts.

**Aggregates.** A roll-up is computed over the projects, and the classes of
data, the reader may see. When that is only a part of the scope, the
interface says the figure is partial.

**Audit.** Role changes, grants, denials, token creation and access to
restricted classes are logged.

## Consequences

- Aggregates cannot be one precomputed number per node: they depend on the
  reader. At more than 5,000 repositories this shapes how indicators are
  stored and cached, from the first dashboard.
- Mirrored rights depend on the source platform's API and on a cache with a
  lifetime: a right removed on the platform is removed in Panoptic within
  that lifetime, not instantly.
- Four sources make "why can this user see this?" a question the interface
  has to answer explicitly.
- Every new feature that reads data needs an access test.

## Rejected alternatives

- **Global roles only**: no separation between subsidiaries.
- **Mirrored rights only**, as the single source: managers, auditors and
  architects who have no repository access would see nothing, and systems
  without a repository would have no rights at all.
- **SAML, SCIM and LDAP from the start**: OpenID Connect covers the identity
  providers in scope; the others are an open question of the roadmap.

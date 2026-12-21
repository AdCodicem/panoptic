# 7. Single tenant first, with a tenant-ready data model

Date: 2026-12-21

## Status

Accepted

## Context

Panoptic is first delivered as software a company runs for itself: one
instance, one group, with its subsidiaries inside the organization tree. A
hosted service for several customers is a possible later step, not a goal of
the first releases.

Adding tenancy to a data model that never had it means touching every table,
every unique key and every query. Building a multi-tenant service now means
paying for isolation, tenant lifecycle and billing before there is a product.

Subsidiaries are not tenants: they share one tree, one set of policies that
inherit, and users who can see across them when their roles allow it.

## Decision

- Every table that holds an organization's data carries a tenant identifier
  from the first migration, and that identifier is part of its unique keys.
- A self-hosted instance has exactly one tenant, created at installation.
  There is no interface to manage tenants.
- Every query goes through a data access layer that scopes it to the current
  tenant; no code path reads organization data without one.
- How isolation is enforced for a hosted service (row-level security,
  schema or database per tenant) is decided when that milestone opens.

## Consequences

- A modest, permanent cost: one more column and one more predicate
  everywhere.
- A later multi-tenant service is a matter of enforcement and operations, not
  of remodeling.
- Tests have to prove that no query escapes the tenant scope, even though
  only one tenant exists.

## Rejected alternatives

- **No tenant identifier**: cheapest today, a rewrite later.
- **Multi-tenant from the first release**: isolation, onboarding and billing
  before the first user.
- **Subsidiaries as tenants**: no roll-up at group level and no inherited
  policy, which are the point of the product.

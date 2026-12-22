# Panoptic with Docker Compose

The smallest deployment: one machine, the server (which serves the web
interface) and PostgreSQL. You need Docker Engine with the Compose plugin, or
a compatible runtime.

## Start

From a clone of the repository:

```bash
docker compose --file deploy/compose/compose.yaml up --detach --wait
```

The command builds the image from the clone the first time, starts
PostgreSQL, applies the database migrations, starts the server and returns
when it is healthy. Open <http://localhost:8080>.

To run a released image instead (verify it first, as
[SECURITY.md](../../SECURITY.md#verifying-a-release) shows), name it:

```bash
PANOPTIC_IMAGE=ghcr.io/adcodicem/panoptic:<version> docker compose --file deploy/compose/compose.yaml up --detach --wait --no-build
```

## Settings

Set them in the environment, or in a `.env` file next to `compose.yaml`
(never commit it).

| Variable | Default | Meaning |
| --- | --- | --- |
| `PANOPTIC_IMAGE` | `panoptic:local`, built from the clone | The image to run |
| `PANOPTIC_BIND` | `127.0.0.1` | The address the server is published on. Keep the default behind a reverse proxy on the same machine |
| `PANOPTIC_PORT` | `8080` | The published port |
| `PANOPTIC_DB_PASSWORD` | generated | The database password, read at the first start only |

There is no default password. At the first start a random database password
is generated and stored in the `panoptic-secrets` volume, which the database,
the migrations and the server mount read-only; only the one-shot `secrets`
service that writes it mounts it writable. It is in no file of the clone and
in no environment variable of the server.

Panoptic has no sign-in yet: do not expose it beyond the machine. Serve it
through a reverse proxy that terminates TLS when you do, and let the proxy
send `Strict-Transport-Security`: the server does not read forwarded headers
yet, so it cannot know the request arrived over HTTPS.

## Upgrade

```bash
docker compose --file deploy/compose/compose.yaml exec --no-TTY db pg_dump --username panoptic --format custom panoptic > panoptic.dump
git pull
docker compose --file deploy/compose/compose.yaml up --detach --wait --build
```

With a released image, change `PANOPTIC_IMAGE` instead of building:

```bash
PANOPTIC_IMAGE=ghcr.io/adcodicem/panoptic:<version> docker compose --file deploy/compose/compose.yaml up --detach --wait --pull always --no-build
```

Each start applies the migrations of the version it runs before the server
starts, once. Migrations only go forward: to return to an earlier version,
restore the dump taken before the upgrade.

A new major version of PostgreSQL does not read the data of the previous one,
and the image keeps the data of each major version in its own directory of
the `panoptic-db` volume. After an upgrade that changes it (PostgreSQL 18 to
19 after Panoptic 0.1.1), the database therefore starts empty, and the earlier
data stays in the volume, unused. Restore the dump taken before the upgrade,
then start again so that the migrations of the new version apply:

```bash
docker compose --file deploy/compose/compose.yaml stop server
docker compose --file deploy/compose/compose.yaml exec --no-TTY db pg_restore --username panoptic --dbname panoptic --clean --if-exists < panoptic.dump
docker compose --file deploy/compose/compose.yaml up --detach --wait
```

## Stop and remove

```bash
docker compose --file deploy/compose/compose.yaml down            # keeps the data
docker compose --file deploy/compose/compose.yaml down --volumes  # deletes the database and its password
```

## What the file hardens

Every container has a read-only root file system, no Linux capability
(PostgreSQL keeps the five its entrypoint needs to own its data directory)
and cannot gain privileges. The server runs as a non-root user in an image
with no shell. The database publishes no port: only the server reaches it.

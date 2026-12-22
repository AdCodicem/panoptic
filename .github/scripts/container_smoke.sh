#!/usr/bin/env bash
# Starts the Panoptic image against a throwaway PostgreSQL and checks what a
# deployment relies on: the migrations run, the server becomes healthy with a
# read-only root file system, it serves its version and the interface, and it
# does not run as root. Used by the container-smoke job of ci.yml.
#
#   .github/scripts/container_smoke.sh <image>
set -euo pipefail

image="${1:?usage: container_smoke.sh <image>}"
# The PostgreSQL image the deployment file ships, read from it.
postgres_image="$(sed -n 's/^ *image: &postgres-image *//p' deploy/compose/compose.yaml)"
[ -n "$postgres_image" ] || { echo "FAILED: no PostgreSQL image in deploy/compose/compose.yaml" >&2; exit 1; }
network="panoptic-smoke"
connection="Host=panoptic-smoke-db;Database=panoptic;Username=panoptic;Password=smoke-test-only"

cleanup() {
  docker rm --force panoptic-smoke-server panoptic-smoke-db > /dev/null 2>&1 || true
  docker network rm "$network" > /dev/null 2>&1 || true
}
trap cleanup EXIT
cleanup

fail() {
  echo "FAILED: $1" >&2
  docker logs panoptic-smoke-server 2>&1 | tail -n 50 >&2 || true
  exit 1
}

hardened=(--read-only --tmpfs /tmp --cap-drop ALL --security-opt no-new-privileges)

docker network create "$network" > /dev/null
docker run --detach --name panoptic-smoke-db --network "$network" \
  --env POSTGRES_DB=panoptic --env POSTGRES_USER=panoptic --env POSTGRES_PASSWORD=smoke-test-only \
  --health-cmd "pg_isready --host 127.0.0.1 --username panoptic --dbname panoptic" --health-interval 2s --health-retries 30 \
  "$postgres_image" > /dev/null

echo "Waiting for PostgreSQL..."
for _ in $(seq 1 60); do
  [ "$(docker inspect --format '{{.State.Health.Status}}' panoptic-smoke-db)" = "healthy" ] && break
  sleep 1
done
[ "$(docker inspect --format '{{.State.Health.Status}}' panoptic-smoke-db)" = "healthy" ] || fail "PostgreSQL did not start"

echo "The image declares a non-root user..."
user="$(docker inspect --format '{{.Config.User}}' "$image")"
case "$user" in
  "" | 0 | root | 0:* | root:*) fail "the image's user is '${user:-root}'" ;;
esac

echo "Applying the migrations..."
docker run --rm --network "$network" "${hardened[@]}" \
  --env "ConnectionStrings__panoptic=$connection" "$image" migrate || fail "migrate exited with $?"

echo "Starting the server..."
docker run --detach --name panoptic-smoke-server --network "$network" "${hardened[@]}" \
  --publish 127.0.0.1:8080:8080 --health-interval 3s --health-start-period 5s \
  --env "ConnectionStrings__panoptic=$connection" "$image" > /dev/null

for _ in $(seq 1 60); do
  status="$(docker inspect --format '{{.State.Health.Status}}' panoptic-smoke-server)"
  [ "$status" = "healthy" ] && break
  [ "$(docker inspect --format '{{.State.Running}}' panoptic-smoke-server)" = "true" ] || fail "the server stopped"
  sleep 1
done
[ "$status" = "healthy" ] || fail "the image's health check reports '$status'"

echo "The server's process is not root..."
# The process as the host sees it: the image has no `id` to run.
uid="$(awk '/^Uid:/ { print $2 }' "/proc/$(docker inspect --format '{{.State.Pid}}' panoptic-smoke-server)/status")"
[ -n "$uid" ] && [ "$uid" != "0" ] || fail "the server runs with UID '${uid}'"

echo "It answers its version, its readiness and the interface..."
version="$(curl --fail --silent --show-error http://127.0.0.1:8080/api/v1/version)"
echo "$version" | jq --exit-status '.version | test("^[0-9]+\\.[0-9]+\\.[0-9]+")' > /dev/null || fail "unexpected version: $version"
[ "$(curl --fail --silent --show-error http://127.0.0.1:8080/health/ready)" = "Healthy" ] || fail "the server is not ready"
page="$(curl --fail --silent --show-error --dump-header /tmp/panoptic-smoke-headers http://127.0.0.1:8080/)"
echo "$page" | grep --quiet '<div id="root">' || fail "the interface's page is not served"
echo "$page" | grep --quiet '__CSP_NONCE__' && fail "the page still holds the nonce placeholder"
grep --quiet --ignore-case '^content-security-policy:' /tmp/panoptic-smoke-headers || fail "no Content-Security-Policy"

echo "OK: $image (version $(echo "$version" | jq --raw-output .version), UID $uid)"

#!/usr/bin/env bash
# Starts deploy/compose/compose.yaml with a given image and checks what its
# README promises: one command brings up the database, the migrations and the
# server; the server is healthy and serves its version and the interface; no
# password is in the server's environment; and a second start reuses the
# generated password. With --render, a browser also opens the interface the
# image serves, in English and in French, and reads the server's version on
# it (src/web/e2e/deployment.spec.ts; needs the packages of src/web and
# Playwright's browser). Used by the compose-smoke job of ci.yml.
#
#   .github/scripts/compose_smoke.sh <image> [--render]
set -euo pipefail

export PANOPTIC_IMAGE="${1:?usage: compose_smoke.sh <image> [--render]}"
render="${2:-}"
[ -z "$render" ] || [ "$render" = "--render" ] || { echo "usage: compose_smoke.sh <image> [--render]" >&2; exit 2; }
compose=(docker compose --file deploy/compose/compose.yaml --project-name panoptic-smoke)
base="http://127.0.0.1:8080"

cleanup() {
  "${compose[@]}" down --volumes --remove-orphans > /dev/null 2>&1 || true
}
trap cleanup EXIT
cleanup

fail() {
  echo "FAILED: $1" >&2
  "${compose[@]}" ps --all >&2 || true
  "${compose[@]}" logs --tail 60 >&2 || true
  exit 1
}

probe() {
  version="$(curl --fail --silent --show-error "$base/api/v1/version")" || fail "the version endpoint does not answer"
  echo "$version" | jq --exit-status '.version | test("^[0-9]+\\.[0-9]+\\.[0-9]+")' > /dev/null || fail "unexpected version: $version"
  [ "$(curl --fail --silent --show-error "$base/health/ready")" = "Healthy" ] || fail "the server is not ready"
  [ "$(curl --fail --silent --show-error "$base/health/live")" = "Healthy" ] || fail "the server is not alive"
  page="$(curl --fail --silent --show-error "$base/")" || fail "the interface's page is not served"
  echo "$page" | grep --quiet '<div id="root">' || fail "the interface's page is not served"
  # The script the page names is in the image: the interface was built into it.
  script="$(echo "$page" | grep --only-matching '/assets/[^"]*\.js' | head -n 1)"
  [ -n "$script" ] || fail "the page names no script"
  curl --fail --silent --show-error --output /dev/null "$base$script" || fail "the interface's script $script is not served"
}

echo "First start: one command..."
"${compose[@]}" up --detach --wait --no-build --wait-timeout 180 || fail "docker compose up failed"
probe

if [ -n "$render" ]; then
  echo "The interface the image serves, in a browser..."
  PANOPTIC_BASE_URL="$base" pnpm --dir src/web exec playwright test --trace off || fail "the interface does not show the version"
fi

echo "The migrations ran once and succeeded..."
[ "$("${compose[@]}" ps --all --format json migrate | jq --slurp --raw-output '.[0].ExitCode')" = "0" ] || fail "migrate did not exit with 0"

echo "The server holds no password in its environment, and is not root..."
server="$("${compose[@]}" ps --quiet server)"
docker inspect --format '{{range .Config.Env}}{{println .}}{{end}}' "$server" | grep --ignore-case --quiet 'password=' \
  && fail "a password is in the server's environment"
uid="$(awk '/^Uid:/ { print $2 }' "/proc/$(docker inspect --format '{{.State.Pid}}' "$server")/status")"
[ -n "$uid" ] && [ "$uid" != "0" ] || fail "the server runs with UID '${uid}'"
[ "$(docker inspect --format '{{.HostConfig.ReadonlyRootfs}}' "$server")" = "true" ] || fail "the server's root file system is writable"

echo "The database publishes no port..."
[ -z "$(docker port "$("${compose[@]}" ps --quiet db)")" ] || fail "the database is published"

echo "Second start: the data and the generated password are kept..."
"${compose[@]}" down > /dev/null 2>&1 || fail "docker compose down failed"
"${compose[@]}" up --detach --wait --no-build --wait-timeout 180 || fail "the second docker compose up failed"
probe

echo "OK: $PANOPTIC_IMAGE with docker compose (version $(echo "$version" | jq --raw-output .version))"

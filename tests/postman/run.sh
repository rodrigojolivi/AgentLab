#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../.."

base_url=http://127.0.0.1:5000
api_dll=src/Olivitec.AgentLab.Api/bin/Release/net10.0/Olivitec.AgentLab.Api.dll
collection=tests/postman/tasks.postman_collection.json

work_dir=$(mktemp -d "${TMPDIR:-/tmp}/agentlab-postman.XXXXXX")
api_log="$work_dir/api.log"
api_pid=

cleanup() {
  local status=$?
  if [[ -n $api_pid ]]; then
    kill "$api_pid" 2>/dev/null || true
    wait "$api_pid" 2>/dev/null || true
  fi
  if (( status != 0 )) && [[ -f $api_log ]]; then
    printf '\nAPI log:\n' >&2
    cat "$api_log" >&2
  fi
  rm -rf -- "$work_dir"
}

trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

dotnet "$api_dll" --urls "$base_url" \
  --Logging:LogLevel:Microsoft.Hosting.Lifetime=Information >"$api_log" 2>&1 &
api_pid=$!

deadline=$((SECONDS + 30))
until grep -Fq "Now listening on: $base_url" "$api_log" &&
  [[ $(curl --noproxy '*' --silent --output /dev/null --write-out '%{http_code}' \
    --max-time 1 "$base_url/health") == 200 ]]; do
  if ! kill -0 "$api_pid" 2>/dev/null; then
    printf 'The API exited before it became ready at %s.\n' "$base_url" >&2
    exit 1
  fi
  if (( SECONDS >= deadline )); then
    printf 'Timed out waiting for GET %s/health to return HTTP 200.\n' "$base_url" >&2
    exit 1
  fi
  sleep 0.25
done

export npm_config_cache="$work_dir/npm-cache"
npm exec --yes --package=newman@6.2.1 -- newman run "$collection" \
  --env-var "baseUrl=$base_url" --timeout-request 5000 --ignore-redirects

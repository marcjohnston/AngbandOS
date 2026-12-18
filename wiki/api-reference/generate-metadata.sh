#!/usr/bin/env bash
set -euo pipefail
pin=c6924e3a2821fca2b2cac20170fc05bda714a844
root="$(git rev-parse --show-toplevel)"
stage="$root/wiki/api-reference"
test "$(git -C "$root" rev-parse HEAD)" = "$pin" || { echo "Check out the exact source revision $pin in an isolated worktree." >&2; exit 1; }
git -C "$root" diff --quiet -- 'AngbandOS*' &&
git -C "$root" diff --cached --quiet -- 'AngbandOS*' || { echo "Source tree is modified." >&2; exit 1; }
python3 "$stage/check-starter.py" "$root" "$stage/starter-api.json"
tool="$stage/.docfx"
test -x "$tool/docfx" || dotnet tool install docfx --version 2.82.0 --tool-path "$tool"
"$tool/docfx" --version | grep -E '(^|[^0-9])2\.82\.0([^0-9]|$)' >/dev/null
"$tool/docfx" metadata "$stage/docfx.json"
test -f "$stage/api/toc.yml"
printf 'Metadata only: %s\n' "$stage/api"


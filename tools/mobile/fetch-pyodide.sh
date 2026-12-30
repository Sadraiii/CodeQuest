#!/usr/bin/env bash
# Downloads the pinned Pyodide from the npm registry into the iPhone app's wwwroot (git-ignored).
# Run once before building the mobile app. Works on macOS and Linux; needs curl, tar and openssl.
# To upgrade: change VERSION and INTEGRITY (dist.integrity at https://registry.npmjs.org/pyodide/<version>).
set -euo pipefail

VERSION=314.0.8
INTEGRITY=sha512-74Wq1kXOC+CCEzAfxuRAO701nAcCMLjf8NrwvWpu8S41dVMXwXmLQ05dYB+F4e46AdnGo0oq7YHSVUpHsoarLQ==
# Only what the standard library needs; no packages, console pages, source maps or type files.
FILES="pyodide.mjs pyodide.asm.mjs pyodide.asm.wasm python_stdlib.zip pyodide-lock.json"

root="$(cd "$(dirname "$0")/../.." && pwd)"
target="$root/src/CodeQuest.Mobile/wwwroot/runner/python/pyodide"

if [ -f "$target/VERSION" ] && [ "$(cat "$target/VERSION")" = "$VERSION" ]; then
  complete=yes
  for f in $FILES; do [ -s "$target/$f" ] || complete=no; done
  if [ "$complete" = yes ]; then echo "Pyodide $VERSION is already in $target"; exit 0; fi
fi

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
curl -fsSL --retry 3 -o "$work/pyodide.tgz" "https://registry.npmjs.org/pyodide/-/pyodide-$VERSION.tgz"

actual="sha512-$(openssl dgst -sha512 -binary "$work/pyodide.tgz" | openssl base64 -A)"
if [ "$actual" != "$INTEGRITY" ]; then
  echo "Integrity check failed for pyodide-$VERSION.tgz" >&2
  echo "  expected $INTEGRITY" >&2
  echo "  got      $actual" >&2
  exit 1
fi

mkdir "$work/out"
members=""
for f in $FILES; do members="$members package/$f"; done
# shellcheck disable=SC2086
tar -xzf "$work/pyodide.tgz" -C "$work/out" $members

rm -rf "$target"
mkdir -p "$target"
for f in $FILES; do mv "$work/out/package/$f" "$target/$f"; done
echo "$VERSION" > "$target/VERSION"
echo "Pyodide $VERSION is in $target"

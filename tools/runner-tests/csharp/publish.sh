#!/usr/bin/env sh
# Publishes the in-browser C# runner. Usage: publish.sh [output-folder]
# The files to ship are in <output-folder> (default: artifacts/csharp-runner).
set -eu
root=$(cd "$(dirname "$0")/../../.." && pwd)
out=${1:-"$root/artifacts/csharp-runner"}
command -v dotnet >/dev/null 2>&1 || PATH="$HOME/.dotnet:$PATH"
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
dotnet publish "$root/src/CodeQuest.Runner.Wasm" -c Release -o "$tmp" --nologo
rm -rf "$out"
mkdir -p "$out"
cp -R "$tmp/wwwroot/." "$out/"
du -sh "$out"

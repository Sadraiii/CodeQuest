#!/usr/bin/env bash
# macOS only: draws every widget in a simulator and collects the PNGs. Fails if the small app that
# draws them finds the day rules, fonts or pictures broken.
# Usage: widget-screenshots.sh <output dir>   (after build-widgets.sh iphonesimulator WidgetSnapshots)
set -euo pipefail

out=$1
mkdir -p "$out"
out=$(cd "$out" && pwd)
here=$(cd "$(dirname "$0")" && pwd)
app=$here/../../src/CodeQuest.Widgets/build/Release-iphonesimulator/WidgetSnapshots.app
bundle=${BUNDLE_ID:-com.sadraiii.codequest}.snapshots

udid=$(bash "$here/pick-simulator.sh")
trap 'xcrun simctl shutdown "$udid" 2>/dev/null || true' EXIT
xcrun simctl boot "$udid"
xcrun simctl bootstatus "$udid" -b
xcrun simctl install "$udid" "$app"
xcrun simctl launch --stdout="$out/stdout.log" --stderr="$out/stderr.log" "$udid" "$bundle"

for _ in $(seq 60); do
  grep -qs 'SNAPSHOTS ' "$out/stdout.log" && break
  sleep 3
done
cat "$out/stdout.log" 2>/dev/null || true
grep -qs 'SNAPSHOTS DONE' "$out/stdout.log" || {
  echo "::error::The widget pictures were not drawn; see the ios-widgets artifact."
  exit 1
}
cp "$(xcrun simctl get_app_container "$udid" "$bundle" data)"/Documents/snapshots/*.png "$out/"

#!/usr/bin/env bash
# Installs the app in an iPhone simulator, runs its self-test and collects evidence.
# Usage: simulator-selftest.sh <path/to/App.app> <bundle id> <output dir>
# Passes only if the app reports "SELFTEST DONE ok" on stdout, in the system log
# or in a file in its data container.
set -euo pipefail

app=$1
bundle=$2
out=$3
timeout_s=${SELFTEST_TIMEOUT:-600}
mkdir -p "$out"
out=$(cd "$out" && pwd)

# Newest installed iOS runtime that the selected Xcode can run, then a regular iPhone on it.
sdk=$(xcrun --sdk iphonesimulator --show-sdk-version)
udid=$(xcrun simctl list devices available -j | python3 -I -c '
import json, re, sys
sdk = tuple(map(int, sys.argv[1].split(".")[:2]))
found = []
for runtime, devices in json.load(sys.stdin)["devices"].items():
    m = re.search(r"SimRuntime\.iOS-(\d+)-(\d+)", runtime)
    if not m:
        continue
    version = (int(m[1]), int(m[2]))
    if version > sdk:
        continue
    for d in devices:
        name = d["name"]
        if name.startswith("iPhone") and "Duo" not in name:
            found.append((version, "Pro" in name and "Max" not in name, name, d["udid"]))
if not found:
    sys.exit("No iPhone simulator found")
best = max(found)
print(best[3])
print("Using %s, iOS %d.%d" % (best[2], *best[0]), file=sys.stderr)
' "$sdk")

xcrun simctl boot "$udid"
xcrun simctl bootstatus "$udid" -b

log_pid=
cleanup() {
  [ -n "$log_pid" ] && kill "$log_pid" 2>/dev/null
  data=$(xcrun simctl get_app_container "$udid" "$bundle" data 2>/dev/null) &&
    find "$data" -name selftest.log -exec cp {} "$out/" \; 2>/dev/null
  cp "$HOME"/Library/Logs/DiagnosticReports/*.ips "$out/" 2>/dev/null
  xcrun simctl shutdown "$udid" 2>/dev/null
  return 0
}
trap cleanup EXIT

executable=$(/usr/libexec/PlistBuddy -c 'Print :CFBundleExecutable' "$app/Info.plist")
xcrun simctl spawn "$udid" log stream --level debug --style compact \
  --predicate "process == \"$executable\"" > "$out/system.log" 2>&1 &
log_pid=$!

xcrun simctl install "$udid" "$app"
SIMCTL_CHILD_CODEQUEST_SELFTEST=1 xcrun simctl launch \
  --stdout="$out/stdout.log" --stderr="$out/stderr.log" "$udid" "$bundle"

data=$(xcrun simctl get_app_container "$udid" "$bundle" data)
result=
shot=0
start=$SECONDS
while [ $((SECONDS - start)) -lt "$timeout_s" ]; do
  result=$(grep -rhaoE 'SELFTEST DONE (ok|fail)' \
    "$out/stdout.log" "$out/stderr.log" "$out/system.log" "$data" 2>/dev/null | head -n 1 || true)
  [ -n "$result" ] && break
  # A screenshot now and then shows where a hung run stopped.
  if [ $(((SECONDS - start) / 20)) -ge "$shot" ]; then
    shot=$((shot + 1))
    xcrun simctl io "$udid" screenshot "$out/screen-$(printf '%02d' "$shot").png" || true
  fi
  sleep 3
done

sleep 3
xcrun simctl io "$udid" screenshot "$out/screen-final.png" || true

echo "----- app output (last 100 lines) -----"
tail -n 100 "$out/stdout.log" "$out/stderr.log" 2>/dev/null || true

case $result in
  "SELFTEST DONE ok") echo "$result" ;;
  "SELFTEST DONE fail") echo "::error::The app's self-test failed. See the ios-simulator artifact."; exit 1 ;;
  *) echo "::error::No 'SELFTEST DONE' within ${timeout_s}s. The app crashed or hung; see the ios-simulator artifact."; exit 1 ;;
esac

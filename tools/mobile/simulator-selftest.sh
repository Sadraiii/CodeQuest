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

udid=$(bash "$(dirname "$0")/pick-simulator.sh")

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
bash "$(dirname "$0")/check-widgets.sh" "$app" "$bundle" "$udid" "$out"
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

# Without "DONE" the app most likely crashed: say where, as the artifact isn't always at hand.
if [ -z "$result" ]; then
  sleep 10
  for report in "$HOME"/Library/Logs/DiagnosticReports/*.ips; do
    [ -f "$report" ] || continue
    echo "----- crash report $(basename "$report") -----"
    python3 -I -c '
import json, sys
body = json.loads(open(sys.argv[1]).read().split("\n", 1)[1])
print(body.get("exception"), body.get("termination"), body.get("asi"))
images = body.get("usedImages", [])
thread = body.get("threads", [{}])[body.get("faultingThread", 0)]
for frame in (body.get("lastExceptionBacktrace") or thread.get("frames", []))[:40]:
    print(images[frame["imageIndex"]].get("name"), frame.get("symbol"), frame.get("imageOffset"))
' "$report" || true
  done
  grep -aE 'Terminating app|Fatal error|SIGABRT|SIGSEGV|Unhandled' "$out/system.log" "$out/stderr.log" | tail -n 30 || true
fi

echo "----- TEMPORARY sync trace -----"
grep -ahE 'SYNCTRACE|Exception' "$out/stdout.log" "$out/stderr.log" | head -n 60 || true
grep -aiE 'UserNotifications|notification ?settings|usernoti' "$out/system.log" | grep -v SYNCTRACE | head -n 60 | cut -c1-400 || true

case $result in
  "SELFTEST DONE ok") echo "$result" ;;
  "SELFTEST DONE fail") echo "::error::The app's self-test failed. See the ios-simulator artifact."; exit 1 ;;
  *) echo "::error::No 'SELFTEST DONE' within ${timeout_s}s. The app crashed or hung; see the ios-simulator artifact."; exit 1 ;;
esac

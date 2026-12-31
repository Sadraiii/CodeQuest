#!/usr/bin/env bash
# Prints the id of an iPhone simulator: newest installed iOS runtime that the selected Xcode can run.
set -euo pipefail

sdk=$(xcrun --sdk iphonesimulator --show-sdk-version)
xcrun simctl list devices available -j | python3 -I -c '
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
' "$sdk"

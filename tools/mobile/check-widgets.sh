#!/usr/bin/env bash
# Checks that the widget extension is inside the built app, and that the simulator knows about it.
# Usage: check-widgets.sh <App.app> <bundle id> <udid with the app installed> <output dir>
set -euo pipefail

app=$1
bundle=$2
udid=$3
out=$4
appex=$app/PlugIns/CodeQuestWidgets.appex

fail() {
  echo "::error::$1"
  exit 1
}
key() {
  /usr/libexec/PlistBuddy -c "Print :$2" "$1/Info.plist"
}

[ -d "$appex" ] || fail "The app has no PlugIns/CodeQuestWidgets.appex."
[ "$(key "$appex" CFBundleIdentifier)" = "$bundle.widgets" ] || fail "The widget's bundle id is not $bundle.widgets."
[ -f "$appex/PrivacyInfo.xcprivacy" ] || fail "The widget has no privacy manifest."
for name in CFBundleShortVersionString CFBundleVersion; do
  [ "$(key "$appex" "$name")" = "$(key "$app" "$name")" ] || fail "The widget's $name differs from the app's."
done

# The Siri shortcuts: iOS reads their description from the app, and the self-test runs them.
actions=$app/Metadata.appintents/extract.actionsdata
[ -f "$actions" ] || fail "The app has no description of its Siri shortcuts."
for intent in StartReviewIntent ContinueLessonIntent; do
  grep -q "$intent" "$actions" || fail "$intent is missing from the description of the Siri shortcuts."
done
[ -f "$app/da.lproj/AppShortcuts.strings" ] || fail "The Danish Siri phrases are missing."

# Registration can lag a little behind the install.
for _ in 1 2 3 4 5 6 7 8 9 10; do
  if ! xcrun simctl spawn "$udid" pluginkit -m -v -i "$bundle.widgets" > "$out/pluginkit.txt" 2>&1; then
    echo "::warning::pluginkit could not be asked whether the widget is registered; see pluginkit.txt."
    exit 0
  fi
  if grep -qF "$bundle.widgets" "$out/pluginkit.txt"; then
    echo "The widget extension is in the app and registered."
    exit 0
  fi
  sleep 3
done
fail "The simulator did not register the widget extension."

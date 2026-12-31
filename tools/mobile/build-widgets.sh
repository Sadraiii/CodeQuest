#!/usr/bin/env bash
# macOS only: builds the widget extension into src/CodeQuest.Widgets/build/Release-<sdk>, where CodeQuest.Mobile.csproj picks them up.
# Usage: build-widgets.sh <iphonesimulator|iphoneos> [extra target, e.g. WidgetSnapshots]
# Environment: BUNDLE_ID, APP_VERSION and BUILD_NUMBER must match the app's (defaults match the project).
# To sign for TestFlight (both from asc_signing.py): WIDGET_PROFILE, the extension's provisioning profile.
set -euo pipefail

sdk=$1
shift
case $sdk in
  iphonesimulator | iphoneos) ;;
  *) echo "Usage: build-widgets.sh <iphonesimulator|iphoneos> [target]" >&2; exit 2 ;;
esac

# Pinned, with its checksum. https://github.com/yonaskolb/XcodeGen/releases
xcodegen_version=2.49.1
xcodegen_sha256=85a9fc411a8d0c1679093b9cd56f6cc4d6b360758eb8a0819cc730e10730f63b

cd "$(dirname "$0")/../../src/CodeQuest.Widgets"
tools=build/xcodegen-$xcodegen_version
if [ ! -x "$tools/xcodegen/bin/xcodegen" ]; then
  mkdir -p "$tools"
  curl -fsSL --retry 3 -o "$tools/xcodegen.zip" \
    "https://github.com/yonaskolb/XcodeGen/releases/download/$xcodegen_version/xcodegen.zip"
  echo "$xcodegen_sha256  $tools/xcodegen.zip" | shasum -a 256 -c -
  unzip -q -o "$tools/xcodegen.zip" -d "$tools"
fi
"$tools/xcodegen/bin/xcodegen" generate --spec project.yml --quiet

targets=(-target CodeQuestWidgets)
for extra in "$@"; do
  targets+=(-target "$extra")
done

if [ "$sdk" = iphonesimulator ]; then
  # Ad hoc: Xcode then writes the App Group into the binary, which is what the simulator reads.
  signing=(CODE_SIGN_IDENTITY=- CODE_SIGNING_ALLOWED=YES CODE_SIGNING_REQUIRED=NO)
else
  # Unsigned here; the .NET build signs the extension together with the app.
  signing=(CODE_SIGNING_ALLOWED=NO)
fi

rm -rf "build/Release-$sdk"
xcodebuild -project CodeQuestWidgets.xcodeproj "${targets[@]}" -configuration Release -sdk "$sdk" \
  ARCHS=arm64 ONLY_ACTIVE_ARCH=NO SYMROOT="$PWD/build" OBJROOT="$PWD/build/obj" \
  HOST_BUNDLE_ID="${BUNDLE_ID:-com.sadraiii.codequest}" \
  MARKETING_VERSION="${APP_VERSION:-1.0}" \
  CURRENT_PROJECT_VERSION="${BUILD_NUMBER:-1}" \
  "${signing[@]}" build

# The .NET build signs the extension but embeds no profile in it, so it goes in now.
if [ -n "${WIDGET_PROFILE:-}" ]; then
  cp "$WIDGET_PROFILE" "build/Release-$sdk/CodeQuestWidgets.appex/embedded.mobileprovision"
fi

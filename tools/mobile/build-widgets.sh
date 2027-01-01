#!/usr/bin/env bash
# macOS only: builds the widget extension into src/CodeQuest.Widgets/build/Release-<sdk>, and the Siri shortcuts
# into build/Shortcuts-<sdk>. CodeQuest.Mobile.csproj picks both up.
# Usage: build-widgets.sh <iphonesimulator|iphoneos> [extra target, e.g. WidgetSnapshots]
# Environment: BUNDLE_ID, APP_VERSION and BUILD_NUMBER must match the app's (defaults match the project).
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

# The shortcuts are built on their own: both targets make a module called CodeQuestShortcuts, which would
# collide in one products folder.
out=$PWD/build/Shortcuts-$sdk
rm -rf "$out" build/shortcuts
mkdir -p "$out"
for target in CodeQuestShortcuts ShortcutsHost; do
  xcodebuild -project CodeQuestWidgets.xcodeproj -target "$target" -configuration Release -sdk "$sdk" \
    ARCHS=arm64 ONLY_ACTIVE_ARCH=NO SYMROOT="$PWD/build/shortcuts/$target" OBJROOT="$PWD/build/shortcuts/obj" \
    HOST_BUNDLE_ID="${BUNDLE_ID:-com.sadraiii.codequest}" CODE_SIGNING_ALLOWED=NO build
done
cp "build/shortcuts/CodeQuestShortcuts/Release-$sdk/libCodeQuestShortcuts.a" "$out/"
host=build/shortcuts/ShortcutsHost/Release-$sdk/ShortcutsHost.app
[ -f "$host/Metadata.appintents/extract.actionsdata" ] || {
  echo "::error::Xcode wrote no description of the shortcuts (Metadata.appintents)."
  exit 1
}
# Everything iOS reads: the description, the phrases in both languages and what Siri trains on.
mkdir -p "$out/bundle"
cp -R "$host/Metadata.appintents" "$host"/*.lproj "$out/bundle/"
find "$out/bundle" -type f

# The .NET linker is not told where Swift's libraries are; a Swift static library needs to be.
sdk_path=$(xcrun --sdk "$sdk" --show-sdk-path)
toolchain=$(dirname "$(dirname "$(xcrun --find swiftc)")")
cat > "$out/Swift.props" <<PROPS
<Project>
  <PropertyGroup>
    <SwiftLinkerFlags>-L$sdk_path/usr/lib/swift -L$toolchain/lib/swift/$sdk -Wl,-rpath,/usr/lib/swift</SwiftLinkerFlags>
  </PropertyGroup>
</Project>
PROPS

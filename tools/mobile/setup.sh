#!/usr/bin/env bash
# CI only (macOS runner): picks Xcode, installs the workloads and fetches what the app bundles.
# The three versions move together: each dotnet/macios release needs one exact Xcode.
# https://github.com/dotnet/macios/releases/tag/dotnet-10.0.1xx-xcode27.2.10029
# When you bump them, bump dotnet-version in both ios-*.yml files too.
set -euo pipefail

XCODE_APP=/Applications/Xcode_27.2.app
WORKLOAD_SET=10.0.405.1

cd "$(dirname "$0")/../.."

sudo xcode-select -s "$XCODE_APP"
xcodebuild -version
dotnet --version
dotnet workload install maui-ios --version "$WORKLOAD_SET"

bash tools/mobile/fetch-pyodide.sh
bash tools/runner-tests/csharp/publish.sh src/CodeQuest.Mobile/wwwroot/runner/csharp

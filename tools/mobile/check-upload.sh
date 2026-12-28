#!/usr/bin/env bash
# Decides from altool's log whether the upload worked. Its exit code can't be trusted: Xcode 26's altool
# prints "ERROR: [altool...] Failed to upload package." and still exits with 0.
# Usage: check-upload.sh <log>
set -euo pipefail

log=$1

if grep -qE 'ERROR: \[|ERROR ITMS|UPLOAD FAILED|Failed to upload package' "$log"; then
  echo "::error::The upload to TestFlight failed; the reason is in the log above."
  exit 1
fi

if ! grep -qE 'UPLOAD SUCCEEDED|No errors uploading' "$log"; then
  echo "::error::altool did not say that the upload succeeded; see the log above."
  exit 1
fi

echo "Apple has the build."

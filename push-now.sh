#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"

echo "Clearing wrong cached GitHub login (wowzi)..."
printf "protocol=https\nhost=github.com\n\n" | git credential-osxkeychain erase || true
security delete-internet-password -s github.com -a 177211285 2>/dev/null || true
while security delete-internet-password -s github.com 2>/dev/null; do :; done

git remote remove origin 2>/dev/null || true
git remote add origin https://github.com/buju-bat/Azure-project.git

GH_BIN="./.tools/gh_2.81.0_macOS_arm64/bin/gh"
if [ -x "$GH_BIN" ]; then
  echo
  echo "Sign in with kelvinmbugua14060@gmail.com (buju-bat) in the browser..."
  "$GH_BIN" auth logout --hostname github.com 2>/dev/null || true
  "$GH_BIN" auth login --hostname github.com --git-protocol https --web
  "$GH_BIN" auth setup-git
fi

echo
echo "Pushing to https://github.com/buju-bat/Azure-project ..."
git push -u origin main
echo "Done: https://github.com/buju-bat/Azure-project"

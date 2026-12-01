#!/bin/bash
# Sign in as buju-bat in the browser, then push. No PAT paste.
set -euo pipefail
cd "$(dirname "$0")"

GH_BIN="./.tools/gh_2.81.0_macOS_arm64/bin/gh"
if [ ! -x "$GH_BIN" ]; then
  echo "Missing local gh binary at $GH_BIN"
  exit 1
fi

echo "Clearing cached Wowzi GitHub login..."
printf "protocol=https\nhost=github.com\n\n" | git credential-osxkeychain erase || true
security delete-internet-password -s github.com -a 177211285 2>/dev/null || true
while security delete-internet-password -s github.com 2>/dev/null; do :; done

git remote set-url origin https://github.com/buju-bat/Azure-project.git

echo
echo "A browser window will open. Sign in with:"
echo "  kelvinmbugua14060@gmail.com  (GitHub user: buju-bat)"
echo "  then approve access."
echo
"$GH_BIN" auth logout --hostname github.com 2>/dev/null || true
"$GH_BIN" auth login --hostname github.com --git-protocol https --web
"$GH_BIN" auth setup-git

echo
echo "Pushing..."
git push -u origin main
echo
echo "Done: https://github.com/buju-bat/Azure-project"

#!/usr/bin/env bash
# Fails if any tracked code or Markdown file contains a non-ASCII character.
# Code must be English/ASCII; user-facing text belongs in .resx resources (not checked here).
# Usage: bash eng/check-ascii.sh        (runs in CI and locally in Git Bash)

set -euo pipefail
cd "$(git rev-parse --show-toplevel)"

mapfile -d '' files < <(git ls-files -z -- \
  '*.cs' '*.razor' '*.cshtml' '*.csproj' '*.props' '*.targets' '*.slnx' \
  '*.json' '*.yml' '*.yaml' '*.css' '*.js' '*.ps1' '*.sh' '*.md' \
  ':!:**/wwwroot/lib/**')

if [ ${#files[@]} -eq 0 ]; then
  echo "check-ascii: no files to check"
  exit 0
fi

# LC_ALL=C makes grep treat every byte >= 0x80 as a match.
if LC_ALL=C grep -nH '[^[:print:][:space:]]' -- "${files[@]}"; then
  echo
  echo "check-ascii: FAILED. Non-ASCII characters found in the lines above."
  echo "Move user-facing text to a .resx resource; use \\uXXXX escapes in tests."
  exit 1
fi

echo "check-ascii: OK (${#files[@]} files)"

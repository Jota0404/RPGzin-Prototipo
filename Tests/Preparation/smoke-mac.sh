#!/usr/bin/env bash
set -euo pipefail

root=$(cd "$(dirname "$0")/../.." && pwd)
revision=$(git -C "$root" rev-parse --verify "${1:-HEAD}^{commit}")
version=$(git -C "$root" show "$revision:ProjectSettings/ProjectVersion.txt" | sed -n 's/^m_EditorVersion: //p')
editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
project=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-e2-smoke.XXXXXX")
printf '%s | %s\n' "$revision" "$project"
git -C "$root" archive "$revision" Assets Packages ProjectSettings | tar -xf - -C "$project"
mkdir -p "$project/Assets/Editor"
git -C "$root" show "$revision:Tests/Preparation/E2Smoke.cs" > "$project/Assets/Editor/E2Smoke.cs"
"$editor" -batchmode -nographics -projectPath "$project" -executeMethod E2Smoke.Run -logFile "$project/e2-smoke.log"
rg '^PASS E2 SMOKE|^E2 SMOKE TOTAL' "$project/e2-smoke.log"

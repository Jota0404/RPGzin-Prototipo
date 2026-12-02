#!/usr/bin/env bash
set -eu

repo_root=$(cd "$(dirname "$0")/../.." && pwd)
probe_sources="$repo_root/Tests/UiProbe"
probe_dir=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-ui.XXXXXX")
unity_editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity}"
baseline=baseline-e0-20261202

printf 'Projeto temporário: %s\n' "$probe_dir"
mkdir -p "$probe_dir/Assets/UiProbe/Editor" "$probe_dir/Packages" "$probe_dir/ProjectSettings"
cp "$probe_sources/E0UiProbe.cs" "$probe_sources/ProbeTheme.tss" "$probe_dir/Assets/UiProbe/"
cp "$probe_sources/E0UiProbeBuild.cs" "$probe_dir/Assets/UiProbe/Editor/"
for settings_file in ProjectVersion.txt ProjectSettings.asset; do
    git -C "$repo_root" show "$baseline:ProjectSettings/$settings_file" > "$probe_dir/ProjectSettings/$settings_file"
done

cat > "$probe_dir/Packages/manifest.json" <<'JSON'
{
  "dependencies": {
    "com.unity.inputsystem": "1.20.1",
    "com.unity.ugui": "2.0.0",
    "com.unity.modules.imgui": "1.0.0",
    "com.unity.modules.uielements": "1.0.0"
  }
}
JSON

"$unity_editor" -batchmode -nographics -quit -projectPath "$probe_dir" \
    -executeMethod E0UiProbeBuild.Mac -logFile "$probe_dir/unity.log"
test -d "$probe_dir/Builds/UiProbe/E0UiProbe.app"
printf 'Aplicativo: %s\n' "$probe_dir/Builds/UiProbe/E0UiProbe.app"

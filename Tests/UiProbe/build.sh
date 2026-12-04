#!/usr/bin/env bash
set -eu

if [[ $# -ne 1 ]]; then
    printf 'Uso: %s mac|windows\n' "$0" >&2
    exit 2
fi
case "$1" in
    mac) method=Mac ;;
    windows) method=Windows ;;
    *) printf 'Alvo inválido: %s\n' "$1" >&2; exit 2 ;;
esac

repo_root=$(cd "$(dirname "$0")/../.." && pwd)
probe_sources="$repo_root/Tests/UiProbe"
unity_editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity}"
baseline=baseline-e0-20261202
if [[ ! -x "$unity_editor" ]]; then
    printf 'Editor Unity indisponível: %s\n' "$unity_editor" >&2
    exit 1
fi
probe_dir=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-ui.XXXXXX")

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
    -executeMethod "E0UiProbeBuild.$method" -logFile "$probe_dir/unity.log"
output_dir="$probe_dir/Builds/UiProbe"
case "$1" in
    mac)
        test -d "$output_dir/E0UiProbe.app"
        printf 'Aplicativo: %s\n' "$output_dir/E0UiProbe.app"
        ;;
    windows)
        player="$output_dir/E0UiProbe.exe"
        test -s "$player"
        test -s "$output_dir/E0UiProbe_Data/globalgamemanagers"
        file -b "$player" | grep -Eq 'PE32\+.*x86-64.*Windows'
        printf 'Aplicativo: %s\n' "$player"
        shasum -a 256 "$player"
        ;;
esac

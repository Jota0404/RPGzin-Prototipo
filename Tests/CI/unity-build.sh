#!/usr/bin/env bash
set -euo pipefail

fail() {
    printf '%s\n' "$*" >&2
    exit 1
}

verify_log() {
    local log=$1 artifact=$2 version=$3
    [[ -s "$log" ]] || fail "Log ausente: $log"
    awk -v expected="$version" '
        /^Unity Editor version:/ && $4 == expected { found = 1 }
        END { exit !found }
    ' "$log" || fail "Versão do editor diferente de $version: $log"
    grep -Fxq "RPGzin build concluída: $artifact" "$log" ||
        fail "O log não confirma o build de $artifact: $log"
    grep -Fxq 'Exiting batchmode successfully now!' "$log" ||
        fail "O log não confirma a saída bem-sucedida do editor: $log"
}

verify_builds() {
    local project=$1 mac_log=$2 windows_log=$3
    local mac_output=Builds/Mac/RPGzin.app windows_output=Builds/Windows/RPGzin.exe
    local version_file="$project/ProjectSettings/ProjectVersion.txt"
    local version mac_bundle mac_name mac_binary windows_binary
    [[ -s "$version_file" ]] || fail "Versão do projeto ausente: $version_file"
    version=$(sed -n 's/^m_EditorVersion: //p' "$version_file")
    [[ -n "$version" ]] || fail "Versão do editor ausente: $version_file"
    verify_log "$mac_log" "$mac_output" "$version"
    verify_log "$windows_log" "$windows_output" "$version"

    mac_bundle="$project/$mac_output/Contents"
    mac_name=$(plutil -extract CFBundleExecutable raw -o - "$mac_bundle/Info.plist") ||
        fail "Executável do pacote macOS ausente no Info.plist."
    case "$mac_name" in
        ''|.|..|*/*) fail "Nome de executável macOS inválido: $mac_name" ;;
    esac
    mac_binary="$mac_bundle/MacOS/$mac_name"
    windows_binary="$project/$windows_output"
    [[ -x "$mac_binary" ]] || fail "Executável macOS ausente: $mac_binary"
    [[ -s "$mac_bundle/Resources/Data/globalgamemanagers" ]] || fail "Dados do jogador macOS ausentes."
    [[ -s "$windows_binary" ]] || fail "Executável Windows ausente: $windows_binary"
    [[ -s "$project/Builds/Windows/RPGzin_Data/globalgamemanagers" ]] || fail "Dados do jogador Windows ausentes."
    file -b "$mac_binary" | grep -Eq 'Mach-O.*executable' ||
        fail "Formato inesperado do executável macOS."
    file -b "$windows_binary" | grep -Eq 'PE32\+.*x86-64.*Windows' ||
        fail "Formato inesperado do executável Windows x64."

    printf 'Unity %s | macOS e Windows x64 conferidos\n' "$version"
    shasum -a 256 "$mac_binary" "$windows_binary"
}

build_revision() {
    local revision=$1
    local root commit project version editor
    root=$(cd "$(dirname "$0")/../.." && pwd)
    commit=$(git -C "$root" rev-parse --verify --end-of-options "$revision^{commit}")
    project=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-unity.XXXXXX")
    printf 'Revisão %s | Projeto temporário: %s\n' "$commit" "$project"
    git -C "$root" archive "$commit" Assets Packages ProjectSettings | tar -xf - -C "$project"
    version=$(sed -n 's/^m_EditorVersion: //p' "$project/ProjectSettings/ProjectVersion.txt")
    [[ -n "$version" ]] || fail "Versão do editor ausente na revisão $commit."
    editor="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}"
    [[ -x "$editor" ]] || fail "Editor Unity $version indisponível: $editor"
    "$editor" -batchmode -nographics -quit -projectPath "$project" \
        -executeMethod RPGzin.Editor.BuildGame.Mac -logFile "$project/unity-mac.log"
    "$editor" -batchmode -nographics -quit -projectPath "$project" \
        -executeMethod RPGzin.Editor.BuildGame.Windows -logFile "$project/unity-windows.log"
    verify_builds "$project" "$project/unity-mac.log" "$project/unity-windows.log"
}

case "${1:-}" in
    build)
        [[ $# -le 2 ]] || fail "Uso: $0 build [revisão]"
        build_revision "${2:-HEAD}"
        ;;
    verify)
        [[ $# -eq 3 || $# -eq 4 ]] || fail "Uso: $0 verify <projeto> <log-mac> [log-windows]"
        verify_builds "$2" "$3" "${4:-$3}"
        ;;
    *) fail "Uso: $0 build [revisão] | verify <projeto> <log-mac> [log-windows]" ;;
esac

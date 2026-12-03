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

revision_commit() {
    git -C "$root" rev-parse --verify --end-of-options "$1^{commit}"
}

project_version() {
    local version
    version=$(git -C "$root" show "$1:ProjectSettings/ProjectVersion.txt" |
        sed -n 's/^m_EditorVersion: //p')
    [[ -n "$version" ]] || fail "Versão do editor ausente na revisão $1."
    printf '%s\n' "$version"
}

editor_path() {
    printf '%s\n' "${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/$1/Unity.app/Contents/MacOS/Unity}"
}

check_environment() {
    local revision=$1 commit version editor contents installed module_dir have_mac=0 have_windows=0
    [[ "$(uname -s)" == Darwin ]] || fail "A conferência do runner Unity requer macOS."
    commit=$(revision_commit "$revision")
    version=$(project_version "$commit")
    editor=$(editor_path "$version")
    [[ -x "$editor" ]] || fail "Editor Unity $version indisponível: $editor"
    contents=$(cd "$(dirname "$editor")/.." && pwd -P)
    installed=$(plutil -extract CFBundleShortVersionString raw -o - "$contents/Info.plist") ||
        fail "Versão do Unity ausente no Info.plist: $contents"
    [[ "${installed#Unity version }" == "$version" ]] ||
        fail "A revisão $commit requer Unity $version. Editor encontrado: $installed."

    for module_dir in "$contents/PlaybackEngines" "$contents/../../PlaybackEngines"; do
        if [[ -d "$module_dir/MacStandaloneSupport/Variations/macos_x64arm64_player_nondevelopment_mono" ]]; then
            have_mac=1
        fi
        if [[ -s "$module_dir/WindowsStandaloneSupport/Variations/win64_player_nondevelopment_mono/UnityPlayer.dll" ]]; then
            have_windows=1
        fi
    done
    [[ $have_mac == 1 ]] || fail "Módulo de jogador macOS universal (Mono) indisponível: Unity $version."
    [[ $have_windows == 1 ]] || fail "Módulo de jogador Windows x64 (Mono) indisponível: Unity $version."
    printf 'Revisão %s | Unity %s | módulos macOS universal e Windows x64 presentes\n' "$commit" "$version"
}

build_revision() {
    local revision=$1
    local commit project version editor
    commit=$(revision_commit "$revision")
    version=$(project_version "$commit")
    editor=$(editor_path "$version")
    [[ -x "$editor" ]] || fail "Editor Unity $version indisponível: $editor"
    project=$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-unity.XXXXXX")
    printf 'Revisão %s | Projeto temporário: %s\n' "$commit" "$project"
    git -C "$root" archive "$commit" Assets Packages ProjectSettings | tar -xf - -C "$project"
    "$editor" -batchmode -nographics -quit -projectPath "$project" \
        -executeMethod RPGzin.Editor.BuildGame.Mac -logFile "$project/unity-mac.log"
    "$editor" -batchmode -nographics -quit -projectPath "$project" \
        -executeMethod RPGzin.Editor.BuildGame.Windows -logFile "$project/unity-windows.log"
    verify_builds "$project" "$project/unity-mac.log" "$project/unity-windows.log"
}

root=$(cd "$(dirname "$0")/../.." && pwd)

case "${1:-}" in
    check)
        [[ $# -le 2 ]] || fail "Uso: $0 check [revisão]"
        check_environment "${2:-HEAD}"
        ;;
    build)
        [[ $# -le 2 ]] || fail "Uso: $0 build [revisão]"
        build_revision "${2:-HEAD}"
        ;;
    verify)
        [[ $# -eq 3 || $# -eq 4 ]] || fail "Uso: $0 verify <projeto> <log-mac> [log-windows]"
        verify_builds "$2" "$3" "${4:-$3}"
        ;;
    *) fail "Uso: $0 check [revisão] | build [revisão] | verify <projeto> <log-mac> [log-windows]" ;;
esac

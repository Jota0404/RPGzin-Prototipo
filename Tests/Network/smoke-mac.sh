#!/usr/bin/env bash
set -euo pipefail

root=$(cd "$(dirname "$0")/../.." && pwd)
operation=${1:-all}

player_binary() {
    local bundle executable
    bundle=$1/Builds/Mac/RPGzin.app/Contents
    executable=$(/usr/libexec/PlistBuddy -c 'Print :CFBundleExecutable' "$bundle/Info.plist")
    printf '%s/MacOS/%s\n' "$bundle" "$executable"
}

build() {
    local revision version editor
    revision=$(git -C "$root" rev-parse --verify "${2:-HEAD}^{commit}")
    version=$(git -C "$root" show "$revision:ProjectSettings/ProjectVersion.txt" | sed -n 's/^m_EditorVersion: //p')
    editor=${UNITY_EDITOR:-"/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity"}
    project=$1
    mkdir -p "$project"
    printf '%s | Unity %s | %s | %s\n' "$revision" "$version" "$(sw_vers -productVersion)" "$(uname -m)" > "$project/revision.txt"
    git -C "$root" archive "$revision" Assets Packages ProjectSettings | tar -xf - -C "$project"
    if [ -n "${RPGZIN_PACKAGE_CACHE:-}" ]; then
        mkdir -p "$project/Library"
        cp -cR "$RPGZIN_PACKAGE_CACHE" "$project/Library/PackageCache"
    fi
    git -C "$root" show "$revision:Tests/Network/E3Probe.cs" > "$project/Assets/E3Probe.cs"
    "$editor" -batchmode -nographics -projectPath "$project" -executeMethod RPGzin.Editor.BuildGame.Mac -quit -logFile "$project/build.log"
    test -x "$(player_binary "$project")"
}

run_case() (
    set -euo pipefail
    local player=$1 evidence=$2 port=$3 limit=$4
    mkdir -p "$evidence"
    export RPGZIN_E3_INVITE
    RPGZIN_E3_INVITE=$(uuidgen | tr -d '-')
    local pids=()
    trap 'for pid in "${pids[@]}"; do kill "$pid" 2>/dev/null || true; done' EXIT

    launch() {
        local role=$1
        "$player" -batchmode -nographics -logFile "$evidence/$role.log" \
            -rpgE3Probe "$role" "$evidence" "$port" "$limit" --e3-metrics > "$evidence/$role.console" 2>&1 &
        pids+=("$!")
    }
    await_file() {
        local marker=$1
        for ((attempt=0; attempt<160; attempt++)); do
            if [ -e "$evidence/$marker" ]; then return; fi
            if compgen -G "$evidence/*.fail" > /dev/null; then break; fi
            sleep 0.25
        done
        printf 'Marcador ausente: %s/%s\n' "$evidence" "$marker" >&2
        return 1
    }

    if [ "$limit" -eq 3 ]; then
        launch host
        await_file host.ready
        launch player
        await_file player.admitted
        launch master
        await_file master.limit
    else
        launch capacity-host
        await_file capacity-host.ready
        launch capacity-player
        await_file capacity-player.limit
    fi
    launch excess
    if [ "$limit" -eq 3 ]; then launch wrong-return; fi
    for pid in "${pids[@]}"; do wait "$pid"; done
    rg '^PASS E3-A' "$evidence" -g '*.log'
    rg '^E3-A CAPACITY refused: Sala no limite' "$evidence" -g '*.log'
    if [ "$limit" -eq 3 ]; then
        test "$(rg -c '^E3-A AUTH Player .*stateEqual=True result=(Comando reservado|Ator fora)' "$evidence/host.log")" -eq 4
        rg '^E3-A AUTH Master begin .*stateEqual=False result=accepted' "$evidence/host.log"
        rg '^E3-A AUTH Master combat .*stateEqual=False result=accepted' "$evidence/host.log"
        test "$(rg -c '^E3-A AUTH Player move .*stateEqual=False result=accepted' "$evidence/host.log")" -eq 2
    fi
)

run_host_loss() (
    local bin=$1 evidence=$2 port=$3 host_pid peer_pid
    mkdir -p "$evidence"
    "$bin" -batchmode -nographics -logFile "$evidence/host.log" \
        -rpgE3Probe loss-host "$evidence" "$port" 2 &
    host_pid=$!
    trap 'kill "$host_pid" ${peer_pid:-} 2>/dev/null || true' EXIT
    for ((attempt=0; attempt<160; attempt++)); do
        if [ -f "$evidence/loss-host.ready" ]; then break; fi
        sleep 0.25
    done
    test -f "$evidence/loss-host.ready"
    "$bin" -batchmode -nographics -logFile "$evidence/player.log" \
        -rpgE3Probe loss-player "$evidence" "$port" 2 --e3-metrics &
    peer_pid=$!
    for ((attempt=0; attempt<160; attempt++)); do
        if [ -f "$evidence/loss-player.ready" ]; then break; fi
        sleep 0.25
    done
    test -f "$evidence/loss-player.ready"
    kill -KILL "$host_pid"
    local code=0
    wait "$host_pid" || code=$?
    test "$code" -eq 137
    wait "$peer_pid"
    test -f "$evidence/loss-player.pass"
    rg '^PASS E3-A|^E3 métricas' "$evidence/player.log"
)

case "$operation" in
    all|build)
        project=${2:-$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-e3.XXXXXX")}
        printf 'Bancada E3-A em %s\n' "$project"
        build "$project" "${3:-HEAD}"
        ;;
    run) project=${2:?informe o caminho da bancada compilada} ;;
    *) printf 'Uso: %s [all|build|run] [pasta] [SHA]\n' "$0" >&2; exit 2 ;;
esac
if [ "$operation" != build ]; then
    bin=$(player_binary "$project")
    results=$(mktemp -d "$project/evidence.XXXXXX")
    printf 'Evidências E3-A em %s\n' "$results"
    mkdir -p "$results/relay-offline"
    "$bin" -batchmode -nographics -logFile "$results/relay-offline/relay.log" \
        -rpgE3Probe relay-offline "$results/relay-offline" 0 0 --e2-pseudo
    test -f "$results/relay-offline/relay-offline.pass"
    rg '^PASS E3-A' "$results/relay-offline/relay.log"
    mkdir -p "$results/contracts-offline"
    "$bin" -batchmode -nographics -logFile "$results/contracts-offline/contracts.log" \
        -rpgE3Probe contracts-offline "$results/contracts-offline" 0 0
    test -f "$results/contracts-offline/contracts-offline.pass"
    rg '^PASS E3-A' "$results/contracts-offline/contracts.log"
    first_port=${RPGZIN_E3_PORT:-17783}
    run_case "$bin" "$results/limit-3" "$first_port" 3
    run_case "$bin" "$results/limit-2" "$((first_port + 1))" 2
    run_host_loss "$bin" "$results/host-loss" "$((first_port + 2))"
fi

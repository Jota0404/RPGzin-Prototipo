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
    if [ "$operation" = vs-01 ] || [ "$operation" = vs ]; then
        # Snapshot tracked project inputs so a local review needs no commit or publication.
        test "$revision" = "$(git -C "$root" rev-parse HEAD)"
        git -C "$root" ls-files -z -- Assets Packages ProjectSettings |
            tar -C "$root" -cf - --null -T - | tar -xf - -C "$project"
        git -C "$root" diff --binary HEAD -- Assets Packages ProjectSettings Tests/Network |
            shasum -a 256 | awk '{print $1}' > "$project/worktree.sha256"
    else
        git -C "$root" archive "$revision" Assets Packages ProjectSettings | tar -xf - -C "$project"
    fi
    if [ -n "${RPGZIN_PACKAGE_CACHE:-}" ] && [ ! -d "$project/Library/PackageCache" ]; then
        mkdir -p "$project/Library"
        cp -cR "$RPGZIN_PACKAGE_CACHE" "$project/Library/PackageCache"
    fi
    if [[ "$operation" == vs* ]]; then
        cp "$root/Tests/Network/E3Probe.cs" "$project/Assets/E3Probe.cs"
        shasum -a 256 "$project/Assets/E3Probe.cs" | awk '{print $1}' > "$project/probe.sha256"
    else
        git -C "$root" show "$revision:Tests/Network/E3Probe.cs" > "$project/Assets/E3Probe.cs"
    fi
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

run_saved_sheet() (
    local bin=$1 evidence=$2 port=$3 host_pid
    printf 'VS-02 · resultados locais em %s\n' "$evidence"
    launch() (
        local role=$1
        exec "$bin" -batchmode -nographics -logFile "$evidence/$role.log" \
            -rpgE3Probe "$role" "$evidence" "$port" 2
    )
    launch vs-02-save
    test -f "$evidence/vs-02-save.pass"
    launch vs-02-host &
    host_pid=$!
    trap 'kill "$host_pid" 2>/dev/null || true' EXIT
    for ((attempt=0; attempt<160; attempt++)); do
        if [ -f "$evidence/vs-02-host.ready" ]; then break; fi
        kill -0 "$host_pid" 2>/dev/null || break
        sleep 0.25
    done
    test -f "$evidence/vs-02-host.ready"
    launch vs-02-join
    wait "$host_pid"
    test -f "$evidence/vs-02-host.pass"
    test -f "$evidence/vs-02-join.pass"
    for role in vs-02-save vs-02-join vs-02-host; do
        rg '^PASS VS-02' "$evidence/$role.log"
    done
)

run_encounter() (
    set -e
    local bin=$1 evidence=$2 port=$3 limit=$4 role
    mkdir -p "$evidence"
    local pids=()
    trap 'for pid in "${pids[@]}"; do kill "$pid" 2>/dev/null || true; done' EXIT

    launch() {
        local role=$1
        "$bin" -batchmode -nographics -logFile "$evidence/$role.log" \
            -rpgE3Probe "$role" "$evidence" "$port" "$limit" &
        pids+=("$!")
    }
    await_file() {
        local marker=$1
        for ((attempt=0; attempt<160; attempt++)); do
            if [ -f "$evidence/$marker" ]; then return; fi
            if compgen -G "$evidence/*.fail" > /dev/null; then break; fi
            sleep 0.25
        done
        printf 'Marcador ausente: %s/%s\n' "$evidence" "$marker" >&2
        return 1
    }

    local roles=(vs-01-host vs-01-warrior)
    launch vs-01-host
    await_file vs-01-host.ready
    launch vs-01-warrior
    await_file vs-01-warrior.admitted
    if [ "$limit" -eq 4 ]; then
        roles+=(vs-01-mage)
        launch vs-01-mage
        # Serialize admissions so the mage receives the first free synthetic slot.
        await_file vs-01-mage.ready
    fi
    roles+=(vs-01-shaman)
    launch vs-01-shaman
    for pid in "${pids[@]}"; do wait "$pid"; done
    trap - EXIT
    launch vs-01-reopen
    wait "${pids[${#pids[@]}-1]}"
    roles+=(vs-01-reopen)
    for role in "${roles[@]}"; do
        test -f "$evidence/$role.pass"
        rg '^PASS VS-01' "$evidence/$role.log"
    done
)

run_durable() (
    set -e
    local bin=$1 evidence=$2 port=$3
    export RPGZIN_VS_DURABLE=$4
    mkdir -p "$evidence"
    local pids=() pid
    trap 'for pid in "${pids[@]}"; do kill "$pid" 2>/dev/null || true; done' EXIT

    launch() {
        local role=$1 limit=$2
        "$bin" -batchmode -nographics -logFile "$evidence/$role.log" \
            -rpgE3Probe "$role" "$evidence" "$port" "$limit" > "$evidence/$role.console" 2>&1 &
        pid=$!
        pids+=("$pid")
    }
    await_file() {
        local marker=$1
        for ((attempt=0; attempt<240; attempt++)); do
            if [ -f "$evidence/$marker" ]; then return; fi
            if compgen -G "$evidence/*.fail" >/dev/null; then break; fi
            sleep 0.25
        done
        printf 'Marcador ausente: %s/%s\n' "$evidence" "$marker" >&2
        return 1
    }
    expect_exit() {
        local process=$1 expected=$2 code=0
        wait "$process" || code=$?
        test "$code" -eq "$expected"
    }

    local first_host warrior shaman new_host
    launch vs-01-host 3
    first_host=$pid
    await_file vs-01-host.ready
    launch vs-01-warrior 3
    warrior=$pid
    await_file vs-01-warrior.admitted
    launch vs-01-shaman 3
    shaman=$pid
    await_file reward.host-interrupted
    test -f "$evidence/reward.interrupted"
    kill -KILL "$warrior" "$first_host"
    expect_exit "$warrior" 137
    expect_exit "$first_host" 137
    expect_exit "$shaman" 0

    port=$((port + 1))
    launch vs-01-rehost 4
    new_host=$pid
    await_file vs-01-rehost.ready
    mkdir "$evidence/vs-01-impostor-profile"
    cp "$evidence/vs-01-warrior-profile/profile.xml" "$evidence/vs-01-impostor-profile/profile.xml"
    launch vs-01-impostor 4
    expect_exit "$pid" 0
    if [ "$RPGZIN_VS_DURABLE" = before ]; then
        launch vs-01-quit 4
        expect_exit "$pid" 0
        test -f "$evidence/reward.quit"
    fi
    launch vs-01-reclaim 4
    expect_exit "$pid" 0
    expect_exit "$new_host" 0
    test -f "$evidence/reward.reclaimed"
    rg --no-filename '^PASS VS-01' "$evidence" -g '*.log'
)

case "$operation" in
    all|build|vs|vs-01|vs-02)
        project=${2:-$(mktemp -d "${TMPDIR:-/tmp}/rpgzin-e3.XXXXXX")}
        printf 'Bancada de sessão em %s\n' "$project"
        build "$project" "${3:-HEAD}"
        ;;
    run|vs-01-run|vs-02-run|durable-run) project=${2:?informe o caminho da bancada compilada} ;;
    *) printf 'Uso: %s [all|build|run|vs|vs-01|vs-02|vs-01-run|vs-02-run|durable-run] [pasta] [SHA]\n' "$0" >&2; exit 2 ;;
esac
case "$operation" in
    vs|vs-02|vs-02-run)
        run_saved_sheet "$(player_binary "$project")" "$(mktemp -d "$project/vs-02.XXXXXX")" "${RPGZIN_E3_PORT:-17783}"
        ;;
esac
case "$operation" in
    vs|vs-01|vs-01-run)
        bin=$(player_binary "$project")
        results=$(mktemp -d "$project/vs-01.XXXXXX")
        first_port=${RPGZIN_E3_PORT:-17783}
        printf 'VS-01 · resultados locais em %s\n' "$results"
        printf 'VS-01 · Mestre × Jogadores\n'
        set +e
        run_encounter "$bin" "$results/mestre" "$first_port" 4
        master_status=$?
        printf 'VS-01 · Máquina × Jogadores\n'
        run_encounter "$bin" "$results/maquina" "$((first_port + 1))" 3
        machine_status=$?
        set -e
        test "$master_status" -eq 0 && test "$machine_status" -eq 0 || exit 1
        ;;
esac
if [ "$operation" = durable-run ]; then
    bin=$(player_binary "$project")
    results=$(mktemp -d "$project/durable.XXXXXX")
    first_port=${RPGZIN_E3_PORT:-17783}
    printf 'VS · provas duráveis em %s\n' "$results"
    run_durable "$bin" "$results/before" "$first_port" before
    run_durable "$bin" "$results/after" "$((first_port + 2))" after
fi
if [ "$operation" = all ] || [ "$operation" = run ]; then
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

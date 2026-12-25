#!/usr/bin/env bash
set -euo pipefail

package=com.steelsfab.graphicsprobe
activity="$package/.GraphicsProbeActivity"
tag=SteelsFabGraphics
marker_tag=SteelsFabVerify
run_id="$(date +%s)-$$-$RANDOM-$RANDOM"
marker=
app_pid=
apk=${1:?Pass the path to the signed graphics probe APK}

adb_call() {
  timeout --foreground --kill-after=2 30 adb "$@"
}

logs() {
  local raw
  raw=$(adb_call logcat -d -b main -b crash -v threadtime -s "$marker_tag:I" "$tag:I" 'AndroidRuntime:E' '*:S') || return
  awk -v marker="$marker" -v marker_tag="$marker_tag" -v tag="$tag" -v pid="$app_pid" -v package="$package" '
      { source = $6; sub(/:$/, "", source) }
      source == marker_tag && $NF == marker { found = 1; next }
      !found { next }
      source == tag && (pid == "" || $3 == pid) { print }
      source == "AndroidRuntime" && (pid == "" || $3 == pid) {
        prefix = "Process: " package ", PID: "
        if (index($0, prefix)) print "probe crashed: " substr($0, index($0, prefix))
      }
      END { if (!found) exit 2 }
    ' <<< "$raw"
}

checked_logs() {
  local output
  output=$(logs) || {
    local status=$?
    echo "Could not read probe logs after marker $marker" >&2
    return "$status"
  }
  if [[ $output == *"probe crashed: Process:"* ]]; then
    printf '%s\n' "$output" >&2
    return 1
  fi
  printf '%s\n' "$output"
}

start_phase() {
  local phase=$1
  app_pid=
  marker="$run_id-$phase"
  adb_call shell log -p i -t "$marker_tag" "$marker"
  adb_call shell am start -W -n "$activity"
  app_pid=$(adb_call shell pidof -s "$package" | tr -d '\r') || {
    local status=$?
    checked_logs >&2 || :
    echo "The Android graphics probe has no live process in phase $phase" >&2
    return "$status"
  }
  if [[ ! $app_pid =~ ^[1-9][0-9]*$ ]]; then
    echo "Invalid graphics probe PID in phase $phase" >&2
    return 1
  fi
}

wait_for() {
  local pattern=$1
  local output
  for ((attempt = 0; attempt < 60; attempt++)); do
    output=$(checked_logs) || return
    if [[ $output =~ $pattern ]]; then
      return
    fi
    sleep 1
  done
  echo "Timed out waiting for $pattern" >&2
  return 1
}

wait_for_frame() {
  local previous=$1 scale=$2 camera=$3
  local output pattern="verified egl activation=([0-9]+) pixels=[0-9]+x[0-9]+ scale=$scale camera=$camera"
  for ((attempt = 0; attempt < 60; attempt++)); do
    output=$(checked_logs) || return
    while IFS= read -r line; do
      if [[ $line =~ $pattern ]] && (( BASH_REMATCH[1] > previous )); then
        activation=${BASH_REMATCH[1]}
        wait_for "verified cpu activation=$activation pixels=[0-9]+x[0-9]+ scale=$scale camera=$camera"
        return
      fi
    done <<< "$output"
    sleep 1
  done
  echo "EGL did not draw a $camera frame at scale $scale after activation $previous" >&2
  return 1
}

timeout 30 adb wait-for-device
density=$(adb_call shell wm density | tr -d '\r')
density_pattern=$'^Physical density: ([1-9][0-9]*)(\nOverride density: ([1-9][0-9]*))?$'
if [[ ! $density =~ $density_pattern ]]; then
  echo "Could not read the original density: $density" >&2
  exit 1
fi
original_override=${BASH_REMATCH[3]}
rotation=$(adb_call shell wm user-rotation | tr -d '\r')
if [[ $rotation =~ ^lock\ ([0-3])$ ]]; then
  original_mode=lock
  original_direction=${BASH_REMATCH[1]}
elif [[ $rotation == free ]]; then
  original_mode=free
  original_direction=$(adb_call shell settings get system user_rotation | tr -d '\r')
  if [[ ! $original_direction =~ ^[0-3]$ ]]; then
    echo "Could not read the original free-rotation direction: $original_direction" >&2
    exit 1
  fi
else
  echo "Could not read the original rotation lock: $rotation" >&2
  exit 1
fi

cleanup_step() {
  local description=$1 code
  shift
  if "$@"; then
    return
  else
    code=$?
  fi
  printf 'Cleanup failed to %s (exit %s)\n' "$description" "$code" >&2
  if (( final_status == 0 )); then
    final_status=$code
  fi
}

cleanup() {
  final_status=$?
  trap - EXIT
  trap '' INT TERM
  if [[ -n $marker ]]; then
    cleanup_step 'read probe logs' logs
  fi
  cleanup_step 'stop the probe' adb_call shell am force-stop "$package"
  cleanup_step 'wake the screen' adb_call shell input keyevent KEYCODE_WAKEUP
  if [[ -n $original_override ]]; then
    cleanup_step 'restore the density override' adb_call shell wm density "$original_override"
  else
    cleanup_step 'remove the temporary density override' adb_call shell wm density reset
  fi
  cleanup_step 'restore the rotation direction' adb_call shell wm user-rotation lock "$original_direction"
  if [[ $original_mode == free ]]; then
    cleanup_step 'restore free rotation' adb_call shell wm user-rotation free
  fi
  exit "$final_status"
}

timeout --foreground --kill-after=2 90 adb install --no-incremental -r "$apk"
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

adb_call shell am force-stop "$package"
adb_call shell input keyevent KEYCODE_WAKEUP
adb_call shell wm dismiss-keyguard
adb_call shell wm density 320
adb_call shell wm user-rotation lock 0
start_phase initial
initial_pid=$app_pid
wait_for_frame 0 2 perspective

adb_call shell input keyevent KEYCODE_HOME
wait_for "pause activation=$activation($|[[:space:]])"
adb_call shell am start -W -n "$activity"
wait_for_frame "$activation" 2 perspective

adb_call shell input keyevent KEYCODE_SLEEP
wait_for "pause activation=$activation($|[[:space:]])"
adb_call shell input keyevent KEYCODE_WAKEUP
adb_call shell wm dismiss-keyguard
adb_call shell am start -W -n "$activity"
wait_for_frame "$activation" 2 perspective

before_rotation=$activation
adb_call shell wm user-rotation lock 1
wait_for "cleanup egl activation=$before_rotation($|[[:space:]])"
wait_for_frame "$before_rotation" 2 orthographic

adb_call shell wm density 240
wait_for_frame "$activation" '1\.5' orthographic

# Interrupt a cold launch, then verify the next process using its own log boundary.
checked_logs
adb_call shell am force-stop "$package"
adb_call shell am start -n "$activity"
adb_call shell am force-stop "$package"
start_phase restart
if [[ $initial_pid == "$app_pid" ]]; then
  echo "The Android graphics probe did not restart in a new process" >&2
  exit 1
fi
wait_for_frame 0 '1\.5' orthographic

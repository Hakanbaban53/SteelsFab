#!/usr/bin/env bash
# Start the Android app on the connected device, open a NEST file, and run the 3D graphics probe.
set -euo pipefail
app=${1:?Pass the signed app APK}
probe=${2:?Pass the signed graphics probe APK}
results=${3:?Pass a directory for screenshots and logs}
package=com.steelsfab.app
mkdir -p "$results"
trap 'adb logcat -d > "$results/logcat.txt" || :' EXIT

check_alive() {
  sleep "$2"
  adb exec-out screencap -p > "$results/$1.png"
  adb shell pidof "$package" || { echo "The app stopped after: $1" >&2; adb logcat -d -b crash >&2; exit 1; }
}

adb install -r "$app"
adb logcat -c
adb shell am start -W -n "$package/.MainActivity"
check_alive started 20
adb push Tests/Fixtures/Cad/contours.NEST /data/local/tmp/contours.NEST
adb shell chmod 644 /data/local/tmp/contours.NEST
adb shell am start -W -n "$package/.MainActivity" -a android.intent.action.VIEW \
  -t application/octet-stream -d file:///data/local/tmp/contours.NEST
check_alive opened-nest 15
adb shell am force-stop "$package"

adb install -r "$probe"
bash Tests/AndroidGraphics/verify.sh "$probe"

#!/bin/zsh -f
# Opens only the local preview. The preference is a launch argument for this
# process. No defaults file, system sleep policy or Arcade binary is changed.
set -eu
here=${0:A:h}
app="$here/Ayers Arcade.app"
if [[ ! -d "$app" ]]; then
    app="$here/../../Builds/PizzaPier-Expansion/Ayers Arcade.app"
fi
info="$app/Contents/Info.plist"
if [[ ! -f "$info" ]] || [[ "$(/usr/bin/plutil -extract CFBundleIdentifier raw "$info")" != com.dotyfamily.arcade.pizzapierpreview ]]; then
    print -u2 "This shortcut needs the isolated Pizza Pier preview next to it."
    exit 1
fi

if (( $# == 0 )); then
    exec /usr/bin/open "$app" --args -NSAppSleepDisabled YES
fi

if (( $# != 1 )) || [[ "$1" != --check ]]; then
    print -u2 "Open this shortcut directly or use --check for a disposable module test."
    exit 2
fi
# Keep the test path restricted to a verified development player in this checkout.
root=${app:A:h:h:h}
cd "$root"
python3 Scripts/player_check.py "$app/Contents/Resources/Data" --development
token=$(/usr/bin/uuidgen)
output="$root/Artifacts/pier-shortcut-$token"
mkdir "$output"
print "$output"
/usr/bin/open -n -W "$app" --args -NSAppSleepDisabled YES \
    -screen-fullscreen 0 -screen-width 1440 -screen-height 810 \
    -logFile "$root/Logs/pier-shortcut-$token.log" \
    -dotyTest module -dotyOutput "$output" -dotyUpdateId "$token" -dotyGame pizza-pier
grep -F 'MODULE pizza-pier / 1.2.0' "$output/trial.txt"
grep -F 'PASS Module entry' "$output/trial.txt"
grep -F 'RESULT PASS errors 0' "$output/trial.txt"

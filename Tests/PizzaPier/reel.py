#!/usr/bin/env python3
"""Edit a short local reel from the opt-in in-game trial clips and Pizza Pier's score."""
import argparse
from array import array
from bisect import bisect_right
from pathlib import Path
import math
import re
import subprocess
import tempfile
import wave

ROOT = Path(__file__).resolve().parents[2]
SOUNDS = ROOT / "Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/Audio"
RATE = 24000
FPS = 30
CUES = dict(Take="collect", Serve="serve", Combo="combo", Pass="collect", Boost="boost",
            Buy="build", Dash="dash", Win="win", Pour="bake", Miss="miss")


def read_samples(name):
    with wave.open(str(SOUNDS / (name + ".wav")), "rb") as f:
        assert (f.getnchannels(), f.getsampwidth(), f.getframerate()) == (1, 2, RATE)
        return array("h", f.readframes(f.getnframes()))


def purchase_shot(folder, key, duration, index=0):
    # Give each model one beat on the stand before the actual purchase.
    # The real-time controller run can vary by a few frames on different Macs.
    rows = (folder / "clips" / key / "times.txt").read_text().splitlines()
    buys = [float(row.split()[0]) for row in rows if row.endswith(" Buy")]
    if not buys:
        raise ValueError(f"Missing purchase in {key}")
    return folder, key, max(0.0, buys[index] - 60 / 100), duration


def segment(folder, key, start, duration):
    base = folder / "clips" / key
    frames, cues = [], []
    end = 0.0
    for row in (base / "times.txt").read_text().splitlines():
        at, value = row.split()
        t = float(at)
        if re.fullmatch(r"[0-9]{5}\.jpg", value):
            frames.append((t, base / value))
        elif value in CUES and start <= t < start + duration:
            cues.append((t - start, CUES[value]))
        elif value == "end":
            end = t
    # Disconnection or a pause can end a capture early. Cut on the last
    # complete beat of Quayside instead of holding a still frame.
    beat = 60 / 100
    duration = min(duration, beat * math.floor((end-start+.02) / beat))
    if duration < beat * 2 or len(frames) < 20:
        raise ValueError(f"Short clip {key} at {end:.2f} s")
    times = [at for at, _ in frames]
    if any(a > b for a, b in zip(times, times[1:])):
        raise ValueError(f"Invalid capture clock in {key}")
    cues = [(t, cue) for t, cue in cues if t < duration]
    gap = max(b - a for a, b in zip(times, times[1:]) if a <= start + duration and b >= start)
    print(key, len(frames), "frames with", len(cues), "cues for", round(duration, 2),
          "seconds, largest gap", round(gap * 1000), "ms")
    return [frames[max(0, bisect_right(times, start + i/FPS) - 1)][1]
            for i in range(round(duration * FPS))], cues


def mix(count, timeline, destination):
    bed = read_samples("Quayside")
    assert count < len(bed)
    track = [x*.85 for x in bed[:count]]
    clips = {name: read_samples(name) for name in set(CUES.values())}
    for t, cue in timeline:
        offset = int(RATE*t)
        for i, x in enumerate(clips[cue][:max(0, count-offset)]):
            track[offset + i] += .83*x
    gain = min(1, 30500/max(1, max(abs(x) for x in track)))
    master = array("h", (int(x * gain * min(1, (count-i)/(.78*RATE), i/(.04*RATE)))
                         for i, x in enumerate(track)))
    with wave.open(str(destination), "wb") as wf:
        wf.setparams((1, 2, RATE, 0, "NONE", "Uncompressed"))
        wf.writeframes(master.tobytes())


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("boardwalk", type=Path, help="Passed boardwalk --clips artifact directory")
    p.add_argument("second", type=Path, help="Passed coop --clips or expansion --clips directory")
    p.add_argument("output", type=Path)
    mode = p.add_mutually_exclusive_group()
    mode.add_argument("--growth", action="store_true", help="Show purchases and expansion")
    mode.add_argument("--service", action="store_true", help="Show deliveries and power-ups without menus")
    args = p.parse_args()
    partner = "expansion" if args.growth or args.service else "coop"
    for folder, test in [(args.boardwalk, "boardwalk"), (args.second, partner)]:
        log = (folder / "trial.txt").read_text()
        if not log.rstrip().endswith("RESULT PASS errors 0") or f"PASS Pizza Pier {test}" not in log:
            raise ValueError("A passed game walkthrough is required.")
    if args.service:
        sequence = [
            (args.boardwalk, "opening", 3.10, 3.6),
            (args.boardwalk, "flight", .8, 3.0),
            (args.second, "deliver", 6.59, 4.2),
            (args.boardwalk, "complete", .03, 3.6),
            (args.boardwalk, "night", 1.45, 4.8),
        ]
    elif args.growth:
        # The timestamps are offsets into recorded gameplay. Cut on the 100 BPM score.
        sequence = [
            (args.boardwalk, "opening", 0, 2.4),
            purchase_shot(args.second, "west", 5.4),
            purchase_shot(args.second, "grow", 3.6, -1),
            (args.second, "deliver", 3.7, 3.0),
            purchase_shot(args.boardwalk, "SurfDining", 1.8),
            purchase_shot(args.boardwalk, "SurfTeam", 4.2),
            purchase_shot(args.boardwalk, "ten-pies", 1.8),
            purchase_shot(args.boardwalk, "top-speed", 1.8),
            (args.boardwalk, "night", .12, 4.8),
        ]
    else:
        sequence = [
            (args.boardwalk, "opening", 0, 7.2),
            (args.second, "tandem", 0, 1.2),
            (args.second, "partners", 0, 3.6),
            (args.boardwalk, "kitchen", .45, 4.8),
            (args.boardwalk, "flight", .5, 7.2),
            (args.boardwalk, "carnival", .3, 7.2),
            (args.boardwalk, "night", 0, 4.8),
        ]
    frames, events = [], []
    for shot in sequence:
        images, cues = segment(*shot)
        if shot[1] == "opening" and partner == "coop":
            # Hold the first real plan screen for one bar so the purchase can be read.
            # Shift effects past the held frame by exactly the same amount.
            purchase = next((t for t, fx in cues if fx == "build"), None)
            if purchase is not None and purchase > .15:
                at = round((purchase - .12) * FPS)
                hold = round(2.4 * FPS)
                images[at:at] = [images[at]] * hold
                cues = [(t + (hold/FPS if t >= at/FPS else 0), fx) for t, fx in cues]
        events.extend((t + len(frames)/FPS, fx) for t, fx in cues)
        frames.extend(images)
    if args.output.exists():
        raise FileExistsError(args.output)
    args.output.parent.mkdir(exist_ok=True, parents=True)
    with tempfile.TemporaryDirectory() as tmp:
        audio = Path(tmp) / "score.wav"
        mix(len(frames)*RATE//FPS, events, audio)
        video = ("scale=1280:720:flags=lanczos:in_range=pc:out_range=tv:"
                 "in_color_matrix=bt601:out_color_matrix=bt709,format=yuv420p,"
                 "setparams=range=tv:color_primaries=bt709:color_trc=bt709:colorspace=bt709,"
                 f"fade=t=out:st={len(frames)/FPS-.55:.3f}:d=0.55")
        cmd = ["ffmpeg", "-hide_banner", "-loglevel", "error", "-n", "-f", "image2pipe",
               "-framerate", str(FPS), "-vcodec", "mjpeg", "-i", "-", "-i", str(audio),
               "-c:v", "libx264", "-vf", video, "-pix_fmt", "yuv420p",
               "-color_range", "tv", "-colorspace", "bt709", "-color_primaries", "bt709", "-color_trc", "bt709",
               "-preset", "medium", "-crf", "18", "-c:a", "aac", "-b:a", "128k",
               "-movflags", "+faststart", "-metadata", "title=Pizza Pier | Ayers Arcade", str(args.output)]
        with subprocess.Popen(cmd, stdin=subprocess.PIPE) as export:
            for path in frames:
                export.stdin.write(path.read_bytes())
            export.stdin.close()
            if export.wait():
                raise SystemExit("Video encoder failed.")
    print("Saved", len(frames)/FPS, "seconds at", args.output)


if __name__ == "__main__":
    main()

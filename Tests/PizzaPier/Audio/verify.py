#!/usr/bin/env python3
"""Verify the packaged source recordings. Optionally compare with a fresh render."""
import argparse
import array
import math
from pathlib import Path
import sys
import tempfile
import wave

import compose

CUES = {"bake", "serve", "combo", "build", "boost", "win", "dash", "collect", "miss"}


def check(test, message):
    if not test:
        raise ValueError(message)


def power(data):
    return math.sqrt(sum(x * x for x in data) / len(data)) / 32768


def verify(folder):
    check({p.stem for p in folder.glob("*.wav")} == CUES | {"Quayside"}, "Unexpected clip set")
    for name in sorted(CUES | {"Quayside"}):
        with wave.open(str(folder / (name + ".wav"))) as clip:
            check((clip.getframerate(), clip.getnchannels(), clip.getsampwidth()) == (24000, 1, 2), name)
            data = array.array("h", clip.readframes(clip.getnframes()))
            if sys.byteorder == "big":
                data.byteswap()
            check(len(data) == clip.getnframes(), name + " was truncated")
        peak = max(map(abs, data)) / 32768
        level = power(data)
        check(.04 < level < .13 and peak < .63, name + " mix outside headroom")
        check(abs(sum(data) / len(data)) < 33, name + " DC offset")
        if name == "Quayside":
            bar = 4 * 14400
            check(len(data) == 32 * bar, "Score duration")
            check(abs(data[0] - data[-1]) <= 16, "Abrupt loop seam")
            bars = [power(data[i:i + bar]) for i in range(0, len(data), bar)]
            check(max(bars) < 1.55 * min(bars), "Uneven bar levels")
        else:
            check(.1 < len(data) / 24000 < 2 and data[0] == data[-1] == 0, name + " cue trim")
        print(f"{name:<10} {len(data) / 24000:5.2f}s  RMS {level:.4f}  peak {peak:.4f}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rerender", action="store_true", help="Also reproduce every WAV in a disposable folder")
    args = parser.parse_args()
    original = compose.DEST
    verify(original)
    if args.rerender:
        with tempfile.TemporaryDirectory(dir=Path(__file__).resolve().parent) as scratch:
            compose.DEST = Path(scratch)
            compose.score()
            compose.cues()
            for path in original.glob("*.wav"):
                check(path.read_bytes() == (compose.DEST / path.name).read_bytes(), path.name + " render differs")
        print("PASS reproducible render")
    print("PASS 32 bars, loop seam, nine one-shots, level and trim checks")

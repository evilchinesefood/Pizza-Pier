#!/usr/bin/env python3
"""Render Quayside and the nine Pizza Pier cues from the original score below."""
import array
import functools
import math
from pathlib import Path
import random
import sys
import wave

RATE = 24000
BEAT = 14400                       # 100 bpm, exactly 14,400 samples per beat
ROOT = Path(__file__).resolve().parents[3]
DEST = ROOT / "Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/Audio"
TAU = math.tau

# Bass, alternate bass and a close voicing for the four nylon strings.
CHORDS = {
    "C6":   (36, 43, (55, 60, 64, 69)),
    "Em7":  (40, 47, (55, 59, 62, 64)),
    "Fmaj": (41, 48, (57, 60, 64, 67)),
    "G7":   (43, 38, (55, 59, 62, 65)),
    "A7":   (33, 40, (55, 61, 64, 69)),
    "Dm7":  (38, 45, (57, 60, 62, 65)),
    "Am7":  (33, 40, (55, 57, 60, 64)),
    "D7":   (38, 45, (57, 60, 62, 66)),
    "E7":   (40, 47, (56, 59, 62, 64)),
    "Fm6":  (41, 48, (56, 60, 62, 65)),
    "C/E":  (40, 43, (55, 60, 64, 67)),
    "G13":  (43, 38, (55, 59, 64, 65)),
}

# Eighth-note lead sheet. '-' ties the last note, '.' rests. Uppercase begins on middle C.
NOTES = dict(zip("bC#DEF+G*ABcd", (59, 60, 61, 62, 64, 65, 66, 67, 68, 69, 71, 72, 74)))
BARS = (
    ("C6",   ".EGA-GE."), ("Em7",  "DEG-B-.G"), ("Fmaj", "AGE-C-EG"), ("G7",   "FD-...DF"),
    ("C6",   "EGc-BAG."), ("A7",   "E.#EG-E."), ("Dm7",  "DFAc-AF."), ("G7",   "bDF-ED.."),
    ("C6",   ".EGA-GEC"), ("Em7",  "D-E-G..E"), ("Fmaj", "FGAc-AGE"), ("Fm6",  "F-*.G-F."),
    ("C/E",  ".EG-BcGE"), ("Am7",  "A-G-E-C."), ("D7",   "D.+A-E-D"), ("G13",  "B-G....."),
    ("Am7",  "c-BAG-E."), ("E7",   "B-*E-D.."), ("Am7",  "C.EA-Bc."), ("C/E",  "G--...EG"),
    ("Fmaj", "A-.EG-A."), ("Em7",  "B-G.D-E."), ("Dm7",  ".CDEFA.F"), ("G7",   "D-b...DF"),
    ("C6",   ".EGA-GE."), ("Em7",  "DEG-B-.G"), ("Fmaj", "AGE-C-EG"), ("G7",   "F-D..GBd"),
    ("C6",   "c-G-E--."), ("A7",   ".#EG-A.E"), ("Dm7",  "F-ED-C.A"), ("G13",  "G.D-b..."),
)


def hz(midi):
    return 440.0 * 2 ** ((midi - 69) / 12)


@functools.lru_cache(maxsize=256)
def voice(kind, midi, length):
    """Each instrument has a different attack and harmonic decay."""
    data = array.array("f")
    sin, exp = math.sin, math.exp
    omega = TAU * hz(midi) / RATE
    attack = .12 if kind == "airchord" else .023 if kind == "reed" else .004
    release = .24 if kind == "airchord" else .052 if kind in ("reed", "bass") else .025
    for i in range(length):
        t, p = i / RATE, omega * i
        window = min(t / attack, 1) * min((length - i - 1) / (RATE * release), 1)
        if kind == "bass":
            y = (.89 * sin(p) + .54 * sin(2 * p) + .23 * sin(3 * p)) * exp(-3.55 * t)
        elif kind == "airchord":
            y = (.52 * sin(p) + .48 * sin(.997 * p) + .08 * sin(2.006 * p)) * exp(-.57 * t)
        elif kind == "nylon":
            # A little pitch bend and a very short bright pick transient.
            p += .19 * (1 - exp(-45 * t))
            y = exp(-6.2 * t) * (sin(p) + .35 * sin(2 * p) + exp(-12 * t) *
                               (.25 * sin(3 * p) + .18 * sin(5 * p) + .06 * sin(7 * p)))
        elif kind == "reed":
            p += .058 * sin(TAU * 4.8 * t)
            y = (.47 * sin(p) + .39 * sin(1.003 * p) + .21 * sin(2 * p)
                 + .13 * sin(3 * p) + .05 * sin(4 * p)) * (.78 + .22 * exp(-5 * t))
        elif kind == "bar":
            y = (sin(p) + .12 * sin(2.004 * p)) * exp(-4.7 * t) + .23 * sin(3.98 * p) * exp(-27 * t)
        elif kind == "bell":
            y = (sin(p) + .27 * sin(2.007 * p) + .13 * sin(3.01 * p) * exp(-8 * t)) * exp(-8 * t)
        elif kind == "bubble":
            y = sin(p * (.65 + .53 * (1 - exp(-28 * t)))) * exp(-18 * t)
        else:
            raise ValueError(kind)
        data.append(y * window)
    return data


@functools.lru_cache(maxsize=32)
def percussion(kind, variant):
    rng = random.Random(2007 + variant)
    data = array.array("f")
    length = round(RATE * dict(kick=.20, brush=.105, rim=.084, air=.22)[kind])
    last = low = 0.0
    sin, exp = math.sin, math.exp
    for i in range(length):
        t = i / RATE
        noise = rng.uniform(-1, 1)
        blend = .08 + .22 * i / length if kind == "air" else .46
        last, low = low, (1 - blend) * low + blend * noise
        if kind == "kick":
            y = sin(TAU * (56 * t + 1.4 * (1 - exp(-55 * t)))) * exp(-19 * t)
        elif kind == "brush":
            y = (low - last) * exp(-33 * t)
        elif kind == "rim":
            y = (.4 * low + .5 * sin(TAU * (610 + 12 * variant) * t)
                 + .28 * sin(TAU * 1280 * t)) * exp(-56 * t)
        else:
            y = low * math.sin(math.pi * i / length) ** 2
        data.append(y * min(1, t / .002, (length - i - 1) / (RATE * .02)))
    return data


class Mix:
    def __init__(self, size, loop=False):
        self.samples = array.array("f", [0]) * size
        self.loop = loop

    def put(self, start, audio, volume):
        target = self.samples
        if not self.loop:
            assert start >= 0 and start + len(audio) <= len(target)
        for i, sample in enumerate(audio):
            target[(start + i) % len(target)] += volume * sample

    def note(self, at, instrument, pitch, seconds, volume):
        self.put(at, voice(instrument, pitch, round(seconds * RATE)), volume)

    def save(self, title, rms):
        track = self.samples
        if self.loop:
            # Circular early reflections include the last bar's tail on the downbeat.
            dry = track[:]
            for delay, gain in ((.047, .091), (.081, .065), (.149, .045)):
                lag = round(delay * RATE)
                for i in range(len(track)):
                    track[i] += gain * dry[i - lag]
            # Gentle saturation tames occasional simultaneous bass and mallet attacks.
            for i, sample in enumerate(track):
                track[i] = 1.85 * math.tanh(sample / 1.85)
        level = math.sqrt(sum(s * s for s in track) / len(track))
        gain = min(rms / level, .62 / max(map(abs, track)))
        pcm = array.array("h", (round(s * gain * 32767) for s in track))
        if sys.byteorder == "big":
            pcm.byteswap()
        with wave.open(str(DEST / (title + ".wav")), "wb") as out:
            out.setparams((1, 2, RATE, 0, "NONE", ""))
            out.writeframes(pcm.tobytes())
        print(title, round(len(track) / RATE, 2), "seconds")


def score():
    rng = random.Random(42)
    mix = Mix(len(BARS) * 4 * BEAT, loop=True)
    for bar, (chord, line) in enumerate(BARS):
        assert len(line) == 8
        root, fifth, strings = CHORDS[chord]
        bridge = 16 <= bar < 24
        quiet = bar % 8 == 7
        start = bar * 4 * BEAT

        def grid(step):
            return start + round((step * .5 + (step % 2) * .044) * BEAT)

        # Lay the second bass note a little ahead of the beat in every other bar.
        mix.note(start, "bass", root, .57, 1.0)
        for tone in strings:
            mix.note(start, "airchord", tone, 2.38, .082 if quiet else .060)
        mix.note(grid(4 if quiet or bar % 2 == 0 else 3), "bass", fifth, .47, .76)
        if bar % 4 == 2:
            mix.note(grid(7), "bass", root + 12, .21, .47)
        if quiet:
            strums = (1, 3)
            for i, string in enumerate(strings[:3]):
                mix.note(grid(6) + i * 2637, "nylon", string, .38, .225)
        elif bridge:
            strums = (0, 3, 6)
        else:
            strums = ((1, 3, 6), (1, 4, 7), (0, 3, 5), (1, 4, 6))[bar % 4]
        for k, beat in enumerate(strums):
            for j, pitch in enumerate(strings[::1 if k % 2 == 0 else -1]):
                at = grid(beat) + j * 177 + rng.randint(-96, 96)
                mix.note(at, "nylon", pitch, .23 if k % 2 else .38, rng.uniform(.21, .28))

        # Palm-muted percussion steps out for the ends of phrases.
        mix.put(start, percussion("kick", 0), .47)
        if not quiet:
            mix.put(grid(4), percussion("kick", 0), .31)
        for i in range(4 if quiet else 8):
            at = max(0, grid(i) + rng.randint(-90, 90))
            mix.put(at, percussion("brush", rng.randrange(6)), (.13 if i % 2 else .066) * (.60 if bridge else 1))
            if i in (2, 6) and not bridge:
                mix.put(at, percussion("rim", bar % 3), .20 if i == 2 else .14)

        # The mallet and reed trade phrases in the bridge and answer together at the pier.
        lead = "reed" if 8 <= bar < 16 or (bridge and bar % 2) else "bar"
        for i, symbol in enumerate(line):
            if symbol in "-.":
                continue
            count = 1
            while i + count < len(line) and line[i + count] == "-":
                count += 1
            at = grid(i) + rng.randint(-80, 80)
            length = (grid(i + count) - grid(i)) / RATE
            pitch = NOTES[symbol]
            if lead == "reed":
                mix.note(at, lead, pitch, length * .87, .39)
            else:
                mix.note(at, lead, pitch, length + .16, .68)
            if bar >= 24 and (i == 0 or count >= 2):
                mix.note(at + 216, "reed", pitch, length * .85, .22)
    mix.save("Quayside", .088)


def cues():
    # Small motifs in C follow the same tonal palette. Times are seconds.
    patterns = {
        "bake":    (.51, .081, [("bubble", 0, 55, .14, .6), ("bell", .08, 79, .40, .55)]),
        "serve":   (.36, .089, [("bar", 0, 76, .19, .85), ("bell", .075, 81, .26, .86)]),
        "combo":   (.48, .093, [("bell", .06 * i, p, .28, .73) for i, p in enumerate((76, 79, 81, 84))]),
        "build":   (.67, .105, [("bar", .09 * i, p, .33, .9) for i, p in enumerate((48, 55, 64, 72))]),
        "boost":   (.64, .103, [("bubble", .05 * i, p, .22, .74) for i, p in enumerate((55, 60, 64, 67, 72))]
                    + [("bell", .26, 79, .37, .56), ("bell", .32, 84, .31, .49)]),
        "win":     (1.75, .117, [("bar", .115 * i, p, .53, .92) for i, p in enumerate((60, 64, 67, 69, 72, 76, 79))]
                    + [("reed", .69, p, .76, .28) for p in (48, 55, 64, 69, 72)]
                    + [("bell", .91, 84, .75, .72)]),
        "dash":    (.23, .051, [("bubble", 0, 52, .22, .32)]),
        "collect": (.21, .080, [("bubble", 0, 72, .20, .85)]),
        "miss":    (.35, .067, [("nylon", 0, 60, .15, .79), ("nylon", .12, 55, .21, .59)]),
    }
    for name, (duration, rms, notes) in patterns.items():
        mix = Mix(round(duration * RATE))
        for instrument, time, pitch, length, level in notes:
            mix.note(round(time * RATE), instrument, pitch, length, level)
        if name == "dash":
            mix.put(0, percussion("air", 1), .34)
        if name == "build":
            for i in range(2):
                mix.put(round(.09 * i * RATE), percussion("rim", i), .67)
        if name == "win":
            mix.put(round(.69 * RATE), percussion("kick", 0), .6)
        mix.save(name, rms)


if __name__ == "__main__":
    DEST.mkdir(parents=True, exist_ok=True)
    score()
    cues()

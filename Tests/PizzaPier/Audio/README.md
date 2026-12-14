# Pizza Pier audio

**Quayside** is an original 32-bar loop in C major written for Pizza Pier. A plucked four-string rhythm, soft bass and brushed percussion support a melody shared by wooden mallets and a small reed ensemble. The score uses 100 beats per minute, with 14,400 samples per beat. The 76.8-second loop wraps its short room reflections across the downbeat.

[compose.py](compose.py) contains the lead sheet, chord voicings, arrangement, synthesis and mix. All sounds come from oscillators, envelopes and seeded noise. The nine original cues share the instruments and key of the score. There are no external samples, recordings, sound libraries or download steps.

The [source recordings](../../../Assets/DotyArcade/Games/PizzaPier/Resources/PizzaPier/Audio/) use mono 16-bit PCM WAV at 24 kHz. Unity imports them for the target platform. [PierMusic](../../../Assets/DotyArcade/Games/PizzaPier/Unity/PierMusic.cs) holds references for the active view. The console controls playback, volume, pause and interruption.

From the project root, use Python 3.9 or later with the standard library.

- Run `python3 Tests/PizzaPier/Audio/verify.py` to check duration, levels, clip boundaries and loop continuity.
- Add `--rerender` to compare a disposable render with the bundled files byte for byte on the same host.
- Run `python3 Tests/PizzaPier/Audio/compose.py` to intentionally regenerate all ten WAVs after changing the score or mix.

The checks cover the source samples. Unity's target encoding and playback through physical TV speakers require separate testing.

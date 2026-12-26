"""F08d sounds (style v1, Docs/ArtStyle.md, Mood). Python 3 with NumPy, SciPy and soundfile.

  python Tools/AssetGen/audio.py make
      Makes the 15 sound effects and 2 jingles from noise, tones and plucked strings. Always the same result.
  python Tools/AssetGen/audio.py check
      Measures them: length, loudness, highest level, silence at the start, click at the end.
  python Tools/AssetGen/audio.py preview [<music file>]
      Writes one file with all 17 in order and one simulated fight with the game's volumes, sides and pitches.
  python Tools/AssetGen/audio.py track <music file> [<music file> ...]
      Measures songs: length, tempo, loudness over time, quiet parts and the best loop.
  python Tools/AssetGen/audio.py loop <music file> [<start in seconds> <length in seconds>]
      Writes music_combat.ogg, which repeats without a seam, and music_seam.wav with only the place where it repeats.

Everything is written to Tools/AssetGen/output/audio/ (ignored by Git). Originals in ArtSource/ are only read.
"""
import sys
from pathlib import Path

import numpy as np
import soundfile
from scipy.signal import butter, resample, sosfilt

RATE = 44100
OUT = Path(__file__).resolve().parent / "output" / "audio"

# Every file gets the same loudness, so the volumes in the game's SoundConfig alone decide the order. The ceiling
# leaves room for several sounds and the music at once.
LOUDNESS = -14.0                              # dB, the loudest 0.1 s, weighted like the ear
CEILING = 0.5                                 # highest level of a file, of 1.0

# name: (shortest, longest) in seconds, from the spec
LENGTHS = {
    "sfx_dash": (0.05, 1), "sfx_enemy_destroyed": (0.05, 1), "sfx_shot_destroyed": (0.05, 1),
    "sfx_player_hurt": (0.05, 1), "sfx_player_defeated": (0.05, 1), "sfx_dash_ready": (0.05, 1),
    "sfx_charger_warning": (0.05, 0.6), "sfx_charger_launch": (0.05, 1), "sfx_charger_wall_stop": (0.05, 1),
    "sfx_turret_charge": (0.05, 0.6), "sfx_turret_shot": (0.05, 1), "sfx_group_arrives": (0.05, 1),
    "sfx_wave_cleared": (0.05, 1), "sfx_ui_hover": (0.05, 1), "sfx_ui_click": (0.05, 1),
    "jingle_victory": (2, 4), "jingle_defeat": (2, 4),
}


# --- building blocks -------------------------------------------------------------------------------------------------

def times(length):
    return np.arange(int(length * RATE)) / RATE


def glide(start, end, length, curve=1.0):
    """A value that moves from start to end, evenly in pitch. A curve below 1 moves early, above 1 late."""
    t = times(length) / length
    return start * (end / start) ** (t ** curve)


def tone(frequency, length, kind="sine"):
    f = np.broadcast_to(frequency, times(length).shape)
    phase = np.cumsum(f) / RATE
    if kind == "sine":
        return np.sin(2 * np.pi * phase)
    # A bowed string: a saw built from its overtones, so nothing folds back above half the sample rate.
    wave, highest = np.zeros_like(phase), float(np.max(f))
    for n in range(1, int(min(40, RATE / 2.2 / highest)) + 1):
        wave += np.sin(2 * np.pi * n * phase) / n
    return wave * 0.6


def noise(length, seed):
    return np.random.default_rng(seed).uniform(-1, 1, len(times(length)))


def band(signal, low=None, high=None, order=2):
    if low and high:
        sos = butter(order, [low, high], "bandpass", fs=RATE, output="sos")
    elif low:
        sos = butter(order, low, "highpass", fs=RATE, output="sos")
    else:
        sos = butter(order, high, "lowpass", fs=RATE, output="sos")
    return sosfilt(sos, signal)


def sweep(signal, centre, width):
    """A band filter whose centre moves: what makes noise sound like a blade cutting the air."""
    low = middle = 0.0
    out = np.empty_like(signal)
    g = np.tan(np.pi * np.minimum(centre, RATE * 0.45) / RATE)
    for i, x in enumerate(signal):
        a = 1 / (1 + g[i] * (g[i] + width))
        v1 = a * (middle + g[i] * (x - low))
        v2 = low + g[i] * v1
        middle, low = 2 * v1 - middle, 2 * v2 - low
        out[i] = v1
    return out * width


def shape(length, attack, decay):
    """Rises in `attack` seconds, then falls to about a third every `decay` seconds."""
    t = times(length)
    return np.minimum(t / attack, 1) * np.exp(-np.maximum(t - attack, 0) / decay)


def struck(partials, length, seed=0):
    """Metal or stone that is hit: (frequency, strength, decay) for each of its tones."""
    phases = np.random.default_rng(seed).uniform(0, 2 * np.pi, len(partials))
    t = times(length)
    return sum(s * np.sin(2 * np.pi * f * t + p) * np.exp(-t / d) for (f, s, d), p in zip(partials, phases))


def drum(length, high, low, decay, slap=0.3, seed=1):
    """A hand drum: a skin whose tone drops, its overtones (small speakers play only those), and the slap of the hand."""
    pitch = low + (high - low) * np.exp(-times(length) / 0.03)
    skin = sum(strength * tone(pitch * ratio, length) * shape(length, 0.002, decay * long)
               for ratio, strength, long in ((1, 1, 1), (1.59, 0.7, 0.8), (2.14, 0.6, 0.65), (3.16, 0.45, 0.5), (4.24, 0.3, 0.4)))
    hand = band(noise(length, seed), 300, 3500) * shape(length, 0.001, 0.018)
    return skin + slap * hand


def pluck(frequency, length, seed=2, bright=0.5, hold=0.996):
    """A plucked string (Karplus-Strong): a burst of noise that runs round a loop and loses its edge."""
    period = max(2, int(round(RATE / frequency - 0.5)))
    loop = band(np.random.default_rng(seed).uniform(-1, 1, period * 4), high=min(16000, 2500 + 12000 * bright))[-period:]
    loop = loop - loop.mean()
    n = len(times(length))
    out = np.empty(n)
    for start in range(0, n, period):
        out[start:start + period] = loop[:min(period, n - start)]
        loop = hold * 0.5 * (loop + np.roll(loop, 1))
    return out / (np.abs(out).max() + 1e-9)


def gong(length, base, decay, seed=5):
    rng = np.random.default_rng(seed)
    ratios = [1, 1.48, 2.02, 2.55, 3.11, 3.9, 4.73, 5.6, 6.8]
    partials = [(base * r * rng.uniform(0.99, 1.01), 1 / (1 + 0.45 * i), decay / (1 + 0.28 * i)) for i, r in enumerate(ratios)]
    bloom = 1 - 0.6 * np.exp(-times(length) / 0.08)
    return struck(partials, length, seed) * bloom * np.minimum(times(length) / 0.004, 1)


def mix(length, *parts):
    """Adds (start in seconds, strength, signal) into one sound of the given length."""
    out = np.zeros(int(length * RATE))
    for start, strength, signal in parts:
        a = int(start * RATE)
        n = min(len(signal), len(out) - a)
        out[a:a + n] += strength * signal[:n]
    return out


# --- the sounds ------------------------------------------------------------------------------------------------------

def note(name):
    steps = {"C": -9, "Db": -8, "D": -7, "Eb": -6, "E": -5, "F": -4, "Gb": -3, "G": -2, "Ab": -1, "A": 0, "Bb": 1, "B": 2}
    return 440 * 2 ** ((steps[name[:-1]] + 12 * (int(name[-1]) - 4)) / 12)


def dash():
    n = 0.24
    centre = np.concatenate([glide(1400, 6500, 0.08), glide(6500, 2600, n - 0.08)])[:len(times(n))]
    centre = np.pad(centre, (0, len(times(n)) - len(centre)), mode="edge")
    air = sweep(noise(n, 11), centre, 0.5) * shape(n, 0.03, 0.06)
    blade = struck([(4300, 1, 0.05), (6150, 0.7, 0.04), (7900, 0.4, 0.03)], n, 3) * np.minimum(times(n) / 0.02, 1)
    return air + 0.05 * blade


def enemy_destroyed():
    n = 0.6
    metal = struck([(196, 1, 0.12), (311, 0.9, 0.14), (523, 0.8, 0.12), (845, 0.7, 0.1), (1370, 0.5, 0.09), (2210, 0.35, 0.06)], n, 4)
    rubble = band(noise(n, 12), 250, 2600) * shape(n, 0.002, 0.09) * (0.55 + 0.45 * np.sign(np.sin(2 * np.pi * 34 * times(n) ** 0.8)))
    return mix(n, (0, 1, drum(n, 170, 52, 0.12, 0.5, 13)), (0, 0.32, metal), (0.012, 0.8, rubble))


def shot_destroyed():
    n = 0.18
    crack = struck([(1250, 1, 0.03), (2140, 0.8, 0.025), (3480, 0.6, 0.02)], n, 6)
    return 0.5 * crack + band(noise(n, 14), 1800) * shape(n, 0.001, 0.02)


def player_hurt():
    n = 0.4
    cry = (tone(glide(330, 210, n), n, "string") + tone(glide(350, 218, n), n, "string")) * shape(n, 0.008, 0.11)
    return mix(n, (0, 1, drum(n, 210, 78, 0.09, 0.8, 15)), (0, 0.38, band(cry, high=2400)))


def player_defeated():
    n = 0.98
    fall = (tone(glide(220, 73, n), n, "string") + tone(glide(208, 69, n), n, "string")) * shape(n, 0.01, 0.35)
    return mix(n, (0, 1, drum(n, 170, 58, 0.3, 0.9, 16)), (0, 0.32, band(fall, high=1500)), (0, 0.22, gong(n, 98, 0.6)))


def dash_ready():
    n = 0.3
    return mix(n, (0, 0.7, pluck(note("A5"), 0.2, 21, 0.8, 0.985)), (0.055, 1, pluck(note("E6"), 0.24, 22, 0.8, 0.985)))


def charger_warning():
    # Two rising horn-like calls, low and rough: "it is coming".
    def call(f, length):
        rough = 1 + 0.35 * np.sin(2 * np.pi * 42 * times(length))
        return band(tone(glide(f * 0.94, f, length, 0.4), length, "string") * rough, 120, 2200) * shape(length, 0.012, 0.16)
    n = 0.52
    return mix(n, (0, 0.8, call(note("D4"), 0.16)), (0.16, 1, call(note("Ab4"), 0.36)))


def turret_charge():
    # A ratchet that turns faster and higher: "it is loading".
    n = 0.56
    parts, at, gap, k = [], 0.0, 0.085, 0
    while at < n - 0.05:
        f = 900 * 2 ** (at / n)
        click = struck([(f, 1, 0.016), (f * 1.52, 0.8, 0.012), (f * 2.7, 0.5, 0.008)], 0.05, 30 + k)
        parts.append((at, 0.5 + 0.5 * at / n, click * np.minimum(times(0.05) / 0.0008, 1)))
        at, gap, k = at + gap, gap * 0.86, k + 1
    hum = tone(glide(note("D5"), note("D6"), n), n) * (times(n) / n) ** 1.5
    return mix(n, *parts, (0, 0.22, hum))


def charger_launch():
    n = 0.42
    rush = sweep(noise(n, 17), glide(260, 1300, n, 0.6), 0.7) * shape(n, 0.05, 0.13)
    rumble = tone(glide(62, 105, n), n, "string") * shape(n, 0.02, 0.12)
    return rush + 0.35 * band(rumble, high=500)


def charger_wall_stop():
    n = 0.5
    grit = band(noise(n, 18), high=1400) * shape(n, 0.001, 0.05)
    stones = [(0.06 + 0.055 * i + 0.013 * (i % 2), 0.28 / (1 + 0.5 * i),
               struck([(620 + 170 * i, 1, 0.014), (1130 + 210 * i, 0.6, 0.01)], 0.06, 40 + i)) for i in range(6)]
    return mix(n, (0, 1, drum(n, 150, 62, 0.13, 0.9, 19)), (0, 1.3, grit), *stones)


def turret_shot():
    n = 0.24
    spit = tone(150 + 620 * np.exp(-times(n) / 0.028), n) * shape(n, 0.001, 0.05)
    return spit + 0.5 * band(noise(n, 20), 700, 5000) * shape(n, 0.001, 0.014)


def group_arrives():
    n = 0.95
    low = drum(0.6, 170, 92, 0.16, 0.6, 23)
    return mix(n, (0, 0.7, low), (0.16, 0.7, low), (0.32, 1, drum(0.6, 150, 73, 0.2, 0.7, 24)))


def wave_cleared():
    n = 0.98
    rise = [(0.1 * i, 0.75, pluck(note(p), n - 0.1 * i, 50 + i, 0.6)) for i, p in enumerate(("D4", "A4", "D5", "F5"))]
    return mix(n, (0, 0.8, drum(0.6, 150, 73, 0.15, 0.3, 25)), *rise, (0.3, 0.14, gong(0.68, 294, 0.5, 7)))


def ui_hover():
    return struck([(1650, 1, 0.012), (2600, 0.35, 0.008)], 0.06, 8)


def ui_click():
    n = 0.11
    return struck([(420, 1, 0.022), (980, 0.8, 0.016), (1720, 0.4, 0.01)], n, 9) + 0.35 * band(noise(n, 26), 1200, 5000) * shape(n, 0.0005, 0.005)


def jingle_victory():
    # 140 beats a minute, like the music: a drum run, a rising plucked phrase, then drum and gong together.
    n, beat, parts = 3.6, 60 / 140, []
    for i, strength in enumerate((0.6, 0.45, 0.6, 0.45, 0.7, 0.6, 0.8, 0.9)):
        parts.append((i * beat / 4, strength * 0.7, drum(0.4, 190, 98, 0.08, 0.6, 60 + i)))
    for i, p in enumerate(("D4", "F4", "A4", "D5", "C5", "D5")):
        parts.append((beat * (1 + i / 2), 0.6, pluck(note(p), 1.2, 70 + i, 0.6)))
    end = beat * 4
    parts += [(end, 1, drum(1.2, 140, 49, 0.35, 0.5, 80)), (end, 0.4, gong(n - end, 147, 1.0, 9))]
    parts += [(end, 0.45, pluck(note(p), n - end, 90 + i, 0.6, 0.998)) for i, p in enumerate(("D3", "A3", "D4", "Gb4"))]
    return mix(n, *parts)


def jingle_defeat():
    n, parts = 3.6, []
    for i, (p, at) in enumerate((("D3", 0), ("C3", 0.55), ("Bb2", 1.1), ("A2", 1.65))):
        long = n - at if p == "A2" else 0.75
        bow = band(tone(note(p) * (1 + 0.004 * np.sin(2 * np.pi * 5 * times(long))), long, "string"), high=2000)
        parts.append((at, 0.75, bow * shape(long, 0.05, 0.9 if p == "A2" else 0.4)))
        parts.append((at, 0.7 if i else 1, drum(0.8, 140, 58, 0.22, 0.5, 100 + i)))
    parts.append((1.65, 0.35, gong(n - 1.65, 82, 0.9, 11)))
    return mix(n, *parts)


SOUNDS = {
    "sfx_dash": dash, "sfx_enemy_destroyed": enemy_destroyed, "sfx_shot_destroyed": shot_destroyed,
    "sfx_player_hurt": player_hurt, "sfx_player_defeated": player_defeated, "sfx_dash_ready": dash_ready,
    "sfx_charger_warning": charger_warning, "sfx_charger_launch": charger_launch, "sfx_charger_wall_stop": charger_wall_stop,
    "sfx_turret_charge": turret_charge, "sfx_turret_shot": turret_shot, "sfx_group_arrives": group_arrives,
    "sfx_wave_cleared": wave_cleared, "sfx_ui_hover": ui_hover, "sfx_ui_click": ui_click,
    "jingle_victory": jingle_victory, "jingle_defeat": jingle_defeat,
}


# --- measuring and levelling -----------------------------------------------------------------------------------------

def loudness(signal, rate=RATE):
    """The loudest 0.1 s in dB, weighted like the ear: less bass, a little more treble."""
    heard = sosfilt(butter(2, 90, "highpass", fs=rate, output="sos"), signal)
    heard = heard + 0.58 * sosfilt(butter(1, 1700, "highpass", fs=rate, output="sos"), heard)
    window = int(0.1 * rate)
    total = np.cumsum(np.pad(heard, window) ** 2)
    return 10 * np.log10((total[window:] - total[:-window]).max() / window + 1e-12)


def level(signal):
    """Same loudness for every file. Peaks above the ceiling are rounded off, not cut."""
    signal = signal - signal.mean()
    fade_in, fade_out = int(0.001 * RATE), min(int(0.03 * RATE), len(signal) // 4)
    signal[:fade_in] *= np.linspace(0, 1, fade_in)
    signal[-fade_out:] *= np.linspace(1, 0, fade_out) ** 2
    gain = 10 ** ((LOUDNESS - loudness(signal)) / 20)
    for _ in range(12):                       # finds the gain; the peaks are rounded off only once, at the end
        gain *= 10 ** ((LOUDNESS - loudness(CEILING * np.tanh(gain * signal / CEILING))) / 20)
    return CEILING * np.tanh(gain * signal / CEILING)


def make():
    OUT.mkdir(parents=True, exist_ok=True)
    for name, sound in SOUNDS.items():
        soundfile.write(OUT / f"{name}.wav", level(sound()), RATE, subtype="PCM_16")
    print(f"{len(SOUNDS)} files in {OUT}")


def check():
    good = True
    print(f"{'file':24}{'seconds':>8}{'loudness':>10}{'highest':>9}{'starts':>8}{'end':>8}{'centre':>8}{'small':>8}")
    for name, (shortest, longest) in LENGTHS.items():
        signal, rate = soundfile.read(OUT / f"{name}.wav")
        seconds, peak = len(signal) / rate, np.abs(signal).max()
        starts = np.argmax(np.abs(signal) > 0.1 * peak) / rate
        spectrum = np.abs(np.fft.rfft(signal)) ** 2
        centre = (np.fft.rfftfreq(len(signal), 1 / rate) * spectrum).sum() / spectrum.sum()
        small = loudness(band(signal, 200, order=4)) - loudness(signal)
        faults = [text for bad, text in (
            (rate != RATE or signal.ndim != 1, "format"), (not shortest <= seconds <= longest, "length"),
            (abs(loudness(signal) - LOUDNESS) > 0.5, "loudness"), (peak > CEILING, "too high"), (small < -6, "lost on small speakers"),
            (starts > 0.05, "late start"), (abs(signal[-1]) > 0.001, "click at the end")) if bad]
        good &= not faults
        print(f"{name:24}{seconds:8.2f}{loudness(signal):10.1f}{peak:9.2f}{starts * 1000:6.0f}ms{abs(signal[-1]):8.4f}{centre:6.0f}Hz{small:6.1f}dB  {', '.join(faults)}")
    print("all good" if good else "FAULTS")


# --- music -----------------------------------------------------------------------------------------------------------

STEP = 0.01                                   # seconds between two pictures of the sound
LOOP = (120, 180)                             # seconds, from the spec


def picture(mono, rate):
    """The strength of 32 pitch ranges every 0.01 s, and how strongly something new starts at each moment."""
    hop, size = int(STEP * rate), 2048
    frames = np.lib.stride_tricks.sliding_window_view(np.pad(mono, size // 2), size)[::hop]
    edges = np.geomspace(50, 12000, 33) * size / rate
    edges = np.maximum(edges.astype(int), np.arange(33) + 1)
    window, bands = np.hanning(size).astype("float32"), []
    for part in np.array_split(frames, max(1, len(frames) // 2000)):
        power = np.abs(np.fft.rfft(part * window)) ** 2
        bands.append(np.add.reduceat(power, edges, axis=1)[:, :32])
    bands = np.log10(np.concatenate(bands) + 1e-4)
    return bands, np.maximum(np.diff(bands, axis=0, prepend=bands[:1]), 0).sum(1)


def beat_length(starts):
    """Seconds per beat, between 100 and 200 beats a minute. Longer and longer distances make it exact."""
    starts = starts - starts.mean()
    size = 2 * len(starts)
    alike = np.fft.irfft(np.abs(np.fft.rfft(starts, size)) ** 2)[:len(starts)]
    lags = np.arange(int(0.3 / STEP), int(0.6 / STEP) + 1)
    beat = float(lags[np.argmax([alike[n] + alike[2 * n] + alike[4 * n] for n in lags])])
    for beats in (4, 8, 16, 32, 64, 128):
        middle, reach = beat * beats, max(2, int(beat * 0.2))
        near = np.arange(int(middle) - reach, int(middle) + reach + 1)
        if near[-1] >= len(alike):
            break
        beat = near[np.argmax(alike[near])] / beats
    return beat * STEP


def best_loops(bands, beat, count=3):
    """Pairs of moments that are whole bars apart and sound most alike for 2 s before and after."""
    bands = bands - bands.mean(0)
    unit = bands / (np.linalg.norm(bands, axis=1, keepdims=True) + 1e-9)
    half, found = int(2 / STEP), []
    for bars in range(int(np.ceil(LOOP[0] / (4 * beat))), int(LOOP[1] / (4 * beat)) + 1):
        for lag in range(round(bars * 4 * beat / STEP) - 3, round(bars * 4 * beat / STEP) + 4):
            if lag * STEP < LOOP[0] or lag * STEP > LOOP[1] or len(unit) - lag < 2 * half + 100:
                continue
            total = np.cumsum((unit[:-lag] * unit[lag:]).sum(1))
            score = (total[2 * half:] - total[:-2 * half]) / (2 * half)
            at = int(np.argmax(score))
            found.append((float(score[at]), (at + half) * STEP, lag * STEP, bars))
    best = []
    for loop in sorted(found, reverse=True):
        if all(loop[3] != other[3] for other in best):
            best.append(loop)
    return best[:count]


def track(*files):
    for file in files:
        sound, rate = soundfile.read(file, always_2d=True, dtype="float32")
        mono = sound.mean(1)
        bands, starts = picture(mono, rate)
        beat = beat_length(starts)
        loud = np.array([loudness(mono[i:i + 10 * rate], rate) for i in range(0, len(mono) - rate, 10 * rate)])
        heard = np.flatnonzero(np.abs(mono) > 0.02 * np.abs(mono).max()) / rate
        print(f"{Path(file).name}: {len(mono) / rate:.1f} s, {rate} Hz, {sound.shape[1]} channels, "
              f"{60 / beat:.1f} beats a minute, highest level {np.abs(sound).max():.2f}")
        print(f"  silence: {heard[0]:.2f} s at the start, {len(mono) / rate - heard[-1]:.2f} s at the end")
        print("  loudness every 10 s, against the middle value: " + " ".join(f"{v:+.0f}" for v in loud - np.median(loud)))
        for score, start, length, bars in best_loops(bands, beat):
            print(f"  loop: start {start:.2f} s, length {length:.2f} s ({bars} bars), alike {score:.2f} of 1")


def loop(file, start=None, length=None):
    sound, rate = soundfile.read(file, always_2d=True)
    mono = sound.mean(1)
    bands, starts = picture(mono.astype("float32"), rate)
    beat = beat_length(starts)
    if start is None:
        _, start, length, _ = best_loops(bands, beat, 1)[0]
    start, length = float(start), float(length)

    # Start on the strongest new note within one beat, just before it, so the seam lies between two notes.
    near = np.arange(max(0, int((start - beat / 2) / STEP)), int((start + beat / 2) / STEP))
    first = int((near[np.argmax(starts[near])] * STEP - 0.02) * rate)
    blend = int(min(beat, first / rate) * rate)
    if blend < 0.05 * rate:
        sys.exit("The loop starts too early to blend: choose a later start.")

    # The exact length: where the end fits the start best, to the sample.
    reach, size = int(0.03 * rate), int(2 * rate)
    here, last = mono[first:first + size], first + int(length * rate)
    there = mono[last - reach:last + reach + size]
    fit = np.fft.irfft(np.fft.rfft(there, 4 * size) * np.conj(np.fft.rfft(here, 4 * size)))[:2 * reach]
    last += int(np.argmax(fit)) - reach

    piece, turn = sound[first:last].copy(), np.linspace(0, np.pi / 2, blend)[:, None]
    piece[-blend:] = piece[-blend:] * np.cos(turn) ** 2 + sound[first - blend:first] * np.sin(turn) ** 2
    piece *= min(10 ** ((LOUDNESS - loudness(piece.mean(1), rate)) / 20), 0.95 / np.abs(piece).max())

    out = OUT / "music_combat.ogg"
    with soundfile.SoundFile(out, "w", rate, piece.shape[1], format="OGG", subtype="VORBIS") as target:
        for part in np.array_split(piece, len(piece) // rate):
            target.write(part)                # in parts, because one very long write can crash the encoder
    made, _ = soundfile.read(out, always_2d=True)
    around = int(6 * rate)
    seam = np.concatenate([made[-around:], made[:around]])
    soundfile.write(OUT / "music_seam.wav", seam, rate, subtype="PCM_16")
    jump = np.abs(made[0] - made[-1]).max()
    usual = np.quantile(np.abs(np.diff(made, axis=0)).max(1), 0.999)
    ends = [loudness(part.mean(1), rate) - loudness(made.mean(1), rate) for part in (made[:rate], made[-rate:])]
    good = LOOP[0] <= len(made) / rate <= LOOP[1] and len(made) == len(piece) and jump <= max(usual, 0.01) and min(ends) > -12
    print(f"music_combat.ogg: from {first / rate:.3f} s, {len(made) / rate:.3f} s long, {rate} Hz, blended over {blend / rate:.2f} s, "
          f"loudness {loudness(made.mean(1), rate):.1f} dB, highest level {np.abs(made).max():.2f}")
    print(f"  jump at the seam {jump:.4f} (large steps elsewhere: {usual:.4f}), first and last second {ends[0]:+.1f} and {ends[1]:+.1f} dB")
    print("  music_seam.wav: the place where it repeats is at 6.0 s")
    print("good" if good else "FAULTS")


# --- previews --------------------------------------------------------------------------------------------------------

VOLUME = {
    "sfx_charger_warning": 1, "sfx_turret_charge": 1, "sfx_player_hurt": 1, "sfx_player_defeated": 1,
    "sfx_dash": 0.7, "sfx_enemy_destroyed": 0.7, "jingle_victory": 0.7, "jingle_defeat": 0.7,
    "sfx_ui_hover": 0.35, "sfx_ui_click": 0.35,
}                                             # the rest: 0.5
VARIES = {"sfx_dash", "sfx_enemy_destroyed", "sfx_shot_destroyed", "sfx_player_hurt", "sfx_charger_launch",
          "sfx_charger_wall_stop", "sfx_turret_shot"}
MUSIC_VOLUME = 0.35

# (second, sound, place from -16 at the left wall to 16 at the right wall)
FIGHT = [
    (0.5, "sfx_group_arrives", 0), (2.0, "sfx_charger_warning", -11), (2.0, "sfx_turret_charge", 10),
    (2.8, "sfx_turret_shot", 10), (3.0, "sfx_charger_launch", -11), (3.3, "sfx_dash", 0), (3.4, "sfx_enemy_destroyed", -4),
    (3.45, "sfx_dash_ready", 0), (3.9, "sfx_dash", 0), (3.97, "sfx_shot_destroyed", 3), (4.9, "sfx_dash_ready", 0),
    (5.1, "sfx_turret_charge", 10), (5.9, "sfx_turret_shot", 10), (6.3, "sfx_player_hurt", 0), (6.8, "sfx_dash", 0),
    (6.92, "sfx_enemy_destroyed", 10), (6.97, "sfx_dash_ready", 0), (9.0, "sfx_group_arrives", 0),
    (10.5, "sfx_charger_warning", -14), (10.5, "sfx_charger_warning", 2), (10.5, "sfx_charger_warning", 13),
    (11.5, "sfx_charger_launch", -14), (11.5, "sfx_charger_launch", 2), (11.5, "sfx_charger_launch", 13),
    (11.7, "sfx_dash", 0), (11.8, "sfx_enemy_destroyed", 1), (11.85, "sfx_dash_ready", 0), (12.3, "sfx_charger_wall_stop", -3),
    (12.5, "sfx_charger_wall_stop", 6), (12.9, "sfx_dash", 0), (13.0, "sfx_enemy_destroyed", 6), (13.05, "sfx_dash_ready", 0),
    (13.4, "sfx_dash", 0), (13.5, "sfx_enemy_destroyed", -3), (13.5, "sfx_wave_cleared", 0),
]


def preview(music=None):
    gap, at, parts = 0.6, 0.0, []
    print("all_sounds.wav")
    for name in SOUNDS:
        signal, _ = soundfile.read(OUT / f"{name}.wav")
        print(f"  {at:5.1f} s  {name}")
        parts.append((at, VOLUME.get(name, 0.5), signal))
        at += len(signal) / RATE + gap
    soundfile.write(OUT / "all_sounds.wav", mix(at, *parts), RATE, subtype="PCM_16")

    rng = np.random.default_rng(1)
    length = 16.0
    sides = [np.zeros(int(length * RATE)), np.zeros(int(length * RATE))]
    if music:
        track, rate = soundfile.read(music, always_2d=True)
        track = track[:int(length * rate)]
        for side in (0, 1):
            heard = resample(track[:, min(side, track.shape[1] - 1)], int(len(track) * RATE / rate))
            sides[side][:len(heard)] += MUSIC_VOLUME * heard[:len(sides[side])]
    for second, name, place in FIGHT:
        signal, _ = soundfile.read(OUT / f"{name}.wav")
        together = sum(1 for s, n, _ in FIGHT if s == second and n == name)
        if name in VARIES:
            signal = np.interp(np.arange(0, len(signal) - 1, rng.uniform(0.92, 1.08)), np.arange(len(signal)), signal)
        pan = 0.5 * place / 16
        for side, strength in enumerate((min(1, 1 - pan), min(1, 1 + pan))):
            sides[side] += mix(length, (second, strength * VOLUME.get(name, 0.5) / together, signal))
    fight = np.stack(sides, axis=1)
    print(f"fight.wav: {length:.0f} s, highest level {np.abs(fight).max():.2f}, music: {music or 'none'}")
    soundfile.write(OUT / "fight.wav", fight, RATE, subtype="PCM_16")


if __name__ == "__main__":
    commands = {"make": make, "check": check, "preview": preview, "track": track, "loop": loop}
    if len(sys.argv) < 2 or sys.argv[1] not in commands:
        sys.exit(__doc__)
    commands[sys.argv[1]](*sys.argv[2:])

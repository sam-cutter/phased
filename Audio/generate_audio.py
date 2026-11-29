"""Generate PHASED's original audio with Python's standard library."""
from array import array
import math
from pathlib import Path
import random
import sys
import wave

RATE = 22050
TAU = math.tau
ROOT = Path(__file__).resolve().parent


def write_audio(name, samples, channels):
    peak = max(abs(value) for value in samples) or 1
    pcm = array("h", (round(value / peak * 28000) for value in samples))
    if sys.byteorder != "little":
        pcm.byteswap()
    with wave.open(str(ROOT / name), "wb") as output:
        output.setnchannels(channels)
        output.setsampwidth(2)
        output.setframerate(RATE)
        output.writeframes(pcm.tobytes())


def ambience():
    # Whole cycles over 24 seconds, including modulation, make a seamless loop.
    duration = 24
    samples = []
    for index in range(RATE * duration):
        t = index / RATE
        phase = TAU * t / duration
        for side in (0, 1):
            offset = side * 0.7
            drone = sum(
                gain * math.sin(phase * cycles
                                + depth * math.sin(phase * speed + offset))
                for cycles, gain, depth, speed in (
                    (1100, 0.38, 0.9, 2), (1650, 0.21, 0.6, 3),
                    (2331, 0.12, 1.3, 1), (3303, 0.07, 0.8, 4),
                )
            )
            breath = 0.6 + 0.22 * math.sin(phase * 2 + offset)
            bells = (0.5 + 0.5 * math.sin(phase * 3 + offset)) ** 6
            shimmer = 0.055 * bells * (
                math.sin(phase * 7400 + offset)
                + 0.4 * math.sin(phase * 10453 - offset)
            )
            samples.append(drone * breath + shimmer)
    write_audio("creepy_ambience.wav", samples, 2)


def caught_sting():
    rng = random.Random(191)
    duration = 3
    samples = []
    rumble = 0
    for index in range(RATE * duration):
        t = index / RATE
        noise = rng.uniform(-1, 1)
        rumble = 0.91 * rumble + 0.09 * noise
        attack = min(1, t / 0.006)
        release = min(1, (duration - t) / 0.25)
        impact = (0.8 * noise + 1.6 * rumble) * math.exp(-t * 12)
        bass = 0.7 * math.sin(TAU * (65 * t + 12 * (1 - math.exp(-t * 8))))
        shriek = (
            math.sin(TAU * (720 * t - 65 * t * t) + 3 * math.sin(TAU * 31 * t))
            + 0.45 * math.sin(TAU * (1031 * t - 90 * t * t))
        )
        samples.append(attack * release * (
            impact + bass * math.exp(-t * 3.2)
            + 0.35 * shriek * math.exp(-t * 1.8)
            + 0.18 * rumble * math.exp(-t * 1.2)
        ))
    write_audio("caught_sting.wav", samples, 1)


if __name__ == "__main__":
    ambience()
    caught_sting()

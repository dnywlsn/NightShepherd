# Makes the game sounds ourselves (simple sine/noise), so there are no licence problems.
# Run: python3 tools/make_sounds.py
import wave, math, random, struct

RATE = 22050

def save(name, samples):
    with wave.open("Assets/Audio/" + name + ".wav", "w") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        data = b"".join(struct.pack("<h", int(max(-1, min(1, s)) * 30000)) for s in samples)
        f.writeframes(data)

def tone(freq, length, vol=0.5, fade=True, end_freq=None):
    out = []
    n = int(RATE * length)
    phase = 0.0
    for i in range(n):
        t = i / n
        f = freq if end_freq is None else freq + (end_freq - freq) * t
        phase += 2 * math.pi * f / RATE
        env = (1 - t) if fade else 1.0
        out.append(math.sin(phase) * vol * env)
    return out

# sheep is taken: low falling tone
save("sheep_lost", tone(300, 0.5, 0.6, True, 90))

# oil pickup: two quick rising beeps
save("oil_pickup", tone(600, 0.08, 0.5) + tone(900, 0.12, 0.5))

# button click: very short beep
save("click", tone(700, 0.05, 0.4))

# win: three notes up
save("win", tone(523, 0.2, 0.5) + tone(659, 0.2, 0.5) + tone(784, 0.5, 0.5))

# lose: three notes down
save("lose", tone(392, 0.25, 0.5) + tone(330, 0.25, 0.5) + tone(220, 0.7, 0.5))

# enemy runs from light: short noise burst
random.seed(1)
save("scared", [(random.random() * 2 - 1) * 0.25 * (1 - i / 4000) for i in range(4000)])

# night music: soft low drone, 8 seconds, loops without a click
night = []
n = RATE * 8
for i in range(n):
    t = i / RATE
    s = 0.25 * math.sin(2 * math.pi * 110 * t) + 0.15 * math.sin(2 * math.pi * 165 * t)
    s += 0.08 * math.sin(2 * math.pi * 220 * t)
    s *= 0.7 + 0.3 * math.sin(2 * math.pi * 0.25 * t)   # slow wave
    night.append(s)
save("night_music", night)
print("done")

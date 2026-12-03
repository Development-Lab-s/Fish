"""프로토타입(https://handam1008.github.io/sonmat/)의 Web Audio 합성 효과음을 WAV로 뽑는다.

프로토타입의 tone()/noise() 공식을 그대로 옮겼다 (Web Audio 규칙: 지수 램프, RBJ 바이쿼드 필터).
실행: python Tools/gen_proto_sfx.py  → Assets/Works/RYU/Sounds/*.wav
"""
import os
import numpy as np
from scipy.io import wavfile

SR = 44100
OUT = os.path.join(os.path.dirname(__file__), "..", "Assets", "Works", "RYU", "Sounds")
rng = np.random.default_rng(1008)


def exp_ramp(t, t0, v0, t1, v1):
    """setValueAtTime(v0, t0) → exponentialRampToValueAtTime(v1, t1), 이후엔 v1 유지"""
    x = np.clip((t - t0) / (t1 - t0), 0.0, 1.0)
    return v0 * (v1 / v0) ** x


def wave(kind, phase, freq):
    """밴드 제한 파형 (Web Audio 기본 파형과 같은 푸리에 급수, 나이퀴스트 위 배음은 뺌)"""
    if kind == "sine":
        return np.sin(phase)
    out = np.zeros_like(phase)
    k = 1
    while True:
        alive = k * freq < SR / 2
        if not alive.any():
            break
        if kind == "square" and k % 2 == 1:
            out += alive * (4 / np.pi) * np.sin(k * phase) / k
        elif kind == "sawtooth":
            out += alive * (2 / np.pi) * ((-1) ** (k + 1)) * np.sin(k * phase) / k
        elif kind == "triangle" and k % 2 == 1:
            out += alive * (8 / np.pi ** 2) * ((-1) ** ((k - 1) // 2)) * np.sin(k * phase) / k ** 2
        k += 1
    return out


def tone(buf, freq, dur, kind="sine", gain=0.15, when=0.0, slide=0.0):
    t0 = when
    n0, n1 = int(t0 * SR), min(len(buf), int((t0 + dur + 0.02) * SR))
    t = np.arange(n0, n1) / SR
    f = np.full_like(t, float(freq))
    if slide:
        f = exp_ramp(t, t0, freq, t0 + dur, max(30.0, freq + slide))
    phase = 2 * np.pi * np.cumsum(f) / SR
    g = np.where(t < t0 + 0.008,
                 exp_ramp(t, t0, 0.0001, t0 + 0.008, gain),
                 exp_ramp(t, t0 + 0.008, gain, t0 + dur, 0.0001))
    buf[n0:n1] += wave(kind, phase, f) * g


def biquad(x, kind, freq, q):
    """Web Audio BiquadFilterNode (주파수가 샘플마다 바뀔 수 있음)"""
    freq = np.broadcast_to(np.asarray(freq, dtype=float), x.shape)
    w0 = 2 * np.pi * freq / SR
    cw, sw = np.cos(w0), np.sin(w0)
    if kind == "bandpass":
        a = sw / (2 * q)
        b0, b1, b2 = a, np.zeros_like(a), -a
    else:  # lowpass: Web Audio는 Q를 dB로 받음
        a = sw / (2 * 10 ** (q / 20))
        b0, b1, b2 = (1 - cw) / 2, 1 - cw, (1 - cw) / 2
    a0, a1, a2 = 1 + a, -2 * cw, 1 - a
    b0, b1, b2, a1, a2 = b0 / a0, b1 / a0, b2 / a0, a1 / a0, a2 / a0
    y = np.zeros_like(x)
    x1 = x2 = y1 = y2 = 0.0
    for i in range(len(x)):
        y[i] = b0[i] * x[i] + b1[i] * x1 + b2[i] * x2 - a1[i] * y1 - a2[i] * y2
        x2, x1, y2, y1 = x1, x[i], y1, y[i]
    return y


def noise(buf, dur, f0, f1, gain=0.25, q=1.2, when=0.0):
    n0, n1 = int(when * SR), min(len(buf), int((when + dur + 0.05) * SR))
    t = np.arange(n1 - n0) / SR
    x = rng.uniform(-1, 1, len(t))
    y = biquad(x, "bandpass", exp_ramp(t, 0, f0, dur, f1), q)
    buf[n0:n1] += y * exp_ramp(t, 0, gain, dur, 0.0001)


def loop(seconds, kind, freq, q, gain):
    """끊김 없이 반복되는 필터 잡음: 두 번 돌려서 두 번째 결과를 씀 (끝과 처음의 필터 상태가 이어짐)"""
    x = rng.uniform(-1, 1, int(seconds * SR))
    y = biquad(np.concatenate([x, x]), kind, freq, q)[len(x):]
    return y * gain


def make(name, length, *parts):
    buf = np.zeros(int(length * SR))
    for p in parts:
        p(buf)
    save(name, buf)


def save(name, buf):
    peak = np.abs(buf).max()
    if peak > 1:
        print(f"  ! {name} 클리핑 {peak:.2f}")
    wavfile.write(os.path.join(OUT, name + ".wav"), SR, (np.clip(buf, -1, 1) * 32767).astype(np.int16))
    print(f"{name}.wav  {len(buf) / SR:.2f}s  peak {peak:.2f}")


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    SPOOL = 0.5  # 줄 풀리는 소리 길이 = 던진 뒤 풍덩까지 시간 (WaitBiteState 0.5초)

    make("ready", 0.16, lambda b: tone(b, 660, .12, "triangle", .12))
    make("cast", 0.6,
         lambda b: noise(b, .45, 600, 2600, .3, .8),            # whoosh
         lambda b: noise(b, SPOOL, 3800, 1400, .12, 2.5))       # spool
    make("land", 0.25,
         lambda b: tone(b, 380, .12, "sine", .18, 0, -220),     # plop
         lambda b: noise(b, .18, 1200, 500, .18, 1))
    make("bite", 0.3,
         lambda b: tone(b, 110, .25, "sine", .3, 0, -40),       # thunk
         lambda b: noise(b, .2, 600, 250, .2))
    make("reel_green", 0.05, lambda b: tone(b, 1700, .02, "square", .035))
    make("reel_red", 0.09, lambda b: tone(b, 160, .06, "sawtooth", .05))
    make("catch", 0.9,
         lambda b: noise(b, .8, 1800, 200, .55, .6),            # bigSplash
         lambda b: noise(b, .5, 500, 150, .4, .8),
         *[lambda b, f=f, i=i: tone(b, f, .14, "triangle", .12, i * .08)
           for i, f in enumerate([660, 880, 1100, 1320])])
    make("lost", 0.55,
         lambda b: tone(b, 300, .25, "triangle", .12, 0, -140),
         lambda b: tone(b, 200, .3, "triangle", .1, .2, -80))
    make("early", 0.24, lambda b: tone(b, 520, .2, "sine", .08, 0, -320))          # 너무 일찍 챔
    make("hook", 0.24,
         lambda b: tone(b, 420, .12, "sawtooth", .05, 0, -120),                   # creak
         lambda b: tone(b, 380, .1, "sawtooth", .04, .09, -90))
    make("yank", 0.54, lambda b: tone(b, 240, .5, "sawtooth", .14, 0, 260))

    # 드랙 '지이익': 빨강으로 감을 때 dragSound(0.6) → 대역 1300+0.6*2600 Hz, 게인 0.32*0.6
    save("drag_loop", loop(2.0, "bandpass", 1300 + 0.6 * 2600, 6, 0.32 * 0.6))
    # 물소리: 저역 잡음 (lowpass 420Hz, 게인 0.05)
    save("water_loop", loop(4.0, "lowpass", 420, 1, 0.05))

    # 새소리: 매번 랜덤이라 4가지로 미리 뽑음
    for v in range(4):
        f = rng.uniform(2400, 3600)
        n = int(rng.integers(2, 5))
        make(f"bird_{v + 1}", 0.11 * (n - 1) + 0.12,
             *[lambda b, i=i: tone(b, f + rng.uniform(-200, 200), .07, "sine", .035, i * .11, rng.uniform(300, 700))
               for i in range(n)])

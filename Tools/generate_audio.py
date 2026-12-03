import numpy as np, wave, os
SR = 44100
OUT = '/home/claude/ManukOleng/Assets/Resources/Audio'
os.makedirs(OUT, exist_ok=True)
rng = np.random.RandomState(11)

def write(name, x, peak=0.88):
    x = x/ (np.max(np.abs(x))+1e-9) * peak
    pcm = (x*32767).astype(np.int16)
    with wave.open('%s/%s.wav' % (OUT, name), 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(pcm.tobytes())

# slendro: 5 langkah per oktaf (~240 sen). n=0 -> D4
BASE = 293.66
def freq(n, base=BASE): return base*2**(n*0.2)

def bar(f, dur, parts, amps, decay, att=0.002, detune=0.0):
    t = np.arange(int(dur*SR))/SR
    y = np.zeros_like(t)
    for p, a in zip(parts, amps):
        d = decay*(1+0.55*(p-1)**0.5)
        y += a*np.sin(2*np.pi*f*p*t)*np.exp(-d*t)
        if detune:
            y += a*0.6*np.sin(2*np.pi*(f*p+detune*p)*t)*np.exp(-d*t)
    env = np.minimum(1, t/att)
    return y*env

def saron(f, dur=1.6):  return bar(f, dur, [1,2.76,5.40,8.93],[1,.32,.16,.07], 2.4)
def peking(f, dur=0.7): return bar(f, dur, [1,2.76,5.40],[1,.3,.12], 5.0)
def slenthem(f, dur=2.6): return bar(f, dur, [1,2.0,3.9],[1,.25,.1], 1.3, 0.004, 0.5)
def bonang(f, dur=1.1): return bar(f, dur, [1,2.3,4.2,6.1],[1,.45,.2,.1], 3.6, 0.001)
def kenong(f, dur=1.4): return bar(f, dur, [1,2.5,3.9],[1,.35,.15], 2.8, 0.002)
def kempul(f, dur=2.4): return bar(f, dur, [1,2.0,2.9],[1,.3,.12], 1.5, 0.004, 0.7)
def gong(f=55.0, dur=5.0):
    return bar(f, dur, [1,2.0,2.67,3.4,5.1],[1,.55,.3,.18,.08], 0.55, 0.01, 0.9)

def lowpass(x, k):
    return np.convolve(x, np.ones(k)/k, mode='same')

def kendang(kind, dur=0.35):
    t = np.arange(int(dur*SR))/SR
    if kind == 'dung':
        fr = 95 + 120*np.exp(-t*30)
        ph = 2*np.pi*np.cumsum(fr)/SR
        return np.sin(ph)*np.exp(-t*14) + 0.25*lowpass(rng.randn(len(t)), 20)*np.exp(-t*40)
    n = rng.randn(len(t))
    hp = n - lowpass(n, 8)
    return 0.55*hp*np.exp(-t*45) + 0.3*np.sin(2*np.pi*330*t)*np.exp(-t*40)

def suling(f, dur, vib=5.0):
    t = np.arange(int(dur*SR))/SR
    ph = 2*np.pi*f*t + 0.012*f/vib*np.sin(2*np.pi*vib*t)*0.1*vib
    y = np.sin(ph) + 0.25*np.sin(2*ph) + 0.08*np.sin(3*ph)
    y += 0.05*lowpass(rng.randn(len(t)), 6)
    env = np.minimum(1, t/0.12)*np.minimum(1, (dur-t)/0.25)
    return y*np.clip(env, 0, 1)

class Track:
    def __init__(s, seconds):
        s.N = int(seconds*SR); s.buf = np.zeros(s.N)
    def add(s, snd, time_s, gain=1.0):
        st = int(time_s*SR) % s.N
        n = len(snd); end = st+n
        if end <= s.N: s.buf[st:end] += snd*gain
        else:
            k = s.N-st
            s.buf[st:] += snd[:k]*gain; s.buf[:n-k] += snd[k:]*gain
    def reverb(s):
        out = s.buf.copy()
        for d, g in [(0.047,.30),(0.083,.22),(0.131,.16),(0.197,.10)]:
            out += g*np.roll(s.buf, int(d*SR))
        s.buf = out

G1 = [4,3,2,1, 2,3,4,3, 2,1,0,1, 2,3,2,1]
G2 = [2,3,4,5, 4,3,2,3, 4,5,4,3, 2,1,2,1]

def compose(name, bpm, gongans, kendang_on, bonang_gain, suling_on):
    beat = 60.0/bpm
    seq = []
    for g in gongans: seq += g
    total = len(seq)*beat
    tr = Track(total)
    nb = len(seq)
    for i, n in enumerate(seq):
        t0 = i*beat
        f = freq(n)
        tr.add(saron(f), t0, 0.55)                       # saron balungan
        tr.add(peking(freq(n+5)), t0, 0.26)              # peking oktaf atas
        tr.add(peking(freq(n+5)), t0+beat*0.5, 0.20)
        # bonang: pola imbal sederhana
        nb1 = n+5; nb2 = seq[(i+1) % nb]+5
        tr.add(bonang(freq(nb1+0)), t0+beat*0.25, 0.30*bonang_gain)
        tr.add(bonang(freq(nb2 if i % 2 else nb1+2)), t0+beat*0.75, 0.26*bonang_gain)
        if i % 2 == 0:
            tr.add(slenthem(freq(n-5)), t0, 0.50)         # slenthem oktaf bawah
        if i % 4 == 3:
            tr.add(kenong(freq(n)), t0+beat, 0.42)        # kenong
        if i % 4 == 2:
            tr.add(kempul(freq(n-5)), t0, 0.30)           # kempul
        if i % 16 == 0:
            tr.add(gong(55.0), t0, 0.80)                  # gong ageng
        if kendang_on:
            tr.add(kendang('dung'), t0, 0.45)
            tr.add(kendang('tak'), t0+beat*0.5, 0.30)
            if i % 4 == 3: tr.add(kendang('tak'), t0+beat*0.75, 0.22)
        if suling_on and i % 4 == 0:
            tr.add(suling(freq(n+5), beat*3.6), t0, 0.16)
    tr.reverb()
    write(name, tr.buf, 0.85)
    print(name, round(total,1), 's')

# ===== musik =====
compose('bgm_menu', 64, [G1, G2], False, 0.8, True)
compose('bgm_game', 104, [G1, G2, G2, G1], True, 1.0, False)

# ===== efek suara =====
def sfx_flap():
    n = int(0.26*SR); t = np.arange(n)/SR
    y = np.zeros(n)
    for st in (0.0, 0.085):
        i0 = int(st*SR); m = int(0.09*SR); tt = np.arange(m)/SR
        nz = rng.randn(m); nz = nz - lowpass(nz, 30)
        e = np.sin(np.pi*tt/0.09)**1.5
        y[i0:i0+m] += nz*e*0.8
    y += 0.18*np.sin(2*np.pi*(380+900*t)*t)*np.exp(-t*14)
    return y*np.exp(-t*7)
write('sfx_flap', sfx_flap(), 0.7)

def sfx_score():
    d = 0.6; n = int(d*SR); y = np.zeros(n)
    for st, k in [(0.0, 8), (0.1, 10)]:
        s = bonang(freq(k, 440/1.0 if False else BASE), 0.5)
        i0 = int(st*SR); y[i0:i0+len(s)] += s[:n-i0]
    return y
write('sfx_score', sfx_score(), 0.8)

def sfx_hit():
    d = 1.0; t = np.arange(int(d*SR))/SR
    g = bar(70, d, [1,2.0,2.67,3.4],[1,.5,.3,.18], 3.5, 0.002, 0.8)
    th = np.sin(2*np.pi*np.cumsum(140*np.exp(-t*9)+50)/SR)*np.exp(-t*9)
    nz = lowpass(rng.randn(len(t)), 14)*np.exp(-t*26)
    return g*0.7 + th*0.9 + nz*0.9
write('sfx_hit', sfx_hit(), 0.9)

def sfx_click():
    d = 0.16; t = np.arange(int(d*SR))/SR
    return (np.sin(2*np.pi*620*t)*np.exp(-t*38) + 0.5*np.sin(2*np.pi*930*t)*np.exp(-t*50)
            + 0.35*kenong(freq(5), d)*np.exp(-t*8))
write('sfx_click', sfx_click(), 0.7)
print(sorted(os.listdir(OUT)))

# =================================================== TAMBAHAN v2
G3 = [3,2,1,0, 1,2,3,2, 4,3,2,1, 2,1,2,1]
compose('bgm_senja', 84, [G2, G3], True, 0.9, True)
compose('bgm_malam', 60, [G3, G1], False, 0.6, True)

def mix(parts, d):
    n = int(d*SR); y = np.zeros(n)
    for snd, st, g in parts:
        i0 = int(st*SR)
        if i0 >= n: continue
        m = min(len(snd), n-i0)
        y[i0:i0+m] += snd[:m]*g
    return y

def sfx_coin():
    return mix([(bonang(freq(11), 0.5), 0.0, 0.8), (bonang(freq(14), 0.5), 0.07, 0.9)], 0.5)
write('sfx_coin', sfx_coin(), 0.75)

def sfx_powerup():
    parts = []
    for i, k in enumerate((7, 9, 11, 14, 16)):
        parts.append((bonang(freq(k), 0.6), i*0.075, 0.8))
    d = 0.9; t = np.arange(int(d*SR))/SR
    shimmer = np.sin(2*np.pi*(900+1800*t/d)*t)*np.exp(-t*5)*0.15
    return mix(parts, d) + shimmer
write('sfx_powerup', sfx_powerup(), 0.8)

def sfx_shield():
    d = 0.7; t = np.arange(int(d*SR))/SR
    nz = rng.randn(len(t)); nz = nz - lowpass(nz, 6)
    crack = nz*np.exp(-t*22)*0.9
    glass = sum(np.sin(2*np.pi*f*t)*np.exp(-t*(9+i*3)) for i, f in enumerate((1568, 2093, 2637, 3136)))*0.18
    thud = np.sin(2*np.pi*(180*np.exp(-t*6)+60)*t)*np.exp(-t*12)*0.6
    return crack + glass + thud
write('sfx_shield', sfx_shield(), 0.85)

def sfx_slow():
    d = 0.9; t = np.arange(int(d*SR))/SR
    f = 520*np.exp(-t*2.6) + 70
    ph = 2*np.pi*np.cumsum(f)/SR
    y = np.sin(ph)*(1+0.3*np.sin(2*np.pi*9*t))*np.exp(-t*2.2)
    y += 0.4*gong(65.0, d)[:len(t)]
    return y
write('sfx_slow', sfx_slow(), 0.8)

def sfx_achieve():
    parts = [(gong(73.0, 1.8), 0.0, 0.45)]
    for i, k in enumerate((5, 7, 9, 12, 14)):
        parts.append((bonang(freq(k), 0.9), 0.1+i*0.11, 0.8))
        parts.append((saron(freq(k-5), 0.9), 0.1+i*0.11, 0.35))
    parts.append((kenong(freq(9), 1.0), 0.75, 0.5))
    return mix(parts, 1.8)
write('sfx_achieve', sfx_achieve(), 0.85)

def sfx_buy():
    parts = [(bonang(freq(9), 0.5), 0.0, 0.8), (bonang(freq(12), 0.5), 0.09, 0.8), (bonang(freq(16), 0.7), 0.18, 0.9)]
    d = 0.8; t = np.arange(int(d*SR))/SR
    nz = rng.randn(len(t)); nz = nz - lowpass(nz, 5)
    rattle = nz*np.abs(np.sin(2*np.pi*26*t))*np.exp(-t*9)*0.25
    return mix(parts, d) + rattle
write('sfx_buy', sfx_buy(), 0.8)

def sfx_error():
    d = 0.3; t = np.arange(int(d*SR))/SR
    return (np.sin(2*np.pi*150*t) + 0.7*np.sin(2*np.pi*158*t))*np.exp(-t*14)
write('sfx_error', sfx_error(), 0.7)
print(sorted(os.listdir(OUT)))

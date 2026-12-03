import math, random, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

random.seed(7)
ROOT = '/home/claude/ManukOleng/Assets/Resources'
OUT = ROOT + '/Sprites'
FONT = ROOT + '/Fonts/FredokaOne-Regular.ttf'
RS = Image.Resampling.LANCZOS
manifest = {}

# ---- palette ----
GREEN_D=(40,98,56); GREEN=(76,154,79); GREEN_L=(140,197,106)
BROWN=(107,66,38); BROWN_D=(62,36,18); CREAM=(247,233,200)
GOLD=(232,183,58); GOLD_D=(185,132,42); GOLD_L=(255,226,120)
TERRA=(181,83,46); INDIGO=(44,62,107)

def save(img, name, pivot=(0.5,0.5), border=(0,0,0,0)):
    img.save('%s/%s.png' % (OUT, name))
    manifest[name] = (img.width, img.height, pivot, border)

def down(img, s):
    return img.resize((img.width//s, img.height//s), RS) if s > 1 else img

def lerp(a, b, t):
    return tuple(int(a[i] + (b[i]-a[i])*t) for i in range(len(a)))

def vgrad(w, h, top, bot):
    arr = np.zeros((h, w, 4), dtype=np.uint8)
    for y in range(h):
        c = lerp(top, bot, y/max(1,h-1))
        arr[y, :, :3] = c
        arr[y, :, 3] = 255
    return Image.fromarray(arr, 'RGBA')

class SD:
    """Draw in 1x coordinates on a supersampled RGBA canvas."""
    def __init__(s, w, h, S, bg=(0,0,0,0)):
        s.S = S; s.w = w; s.h = h
        s.img = Image.new('RGBA', (w*S, h*S), bg)
        s.d = ImageDraw.Draw(s.img)
    def P(s, pts): return [(x*s.S, y*s.S) for x, y in pts]
    def poly(s, pts, fill, outline=None, w=0):
        if outline and w:
            s.d.polygon(s.P(pts), fill=outline)
            # outline by drawing a line loop too
            s.d.line(s.P(pts + [pts[0]]), fill=outline, width=int(w*s.S*2), joint='curve')
        s.d.polygon(s.P(pts), fill=fill)
    def ell(s, box, fill, outline=None, w=0):
        x0, y0, x1, y1 = box
        if outline and w:
            s.d.ellipse([(x0-w)*s.S, (y0-w)*s.S, (x1+w)*s.S, (y1+w)*s.S], fill=outline)
        s.d.ellipse([x0*s.S, y0*s.S, x1*s.S, y1*s.S], fill=fill)
    def circ(s, cx, cy, r, fill, outline=None, w=0):
        s.ell((cx-r, cy-r, cx+r, cy+r), fill, outline, w)
    def rect(s, box, fill):
        x0, y0, x1, y1 = box
        s.d.rectangle([x0*s.S, y0*s.S, x1*s.S-1, y1*s.S-1], fill=fill)
    def rrect(s, box, r, fill, outline=None, w=0):
        x0, y0, x1, y1 = box
        if outline and w:
            s.d.rounded_rectangle([(x0-w)*s.S, (y0-w)*s.S, (x1+w)*s.S-1, (y1+w)*s.S-1], radius=(r+w)*s.S, fill=outline)
        s.d.rounded_rectangle([x0*s.S, y0*s.S, x1*s.S-1, y1*s.S-1], radius=r*s.S, fill=fill)
    def line(s, pts, fill, w=1):
        s.d.line(s.P(pts), fill=fill, width=max(1, int(w*s.S)), joint='curve')
    def done(s):
        return down(s.img, s.S)

def overlay(base, layer):
    base.alpha_composite(layer)

def mask_paste(base, fill_img, mask):
    base.paste(fill_img, (0,0), mask)

def poly_grad(w, h, S, pts, top, bot):
    """polygon (1x coords) filled with vertical gradient -> RGBA layer (supersampled)."""
    m = Image.new('L', (w*S, h*S), 0)
    ImageDraw.Draw(m).polygon([(x*S, y*S) for x, y in pts], fill=255)
    g = vgrad(w*S, h*S, top, bot)
    out = Image.new('RGBA', (w*S, h*S), (0,0,0,0))
    out.paste(g, (0,0), m)
    return out

# =========================================================== SKY
def make_sky():
    W, H = 1920, 1080
    img = vgrad(W, H, (104,180,228), (255,229,176))
    # three-stop gradient: blue -> pale -> peach
    arr = np.zeros((H, W, 4), dtype=np.uint8)
    for y in range(H):
        t = y/(H-1)
        if t < 0.55: c = lerp((96,174,226),(176,220,238), t/0.55)
        else: c = lerp((176,220,238),(255,230,178), (t-0.55)/0.45)
        arr[y,:,:3] = c; arr[y,:,3] = 255
    img = Image.fromarray(arr, 'RGBA')
    glow = Image.new('RGBA', (W,H), (0,0,0,0))
    gd = ImageDraw.Draw(glow)
    cx, cy = 1450, 280
    gd.ellipse([cx-300, cy-300, cx+300, cy+300], fill=(255,244,200,150))
    glow = glow.filter(ImageFilter.GaussianBlur(70))
    overlay(img, glow)
    rays = Image.new('RGBA', (W,H), (0,0,0,0)); rd = ImageDraw.Draw(rays)
    for i in range(16):
        a = i*math.pi*2/16
        a2 = a + 0.09
        rd.polygon([(cx,cy),(cx+math.cos(a)*1500, cy+math.sin(a)*1500),(cx+math.cos(a2)*1500, cy+math.sin(a2)*1500)], fill=(255,246,210,26))
    overlay(img, rays)
    sd = SD(W, H, 1)
    sun = Image.new('RGBA', (W,H), (0,0,0,0)); sdd = ImageDraw.Draw(sun)
    sdd.ellipse([cx-92, cy-92, cx+92, cy+92], fill=(255,214,120,255))
    sdd.ellipse([cx-74, cy-74, cx+74, cy+74], fill=(255,236,170,255))
    sdd.ellipse([cx-50, cy-50, cx+50, cy+50], fill=(255,248,210,255))
    overlay(img, sun)
    save(img, 'bg_sky')

# =========================================================== CLOUDS (tileable)
def make_clouds():
    W, H, S = 1920, 320, 2
    sd = SD(W, H, S)
    clouds = [(160,200,1.0),(520,120,0.7),(860,210,1.2),(1230,110,0.8),(1560,190,1.05),(1790,90,0.6)]
    puffs = [(-70,12,38),(-28,-10,52),(32,-4,46),(78,12,34),(0,16,46)]
    for off in (-W, 0, W):
        for cx, cy, sc in clouds:
            x = cx + off
            for dx, dy, r in puffs:      # shadow
                sd.circ(x+dx*sc, cy+dy*sc+7*sc, r*sc, (205,224,240,255))
            sd.rect((x-72*sc, cy+16*sc, x+78*sc, cy+56*sc+7*sc), (205,224,240,255))
        for cx, cy, sc in clouds:
            x = cx + off
            for dx, dy, r in puffs:
                sd.circ(x+dx*sc, cy+dy*sc, r*sc, (255,255,255,255))
            sd.rect((x-72*sc, cy+16*sc, x+78*sc, cy+56*sc), (255,255,255,255))
    img = sd.done()
    a = np.array(img); a[...,3] = (a[...,3]*0.92).astype(np.uint8)
    save(Image.fromarray(a,'RGBA'), 'bg_clouds', (0.5,0.0))

# =========================================================== MOUNTAINS (tileable)
def ridge_fn(peaks, base, W, wiggle):
    def f(x):
        h = base
        for cx, amp, wd in peaks:
            d = min(abs(x-cx), W-abs(x-cx))
            h += amp*max(0.0, 1-d/wd)**1.35
        for k, a, ph in wiggle:
            h += a*math.sin(2*math.pi*k*x/W + ph)
        return h
    return f

def make_mountains():
    W, H, S = 1920, 420, 2
    img = Image.new('RGBA', (W*S, H*S), (0,0,0,0))
    def layer(f, top, bot):
        pts = [(0,H)]
        for i in range(0, W*S+1, 4):
            x = i/S
            pts.append((x, H - f(x if x < W else 0)))
        pts.append((W,H))
        overlay(img, poly_grad(W, H, S, pts, top, bot))
    far = ridge_fn([(300,150,320),(930,235,400),(1560,175,330)], 70, W, [(7,5,0.3),(19,2.5,1.1)])
    layer(far, (128,160,200), (196,218,224))
    mid = ridge_fn([(110,105,230),(640,160,280),(1250,120,250),(1720,150,260)], 40, W, [(9,6,0.8),(23,3,2.0)])
    layer(mid, (78,134,112), (126,172,128))
    # light haze
    haze = Image.new('RGBA', (W*S, H*S), (0,0,0,0)); hd = ImageDraw.Draw(haze)
    for y in range(H*S):
        t = y/(H*S)
        a = int(max(0, (t-0.55))*190)
        hd.line([(0,y),(W*S,y)], fill=(235,240,225,a))
    overlay(img, haze)
    save(down(img, S), 'bg_mountains', (0.5,0.0))

# =========================================================== JOGLO, PALM, VILLAGE
def joglo(sd, cx, base, s=1.0):
    def X(v): return cx + v*s
    def Y(v): return base - v*s
    sd.rect((X(-125), Y(12), X(125), Y(0)), (156,146,130))                 # pondasi batu
    sd.rect((X(-102), Y(64), X(102), Y(12)), (216,188,132))                # dinding
    for px in (-102,-51,0,51,98):
        sd.rect((X(px), Y(64), X(px+4), Y(12)), (110,66,34))               # soko guru
    sd.rect((X(-24), Y(58), X(24), Y(12)), (58,34,20))                     # pintu
    sd.rect((X(-24), Y(58), X(24), Y(54)), (110,66,34))
    sd.poly([(X(-140),Y(64)),(X(140),Y(64)),(X(96),Y(108)),(X(-96),Y(108))], (156,72,46), BROWN_D, 1.2*s)
    for k in range(1,5):
        yy = 64 + k*9
        sd.line([(X(-140+k*11),Y(yy)),(X(140-k*11),Y(yy))], (120,52,34), 1.2*s)
    sd.rect((X(-64), Y(120), X(64), Y(108)), (120,72,38))
    for px in (-62,-30,0,30,60):
        sd.rect((X(px), Y(120), X(px+3), Y(108)), (80,46,24))
    sd.poly([(X(-84),Y(120)),(X(84),Y(120)),(X(44),Y(164)),(X(-44),Y(164))], (142,62,40), BROWN_D, 1.2*s)
    for k in range(1,4):
        yy = 120 + k*11
        sd.line([(X(-84+k*10),Y(yy)),(X(84-k*10),Y(yy))], (112,46,30), 1.2*s)
    sd.rect((X(-48), Y(170), X(48), Y(163)), (88,44,28))
    sd.poly([(X(-6),Y(170)),(X(6),Y(170)),(X(0),Y(184))], GOLD, BROWN_D, 0.8*s)   # mustoko

def palm(sd, x, base, h, lean, W):
    for off in (-W, 0, W):
        bx = x + off
        tx, ty = bx + lean, base - h
        pts = []
        for i in range(0, 21):
            t = i/20
            px = bx + lean*(t**1.6)
            py = base - h*t
            pts.append((px, py))
        for i in range(20):
            wdt = 7 - 3*(i/20)
            sd.line([pts[i], pts[i+1]], (116,82,48), wdt)
        for a, L in [(-170,62),(-140,70),(-110,58),(-70,58),(-40,70),(-10,62),(-95,44)]:
            ar = math.radians(a)
            path = []
            for i in range(0, 13):
                t = i/12
                path.append((tx + math.cos(ar)*L*t, ty + math.sin(ar)*L*t + 26*t*t))
            for i in range(12):
                sd.line([path[i], path[i+1]], (52,132,62) if i % 2 == 0 else (74,158,74), 6*(1-i/14))
        sd.circ(tx, ty+4, 4, (92,64,34)); sd.circ(tx+6, ty+7, 4, (92,64,34))

def bush(sd, x, base, r, col):
    for dx, dy, rr in [(-r*0.7,0,r*0.7),(0,-r*0.3,r),(r*0.8,0,r*0.65)]:
        sd.circ(x+dx, base-rr*0.6+dy, rr, col)

def make_village():
    W, H, S = 1920, 330, 2
    sd = SD(W, H, S)
    def hill(x): return 74 + 20*math.sin(2*math.pi*2*x/W + 0.5) + 11*math.sin(2*math.pi*5*x/W + 1.2)
    pts = [(0,H)]
    for i in range(0, W*S+1, 4):
        x = i/S; pts.append((x, H - hill(x if x < W else 0)))
    pts.append((W,H))
    sd.img = Image.alpha_composite(sd.img, poly_grad(W, H, S, pts, (118,176,84), (72,132,62)))
    sd.d = ImageDraw.Draw(sd.img)
    surf = lambda x: H - hill(x % W)
    for x, r, c in [(60,22,(58,126,64)),(300,26,(66,138,70)),(700,22,(58,126,64)),(960,28,(66,138,70)),(1160,24,(58,126,64)),(1560,26,(66,138,70)),(1880,22,(58,126,64))]:
        for off in (-W,0,W): bush(sd, x+off, surf(x)+4, r, c)
    for x in (470, 1330):
        joglo(sd, x, surf(x)+2, 0.92)
    for x, h, lean in [(130,150,18),(330,125,-14),(840,160,16),(1030,140,-12),(1160,120,10),(1700,155,-16),(1860,130,14)]:
        palm(sd, x, surf(x)+3, h, lean, W)
    for x in (640, 1520):          # gubuk
        b = surf(x)+2
        sd.rect((x-22, b-26, x+22, b), (196,160,100))
        sd.poly([(x-30,b-26),(x+30,b-26),(x,b-52)], (166,128,64), BROWN_D, 0.8)
    save(sd.done(), 'bg_village', (0.5,0.0))

# =========================================================== SAWAH (rice terraces)
def make_sawah():
    W, H, S = 1920, 240, 2
    sd = SD(W, H, S)
    bands = [(28,3,0.4,(126,190,76),(96,158,60)),(66,4,1.4,(104,170,62),(84,146,54)),
             (108,3,2.2,(130,196,80),(100,166,60)),(150,5,0.9,(96,164,58),(74,134,48)),
             (190,4,1.9,(120,186,72),(88,152,54))]
    for base, m, ph, c1, c2 in bands:
        pts = [(0,H)]
        for i in range(0, W*S+1, 4):
            x = i/S; xx = x if x < W else 0
            pts.append((x, base + 7*math.sin(2*math.pi*m*xx/W + ph)))
        pts.append((W,H))
        sd.img = Image.alpha_composite(sd.img, poly_grad(W, H, S, pts, c1, c2)); sd.d = ImageDraw.Draw(sd.img)
        # dark bund line
        for i in range(0, W*S, 4):
            x = i/S
            y = base + 7*math.sin(2*math.pi*m*x/W + ph)
            sd.line([(x,y),(x+2,base + 7*math.sin(2*math.pi*m*(x+2)/W + ph))], (70,112,44), 1.6)
        for x in range(4, W, 15):
            y = base + 7*math.sin(2*math.pi*m*x/W + ph) + random.uniform(8, 30)
            if y > H-4: continue
            ripe = random.random() < 0.18
            col = (222,190,70) if ripe else (160,214,96)
            for a in (-0.5,-0.2,0.15,0.5):
                sd.line([(x, y),(x+math.sin(a)*8, y-9)], col, 1.5)
    # orang-orangan sawah (scarecrow) dengan caping
    for sx in (360, 1260):
        b = 215
        sd.line([(sx,b),(sx,b-70)], (110,76,40), 3)
        sd.line([(sx-24,b-48),(sx+24,b-48)], (110,76,40), 3)
        sd.poly([(sx-18,b-50),(sx+18,b-50),(sx+12,b-22),(sx-12,b-22)], (170,60,50), BROWN_D, 0.6)
        sd.circ(sx, b-60, 8, (226,190,140), BROWN_D, 0.6)
        sd.poly([(sx-26,b-62),(sx+26,b-62),(sx,b-92)], (224,190,100), BROWN_D, 0.8)   # caping
    save(sd.done(), 'bg_sawah', (0.5,0.0))

# =========================================================== GROUND (tileable)
def make_ground():
    W, H, S = 1920, 130, 2
    sd = SD(W, H, S)
    sd.img = Image.alpha_composite(sd.img, vgrad(W*S, H*S, (128,82,44), (78,46,24))); sd.d = ImageDraw.Draw(sd.img)
    # rumput
    sd.rect((0,0,W,16), (84,160,58))
    for x in range(0, W, 24):
        sd.circ(x+12, 14, 12, (112,194,72))
    sd.rect((0,0,W,6), (130,208,86))
    for x in range(0, W, 24):
        sd.circ(x+12, 6, 8, (130,208,86))
    sd.rect((0,22,W,30), (54,100,40))
    # pita batik tumpal
    sd.rect((0,30,W,74), BROWN_D)
    sd.rect((0,33,W,36), GOLD_D); sd.rect((0,68,W,71), GOLD_D)
    for x in range(0, W, 32):
        sd.poly([(x+2,68),(x+30,68),(x+16,40)], GOLD)
        sd.poly([(x+9,68),(x+23,68),(x+16,53)], (156,70,40))
        sd.circ(x+16, 38, 1.8, GOLD_L)
    for x in range(16, W, 32):
        sd.circ(x, 62, 0.0001, GOLD)
    # tanah
    for _ in range(420):
        x = random.uniform(0,W-6); y = random.uniform(78,126)
        r = random.uniform(1.2,3.4)
        c = random.choice([(100,62,32),(150,100,58),(88,54,28)])
        sd.ell((x,y,x+r*2,y+r*1.3), c)
    save(sd.done(), 'bg_ground', (0.5,0.0))

# =========================================================== BIRD
def make_bird():
    S, N = 4, 128
    def frame(angle, name):
        sd = SD(N, N, S)
        OUTL = (84,46,18)
        Y1 = (248,186,52); Y2 = (255,238,196)
        # ekor
        for ang, ln in [(-18,26),(0,30),(18,26)]:
            a = math.radians(ang+180)
            tip = (30+math.cos(a)*ln*0.2+(-ln*0.5), 78+math.sin(a)*ln*0.8*0.6)
        sd.poly([(30,72),(2,60),(10,74),(0,86),(12,86),(32,86)], (206,120,34), OUTL, 2.5)
        sd.line([(30,76),(8,70)], (150,82,26), 2); sd.line([(30,82),(8,84)], (150,82,26), 2)
        # kaki
        for fx in (52,70):
            sd.line([(fx,100),(fx,116)], (238,120,40), 4)
            sd.line([(fx-6,117),(fx+6,117)], (238,120,40), 3.5)
        # badan + kepala
        sd.ell((20,46,100,110), Y1, OUTL, 3)
        sd.circ(82,52,28, Y1, OUTL, 3)
        sd.ell((20,46,100,110), Y1)              # tutup garis antar bentuk
        sd.circ(82,52,28, Y1)
        sd.ell((40,76,98,108), Y2)
        # blangkon
        sd.circ(55,36,10, (112,64,32), OUTL, 2.5)                       # mondolan
        sd.ell((58,14,106,46), (112,64,32), OUTL, 2.5)                  # kubah
        sd.rrect((56,34,108,46), 4, (74,40,20), OUTL, 2)                # lilitan
        sd.rect((57,38,107,41), GOLD)
        for dx, dy in [(70,27),(82,22),(94,27)]:
            sd.poly([(dx,dy-5),(dx+4,dy),(dx,dy+5),(dx-4,dy)], GOLD)
            sd.circ(dx, dy, 1.2, (112,64,32))
        # mata
        sd.circ(92,52,11, (255,255,255), OUTL, 1.8)
        sd.circ(95,53,6, (30,20,16))
        sd.circ(97.5,50.5,2.4, (255,255,255))
        sd.ell((79,63,91,71), (255,140,120,200)) 
        # paruh
        sd.poly([(106,54),(127,62),(106,72)], (242,124,40), OUTL, 2)
        sd.line([(108,63),(122,63)], (176,80,24), 1.6)
        # sayap
        wing = SD(N, N, S)
        wing.poly([(64,72),(16,66),(8,82),(22,92),(48,92),(66,84)], (214,132,30), OUTL, 2.5)
        wing.poly([(60,76),(22,72),(16,82),(26,88),(50,88)], (240,170,50))
        for k in range(3):
            wing.line([(52-k*12,80),(26-k*3,82+k*2)], (170,96,26), 1.6)
        wl = wing.img.rotate(angle, center=(62*S,76*S), resample=Image.Resampling.BICUBIC)
        overlay(sd.img, wl)
        save(sd.done(), name)
    frame(-42, 'bird_0'); frame(2, 'bird_1'); frame(38, 'bird_2')

# =========================================================== PIPES (tiang batik)
def kawung(sd, cx, cy, r, col, w):
    for ang in (0, 90, 45, 135):
        pass
    sd.ell((cx-r, cy-r*0.42, cx+r, cy+r*0.42), (0,0,0,0))
    # empat kelopak: outline ellipse saja
    for (bx0, by0, bx1, by1) in [(cx-r, cy-r*0.45, cx+r, cy+r*0.45),(cx-r*0.45, cy-r, cx+r*0.45, cy+r)]:
        sd.d.ellipse([bx0*sd.S, by0*sd.S, bx1*sd.S, by1*sd.S], outline=col, width=int(w*sd.S))
    sd.circ(cx, cy, r*0.16, col)

def shade(img, hi=0.30):
    a = np.array(img).astype(np.float32)
    h, w = a.shape[:2]
    u = np.linspace(0, 1, w)
    b = 0.62 + 0.52*np.exp(-((u-hi)/0.28)**2)
    b = b[None, :, None]
    a[..., :3] = np.clip(a[..., :3]*b, 0, 255)
    return Image.fromarray(a.astype(np.uint8), 'RGBA')

def make_pipes():
    styles = {
        'a': dict(base=(56,126,76), pat=(236,206,110), band=GOLD, trim=GOLD, capc=(46,104,62), ol=(24,56,34)),
        'b': dict(base=(138,84,46), pat=(246,226,176), band=GOLD_L, trim=(236,206,130), capc=(112,66,36), ol=(54,30,16)),
    }
    for k, st in styles.items():
        W, H, S = 128, 1100, 2
        sd = SD(W, H, S, st['base']+(255,))
        for row in range(0, H//64 + 1):
            for col in range(2):
                kawung(sd, col*64+32, row*64+32, 25, st['pat'], 1.8)
                sd.circ(col*64, row*64, 2.4, st['pat'])
        for yb in range(30, H, 220):
            sd.rect((0,yb,W,yb+16), st['ol'])
            sd.rect((0,yb+2,W,yb+14), st['band'])
            for x in range(8, W, 16):
                sd.circ(x, yb+8, 3, st['ol'])
        body = shade(sd.done(), 0.30)
        d = ImageDraw.Draw(body)
        d.rectangle([0,0,2,H], fill=st['ol']+(255,)); d.rectangle([W-3,0,W,H], fill=st['ol']+(255,))
        save(body, 'pipe_body_'+k, (0.5,1.0))
        # kepala tiang
        CW, CH = 176, 80
        sc = SD(CW, CH, 4)
        sc.rrect((2,2,CW-2,CH-2), 16, st['capc'], st['ol'], 2.5)
        sc.rect((8,8,CW-8,18), st['trim'])
        for x in range(12, CW-12, 22):
            sc.circ(x+4, 13, 2.2, st['ol'])
        for x in range(10, CW-20, 20):
            sc.poly([(x,66),(x+20,66),(x+10,36)], st['trim'], st['ol'], 1.2)
            sc.poly([(x+5,66),(x+15,66),(x+10,50)], st['base'])
        sc.rect((8,66,CW-8,71), st['trim'])
        cap = sc.done()
        cap = shade(cap, 0.34)
        save(cap, 'pipe_cap_'+k, (0.5,1.0))

# =========================================================== UI
def pill_gradient(w, h, S, r, top, bot, outline, border=6, gold_inset=None, shine=True):
    sd = SD(w, h, S)
    sd.rrect((0,0,w,h), r, outline)
    g = vgrad(w*S, h*S, top, bot)
    m = Image.new('L', (w*S, h*S), 0)
    ImageDraw.Draw(m).rounded_rectangle([border*S, border*S, (w-border)*S-1, (h-border)*S-1], radius=(r-border)*S, fill=255)
    sd.img.paste(g, (0,0), m)
    if gold_inset:
        sd.d = ImageDraw.Draw(sd.img)
        i = gold_inset
        sd.d.rounded_rectangle([i*S, i*S, (w-i)*S-1, (h-i)*S-1], radius=(r-i)*S, outline=GOLD+(255,), width=2*S)
    if shine:
        lay = Image.new('RGBA', (w*S, h*S), (0,0,0,0))
        ImageDraw.Draw(lay).rounded_rectangle([(border+6)*S, (border+3)*S, (w-border-6)*S, (h*0.46)*S], radius=int(r*0.5)*S, fill=(255,255,255,48))
        overlay(sd.img, lay)
    return sd

def make_ui():
    # panel
    S = 3; W = H = 256
    sd = SD(W, H, S)
    sd.rrect((0,0,W,H), 44, (88,52,26))
    sd.rrect((7,7,W-7,H-7), 38, CREAM)
    sd.d.rounded_rectangle([16*S,16*S,(W-16)*S-1,(H-16)*S-1], radius=30*S, outline=GOLD+(255,), width=3*S)
    sd.d.rounded_rectangle([22*S,22*S,(W-22)*S-1,(H-22)*S-1], radius=26*S, outline=(200,150,70,255), width=1*S)
    for cx, cy in [(26,26),(W-26,26),(26,H-26),(W-26,H-26)]:
        sd.poly([(cx,cy-9),(cx+9,cy),(cx,cy+9),(cx-9,cy)], GOLD, (88,52,26), 1.2)
        sd.circ(cx, cy, 2.5, (88,52,26))
    save(sd.done(), 'ui_panel', border=(52,52,52,52))
    # buttons
    for name, top, bot in [('green',(122,198,86),(54,126,50)),('brown',(186,128,72),(112,66,34)),('red',(226,108,72),(150,46,32))]:
        sd = pill_gradient(256, 96, 3, 30, top, bot, (58,32,16), border=6, gold_inset=11)
        save(sd.done(), 'ui_button_'+name, border=(40,40,40,40))
    # tombol bulat pause
    S = 3
    sd = SD(96, 96, S)
    sd.circ(48,48,46,(58,32,16))
    g = vgrad(96*S, 96*S, GOLD_L, GOLD_D)
    m = Image.new('L', (96*S, 96*S), 0); ImageDraw.Draw(m).ellipse([6*S,6*S,90*S,90*S], fill=255)
    sd.img.paste(g, (0,0), m)
    sd.d = ImageDraw.Draw(sd.img)
    sd.d.ellipse([13*S,13*S,83*S,83*S], outline=(120,70,24,255), width=2*S)
    sd.rrect((32,28,43,68), 3, (74,40,20)); sd.rrect((53,28,64,68), 3, (74,40,20))
    save(sd.done(), 'ui_btn_pause')
    # plakat skor
    sd = pill_gradient(320, 100, 3, 46, (92,56,28), (58,32,16), GOLD_D, border=5, gold_inset=None, shine=False)
    save(sd.done(), 'ui_score_plate', border=(46,46,46,46))
    # pemisah
    sd = SD(420, 28, 3)
    sd.rect((10,12,176,15), GOLD_D); sd.rect((244,12,410,15), GOLD_D)
    sd.poly([(210,2),(224,14),(210,26),(196,14)], GOLD, (88,52,26), 1.2)
    sd.circ(210,14,3, (88,52,26))
    for x in (184,190,230,236): sd.circ(x if x<200 else x, 13.5, 2.2, GOLD)
    save(sd.done(), 'ui_divider')
    # slider
    sd = pill_gradient(256, 40, 4, 20, (60,34,18), (92,56,28), GOLD_D, border=4, shine=False)
    save(sd.done(), 'ui_slider_bg', border=(20,20,20,20))
    sd = pill_gradient(256, 28, 4, 14, (170,230,110), (70,150,60), (50,100,40), border=2, shine=True)
    save(sd.done(), 'ui_slider_fill', border=(13,13,13,13))
    sd = SD(64, 64, 4)
    sd.circ(32,32,30,(74,40,20)); sd.circ(32,32,26,GOLD)
    sd.circ(32,32,19,GOLD_L); 
    kawung(sd, 32, 32, 14, (120,70,24), 1.8)
    save(sd.done(), 'ui_slider_handle')
    # ikon musik
    sd = SD(64, 64, 4)
    sd.line([(26,44),(26,14),(48,10),(48,40)], (74,40,20), 5)
    sd.ell((14,40,30,52), (74,40,20)); sd.ell((36,36,52,48), (74,40,20))
    sd.poly([(26,14),(48,10),(48,20),(26,24)], (74,40,20))
    save(sd.done(), 'ui_icon_music')
    sd = SD(64, 64, 4)
    sd.poly([(10,26),(22,26),(36,14),(36,50),(22,38),(10,38)], (74,40,20))
    for r in (10,18):
        sd.d.arc([(40-r+2)*4,(32-r)*4,(40+r+2)*4,(32+r)*4], -50, 50, fill=(74,40,20,255), width=5*4)
    save(sd.done(), 'ui_icon_sfx')

def make_logo():
    S = 2; W, H = 1000, 340
    sd = SD(W, H, S)
    text = 'MANUK OLENG'
    size = 190
    font = ImageFont.truetype(FONT, size*S)
    tw = font.getbbox(text)[2]
    while tw > 880*S:
        size -= 6; font = ImageFont.truetype(FONT, size*S); tw = font.getbbox(text)[2]
    bb = font.getbbox(text)
    x = (W*S - (bb[2]-bb[0]))//2 - bb[0]; y = 78*S - bb[1]
    # bayangan
    sh = Image.new('RGBA', (W*S, H*S), (0,0,0,0))
    ImageDraw.Draw(sh).text((x+6*S, y+9*S), text, font=font, fill=(40,20,8,200), stroke_width=12*S, stroke_fill=(40,20,8,200))
    sh = sh.filter(ImageFilter.GaussianBlur(3*S))
    overlay(sd.img, sh)
    outl = Image.new('RGBA', (W*S, H*S), (0,0,0,0))
    ImageDraw.Draw(outl).text((x, y), text, font=font, fill=(74,38,14,255), stroke_width=12*S, stroke_fill=(74,38,14,255))
    overlay(sd.img, outl)
    mask = Image.new('L', (W*S, H*S), 0)
    ImageDraw.Draw(mask).text((x, y), text, font=font, fill=255)
    g = vgrad(W*S, H*S, (255,236,130), (222,140,28))
    # gradient sesuai tinggi teks
    gh = vgrad(W*S, (bb[3]-bb[1]), (255,238,140), (222,142,30))
    gfull = Image.new('RGBA', (W*S, H*S), (222,142,30,255)); gfull.paste(gh, (0, y+bb[1]))
    sd.img.paste(gfull, (0,0), mask)
    # tumpal ornamen
    sd.d = ImageDraw.Draw(sd.img)
    ty = 262
    sd.rect((130,ty+14,870,ty+17), GOLD_D)
    for xx in range(130, 870, 26):
        sd.poly([(xx+1,ty+14),(xx+25,ty+14),(xx+13,ty-4)], GOLD, (88,52,26), 1.0)
    sd.poly([(500,ty-14),(520,ty+6),(500,ty+26),(480,ty+6)], GOLD_L, (88,52,26), 1.6)
    ft = ImageFont.truetype(FONT, 38*S)
    sub = 'Burung Ceria dari Tanah Jawa'
    sb = ft.getbbox(sub)
    ImageDraw.Draw(sd.img).text(((W*S-(sb[2]-sb[0]))//2 - sb[0], 290*S), sub, font=ft, fill=(255,244,214,255), stroke_width=5*S, stroke_fill=(74,38,14,255))
    save(sd.done(), 'ui_logo')

def make_fx():
    sd = SD(64, 64, 4)
    sd.circ(32,32,28,(255,255,255))
    save(sd.done(), 'fx_white')

if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    make_sky(); make_clouds(); make_mountains(); make_village(); make_sawah(); make_ground()
    make_bird(); make_pipes(); make_ui(); make_logo(); make_fx()
    with open(OUT + '/manifest.txt', 'w') as f:
        for n, (w, h, p, b) in sorted(manifest.items()):
            f.write('%s %d %d %.3f %.3f %d %d %d %d\n' % (n, w, h, p[0], p[1], b[0], b[1], b[2], b[3]))
    print('OK', len(manifest), 'sprites')

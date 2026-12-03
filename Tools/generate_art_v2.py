# Aset tambahan v2: skin burung, koin, power-up, langit dinamis, efek, UI baru.
import math, random, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops
import art
from art import (SD, save, down, lerp, vgrad, overlay, kawung, shade, RS, OUT, FONT,
                 GOLD, GOLD_D, GOLD_L, BROWN_D, CREAM, manifest)

random.seed(21)
OUTL = (84, 46, 18)

# ------------------------------------------------------------------ SKIN BURUNG
def hat_udeng(sd, c1, c2):
    sd.ell((58,14,106,46), c1, OUTL, 2.5)
    sd.rrect((56,32,108,46), 4, c2, OUTL, 2)
    for x in (64,76,88,100):
        sd.poly([(x,35),(x+4,39),(x,43),(x-4,39)], GOLD)
    sd.poly([(94,14),(114,20),(104,33),(92,27)], c1, OUTL, 1.8)
    sd.circ(101,23,3, GOLD)

def hat_caping(sd):
    sd.poly([(40,38),(124,38),(82,2)], (232,198,114), OUTL, 2.5)
    for k in range(-3, 4):
        sd.line([(82,4),(82+k*13,37)], (176,134,64), 1.2)
    sd.ell((38,32,126,44), (206,166,86), OUTL, 2.2)
    sd.line([(46,40),(56,56)], (120,70,30), 1.6)

def hat_jamang(sd):
    for tip in [(66,4),(82,0),(98,4)]:
        sd.line([(82,28),((82+tip[0])/2,16),tip], GOLD, 2.6)
        sd.circ(tip[0], tip[1], 3.6, (255,236,240), OUTL, 1.0)
        sd.circ(tip[0], tip[1], 1.4, GOLD)
    sd.rrect((57,28,107,38), 4, GOLD, OUTL, 2)
    sd.poly([(82,25),(88,32),(82,39),(76,32)], (210,30,60), OUTL, 1.2)
    for (x,y) in [(54,38),(50,46),(56,52)]:
        sd.circ(x, y, 3.2, (255,255,250), OUTL, 0.8); sd.circ(x, y, 1.1, GOLD)

def hat_crown(sd):
    sd.poly([(57,37),(107,37),(105,15),(96,24),(88,5),(82,20),(76,5),(68,24),(59,15)], GOLD, OUTL, 2.2)
    sd.rect((57,30,107,38), GOLD_D)
    for x in (66,82,98):
        sd.circ(x, 33.5, 3.4, (210,30,50), OUTL, 1)
    for x in (76,88):
        sd.circ(x, 8, 2.4, (90,210,240), OUTL, 0.8)

def hat_merak(sd):
    for tip in [(62,5),(82,-1),(102,5)]:
        sd.line([(82,26),tip], (30,140,120), 2.4)
        sd.circ(tip[0], tip[1], 4.6, (40,90,200), (20,60,120), 1)
        sd.circ(tip[0], tip[1], 2.0, (130,236,210))
    sd.rrect((62,30,102,38), 3, GOLD, OUTL, 1.5)

def tail_fan(sd):
    base = (36,82)
    for th in (192, 210, 228, 246, 264):
        a = math.radians(th)
        end = (base[0]+math.cos(a)*27, base[1]+math.sin(a)*27)
        sd.line([base, end], (30,140,110), 4.5)
        sd.circ(end[0], end[1], 7.5, (222,176,52), OUTL, 1.0)
        sd.circ(end[0], end[1], 5.2, (30,110,200))
        sd.circ(end[0], end[1], 2.6, (80,214,180))

def draw_bird(angle, name, sp):
    S, N = 4, 128
    sd = SD(N, N, S)
    if sp.get('fan'):
        tail_fan(sd)
    else:
        tc = sp['tail']
        sd.poly([(30,72),(2,60),(10,74),(0,86),(12,86),(32,86)], tc, OUTL, 2.5)
        sd.line([(30,76),(8,70)], sp['wing_v'], 2); sd.line([(30,82),(8,84)], sp['wing_v'], 2)
    for fx in (52, 70):
        sd.line([(fx,100),(fx,116)], (238,120,40), 4)
        sd.line([(fx-6,117),(fx+6,117)], (238,120,40), 3.5)
    sd.ell((20,46,100,110), sp['body'], OUTL, 3)
    sd.circ(82, 52, 28, sp['body'], OUTL, 3)
    sd.ell((20,46,100,110), sp['body'])
    sd.circ(82, 52, 28, sp['body'])
    sd.ell((40,76,98,108), sp['belly'])
    if sp.get('batik'):
        pl = SD(N, N, S)
        for gx in range(14, 112, 15):
            for gy in range(22, 116, 15):
                kawung(pl, gx, gy, 6.5, (210,224,255,200), 0.9)
        m = Image.new('L', (N*S, N*S), 0)
        md = ImageDraw.Draw(m)
        md.ellipse([20*S,46*S,100*S,110*S], fill=255)
        md.ellipse([54*S,24*S,110*S,80*S], fill=255)
        lay = pl.img
        lay.putalpha(ImageChops.multiply(lay.getchannel('A'), m))
        overlay(sd.img, lay)
    if sp.get('sampur'):
        sd.poly([(58,68),(100,64),(106,74),(72,86),(48,102),(32,98),(38,84),(58,78)], (255,196,40), OUTL, 1.6)
        sd.line([(62,72),(100,70)], (230,120,20), 1.4)
        sd.poly([(36,98),(30,112),(44,106)], (255,196,40), OUTL, 1.2)
    if sp.get('kalung'):
        for i in range(7):
            sd.circ(46+i*7, 70+((i-3)**2)*0.9, 2.8, GOLD, OUTL, 0.8)
    hat = sp['hat']
    if hat == 'udeng': hat_udeng(sd, sp['c1'], sp['c2'])
    elif hat == 'caping': hat_caping(sd)
    elif hat == 'jamang': hat_jamang(sd)
    elif hat == 'crown': hat_crown(sd)
    elif hat == 'merak': hat_merak(sd)
    sd.circ(92,52,11,(255,255,255),OUTL,1.8)
    sd.circ(95,53,6,(30,20,16))
    sd.circ(97.5,50.5,2.4,(255,255,255))
    sd.ell((79,63,91,71),(255,140,120,200))
    sd.poly([(106,54),(127,62),(106,72)], (242,124,40), OUTL, 2)
    sd.line([(108,63),(122,63)], (176,80,24), 1.6)
    wing = SD(N, N, S)
    wing.poly([(64,72),(16,66),(8,82),(22,92),(48,92),(66,84)], sp['wing'], OUTL, 2.5)
    wing.poly([(60,76),(22,72),(16,82),(26,88),(50,88)], sp['wing_l'])
    for k in range(3):
        wing.line([(52-k*12,80),(26-k*3,82+k*2)], sp['wing_v'], 1.6)
    wl = wing.img.rotate(angle, center=(62*S,76*S), resample=Image.Resampling.BICUBIC)
    overlay(sd.img, wl)
    save(sd.done(), name)

SKINS = {
  1: dict(body=(70,104,190), belly=(238,240,252), wing=(40,64,140), wing_l=(104,138,218), wing_v=(28,44,100), tail=(40,64,140),
          batik=True, hat='udeng', c1=(40,52,112), c2=(26,34,84)),
  2: dict(body=(128,198,98), belly=(255,244,206), wing=(70,140,66), wing_l=(156,214,112), wing_v=(48,100,46), tail=(70,140,66), hat='caping'),
  3: dict(body=(242,124,164), belly=(255,234,240), wing=(204,72,124), wing_l=(252,166,196), wing_v=(150,40,86), tail=(204,72,124), hat='jamang', sampur=True),
  4: dict(body=(255,214,72), belly=(255,248,214), wing=(214,150,28), wing_l=(255,228,124), wing_v=(160,104,20), tail=(214,150,28), hat='crown', kalung=True),
  5: dict(body=(38,162,152), belly=(208,244,226), wing=(20,112,122), wing_l=(96,204,184), wing_v=(14,76,86), tail=(20,112,122), hat='merak', fan=True),
}

def make_skins():
    for sid, sp in SKINS.items():
        for f, ang in enumerate((-42, 2, 38)):
            draw_bird(ang, 'skin%d_%d' % (sid, f), sp)

# ------------------------------------------------------------------ KOIN
def coin_face(S=4, N=64):
    sd = SD(N, N, S)
    sd.circ(32,32,30,(96,56,16))
    sd.circ(32,32,27.5,GOLD_D)
    sd.circ(32,32,25,(246,198,66))
    sd.circ(32,32,19.5,(255,222,110))
    sd.d.ellipse([12*S,12*S,52*S,52*S], outline=(190,130,30,255), width=int(1.6*S))
    # ornamen kawung kecil di tengah
    kawung(sd, 32, 32, 12, (170,110,24,255), 1.7)
    sd.poly([(32,24),(36,32),(32,40),(28,32)], (190,126,26))
    sd.line([(14,22),(20,15)], (255,250,215), 2.4)    # kilau
    return sd.img

def make_coin():
    face = coin_face()
    for i, sx in enumerate((1.0, 0.68, 0.24, 0.68)):
        w = max(6, int(face.width*sx))
        r = face.resize((w, face.height), RS)
        canvas = Image.new('RGBA', face.size, (0,0,0,0))
        canvas.alpha_composite(r, ((face.width-w)//2, 0))
        im = down(canvas, 4)
        if i == 2:     # tampak sisi koin: tambah warna tepi
            d = ImageDraw.Draw(im); d.rectangle([29,5,35,59], fill=(222,164,40,255))
        save(im, 'coin_%d' % i)
    save(down(face, 4), 'ui_coin')

# ------------------------------------------------------------------ POWER-UP
def medallion(name, top, bot, draw_emblem):
    S, N = 4, 96
    sd = SD(N, N, S)
    sd.circ(48,48,46,(70,40,14))
    sd.circ(48,48,43,GOLD_D)
    sd.circ(48,48,40,GOLD_L)
    g = vgrad(N*S, N*S, top, bot)
    m = Image.new('L', (N*S, N*S), 0)
    ImageDraw.Draw(m).ellipse([10*S,10*S,86*S,86*S], fill=255)
    sd.img.paste(g, (0,0), m)
    sd.d = ImageDraw.Draw(sd.img)
    draw_emblem(sd)
    lay = Image.new('RGBA', (N*S, N*S), (0,0,0,0))
    ImageDraw.Draw(lay).ellipse([16*S,13*S,70*S,44*S], fill=(255,255,255,40))
    overlay(sd.img, lay)
    save(sd.done(), name)

def emblem_shield(sd):
    pts = [(48,20),(70,28),(68,52),(48,74),(28,52),(26,28)]
    sd.poly(pts, (250,238,200), (60,36,12), 2.0)
    sd.poly([(48,26),(64,32),(62,50),(48,66),(34,50),(32,32)], (70,120,230))
    sd.poly([(48,34),(55,44),(48,56),(41,44)], GOLD_L, (60,36,12), 1.0)

def emblem_magnet(sd):
    S = sd.S
    red=(222,40,52)
    sd.d.arc([29*S,38*S,67*S,78*S], 0, 180, fill=red+(255,), width=12*S)
    sd.rect((29,30,41,58), red); sd.rect((55,30,67,58), red)
    sd.rect((29,20,41,32), (236,240,248)); sd.rect((55,20,67,32), (236,240,248))
    sd.rect((29,30,41,33), (120,126,140)); sd.rect((55,30,67,33), (120,126,140))
    sd.d = ImageDraw.Draw(sd.img)
    sd.d.arc([29*S,38*S,67*S,78*S], 0, 180, fill=(100,20,30,255), width=2*S)
    sd.d.line([(29*S,32*S),(29*S,58*S)], fill=(100,20,30,255), width=2*S)
    sd.d.line([(67*S,32*S),(67*S,58*S)], fill=(100,20,30,255), width=2*S)
    for (x0,x1) in ((29,41),(55,67)):
        sd.d.line([(x0*S,20*S),(x1*S,20*S)], fill=(90,96,110,255), width=2*S)

def emblem_slow(sd):
    sd.poly([(30,22),(66,22),(52,48),(66,74),(30,74),(44,48)], (255,255,255,60), (250,240,215), 2.2)
    sd.poly([(35,26),(61,26),(48,44)], (255,226,120))
    sd.poly([(36,70),(60,70),(48,58)], (255,226,120))
    sd.rect((26,18,70,23), (250,240,215)); sd.rect((26,73,70,78), (250,240,215))

def radial(N, fn):
    y, x = np.mgrid[0:N, 0:N]
    r = np.sqrt((x-(N-1)/2)**2 + (y-(N-1)/2)**2) / (N/2)
    return fn(r)

def rgba_from_alpha(N, color, alpha):
    a = np.zeros((N, N, 4), dtype=np.uint8)
    a[..., 0] = color[0]; a[..., 1] = color[1]; a[..., 2] = color[2]
    a[..., 3] = np.clip(alpha*255, 0, 255).astype(np.uint8)
    return Image.fromarray(a, 'RGBA')

def smooth(a, b, x):
    t = np.clip((x-a)/(b-a), 0, 1)
    return t*t*(3-2*t)

def make_power():
    medallion('pu_shield', (96,150,255), (30,60,160), emblem_shield)
    medallion('pu_magnet', (255,120,100), (150,28,40), emblem_magnet)
    medallion('pu_slow', (170,120,240), (70,38,150), emblem_slow)

def make_fx():
    N = 128
    save(rgba_from_alpha(N, (255,255,255), radial(N, lambda r: (1-np.clip(r,0,1))**2.0)), 'fx_glow')
    N = 64
    save(rgba_from_alpha(N, (255,255,255), radial(N, lambda r: smooth(1.0, 0.35, r))), 'fx_puff')
    # bintang 4 sudut
    S = 4; sd = SD(64, 64, S)
    sd.poly([(32,2),(37,27),(62,32),(37,37),(32,62),(27,37),(2,32),(27,27)], (255,255,255))
    im = sd.done()
    glow = rgba_from_alpha(64, (255,255,255), radial(64, lambda r: (1-np.clip(r,0,1))**3 * 0.5))
    glow.alpha_composite(im); save(glow, 'fx_spark')
    # bulu
    sd = SD(48, 48, 4)
    sd.poly([(6,40),(14,22),(30,8),(42,6),(38,20),(24,34),(10,44)], (255,255,255), (190,190,190), 0.8)
    sd.line([(8,42),(38,10)], (200,200,200), 1.2)
    save(sd.done(), 'fx_feather')
    # cincin kejut
    N = 128
    save(rgba_from_alpha(N, (255,255,255), radial(N, lambda r: smooth(0.72,0.9,r)*smooth(1.0,0.92,r))), 'fx_ring')
    # gelembung perisai
    N = 192
    base = rgba_from_alpha(N, (140,200,255), radial(N, lambda r: 0.10 + 0.55*smooth(0.72,0.97,r)*smooth(1.0,0.97,r) + 0.05*(r<0.97)))
    d = ImageDraw.Draw(base)
    d.arc([22,22,N-22,N-22], 200, 262, fill=(255,255,255,230), width=6)
    d.arc([34,34,N-34,N-34], 214, 246, fill=(255,255,255,160), width=4)
    d.ellipse([132,40,150,58], fill=(255,255,255,170))
    for k in range(8):
        a = math.radians(k*45+22)
        cx, cy = N/2+math.cos(a)*(N/2-9), N/2+math.sin(a)*(N/2-9)
        d.polygon([(cx,cy-6),(cx+6,cy),(cx,cy+6),(cx-6,cy)], fill=(255,226,120,230))
    save(base, 'fx_shield')
    # aura magnet (cincin putus-putus)
    sd = SD(192, 192, 3)
    for k in range(12):
        col = (255,90,90) if k % 2 == 0 else (255,255,255)
        sd.d.arc([10*3,10*3,182*3,182*3], k*30+3, k*30+22, fill=col+(235,), width=7*3)
    im = sd.done()
    glow = rgba_from_alpha(192, (255,110,110), radial(192, lambda r: smooth(0.6,0.95,r)*smooth(1.0,0.95,r)*0.28))
    glow.alpha_composite(im); save(glow, 'fx_magnet')

# ------------------------------------------------------------------ LANGIT DINAMIS
def grad_stops(W, H, stops):
    arr = np.zeros((H, W, 4), dtype=np.uint8)
    for y in range(H):
        t = y/(H-1)
        for i in range(len(stops)-1):
            t0, c0 = stops[i]; t1, c1 = stops[i+1]
            if t0 <= t <= t1:
                c = lerp(c0, c1, (t-t0)/max(1e-6, t1-t0)); break
        arr[y,:,:3] = c; arr[y,:,3] = 255
    return Image.fromarray(arr, 'RGBA')

def glow_blob(img, cx, cy, r, color, blur):
    W, H = img.size
    lay = Image.new('RGBA', (W,H), (0,0,0,0))
    ImageDraw.Draw(lay).ellipse([cx-r, cy-r, cx+r, cy+r], fill=color)
    overlay(img, lay.filter(ImageFilter.GaussianBlur(blur)))

def make_skies():
    W, H = 1920, 1080
    # siang
    img = grad_stops(W, H, [(0,(46,134,230)),(0.5,(112,186,244)),(1,(206,234,252))])
    glow_blob(img, 1060, 190, 300, (255,255,255,120), 90)
    rays = Image.new('RGBA', (W,H), (0,0,0,0)); rd = ImageDraw.Draw(rays)
    for i in range(14):
        a = i*math.pi*2/14; a2 = a+0.07
        rd.polygon([(1060,190),(1060+math.cos(a)*1600,190+math.sin(a)*1600),(1060+math.cos(a2)*1600,190+math.sin(a2)*1600)], fill=(255,255,255,18))
    overlay(img, rays)
    sun = Image.new('RGBA', (W,H), (0,0,0,0)); sdd = ImageDraw.Draw(sun)
    sdd.ellipse([1060-80,190-80,1060+80,190+80], fill=(255,244,190,255))
    sdd.ellipse([1060-60,190-60,1060+60,190+60], fill=(255,252,230,255))
    overlay(img, sun); save(img, 'bg_sky_day')
    # senja
    img = grad_stops(W, H, [(0,(50,44,110)),(0.32,(138,64,132)),(0.58,(236,104,92)),(0.8,(255,166,80)),(1,(255,214,130))])
    glow_blob(img, 1250, 640, 420, (255,160,70,150), 100)
    for y, a in ((330,50),(430,60),(520,70)):
        glow_blob(img, 700, y, 40, (255,170,170,a), 24)
    st = Image.new('RGBA', (W,H), (0,0,0,0)); sd2 = ImageDraw.Draw(st)
    for k in range(5):
        y = 250 + k*70
        sd2.ellipse([200+k*160, y, 900+k*160, y+26], fill=(255,150,120,60))
    overlay(img, st.filter(ImageFilter.GaussianBlur(10)))
    sun = Image.new('RGBA', (W,H), (0,0,0,0)); sdd = ImageDraw.Draw(sun)
    sdd.ellipse([1250-120,640-120,1250+120,640+120], fill=(255,110,50,255))
    sdd.ellipse([1250-96,640-96,1250+96,640+96], fill=(255,170,70,255))
    sdd.ellipse([1250-60,640-60,1250+60,640+60], fill=(255,214,110,255))
    overlay(img, sun); save(img, 'bg_sky_sunset')
    # malam
    img = grad_stops(W, H, [(0,(3,6,28)),(0.6,(16,26,74)),(1,(46,60,116))])
    d = ImageDraw.Draw(img)
    rnd = random.Random(5)
    for _ in range(260):
        x, y = rnd.randint(0,W), rnd.randint(0,int(H*0.75)); r = rnd.choice([1,1,1,2,2,3])
        c = rnd.randint(150,255); d.ellipse([x-r,y-r,x+r,y+r], fill=(c,c,min(255,c+10),255))
    glow_blob(img, 330, 220, 190, (190,210,255,110), 60)
    moon = Image.new('RGBA', (W,H), (0,0,0,0)); md = ImageDraw.Draw(moon)
    md.ellipse([330-76,220-76,330+76,220+76], fill=(250,246,222,255))
    for (dx,dy,r) in ((-24,-18,16),(22,10,12),(-8,34,10),(30,-30,8),(-36,20,7)):
        md.ellipse([330+dx-r,220+dy-r,330+dx+r,220+dy+r], fill=(228,224,196,255))
    overlay(img, moon); save(img, 'bg_sky_night')
    # lapisan bintang berkelip
    st = Image.new('RGBA', (W,H), (0,0,0,0)); d = ImageDraw.Draw(st)
    rnd = random.Random(9)
    for _ in range(70):
        x, y = rnd.randint(0,W), rnd.randint(0,int(H*0.6)); r = rnd.randint(3,6)
        d.polygon([(x,y-r*2),(x+r*0.4,y-r*0.4),(x+r*2,y),(x+r*0.4,y+r*0.4),(x,y+r*2),(x-r*0.4,y+r*0.4),(x-r*2,y),(x-r*0.4,y-r*0.4)], fill=(255,255,240,255))
    save(st, 'bg_stars')

# ------------------------------------------------------------------ UI BARU
def make_ui2():
    # gembok
    sd = SD(48, 48, 4)
    sd.d.arc([12*4,4*4,36*4,32*4], 180, 360, fill=(70,40,14,255), width=5*4)
    sd.rrect((8,22,40,44), 6, GOLD, OUTL, 2)
    sd.circ(24,31,3.4,(70,40,14)); sd.rect((22.8,31,25.2,38),(70,40,14))
    save(sd.done(), 'ui_lock')
    # piala
    sd = SD(64, 64, 4)
    sd.d.arc([6*4,10*4,22*4,30*4], 90, 270, fill=OUTL+(255,), width=4*4)
    sd.d.arc([42*4,10*4,58*4,30*4], 270, 450, fill=OUTL+(255,), width=4*4)
    sd.poly([(16,8),(48,8),(44,30),(36,40),(28,40),(20,30)], GOLD, OUTL, 2)
    sd.rect((29,40,35,50), GOLD_D); sd.rrect((18,50,46,58), 3, GOLD, OUTL, 1.6)
    sd.poly([(32,14),(35,21),(42,21),(36,26),(38,33),(32,29),(26,33),(28,26),(22,21),(29,21)], (255,248,200))
    save(sd.done(), 'ui_trophy')
    # centang
    sd = SD(48, 48, 4)
    sd.circ(24,24,22,(40,120,50)); sd.circ(24,24,19,(96,190,80))
    sd.line([(13,25),(21,33),(36,16)], (255,255,255), 5)
    save(sd.done(), 'ui_check')
    # tirai batik (transisi scene)
    S = 2; W, H = 1920, 720
    sd = SD(W, H, S)
    base = np.zeros((H*S, W*S, 4), dtype=np.uint8)
    base[..., 0] = 104; base[..., 1] = 60; base[..., 2] = 30; base[..., 3] = 255
    sd.img = Image.fromarray(base, 'RGBA'); sd.d = ImageDraw.Draw(sd.img)
    for r in range(-1, H//120+2):
        for c in range(-1, W//120+2):
            cx = c*120 + (60 if r % 2 else 0); cy = r*120
            kawung(sd, cx, cy, 44, (236,190,86,255), 2.4)
            sd.circ(cx, cy, 5, (236,190,86))
            sd.circ(cx+60, cy+60, 3, (200,150,60))
    for x0 in (0, W-70):
        sd.rect((x0,0,x0+70,H), (62,34,16))
        for y in range(0, H, 36):
            if x0 == 0: sd.poly([(70,y),(70,y+36),(40,y+18)], GOLD)
            else: sd.poly([(x0,y),(x0,y+36),(x0+30,y+18)], GOLD)
        sd.rect((x0+30 if x0==0 else x0+22, 0, x0+48 if x0==0 else x0+40, H), GOLD_D)
    img = sd.done()
    save(img, 'ui_curtain')

if __name__ == '__main__':
    # muat manifest lama agar entri lama tidak hilang
    mp = OUT + '/manifest.txt'
    for line in open(mp):
        p = line.split()
        if len(p) >= 9:
            manifest[p[0]] = (int(p[1]), int(p[2]), (float(p[3]), float(p[4])), tuple(int(v) for v in p[5:9]))
    make_skins(); make_coin(); make_power(); make_fx(); make_skies(); make_ui2()
    with open(mp, 'w') as f:
        for n, (w, h, p, b) in sorted(manifest.items()):
            f.write('%s %d %d %.3f %.3f %d %d %d %d\n' % (n, w, h, p[0], p[1], b[0], b[1], b[2], b[3]))
    print('OK total sprites:', len(manifest))

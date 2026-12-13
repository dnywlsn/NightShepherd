from lib import *
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import os
random.seed(11); np.random.seed(11)
OUT = 'out/'
os.makedirs(OUT, exist_ok=True)

# ------------------------------------------------------------------ ground (seamless 512)
def tile_noise(n, size, seed):
    rng = np.random.RandomState(seed)
    g = rng.rand(n, n).astype(np.float32)
    big = np.tile(g, (3, 3))
    im = Image.fromarray((big * 255).astype(np.uint8)).resize((size * 3, size * 3), Image.BICUBIC)
    a = np.asarray(im).astype(np.float32) / 255
    return a[size:2 * size, size:2 * size]

def ground():
    N = 512
    n1 = tile_noise(6, N, 1); n2 = tile_noise(14, N, 2); n3 = tile_noise(40, N, 3)
    v = n1 * 0.5 + n2 * 0.35 + n3 * 0.15
    v = (v - v.min()) / (v.max() - v.min())
    dark = np.array([48, 108, 52], np.float32); mid = np.array([76, 148, 62], np.float32); light = np.array([118, 178, 78], np.float32)
    t = v[..., None]
    col = np.where(t < 0.5, dark + (mid - dark) * (t / 0.5), mid + (light - mid) * ((t - 0.5) / 0.5))
    # dry dirt patches
    dirt = np.clip((tile_noise(5, N, 9) - 0.72) * 6, 0, 1)[..., None]
    col = col * (1 - dirt * 0.55) + np.array([138, 112, 66], np.float32) * dirt * 0.55
    arr = np.zeros((N, N, 4), np.uint8)
    arr[..., 0] = col[..., 2]; arr[..., 1] = col[..., 1]; arr[..., 2] = col[..., 0]; arr[..., 3] = 255
    s = from_np(arr); c = cairo.Context(s); c.set_antialias(cairo.ANTIALIAS_BEST)

    def wrap(fn, x, y, r=40):
        for dx in (-N, 0, N):
            for dy in (-N, 0, N):
                xx, yy = x + dx, y + dy
                if -r <= xx <= N + r and -r <= yy <= N + r: fn(xx, yy)

    pals = [hexc('#2F6B33', .75), hexc('#3E8A3E', .75), hexc('#5FA94C', .8), hexc('#8CCB5E', .8), hexc('#285D31', .7)]
    for _ in range(2600):
        x, y = random.random() * N, random.random() * N
        L = random.uniform(7, 15); bend = random.uniform(-5, 5); col = random.choice(pals); w = random.uniform(1.2, 2.2)
        def blade(xx, yy, L=L, bend=bend, col=col, w=w):
            c.set_source_rgba(*col); c.set_line_width(w); c.set_line_cap(cairo.LINE_CAP_ROUND)
            c.move_to(xx, yy); c.curve_to(xx + bend * 0.2, yy - L * 0.5, xx + bend, yy - L * 0.8, xx + bend * 1.3, yy - L); c.stroke()
        wrap(blade, x, y, 20)
    # grass clumps
    for _ in range(90):
        x, y = random.random() * N, random.random() * N
        def clump(xx, yy):
            for k in range(7):
                a = -math.pi / 2 + (k - 3) * 0.28
                c.set_source_rgba(*random.choice(pals[1:4])); c.set_line_width(2.2); c.set_line_cap(cairo.LINE_CAP_ROUND)
                c.move_to(xx, yy); c.curve_to(xx + math.cos(a) * 6, yy + math.sin(a) * 8, xx + math.cos(a) * 12, yy + math.sin(a) * 16, xx + math.cos(a) * 14, yy + math.sin(a) * 20); c.stroke()
        wrap(clump, x, y, 30)
    # flowers
    fcols = ['#FFFFFF', '#FFE45C', '#FF8FB1', '#B79BFF', '#FFB347']
    for _ in range(34):
        x, y = random.random() * N, random.random() * N; fc = random.choice(fcols)
        def flower(xx, yy, fc=fc):
            c.set_source_rgba(*hexc('#2F6B33')); c.set_line_width(1.6); c.move_to(xx, yy + 8); c.line_to(xx, yy); c.stroke()
            for k in range(5):
                a = k / 5 * 2 * math.pi
                ell_path(c, xx + math.cos(a) * 3.4, yy + math.sin(a) * 3.4, 2.7, 2.7); c.set_source_rgba(*hexc(fc)); c.fill()
            ell_path(c, xx, yy, 2.1, 2.1); c.set_source_rgba(*hexc('#F2A91E')); c.fill()
        wrap(flower, x, y, 12)
    # pebbles
    for _ in range(16):
        x, y = random.random() * N, random.random() * N; r = random.uniform(3, 6)
        def peb(xx, yy, r=r):
            ell_path(c, xx + 1, yy + 1.5, r, r * 0.7); c.set_source_rgba(0, 0, 0, 0.22); c.fill()
            ell(c, xx, yy, r, r * 0.7, (hexc('#CFCBC2'), hexc('#8D8A82')), hexc('#5F5C55', .8), 1)
        wrap(peb, x, y, 10)
    return s

# ------------------------------------------------------------------ props
def blob(c, cx, cy, r, n, light, dark, line, jitter=0.18, lw=3):
    pts = []
    for i in range(n):
        a = i / n * 2 * math.pi
        rr = r * (1 + random.uniform(-jitter, jitter))
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr, r * 0.38))
    for x, y, rr in pts: ell_path(c, x, y, rr + lw, rr + lw); c.set_source_rgba(*line); c.fill()
    ell_path(c, cx, cy, r * 0.95 + lw, r * 0.95 + lw); c.set_source_rgba(*line); c.fill()
    for x, y, rr in pts: ell(c, x, y, rr, rr, (light, dark))
    ell(c, cx, cy, r * 0.92, r * 0.92, (light, dark))

def tree_round():
    S = 384; s, c = new(S, S); cx = cy = S / 2
    shadow(c, cx + 22, cy + 28, 168, 150, 0.34)
    LN = hexc('#1D4A28')
    blob(c, cx, cy, 138, 14, hexc('#6DBB55'), hexc('#2F7A3A'), LN, 0.1, 4)
    for ring, cols in ((98, ('#7FCB62', '#3D8C42')), (58, ('#96D96E', '#4B9B49'))):
        for i in range(9):
            a = i / 9 * 2 * math.pi + ring
            x, y = cx + math.cos(a) * ring * 0.9, cy + math.sin(a) * ring * 0.9
            ell(c, x - 4, y - 6, 44, 38, (hexc(cols[0]), hexc(cols[1])), hexc('#25602F', .65), 2)
    ell(c, cx - 22, cy - 28, 54, 44, hexc('#B6EE8C', .55))
    for i in range(7):                                   # apples
        a = random.random() * 6.28; r = random.uniform(40, 118)
        ell(c, cx + math.cos(a) * r, cy + math.sin(a) * r, 8, 8, (hexc('#FF7A6B'), hexc('#C22B2B')), hexc('#7A1A1A'), 1.6)
    return s

def tree_pine():
    S = 384; s, c = new(S, S); cx = cy = S / 2
    shadow(c, cx + 20, cy + 26, 150, 140, 0.34)
    LN = hexc('#0F3A3A')
    for layer, (rad, light, dark) in enumerate([(150, '#2F8B6A', '#16574A'), (118, '#3BA076', '#1B6A55'), (84, '#4DB587', '#22785F'), (52, '#68CC9B', '#2E8A6C')]):
        pts = []
        n = 12
        for i in range(n * 2):
            a = i / (n * 2) * 2 * math.pi
            rr = rad if i % 2 == 0 else rad * 0.62
            pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
        c.move_to(*pts[0]); [c.line_to(*p) for p in pts[1:]]; c.close_path()
        c.set_source(radial(c, cx, cy, rad, [(0, hexc(light)), (1, hexc(dark))], cx - 20, cy - 24)); c.fill_preserve()
        c.set_source_rgba(*LN); c.set_line_width(3.4); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
    ell(c, cx, cy, 14, 14, (hexc('#9B6A3A'), hexc('#5E3A1C')), hexc('#2D1A0C'), 2.5)
    return s

def bush():
    S = 224; s, c = new(S, S); cx = cy = S / 2
    shadow(c, cx + 12, cy + 16, 92, 78, 0.32)
    for dx, dy, r in [(-34, 10, 46), (36, 12, 44), (0, -22, 50), (0, 28, 44)]:
        blob(c, cx + dx, cy + dy, r, 9, hexc('#6CBA52'), hexc('#2E7A3A'), hexc('#1D4A28'), 0.12, 3.2)
    for i in range(10):
        a = random.random() * 6.28; r = random.uniform(10, 66)
        ell(c, cx + math.cos(a) * r, cy + math.sin(a) * r * 0.9, 6.5, 6.5, (hexc('#FF6B7A'), hexc('#B8213C')), hexc('#6A1020'), 1.4)
        ell(c, cx + math.cos(a) * r - 2, cy + math.sin(a) * r * .9 - 2, 2, 2, hexc('#FFFFFF', .7))
    return s

def rock(variant):
    S = 192; s, c = new(S, S); cx = cy = S / 2
    shadow(c, cx + 10, cy + 14, 78, 62, 0.34)
    LN = hexc('#3A3F4A')
    n = 9
    pts = []
    for i in range(n):
        a = i / n * 2 * math.pi + variant * 0.7
        r = 64 * (1 + random.uniform(-0.22, 0.12))
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.84))
    c.move_to(*pts[0]); [c.line_to(*p) for p in pts[1:]]; c.close_path()
    c.set_source(radial(c, cx, cy, 80, [(0, hexc('#C4C9D4')), (1, hexc('#6D7482'))], cx - 24, cy - 26)); c.fill_preserve()
    c.set_source_rgba(*LN); c.set_line_width(4); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
    c.set_source_rgba(*hexc('#FFFFFF', .35)); c.set_line_width(3); c.move_to(cx - 38, cy - 22); c.curve_to(cx - 26, cy - 40, cx - 6, cy - 44, cx + 10, cy - 36); c.stroke()
    c.set_source_rgba(*hexc('#4A505E', .6)); c.set_line_width(2.4); c.move_to(cx + 6, cy - 8); c.line_to(cx + 22, cy + 10); c.line_to(cx + 16, cy + 30); c.stroke()
    for i in range(5):
        ell(c, cx - 30 + i * 14, cy + 28 + (i % 2) * 4, 12, 7, hexc('#6FAE57', .9))
    return s

def stump():
    S = 160; s, c = new(S, S); cx = cy = S / 2
    shadow(c, cx + 8, cy + 12, 64, 54, 0.32)
    ell(c, cx, cy, 56, 52, (hexc('#8A5A2C'), hexc('#4E2F14')), hexc('#2B170A'), 4)
    ell(c, cx, cy - 4, 46, 42, (hexc('#E9C58B'), hexc('#C79A5A')), hexc('#6A4521'), 2.5)
    for r in (34, 24, 14, 6):
        ell_path(c, cx, cy - 4, r, r * 0.92); c.set_source_rgba(*hexc('#8C5E2E', .7)); c.set_line_width(2); c.stroke()
    return s

def hay():
    W, H = 224, 160; s, c = new(W, H)
    shadow(c, W / 2 + 10, H / 2 + 12, 100, 60, 0.32)
    rrect_path(c, 24, 28, 176, 100, 40); c.set_source(linear(0, 28, 0, 128, [(0, hexc('#F7DA7A')), (0.6, hexc('#E3B24A')), (1, hexc('#B07F26'))])); c.fill_preserve(); c.set_source_rgba(*hexc('#6E4A14')); c.set_line_width(4.5); c.stroke()
    for x in (60, 112, 164):
        c.set_source_rgba(*hexc('#8A5A1A', .8)); c.set_line_width(5); c.move_to(x, 30); c.line_to(x, 126); c.stroke()
    for _ in range(60):
        x = random.uniform(34, 190); y = random.uniform(38, 118); a = random.uniform(-.4, .4)
        c.set_source_rgba(*hexc(random.choice(['#FFEBA0', '#C48A2C'])), ); c.set_line_width(1.6); c.move_to(x, y); c.line_to(x + 14 * math.cos(a), y + 14 * math.sin(a)); c.stroke()
    return s

def flowers(kind):
    S = 128; s, c = new(S, S); cx = cy = 64
    cols = [('#FFFFFF', '#FFE45C'), ('#FF8FB1', '#FFE45C'), ('#B79BFF', '#FFE45C'), ('#FFD23A', '#E8731E')][kind]
    for i in range(7):
        a = i / 7 * 2 * math.pi
        c.set_source_rgba(*hexc('#2F7A3A')); ell_path(c, cx + math.cos(a) * 30, cy + math.sin(a) * 30, 18, 6, a); c.fill()
    for i in range(6):
        a = random.random() * 6.28; r = random.uniform(0, 34); x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        shadow(c, x + 3, y + 4, 12, 9, .22)
        for k in range(6):
            b = k / 6 * 2 * math.pi
            ell(c, x + math.cos(b) * 8, y + math.sin(b) * 8, 7.5, 7.5, (hexc(cols[0]), hexc(cols[0], .9)), hexc('#7A5A6A', .5), 1)
        ell(c, x, y, 5.2, 5.2, (hexc(cols[1]), hexc('#C47A10')), hexc('#7A4A10'), 1.2)
    return s

def tuft():
    S = 128; s, c = new(S, S)
    shadow(c, 66, 92, 40, 14, .22)
    for k in range(13):
        a = -math.pi / 2 + (k - 6) * 0.2 + random.uniform(-.05, .05); L = random.uniform(52, 80)
        c.set_source_rgba(*hexc(random.choice(['#2E7A3A', '#4FA24A', '#7BC65A', '#9BDB6E']))); c.set_line_width(random.uniform(3.2, 5)); c.set_line_cap(cairo.LINE_CAP_ROUND)
        c.move_to(64, 96); c.curve_to(64 + math.cos(a) * L * .3, 96 + math.sin(a) * L * .4, 64 + math.cos(a) * L * .8 + random.uniform(-6, 6), 96 + math.sin(a) * L * .8, 64 + math.cos(a) * L, 96 + math.sin(a) * L); c.stroke()
    return s

def mushroom():
    S = 96; s, c = new(S, S)
    shadow(c, 50, 54, 34, 26, .3)
    ell(c, 48, 48, 30, 28, (hexc('#FF6A5E'), hexc('#B42424')), hexc('#5E1010'), 3)
    for x, y, r in [(36, 40, 6), (58, 38, 5), (48, 58, 6), (62, 56, 4), (32, 56, 4)]: ell(c, x, y, r, r, hexc('#FFFFFF'))
    ell(c, 38, 34, 9, 6, hexc('#FFFFFF', .35))
    return s

def log():
    W, H = 288, 112; s, c = new(W, H)
    shadow(c, W / 2 + 8, H / 2 + 14, 130, 36, .3)
    rrect_path(c, 20, 22, 240, 68, 30); c.set_source(linear(0, 22, 0, 90, [(0, hexc('#A8743A')), (0.5, hexc('#7A4C22')), (1, hexc('#4E2F14'))])); c.fill_preserve(); c.set_source_rgba(*hexc('#2B170A')); c.set_line_width(4.5); c.stroke()
    for y in (40, 56, 72):
        c.set_source_rgba(*hexc('#3E2410', .5)); c.set_line_width(2); c.move_to(50, y); c.line_to(238, y + random.uniform(-2, 2)); c.stroke()
    ell(c, 236, 56, 30, 34, (hexc('#E9C58B'), hexc('#C79A5A')), hexc('#5A3A1A'), 3.5)
    for r in (22, 14, 6): ell_path(c, 236, 56, r * .9, r); c.set_source_rgba(*hexc('#8C5E2E', .7)); c.set_line_width(2); c.stroke()
    return s

# ------------------------------------------------------------------ UI
def ui_button():
    W, H = 256, 128; s, c = new(W, H)
    rrect_path(c, 6, 10, W - 12, H - 16, 40); c.set_source_rgba(0, 0, 0, 0.35); c.fill()            # drop shadow
    rrect_path(c, 6, 6, W - 12, H - 16, 40); c.set_source_rgba(*hexc('#8A8A8A')); c.fill()            # lip (darker)
    rrect_path(c, 6, 4, W - 12, H - 28, 40); c.set_source(linear(0, 4, 0, H - 24, [(0, hexc('#FFFFFF')), (1, hexc('#E2E2E2'))])); c.fill()
    rrect_path(c, 14, 10, W - 28, 30, 22); c.set_source(linear(0, 10, 0, 40, [(0, (1, 1, 1, 0.75)), (1, (1, 1, 1, 0.05))])); c.fill()   # gloss
    rrect_path(c, 6, 4, W - 12, H - 28, 40); c.set_source_rgba(*hexc('#4A4A4A', .9)); c.set_line_width(3.5); c.stroke()
    return s

def ui_panel():
    W = H = 128; s, c = new(W, H)
    rrect_path(c, 4, 7, W - 8, H - 8, 32); c.set_source_rgba(0, 0, 0, 0.4); c.fill()
    rrect_path(c, 4, 4, W - 8, H - 10, 32)
    c.set_source(linear(0, 4, 0, H, [(0, hexc('#2B3A8C', .90)), (0.5, hexc('#141D5A', .90)), (1, hexc('#080D30', .93))])); c.fill_preserve()
    c.set_source(linear(0, 4, 0, H, [(0, hexc('#FFE08A')), (0.5, hexc('#F0B040')), (1, hexc('#B7771E'))])); c.set_line_width(5); c.stroke()
    rrect_path(c, 11, 11, W - 22, H - 24, 26); c.set_source_rgba(*hexc('#8FA4FF', .35)); c.set_line_width(2); c.stroke()
    rrect_path(c, 14, 14, W - 28, 30, 18); c.set_source(linear(0, 14, 0, 44, [(0, (1, 1, 1, 0.20)), (1, (1, 1, 1, 0.0))])); c.fill()
    return s

def ui_bar():
    W, H = 256, 48; s, c = new(W, H)
    rrect_path(c, 2, 2, W - 4, H - 4, 22); c.set_source_rgba(*hexc('#0A1030', .88)); c.fill_preserve(); c.set_source_rgba(*hexc('#F3C45A')); c.set_line_width(3.5); c.stroke()
    return s

def ui_bar_fill():
    W, H = 256, 40; s, c = new(W, H)
    rrect_path(c, 0, 0, W, H, 20); c.set_source(linear(0, 0, 0, H, [(0, hexc('#FFFFFF')), (0.5, hexc('#F0F0F0')), (1, hexc('#C8C8C8'))])); c.fill()
    rrect_path(c, 8, 4, W - 16, 12, 6); c.set_source_rgba(1, 1, 1, .45); c.fill()
    return s

def vignette():
    N = 512; s, c = new(N, N)
    c.set_source(radial(c, N / 2, N / 2, N * 0.72, [(0, (0.02, 0.03, 0.12, 0)), (0.55, (0.02, 0.03, 0.12, 0.05)), (1, (0.02, 0.03, 0.12, 0.78))]))
    c.rectangle(0, 0, N, N); c.fill()
    return s

def spark():
    N = 64; s, c = new(N, N)
    c.set_source(radial(c, 32, 32, 32, [(0, (1, 1, 0.8, 1)), (0.25, (1, 0.93, 0.45, 0.8)), (1, (1, 0.85, 0.2, 0))])); c.rectangle(0, 0, N, N); c.fill()
    return s

def logo():
    W, H = 1100, 330
    base = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    font = ImageFont.truetype('LilitaOne-Regular.ttf', 190)
    small = ImageFont.truetype('LilitaOne-Regular.ttf', 120)
    def text_layer(txt, f, xy, grad_top, grad_bot, stroke):
        mask = Image.new('L', (W, H), 0); d = ImageDraw.Draw(mask); d.text(xy, txt, font=f, fill=255, anchor='mm')
        # stroke
        sm = Image.new('L', (W, H), 0); ds = ImageDraw.Draw(sm); ds.text(xy, txt, font=f, fill=255, anchor='mm', stroke_width=stroke, stroke_fill=255)
        return mask, sm
    layers = [('NIGHT', font, (W / 2, 118)), ('SHEPHERD', small, (W / 2, 262))]
    # glow
    glow = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    for txt, f, xy in layers:
        mask, sm = text_layer(txt, f, xy, None, None, 14)
        g = Image.new('RGBA', (W, H), (255, 190, 70, 0)); g.putalpha(sm.filter(ImageFilter.GaussianBlur(18)).point(lambda v: int(v * 0.8)))
        glow.alpha_composite(g)
    base.alpha_composite(glow)
    for txt, f, xy in layers:
        mask, sm = text_layer(txt, f, xy, None, None, 12)
        # drop shadow
        sh = Image.new('RGBA', (W, H), (20, 8, 0, 200)); sh.putalpha(sm.point(lambda v: int(v * 0.8)))
        base.alpha_composite(sh, (0, 8))
        out = Image.new('RGBA', (W, H), (74, 36, 8, 255)); out.putalpha(sm); base.alpha_composite(out)
        grad = Image.new('RGBA', (W, H))
        gp = grad.load()
        ys = [y for y in range(H) if mask.getpixel((W // 2, y)) > 0 or True]
        top = xy[1] - f.size * 0.5; bot = xy[1] + f.size * 0.5
        for y in range(H):
            t = max(0, min(1, (y - top) / (bot - top)))
            col = (int(255 - 5 * t), int(244 - 80 * t), int(160 - 110 * t), 255)
            for x in range(W): gp[x, y] = col
        grad.putalpha(mask); base.alpha_composite(grad)
        hi = Image.new('RGBA', (W, H), (255, 255, 255, 110))
        hm = Image.new('L', (W, H), 0); hm.paste(mask.crop((0, 0, W, H)), (0, 0))
        top_half = Image.new('L', (W, H), 0); ImageDraw.Draw(top_half).rectangle((0, int(top), W, int(top + f.size * 0.28)), fill=255)
        from PIL import ImageChops
        hi.putalpha(ImageChops.multiply(mask, top_half).point(lambda v: int(v * 0.45))); base.alpha_composite(hi)
    # moon + stars
    d = ImageDraw.Draw(base)
    return base

if __name__ == '__main__':
    save(ground(), OUT + 'ground.png')
    save(tree_round(), OUT + 'tree_round.png'); save(tree_pine(), OUT + 'tree_pine.png')
    save(bush(), OUT + 'bush.png'); save(rock(0), OUT + 'rock1.png'); save(rock(1), OUT + 'rock2.png')
    save(stump(), OUT + 'stump.png'); save(hay(), OUT + 'hay.png'); save(log(), OUT + 'log.png')
    for k in range(4): save(flowers(k), OUT + f'flowers{k + 1}.png')
    save(tuft(), OUT + 'tuft.png'); save(mushroom(), OUT + 'mushroom.png')
    save(ui_button(), OUT + 'ui_button.png'); save(ui_panel(), OUT + 'ui_panel.png'); save(ui_bar(), OUT + 'ui_bar.png'); save(ui_bar_fill(), OUT + 'ui_bar_fill.png')
    save(vignette(), OUT + 'vignette.png'); save(spark(), OUT + 'spark.png')
    logo().save(OUT + 'logo.png')
    print('ok')

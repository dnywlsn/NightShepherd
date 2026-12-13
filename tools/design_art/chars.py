# Run: python3 chars.py and python3 env.py (needs cairocffi, numpy, Pillow). Logo font: Lilita One (OFL), download it next to the scripts.
from lib import *
random.seed(7)
S = 256
OUT = 'out/'
import os; os.makedirs(OUT, exist_ok=True)

def fur(c, cx, cy, rx, ry, n, col_a, col_b, length=14, ang=math.pi / 2, spread=0.35, lw=2.2):
    """short hair strokes inside an ellipse, pointing along ang"""
    for i in range(n):
        t = random.random() * 2 * math.pi; r = math.sqrt(random.random()) * 0.92
        x = cx + math.cos(t) * rx * r; y = cy + math.sin(t) * ry * r
        a = ang + random.uniform(-spread, spread)
        col = col_a if random.random() < 0.5 else col_b
        c.set_source_rgba(*col); c.set_line_width(lw); c.set_line_cap(cairo.LINE_CAP_ROUND)
        c.move_to(x, y); c.line_to(x + math.cos(a) * length, y + math.sin(a) * length); c.stroke()

# ------------------------------------------------------------------ sheep
def sheep():
    s, c = new(S, S)
    shadow(c, 134, 156, 84, 74, 0.33)
    OL = hexc('#7C6F63')
    pts = []
    for i in range(18):
        a = i / 18 * 2 * math.pi
        pts.append((128 + math.cos(a) * 52, 150 + math.sin(a) * 46, 30 + random.random() * 6))
    pts += [(128, 150, 50), (104, 136, 34), (152, 136, 34), (116, 178, 34), (142, 176, 34)]
    for x, y, r in pts:                                   # outline pass
        ell_path(c, x, y, r + 3, r + 3); c.set_source_rgba(*OL); c.fill()
    for x, y, r in pts[:18]:                              # shade pass (blue-ish underside)
        ell(c, x + 3, y + 5, r, r, (hexc('#E4E8F2'), hexc('#B8C2D6')))
    for x, y, r in pts:                                   # light pass
        ell(c, x - 2, y - 3, r * 0.9, r * 0.9, (hexc('#FFFFFF'), hexc('#EEF0F5')))
    for i in range(26):                                   # curly tufts
        a = random.random() * 2 * math.pi; rr = random.random() * 60
        x = 128 + math.cos(a) * rr * 0.95; y = 150 + math.sin(a) * rr * 0.85
        c.set_source_rgba(*hexc('#D3D9E6', 0.9)); c.set_line_width(2.4)
        c.arc(x, y, 7 + random.random() * 4, math.pi * 0.1, math.pi * 1.05); c.stroke()
    # head
    OLH = hexc('#2A2220')
    ell(c, 86, 82, 18, 11, (hexc('#5A4A44'), hexc('#3A2E2A')), OLH, 3, rot=-0.5)
    ell(c, 170, 82, 18, 11, (hexc('#5A4A44'), hexc('#3A2E2A')), OLH, 3, rot=0.5)
    ell(c, 86, 82, 9, 5, hexc('#E7A9A0'), rot=-0.5); ell(c, 170, 82, 9, 5, hexc('#E7A9A0'), rot=0.5)
    ell(c, 128, 72, 34, 37, (hexc('#8E7B70'), hexc('#5A4A42')), OLH, 3.5)
    ell(c, 128, 58, 19, 16, (hexc('#B7A598'), hexc('#8A786D')))
    ell(c, 128, 44, 6.5, 4.5, hexc('#E58C93'), OLH, 1.6)
    for x in (113, 143):
        ell(c, x, 72, 7.5, 8, hexc('#FFFFFF'), OLH, 1.8); ell(c, x + 0.5, 73, 4, 5, hexc('#16120F')); ell(c, x + 2, 71, 1.4, 1.4, hexc('#FFFFFF'))
    # wool fringe over the forehead
    for x in (104, 116, 128, 140, 152):
        ell(c, x, 96, 13, 11, (hexc('#FFFFFF'), hexc('#EBEEF4')), OL, 2)
    # collar + bell
    ell(c, 128, 108, 38, 9, hexc('#C93B3B'), hexc('#7A1D1D'), 2.4)
    ell(c, 128, 117, 8.5, 9, (hexc('#FFE08A'), hexc('#D9A22B')), hexc('#7B5410'), 2)
    return s

# ------------------------------------------------------------------ shepherd
def player():
    s, c = new(S, S)
    shadow(c, 132, 150, 92, 62, 0.33)
    OL = hexc('#2D1C10')
    # staff (left)
    c.set_source_rgba(*OL); c.set_line_width(13); c.set_line_cap(cairo.LINE_CAP_ROUND); c.move_to(44, 38); c.line_to(44, 232); c.stroke()
    c.set_source(linear(38, 0, 50, 0, [(0, hexc('#B07A3E')), (1, hexc('#7A4E24'))])); c.set_line_width(8); c.move_to(44, 38); c.line_to(44, 232); c.stroke()
    ell(c, 44, 36, 11, 11, (hexc('#C98F4E'), hexc('#8A5A2A')), OL, 2.5)
    # cloak shoulders
    ell(c, 128, 150, 78, 44, (hexc('#4F86B8'), hexc('#2B4F77')), OL, 4)
    c.set_source_rgba(*hexc('#2B4F77', 0.8)); c.set_line_width(3)
    for x in (80, 104, 128, 152, 176):
        c.move_to(x, 118); c.curve_to(x - 4, 140, x - 4, 160, x, 184); c.stroke()
    # arms
    ell(c, 66, 138, 16, 14, (hexc('#4F86B8'), hexc('#2B4F77')), OL, 3)
    ell(c, 190, 128, 17, 14, (hexc('#4F86B8'), hexc('#2B4F77')), OL, 3)
    ell(c, 55, 126, 9, 9, hexc('#F1C7A0'), OL, 2.2)       # left hand on staff
    ell(c, 206, 118, 9, 9, hexc('#F1C7A0'), OL, 2.2)      # right hand with lantern
    # lantern
    c.save()
    c.set_source(radial(c, 222, 108, 60, [(0, hexc('#FFD27A', 0.85)), (0.4, hexc('#FFB347', 0.35)), (1, hexc('#FFB347', 0))])); ell_path(c, 222, 108, 60, 60); c.fill()
    c.restore()
    rrect_path(c, 211, 92, 22, 32, 6); c.set_source_rgba(*OL); c.fill()
    rrect_path(c, 214, 96, 16, 24, 4); c.set_source(linear(0, 96, 0, 120, [(0, hexc('#FFF2B0')), (1, hexc('#FFB020'))])); c.fill()
    ell(c, 222, 108, 4, 7, hexc('#FFFFFF', 0.9))
    c.set_source_rgba(*OL); c.set_line_width(3); c.arc(222, 90, 8, math.pi, 2 * math.pi); c.stroke()
    # scarf
    ell(c, 128, 130, 30, 14, (hexc('#E0524A'), hexc('#9E2A25')), OL, 3)
    # hat: brim + crown
    ell(c, 128, 122, 56, 54, (hexc('#F2D488'), hexc('#B98A3C')), OL, 4)
    for r in (46, 38, 30):
        ell_path(c, 128, 122, r, r * 0.96); c.set_source_rgba(*hexc('#9C7230', 0.35)); c.set_line_width(2); c.stroke()
    ell(c, 128, 120, 29, 28, (hexc('#E7BE66'), hexc('#A8782F')), OL, 3.5)
    ell_path(c, 128, 120, 29, 28); c.set_source_rgba(*hexc('#8B2E2A')); c.set_line_width(7); c.stroke()
    ell(c, 122, 112, 10, 8, hexc('#FFF1C8', 0.6))
    return s

# ------------------------------------------------------------------ wolf
def wolf():
    s, c = new(S, S)
    shadow(c, 134, 150, 70, 100, 0.33)
    OL = hexc('#1F232C')
    # tail
    c.save(); ell(c, 128, 216, 17, 32, (hexc('#8E96A6'), hexc('#4F5666')), OL, 3.5, rot=0.18)
    ell(c, 131, 234, 10, 10, hexc('#2A2E38')); c.restore()
    # legs
    for x, y, r in [(70, 118, 0.25), (186, 118, -0.25), (76, 190, -0.15), (180, 190, 0.15)]:
        ell(c, x, y, 16, 25, (hexc('#7A8292'), hexc('#454B59')), OL, 3, rot=r)
        ell(c, x, y - 18, 10, 8, hexc('#B7BDCB'))
    # body
    ell(c, 128, 150, 52, 74, (hexc('#9AA2B2'), hexc('#4D5463')), OL, 4)
    fur(c, 128, 154, 44, 66, 140, hexc('#C0C6D3', 0.7), hexc('#3B414E', 0.55), 12, math.pi / 2, 0.3)
    ell(c, 128, 160, 18, 52, hexc('#5E6575', 0.8))
    # head
    ell(c, 128, 84, 40, 36, (hexc('#B3BAC8'), hexc('#5F6676')), OL, 4)
    fur(c, 128, 84, 34, 30, 40, hexc('#D3D8E2', 0.7), hexc('#454C5A', 0.5), 9, -math.pi / 2, 0.5)
    # ears
    poly(c, [(94, 66), (84, 20), (124, 52)], hexc('#8A92A3'), OL, 4); poly(c, [(162, 66), (172, 20), (132, 52)], hexc('#8A92A3'), OL, 4)
    poly(c, [(97, 60), (92, 32), (114, 52)], hexc('#E8A0A8')); poly(c, [(159, 60), (164, 32), (142, 52)], hexc('#E8A0A8'))
    # muzzle
    ell(c, 128, 48, 21, 28, (hexc('#E4E7EE'), hexc('#A5ACBA')), OL, 3.5)
    ell(c, 128, 22, 10, 8, hexc('#0E0F12'), None); ell(c, 125, 20, 3, 2, hexc('#FFFFFF', 0.7))
    c.set_source_rgba(*OL); c.set_line_width(3); c.move_to(128, 28); c.line_to(128, 52); c.stroke()
    for sx in (-1, 1):                                        # whiskers dots
        for k in range(3): ell(c, 128 + sx * (9 + k * 3), 36 + k * 4, 1.6, 1.6, hexc('#2A2E38', 0.7))
    # eyes
    for x, sx in ((108, 1), (148, -1)):
        ell(c, x, 76, 10, 7, hexc('#FFE14D'), OL, 2.4, rot=0.35 * sx)
        ell(c, x, 76, 3, 6, hexc('#0E0F12')); ell(c, x - 2, 74, 1.4, 1.4, hexc('#FFFFFF'))
        c.set_source_rgba(*OL); c.set_line_width(4); c.move_to(x - 11 * sx * -1, 66); c.line_to(x + 8 * sx * -1, 71); c.stroke()
    return s

# ------------------------------------------------------------------ fox
def fox():
    s, c = new(S, S)
    shadow(c, 134, 152, 64, 98, 0.33)
    OL = hexc('#4A210B')
    # tail with white tip
    ell(c, 128, 210, 30, 38, (hexc('#FF9A45'), hexc('#C4561C')), OL, 4, rot=-0.15)
    ell(c, 124, 236, 18, 13, (hexc('#FFFFFF'), hexc('#F2E3CF')), OL, 3, rot=-0.15)
    fur(c, 128, 210, 22, 30, 40, hexc('#FFC27D', 0.8), hexc('#A5400F', 0.5), 10, math.pi / 2, 0.4)
    # legs (dark socks)
    for x, y, r in [(80, 124, 0.2), (176, 124, -0.2), (86, 184, -0.15), (170, 184, 0.15)]:
        ell(c, x, y, 13, 22, (hexc('#4A3426'), hexc('#1C120C')), OL, 3, rot=r)
    # body
    ell(c, 128, 150, 44, 66, (hexc('#FF9448'), hexc('#CC5A1F')), OL, 4)
    fur(c, 128, 154, 38, 58, 110, hexc('#FFC585', 0.7), hexc('#A5400F', 0.5), 11, math.pi / 2, 0.3)
    ell(c, 128, 170, 19, 40, (hexc('#FFF4E2'), hexc('#EAD2B0')))
    # head
    poly(c, [(90, 80), (74, 18), (122, 58)], hexc('#E86E24'), OL, 4); poly(c, [(166, 80), (182, 18), (134, 58)], hexc('#E86E24'), OL, 4)
    poly(c, [(86, 52), (74, 18), (104, 40)], hexc('#241410')); poly(c, [(170, 52), (182, 18), (152, 40)], hexc('#241410'))
    poly(c, [(92, 70), (84, 36), (112, 58)], hexc('#F6C9A5')); poly(c, [(164, 70), (172, 36), (144, 58)], hexc('#F6C9A5'))
    ell(c, 128, 88, 38, 32, (hexc('#FFA05A'), hexc('#D8641F')), OL, 4)
    poly(c, [(86, 106), (128, 98), (170, 106), (128, 62)], hexc('#FFF6E8'))      # cheeks
    ell(c, 128, 52, 17, 28, (hexc('#FFF3E2'), hexc('#E8CBA6')), OL, 3.5)
    ell(c, 128, 26, 9, 7, hexc('#0E0B0A')); ell(c, 125, 24, 3, 2, hexc('#FFFFFF', 0.7))
    for x, sx in ((109, 1), (147, -1)):
        ell(c, x, 80, 9, 6.5, hexc('#FFD23A'), OL, 2.2, rot=0.4 * sx)
        ell(c, x, 80, 2.6, 5.5, hexc('#0E0B0A')); ell(c, x - 2, 78, 1.3, 1.3, hexc('#FFFFFF'))
    return s

# ------------------------------------------------------------------ eagle
def eagle():
    s, c = new(S, S)
    shadow(c, 134, 150, 110, 64, 0.30)
    OL = hexc('#2A1A0C')
    # tail feathers
    for i, a in enumerate([-0.35, -0.17, 0, 0.17, 0.35]):
        c.save(); c.translate(128, 170); c.rotate(a)
        ell(c, 0, 66, 10, 36, (hexc('#EADFC8'), hexc('#8D6B45')), OL, 2.5); c.restore()
    # wings: feathers fan
    for side in (-1, 1):
        for i in range(9):
            t = i / 8
            ang = math.radians(-70 + 150 * t) if side == -1 else math.radians(250 - 150 * t)
            # direction vector
            dx, dy = math.cos(ang), math.sin(ang)
            L = 112 - 18 * abs(t - 0.2) * 2
            bx, by = 128 + side * 22, 114
            ex, ey = bx + side * abs(dx) * L * 1.0, by + dy * L * 0.0 + (t - 0.1) * 96
            mx, my = (bx + ex) / 2, (by + ey) / 2
            rot = math.atan2(ey - by, ex - bx)
            ell(c, mx, my, math.hypot(ex - bx, ey - by) / 2, 13, (hexc('#9A7248') if t > 0.3 else hexc('#7B5530'), hexc('#4B3017')), OL, 2.6, rot=rot)
    # wing coverts
    for side in (-1, 1):
        ell(c, 128 + side * 44, 118, 40, 20, (hexc('#8A6038'), hexc('#4A2F16')), OL, 3.2, rot=side * 0.15)
        fur(c, 128 + side * 44, 118, 34, 15, 30, hexc('#B58A5A', 0.7), hexc('#33200E', 0.5), 12, 0 if side == 1 else math.pi, 0.25)
    # body
    ell(c, 128, 140, 28, 56, (hexc('#7F5A34'), hexc('#3D2813')), OL, 3.5)
    ell(c, 128, 190, 18, 18, hexc('#F7F1E3'), OL, 2.5)           # white tail base
    # head (bald eagle)
    ell(c, 128, 78, 24, 26, (hexc('#FFFFFF'), hexc('#D9D4CA')), OL, 3.5)
    poly(c, [(114, 56), (128, 22), (142, 56)], hexc('#FFC93A'), OL, 3.5)     # beak
    poly(c, [(120, 48), (128, 30), (136, 48)], hexc('#FFE483'))
    for x, sx in ((116, 1), (140, -1)):
        ell(c, x, 66, 7, 5.5, hexc('#FFD23A'), OL, 2); ell(c, x, 66, 2.6, 3, hexc('#0E0B0A'))
        c.set_source_rgba(*OL); c.set_line_width(3.2); c.move_to(x - 9 * sx, 58); c.line_to(x + 8 * sx, 62); c.stroke()
    return s

# ------------------------------------------------------------------ oil can
def oilcan():
    s, c = new(S, S)
    shadow(c, 134, 158, 74, 86, 0.30)
    c.save(); c.set_source(radial(c, 128, 130, 120, [(0, hexc('#FFC35A', 0.55)), (1, hexc('#FFC35A', 0))])); ell_path(c, 128, 130, 120, 120); c.fill(); c.restore()
    OL = hexc('#4A0E0C')
    rrect_path(c, 54, 64, 148, 170, 26); c.set_source(linear(54, 0, 202, 0, [(0, hexc('#F05A4A')), (0.55, hexc('#D12C28')), (1, hexc('#8E1414'))])); c.fill_preserve(); c.set_source_rgba(*OL); c.set_line_width(5); c.stroke()
    rrect_path(c, 64, 74, 128, 30, 12); c.set_source_rgba(*hexc('#FFFFFF', 0.22)); c.fill()
    rrect_path(c, 70, 130, 116, 86, 14); c.set_source_rgba(*hexc('#F6E3B4')); c.fill_preserve(); c.set_source_rgba(*OL); c.set_line_width(3); c.stroke()
    c.set_source(linear(0, 140, 0, 206, [(0, hexc('#FFD24A')), (1, hexc('#F08A12'))]))
    c.move_to(128, 138); c.curve_to(150, 168, 156, 180, 156, 188); c.curve_to(156, 204, 142, 208, 128, 208); c.curve_to(114, 208, 100, 204, 100, 188); c.curve_to(100, 180, 106, 168, 128, 138); c.close_path(); c.fill_preserve(); c.set_source_rgba(*OL); c.set_line_width(3); c.stroke()
    ell(c, 118, 184, 5, 8, hexc('#FFFFFF', 0.7), rot=0.3)
    # handle + nozzle
    c.set_source_rgba(*OL); c.set_line_width(14); c.set_line_cap(cairo.LINE_CAP_ROUND); c.move_to(80, 66); c.curve_to(80, 20, 126, 20, 126, 66); c.stroke()
    c.set_source_rgba(*hexc('#C9CED8')); c.set_line_width(7); c.move_to(80, 66); c.curve_to(80, 24, 126, 24, 126, 66); c.stroke()
    rrect_path(c, 150, 36, 46, 30, 8); c.set_source(linear(0, 36, 0, 66, [(0, hexc('#D7DBE3')), (1, hexc('#8A91A0'))])); c.fill_preserve(); c.set_source_rgba(*OL); c.set_line_width(3.5); c.stroke()
    return s

if __name__ == '__main__':
    for n, f in [('sheep', sheep), ('player', player), ('wolf', wolf), ('fox', fox), ('eagle', eagle), ('oilcan', oilcan)]:
        save(f(), OUT + n + '.png')
    print('ok')

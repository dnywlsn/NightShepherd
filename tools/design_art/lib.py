import cairocffi as cairo, math, random
import numpy as np

def hexc(h, a=1.0):
    h = h.lstrip('#')
    return (int(h[0:2], 16) / 255, int(h[2:4], 16) / 255, int(h[4:6], 16) / 255, a)

def new(w, h):
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, w, h)
    c = cairo.Context(s)
    c.set_antialias(cairo.ANTIALIAS_BEST)
    return s, c

def ell_path(c, cx, cy, rx, ry, rot=0):
    c.save(); c.translate(cx, cy); c.rotate(rot); c.scale(rx, ry); c.new_sub_path(); c.arc(0, 0, 1, 0, 2 * math.pi); c.restore()

def radial(c, cx, cy, r, stops, fx=None, fy=None):
    p = cairo.RadialGradient(fx if fx is not None else cx, fy if fy is not None else cy, 0, cx, cy, r)
    for off, col in stops: p.add_color_stop_rgba(off, *col)
    return p

def linear(x0, y0, x1, y1, stops):
    p = cairo.LinearGradient(x0, y0, x1, y1)
    for off, col in stops: p.add_color_stop_rgba(off, *col)
    return p

def ell(c, cx, cy, rx, ry, fill, line=None, lw=3, rot=0):
    """fill: color tuple or pattern builder (light, dark) -> shaded ellipse"""
    ell_path(c, cx, cy, rx, ry, rot)
    if isinstance(fill, tuple) and len(fill) == 2 and isinstance(fill[0], tuple):
        light, dark = fill
        c.set_source(radial(c, cx, cy, max(rx, ry) * 1.15, [(0, light), (1, dark)], cx - rx * 0.3, cy - ry * 0.35))
    else:
        c.set_source_rgba(*fill)
    if line:
        c.fill_preserve(); c.set_source_rgba(*line); c.set_line_width(lw); c.stroke()
    else:
        c.fill()

def poly(c, pts, fill, line=None, lw=3, smooth=False):
    c.move_to(*pts[0])
    for p in pts[1:]: c.line_to(*p)
    c.close_path()
    c.set_source_rgba(*fill)
    if line:
        c.fill_preserve(); c.set_source_rgba(*line); c.set_line_width(lw); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
    else:
        c.fill()

def rrect_path(c, x, y, w, h, r):
    c.new_sub_path()
    c.arc(x + w - r, y + r, r, -math.pi / 2, 0)
    c.arc(x + w - r, y + h - r, r, 0, math.pi / 2)
    c.arc(x + r, y + h - r, r, math.pi / 2, math.pi)
    c.arc(x + r, y + r, r, math.pi, 3 * math.pi / 2)
    c.close_path()

def shadow(c, cx, cy, rx, ry, a=0.30):
    c.save(); c.translate(cx, cy); c.scale(rx, ry)
    c.set_source(radial(c, 0, 0, 1, [(0, (0, 0, 0, a)), (0.7, (0, 0, 0, a * 0.8)), (1, (0, 0, 0, 0))]))
    c.new_sub_path(); c.arc(0, 0, 1, 0, 2 * math.pi); c.fill(); c.restore()

def save(s, path):
    s.write_to_png(path)

def to_np(s):
    w, h = s.get_width(), s.get_height()
    buf = np.frombuffer(s.get_data(), dtype=np.uint8).reshape(h, w, 4).copy()
    return buf  # BGRA premultiplied

def from_np(arr):
    h, w = arr.shape[:2]
    s = cairo.ImageSurface(cairo.FORMAT_ARGB32, w, h)
    s.flush()
    data = s.get_data()
    data[:] = arr.tobytes()
    s.mark_dirty()
    return s

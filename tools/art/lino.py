"""Tools for cutting CodeQuest's pictures the way a linocut is made.

A print is a few flat colour shapes with one dark "key block" printed on top. Light is never painted: it is
cut out of the key block with a gouge, so every highlight is a tapered groove that shows the colour below.
"""
import math
import random

from shapely import affinity
from shapely.geometry import LineString, MultiPolygon, Point, Polygon, box
from shapely.ops import unary_union

LIGHT = math.radians(225)  # the light comes from the upper left


def pts(text):
    """'10,20 30,40!' -> points; a ! marks a sharp corner."""
    out = []
    for token in text.split():
        corner = token.endswith("!")
        x, y = token.rstrip("!").split(",")
        out.append((float(x), float(y), corner))
    return out


def curve(points, closed=False, step=9):
    """A Catmull-Rom curve through the points that breaks at the corners."""
    n = len(points)
    out = []
    for i in range(n if closed else n - 1):
        p1, p2 = points[i], points[(i + 1) % n]
        p0 = points[i - 1] if closed or i > 0 else p1
        p3 = points[(i + 2) % n] if closed or i + 2 < n else p2
        if p1[2]:
            p0 = p1
        if p2[2]:
            p3 = p2
        for k in range(step):
            t = k / step
            a, b, c, d = -t**3 + 2 * t**2 - t, 3 * t**3 - 5 * t**2 + 2, -3 * t**3 + 4 * t**2 + t, t**3 - t**2
            out.append(tuple(0.5 * (a * p0[j] + b * p1[j] + c * p2[j] + d * p3[j]) for j in (0, 1)))
    if not closed:
        out.append(points[-1][:2])
    return out


def shape(text):
    return Polygon(curve(pts(text), closed=True)).buffer(0)


def path(text, step=9):
    return LineString(curve(pts(text), step=step))


def frame(line, t):
    """Point and unit tangent at fraction t of a line."""
    a = line.interpolate(max(0, t - 0.01), True)
    b = line.interpolate(min(1, t + 0.01), True)
    p = line.interpolate(t, True)
    d = math.hypot(b.x - a.x, b.y - a.y) or 1
    return p.x, p.y, (b.x - a.x) / d, (b.y - a.y) / d


def width_at(widths, t):
    i = min(int(t * (len(widths) - 1)), len(widths) - 2)
    f = t * (len(widths) - 1) - i
    f = f * f * (3 - 2 * f)
    return widths[i] * (1 - f) + widths[i + 1] * f


def tube(text, widths, n=40):
    line = path(text) if isinstance(text, str) else text
    left, right = [], []
    for i in range(n + 1):
        x, y, tx, ty = frame(line, i / n)
        w = width_at(widths, i / n) / 2
        left.append((x - ty * w, y + tx * w))
        right.append((x + ty * w, y - tx * w))
    return Polygon(left + right[::-1]).buffer(0)


def gouge(x0, y0, x1, y1, w, bend=0.0):
    """One push of the tool: goes in blunt, comes out as a point."""
    dx, dy = x1 - x0, y1 - y0
    length = math.hypot(dx, dy) or 1
    nx, ny = -dy / length, dx / length
    top, bottom = [], []
    for t, k in ((0, 0.35), (0.12, 0.85), (0.35, 1), (0.7, 0.62), (1, 0)):
        b = 4 * t * (1 - t) * bend
        cx, cy = x0 + dx * t + nx * b, y0 + dy * t + ny * b
        top.append((cx + nx * w * k / 2, cy + ny * w * k / 2))
        bottom.append((cx - nx * w * k / 2, cy - ny * w * k / 2))
    return Polygon(top + bottom[::-1]).buffer(0)


def cuts(text):
    """Hand-placed gouges: 'x0,y0>x1,y1:width:bend' separated by spaces."""
    out = []
    for token in text.split():
        ends, *rest = token.split(":")
        a, b = ends.split(">")
        out.append(gouge(*map(float, a.split(",")), *map(float, b.split(",")), *(map(float, rest or ["1.6"]))))
    return unary_union(out)


def ribs(text, widths, n, start=0.04, reach=0.55, w=1.8, side=1, t0=0.03, t1=0.97, seed=1, bend=0.12):
    """Gouges that run round a tube from its lit side, which is what makes it look round."""
    rnd = random.Random(seed)
    line = path(text) if isinstance(text, str) else text
    out = []
    for i in range(n):
        t = t0 + (t1 - t0) * (i + 0.5 + rnd.uniform(-0.18, 0.18)) / n
        x, y, tx, ty = frame(line, t)
        full = width_at(widths, t)
        nx, ny = -ty * side, tx * side
        a = full * (0.5 - start)
        b = full * (0.5 - reach * rnd.uniform(0.72, 1.12))
        out.append(gouge(x + nx * a, y + ny * a, x + nx * b, y + ny * b, w * rnd.uniform(0.75, 1.2), full * bend * side))
    return unary_union(out)


def hatch(area, angle, gap, w, length=(10, 22), seed=1, keep=1.0, bend=0.0, inset=0.0, fade=None):
    """Rows of gouges across an area. fade(x, y) -> 0..1 thins them out."""
    rnd = random.Random(seed)
    if inset:
        area = area.buffer(-inset)
    if area.is_empty:
        return area
    cx, cy = area.centroid.x, area.centroid.y
    size = math.hypot(area.bounds[2] - area.bounds[0], area.bounds[3] - area.bounds[1])
    ca, sa = math.cos(math.radians(angle)), math.sin(math.radians(angle))
    out = []
    v = -size / 2
    while v < size / 2:
        u = -size / 2 + rnd.uniform(0, length[1])
        while u < size / 2:
            span = rnd.uniform(*length)
            vv = v + rnd.uniform(-0.16, 0.16) * gap
            x0, y0 = cx + u * ca - vv * sa, cy + u * sa + vv * ca
            x1, y1 = x0 + span * ca, y0 + span * sa
            f = 1 if fade is None else max(0, min(1, fade((x0 + x1) / 2, (y0 + y1) / 2)))
            if rnd.random() < keep and f > 0.08 and area.contains(Point((x0 + x1) / 2, (y0 + y1) / 2)):
                out.append(gouge(x0, y0, x1, y1, w * f * rnd.uniform(0.8, 1.2), bend * rnd.uniform(0.6, 1.3)))
            u += span + rnd.uniform(0.25, 0.7) * length[0]
        v += gap
    return unary_union(out).intersection(area) if out else Polygon()


def contour(area, t=1.5, lean=0.8):
    """A cut outline: thin where the light hits, heavy underneath."""
    return area.difference(affinity.translate(area.buffer(-t), -lean, -lean))


def shift(g, x, y):
    return affinity.translate(g, x, y)


def scale(g, k, ky=None, origin=(0, 0)):
    return affinity.scale(g, k, ky if ky is not None else k, origin=origin)


def turn(g, angle, origin="center"):
    return affinity.rotate(g, angle, origin=origin)


def flip(g, x):
    return affinity.scale(g, -1, 1, origin=(x, 0))


def join(*gs):
    return unary_union([g for g in gs if g is not None and not g.is_empty])


def d(g, tol=0.12, digits=1, least=0.35):
    """Path data for a shape."""
    g = g.simplify(tol)
    polys = [g] if isinstance(g, Polygon) else [p for p in getattr(g, "geoms", []) if isinstance(p, Polygon)]
    out = []

    def num(v):
        s = f"{v:.{digits}f}".rstrip("0").rstrip(".") if digits else f"{v:.0f}"
        return "0" if s in ("-0", "") else s

    for p in polys:
        if p.area < least:
            continue
        for ring in [p.exterior, *p.interiors]:
            if Polygon(ring).area < least:
                continue
            c = list(ring.coords)[:-1]
            px, py = round(c[0][0], digits), round(c[0][1], digits)
            s = f"M{num(px)} {num(py)}l"
            parts = []
            for x, y in c[1:]:
                x, y = round(x, digits), round(y, digits)
                if x == px and y == py:
                    continue
                parts.append(f"{num(x - px)} {num(y - py)}".replace(" -", "-"))
                px, py = x, y
            out.append(s + " ".join(parts).replace(" -", "-") + "z")
    return "".join(out)


class Print:
    """Colour shapes in order, then the key block."""

    def __init__(self, name, w, h):
        self.name, self.w, self.h, self.layers = name, w, h, []

    def ink(self, fill, *gs, slip=(0, 0), tol=0.12, digits=1, least=0.35):
        g = join(*gs)
        if slip != (0, 0):
            g = shift(g, *slip)
        self.layers.append((fill, d(g, tol, digits, least)))
        return self

    def symbol(self):
        body = "".join(f'<path fill="{f}" d="{p}"/>' for f, p in self.layers if p)
        return f'<symbol id="{self.name}" viewBox="0 0 {self.w} {self.h}">{body}</symbol>'

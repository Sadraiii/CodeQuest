"""Flat cut shapes for CodeQuest's drawings.

A drawing is a few big flat pieces with at most one darker tone and no outlines. Points are written as text:
'10,20 30,40!' is a curve through the points, and a ! makes that point a corner.
"""
import math

from shapely import affinity
from shapely.geometry import LineString, Point, Polygon, box
from shapely.ops import substring, unary_union

INK = "#2b2140"            # pupils, and dark parts that never touch the page
VEST = "var(--vest)"       # dark parts that do touch the page: lighter in the dark theme
GOLD, GOLD_DARK = "#f2a93b", "#d9872a"
CLAW, TONGUE, WHITE, CREAM = "#c9a87c", "#ee6a5f", "#fffdf7", "#f6d9b0"


def pts(text):
    out = []
    for token in text.split():
        x, y = token.rstrip("!").split(",")
        out.append((float(x), float(y), token.endswith("!")))
    return out


def curve(points, closed=False, step=9):
    """A Catmull-Rom curve through the points that breaks at the corners."""
    n, out = len(points), []
    for i in range(n if closed else n - 1):
        p1, p2 = points[i], points[(i + 1) % n]
        p0 = points[i - 1] if closed or i > 0 else p1
        p3 = points[(i + 2) % n] if closed or i + 2 < n else p2
        p0, p3 = (p1 if p1[2] else p0), (p2 if p2[2] else p3)
        for k in range(step):
            t = k / step
            a, b, c, e = -t**3 + 2 * t**2 - t, 3 * t**3 - 5 * t**2 + 2, -3 * t**3 + 4 * t**2 + t, t**3 - t**2
            out.append(tuple(0.5 * (a * p0[j] + b * p1[j] + c * p2[j] + e * p3[j]) for j in (0, 1)))
    if not closed:
        out.append(points[-1][:2])
    return out


def shape(text):
    return Polygon(curve(pts(text), closed=True)).buffer(0)


def poly(text):
    return Polygon([p[:2] for p in pts(text)]).buffer(0)


def path(text, step=9):
    return LineString(curve(pts(text), step=step))


def frame(line, t):
    """Point and unit tangent at fraction t of a line."""
    a, b = line.interpolate(max(0, t - 0.01), True), line.interpolate(min(1, t + 0.01), True)
    p, d = line.interpolate(t, True), math.hypot(b.x - a.x, b.y - a.y) or 1
    return p.x, p.y, (b.x - a.x) / d, (b.y - a.y) / d


def tube(text, widths, n=50, caps=False):
    """A limb, a tail or a tunnel: a curve with a width that changes along it."""
    line = path(text) if isinstance(text, str) else text
    left, right = [], []
    for i in range(n + 1):
        x, y, tx, ty = frame(line, i / n)
        k = min(int(i / n * (len(widths) - 1)), len(widths) - 2)
        f = i / n * (len(widths) - 1) - k
        f = f * f * (3 - 2 * f)
        w = (widths[k] * (1 - f) + widths[k + 1] * f) / 2
        left.append((x - ty * w, y + tx * w))
        right.append((x + ty * w, y - tx * w))
    body = Polygon(left + right[::-1]).buffer(0)
    if caps:
        ends = list(line.coords)
        body = unary_union([body, dot(*ends[0], widths[0] / 2), dot(*ends[-1], widths[-1] / 2)])
    return body


def dot(x, y, r, ry=None):
    return affinity.scale(Point(x, y).buffer(r, quad_segs=24), 1, (ry or r) / r, origin=(x, y))


def move(g, x=0, y=0, k=1, angle=0):
    return affinity.translate(affinity.rotate(affinity.scale(g, k, k, origin=(0, 0)), angle, origin=(0, 0)), x, y)


def turn(g, angle, origin="center"):
    return affinity.rotate(g, angle, origin=origin)


def join(*gs):
    return unary_union([g for g in gs if g is not None and not g.is_empty])


def data(g, tol=0.06, digits=1, least=0.35):
    """Path data for a shape, with relative steps to keep it short."""
    g = g.simplify(tol)
    polys = [g] if isinstance(g, Polygon) else [p for p in getattr(g, "geoms", []) if isinstance(p, Polygon)]

    def num(v):
        s = f"{v:.{digits}f}".rstrip("0").rstrip(".") if digits else f"{v:.0f}"
        s = s.replace("-0.", "-.") if s.startswith("-0.") else s[1:] if s.startswith("0.") else s
        return "0" if s in ("-0", "", "-") else s

    out = []
    for p in polys:
        for ring in [p.exterior, *p.interiors]:
            if Polygon(ring).area < least:
                continue
            c = [(round(x, digits), round(y, digits)) for x, y in list(ring.coords)[:-1]]
            (px, py), steps = c[0], []
            for x, y in c[1:]:
                if (x, y) != (px, py):
                    steps.append(f"{num(x - px)} {num(y - py)}")
                    px, py = x, y
            out.append(f"M{num(c[0][0])} {num(c[0][1])}l" + " ".join(steps).replace(" -", "-") + "z")
    return "".join(out)


def P(fill, *gs, tol=0.06, digits=1, extra=""):
    d = data(join(*gs), tol, digits)
    return f'<path fill="{fill}"{extra} d="{d}"/>' if d else ""


def shade(x, y, rx, ry=6):
    """The spot of shade a figure stands on."""
    return f'<ellipse cx="{x}" cy="{y}" rx="{rx}" ry="{ry}" fill="#000" opacity=".13"/>'


def eye(x, y, state="open", look=(2.5, 1), r=9.5, lid=GOLD_DARK):
    """One eye. look moves the pupil, so everyone is looking at something."""
    if state == "shut":
        return P(INK, tube(f"{x - r},{y - 1} {x},{y + 5} {x + r},{y - 1}", [3, 4.4, 3], 16))
    if state == "happy":
        return P(INK, tube(f"{x - r},{y + 4} {x},{y - 6} {x + r},{y + 4}", [3, 4.6, 3], 16))
    out = f'<circle cx="{x}" cy="{y}" r="{r}" fill="{WHITE}"/>'
    out += P(INK, dot(x + look[0], y + look[1], r * 0.55).intersection(dot(x, y, r)))
    if state == "lid":
        out += P(lid, dot(x, y, r + 0.6).intersection(turn(box(x - 20, y - 24, x + 20, y - 1.5), 8, origin=(x, y))))
    return out


def text(x, y, s, size, fill, angle=0, anchor="middle"):
    """Code written on something, in the code font."""
    s = s.replace("<", "&lt;")
    return f'<text x="{x}" y="{y}" transform="rotate({angle} {x} {y})" text-anchor="{anchor}" font-family="IBM Plex Mono" font-weight="700" font-size="{size}" fill="{fill}">{s}</text>'


def symbol(name, viewbox, body):
    return f'<symbol id="{name}" viewBox="{viewbox}">\n{body}\n</symbol>'

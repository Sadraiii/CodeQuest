"""Lint, the anteater who eats bugs: CodeQuest's helper. Every pose is the same parts on new paths."""
from shapes import *

G, GD = GOLD, GOLD_DARK


def arm(route, far=False):
    line = path(route)
    x, y, tx, ty = frame(line, 0.98)
    side, claws = (-1 if far else 1), []
    for spread, reach in ((-34, 15), (0, 21), (34, 15)):
        t = math.radians(spread) + math.atan2(ty, tx)
        ux, uy = math.cos(t), math.sin(t)
        x0, y0 = x + ux * 6, y + uy * 6
        mid = (x0 + ux * reach * .6 - uy * 3 * side, y0 + uy * reach * .6 + ux * 3 * side)
        end = (x0 + ux * reach + uy * side, y0 + uy * reach - ux * side)
        claws.append(tube(f"{x0},{y0} {mid[0]},{mid[1]} {end[0]},{end[1]}", [9, 7.5, 3], 12).buffer(.8))
    body = join(tube(route, [25, 22, 21]).buffer(1), dot(x, y, 11.5), dot(*line.coords[0], 13))
    return P(CLAW, *claws) + P(GD if far else G, body)


def head_parts(head, widths, at, ear, state, look, brow, tongue):
    (ex, ey), line = ear, path(head)
    skull = join(tube(head, widths, 60).buffer(3), dot(*at, 24))
    x, y, tx, ty = frame(line, .985)
    tip = join(substring(line, .9, 1, normalized=True).buffer(30, cap_style="flat"),
               turn(box(x - .5, y - 30, x + 30, y + 30), math.degrees(math.atan2(ty, tx)), origin=(x, y)))
    out = P(TONGUE, tube(tongue, [7, 5.5, 5.5, 6.5], 40).buffer(.5)) if tongue else ""
    out += P(GD, dot(ex + 19, ey - 5, 12.5, 13.5)) + P(G, skull) + P(G, dot(ex, ey, 14, 15)) + P(INK, dot(ex + 1, ey + 1, 7.5, 8.5))
    out += P(VEST, skull.buffer(.5).intersection(tip), dot(x + tx * 2, y + ty * 2, 11))
    out += eye(*at, state, look)
    return out + (P(INK, tube(brow, [3, 5, 3.4], 16)) if brow else "")


def bug(x, y, k=1, angle=0):
    return (f'<g transform="translate({x} {y}) rotate({angle}) scale({k})"><path d="M-9-5l-6-4M-9 2h-7M-8 8l-6 5M9-5l6-4M9 2h7M8 8l6 5" '
            f'stroke="{VEST}" stroke-width="2.4" stroke-linecap="round"/><circle r="6" cy="-12" fill="{VEST}"/>'
            f'<ellipse rx="10" ry="11" cy="2" fill="#7b4fd0"/><path d="M0-9V13" stroke="{INK}" stroke-width="2"/></g>')


def lint(head="76,66 112,60 152,72 194,92", widths=(48, 54, 29, 16), at=(117, 57), state="open", look=(2.5, 1), brow=None,
         tail="92,212 46,230 8,208 4,164 30,142 46,158 36,172", wrapped=False, near="100,124 108,154 128,164",
         far="106,120 156,136 176,150", ear=(80, 38), tongue=None, extra="", shadow=True,
         body="60,96 80,74 122,84 138,112 154,162 152,206 136,232! 74,232! 56,206 54,160 56,122"):
    out = shade(112, 238, 76) if shadow else ""
    t = tube(tail, [46, 38, 28, 20, 14, 11], 70).buffer(1.5)
    ends = list(path(tail).coords)
    t = join(t, dot(*ends[-1], 7), dot(*ends[0], 24))
    trunk = shape(body)
    vest = shape("48,132! 80,143 112,140 148,124! 164,150 156,196 120,206 80,206 48,194").intersection(trunk)
    out += ("" if wrapped else P(G, t)) + arm(far, True) + P(G, trunk) + P(VEST, vest)
    for x, tone in ((140, GD), (98, G)):
        claws = join(*[tube(f"{x + 12 + k * 8},228 {x + 22 + k * 8},237", [10, 5], 8).buffer(.6) for k in range(3)])
        out += P(CLAW, claws.intersection(box(0, 0, 300, 238)))
        out += P(tone, shape(f"{x - 24},238! {x - 22},218 {x - 2},209 {x + 16},217 {x + 22},238!"))
    if wrapped:
        out += P(GD, t)
    return out + head_parts(head, widths, at, ear, state, look, brow, tongue) + arm(near) + extra


JUMP = shade(112, 238, 46, 5) + '<g transform="translate(0 -17)">' + lint(
    head="80,72 112,58 148,50 188,34", at=(114, 54), ear=(74, 46), state="happy", near="96,120 58,100 40,54",
    far="106,118 152,112 184,98 200,62", shadow=False) + "</g>"

POSES = {
    # name: (viewBox, drawing)
    "lint": ("-8 14 224 239", lint()),
    "lint-point": ("-8 14 252 239", lint(
        head="92,72 130,58 172,62 214,80", at=(132, 58), ear=(94, 42), look=(4, 1), near="106,122 112,152 132,162", far="106,118 166,120 196,132")),
    "lint-hint": ("-8 14 252 239", lint(
        head="92,72 128,68 164,92 192,128", at=(132, 67), ear=(94, 46), look=(3, 4), tongue="192,130 204,154 200,178 212,196",
        near="106,122 100,150 116,166", far="106,118 160,150 156,176", extra=bug(214, 206, .9, 20))),
    "lint-cheer": ("-8 -4 236 250", JUMP),
    "lint-think": ("-8 14 224 239", lint(
        head="78,64 116,62 148,84 164,120", at=(116, 62), look=(-1, 4), brow="104,45 116,42 128,49",
        near="104,124 138,152 150,128", far="106,118 150,150 140,172")),
    "lint-brave": ("-22 -2 274 255", lint(
        head="84,46 118,38 156,46 200,64", at=(122, 37), ear=(82, 20), look=(4, 2), brow="107,21 121,24 136,33",
        near="92,102 48,104 2,98", far="106,102 150,102 190,102 230,96",
        body="62,82 86,58 122,64 142,104 156,162 152,206 136,232! 74,232! 56,206 54,160 54,116")),
    "lint-rest": ("34 60 196 190", lint(
        head="84,112 118,104 154,130 176,184", at=(122, 112), ear=(80, 88), state="shut", near="98,146 106,172 126,184", far="110,146 136,170 150,184",
        body="58,128 80,106 116,110 140,136 156,170 156,206 140,232! 70,232! 50,208 48,170", tail="78,212 124,220 186,222 218,200 206,178 192,188", wrapped=True)),
    # Only the head, for small sizes
    "lint-head": ("58 14 152 100", head_parts("76,66 112,60 152,72 194,92", (48, 54, 29, 16), (117, 57), (80, 38), "open", (2.5, 1), None, None)),
}

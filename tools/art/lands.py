"""The regions, 1200 by 520. Colours are the region's CSS tokens, so each print has a day and a night edition."""
from lino import *

SKY, SUN, FAR, MID, NEAR, NEAR2, ROAD, POP = (f"var(--{n})" for n in ("sky", "sun", "far", "mid", "near", "near2", "road", "pop"))
KEY = "var(--key,#1b1613)"
GLOW = "var(--glow)"


def road_y(x):
    return 418 + 24 * math.sin(x / 1200 * 2 * math.pi * 1.4 + 0.6)


def rings(x, y, r0, r1, gap, w, seed=1, area=box(0, 0, 1200, 520)):
    """Broken circles of light around a sun, cut in short curved pushes."""
    rnd = random.Random(seed)
    out = []
    r = r0
    while r < r1:
        a = rnd.uniform(0, 6)
        end = a + 2 * math.pi
        while a < end:
            span = rnd.uniform(34, 96) / r
            fade = 1 - (r - r0) / (r1 - r0) * .75
            if rnd.random() < .35 + .6 * fade:
                x0, y0, x1, y1 = x + math.cos(a) * r, y + math.sin(a) * r, x + math.cos(a + span) * r, y + math.sin(a + span) * r
                out.append(gouge(x0, y0, x1, y1, w * fade * rnd.uniform(.75, 1.25), -r * (1 - math.cos(span / 2)) * 1))
            a += span + rnd.uniform(9, 22) / r
        r += gap * rnd.uniform(.85, 1.2)
    return join(*out).intersection(area)


def ground(top, bottom=530):
    return Polygon([*curve(pts(top)), (1210, bottom), (-10, bottom)]).buffer(0)


def rays(x, y, r0, r1, n, w, seed=1, a0=0, a1=360, area=box(0, 0, 1200, 520)):
    rnd = random.Random(seed)
    out = []
    for i in range(n):
        a = math.radians(a0 + (a1 - a0) * (i + rnd.uniform(-.25, .25)) / n)
        s, e = r0 * rnd.uniform(1, 1.12), r1 * rnd.uniform(.55, 1)
        out.append(gouge(x + math.cos(a) * s, y + math.sin(a) * s, x + math.cos(a) * e, y + math.sin(a) * e, w * rnd.uniform(.7, 1.3)))
    return join(*out).intersection(area)


def spruce(x, base, h, spread, tiers, seed, lean=0.0):
    """A spruce with its own ragged boughs. Returns the tree and the light cut into it."""
    rnd = random.Random(seed)
    left, right, light = [], [], []
    for i in range(tiers):
        t = (i + 1) / tiers
        y = base - h + h * .9 * t ** 1.08
        half = spread * (.16 + .84 * t) * rnd.uniform(.78, 1.16)
        half2 = spread * (.16 + .84 * t) * rnd.uniform(.78, 1.16)
        cx = x + lean * (1 - t)
        droop = h / tiers * rnd.uniform(.1, .32)
        left += [(cx - half * .34, y - h / tiers * .5), (cx - half, y + droop), (cx - half * .62, y + droop * .4)]
        right += [(cx + half2 * .34, y - h / tiers * .5), (cx + half2, y + droop * .8), (cx + half2 * .6, y + droop * .3)]
        for k in range(2 + int(half / 9)):
            u = rnd.uniform(.12, .82)
            light.append(gouge(cx - half * u * .55, y - h / tiers * (.42 - .1 * u), cx - half * (u + .14), y + droop * (u - .1), rnd.uniform(2.2, 4.2) * h / 200, -2))
        if half2 > 16:
            u = rnd.uniform(.3, .7)
            light.append(gouge(cx + half2 * u * .5, y - h / tiers * .3, cx + half2 * (u + .1), y + droop * u, 2 * h / 200, 2))
    tip = (x + lean, base - h * 1.03)
    crown = Polygon([tip, *right, (x + spread * .1, base - h * .08), (x + spread * .1, base), (x - spread * .1, base), (x - spread * .1, base - h * .08), *left[::-1]]).buffer(0)
    return crown, join(*light).intersection(crown.buffer(-.6))


def trunk(spine, widths, seed):
    """An old trunk running off the top of the picture."""
    rnd = random.Random(seed)
    line = path(spine)
    body = tube(spine, widths)
    light = []
    for i in range(46):
        t = rnd.uniform(.0, .93)
        x, y, tx, ty = frame(line, t)
        w = width_at(widths, t)
        off = rnd.betavariate(1.2, 2.2) - .5
        run = rnd.uniform(26, 74)
        light.append(gouge(x - ty * w * -off, y + tx * w * -off, x - ty * w * -off + tx * run, y + tx * w * -off + ty * run, rnd.uniform(2.4, 5.6) * (1 - .5 * (off + .5)), rnd.uniform(-3, 3)))
    return body, join(*light).intersection(body.buffer(-2.5))


def road(p, y0=0, w=24):
    top = [(x, road_y(x) - w * .52 + 2 * math.sin(x / 37)) for x in range(-10, 1220, 14)]
    low = [(x, road_y(x) + w * .62 + 2.4 * math.sin(x / 53 + 1)) for x in range(-10, 1220, 14)]
    band = Polygon(top + low[::-1])
    p.ink(ROAD, band, tol=.5, digits=0)
    edge = Polygon(low + [(x, y + 5 + 2.6 * math.sin(x / 29)) for x, y in low[::-1]]).buffer(0)
    pebbles = hatch(band, 4, 9, 2.2, (6, 13), seed=8, keep=.2, inset=4)
    return band, join(edge, pebbles)


def python():
    p = Print("land-python", 1200, 520)
    whole = box(0, 0, 1200, 520)
    sx, sy = 742, 150
    sun = shape("742,84 790,97 812,146 795,199 744,217 694,200 675,152 694,100")
    p.ink(SKY, whole)
    p.ink(GLOW, rings(sx, sy, 88, 620, 21, 8, seed=4), tol=.5, digits=0)
    p.ink(SUN, sun, slip=(3, 2), tol=.4)
    hills = ground("-10,322 120,296 250,312 380,344! 470,318 600,288 720,300 860,262 1000,274 1210,236")
    p.ink(FAR, hills, tol=.5, digits=0)
    wood = ground("-10,372 160,352 330,372 520,360 700,338 900,344 1210,318")
    p.ink(MID, wood, tol=.5, digits=0)
    floor = ground("-10,398 200,392 420,404 640,384 860,372 1210,380")
    p.ink(NEAR, floor, tol=.5, digits=0)

    # Distant wood: one long ragged silhouette with a gap where the light comes through
    back = []
    rnd = random.Random(21)
    x = 470
    while x < 1230:
        if not 655 < x < 800:
            back.append(spruce(x, 366 - (x - 470) * .03, rnd.uniform(70, 150) * (1 + (x - 470) / 1500), rnd.uniform(17, 30), rnd.randint(5, 7), int(x), rnd.uniform(-5, 5)))
        x += rnd.choice([18, 26, 31, 47])
    trees = [(58, 398, 214, 44, 8, 3, 6), (104, 402, 128, 31, 6, 4, -4), (400, 396, 92, 24, 5, 9, 3), (606, 392, 208, 45, 8, 12, -8), (660, 396, 118, 32, 6, 14, 5), (846, 388, 262, 56, 9, 15, 9)]
    front = [spruce(*t) for t in trees]
    trunks = [trunk("944,-20 936,120 950,250 934,394", [52, 58, 62, 100], 2), trunk("1078,-20 1092,140 1080,260 1104,398", [86, 82, 96, 150], 5), trunk("1186,-20 1178,160 1196,300 1184,392", [40, 46, 48, 78], 7)]
    boughs = [tube("936,96 902,84 872,96 846,88", [17, 12, 8, 2]), tube("958,170 990,148 1014,152 1034,132", [15, 11, 7, 2]), tube("1062,70 1030,50 1006,58 984,34", [22, 15, 9, 2]), tube("884,90 872,70 876,54", [6, 4, 1])]
    band, edge = road(p)
    grass = hatch(floor.difference(band.buffer(9)), -72, 15, 3.4, (9, 20), seed=3, keep=.5, bend=1.5, fade=lambda x, y: .45 + (y - 380) / 150)
    under = ground("-10,478 140,466 330,494 560,480 760,498 980,470 1210,488")
    blades = hatch(under, -78, 12, 5, (16, 34), seed=11, keep=.62, bend=3, inset=2)
    ferns = []
    for fx, fy, k, seed in ((214, 500, 1, 1), (262, 512, .8, 2), (700, 512, 1.1, 3), (1010, 498, 1, 4), (478, 512, .7, 5), (968, 404, .62, 6), (930, 402, .5, 7), (1064, 412, .66, 8), (1128, 408, .55, 9), (1180, 402, .5, 10)):
        rnd = random.Random(seed)
        for a in (-150, -122, -96, -68, -38):
            a = math.radians(a + rnd.uniform(-9, 9)); n = 66 * k * rnd.uniform(.8, 1.15)
            ferns.append(gouge(fx, fy, fx + math.cos(a) * n, fy + math.sin(a) * n, 13 * k, 7 if math.cos(a) < 0 else -7))
    key = join(edge, *[t.difference(c) for t, c in back + front], *[t.difference(c) for t, c in trunks], *[b.difference(contour(b, 2.4, -.9)) for b in boughs],
               grass, under.difference(blades), *ferns, contour(sun, 3, 1.6))
    hollow = shape("1078,196 1096,190 1106,212 1098,240 1080,238 1070,216")
    eyes = join(shape("1078,213! 1084,209 1087,215 1081,218!"), shape("1092,212! 1098,209 1100,215 1094,217!"))
    key = join(key.difference(contour(hollow.buffer(4), 3.4, 1)), hollow).difference(eyes)
    p.ink(KEY, key.difference(band.intersection(box(0, 300, 1200, 520)).buffer(-1)).intersection(whole), tol=.45, digits=0, least=3)
    p.ink(KEY, edge, tol=.45, digits=0, least=3)
    p.ink("var(--lit)", eyes)
    return p


LANDS = [python]

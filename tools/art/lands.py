"""The regions. The ground line runs near y = 330, the sky is above it and the soil below.

Colours are the region's tokens in app.css, so each land has a day and a night. Buildings keep to the right half:
words stand on the sky to the left.
"""
from math import cos, pi, sin

from shapes import *

W = 1200


def ground(f):
    return [(x, f(x)) for x in range(-20, W + 21, 12)]


def earth(f, grass=6):
    line = ground(f)
    return P("var(--soil)", Polygon(line + [(W + 20, 530), (-20, 530)]), digits=0) + P("var(--grass)", LineString(line).buffer(grass), digits=0)


def hill(text, fill="var(--hills)"):
    return P(fill, shape(text + f" {W + 20},400! -20,400!"), digits=0, tol=.4)


def tree(x, y, k, tone, kind):
    m = lambda *g: [move(s, x, y, k) for s in g]
    bark = "var(--bark)"
    if kind == "round":
        out = P(bark, *m(tube("0,6 6,-60 -4,-120", [18, 12, 8], 14))) + P(tone, *m(shape("-46,-60! -54,-118 -12,-176 44,-142 56,-70! 6,-46")))
        out += P(bark, *m(tube("2,-50 0,-90 -4,-124", [11, 7, 3], 12), tube("0,-82 16,-98 24,-114", [6, 5, 2], 10)))
    elif kind == "umbrella":
        out = P(bark, *m(tube("0,6 -8,-50 4,-90", [16, 12, 9], 14))) + P(tone, *m(shape("-62,-78! -40,-116 0,-124 34,-108 48,-78!"), shape("-30,-120! -8,-158 26,-160 58,-120!")))
        out += P(bark, *m(tube("-2,-76 14,-100 12,-140", [8, 6, 3], 12)))
    else:
        out = P(bark, *m(tube("0,6 10,-60 -2,-130 14,-190", [15, 12, 9, 4], 20)))
        out += P(tone, *m(*[shape(t) for t in ("-44,-88! -30,-108 0,-104!", "4,-120! 24,-138 48,-114!", "-34,-142! -18,-164 6,-154!", "6,-168! 16,-206 38,-176!")]))
    return P("var(--dug)", *m(tube("0,0 -14,24 -34,34", [13, 8, 3], 10), tube("0,0 6,30 2,58", [12, 8, 3], 10), tube("2,0 20,20 44,24", [12, 7, 3], 10))) + out


def cloud(x, y, k):
    return P("var(--cloud)", move(shape("0,30! 8,10 34,14 54,-8 88,4 104,18 132,30!"), x, y, k))


def python():
    """Serpent Woods: the hills in the back are a snake that has been asleep for a very long time."""
    g = lambda x: 330 + 9 * sin(x / 150) + 5 * sin(x / 61)
    out = hill("-20,330! 120,300 300,318 520,270 700,244 880,262 1060,222 1220,236!")
    snake = tube("470,350 560,262 650,250 730,300 800,340 870,300 930,214 1000,170 1066,196", [30, 46, 50, 46, 40, 46, 46, 42, 54], 90, caps=True)
    out += P("var(--b)", snake) + P("var(--a)", *[move(poly("0,-9 9,0 0,9 -9,0"), *t) for t in ((556, 270, 1.1), (600, 252, 1.3), (650, 251, 1.3), (698, 275, 1.1), (874, 296, 1.1), (902, 254, 1.3), (938, 208, 1.3), (978, 178, 1.2))])
    out += eye(1064, 184, "shut", r=9) + P("var(--accent2)", tube("1090,206 1108,214 1122,206", [4, 3, 3], 12))
    for x, k, tone, kind in ((560, .62, "var(--a)", "round"), (742, .95, "var(--a)", "umbrella"), (858, 1, "var(--b)", "round"), (1000, .6, "var(--a)", "tall"), (1192, .9, "var(--a)", "round")):
        out += tree(x, g(x), k, tone, kind)
    return out + earth(g)


def csharp():
    """Sharp Citadel, seen from below: nothing gets in without a type."""
    g = lambda x: 334 - 34 * max(0, sin((x - 520) / 220)) if 520 < x < 1211 else 334 + 5 * sin(x / 70)
    out = P("var(--sun)", dot(640, 118, 38)) + hill("-20,340! 140,296! 260,330! 420,268! 560,326! 700,280! 900,320! 1220,250!")
    tower = lambda x, y, w, h, roof: P("var(--a)", poly(f"{x},{y} {x + w},{y - 6} {x + w + 3},340 {x - 3},340")) + P("var(--b)", poly(f"{x + w * .6},{y - 3} {x + w},{y - 6} {x + w + 3},340 {x + w * .62},340")) + P("var(--accent2)", poly(f"{x - 8},{y + 2} {x + w * .7},{y - roof} {x + w + 9},{y - 6}")) + P("var(--lit)", poly(f"{x + w * .24},{y + 26} {x + w * .46},{y + 24} {x + w * .46},{y + 50} {x + w * .24},{y + 50}"))
    out += tower(716, 220, 52, 0, 74) + tower(1056, 206, 58, 0, 90) + tower(800, 150, 62, 0, 104) + tower(962, 128, 66, 0, 112)
    out += P("var(--b)", poly("700,262 1130,246 1136,340 696,340")) + P("var(--a)", *[poly(f"{x},{262 - (x - 700) * .037} {x + 26},{261 - (x - 700) * .037} {x + 26},{242 - (x - 700) * .037} {x},{243 - (x - 700) * .037}") for x in range(702, 1120, 46)])
    out += P("var(--dug)", shape("880,340! 880,276! 908,246 936,274! 936,340!")) + P("var(--lit)", *[box(x, 262, x + 4, 340) for x in (892, 906, 920)], box(882, 284, 935, 288), box(882, 306, 935, 310))
    return out + earth(g)


def blazor():
    """Ember Forge: a mountain with a chimney, and the fire is on."""
    g = lambda x: 332 + 7 * sin(x / 96)
    out = hill("-20,338! 200,306 420,322 640,290 1220,300!")
    out += P("var(--a)", poly("560,340 742,196 800,186 902,78 936,92 978,74 1016,96 1106,232 1150,250 1220,340")) + P("var(--b)", poly("978,74 1016,96 1106,232 1150,250 1220,340 960,340 1004,220 968,150"))
    out += P("var(--accent2)", shape("902,78! 936,92! 978,74! 984,96 958,128! 968,190 930,250 948,340! 902,340! 896,262 926,196 912,132"))
    out += P("var(--smoke)", dot(946, 40, 30), dot(986, 14, 38), dot(1040, 0, 34))
    out += P("var(--dug)", poly("690,258 806,250 812,340 684,340")) + P("var(--b)", poly("676,262 746,214 822,252")) + P("var(--dug)", poly("772,234 772,176 796,174 796,248")) + P("var(--lit)", shape("724,340! 724,300! 748,280 772,300! 772,340!")) + P("var(--accent2)", poly("768,176 768,166 800,164 800,174"))
    out += P("var(--dug)", poly("600,304 660,302 650,314 638,318 638,328 654,340 606,340 620,328 620,318 604,314"))
    return out + earth(g)


def rest_apis():
    """Gateway Plains: a very low horizon and one gate after another."""
    g = lambda x: 338 + 4 * sin(x / 130)
    out = P("var(--sun)", dot(1044, 96, 44)) + cloud(560, 86, 1) + cloud(840, 40, 1.35) + cloud(1010, 176, .8)
    out += P("var(--hills)", poly("500,340 520,292 640,288 668,340"), poly("940,340 966,268 1080,264 1090,296 1150,294 1180,340")) + P("var(--grass)", poly("-20,322 1220,318 1220,360 -20,360"))
    for x, k in ((640, .5), (742, .72), (890, 1.05), (1096, 1.5)):
        gate = lambda t: move(poly(t), x, 340, k)
        out += P("var(--a)", gate("-46,0 -42,-112 -24,-112 -24,0"), gate("24,0 24,-112 42,-112 46,0")) + P("var(--b)", gate("34,0 34,-112 42,-112 46,0"), gate("-34,0 -33,-112 -24,-112 -24,0")) + P("var(--accent2)", gate("-58,-110 -50,-134 52,-138 60,-112"))
    for x, y, k in ((700, 190, 1), (790, 150, .8), (980, 210, 1.1)):  # letters on their way through
        out += P("var(--letter)", move(poly("-16,-10 16,-10 16,10 -16,10"), x, y, k, -10)) + f'<path d="M{x - 15 * k} {y - 6 * k}L{x} {y + 2 * k}L{x + 14 * k} {y - 11 * k}" fill="none" stroke="var(--dug)" stroke-width="2"/>'
    return out + earth(g)


def cybersecurity():
    """Lantern Keep: the way in is a causeway, and all three gates on it ask who you are."""
    g = lambda x: 330 + 5 * sin(x / 88) if x < 560 else 330 + 26 * min(1, (x - 560) / 60) if x < 900 else 356 - 36 * min(1, (x - 900) / 50)
    stars = [(560, 60), (640, 130), (720, 44), (860, 26), (800, 176), (1130, 60), (1168, 150), (610, 210), (500, 110)]
    out = P("var(--star)", *[move(poly("0,-6 1.6,-1.6 6,0 1.6,1.6 0,6 -1.6,1.6 -6,0 -1.6,-1.6"), x, y, 1 + i % 3 * .35) for i, (x, y) in enumerate(stars)])
    out += P("var(--beam)", poly("1010,96 520,20 520,150"))
    out += P("var(--sea)", box(-20, 292, 1220, 400)) + P("var(--foam)", *[poly(f"{x},{y} {x + w},{y - 1} {x + w - 8},{y + 3} {x + 6},{y + 3}") for x, y, w in ((590, 306, 60), (700, 318, 80), (820, 300, 50), (640, 334, 90), (780, 342, 70), (1130, 312, 60))])
    out += P("var(--b)", poly("560,326 960,316 960,330 560,340"), *[poly(f"{x},330 {x + 14},330 {x + 16},372 {x - 2},372") for x in (610, 700, 790, 880)])
    for x in (640, 738, 836):
        out += P("var(--a)", poly(f"{x - 22},326 {x - 20},262 {x + 20},260 {x + 22},324")) + P("var(--b)", poly(f"{x - 28},264 {x},238 {x + 28},262")) + P("var(--dug)", shape(f"{x - 11},326! {x - 11},292! {x},280 {x + 11},292! {x + 11},325!")) + P("var(--accent2)", dot(x, 254, 4.5))
    out += P("var(--hills)", shape("900,372! 930,322 960,306 1080,300 1160,320 1220,330! 1220,380!"))
    out += P("var(--a)", poly("966,140 1054,136 1072,330 950,330")) + P("var(--b)", poly("1024,138 1054,136 1072,330 1030,330")) + P("var(--b)", poly("950,146 954,128 1066,124 1070,142"))
    out += P("var(--accent2)", poly("972,128 976,72 1044,70 1050,125")) + P("var(--lit)", poly("988,126 990,84 1030,83 1034,125")) + P("var(--b)", poly("960,76 1010,30 1062,72")) + P("var(--dug)", shape("992,330! 992,286! 1010,268 1028,286! 1028,330!"), box(984, 176, 1000, 200), box(1004, 224, 1020, 246))
    return out + earth(g, 5)


def machine_learning():
    """Oracle Observatory: seven stars and one straight line that nearly fits them."""
    g = lambda x: 334 - 52 * max(0, sin((x - 700) / 150)) ** 2 if 700 < x < 1171 else 334 + 5 * sin(x / 75)
    points = [(556, 196), (612, 150), (664, 168), (716, 112), (772, 122), (828, 66), (880, 74)]
    out = f'<path d="M520 200L920 40" stroke="var(--accent2)" stroke-width="4" stroke-linecap="round"/>'
    out += f'<path d="{"".join(f"M{x} {y}V{200 - (x - 520) * .4:.0f}" for x, y in points)}" stroke="var(--star)" stroke-width="2" stroke-dasharray="4 5"/>' + P("var(--star)", *[dot(x, y, 7) for x, y in points], *[dot(x, y, 2.4) for x, y in ((480, 70), (600, 60), (960, 40), (1130, 90), (1170, 190), (690, 230), (1060, 30))])
    out += hill("-20,340! 160,310 360,326 560,288 760,312 1000,270 1220,300!")
    out += P("var(--b)", poly("838,256 1020,250 1026,310 834,312")) + P("var(--a)", poly("838,256 960,252 962,310 834,312")) + P("var(--dug)", shape("880,312! 880,282! 896,268 912,282! 912,312!")) + P("var(--lit)", box(934, 270, 950, 290), box(978, 268, 994, 288))
    out += P("var(--a)", shape("830,258! 836,190 880,150 930,142 990,162 1024,206 1030,250!")) + P("var(--b)", shape("960,148! 1004,170 1026,210 1030,250! 966,254!"))
    out += P("var(--dug)", poly("872,158 902,146 926,250 892,252")) + P("var(--accent2)", turn(poly("792,146 904,176 904,206 792,186"), 20)) + P("var(--lit)", turn(poly("784,144 794,146 794,188 784,186"), 20, origin=(848, 176)))
    return out + earth(g)


def gear(x, y, r, teeth, angle=0):
    tooth = poly(f"{-r * .16},{-r * 1.2} {r * .16},{-r * 1.2} {r * .24},{-r * .9} {-r * .24},{-r * .9}")
    return move(join(dot(0, 0, r), *[turn(tooth, i * 360 / teeth, origin=(0, 0)) for i in range(teeth)]), x, y, 1, angle)


def algorithms():
    """Clockwork Labyrinth: a clock half sunk in the ground, and its face is the maze. One path gets to the middle in time."""
    g = lambda x: 334 + 6 * sin(x / 110)
    cx, cy = 930, 330
    out = P("var(--sun)", dot(566, 92, 34)) + hill("-20,340! 180,300 380,322 600,284 800,300 1220,262!")
    out += P("var(--b)", gear(652, 322, 74, 11, 6)) + P("var(--dug)", dot(652, 322, 24)) + P("var(--accent2)", gear(548, 336, 40, 8, 12)) + P("var(--dug)", dot(548, 336, 13))
    out += P("var(--b)", dot(cx, cy, 262)) + P("var(--dug)", dot(cx, cy, 236)) + P("var(--accent2)", *[move(box(-5, -256, 5, -240), cx, cy, 1, a) for a in range(-90, 91, 15)])
    # The maze: rings with a gap in each, and walls between them. Angles are clock-wise from twelve.
    at = lambda r, a: (cx + r * sin(a * pi / 180), cy - r * cos(a * pi / 180))
    ring = lambda r, a, b: LineString([at(r, a + (b - a) * i / 40) for i in range(41)]).buffer(6, cap_style="flat")
    wall = lambda r1, r2, a: LineString([at(r1, a), at(r2, a)]).buffer(6, cap_style="flat")
    rings = [ring(r, *span) for r, spans in ((200, ((-100, -58), (-44, 100))), (154, ((-100, 22), (40, 100))), (108, ((-100, -30), (-4, 100))), (62, ((-100, 34), (76, 100)))) for span in spans]
    out += P("var(--a)", *rings, *[wall(*w) for w in ((154, 236, -20), (154, 200, -72), (108, 154, 62), (154, 200, 58), (62, 108, -58), (62, 108, 8), (200, 236, 34), (108, 154, -52))])
    # the way that works, as far as the hand has come
    arc = lambda r, a, b: [at(r, a + (b - a) * i / 12) for i in range(13)]
    out += P("var(--dug)", wall(230, 256, -51).buffer(7, cap_style="flat"))
    way = [at(292, -51), *arc(177, -51, 31), *arc(131, 31, -17), *arc(85, -17, -44)]
    out += P("var(--accent2)", LineString(way).buffer(4.5))
    out += P("var(--lit)", dot(cx, cy, 38)) + P("var(--b)", turn(poly(f"{cx - 6},{cy} {cx - 9},{cy - 70} {cx},{cy - 96} {cx + 9},{cy - 70} {cx + 6},{cy}"), 52, origin=(cx, cy))) + P("var(--b)", dot(cx, cy, 13))
    return out + earth(g)


def networking():
    """Signal Isles: every island is on its own, and nobody notices as long as the cables hold."""
    g = lambda x: 352 + 5 * sin(x / 90)
    out = P("var(--sun)", dot(560, 90, 36)) + cloud(660, 64, 1) + cloud(1060, 40, 1.2) + P("var(--sea)", box(-20, 268, 1220, 420))
    out += P("var(--hills)", shape("60,272! 120,240 200,236 300,272!"), shape("430,272! 470,250 520,248 570,272!"))
    isle = lambda x, w, h: P("var(--a)", shape(f"{x - w},318! {x - w * .8},{300 - h * .2} {x - w * .2},{300 - h} {x + w * .5},{300 - h * .7} {x + w},318!")) + P("var(--b)", shape(f"{x + w * .2},318! {x + w * .3},{300 - h * .5} {x + w * .5},{300 - h * .7} {x + w},318!")) + P("var(--lit)", shape(f"{x - w * 1.12},322! {x - w * .7},308 {x + w * .7},308 {x + w * 1.12},322!"))
    out += isle(590, 62, 26) + isle(800, 92, 40)
    out += P("var(--hills)", shape("930,322! 960,262 1020,232 1100,236 1170,270 1230,300! 1230,322!")) + P("var(--b)", shape("1100,322! 1110,262 1100,236! 1170,270 1230,300! 1230,322!")) + P("var(--lit)", shape("900,326! 950,308 1230,306! 1230,326!"))
    # the lighthouse says the same thing in every direction until somebody answers
    tower = poly("1016,242 1072,242 1062,84 1026,84")
    out += P("var(--letter)", tower) + P("var(--accent2)", *[tower.intersection(box(1000, y, 1090, y + 26)) for y in (110, 162, 214)]) + P("var(--dug)", tower.intersection(poly("1050,80 1090,80 1090,250 1054,250")), extra=' opacity=".18"')
    out += P("var(--dug)", poly("1014,84 1074,84 1074,76 1014,76"), box(1034, 222, 1052, 242)) + P("var(--lit)", box(1026, 46, 1062, 76)) + P("var(--sun)", dot(1044, 61, 10)) + P("var(--dug)", box(1042, 46, 1046, 76)) + P("var(--accent2)", poly("1018,48 1044,20 1070,48"))
    for r in (52, 84, 116):
        arc = lambda a, b: LineString([(1044 + r * cos(t * pi / 180), 61 + r * sin(t * pi / 180)) for t in range(a, b + 1, 4)]).buffer(3.6)
        out += P("var(--accent2)", arc(152, 208), arc(-28, 28))
    # a hut, a mast and a dish: three ends of the same cable
    out += P("var(--letter)", poly("772,268 822,266 822,234 772,236")) + P("var(--accent2)", poly("764,238 796,212 830,235")) + P("var(--dug)", box(790, 246, 804, 267)) + P("var(--dug)", poly("848,262 854,262 852,190 850,190"), box(838, 204, 864, 208), box(842, 220, 860, 224))
    out += P("var(--dug)", poly("586,284 594,284 592,240 588,240")) + P("var(--letter)", turn(shape("566,240! 590,256 614,240! 590,232"), 32, origin=(590, 240))) + P("var(--accent2)", dot(600, 224, 4.5))
    line = lambda t, w=3: LineString(curve(pts(t))).buffer(w)
    out += P("var(--accent2)", line("590,272 640,330 720,338 790,292 850,206", 2.6), line("850,206 900,300 960,330 1010,262 1034,240", 2.6))
    out += P("var(--foam)", *[poly(f"{x},{y} {x + w},{y - 1} {x + w - 8},{y + 3} {x + 6},{y + 3}") for x, y, w in ((470, 296, 60), (660, 286, 44), (700, 312, 60), (900, 290, 40), (360, 318, 70), (200, 300, 60))])
    return out + earth(g, 5)


def architecture():
    """Keystone Halls, cut open: each room holds itself up, so one of them can be rebuilt while the others stand."""
    g = lambda x: 336 + 5 * sin(x / 120)
    out = P("var(--sun)", dot(604, 84, 34)) + hill("-20,340! 160,306 360,324 560,290 800,308 1220,270!") + cloud(430, 120, .8)

    def arch(x, y, w, h):
        """An opening with a round top, standing on y."""
        return join(box(x - w / 2, y - h + w / 2, x + w / 2, y), dot(x, y - h + w / 2, w / 2).intersection(box(x - w, y - h, x + w, y - h + w / 2 + .5)))

    def voussoirs(x, y, w, h, n=9):
        """The stones round an arch. The one in the middle is the one you ask about before you change it."""
        cy, r = y - h + w / 2, w / 2
        ray = lambda a, d: (x - cos(a) * d, cy - sin(a) * d)
        stones = [Polygon([ray(pi * i / n + .012, r), ray(pi * i / n + .012, r + 20), ray(pi * (i + 1) / n - .012, r + 20), ray(pi * (i + 1) / n - .012, r)]) for i in range(n)]
        return P("var(--b)", *[q for i, q in enumerate(stones) if i != n // 2]) + P("var(--accent2)", poly(f"{x - 9},{y - h + 2} {x + 9},{y - h + 2} {x + 16},{y - h - 29} {x - 16},{y - h - 29}"))

    low = [(640, 340, 84, 122), (770, 340, 104, 146), (918, 340, 118, 166), (1078, 340, 128, 166)]
    high = [(850, 158, 62, 86), (944, 158, 62, 86), (1038, 158, 62, 86)]
    out += P("var(--a)", poly("580,340 582,206 698,202 698,172 800,168 800,44 1092,40 1092,142 1176,140 1180,340")) + P("var(--b)", poly("1046,41 1092,40 1092,142 1176,140 1180,340 1150,340 1140,158 1050,160"))
    out += P("var(--b)", poly("574,212 574,200 702,196 702,208"), poly("692,180 692,166 806,162 806,176"), poly("790,50 790,34 1102,30 1102,46"), poly("798,172 798,162 1184,154 1184,166"))
    out += P("var(--dug)", *[arch(*k) for k in low + high])
    # what goes on in there is nobody's business but the room's own
    out += P("var(--lit)", *[arch(x, y, w - 30, h - 24) for x, y, w, h in (low[1], low[3], high[0], high[2])])
    out += P("var(--a)", poly("748,340 750,268 790,268 792,340"), poly("1050,340 1050,300 1106,300 1106,340")) + P("var(--accent2)", poly("742,270 770,246 798,270"), box(1046, 292, 1110, 300)) + P("var(--dug)", box(762, 292, 778, 340), dot(1078, 272, 13), box(1074, 272, 1082, 293))
    out += "".join(voussoirs(*k) for k in low) + "".join(voussoirs(x, y, w, h, 7) for x, y, w, h in high)
    # the next room is still on the floor, numbered
    out += P("var(--b)", poly("480,338 482,312 528,310 530,338"), poly("512,311 514,290 546,289 548,310")) + P("var(--a)", poly("534,338 534,312 566,311 568,338")) + P("var(--accent2)", poly("438,338 444,308 462,308 468,338"))
    return out + earth(g)


def git_docker_cloud():
    """Cloud Harbour: the piers branch off and come back together. Whatever leaves from here leaves in a box."""
    g = lambda x: 346 + 4 * sin(x / 100)
    out = P("var(--sun)", dot(570, 96, 40)) + cloud(430, 70, 1) + cloud(700, 40, .9)
    sea = [(60, 300, 62), (150, 318, 54), (236, 306, 60), (330, 322, 52), (420, 308, 58), (510, 320, 54), (600, 304, 60), (700, 318, 56), (800, 306, 62), (900, 320, 54), (1000, 306, 62), (1100, 318, 58), (1190, 302, 64), (-20, 316, 56)]
    out += P("var(--hills)", *[dot(x, y - 22, r, r * .72) for x, y, r in sea], box(-20, 300, 1220, 400))
    # a ship that floats on it, loaded
    hue = ("var(--accent2)", "var(--a)", "var(--b)", "var(--lit)")
    def crates(x, y, rows, w=44, h=24):
        o = ""
        for j, row in enumerate(rows):
            for i, c in enumerate(row):
                if c is None:
                    continue
                x0, y0 = x + i * (w + 2), y - (j + 1) * (h + 1)
                o += P(hue[c], box(x0, y0, x0 + w, y0 + h)) + P("var(--dug)", *[box(x0 + 7 + k * 8, y0 + 4, x0 + 9 + k * 8, y0 + h - 4) for k in range(4)], extra=' opacity=".3"')
        return o
    out += crates(566, 252, ((1, 0, 3, 2), (2, 1, 0), (None, 3))) + P("var(--letter)", poly("752,252 752,196 792,196 796,252")) + P("var(--dug)", box(760, 206, 786, 216)) + P("var(--accent2)", poly("764,196 764,172 782,172 782,196"))
    out += P("var(--dug)", shape("528,250! 820,250! 800,296 770,310! 572,310! 546,286"))
    # the piers: one trunk, a branch that leaves, and the place where it merges again
    line = lambda t, w: LineString(curve(pts(t), step=14)).buffer(w, cap_style="flat")
    piers = ("820,320 1220,312", "868,320 910,278 950,270 1040,270 1086,280 1120,314", "940,270 984,238 1020,232 1220,228")
    out += P("var(--dug)", *[box(x, y, x + 7, 352) for x, y in ((840, 318), (900, 290), (960, 270), (1030, 232), (1092, 232), (1150, 230), (1060, 272), (1190, 314))])
    out += P("var(--b)", *[line(p, 9) for p in piers]) + P("var(--a)", *[move(line(p, 4), 0, -5) for p in piers])
    out += P("var(--accent2)", *[dot(x, y, 10) for x, y in ((874, 316), (950, 266), (1120, 310), (1070, 226))]) + P("var(--letter)", *[dot(x, y, 4.5) for x, y in ((874, 316), (950, 266), (1120, 310), (1070, 226))])
    out += crates(1142, 302, ((0, 3), (1,))) + crates(1104, 218, ((3, 0), (2, 1), (None, 0)))
    # the crane, with the next release hanging in it
    out += P("var(--dug)", poly("976,262 988,262 996,70 984,70"), poly("1024,262 1036,262 1010,70 1000,70"), *[line(p, 2.6) for p in ("980,240 1030,206", "1022,240 984,206", "984,196 1024,162", "1018,196 988,162", "988,152 1016,122", "1012,152 990,122")])
    out += P("var(--accent2)", poly("860,74 1120,58 1120,70 860,84")) + P("var(--dug)", poly("972,76 1026,73 1024,44 980,46"), poly("1090,60 1124,58 1124,86 1090,88"), line("1000,46 870,76", 1.8), line("1004,46 1110,60", 1.8), box(893, 80, 896, 140), box(925, 78, 928, 140)) + P("var(--lit)", box(990, 52, 1014, 64))
    return out + crates(884, 164, ((0,),), 54, 28) + earth(g, 5)


def sql():
    """Ledger Vaults: a hill that is one big index cabinet. Somebody opened the right drawer first, so it took no time."""
    g = lambda x: 334 + 6 * sin(x / 140 + 1)
    out = P("var(--sun)", dot(300, 92, 32)) + cloud(520, 84, .9) + hill("-20,340! 150,290 340,316 520,262 700,206 900,96 1060,66 1220,104!")
    steps = ((640, 262, 760), (760, 188, 888), (888, 114, 1172))  # left, top, right of each cabinet
    for l, t, r in steps:
        out += P("var(--b)", poly(f"{l - 10},{t - 14} {r + 10},{t - 14} {r + 6},{t} {l - 6},{t}"), box(l, t, r, 342))
    drawer, label, knob = [], [], []
    for l, t, r in steps:
        n = round((r - l) / 64)
        w = (r - l - 8) / n
        for i in range(n):
            for j in range(5):
                x, y = l + 8 + i * w, t + 10 + j * 46
                if y > 300 or (x > 950 and x < 1110 and y > 180): continue
                drawer.append(box(x, y, x + w - 8, y + 38)); label.append(box(x + 12, y + 8, x + w - 20, y + 19)); knob.append(dot(x + (w - 8) / 2, y + 28, 3.6))
    out += P("var(--a)", *drawer) + P("var(--lit)", *label) + P("var(--accent2)", *knob)
    # the drawer that was asked for
    out += P("var(--dug)", box(768, 244, 820, 282)) + P("var(--lit)", *[turn(box(x, 212 - k, x + 30, 250), a) for x, k, a in ((640, 4, -5), (668, 12, 3), (700, 2, -2), (728, 9, 4))]) + P("var(--accent2)", *[turn(box(x, 212 - k, x + 30, 219 - k), a, origin=(x + 15, 231 - k / 2)) for x, k, a in ((668, 12, 3),)])
    out += P("var(--a)", poly("612,238 800,238 800,284 612,284")) + P("var(--b)", poly("612,274 800,274 800,284 612,284"), box(600, 232, 618, 288)) + P("var(--accent2)", dot(600, 260, 7))
    # the vault itself: primary key only
    out += P("var(--b)", dot(1030, 268, 84)) + P("var(--dug)", dot(1030, 268, 74)) + P("var(--a)", dot(1030, 268, 64)) + P("var(--b)", dot(1030, 268, 46)) + P("var(--accent2)", *[turn(box(1026, 234, 1034, 302), a, origin=(1030, 268)) for a in (20, 80, 140)], *[dot(1030 + 34 * cos(pi * (a + 20) / 180), 268 + 34 * sin(pi * (a + 20) / 180), 6) for a in range(30, 390, 60)]) + P("var(--lit)", dot(1030, 268, 13)) + P("var(--dug)", dot(1030, 265, 4.5), poly("1028,266 1032,266 1034,276 1026,276"))
    # a ladder that runs along the whole archive, as far as you let it
    out += P("var(--dug)", poly("858,342 864,342 902,104 896,104"), poly("894,342 900,342 938,104 932,104"), *[box(861 + k * 4.8, 318 - k * 30, 902 + k * 4.8, 323 - k * 30) for k in range(7)])
    # ledgers waiting to be filed
    out += P("var(--accent2)", box(470, 316, 550, 332)) + P("var(--lit)", box(476, 312, 550, 316), box(484, 292, 556, 297)) + P("var(--b)", box(480, 297, 556, 312)) + P("var(--a)", turn(box(488, 277, 548, 292), -4))
    return out + earth(g)


def javascript():
    """Sparkwire Bazaar: everything hangs on the same wire, and somebody is always waiting for an answer from the far end."""
    g = lambda x: 340 + 4 * sin(x / 110)
    out = P("var(--sun)", dot(420, 86, 30)) + P("var(--sky)", dot(434, 78, 27))
    # the town behind: domes and a gate
    out += P("var(--hills)", shape("520,340! 520,262! 548,246 560,218! 572,246 600,262! 600,340!"), box(600, 284, 690, 344), shape("672,344! 672,214! 690,196 716,188 728,150! 740,188 768,196 784,214! 784,344!"), box(784, 262, 900, 344), shape("900,344! 900,190! 930,160 968,148 984,96! 1000,148 1038,160 1066,190! 1066,344!"), box(1066, 236, 1220, 344), box(120, 308, 380, 344), shape("200,310! 206,282 236,270 246,248! 256,270 286,282 292,310!"))
    out += P("var(--lit)", *[join(box(x - 7, y, x + 7, y + 20), dot(x, y, 7)) for x, y in ((560, 284), (728, 234), (984, 196), (950, 204), (1018, 204), (1130, 262), (246, 292))])

    def stall(x, w, top, tone, other, n):
        """A counter, two posts and a striped awning with a scalloped edge."""
        s = P("var(--dug)", box(x + 8, top + 30, x + 16, 344), box(x + w - 16, top + 30, x + w - 8, 344), box(x + 16, top + 36, x + w - 16, 300), extra=' opacity=".9"')
        s += P("var(--bark)", box(x + 2, 292, x + w - 2, 344)) + P("var(--lit)", box(x - 4, 284, x + w + 4, 294))
        k = w / n
        for i in range(n):
            a, b = x - 10 + i * (w + 20) / n, x - 10 + (i + 1) * (w + 20) / n
            c, d = x + 14 + i * (w - 28) / n, x + 14 + (i + 1) * (w - 28) / n
            s += P((tone, other)[i % 2], Polygon([(c, top), (d, top), (b, top + 46), (a, top + 46)]), dot((a + b) / 2, top + 45, (b - a) / 2, 12))
        return s

    out += stall(1066, 150, 196, "var(--b)", "var(--letter)", 7) + stall(640, 150, 216, "var(--a)", "var(--letter)", 7) + stall(832, 190, 176, "var(--accent2)", "var(--b)", 7)
    # what is for sale: jars, a stack of boxes with something in each, and one that is empty
    jar = lambda x, y, k, t: P(t, move(shape("-9,0! -14,-12 -7,-26! 7,-26! 14,-12 9,0!"), x, y, k)) + P("var(--letter)", move(box(-9, -31, 9, -25), x, y, k))
    out += jar(672, 284, 1, "var(--accent2)") + jar(700, 284, 1.2, "var(--b)") + jar(730, 284, .9, "var(--a)") + P("var(--lit)", box(748, 262, 774, 284)) + P("var(--dug)", box(752, 266, 770, 280))
    out += P("var(--a)", box(858, 256, 890, 284), box(874, 232, 904, 256)) + P("var(--accent2)", box(892, 258, 918, 284)) + P("var(--dug)", box(862, 260, 886, 280), box(880, 237, 898, 251)) + jar(944, 284, 1.3, "var(--b)") + jar(976, 284, 1.05, "var(--accent2)")
    out += P("var(--accent2)", dot(1100, 276, 9), dot(1118, 276, 9), dot(1109, 262, 9)) + jar(1150, 284, 1.2, "var(--a)") + jar(1180, 284, .95, "var(--accent2)")
    # the wires, and a lamp for every promise that was kept
    poles = ((596, 130), (812, 96), (1044, 78))
    out += P("var(--bark)", *[join(poly(f"{x - 5},344 {x + 5},344 {x + 3},{y} {x - 3},{y}"), box(x - 20, y + 10, x + 20, y + 15)) for x, y in poles])
    sag = lambda a, b, d: [(a[0] + (b[0] - a[0]) * t / 20, a[1] + (b[1] - a[1]) * t / 20 + d * 4 * (t / 20) * (1 - t / 20)) for t in range(21)]
    runs = [sag((596, 142), (812, 108), 46), sag((812, 108), (1044, 90), 46), sag((1044, 90), (1220, 70), 38), sag((430, 344), (596, 142), 30)]
    out += P("var(--dug)", *[LineString(r).buffer(1.7) for r in runs])
    for r in runs[:3]:
        for i in (4, 8, 12, 16):
            x, y = r[i]
            out += P("var(--dug)", box(x - 4, y, x + 4, y + 9)) + P("var(--sun)", shape(f"{x - 4},{y + 9}! {x - 10},{y + 21} {x},{y + 31} {x + 10},{y + 21} {x + 4},{y + 9}!"))
    # one end came loose and is still trying
    out += P("var(--dug)", LineString(curve(pts("596,142 572,150 566,176 546,184"))).buffer(1.7)) + P("var(--sun)", poly("546,184 532,174 536,186 520,188 536,194 530,208 544,196 552,206 552,193 564,190"))
    # sacks and a hand cart
    out += P("var(--lit)", shape("470,340! 462,318 476,300 486,292! 500,292! 510,302 520,322 514,340!")) + P("var(--b)", box(480, 289, 506, 296)) + P("var(--a)", shape("508,341! 504,326 514,314 522,309! 532,309! 544,318 548,341!"))
    return out + earth(g)


def html_css():
    """Loomlight Gardens: every bed is a box in a box, and the light falls where the loom was told to put it."""
    g = lambda x: 338 + 4 * sin(x / 130 + 2)
    out = P("var(--sun)", dot(330, 100, 40)) + cloud(470, 60, .9) + hill("-20,330! 120,296 300,312 470,286 700,300 900,270 1220,290!")
    # the wall, with openings in a row
    out += P("var(--b)", box(572, 176, 1220, 344)) + P("var(--a)", box(560, 160, 1220, 178)) + P("var(--sky)", *[box(x, 194, x + 62, 262) for x in (606, 700)]) + P("var(--hills)", *[box(x, 240, x + 62, 262) for x in (606, 700)])
    out += P("var(--a)", *[box(x + 28, 194, x + 33, 262) for x in (606, 700)], *[box(x, 226, x + 62, 230) for x in (606, 700)])
    # the loom: warp, a cloth that is half a garden already, and the shuttle
    out += P("var(--bark)", box(812, 60, 826, 344), box(1054, 60, 1068, 344), box(796, 52, 1084, 70), box(804, 288, 1076, 302))
    out += P("var(--letter)", *[box(x, 70, x + 2.6, 292) for x in range(836, 1048, 11)])
    cloth = box(834, 158, 1048, 290)
    out += P("var(--letter)", cloth) + P("var(--accent2)", box(842, 166, 1040, 186)) + P("var(--grass)", box(842, 194, 888, 282)) + P("var(--a)", box(896, 194, 964, 234), box(972, 194, 1040, 234)) + P("var(--sun)", box(896, 242, 1040, 282))
    out += P("var(--b)", *[box(850, 202 + 16 * i, 880, 207 + 16 * i) for i in range(5)]) + P("var(--letter)", dot(930, 214, 10), poly("986,228 1004,206 1014,216 1022,210 1034,228")) + P("var(--accent2)", poly("950,276 968,250 986,276"), dot(968, 252, 8))
    out += P("var(--bark)", box(826, 140, 1054, 150)) + P("var(--accent2)", shape("894,128! 920,118 956,118 982,128! 956,138 920,138")) + P("var(--dug)", box(924, 124, 952, 132)) + P("var(--accent2)", LineString(curve(pts("982,128 1010,132 1030,146 1047,158"))).buffer(1.5))
    # spools, one for each colour
    for x, t in ((1096, "var(--accent2)"), (1134, "var(--grass)"), (1172, "var(--sun)")):
        out += P("var(--bark)", box(x - 14, 212, x + 14, 218), box(x - 14, 254, x + 14, 260)) + P(t, box(x - 10, 218, x + 10, 254)) + P("var(--dug)", *[box(x - 10, y, x + 10, y + 1.6) for y in (226, 235, 244)], extra=' opacity=".35"')
    out += P("var(--a)", box(1074, 260, 1196, 268))
    # box hedges, clipped square, and a bed that keeps its padding
    def hedge(x, y, w, h):
        return P("var(--grass)", box(x, y, x + w, 344)) + P("var(--foliage)", box(x, y, x + w, y + h))
    out += hedge(1092, 296, 128, 10) + hedge(580, 282, 62, 10) + hedge(656, 300, 40, 9) + hedge(710, 272, 74, 11)
    out += P("var(--accent2)", *[dot(x, y, 5) for x, y in ((596, 306), (616, 318), (628, 302), (730, 300), (752, 316), (768, 296), (744, 284), (1112, 322), (1146, 316), (1180, 326))])
    out += P("var(--bark)", box(474, 300, 560, 344)) + P("var(--dug)", box(484, 310, 550, 344)) + P("var(--grass)", *[tube(f"{x},342 {x + 3},318 {x + d},{y}", [6, 5, 4], 8) for x, y, d in ((500, 284, -6), (517, 266, 4), (534, 288, 8))])
    flower = lambda x, y, t: P(t, *[dot(x + 9 * cos(a * pi / 3), y + 9 * sin(a * pi / 3), 6.4) for a in range(6)]) + P("var(--sun)", dot(x, y, 6))
    out += flower(494, 280, "var(--accent2)") + flower(521, 260, "var(--letter)") + flower(543, 284, "var(--accent2)") + P("var(--bark)", box(468, 326, 566, 334))
    return out + earth(g)


def react():
    """Mirrorpool Springs: a pool only draws again what changed. One of them is a little behind."""
    g = lambda x: 352 + 3 * sin(x / 100)
    out = P("var(--sun)", dot(470, 84, 34)) + cloud(600, 54, 1) + cloud(1040, 30, 1.1)
    # the mountain, and the same mountain once more in the water
    peak = poly("640,232 760,120 800,150 880,48 960,140 1000,112 1150,232")
    snow = peak.intersection(poly("840,40 920,40 934,112 914,100 896,120 876,98 856,116 836,104"))
    dark = poly("880,48 960,140 1000,112 1150,232 930,232 906,160")
    out += P("var(--hills)", shape("-20,236! 120,190 240,212 380,176 520,214 700,200! 700,236!"), box(-20, 234, 1220, 238)) + P("var(--a)", peak) + P("var(--b)", dark) + P("var(--letter)", snow)
    flip = lambda s: affinity.scale(s, 1, -.62, origin=(0, 236))
    lake = box(-20, 236, 1220, 360)
    out += P("var(--sea)", lake) + P("var(--a)", flip(peak), extra=' opacity=".5"') + P("var(--b)", flip(dark), extra=' opacity=".5"') + P("var(--letter)", flip(snow), extra=' opacity=".55"') + P("var(--sun)", dot(470, 322, 30, 20), extra=' opacity=".6"')
    out += P("var(--sea)", *[box(x, y, x + w, y + 3) for x, y, w in ((690, 262, 120), (830, 280, 150), (760, 300, 130), (930, 256, 100), (980, 302, 90), (430, 316, 84), (440, 328, 70), (850, 326, 90))])
    out += P("var(--foam)", *[box(x, y, x + w, y + 3) for x, y, w in ((60, 270, 70), (230, 290, 90), (560, 262, 60), (600, 306, 76), (350, 258, 50), (110, 322, 64))])

    def pool(x, y, w, h):
        """A basin of old lime. What runs over its edge has made the edge."""
        rim, water = dot(x, y, w, w * .2), dot(x, y - 1, w - 10, w * .2 - 6)
        n, edge = 7, []
        for i in range(n):
            u = -1 + (2 * i + 1) / n
            top = y + w * .2 * (1 - u * u) ** .5
            edge.append(shape(f"{x + (u - .17) * w},{top - 14}! {x + (u + .17) * w},{top - 14}! {x + (u + .15) * w},{top + h * (.42, .7, .5, .82, .46, .74, .5)[i]} {x + u * w},{top + h * (.56, .9, .62, 1.0, .6, .94, .62)[i]} {x + (u - .15) * w},{top + h * (.4, .72, .52, .8, .5, .7, .48)[i]}"))
        rock = shape(f"{x - w},{y}! {x + w},{y}! {x + w * 1.03},{y + h * .5} {x + w * 1.16},{y + h + 30}! {x - w * 1.16},{y + h + 30}! {x - w * 1.02},{y + h * .5}")
        return P("var(--rock2)", rock) + P("var(--rock)", *edge) + P("var(--letter)", rim) + P("var(--sea)", water), water

    a, wa = pool(1120, 236, 92, 130)
    b, wb = pool(960, 284, 92, 80)
    c, wc = pool(780, 322, 88, 40)
    fall = lambda x, y, h, w: P("var(--foam)", shape(f"{x - w},{y}! {x + w},{y}! {x + w * .8},{y + h} {x + w * 1.3},{y + h + 8}! {x - w * 1.3},{y + h + 8}! {x - w * .8},{y + h}"))
    out += a + P("var(--accent2)", dot(1120, 236, 20, 9).intersection(wa)) + P("var(--foam)", box(1050, 242, 1086, 244.5), box(1150, 228, 1186, 230.5))
    out += fall(1046, 242, 36, 9) + b + P("var(--accent2)", dot(966, 284, 20, 9).intersection(wb)) + P("var(--foam)", box(900, 290, 930, 292.5), box(996, 278, 1026, 280.5)) + fall(880, 290, 28, 9) + c
    # the last one still shows what was true a moment ago
    out += P("var(--letter)", dot(786, 321, 17, 7.6)) + P("var(--sea)", dot(794, 319, 15, 6.6)) + P("var(--foam)", box(716, 326, 744, 328.5), box(818, 328, 846, 330.5))
    # the lamp they all reflect
    out += P("var(--bark)", tube("1172,238 1176,180 1166,132 1136,118 1120,134", [9, 8, 7, 6, 4], 30)) + P("var(--accent2)", shape("1104,146! 1120,132 1136,146!"), box(1106, 184, 1134, 190)) + P("var(--sun)", shape("1106,146! 1134,146! 1142,166 1132,185! 1108,185! 1098,166"))
    steam = lambda x, y, k: P("var(--cloud)", move(tube("0,0 -12,-20 8,-40 -6,-66", [3, 9, 8, 2], 24), x, y, k), extra=' opacity=".7"')
    out += steam(930, 262, .9) + steam(1000, 258, .7) + steam(760, 304, .8)
    reed = lambda x, h: P("var(--grass)", tube(f"{x},356 {x + 2},{356 - h * .5} {x + 6},{356 - h}", [5, 4, 2], 10)) + P("var(--bark)", tube(f"{x + 4},{356 - h * .76} {x + 7},{356 - h * 1.06}", [8, 8], 6, caps=True))
    out += reed(560, 64) + reed(576, 88) + reed(590, 56) + reed(654, 48)
    return out + earth(g, 5)


LANDS = {"python": python, "csharp": csharp, "blazor": blazor, "rest-apis": rest_apis, "cybersecurity": cybersecurity, "machine-learning": machine_learning, "algorithms": algorithms, "networking": networking,
         "architecture": architecture, "git-docker-cloud": git_docker_cloud, "sql": sql,
         "javascript": javascript, "html-css": html_css, "react": react}

# What is buried in each region's soil
GLYPHS = {
    "python": ("[ ]", "def", "#"), "csharp": ("{ }", "=>", "??"), "blazor": ("</>", "@", "{ }"),
    "rest-apis": ("{ }", "404", "?"), "cybersecurity": ("0x", "key", "!="), "machine-learning": ("0.7", "x", "sum"), "algorithms": ("O(n)", "i++", "mid"),
    "networking": ("ping", "TTL", ":443"), "architecture": ("new", "I", "-->"), "git-docker-cloud": ("git", ">>>>", "FROM"),
    "sql": ("NULL", "*", "ON ?"), "javascript": ("===", "=>", "NaN"), "html-css": ("<p>", "#", "1fr"), "react": ("key", "<A/>", "[ ]"),
}


def soil(region):
    """Strata, stones and buried code, 1200 by 400, to lay over a field of soil."""
    out = P("var(--soil2)", Polygon([(x, 170 + 16 * sin(x / 150)) for x in range(-20, 1221, 12)] + [(x, 232 + 12 * sin(x / 120 + 1)) for x in range(1220, -21, -12)]), digits=0)
    out += P("var(--dug)", *[move(shape("-14,7! -10,-6 5,-10 15,7!"), x, y, k) for x, y, k in ((40, 330, 1.5), (330, 356, 1.1), (286, 56, .9), (846, 352, .9), (1030, 50, .9), (610, 372, 1.2))])
    spots = ((36, 262, -14), (318, 258, 10), (548, 312, 12))  # between the rooms and names of TrailRoad
    for (x, y, angle), glyph in zip(spots, GLYPHS[region]):
        text = glyph.replace("<", "&lt;").replace(">", "&gt;")
        # <text> means something else in Razor, so build.py wraps this in markup.
        out += f'<text x="{x}" y="{y}" transform="rotate({angle} {x} {y})" class="buried">{text}</text>'
    return out

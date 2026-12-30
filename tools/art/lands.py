"""The six regions. The ground line runs near y = 330, the sky is above it and the soil below.

Colours are the region's tokens in app.css, so each land has a day and a night. Buildings keep to the right half:
words stand on the sky to the left.
"""
from math import sin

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
    snake = tube("470,350 560,262 650,250 730,300 800,340 880,300 950,214 1040,176 1110,204", [30, 46, 50, 46, 40, 46, 46, 42, 50], 90, caps=True)
    out += P("var(--b)", snake) + P("var(--a)", *[move(poly("0,-9 9,0 0,9 -9,0"), *t) for t in ((556, 270, 1.1), (600, 252, 1.3), (650, 251, 1.3), (698, 275, 1.1), (884, 296, 1.1), (917, 256, 1.3), (956, 214, 1.3), (1004, 184, 1.2))])
    out += eye(1108, 192, "shut", r=9) + P("var(--accent2)", tube("1134,212 1152,220 1166,212", [4, 3, 3], 12))
    for x, k, tone, kind in ((560, .62, "var(--a)", "round"), (742, .95, "var(--a)", "umbrella"), (858, 1, "var(--b)", "round"), (1010, .72, "var(--a)", "tall"), (1168, 1.05, "var(--a)", "round")):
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


LANDS = {"python": python, "csharp": csharp, "blazor": blazor, "rest-apis": rest_apis, "cybersecurity": cybersecurity, "machine-learning": machine_learning}

# What is buried in each region's soil
GLYPHS = {
    "python": ("[ ]", ":", "def", "#", "( )", "**"), "csharp": ("{ }", ";", "=>", "< >", "??", "{ }"), "blazor": ("</>", "@", "{ }", "< >", "@", "/>"),
    "rest-apis": ("/", "{ }", "404", "?", "200", ":"), "cybersecurity": ("***", "0x", "key", "***", "#", "!="), "machine-learning": ("0.7", "x", "y", "[ ]", "sum", "0.2"),
}


def soil(region):
    """Strata, stones and buried code, 1200 by 400, to lay over a field of soil."""
    out = P("var(--soil2)", Polygon([(x, 170 + 16 * sin(x / 150)) for x in range(-20, 1221, 12)] + [(x, 232 + 12 * sin(x / 120 + 1)) for x in range(1220, -21, -12)]), digits=0)
    out += P("var(--dug)", *[move(shape("-14,7! -10,-6 5,-10 15,7!"), x, y, k) for x, y, k in ((40, 330, 1.5), (330, 356, 1.1), (286, 56, .9), (846, 352, .9), (1030, 50, .9), (610, 372, 1.2))])
    spots = ((168, 318, -14), (392, 60, 14), (584, 316, 12), (905, 318, 9), (1046, 88, -10), (76, 92, 8))
    for (x, y, angle), glyph in zip(spots, GLYPHS[region]):
        text = glyph.replace("<", "&lt;").replace(">", "&gt;")
        # <text> means something else in Razor, so build.py wraps this in markup.
        out += f'<text x="{x}" y="{y}" transform="rotate({angle} {x} {y})" class="buried">{text}</text>'
    return out

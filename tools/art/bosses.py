"""The bosses. Each one is drawn from the mistake it stands for, and faces left, towards the hero."""
import shapes
from shapes import *

seen = []  # the eyes of the boss being drawn: all you see of it while its den is still dark


def eye(*args, **kwargs):
    seen.append(shapes.eye(*args, **kwargs))
    return seen[-1]


def hydra():
    """Bad indentation: three heads at 0, 4 and 8 spaces."""
    a, b = "#2f8f83", "#22736a"
    floor = box(0, 0, 400, 236)

    def head(x, y, k, tone, state, look, kind):
        out = P(TONGUE, tube(f"{x - 34 * k},{y + 8} {x - 52 * k},{y + 12} {x - 62 * k},{y + 4}", [5, 4, 4], 14))
        out += P(tone, shape(f"{x + 22 * k},{y - 20 * k} {x - 8 * k},{y - 24 * k} {x - 40 * k},{y - 4 * k}! {x - 42 * k},{y + 10 * k}! {x - 6 * k},{y + 20 * k} {x + 22 * k},{y + 18 * k}"))
        if kind == "horns":
            out += P(VEST, *[Polygon([(x + c * k, y - 20 * k), (x + (c + 5) * k, y - 38 * k), (x + (c + 12) * k, y - 18 * k)]) for c in (-8, 4)])
        if kind == "frill":
            out += P(GOLD, poly(f"{x + 18 * k},{y - 23 * k} {x + 36 * k},{y - 40 * k} {x + 38 * k},{y - 18 * k} {x + 52 * k},{y - 12 * k} {x + 40 * k},{y + 2 * k} {x + 48 * k},{y + 18 * k} {x + 18 * k},{y + 18 * k}"))
        if kind == "teeth":
            out += P(WHITE, *[Polygon([(x + c * k, y + 9 * k), (x + (c + 4) * k, y + 24 * k), (x + (c + 8) * k, y + 10 * k)]) for c in (-34, -20)])
        return out + eye(x - 2 * k, y - 5 * k, state, look, 9 * k, a)

    out = shade(172, 238, 134)
    out += P(b, tube("250,226 236,170 262,120 236,64", [60, 44, 36, 34]).intersection(floor)) + head(226, 58, 1.25, b, "lid", (-3, 2), "frill")
    out += P(a, tube("190,228 168,176 196,140 164,100", [60, 42, 34, 32]).intersection(floor)) + head(152, 96, 1.05, a, "open", (-3, 1), "horns")
    out += P(b, tube("110,230 84,206 112,180 84,156", [50, 36, 30, 28]).intersection(floor)) + head(72, 152, .95, b, "open", (-3, 2), "teeth")
    out += P(a, shape("40,238! 56,206 110,196 180,204 250,190 300,214 308,238!"))
    return out + P(CREAM, *[box(x, 214, x + 16, 220) for x in (74, 170, 196, 222, 248)])


def wraith():
    """A null reference: a cloak standing up with nobody in it."""
    a, b = "#5a6fc4", "#4356a3"
    cloak = shape("120,14! 170,24 196,74 204,150 222,228! 196,214 180,234! 158,214 138,236! 116,214 96,234! 76,214 50,230! 44,150 58,70 82,28")
    empty = shape("118,48 152,60 160,104 154,164 128,196 96,184 80,140 84,84")
    out = shade(134, 240, 70)
    out += P(b, tube("190,104 222,120 226,150", [40, 34, 30]).buffer(2)) + P(a, cloak.difference(empty))
    out += P(b, shape("120,14! 170,24 196,74 204,150 222,228! 196,214 180,234! 172,180 176,110 158,50").difference(empty))
    out += P(TONGUE, empty.buffer(6).difference(empty))
    out += P(a, tube("62,102 34,126 20,150", [40, 34, 32]).buffer(2)) + P(INK, dot(19, 154, 13, 9))
    # The arrow of a reference that leads nowhere
    out += f'<path d="M22 154C30 186 66 196 100 150" fill="none" stroke="{GOLD}" stroke-width="5" stroke-dasharray="11 8" stroke-linecap="round"/>' + P(GOLD, poly("94,143 114,134 109,157"))
    return out + (eye(108, 92, "open", (-4, 2), 12) + eye(136, 94, "open", (-3, 2), 9.5)).replace(WHITE, GOLD)


def golem():
    """The render loop: a component that holds a copy of itself, that holds a copy of itself."""
    tones = [("#7a4a5c", "#5e3547"), ("#c4603f", "#9e4629"), ("#f2a93b", "#d9872a"), ("#fffdf7", "#e9dcc4")]

    def block(x, y, k, depth):
        t = lambda text: move(poly(text), x, y, k)
        tone, dark = tones[depth]
        out = P(dark, t("40,206 84,206 84,238 34,238"), t("126,206 172,206 178,238 126,238"))
        out += P(dark, t("168,84 212,96 226,176 190,186 176,140"))
        out += P(tone, t("30,76 182,68 190,210 24,214")) + P(tone, t("64,22 140,16 148,72 60,76"))
        out += P(dark, t("140,16 148,72 128,73 122,17"), t("182,68 190,210 164,211 160,70"))
        out += P(tone, t("40,82 6,100 -10,176 26,190 44,146"))
        out += eye(x + 82 * k, y + 46 * k, "lid" if depth == 0 else "open", (-3 * k, 2 * k), 10 * k, dark) + eye(x + 112 * k, y + 45 * k, "open", (-3 * k, 2 * k), 8 * k)
        if depth < 3:
            out += P(INK, t("54,96 140,92 144,196 50,198"))
            out += block(x + 62 * k, y + 98 * k, k * .37, depth + 1)
        return out

    return shade(118, 240, 104) + block(12, 0, 1, 0)


def dragon():
    """Error 500: too big for its server, and it has just fallen over."""
    a, b, c = "#d2452f", "#a83222", "#f6d9b0"
    floor = box(-50, -50, 400, 238)
    out = shade(176, 240, 150)
    out += P(b, shape("196,104! 232,18 262,6! 258,42 300,34! 286,66 326,70! 296,104 262,132!"))
    out += P(a, tube("256,206 316,220 342,180 322,150 334,132", [62, 44, 26, 16, 8], 60).buffer(1).intersection(floor)) + P(GOLD, poly("322,136 328,108 348,130"))
    out += P(a, shape("96,238! 104,170 160,120 232,122 288,166 296,238!")) + P(b, shape("232,122 288,166 296,238! 240,238! 262,190"))
    out += P(c, shape("108,238! 118,186 156,160 198,170 216,204 214,238!"))
    # 500 on its belly, the last zero already sliding off
    out += f'<g transform="translate(8 0)" fill="none" stroke="{INK}" stroke-width="7" stroke-linejoin="round"><path d="M150 186h-17v13q17-4 17 9t-18 10"/><ellipse cx="168" cy="203" rx="8.5" ry="15"/><ellipse cx="194" cy="212" rx="8.5" ry="15" transform="rotate(24 194 212)"/></g>'
    out += P(a, tube("160,150 118,132 98,96 74,82", [72, 50, 44, 50], 50)) + P(a, shape("100,54 74,46 44,62 12,82! 8,102! 50,114 92,112 112,88"))
    out += P(b, poly("96,56 122,24 116,64"), poly("80,48 94,18 98,56")) + P(INK, tube("14,99 46,102 70,92", [3, 4, 3], 16)) + P(INK, dot(22, 84, 3.4)) + P(WHITE, poly("30,101 35,113 41,102"), poly("48,102 53,112 58,99"))
    out += eye(70, 70, "lid", (-4, 2), 12, b)
    out += P("#b9b2c4", dot(4, 58, 11), dot(16, 44, 14), dot(2, 32, 9), dot(24, 22, 7))
    return out + P(b, tube("120,186 92,202 76,232", [28, 23, 19], caps=True).intersection(floor)) + P(CLAW, *[poly(f"{x},226 {x - 8},238 {x + 6},238") for x in (66, 78, 90)])


def phantom():
    """A request the client made up: a parcel in a mask, with a seal it drew itself."""
    a, b, c = "#c99a66", "#a87b4b", "#3f6f8f"
    out = shade(124, 240, 84)
    out += P("#5b4a86", shape("150,60! 214,86 236,150 222,214! 196,196 176,214!"))
    out += P(INK, tube("88,204 74,222 58,234", [14, 11, 9], caps=True), tube("150,204 162,222 154,234", [14, 11, 9], caps=True))
    out += P(a, poly("40,62 178,48 188,204 50,212")) + P(b, poly("178,48 206,66 212,186 188,204")) + P(CREAM, poly("100,56 122,54 131,208 109,209"))
    out += P(INK, shape("32,86! 70,78 110,88 150,76 192,78! 188,112 150,122 112,112 76,126 40,118!")) + P(INK, tube("188,90 214,82 230,92", [10, 8, 5]))
    out += eye(78, 101, "lid", (-4, 1), 12, INK) + eye(142, 97, "lid", (-4, 1), 12, INK)
    out += P(WHITE, turn(box(54, 146, 104, 186), -5)) + f'<path d="M61 160l34-3M62 170l26-2" stroke="{c}" stroke-width="4"/><path d="M58 172l40-19" stroke="{TONGUE}" stroke-width="5"/>'
    seal = Polygon([(152 + math.cos(i * math.pi / 11) * (22 if i % 2 else 17), 164 + math.sin(i * math.pi / 11) * (22 if i % 2 else 17)) for i in range(22)])
    out += P(TONGUE, seal) + P(WHITE, tube("143,163 150,172 163,155", [5, 5, 5], 14))
    return out + P(INK, tube("48,150 24,140 14,120", [11, 9, 8], caps=True)) + P(CREAM, turn(box(-4, 92, 26, 116), -14)) + P(TONGUE, dot(11, 104, 4.5))


def oracle():
    """Overfitting: it has a line through every star it has seen, and no idea about the next."""
    a, b = "#7d62b5", "#5f4894"
    stars = [(62, 98), (78, 58), (96, 112), (112, 46), (130, 100), (146, 60), (164, 108), (180, 76)]
    out = shade(122, 240, 84)
    out += P(a, shape("70,140! 120,152 176,140! 196,190 212,238! 34,238! 52,190")) + P(b, shape("140,148! 176,140! 196,190 212,238! 156,238! 156,190"))
    out += P(GOLD, shape("66,138! 120,156 180,138! 184,150 120,170 62,150!"))
    out += P(VEST, dot(121, 84, 80)) + P("#4a3b78", dot(121, 84, 73))
    out += f'<path d="M{" ".join(f"{x} {y}" for x, y in stars)}" fill="none" stroke="{TONGUE}" stroke-width="4" stroke-linejoin="round"/>'
    out += P(GOLD, *[dot(x, y, 6.5) for x, y in stars]) + P(WHITE, move(Polygon([(math.cos(i * math.pi / 5 - 1.57) * (12 if i % 2 == 0 else 5), math.sin(i * math.pi / 5 - 1.57) * (12 if i % 2 == 0 else 5)) for i in range(10)]), 88, 26))
    out += eye(96, 84, "lid", (-5, 2), 15, a) + eye(142, 82, "open", (-4, 2), 12)
    out += P(a, tube("62,166 30,160 22,130", [28, 24, 20], caps=True)) + P(CREAM, dot(22, 124, 10), tube("20,122 14,104 10,96", [7, 6, 5], 14, caps=True))
    return out + P(b, tube("184,166 210,176 206,196", [28, 24, 20], caps=True)) + P(CREAM, dot(204, 200, 10))


def minotaur():
    """Brute force: it tries every path, one wall at a time. The plasters are from the walls."""
    a, b, horn, thread = "#a8583c", "#7e3e2a", "#f6d9b0", "#ee6a5f"
    out = shade(150, 240, 116)
    # the thread that was meant to help, after every path in the maze
    out += f'<path d="M250 232C286 214 300 226 280 234S236 214 262 196S306 188 296 210S250 222 238 206" fill="none" stroke="{thread}" stroke-width="5" stroke-linecap="round"/>'
    out += P(b, tube("214,206 244,190 252,150 268,140", [14, 9, 7, 9], 30)) + P(INK, dot(270, 137, 9, 11))
    out += P(b, shape("150,172! 206,168 218,206 212,238! 164,238!")) + P(a, shape("92,176! 150,172 158,206 146,238! 96,238!")) + P(INK, poly("92,227 148,227 150,239 86,239"), poly("162,227 213,227 218,239 160,239"))
    out += P(b, tube("204,104 236,136 222,172", [50, 42, 32], 30, caps=True))
    out += P(a, shape("70,104! 104,66 170,56 218,78 230,122 210,184! 92,190! 74,150")) + P(b, shape("170,56! 218,78 230,122 210,184! 170,186! 186,120"))
    out += P(VEST, shape("88,168! 150,174 214,162! 218,206 158,200! 150,210! 88,204!")) + P(GOLD, poly("88,168 150,174 214,162 214,172 150,184 88,178"))
    # tally of the paths so far, chalked on its own chest
    out += "".join(f'<path d="M{x} 126l2 20M{x + 8} 126l2 20M{x + 16} 125l2 20M{x + 24} 125l2 20M{x - 4} 142l34-12" stroke="{horn}" stroke-width="3" stroke-linecap="round"/>' for x in (118, 156))
    out += P(a, tube("96,124 66,150 50,162", [50, 42, 32], 30, caps=True))
    # the head goes first, always
    out += P(horn, shape("104,46! 132,30 134,4 122,-8! 152,2 154,36 128,60!"), shape("62,44! 36,38 22,16 28,-2! 6,14 12,48 50,62!")) + P("#d9b98a", shape("122,-8! 134,4 132,18! 144,14!"), shape("28,-2! 22,16 27,28! 13,26!"))
    out += P(b, shape("112,62! 142,54 152,68! 134,82 112,80!")) + P(a, shape("50,44! 84,32 118,46 126,80 104,118! 52,120! 34,82"))
    out += P(b, shape("56,36! 72,24 80,34 92,22 104,42! 82,56 62,52!"))
    out += P(horn, shape("26,98! 50,86 88,90 104,108 94,132 56,138 28,124")) + P(INK, dot(44, 106, 5, 6), dot(66, 107, 5, 6), tube("44,126 62,128 80,121", [3, 4, 3], 14)) + f'<path d="M46 113q8 15 18 1" fill="none" stroke="{GOLD}" stroke-width="5"/>'
    out += eye(58, 72, "lid", (-4, 2), 10, b) + eye(88, 73, "open", (-4, 2), 9)
    plaster = lambda x, y, angle: P(WHITE, turn(box(x - 13, y - 5, x + 13, y + 5), angle, origin=(x, y)), turn(box(x - 13, y - 5, x + 13, y + 5), angle + 90, origin=(x, y))) + P(TONGUE, turn(box(x - 3, y - 3, x + 3, y + 3), angle, origin=(x, y)))
    out += plaster(108, 58, 40) + plaster(204, 96, 20)
    # in its fist the ball of thread, nearly used up
    out += f'<path d="M34 176C10 196 40 214 74 222S130 246 170 234S230 240 250 232" fill="none" stroke="{thread}" stroke-width="5" stroke-linecap="round"/>'
    out += P(thread, dot(34, 168, 19)) + f'<path d="M20 160q14-8 28 2M18 170q15-7 32 3M24 180q10-6 22 0" fill="none" stroke="#c94c42" stroke-width="3"/>'
    return out + P(b, *[tube(f"{52 - k * 3},{158 + k * 8} {42 - k * 3},{160 + k * 8}", [10, 9], 8, caps=True) for k in range(3)])


def toad():
    """A default list: def f(items=[]). Whatever one caller puts in, the next one finds."""
    a, b, c = "#a5a344", "#7d7c2c", "#efe2a6"
    out = shade(168, 240, 150)
    out += P(b, shape("214,238! 236,176 288,168 312,206 306,238!"))
    out += P(a, shape("34,238! 26,190 40,140 92,104 170,92 246,112 286,166 288,214 278,238!"))
    out += P(b, shape("214,102! 246,112 286,166 288,214 278,238! 226,238! 248,196 244,146"))
    # the belly shows what is still in there from the calls before
    sack = shape("78,238! 72,200 92,172 140,164 192,176 214,206 208,238!")
    out += P(c, sack)
    cards = (("1", 113, 214, -9, TONGUE), ("2", 147, 203, 7, "#5a6fc4"), ("3", 180, 215, -5, "#2f8f83"))
    for s, x, y, ang, tone in cards:
        out += P(tone, turn(box(x - 15, y - 17, x + 15, y + 17), ang)) + text(x, y + 8, s, 23, WHITE, ang)
    out += text(89, 226, "[", 42, b) + text(204, 226, "]", 42, b)
    # the mouth, far too wide and still open
    out += P(INK, shape("10,132! 60,118 128,118 196,142! 186,162 118,172 46,166"))
    out += P(TONGUE, tube("146,158 90,150 40,158 6,186", [26, 22, 16, 17], 40, caps=True).buffer(0))
    out += P(a, shape("8,141! 14,108 62,90 124,90 180,106 198,142! 128,121 60,121"))
    # the next caller's value is already stuck to the tongue
    out += P("#7d62b5", turn(box(-14, 172, 18, 206), 14)) + text(2, 198, "4", 24, WHITE, 14)
    for x, y, r, st in ((66, 82, 25, "lid"), (142, 84, 21, "open")):
        out += P(b if x > 100 else a, dot(x, y, r)) + eye(x - 3, y - 2, st, (-5, 2), r * .62, b)
    out += P(b, dot(222, 132, 8), dot(248, 158, 10), dot(214, 162, 6), dot(262, 194, 7), dot(24, 126, 2.6), dot(38, 118, 2.6))
    out += P(a, tube("52,182 34,206 42,232", [30, 24, 20], 20, caps=True)) + P(a, shape("8,239! 12,228 30,224 44,222 66,228 72,239!")) + P(a, shape("214,239! 220,220 246,214 274,224 284,239!"))
    return out


def deadlock():
    """Two locks, each holding the other one's key, each waiting for the other to go first."""
    out = shade(160, 240, 140)
    def lock(x, y, a, b, look, lean, state):
        g = lambda s: turn(s, lean, origin=(x, y + 40))
        ring = tube(f"{x - 34},{y + 6} {x - 36},{y - 44} {x},{y - 74} {x + 36},{y - 44} {x + 34},{y + 6}", [17] * 5, 50)
        o = P("#b9b2c4", g(ring)) + P("#8f879f", g(tube(f"{x + 12},{y - 73} {x + 36},{y - 44} {x + 34},{y + 6}", [17] * 3, 30)))
        o += P(a, g(shape(f"{x - 62},{y}! {x + 60},{y - 4}! {x + 66},{y + 60} {x + 54},{y + 104}! {x - 54},{y + 106}! {x - 66},{y + 60}"))) + P(b, g(shape(f"{x + 22},{y - 3}! {x + 60},{y - 4}! {x + 66},{y + 60} {x + 54},{y + 104}! {x + 18},{y + 105}! {x + 30},{y + 60}")))
        o += P(INK, dot(x, y + 66, 11), poly(f"{x - 5},{y + 70} {x + 5},{y + 70} {x + 10},{y + 92} {x - 10},{y + 92}"))
        return o + eye(x - 22, y + 30, state, look, 12, b) + eye(x + 16, y + 30, "lid", look, 11, b) + P(INK, poly(f"{x - 40},{y + 106} {x - 14},{y + 106} {x - 12},{y + 118} {x - 48},{y + 118}"), poly(f"{x + 14},{y + 105} {x + 40},{y + 105} {x + 46},{y + 118} {x + 12},{y + 118}"))
    def key(x, y, a, tone):
        k = join(dot(0, 0, 15).difference(dot(0, 0, 7)), box(12, -4, 48, 4), box(34, 2, 40, 14), box(43, 2, 48, 11))
        return P(tone, move(k, x, y, 1, a))
    out += lock(236, 120, "#5a6fc4", "#4356a3", (-5, 1), 5, "open")
    out += lock(94, 122, "#d9872a", "#b56c1c", (5, 0), -5, "lid")
    # arms crossed over each other: mine for yours, you first
    out += key(150, 58, -70, "#5a6fc4") + P("#b56c1c", tube("150,172 178,120 150,66", [18, 15, 14], 30, caps=True))
    return out + key(178, 232, -130, GOLD) + P("#4356a3", tube("290,176 262,226 186,226", [18, 15, 14], 30, caps=True))


def boiler():
    """A component that subscribes and never unsubscribes: it keeps everything, until it can't."""
    a, b, brass = "#8a4a3a", "#663327", "#f2a93b"
    water = "#8fd6c9"
    out = shade(140, 240, 118) + P(water, shape("4,238! 20,228 70,230 96,238!"), shape("190,238! 214,226 262,228 276,238!"))
    out += P("#5a3447", poly("76,206 98,206 92,238 66,238"), poly("170,206 192,206 202,238 176,238"))
    out += P(b, tube("204,120 246,112 250,70 238,44", [26, 24, 20, 22], 40)) + P(brass, turn(box(222, 36, 256, 48), 14))
    out += P("#d8d2de", dot(236, 22, 13), dot(254, 8, 17), dot(228, 0, 10), dot(270, 24, 9))
    out += P(a, shape("54,210! 40,150 54,84 96,56 168,56 212,84 226,150 212,210!")) + P(b, shape("156,55! 212,84 226,150 212,210! 160,210! 182,140"))
    out += P(brass, poly("44,106 222,106 224,117 42,117"), poly("44,186 221,186 219,197 47,197")) + P("#663327", *[dot(x, y, 2.6) for y in (111.5, 191.5) for x in (60, 92, 124, 156, 188, 212)])
    out += P("#5a3447", poly("100,40 164,40 168,58 96,58")) + P(brass, dot(132, 34, 11))
    # the gauge has been in the red for a while
    out += P(brass, dot(184, 84, 17)) + P(WHITE, dot(184, 84, 13)) + P(TONGUE, Polygon([(184, 84), (190, 72.5), (196.5, 80), (197, 88)])) + P(INK, turn(poly("182.5,86 183.5,72 184.5,72 185.5,86"), 72, origin=(184, 84)))
    # it holds its mouth shut, and it comes out anyway
    out += eye(86, 84, "open", (-4, 1), 14) + eye(126, 82, "lid", (-4, 1), 11, b)
    out += P(INK, shape("58,132! 90,140 150,134! 158,156 144,172 74,172 56,154")) + P(WHITE, *[poly(f"{x},{y} {x + 14},{y + 1} {x + 12},{y + 13} {x + 2},{y + 13}") for x, y in ((66, 135), (84, 137), (102, 138), (120, 137), (136, 135))])
    out += P(water, shape("60,152! 76,160 104,158 122,164 100,174 76,172! 60,176 40,196 24,230! 8,232! 20,186 40,164")) + P(water, shape("214,130! 226,140 236,170! 230,176 222,164"), shape("238,192! 244,204 238,212 232,204"), shape("30,96! 36,108 30,116 24,108"))
    out += P(a, tube("52,142 22,128 16,98", [26, 21, 18], 24, caps=True)) + P(INK, dot(16, 92, 12))
    return out


def centipede():
    """An endpoint without paging: you asked for the orders, so here are all of the orders."""
    page, edge, a, b = "#f6ead2", "#cdb890", "#3f6f8f", "#2f5570"
    out = shade(168, 240, 156)
    route = path("318,40 262,24 214,52 226,96 288,112 318,150 286,190 220,184 176,150 118,150")
    n = 15
    for i in range(n):
        x, y, tx, ty = frame(route, i / (n - 1))
        ang = math.degrees(math.atan2(ty, tx))
        legs = [LineString([(x + tx * d, y + ty * d), (x + tx * d - ty * s * 27, y + ty * d + tx * s * 27), (x + tx * (d + 7) - ty * s * 34, y + ty * (d + 7) + tx * s * 34)]).buffer(2.6) for d in (-5, 6) for s in (1, -1)]
        out += P(b, *legs)
        card = turn(box(x - 15, y - 21, x + 15, y + 21), ang, origin=(x, y))
        out += P(edge, move(card, 3, 3)) + P(page, card) + P((a, TONGUE, "#2f8f83")[i % 3], turn(box(x - 9, y - 14, x - 4, y + 12), ang, origin=(x, y))) + P(edge, turn(join(box(x, y - 14, x + 3, y + 8), box(x + 7, y - 14, x + 10, y + 14)), ang, origin=(x, y)))
    out += P(b, *[tube(p, [7, 6, 4], 14, caps=True) for p in ("84,196 78,220 62,236", "112,200 112,222 100,237", "136,192 146,216 140,236")])
    out += P(b, tube("66,96 44,70 18,66", [6, 5, 3], 20, caps=True), tube("92,86 84,56 62,40", [6, 5, 3], 20, caps=True)) + P(GOLD, dot(16, 66, 6), dot(60, 38, 6))
    out += P(a, shape("36,150 46,108 86,86 128,102 146,146 128,192 82,204 46,186")) + P(b, shape("112,94! 128,102 146,146 128,192 98,202! 124,150"))
    out += P(INK, shape("34,156! 62,164 104,158! 98,184 72,194 44,182")) + P(WHITE, poly("46,160 58,163 52,174"), poly("72,163 86,162 80,174")) + P(b, tube("42,184 30,196 40,206", [9, 8, 4], 14, caps=True), tube("84,196 76,210 88,216", [9, 8, 4], 14, caps=True))
    out += eye(60, 128, "open", (-4, 2), 14) + eye(96, 122, "lid", (-4, 2), 12, b)
    # 1 of 48,210
    return out + P(GOLD, turn(box(150, 206, 240, 232), -3)) + text(195, 225, "1/48210", 17, INK, -3)


def mosquito():
    """Injection: it goes in where you type your name, and it does not carry a name."""
    a, b, wing = "#6b5a94", "#4c3f70", "#cfdcea"
    out = shade(176, 240, 110)
    leg = lambda *p: P(b, *[tube(s, [6, 5, 3.5], 24, caps=True) for s in p])
    out += leg("196,150 236,120 262,236", "212,160 268,134 306,234")
    out += P(wing, shape("176,96! 190,30 246,2 268,18 246,66 196,106!")) + P("#a9bccf", shape("190,100! 246,46 312,40 320,60 278,90 204,114!"))
    # the belly is a syringe, and the plunger is right at the end
    g = lambda s: turn(s, 24, origin=(200, 130))
    out += P("#bfe0dd", g(box(204, 108, 306, 154))) + P(TONGUE, g(box(204, 113, 270, 149))) + P(WHITE, *[g(box(x, 108, x + 3, 122)) for x in (222, 238, 254, 270, 286)]) + P(b, g(box(304, 102, 312, 160)), g(box(312, 126, 336, 136)), g(box(334, 112, 342, 150)))
    out += P(a, shape("146,122 160,90 196,86 222,108 218,142 188,160 156,152")) + P(b, shape("190,86! 222,108 218,142 188,160! 202,124"))
    out += leg("180,150 158,184 150,236", "196,154 200,196 186,236", "166,146 126,168 108,234")
    out += P(b, tube("112,76 96,50 74,46", [5, 4, 3], 18, caps=True), tube("128,72 126,42 110,26", [5, 4, 3], 18, caps=True))
    out += P(a, shape("88,112 98,82 128,70 158,84 164,116 142,140 106,138"))
    out += P("#b9b2c4", poly("92,118 100,130 22,192 14,196 18,188")) + P(b, turn(box(82, 112, 104, 130), -40)) + P(TONGUE, dot(12, 206, 5, 7))
    out += eye(112, 104, "open", (-4, 3), 15) + eye(142, 100, "lid", (-4, 3), 12, b)
    # what it writes in the box
    return out + P(WHITE, box(-10, 214, 98, 240)) + P(b, box(-10, 236, 98, 240)) + text(44, 231, "' OR 1=1", 17, "#c2503a")


def peeker():
    """Leakage: it knew every answer in the exam, because it had read the exam."""
    a, b, c = "#c25b7c", "#99425f", "#f3b8c4"
    out = shade(160, 240, 140)
    arm = lambda s, w=(34, 24, 18, 10), t=b: P(t, tube(s, list(w), 50, caps=True))
    out += arm("206,166 262,150 288,104 262,74") + arm("210,186 270,196 312,170 304,136") + arm("120,170 60,156 32,116 54,84")
    paper = lambda x, y, ang, word: P("#f6ead2", turn(box(x - 27, y - 33, x + 27, y + 33), ang)) + P("#cdb890", *[turn(box(x - 18, y - 2 + 10 * i, x + 16 - 6 * i, y + 1 + 10 * i), ang, origin=(x, y)) for i in range(3)]) + text(x, y - 12, word, 17, "#c2503a", ang)
    out += paper(60, 58, -12, "TEST") + paper(256, 46, 14, "TEST") + P(b, dot(66, 88, 8), dot(48, 90, 7), dot(258, 78, 8), dot(272, 76, 7))
    out += P(a, shape("88,160! 76,96 104,38 160,18 216,38 240,96 226,160! 214,200 100,200")) + P(b, shape("178,20! 216,38 240,96 226,160! 214,200 178,202! 208,120"))
    out += arm("112,184 80,216 44,212 34,228", t=a) + arm("142,192 128,226 96,226 92,234", (34, 24, 16, 10), a) + arm("182,192 196,226 228,222 236,234", (34, 24, 16, 10), a) + arm("208,182 246,212 282,204 292,226", t=a)
    out += P(c, *[dot(x, y, r) for x, y, r in ((84, 208, 3.4), (66, 213, 3), (52, 216, 2.6), (242, 204, 3.4), (258, 208, 3), (272, 209, 2.6))]) + P(c, dot(196, 56, 7), dot(182, 40, 4.5), dot(208, 74, 4))
    # looking the other way, and not at all
    out += P(INK, dot(124, 108, 27), dot(180, 106, 25), box(146, 102, 160, 109)) + eye(124, 108, "lid", (-10, -5), 21, a) + eye(180, 106, "lid", (9, -6), 19, a)
    return out + P(INK, tube("134,158 148,152 164,158", [3, 5, 3], 14))


def rabbits():
    """fib(n) = fib(n - 1) + fib(n - 2), without writing anything down: each one calls two more."""
    tones = [("#b9a58c", "#96836b"), ("#d9c6a8", "#b5a182"), ("#f1e6d2", "#d8c4a2"), ("#f0dcb4", "#d3ba8a")]
    out = shade(160, 240, 148)

    def rabbit(x, y, k, d, flip=1):
        """x, y is where it sits."""
        a, b = tones[d]
        t = lambda s: move(affinity.scale(shape(s), flip, 1, origin=(0, 0)), x, y, k)
        o = P(b, t("10,-104! 22,-150 40,-172! 46,-140 30,-100!")) + P(a, t("-22,-104! -28,-154 -18,-182! 2,-150 4,-104!")) + P("#ee9f96", t("-17,-112! -21,-150 -16,-168! -5,-146 -6,-112!"))
        o += P(b, t("54,-22 72,-24 72,-4 56,0")) + P(a, t("-34,0! -44,-40 -20,-76 26,-74 58,-40 58,0!")) + P(b, t("26,-74! 58,-40 58,0! 20,0! 6,-20 26,-40!"))
        o += P(a, t("-50,-76 -36,-108 -2,-116 26,-98 26,-72 2,-54 -36,-56")) + P(a, t("-44,1! -42,-10 -24,-14 -8,-8 -6,1!"), t("6,1! 8,-12 34,-16 52,-6 54,1!"))
        o += P(TONGUE, move(dot(-48 * flip, -80, 5, 4), x, y, k)) + P(WHITE, t("-44,-66! -34,-66! -34,-54! -43,-54!"))
        ex, ey = x - 26 * flip * k, y - 88 * k
        return o + eye(ex, ey, "lid" if d == 0 else "open", (-3 * k * flip, 1.5 * k), 10 * k, b) + (eye(x - 2 * flip * k, y - 90 * k, "open", (-3 * k * flip, 1.5 * k), 8 * k) if d < 3 else "")
    for px, py, d, f in ((24, 238, 3, 1), (74, 238, 3, -1), (298, 238, 3, -1), (254, 238, 3, 1)):
        out += rabbit(px, py, .3, d, f)
    out += rabbit(160, 236, 1.12, 0)
    out += rabbit(66, 206, .56, 1) + rabbit(262, 206, .52, 1, -1)
    return out


def kraken():
    """Packets: they do arrive, but not in the order they were sent, and one of them is still in there."""
    a, b, c, cable = "#1f7a80", "#155c63", "#8fd6c9", "#f2a93b"
    out = shade(160, 240, 142)
    arm = lambda s, t=b, w=(32, 24, 17, 9): P(t, tube(s, list(w), 50, caps=True))
    out += arm("200,160 254,142 286,96 262,62") + arm("204,184 262,190 306,158 300,116") + arm("126,160 66,150 28,112 44,70")
    def packet(x, y, ang, n, tone):
        return P(tone, turn(box(x - 21, y - 17, x + 21, y + 17), ang)) + P(CREAM, turn(box(x - 21, y - 17, x + 21, y - 9), ang, origin=(x, y))) + text(x, y + 13, n, 20, WHITE, ang)
    out += packet(52, 52, -12, "3", TONGUE) + packet(262, 42, 10, "1", "#5a6fc4") + P(b, dot(46, 74, 7), dot(62, 72, 6), dot(256, 64, 7), dot(270, 65, 6))
    # the mantle, with its fins, leaning back a little
    out += P(b, shape("128,44! 96,34 84,58! 110,78 134,74!"), shape("200,38! 236,26 246,52! 220,74 196,72!"))
    out += P(a, shape("160,-6! 196,24 220,82 226,140 206,188! 112,190! 96,142 104,84 128,28")) + P(b, shape("160,-6! 196,24 220,82 226,140 206,188! 172,189! 196,130 186,60"))
    out += P(c, dot(150, 44, 5), dot(164, 62, 7), dot(144, 74, 4))
    # its own cable, three times round
    out += f'<path d="M98 176C140 196 186 190 222 158M102 158C136 182 190 176 226 138" fill="none" stroke="{cable}" stroke-width="6" stroke-linecap="round"/>'
    out += arm("110,178 76,214 42,206 30,228", a) + arm("144,186 132,226 100,224 92,236", a) + arm("180,186 192,226 226,222 234,236", a) + arm("208,178 244,214 282,202 296,228", a)
    out += P(c, *[dot(x, y, r) for x, y, r in ((82, 204, 3.6), (64, 210, 3), (50, 211, 2.6), (238, 205, 3.6), (256, 209, 3), (272, 206, 2.6))])
    out += f'<path d="M84 222C52 250 30 190 66 190S100 232 60 236S20 226 8 236" fill="none" stroke="{cable}" stroke-width="6" stroke-linecap="round"/>' + P(INK, turn(box(-12, 224, 10, 240), -14)) + P("#b9b2c4", turn(box(-22, 228, -12, 231), -14, origin=(-1, 232)), turn(box(-22, 234, -12, 237), -14, origin=(-1, 232)))
    out += eye(132, 116, "open", (-5, 2), 19) + eye(180, 112, "lid", (-4, 3), 15, b)
    return out + P(INK, shape("136,148! 154,142 176,147! 156,160")) + packet(300, 108, 24, "2", "#7d62b5") + P(b, dot(304, 128, 7))


def mudball():
    """The big ball of mud: everything in it depends on everything else, so nothing can be taken out."""
    a, b, c = "#8a6244", "#6b4a33", "#a87d59"
    out = shade(160, 240, 142)
    # what sticks out at the back
    out += P("#8494b8", tube("214,70 250,44 250,10", [20, 20, 20], 30), box(236, 4, 264, 14)) + P("#d2452f", turn(box(228, 84, 300, 118), 24)) + P("#a83222", *[turn(box(x, 84, x + 3, 118), 24, origin=(264, 101)) for x in (250, 274)], turn(box(228, 99, 300, 102), 24, origin=(264, 101)))
    out += P(GOLD, poly("96,58 62,10 70,4 110,48")) + P(CREAM, turn(box(40, -4, 92, 22), -16))+ f'<path d="M52 12l28-8M54 20l18-5" stroke="{b}" stroke-width="3"/>'
    out += P(a, shape("26,238! 14,206 34,176 26,134 60,112 78,70 126,62 156,40 200,54 224,88 264,106 270,150 296,180 300,238!"))
    out += P(b, shape("200,54! 224,88 264,106 270,150 296,180 300,238! 226,238! 244,190 216,150 226,112 196,90"))
    # half of a house somebody started, still with the light on
    out += P(CREAM, turn(poly("168,86 222,86 222,140 168,140"), 10)) + P("#3f6f8f", turn(poly("160,88 195,58 230,88"), 10, origin=(195, 113))) + P(GOLD, turn(box(178, 98, 194, 114), 10, origin=(195, 113))) + P(INK, turn(box(200, 108, 214, 140), 10, origin=(195, 113)))
    out += P(a, shape("150,150! 176,128 206,146 236,136 250,158! 236,186 170,184"))
    out += f'<path d="M62 108C96 92 128 108 120 132S60 150 74 170S150 176 176 166S262 168 276 206" fill="none" stroke="#2f8f83" stroke-width="6" stroke-linecap="round"/><path d="M232 110C260 130 214 176 250 196S220 226 196 214" fill="none" stroke="{TONGUE}" stroke-width="5" stroke-linecap="round"/>'
    gear = join(dot(0, 0, 17), *[turn(box(-4, -23, 4, -14), i * 45, origin=(0, 0)) for i in range(8)]).difference(dot(0, 0, 6))
    out += P("#aebbd6", move(gear, 250, 176, 1, 10)) + P(a, shape("222,190! 240,178 282,190 290,216! 226,214!"))
    # the face is wherever there was room left
    out += eye(70, 130, "open", (-5, 1), 17) + eye(112, 122, "lid", (-5, 2), 13, b)
    out += P(INK, shape("36,166! 70,178 122,164! 126,194 96,212 58,206 42,188")) + P("#d2452f", turn(box(54, 169, 72, 182), 8)) + P(WHITE, turn(box(80, 170, 96, 184), -4)) + P("#aebbd6", turn(box(102, 165, 116, 180), -12))
    out += P(c, *[dot(x, y, r) for x, y, r in ((142, 66, 6), (126, 80, 4), (48, 200, 4.5), (150, 200, 7), (166, 214, 4), (206, 200, 5))])
    return out + P(b, shape("2,239! 8,226 30,222 44,230 48,239!"), shape("288,239! 292,224 312,222 322,239!"), tube("40,150 12,142 2,164", [22, 18, 13], 20, caps=True), dot(4, 190, 5, 8), dot(300, 168, 5, 7))


def crab():
    """A merge conflict: the same crate, both claws are right, and neither of them lets go."""
    a, b, c = "#d9573f", "#a93f2c", "#f6d9b0"
    out = shade(160, 240, 130)
    out += P(b, *[tube(p, [12, 10, 5], 24, caps=True) for p in ("92,196 52,196 38,234", "104,210 74,216 64,238", "228,196 268,196 282,234", "216,210 246,216 256,238")])
    # the crate, already coming apart down the middle
    left, right = poly("104,20 156,24 148,40 160,52 150,68 158,84 102,82"), poly("218,18 168,24 160,40 172,52 162,68 170,84 220,80")
    out += P("#5a6fc4", turn(left, -5)) + P("#2f8f83", turn(right, 5)) + P(INK, turn(box(110, 28, 114, 76), -5, origin=(130, 52)), turn(box(208, 26, 212, 74), 5, origin=(190, 52)), extra=' opacity=".35"') + text(133, 59, "<<<", 19, WHITE, -5) + text(190, 59, ">>>", 19, WHITE, 5)
    out += P(a, tube("96,166 44,150 42,106", [26, 22, 20], 30, caps=True)) + P(b, tube("224,166 276,150 278,106", [26, 22, 20], 30, caps=True))
    claw = lambda x, f, tone, tone2: P(tone, move(affinity.scale(shape("-20,40! -42,10 -36,-26 -6,-44 34,-42! 12,-26 2,-10 10,4! 40,-10! 44,10 22,34 4,42!"), f, 1, origin=(0, 0)), x, 78)) + P(tone2, move(affinity.scale(shape("10,4! 40,-10! 44,10 22,34 4,42! 14,22"), f, 1, origin=(0, 0)), x, 78))
    out += claw(58, 1, a, b) + claw(264, -1, a, b)
    out += P(a, shape("72,178! 84,138 122,118 160,114 200,118 236,138 250,178! 236,214 200,228 122,228 86,214")) + P(b, shape("200,118! 236,138 250,178! 236,214 200,228! 176,228! 208,196 212,150"))
    out += P(a, tube("134,128 130,112 128,104", [10, 9, 8], 10), tube("186,128 190,112 192,104", [10, 9, 8], 10)) + P(a, dot(126, 100, 19)) + P(b, dot(194, 100, 19)) + eye(126, 100, "lid", (-5, -4), 15, b) + eye(194, 100, "open", (5, -4), 15)
    out += P(c, shape("110,206! 126,186 192,186 212,206! 196,222 126,222")) + P(INK, tube("136,170 160,160 184,170", [4, 6, 4], 20)) + P(b, dot(96, 166, 5), dot(108, 152, 4), dot(94, 184, 3.5))
    return out


def colossus():
    """A join without a condition: every row stands next to every other row, and it has no idea why it got so big."""
    a, b, c, teal = "#c98b4e", "#9a6234", "#f6e7c8", "#2f8f83"
    out = shade(160, 246, 140)

    def rows(x, y, w, n, angle=0, h=17, at=0, origin=None):
        """n copies of the same two columns. Only the first number changes, and it isn't trying."""
        o = origin or (x + w / 2, y)
        cells = lambda l, r: [turn(box(x + l, y + i * h + 2, x + r, y + (i + 1) * h - 1), angle, origin=o) for i in range(n)]
        return P(b, turn(box(x - 3, y - 1, x + w + 3, y + n * h + 2), angle, origin=o)) + P(c, *cells(0, w * .3 - 2)) + P(a, *[q for i, q in enumerate(cells(w * .3 + 1, w)) if (i + at) % 2 == 0]) + P(teal, *[q for i, q in enumerate(cells(w * .3 + 1, w)) if (i + at) % 2])

    # legs, then the arm behind, the body, and the arm in front that is already picking up the next table
    out += rows(96, 176, 50, 4) + rows(170, 176, 50, 4, at=1) + P(b, box(84, 236, 150, 246), box(164, 236, 230, 246))
    out += rows(226, 92, 42, 7, -24, origin=(247, 92))
    out += rows(82, 78, 150, 6, h=17)
    out += rows(44, 96, 42, 6, 26, origin=(65, 96))
    # where the condition belongs
    plate = turn(box(116, 104, 204, 148), -3)
    out += P(INK, plate) + text(160, 132, "ON ?", 24, GOLD, -3)
    # the head is the table header, the only part that isn't repeated
    out += P(b, poly("98,20 216,14 220,84 102,86")) + P(VEST, poly("94,12 222,4 223,24 95,31")) + P(c, turn(box(104, 14, 134, 21), -4), turn(box(142, 11, 172, 18), -4), turn(box(180, 8, 212, 15), -4))
    out += eye(132, 50, "open", (-4, 2), 13) + eye(176, 47, "lid", (-4, 2), 13, a) + P(INK, shape("126,72! 150,68 186,69! 184,76 150,76 128,79!"))
    # its hands, and a table in the near one
    out += P(b, dot(20, 196, 17), dot(300, 188, 17))
    out += P(c, turn(box(-26, 196, 26, 236), -10)) + P(TONGUE, turn(box(-26, 196, 26, 206), -10, origin=(0, 216))) + P(b, *[turn(box(-22, 211 + 8 * i, 20, 214 + 8 * i), -10, origin=(0, 216)) for i in range(3)], dot(14, 200, 9))
    return out


def djinn():
    """Undefined: three wishes, and every time a beautifully wrapped box with nothing in it."""
    a, b, c, lamp, lamp2 = "#8a4fa3", "#683a80", "#c79ad6", GOLD, GOLD_DARK
    out = shade(176, 240, 120)
    # smoke, out of the lamp's spout
    out += P(b, tube("70,206 70,178 112,182 168,196 214,172", [12, 22, 34, 56, 92], 50)) + P(c, *[dot(x, y, r) for x, y, r in ((44, 180, 6), (56, 160, 4), (262, 198, 7), (280, 182, 4))])
    out += P(lamp, shape("104,210! 140,204 212,204 250,212! 238,232 208,238 148,238 120,230 92,222 58,206! 72,200 92,206")) + P(lamp2, shape("212,204! 250,212! 238,232 208,238! 176,238! 206,228 218,216"), box(150, 234, 210, 242))
    out += P(lamp2, tube("240,212 276,196 286,220 250,232 226,230", [8, 9, 8, 6], 30))
    # the body
    out += P(a, shape("150,186! 120,150 112,116 134,96 180,90 226,96 250,118 242,156 220,184! 196,176 176,188")) + P(b, shape("226,96! 250,118 242,156 220,184! 206,178! 222,150 220,120 204,94!"))
    out += P(b, tube("236,116 276,132 290,98 270,70", [34, 28, 20, 15], 40, caps=True)) + P(b, dot(268, 62, 14), tube("268,62 262,44", [8, 6], 8, caps=True), tube("274,62 276,42", [8, 6], 8, caps=True), tube("280,66 290,50", [8, 6], 8, caps=True))
    out += P(lamp, turn(box(276, 96, 304, 106), 14))
    # the head, under the lamp's own lid
    out += P(a, shape("136,92! 124,60 142,30 182,24 218,36 226,66 212,96! 190,108 156,108")) + P(b, shape("208,30! 226,50 226,72 212,96! 196,106! 206,76 202,46"), shape("222,58! 250,40 246,66 222,76!"))
    out += P(lamp, shape("128,40! 140,10 176,-2 210,8 228,36! 178,24")) + P(lamp2, shape("210,8! 228,36! 200,28! 194,6!"), shape("126,44! 176,26 230,40! 228,48! 178,36 130,52!")) + P(lamp, dot(174, -10, 10)) + P(lamp2, tube("174,-18 168,-30 176,-38", [8, 6, 2], 12))
    out += eye(152, 62, "open", (-5, 1), 15) + eye(190, 60, "lid", (-4, 2), 13, b)
    out += P(INK, shape("136,84! 160,90 198,82! 190,98 160,102 142,96")) + P(WHITE, poly("150,87 166,89 165,95 152,94")) + P(c, dot(212, 84, 5, 3.4))
    # the wish, as delivered
    out += P(a, tube("134,118 92,138 62,112", [32, 26, 18], 36, caps=True)) + P(lamp, turn(box(66, 112, 94, 122), 38)) + P(a, dot(50, 104, 15))
    out += P(CREAM, poly("2,46 84,40 88,92 8,98")) + P("#d9b98d", poly("64,41.5 84,40 88,92 68,93.5")) + P(INK, poly("8,52 78,47 78,54 9,59")) + P(TONGUE, poly("32,57 44,56 48,95 36,96"))
    out += P(CREAM, turn(poly("-4,10 84,4 86,20 -2,26"), -20, origin=(84, 20))) + P(TONGUE, turn(box(30, 7, 43, 24), -23, origin=(84, 20))) + P(a, tube("38,104 30,92", [11, 9], 8, caps=True), tube("50,102 46,88", [11, 9], 8, caps=True), tube("62,102 62,88", [11, 9], 8, caps=True))
    return out + P(INK, turn(box(104, 128, 214, 156), -4, origin=(160, 142))) + text(159, 149, "undefined", 18, GOLD, -4)


def ooze():
    """Overflow: the box was 240 wide. What is in it was not asked."""
    a, b, c, wood, wood2 = "#d65a8a", "#b03f6e", "#f2a6c0", "#5a6fc4", "#43549c"
    out = shade(166, 240, 150)
    # the box, seen from the front, with a corner already giving way
    out += P(wood2, box(92, 54, 254, 232)) + P(VEST, box(106, 68, 240, 220))
    # it comes over the top, through the side and out at the bottom
    out += P(b, shape("228,90! 268,96 296,120 290,150 308,176 300,206 320,238! 210,238!")) + P(b, shape("120,70! 124,34 150,14 190,10 224,26 236,60! 236,90! 120,90!"))
    body = shape("110,80! 116,48 140,24 172,20 204,32 220,58 232,76! 240,110 236,150 244,190 262,214 274,238! 24,238! 30,216 58,206 78,184 74,150 84,118")
    out += P(a, body) + P(b, shape("204,32! 220,58 232,76! 240,110 236,150 244,190 262,214 274,238! 232,238! 214,196 206,150 212,100"))
    # the front edge of the box is still pretending
    out += P(wood, poly("88,226 88,128 102,132 104,226"), poly("240,222 244,52 258,52 258,238 92,238 92,224"), poly("88,92 88,48 128,46 126,60 102,62 102,96"), poly("206,58 206,45 258,44 258,58")) + P(wood2, turn(box(70, 96, 84, 128), -24))
    out += P(a, shape("92,216! 130,206 190,214 224,210 236,220! 230,240! 214,228 200,240! 176,226 158,240! 128,232 110,240! 20,240! 40,222")) + P(b, shape("214,218! 236,218! 232,240! 214,230"))
    # drips, and things that used to have a place of their own
    out += P(a, shape("206,34! 232,30 262,36 282,50 288,72 284,98 276,106 268,98 268,76 260,66 254,70 252,88 245,94 239,86 238,66 226,60!"), dot(277, 124, 6, 9)) + P(c, dot(140, 48, 7, 5), dot(154, 40, 4), dot(96, 170, 5, 7), dot(70, 222, 8, 4))
    out += P(GOLD, turn(box(180, 176, 232, 196), 14)) + text(206, 191, "OK", 13, INK, 14) + P(CREAM, turn(box(20, 196, 64, 228), -12)) + P("#2f8f83", turn(poly("25,223 38,206 47,216 52,210 60,223"), -12, origin=(42, 212))) + P(GOLD, dot(51, 203, 4))
    out += P(a, shape("14,240! 22,222 44,224 62,218 78,240!"))
    # the ruler somebody held up to it
    out += eye(128, 96, "open", (-6, 2), 20) + eye(178, 84, "lid", (-5, 3), 16, b) + eye(158, 46, "open", (-2, -3), 8)
    out += P(INK, shape("96,136! 130,148 176,142 204,124! 206,156 178,180 136,184 108,168")) + P(WHITE, poly("116,144 130,147 124,158"), poly("160,145 176,142 170,157"), poly("142,183 152,183 148,170")) + P(TONGUE, shape("132,182! 140,168 166,166 184,174! 160,184"))
    return out


def phoenix():
    """Rerender: you changed one feather, so it burned down and came back whole. Twice, in development."""
    a, b, c, d = "#f08a2c", "#c95a1e", "#ffd166", "#d2452f"
    wing = shape("188,124! 206,84 246,48 300,18! 296,50! 322,46! 308,78! 328,84! 300,110! 312,124! 266,146 222,160!")
    bird = join(shape("96,92! 92,62 112,42 138,44 156,62 158,92 182,116 214,134 226,166 208,198 168,208 134,196 118,164 122,130"), wing)
    out = shade(170, 240, 130)
    # the two before this one, not quite gone
    out += P("#7c6fb0", move(bird, 40, -6), extra=' opacity=".3"') + P("#7c6fb0", move(bird, 20, -3), extra=' opacity=".45"')
    # tail: flames, each with a cooler tip
    tail = ("206,176 256,172 290,196 330,178", "204,188 250,200 282,226 322,216", "210,166 262,150 304,160 334,138")
    out += P(d, *[tube(t, [34, 26, 18, 2], 30) for t in tail]) + P(c, *[tube(t, [14, 12, 8, 1], 30) for t in tail])
    out += P(d, wing) + P(a, shape("188,124! 210,92 244,64 280,44! 276,68! 300,68! 284,92! 298,100! 270,122 226,148!")) + P(c, shape("196,126! 218,104 246,86! 244,102! 262,102! 240,126 216,140!"))
    # the body
    out += P(a, shape("96,92! 92,62 112,42 138,44 156,62 158,92 182,116 214,134 226,166 208,198 168,208 134,196 118,164 122,130")) + P(b, shape("182,116! 214,134 226,166 208,198 168,208! 190,186 196,156")) + P(CREAM, shape("124,134! 138,146 158,150 176,146! 178,178 156,196 134,186 122,162"))
    out += P(d, shape("112,46! 96,22 104,-4! 116,12 124,20! 122,-2 138,-16! 138,10 146,22! 156,10 168,8! 158,26 152,48! 134,40"))+ P(c, shape("120,44! 114,26 118,16! 128,30! 132,10! 140,30! 148,26! 144,46!"))
    out += P(VEST, shape("98,70! 72,74 54,90 52,104! 70,96 92,98 100,92!")) + P("#8474b0", shape("98,70! 72,74 54,90! 76,84 100,84!"))
    out += eye(118, 68, "open", (-4, 1), 13) + P(b, turn(box(104, 50, 134, 57), 14))
    # the counter goes up whether you look or not
    out += P(VEST, turn(box(126, 152, 178, 180), 5)) + text(152, 173, "x 2", 18, GOLD, 5)
    # legs in its own ashes
    out += P(GOLD_DARK, *[tube(t, [7, 6, 6], 12, caps=True) for t in ("152,202 146,216 148,230", "178,204 178,216 182,230")])
    out += P("#8d8798", shape("70,240! 92,226 124,230 146,218 176,226 200,218 224,230 252,228 270,240!")) + P("#6c667a", shape("146,240! 168,230 200,234 224,230! 252,228 270,240!"))
    out += P(c, *[dot(x, y, r) for x, y, r in ((108, 234, 3), (160, 232, 3.4), (212, 231, 2.6), (74, 206, 3.4), (60, 182, 2.4), (90, 176, 2.6))])
    return out + P(CREAM, shape("84,236! 88,218 100,210! 104,218! 112,212! 120,222 122,236!")) + P("#e3c193", shape("112,212! 120,222 122,236! 108,236! 112,224"))


def storm():
    """A broadcast in a loop of cables: everybody passes it on, until nobody hears anything else."""
    a, b, c, cable = "#7a7f9e", "#5b5f7d", "#a9adc6", "#f2a93b"
    out = shade(162, 240, 128)
    # the loop, its back half
    out += f'<path d="M38 176C60 138 264 132 288 172" fill="none" stroke="{GOLD_DARK}" stroke-width="7"/>'
    out += P(b, shape("58,148! 34,136 34,104 62,98! 58,62 92,42 118,56! 134,14 190,10 208,44! 244,34 272,60 262,92! 294,100 296,138 268,148!"))
    out += P(a, shape("58,148! 34,136 34,104 62,98! 58,62 92,42 118,56! 130,22 168,12 190,24! 172,40 176,66! 206,62 224,88 212,110! 236,118 240,140 226,148!"))
    out += P(c, shape("70,92! 72,68 94,58 110,64! 92,70 84,92!"), shape("134,42! 142,28 160,24! 148,34 146,46!"))
    # what comes out of it
    bolt = lambda x, y, k, n=0: P(GOLD, move(poly("0,0 22,0 12,28 28,28 -6,78 2,42 -14,42"), x, y, k, n))
    out += bolt(104, 146, .98, 6) + bolt(214, 146, 1.06, -6)
    horn = lambda x, y, k, n, t, t2: P(t, move(poly("0,-7 34,-24 34,24 0,7"), x, y, k, n)) + P(t2, move(dot(34, 0, 7, 24), x, y, k, n)) + P(INK, move(dot(35, 0, 4, 16), x, y, k, n))
    out += horn(56, 76, 1, 208, TONGUE, "#c94c42") + horn(228, 44, 1, -52, "#2f8f83", "#22736a") + horn(272, 110, .95, 12, "#5a6fc4", "#43549c") + horn(106, 40, .85, 246, "#7d62b5", "#5f4894")
    # the face
    out += eye(104, 96, "open", (-5, 2), 17) + eye(154, 90, "open", (-5, 2), 14)
    out += P(b, turn(box(84, 72, 120, 80), 14), turn(box(140, 68, 170, 75), -12)) + P(INK, shape("88,120! 126,128 168,116! 172,138 130,148 94,140")) + P(WHITE, poly("100,122 114,125 108,133"), poly("142,125 156,121 152,131")) + P(TONGUE, shape("112,143! 128,134 150,138! 134,147"))
    # the front half, with the switches that keep passing it on
    out += f'<path d="M38 176C40 216 282 222 288 172" fill="none" stroke="{cable}" stroke-width="8" stroke-linecap="round"/>'
    def switch(x, y, n):
        return P(VEST, turn(box(x - 24, y - 11, x + 24, y + 11), n)) + P("#8fd6c9", *[turn(box(x - 18 + i * 10, y - 4, x - 12 + i * 10, y + 4), n, origin=(x, y)) for i in range(3)]) + P(TONGUE, turn(dot(x + 16, y, 3.4), n, origin=(x, y)))
    return out + switch(52, 194, 24) + switch(160, 210, 0) + switch(270, 196, -22)


def ram():
    """A forced push: head down, straight at the branch everybody else is on."""
    wool, wool2, skin, horn, horn2 = "#4f4668", "#3b3350", "#c9a98a", "#e3c193", "#b98f5d"
    out = shade(186, 240, 130)
    # the fence it has already been through
    out += P("#8a5f3c", turn(box(-2, 118, 12, 190), -34), turn(box(-20, 196, 54, 208), 20), turn(box(20, 60, 60, 70), -52)) + P("#c4824f", turn(box(-14, 212, 60, 222), -7))
    leg = lambda s, t: P(t, tube(s, [24, 15, 12], 24)) + P(INK, dot(float(s.split()[-1].split(",")[0]), 232, 9, 6))
    out += leg("262,178 290,202 296,230", wool2) + leg("166,186 142,206 120,228", wool2) + leg("240,186 252,210 244,232", skin) + leg("186,190 178,212 158,232", skin)
    out += P(wool, tube("292,126 312,118 318,132", [16, 14, 10], 14, caps=True))
    bumps = [(146, 116, 30), (170, 92, 31), (204, 82, 32), (240, 88, 32), (270, 110, 31), (280, 146, 29), (262, 176, 28), (226, 188, 28), (188, 186, 28), (156, 168, 29)]
    out += P(wool2, *[dot(x + 5, y + 4, r) for x, y, r in bumps]) + P(wool, *[dot(x, y, r) for x, y, r in bumps[:-4]], dot(160, 160, 27), shape("140,110 210,80 270,110 262,150 200,172 146,160"))
    out += f'<path d="M196 104a13 13 0 1 1 13 15M236 112a13 13 0 1 1 11 16M178 138a12 12 0 1 1 12 13" fill="none" stroke="{wool2}" stroke-width="5" stroke-linecap="round"/>'
    out += P(VEST, turn(box(202, 128, 276, 160), -5)) + text(239, 152, "--force", 15, GOLD, -5)
    # the head, as low as it goes
    out += P(skin, shape("132,112! 104,116 72,146 52,178 60,198 84,202 112,186 144,160!")) + P("#a8866a", shape("144,160! 112,186 84,202 64,199! 92,186 118,160 134,132!"))
    out += P(INK, dot(62, 184, 4, 5), tube("66,200 80,194 92,186", [2.5, 3.6, 2.5], 12)) + P("#d8d2e0", dot(38, 196, 9), dot(24, 188, 6), dot(32, 210, 5))
    out += P(wool, dot(128, 100, 18), dot(110, 110, 13)) + eye(98, 150, "lid", (-4, 2.5), 11, "#a8866a") + P(wool2, turn(box(86, 132, 116, 139), -24))
    # a horn is a spiral, and so is the argument
    spiral = "118,104 142,76 178,84 190,116 172,146 142,148 128,126 144,110 160,120"
    out += P(horn2, tube(spiral, [30, 30, 28, 25, 22, 18, 14, 10, 6], 90, caps=True)) + P(horn, tube("116,101 141,73 176,80 187,114 170,143 142,145 129,126 144,111 159,119", [22, 22, 20, 18, 15, 12, 9, 7, 4], 90, caps=True))
    line = path(spiral)
    for i in range(1, 13):
        x, y, tx, ty = frame(line, .03 + i * .052)
        w = 13 - i * .62
        out += P(horn2, LineString([(x - ty * w, y + tx * w), (x + ty * w, y - tx * w)]).buffer(1.5))
    return out


def monolith():
    """A distributed monolith: cut into nine services, and not one of them can move alone."""
    a, b, c, rope = "#a7a2b4", "#7f7a90", "#c9c5d3", "#d2452f"
    out = shade(156, 240, 118)
    block = lambda p, q, n=0: P(a, turn(poly(p), n)) + P(b, turn(poly(q), n, origin=turn_at(p)))
    turn_at = lambda p: affinity.rotate(poly(p), 0).envelope.centroid.coords[0]
    feet = lambda x: P(b, tube(f"{x},214 {x - 2},226 {x - 4},233", [13, 11, 11], 10), shape(f"{x - 24},240! {x - 20},229 {x},227 {x + 10},240!"))
    out += feet(112) + feet(160) + feet(212)
    # bottom row, chin row, nose row, brow row, top: each a little out of place
    out += block("78,182 142,178 146,216 84,218", "130,179 142,178 146,216 134,216", -2) + block("150,182 198,180 200,216 152,216", "188,180 198,180 200,216 190,216", 1) + block("206,178 246,182 244,218 208,216", "234,181 246,182 244,218 232,217", 4)
    out += block("62,136 150,132 152,172 74,176", "138,133 150,132 152,172 140,173", 1) + block("160,130 240,134 244,172 162,170", "226,133 240,134 244,172 230,171", -3)
    out += block("46,122 76,74 130,74 134,126 56,130", "120,74 130,74 134,126 122,127", -2) + block("140,72 236,78 236,124 142,122", "222,77 236,78 236,124 222,124", 2)
    out += block("72,30 148,24 148,66 62,70", "136,25 148,24 148,66 136,67", -3) + block("156,18 226,28 234,68 158,64", "214,26 226,28 234,68 222,67", 3)
    out += P(c, poly("84,8 186,-4 196,10 82,22")) + P(b, poly("186,-4 196,10 188,11 178,-3"))
    # every one of them tied to every other one
    for p in ("104,46 196,44 190,98 98,98 104,154 200,150 224,198 174,198 112,198", "196,44 98,98 200,150 112,198", "104,46 190,98 104,154 174,198"):
        out += P(rope, LineString([tuple(map(float, q.split(","))) for q in p.split()]).buffer(1.9))
    knots = ((104, 46), (196, 44), (190, 98), (104, 154), (200, 150), (224, 198), (174, 198), (112, 198))
    out += P(rope, *[dot(x, y, 6.5) for x, y in knots]) + P("#a83222", *[dot(x + 1.5, y + 1.5, 3) for x, y in knots])
    # the face is spread over four services
    out += P(b, poly("58,70 140,60 142,72 60,82")) + eye(92, 92, "lid", (-4, 2), 12, b) + eye(128, 88, "open", (-4, 2), 10)
    return out + P(INK, shape("70,150! 96,144 138,146! 136,156 104,158 76,162!")) + P(c, dot(212, 110, 4), dot(222, 50, 5), dot(222, 160, 4))


def moth():
    """DELETE without WHERE: it was only asked to take one row."""
    a, b, c, page, page2, line = "#8c7a5e", "#6a5a43", "#c4b08a", "#f6e3c4", "#dcc194", "#b98f5d"
    out = shade(166, 240, 118)
    upper = lambda m: shape("166,104! 128,52 70,10 10,2! -6,48 6,96 40,126! 100,138 158,132!") if m else shape("180,104! 214,50 262,10 318,0! 336,48 322,98 290,128! 236,138 186,132!")
    lower = lambda m: shape("160,126! 104,132 58,142 38,172! 54,214 96,224 130,206! 156,176 164,150!") if m else shape("184,126! 240,132 280,142 300,176! 280,216 240,226 208,206! 186,176 180,150!")
    # the wings are pages, and it has eaten its way through both
    holes = [dot(x, y, r, ry) for x, y, r, ry in ((8, 30, 13, 11), (52, 60, 15, 12), (68, 72, 11, 10), (30, 122, 14, 10), (106, 100, 10, 8), (74, 190, 13, 11), (100, 218, 12, 10), (296, 24, 11, 9), (308, 92, 17, 14), (262, 62, 14, 12), (250, 72, 10, 9), (226, 104, 9, 8), (286, 196, 14, 12), (246, 178, 10, 9))]
    bite = join(*holes)
    for m in (0, 1):
        out += P(page2, lower(m).difference(bite)) + P(line, *[box(30, y, 310, y + 4).intersection(lower(m).buffer(-10)).difference(bite.buffer(3)) for y in (152, 168, 184, 200)])
    for m in (0, 1):
        out += P(page, upper(m).difference(bite)) + P(line, *[box(-10, y, 340, y + 4).intersection(upper(m).buffer(-11)).difference(bite.buffer(3)) for y in (24, 42, 60, 78, 96, 114)])
        out += P("#d2452f", (box(128, -10, 131, 150) if m else box(214, -10, 217, 150)).intersection(upper(m).buffer(-4)).difference(bite))
    # crumbs of what used to be everybody's orders
    out += P(page2, *[turn(box(x, y, x + 9, y + 6), n) for x, y, n in ((92, 232, 12), (118, 226, -20), (212, 231, 30), (238, 234, -8), (64, 228, 40))])
    # a fat furry body, with more hands than it needs
    out += P(b, *[tube(t, [8, 6, 4], 16, caps=True) for t in ("160,150 138,164 122,156", "160,166 136,184 116,180", "186,150 208,166 222,158", "186,166 210,184 228,182")])
    out += P(a, shape("172,112! 196,130 200,170 190,210 174,232! 156,210 146,170 150,130")) + P(b, *[shape(f"{172 - w},{y}! 172,{y + 9} {172 + w},{y}! {170 + w},{y + 9} 172,{y + 19} {174 - w},{y + 9}!") for w, y in ((25, 158), (23, 180), (16, 202))])
    out += P(c, *[dot(172 + 24 * math.cos(k * .785), 124 + 13 * math.sin(k * .785), 12) for k in range(8)], dot(172, 124, 22))
    out += P(a, shape("136,92 142,66 170,54 200,66 206,92 192,112 170,118 148,110"))
    out += P(b, tube("156,62 140,34 112,26", [5, 4, 3], 20, caps=True), tube("186,62 200,34 228,28", [5, 4, 3], 20, caps=True), *[tube(f"{x},{y} {x - 5},{y + 13}", [4, 2], 6) for x, y in ((144, 38), (134, 32), (124, 28), (114, 26))], *[tube(f"{x},{y} {x + 5},{y + 13}", [4, 2], 6) for x, y in ((197, 38), (207, 32), (217, 29), (227, 28))])
    out += eye(152, 84, "open", (-4, 2), 15) + eye(186, 84, "open", (-4, 2), 13) + P(b, turn(box(134, 66, 168, 74), 16), turn(box(174, 66, 204, 74), -16))
    out += P(INK, shape("152,104! 168,110 188,104! 182,118 160,118")) + P(WHITE, poly("158,106 166,108 162,113"), poly("172,109 181,106 177,113"))
    # the row it is on now
    return out + P(page, turn(box(92, 146, 122, 162), -18)) + P(line, turn(box(97, 152, 112, 156), -18, origin=(107, 154))) + P(VEST, turn(box(130, 186, 216, 212), -4)) + text(173, 205, "DELETE", 18, GOLD, -4)


def chameleon():
    """Loose equality: it is whatever you compare it with."""
    a, b, c, d, bark, bark2 = "#6aa84f", "#4d8038", "#f2a93b", "#d9872a", "#8a5f3c", "#6f4a2d"
    out = shade(176, 240, 130)
    # the branch is two lines, and you need three
    out += P(bark, tube("2,196 120,190 240,198 340,188", [13, 15, 13, 9], 40, caps=True), tube("18,226 140,220 240,228 322,220", [11, 13, 11, 7], 40, caps=True)) + P(bark2, tube("2,201 120,196 240,204 340,191", [4, 6, 5, 2], 40), tube("18,230 140,225 240,233 322,223", [4, 5, 4, 2], 40))
    # a tail that goes round and round
    tail = "238,146 288,150 318,116 300,78 262,80 254,108 276,118 286,104"
    out += P(d, tube(tail, [44, 32, 24, 19, 15, 12, 9, 6], 80, caps=True)) + P(c, tube("238,142 286,146 314,115 298,81 264,83 258,106 274,114 283,104", [34, 24, 17, 13, 10, 8, 6, 3], 80, caps=True))
    # the body: one half says 1, the other says "1"
    body = shape("92,120! 104,74 146,46 196,48 236,78 256,126! 246,160 200,176 140,174 104,156")
    left = shape("60,20! 176,20! 166,64 182,98 166,130 178,190! 60,190!")
    out += P(b, tube("214,150 232,172 226,190", [22, 15, 12], 20, caps=True), tube("126,150 112,172 118,190", [22, 15, 12], 20, caps=True))
    out += P(c, body) + P(a, body.intersection(left)) + P(d, shape("256,126! 246,160 200,176 170,175! 176,160 214,154 236,132").difference(left)) + P(b, shape("92,130! 104,156 140,174 178,175! 172,160 134,154 108,136").intersection(left))
    ridge = [(112, 64), (128, 53), (146, 46), (165, 43), (184, 44), (203, 49), (221, 60), (236, 75)]
    out += P(b, *[dot(x, y, 7) for x, y in ridge[:4]]) + P(d, *[dot(x, y, 7) for x, y in ridge[4:]])
    out += text(140, 122, "1", 54, "#e3f0d4", -4) + text(214, 122, '"1"', 42, "#fff1bd", 5)
    # feet hold on to both lines
    foot = lambda x, y, f, t: P(f, tube(t, [22, 15, 11], 20, caps=True), *[tube(f"{x},{y} {x + k},{y + 11}", [9, 6], 8, caps=True) for k in (-11, 0, 11)])
    out += foot(152, 188, a, "138,148 140,172 152,186") + foot(204, 192, c, "206,150 216,172 204,190")
    # the head: a helmet, and two eyes with separate opinions
    out += P(a, shape("126,58! 104,22 82,16! 72,44 40,66 14,86! 12,98 30,108 70,116 108,112 130,92!")) + P(b, shape("126,58! 104,22 82,16! 94,36 104,70 112,108! 130,92!")) + P(INK, tube("16,96 48,100 80,92", [3, 4.6, 3], 20))
    out += P(b, dot(72, 66, 23)) + P(a, dot(69, 65, 18)) + eye(66, 65, "open", (-4, 1), 11) + P(b, dot(36, 62, 14)) + eye(34, 61, "open", (2, -4), 8)
    out += P(c, dot(96, 88, 6), dot(88, 102, 4), dot(108, 78, 3.4))
    # lunch: a zero that says it is false
    out += P(TONGUE, tube("20,98 -6,124 -26,134 -34,150", [6, 5, 5, 6], 30, caps=True)) + P(CREAM, turn(box(-60, 148, -12, 180), -8)) + text(-36, 171, "0", 22, INK, -8)
    return out + P(VEST, turn(box(224, 200, 268, 226), 4)) + text(246, 220, "==", 22, GOLD, 4)


def peacock():
    """!important: it isn't right, it is just louder than everybody else."""
    a, b, c, f, f2 = "#3f6fb5", "#2c5290", "#7fb2e0", "#2f8f83", "#22736a"
    out = shade(176, 240, 104)
    # every feather thinks it is the one that counts
    for k, (row, n, far, tone, tone2) in enumerate(((0, 11, 172, f2, "#1b5d56"), (1, 8, 128, f, f2))):
        for i in range(n):
            ang = -184 + (i + .5 * k) * (188 / (n - 1 + k))
            x, y = 188 + far * math.cos(math.radians(ang)), 186 + far * .98 * math.sin(math.radians(ang))
            out += P(tone2, tube(LineString([(188, 190), (x, y)]), [6, 18, 40], 20)) + P(tone, turn(dot(x, y, 27, 20), ang, origin=(x, y))) + P(GOLD, dot(x, y, 15)) + P("#d2452f", dot(x, y, 11)) + P(WHITE, turn(join(poly(f"{x - 3},{y - 8} {x + 3},{y - 8} {x + 1.6},{y + 2} {x - 1.6},{y + 2}"), dot(x, y + 5.4, 2.2)), ang + 90, origin=(x, y)))
    # legs, body, neck
    out += P(GOLD_DARK, *[tube(t, [7, 6, 6], 12, caps=True) for t in ("176,206 170,222 172,234", "204,206 206,222 210,234", "172,234 158,238", "210,234 196,238")])
    out += P(a, shape("150,150! 138,178 152,206 186,218 222,206 240,178 228,150 200,140!")) + P(b, shape("228,150 240,178 222,206 186,218! 206,196 214,168 204,142!"))
    out += P(a, tube("176,170 150,140 152,104 136,76", [66, 44, 30, 32], 40, caps=True)) + P(b, tube("196,166 172,138 168,106 152,78", [20, 15, 10, 8], 40)) + P(c, *[tube(f"{x},{y} {x + 10},{y + 7} {x + 20},{y}", [3, 4, 3], 8) for x, y in ((136, 158), (156, 164), (146, 176), (168, 180), (138, 138))])
    # the head, with a crown it gave itself
    out += P(a, shape("104,72 114,48 140,42 162,56 164,82 144,98 118,94")) + P(GOLD, shape("110,66! 84,72 72,86! 92,86 110,88!")) + P(GOLD_DARK, shape("72,86! 92,86 110,88! 112,96 92,94!"))
    out += P(INK, shape("84,92! 98,98 112,94! 108,106 92,104")) + P(GOLD, poly("118,48 112,20 126,32 136,12 144,32 160,22 152,50")) + P(GOLD_DARK, poly("118,48 117,42 153,44 152,50")) + P("#d2452f", dot(112, 20, 4), dot(136, 12, 4), dot(160, 22, 4))
    out += eye(130, 68, "lid", (-4, 1), 12, b) + P(b, turn(box(114, 50, 144, 57), 12))
    # the megaphone isn't needed
    out += P(VEST, turn(box(112, 190, 232, 216), -3)) + text(172, 209, "!important", 17, GOLD, -3)
    return out


def woodpecker():
    """Prop drilling: one message for the room at the back, through every room on the way."""
    a, b, c, red, steel, steel2 = "#3b3350", "#2b2140", "#f4efe6", "#d2452f", "#aebbd6", "#8494b8"
    out = shade(188, 240, 126)
    # five walls. Only the last one wanted anything
    walls = [(6, "#c4824f", "#a5643a"), (36, "#d9a066", "#b97d43"), (66, "#c4824f", "#a5643a"), (96, "#d9a066", "#b97d43")]
    for x, f, g in walls:
        hole = dot(x + 9, 92, 13, 17)
        out += P(f, box(x, 20, x + 18, 238).difference(hole)) + P(g, box(x + 13, 20, x + 18, 238).difference(hole), tube(f"{x + 5},40 {x + 7},56 {x + 4},70", [2, 2.6, 1.6], 8), tube(f"{x + 6},140 {x + 4},170 {x + 8},200", [2, 2.6, 1.6], 8))
    out += P("#f6d9b0", *[turn(box(x, y, x + 10, y + 5), n) for x, y, n in ((28, 120, 30), (58, 134, -20), (88, 126, 50), (120, 148, 10), (54, 226, 15), (86, 232, -8), (126, 230, 24), (26, 231, -14))])
    # the post it holds on to, tail as the third leg
    out += P("#8a5f3c", box(268, 2, 296, 238)) + P("#6f4a2d", box(286, 2, 296, 238), tube("274,60 276,90 273,120", [2, 3, 2], 10))
    out += P(b, poly("232,176 262,190 276,236 256,240 224,206"), poly("222,184 246,206 250,240 232,238 212,208"))
    # body and wing
    out += P(a, shape("164,100! 150,138 164,180 200,206 238,200 256,164 244,120 214,90!")) + P(c, shape("164,110! 152,140 164,178 196,202! 200,170 186,134"))
    out += P(red, *[dot(x, y, 3.4, 5) for x, y in ((168, 146), (174, 164), (184, 180), (166, 128))])
    out += P(b, shape("206,104! 246,118 264,160 252,210! 222,190 200,150")) + P(c, *[turn(box(214, y, 246, y + 6), 24) for y in (132, 150, 168)])
    out += P(GOLD_DARK, *[tube(t, [8, 7, 5], 14, caps=True) for t in ("226,190 256,186 278,178", "220,196 254,202 280,204")])
    # head, helmet, and the drill where the beak was
    out += P(a, shape("150,96 152,66 178,46 212,52 226,82 214,112 182,120 160,112")) + P(c, shape("150,92 168,92 196,104 212,114! 184,122 160,112")) + P(red, shape("196,48! 226,32 256,36! 238,46 250,58! 232,62 226,82!"))
    out += P(GOLD, shape("152,66! 158,40 184,28 210,38 218,60! 186,54")) + P(GOLD_DARK, poly("142,64 222,54 223,62 143,73"))
    out += P(steel2, box(132, 80, 156, 104)) + P(steel, box(132, 80, 156, 94)) + P(steel, poly("134,82 30,90 24,92 30,94 134,102")) + P(steel2, *[poly(f"{x},{92 - h} {x + 9},{92 - h - .8} {x + 2},{92 + h + .6} {x - 6},{92 + h}") for x, h in ((118, 8.6), (98, 7.2), (78, 5.7), (58, 4.3), (42, 3.2))])
    out += eye(180, 82, "open", (-5, 1.5), 13) + P(b, turn(box(162, 62, 194, 69), 14)) + P(INK, tube("160,108 172,112 184,110", [2.4, 3.4, 2.4], 10))
    # what it is all about
    out += P(CREAM, turn(box(160, 200, 214, 234), -6)) + P("#d9a66b", turn(poly("160,200 187,220 214,200 214,206 187,226 160,206"), -6, origin=(187, 217)))
    out += P(VEST, turn(box(122, 2, 206, 24), -4)) + text(164, 19, "{...props}", 13, GOLD, -4)
    return out + P(a, tube("204,178 198,200 204,214", [12, 10, 8], 16, caps=True))


BOSSES = {
    "fig-hydra": ("0 6 316 240", hydra), "fig-wraith": ("-2 6 246 240", wraith), "fig-golem": ("-4 6 246 240", golem),
    "fig-dragon": ("-12 0 364 246", dragon), "fig-phantom": ("-10 40 252 206", phantom), "fig-oracle": ("2 0 224 246", oracle),
    "fig-minotaur": ("0 -12 306 258", minotaur), "fig-kraken": ("-26 -8 354 254", kraken),
    "fig-mudball": ("-10 -12 338 258", mudball), "fig-crab": ("10 4 302 242", crab), "fig-colossus": ("-34 -2 356 256", colossus),
    "fig-djinn": ("-10 -42 320 290", djinn), "fig-ooze": ("4 2 326 244", ooze), "fig-phoenix": ("44 -26 340 272", phoenix),
    # The second boss of each region, under the deeper map
    "fig-python-2": ("-20 50 340 196", toad), "fig-csharp-2": ("0 2 326 244", deadlock), "fig-blazor-2": ("0 -18 290 264", boiler),
    "fig-rest-apis-2": ("2 -8 360 254", centipede), "fig-cybersecurity-2": ("-14 -6 362 252", mosquito), "fig-machine-learning-2": ("6 0 326 246", peeker),
    "fig-algorithms-2": ("0 20 322 226", rabbits),
    "fig-networking-2": ("10 -8 304 256", storm), "fig-git-docker-cloud-2": ("-26 44 354 202", ram), "fig-architecture-2": ("32 -10 246 258", monolith),
    "fig-sql-2": ("-8 -4 348 250", moth), "fig-javascript-2": ("-66 10 412 236", chameleon), "fig-html-css-2": ("-10 -16 396 262", peacock), "fig-react-2": ("0 -4 304 250", woodpecker),
}

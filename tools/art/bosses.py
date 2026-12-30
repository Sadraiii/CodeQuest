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


BOSSES = {
    "fig-hydra": ("0 6 316 240", hydra), "fig-wraith": ("-2 6 246 240", wraith), "fig-golem": ("-4 6 246 240", golem),
    "fig-dragon": ("-12 0 364 246", dragon), "fig-phantom": ("-10 40 252 206", phantom), "fig-oracle": ("2 0 224 246", oracle),
}

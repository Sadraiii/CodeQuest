"""The people of the regions. Each one is named after a word in the code, and does what that word does. They face right."""
from props import star
from shapes import *


def del_():
    """Del, the badger: takes away what nobody has a name for anymore. The cart is full."""
    fur, dark, belly = "#8c86a3", "#676080", "#f1e6d2"
    wood, wood2 = "#c4824f", "#a5643a"
    out = shade(172, 236, 150, 7)
    # the cart behind it: an egg, a pickle jar and a name tag with nothing to hang on
    out += P("#8fd6c9", dot(46, 118, 19, 25)) + P("#2f8f83", dot(40, 110, 3.5), dot(53, 122, 4.5), dot(44, 128, 3))
    out += P("#bfe0dd", shape("70,92! 106,92! 110,104 110,150! 66,150! 66,104")) + P("#6f9a3a", tube("80,146 79,126 84,108", [13, 15, 11], 20, caps=True), tube("98,148 99,132 96,118", [12, 14, 10], 20, caps=True)) + P(TONGUE, poly("68,84 108,84 108,95 68,95"))
    out += P(wood, poly("8,138 126,138 116,198 20,198")) + P(wood2, poly("8,138 126,138 125,147 10,147"), poly("14,166 121,166 120,171 15,171"))
    out += P(wood2, tube("116,160 146,156 176,164", [8, 7, 7], 16, caps=True))
    out += P(INK, dot(64, 206, 30)) + P(wood, dot(64, 206, 23)) + P(INK, *[turn(box(61.5, 184, 66.5, 228), a, origin=(64, 206)) for a in (10, 70, 130)]) + P(GOLD, dot(64, 206, 6))
    # body: low, wide, leaning into the work
    out += P(dark, tube("176,196 150,206 134,194", [26, 18, 8], 20))
    out += P(dark, shape("250,150! 268,190 270,234! 238,234! 236,190"))
    out += P(fur, shape("170,234! 160,176 178,126 222,104 262,120 274,164 262,206 262,234!"))
    out += P(dark, shape("170,234! 160,176 178,126 204,110! 196,150 200,196 196,234!"))
    out += P(belly, shape("228,150 258,150 266,186 248,222! 222,222! 216,186"))
    out += P(INK, shape("196,236! 198,224 214,218 228,226 230,236!"), shape("240,236! 242,224 256,219 270,226 272,236!"))
    # head: one long wedge with the stripes that make it a badger
    head = shape("206,118! 200,84 218,58 250,54 282,74 314,100! 318,112 306,120! 268,130 230,134")
    out += P(dark, dot(214, 62, 13)) + P(belly, dot(215, 63, 7))
    out += P(belly, head) + P(INK, shape("204,88! 216,70 244,68 272,84 296,102! 268,102 236,96 208,104!").intersection(head))
    out += P(fur, shape("200,112! 214,118 250,124 262,130! 236,142 206,136!"))
    out += P(INK, dot(313, 106, 9, 8)) + f'<circle cx="252" cy="84" r="8" fill="{WHITE}"/>' + P(INK, dot(254.5, 85, 4.3))
    out += P(INK, tube("282,121 292,119 300,121", [2.5, 3.5, 2.5], 10))
    # the near arm holds the handle; the pencil behind the ear is for the list
    out += P(GOLD, turn(box(196, 52, 236, 58), -24)) + P(INK, turn(poly("236,52 246,55 236,58"), -24, origin=(216, 55)))
    out += P(fur, tube("222,146 200,168 172,164", [30, 25, 20], 24, caps=True)) + P(INK, dot(172, 164, 11), *[tube(f"{168 + k * 5},172 {165 + k * 5},180", [4, 2], 6) for k in range(3)])
    return out


def linq():
    """Linq, the lynx: asks a collection one question, and answers when somebody needs the answer."""
    fur, dark, belly = "#d99a5b", "#b5763b", "#f6e3c4"
    out = shade(120, 236, 104, 7)
    out += P(dark, tube("58,214 34,206 26,184", [26, 22, 18], 20, caps=True)) + P(INK, dot(26, 180, 9.5))
    out += P(dark, shape("60,234! 50,186 72,140 116,122! 120,234!")) + P(fur, shape("76,234! 72,176 92,130 128,112 160,126 172,170 170,234!"))
    out += P(belly, shape("128,136 158,140 164,180 154,222! 132,222! 122,180")) + P(dark, *[dot(x, y, r) for x, y, r in ((92, 166, 5), (104, 184, 6), (88, 194, 4.5), (108, 152, 4), (104, 208, 4.5))])
    out += P(INK, shape("124,236! 126,224 142,218 156,226 158,236!"), shape("160,236! 162,224 176,219 190,226 192,236!"))
    # the list it is reading from: one line is ticked, the rest it hasn't looked at yet
    out += P(CREAM, turn(box(196, 128, 246, 204), 8)) + P("#e2bf8d", turn(box(196, 128, 246, 137), 8, origin=(221, 166)))
    for i, (w, tone) in enumerate(((30, "#2f8f83"), (22, CLAW), (34, CLAW), (18, CLAW))):
        out += P(tone, turn(box(204, 146 + 14 * i, 204 + w, 150 + 14 * i), 8, origin=(221, 166)))
    out += P(fur, tube("116,146 146,178 196,170", [28, 24, 20], 24, caps=True)) + P(dark, tube("192,166 200,164 206,166", [7, 7, 6], 10, caps=True), tube("192,174 200,174 206,176", [7, 7, 6], 10, caps=True))
    # ears with the tufts it is known for
    out += P(INK, tube("96,40 90,18 92,4", [9, 5, 2], 12), tube("154,34 162,14 172,4", [9, 5, 2], 12))
    out += P(dark, shape("88,74! 90,28! 122,54!")) + P(fur, shape("134,52! 160,24! 172,70!")) + P(INK, shape("142,54! 158,36! 164,62!"))
    out += P(belly, shape("84,96! 80,112 70,124! 96,122 112,118!"), shape("172,96! 178,112 188,122! 164,122 150,118!"))
    out += P(fur, shape("82,84 100,52 134,44 168,58 184,88 170,114 134,124 98,116"))
    out += P(dark, *[poly(p) for p in ("112,48 120,46 122,64", "128,45 137,45 133,62", "145,47 153,50 144,64")])
    out += P(belly, shape("130,96! 146,88 176,88 188,100 172,116 146,118 132,110")) + P(INK, shape("166,86! 184,88! 176,98!"), tube("174,98 168,106 156,105", [2.5, 3.2, 2.5], 12))
    out += eye(120, 82, "open", (4, 2), 10) + eye(156, 78, "lid", (3.5, 1), 8.5, dark)
    return out


def bind():
    """Bind, the parrot: whatever you type it says, and whatever it says you have typed."""
    a, b, c = "#d2452f", "#a83222", "#2f8f83"
    out = shade(130, 236, 70, 6)
    # the perch is a pair of tongs from the forge
    out += P("#5a3447", poly("124,196 134,196 136,232 122,232"), poly("96,230 162,230 166,238 92,238")) + P("#8a5f3c", tube("62,196 130,190 206,198", [10, 12, 10], 24, caps=True))
    out += P(b, shape("86,166! 104,160 102,206 78,236! 66,232! 78,200")) + P(c, shape("98,170! 112,172 104,214 88,238! 82,234!")) + P(GOLD, shape("108,176! 116,176 114,208 102,228!"))
    out += P(a, shape("92,186! 78,140 84,86 118,52 160,56 178,92 172,140 146,186!"))
    out += P(CREAM, shape("134,112 158,106 168,126 158,166 142,182 128,150"))
    out += P(b, shape("84,102! 112,96 132,122 126,164 104,196! 84,164")) + P(GOLD, shape("88,136! 108,142 126,140! 122,166 104,190! 90,168")) + P(c, shape("92,160! 106,166 120,164! 114,182 102,196! 94,178"))
    # the same three letters on both sides
    out += P(a, shape("100,78! 84,48 88,22! 104,38 106,14! 120,34 130,14! 142,62!"))
    out += P(WHITE, shape("138,62 164,60 172,82 160,98 140,92")) + P(INK, shape("166,66! 190,70 204,88 198,106! 188,96 170,98!")) + P("#5a4a6e", shape("168,98! 186,98 190,108 176,114! 166,106!"))
    out += eye(152, 77, "open", (3.5, .5), 10) + P(INK, tube("136,186 132,196 140,200", [6, 6, 4], 10, caps=True), tube("120,186 116,196 124,200", [6, 6, 4], 10, caps=True))
    for x, y, flip in ((222, 60, 1), (8, 78, -1)):
        out += P(CREAM, shape(f"{x},{y}! {x + 64},{y} {x + 70},{y + 30} {x + 60},{y + 42}! {x + 10},{y + 42} {x},{y + 30}")) + P(CREAM, poly(f"{x + 8},{y + 36} {x + 26},{y + 38} {x - 8},{y + 54}") if flip > 0 else poly(f"{x + 58},{y + 36} {x + 40},{y + 38} {x + 74},{y + 54}")) + text(x + 34, y + 28, "abc", 21, INK)
    return out


def patch():
    """Patch, the post dog: changes the one thing you wrote down, and leaves the rest alone."""
    fur, spot, dark, bag = "#f1e6d2", "#a5643a", "#d8c4a2", "#3f6f8f"
    out = shade(140, 236, 116, 7)
    out += P(fur, tube("58,164 34,140 30,112", [18, 13, 8], 20, caps=True)) + P(spot, tube("31,122 30,114 30,110", [11, 10, 8], 8, caps=True))
    out += P(dark, tube("84,176 78,206 82,232", [30, 20, 15], 20), tube("186,176 190,204 188,232", [24, 18, 15], 20), shape("72,236! 76,224 98,226 100,236!"), shape("178,236! 182,224 204,226 206,236!"))
    out += P(fur, shape("50,186! 48,150 78,132 140,132 188,126 208,150 204,186 176,198 90,200"))
    out += P(spot, shape("52,176! 50,150 76,134 104,134! 108,158 88,182 62,190"))
    out += P(fur, tube("66,178 60,206 58,232", [34, 22, 15], 20), tube("168,176 166,206 164,232", [28, 19, 15], 20), shape("46,236! 50,224 74,226 76,236!"), shape("154,236! 158,224 182,226 184,236!"))
    # the bag, with one letter that says exactly what to change
    out += P(INK, tube("176,126 150,148 128,166", [7, 7, 7], 20)) + P(bag, shape("94,154! 148,150! 152,192 140,202 104,204 92,194")) + P("#2f5570", shape("93,153! 149,149! 150,168 122,180 94,172!")) + P(GOLD, dot(122, 176, 4.5))
    out += P(WHITE, turn(box(108, 128, 146, 154), -8)) + P(TONGUE, turn(box(114, 138, 128, 142), -8, origin=(127, 141))) + P(bag, poly("94,154 148,150 149,158 94,162"))
    # head up, one ear up, the round patch round the far eye
    out += P(fur, tube("186,156 196,126 206,98", [44, 36, 36], 20)) + P(TONGUE, tube("180,132 198,142 220,130", [11, 13, 10], 20, caps=True)) + P(GOLD, dot(206, 146, 7))
    out += P(spot, shape("182,64! 172,34 184,24! 204,44 206,64!"))
    out += P(fur, shape("176,84 186,58 214,46 240,56 252,76! 284,82 292,98 280,112 238,116 200,118 180,106"))
    out += P(spot, shape("206,49! 222,45 240,56 250,74! 240,86 220,84 208,70")) + P(spot, shape("186,58! 168,54 158,78 164,108! 184,104 194,80"))
    out += P(INK, dot(286, 88, 10, 8), tube("282,98 270,106 252,102", [3, 4, 3], 14)) + P(TONGUE, shape("262,104! 276,103! 276,118 268,124 261,116"))
    out += eye(231, 70, "open", (3, 2), 9.5)
    return out


def salt():
    """Salt, the hedgehog: a pinch on every password, so that two of the same never look the same."""
    spine, spine2, skin = "#5b4a6e", "#43354f", "#e9c8a0"
    out = shade(124, 236, 112, 7)
    back = shape("44,226! 28,176 44,112 98,76 152,84 180,120 178,226!")
    line = list(back.exterior.coords)
    ring = LineString(line)
    spikes = []
    for i in range(46):
        x, y, tx, ty = frame(ring, .035 + i * .0222)
        nx, ny = (ty, -tx) if not Point(x + ty * 6, y - tx * 6).within(back) else (-ty, tx)
        if y > 222:
            continue
        spikes.append(Polygon([(x - tx * 8, y - ty * 8), (x + nx * 22 - tx * 3, y + ny * 22 - ty * 3), (x + tx * 8, y + ty * 8)]))
    out += P(spine2, *spikes) + P(spine, back)
    out += P(spine2, *[move(poly("-5,8 0,-9 5,8"), x, y, 1.15, a) for x, y, a in ((72, 140, -34), (104, 118, -10), (64, 176, -50), (100, 156, -24), (136, 126, 6), (84, 204, -44), (124, 170, -12))])
    out += P(skin, shape("130,234! 122,184 134,144 164,128 194,146 204,190 200,234!"))
    out += P(INK, shape("132,236! 134,224 150,219 164,226 166,236!"), shape("176,236! 178,224 194,219 208,226 210,236!"))
    out += P(skin, dot(142, 96, 15), dot(142, 96, 15)) + P("#c99a72", dot(143, 97, 8))
    out += P(skin, shape("132,128 142,96 172,84 204,100 238,130! 242,140 234,146! 200,158 156,160 134,148")) + P(spine, shape("128,132! 134,96 158,78 190,86! 178,92 170,106 158,100 152,116 142,112!"))
    out += P(INK, dot(238, 136, 9, 8), tube("218,148 206,154 192,150", [2.5, 3.6, 2.5], 12)) + eye(188, 118, "lid", (3, 2.5), 9.5, "#c99a72")
    # the shaker, mid-shake
    g = lambda s: move(turn(poly(s), 148, origin=(252, 172)), 14, -2)
    out += P("#bfe0dd", g("238,164 266,164 270,204 234,204")) + P(WHITE, g("236,180 268,180 270,204 234,204")) + P("#8a8fa3", g("236,148 268,148 268,164 236,164"))
    out += P(skin, tube("160,180 200,196 238,172", [26, 22, 18], 24, caps=True)) + P(skin, *[tube(f"{238 + k},{166 + 7 * k} {250 + k},{164 + 7 * k}", [8, 6], 8, caps=True) for k in range(3)])
    return out + P("#b7cbe0", *[turn(box(x - 2.6, y - 2.6, x + 2.6, y + 2.6), a, origin=(x, y)) for x, y, a in ((272, 212, 20), (284, 204, 50), (280, 222, 10), (292, 218, 70), (268, 226, 35), (298, 232, 15), (282, 233, 60))])


def epoch():
    """Epoch, the snail: takes the same lap every time, and is a little less wrong after each one."""
    body, dark, shell, shell2 = "#8fb98a", "#6c9668", "#7d62b5", "#5f4894"
    out = shade(150, 236, 128, 7)
    out += P(body, shape("18,236! 34,218 80,208 170,206 206,180 214,136 236,112 262,122 266,156 252,204 232,236!")) + P(dark, shape("18,236! 40,224 120,220 210,220 246,216! 232,236!"))
    out += P(shell2, dot(126, 134, 86)) + P(shell, dot(124, 130, 79))
    # its shell is the learning curve, wound up: every turn a bit lower
    out += f'<path d="M126 132c0-12 17-12 19 2c2 20-24 29-41 14c-20-20-7-56 24-60c40-4 65 34 51 71c-15 38-66 46-98 22" fill="none" stroke="{GOLD}" stroke-width="8" stroke-linecap="round"/>'
    out += P(CREAM, *[dot(x, y, 5) for x, y in ((124, 88), (182, 146), (86, 186), (104, 148))])
    out += P(body, tube("236,126 232,96 224,70", [13, 10, 9], 20, caps=True), tube("254,126 262,98 276,76", [13, 10, 9], 20, caps=True))
    out += P(body, dot(222, 62, 16)) + P(dark, dot(280, 68, 16)) + eye(222, 62, "open", (3.5, 1.5), 12) + eye(280, 68, "lid", (3.5, 1.5), 12, dark)
    out += P(INK, tube("264,158 254,166 242,162", [2.5, 4, 2.5], 14))
    # lap counter round its neck
    out += P(TONGUE, tube("214,170 236,184 260,176", [9, 10, 8], 20, caps=True)) + P(WHITE, turn(box(224, 184, 256, 212), 4)) + text(240, 205, "42", 19, INK, 4)
    return out


def mid():
    """Mid, the mole: digs down in the middle, looks left, looks right, and throws half of it away."""
    fur, dark, skin, vest = "#5d5570", "#443d57", "#eeb39c", "#c2503a"
    out = shade(150, 236, 126, 7)
    out += P("#a5643a", shape("20,236! 34,196 70,184 104,204 114,236!")) + P("#c4824f", shape("40,236! 52,206 74,196 92,214 98,236!"))
    out += P(dark, shape("108,234! 98,176 118,124 160,108! 160,234!")) + P(fur, shape("124,234! 118,170 136,120 170,104 206,122 220,172 216,234!"))
    out += P(vest, shape("120,150! 140,128 160,132! 164,206! 122,208!"), shape("192,132! 208,128 220,152! 220,206! 196,206!")) + P(GOLD, dot(158, 162, 3.5), dot(159, 182, 3.5))
    out += P(skin, shape("136,237! 138,224 156,218 172,226 174,237!"), shape("180,237! 182,224 200,218 214,226 216,237!"))
    out += P(fur, shape("128,86 142,54 174,42 206,54 222,82! 252,90 256,102 244,112! 214,122 172,128 138,116"))
    out += P(skin, shape("226,82! 252,86 262,97 252,110! 230,112! 222,98")) + P("#d98f78", dot(258, 97, 7, 8)) + P(INK, tube("236,114 224,120 210,116", [2.5, 3.6, 2.5], 12))
    # a miner's helmet and glasses: it has never seen the whole list at once
    out += P(GOLD, shape("130,66! 138,34 170,22 202,34 212,62!")) + P(GOLD_DARK, poly("122,62 220,58 222,67 122,72")) + P(INK, turn(box(186, 34, 206, 56), 8)) + P("#fff3cf", dot(207, 46, 7, 11)) + P(WHITE, dot(208, 46, 3.6, 7))
    out += P(INK, dot(186, 86, 15), dot(216, 84, 12), box(196, 80, 210, 86), poly("142,82 174,82 174,88 142,86")) + P("#bfe0dd", dot(186, 86, 11), dot(216, 84, 8.5)) + P(INK, dot(189, 87, 3.4), dot(219, 85, 3))
    # the spade stands exactly half way
    out += P("#8a5f3c", poly("264,60 271,60 271,190 264,190"), poly("254,54 281,54 281,62 254,62")) + P("#aebbd6", shape("250,186! 285,186! 284,218 267,238! 251,218")) + P("#8494b8", shape("268,186! 285,186! 284,218 267,238!"))
    out += P(fur, tube("150,146 196,172 252,150", [30, 26, 20], 24, caps=True)) + P(skin, dot(258, 148, 13), *[tube(f"{262},{140 + 8 * k} {276},{141 + 8 * k}", [8, 5], 8, caps=True) for k in range(3)])
    return out


def ping():
    """Ping, the bat: shouts into the dark and counts until the echo comes back. Hangs from the cable it is testing."""
    fur, dark, wing, skin = "#6d6190", "#50466f", "#3f3658", "#e9a79a"
    # drawn the right way up, and then turned over
    out = P(wing, shape("112,40! 74,60 40,112 30,178! 52,164 66,172 72,196! 92,176 110,180 122,206! 150,160 150,90!"))
    out += P(wing, tube("108,206 106,222 112,232", [12, 9, 7], 12, caps=True), tube("146,206 148,222 142,232", [12, 9, 7], 12, caps=True))
    out += P(fur, shape("128,216! 96,204 84,164 92,116 128,96 164,112 174,160 162,204!")) + P(dark, shape("128,216! 96,204 84,164 92,116 110,102! 106,150 112,190!"))
    out += P("#a99cc8", shape("134,128 158,130 162,168 148,198 130,186 124,156"))
    out += P(wing, shape("168,104! 196,112 214,134 222,166! 206,160 198,166 194,182! 182,172 170,178 160,194! 152,150!"))
    # the ears are most of it
    out += P(dark, shape("88,62! 62,24 66,-20! 96,-4 116,36!")) + P(skin, shape("90,52! 72,22 74,-6! 94,8 106,36!"))
    out += P(fur, shape("138,38! 152,-6 184,-24! 190,18 168,62!")) + P(skin, shape("148,36! 158,4 178,-10! 180,18 164,48!"))
    out += P(fur, shape("82,70 98,36 130,26 162,36 178,68 170,98 134,110 96,100"))
    out += P(skin, shape("144,72! 154,58 166,62! 170,74! 158,80")) + P(INK, dot(156, 72, 2.4), dot(163, 72, 2.2))
    out += P(INK, shape("134,86! 156,90 174,82! 172,100 154,106 140,100")) + P(WHITE, poly("143,88 149,89 145,95"), poly("164,87 170,85 168,92")) + P(TONGUE, shape("146,102! 156,96 168,98! 158,106"))
    out += eye(118, 64, "open", (4, -1), 11) + eye(150, 52, "open", (3.5, -1), 9)
    out = f'<g transform="matrix(1 0 0 -1 0 240)">{out}</g>'
    # the cable, a shout on its way out, and the watch
    line = P("#5a3447", tube("-6,2 120,14 290,0", [6, 6, 6], 30)) + P(dark, dot(112, 10, 7), dot(142, 10, 7))
    for r, w in ((34, 6), (58, 5.4), (82, 4.8)):
        line += P(GOLD, LineString([(176 + r * math.cos(a * math.pi / 180), 146 + r * math.sin(a * math.pi / 180)) for a in range(-34, 39, 4)]).buffer(w / 2))
    out += P(INK, tube("84,148 58,170 46,192", [3, 3, 3], 14)) + P("#b9b2c4", dot(44, 208, 20), box(39, 182, 49, 190)) + P(WHITE, dot(44, 208, 15)) + P(INK, tube("44,208 44,198", [3, 3], 6, caps=True), tube("44,208 52,212", [3, 3], 6, caps=True))
    return line + out


def stash():
    """Stash, the hamster: puts things away before anybody can ask whether they are finished."""
    fur, dark, belly = "#d9a066", "#b97d43", "#fbeedb"
    wood, wood2 = "#a5643a", "#8a4f2c"
    out = shade(150, 236, 132, 7)
    # everything it meant to come back to
    out += P("#5a6fc4", turn(box(22, 176, 104, 234), -1)) + P("#43549c", turn(box(22, 176, 104, 188), -1, origin=(63, 205))) + P(CREAM, turn(box(40, 198, 82, 218), -1, origin=(63, 205))) + text(61, 213, "WIP", 15, INK, -1)
    out += P(wood, turn(box(30, 122, 98, 176), 3)) + P(wood2, turn(box(30, 122, 98, 133), 3, origin=(64, 149)), turn(box(60, 133, 68, 176), 3, origin=(64, 149)))
    out += P("#2f8f83", turn(box(36, 84, 86, 122), -6)) + P("#22736a", turn(box(36, 84, 86, 92), -6, origin=(61, 103))) + P(CREAM, turn(box(44, 62, 76, 86), 9)) + P(TONGUE, shape("78,92! 92,84 102,96 100,114! 110,124 104,134 92,126! 84,108!"))
    # the hamster: one round thing with very full cheeks
    out += P(dark, shape("126,234! 108,190 118,146 150,120! 158,234!")) + P(fur, shape("138,234! 124,186 138,140 176,118 222,132 242,180 232,234!"))
    out += P(belly, shape("170,140 208,142 226,180 216,226! 168,226! 158,184"))
    out += P("#e9a79a", shape("146,237! 148,225 166,220 182,228 184,237!"), shape("196,237! 198,225 216,220 230,228 232,237!"))
    out += P(dark, dot(146, 48, 17)) + P("#e9a79a", dot(147, 49, 9)) + P(fur, dot(208, 42, 16)) + P("#e9a79a", dot(208, 43, 8.5))
    out += P(fur, shape("128,92 140,56 178,40 218,52 236,86 236,112 214,132 168,138 134,122")) + P(belly, shape("118,104 138,92 164,104 168,126 148,144 124,136"), shape("196,108 220,94 250,98 260,118 244,138 214,138 198,126"))
    out += P(belly, shape("164,104! 186,96 204,104! 200,122 182,128 168,122")) + P("#c9776c", shape("178,98! 190,98! 184,106!")) + P(INK, tube("184,106 184,112 176,117", [2.5, 2.8, 2], 10), tube("184,112 192,117", [2.8, 2], 8)) + P(WHITE, box(180.5, 115, 187.5, 123))
    out += P("#e6cfae", dot(136, 122, 2), dot(144, 130, 2), dot(232, 122, 2), dot(242, 116, 2))
    out += eye(162, 82, "open", (4, 1), 10.5) + eye(206, 78, "open", (4, 1), 10.5)
    # one more thing, just for a minute
    out += P(GOLD, turn(box(206, 164, 262, 204), -7)) + P(GOLD_DARK, turn(box(206, 164, 262, 173), -7, origin=(234, 184)), turn(box(230, 173, 238, 204), -7, origin=(234, 184)))
    return out + P(fur, tube("148,158 172,186 208,190", [26, 22, 17], 24, caps=True), tube("234,154 256,166 260,184", [22, 18, 15], 20, caps=True)) + P(dark, *[tube(f"{206 + k},{184 + 6 * k} {214 + k},{184 + 6 * k}", [5, 4], 6, caps=True) for k in range(3)])


def seam():
    """Seam, the beaver: builds every wall with a place where you can take it apart."""
    fur, dark, belly, tail = "#9a6444", "#774a31", "#e6c39a", "#5a4356"
    out = shade(160, 236, 142, 7)
    out += P(tail, shape("92,206! 62,186 26,188 10,208 24,230 62,236 98,230!")) + f'<path d="M26 196L74 232M42 190L88 226M20 218L50 190M36 230L72 196M60 234L88 208" stroke="#43314a" stroke-width="3.4" fill="none"/>'
    out += P(dark, shape("88,234! 78,182 96,136 136,118! 142,234!")) + P(fur, shape("104,234! 96,180 112,138 150,118 190,134 206,182 198,234!"))
    out += P(belly, shape("142,142 176,146 190,184 180,224! 138,224! 128,184"))
    out += P(INK, shape("112,237! 114,225 132,219 150,227 152,237!"), shape("162,237! 164,225 182,219 198,227 200,237!"))
    out += P(dark, dot(112, 62, 12), dot(168, 44, 11)) + P(belly, dot(113, 63, 6), dot(168, 45, 5.5))
    out += P(fur, shape("102,92 112,60 146,44 184,52 206,80 204,110 176,130 132,128 108,114"))
    out += P(belly, shape("158,96! 176,84 208,84 224,98 212,116 180,122 160,114")) + P(INK, dot(214, 90, 10, 8)) + P(INK, shape("170,106! 190,112 214,104! 210,122 190,126 176,118!")) + P(WHITE, poly("187,110 196,110 196,122 188,122"), poly("197,110 206,108 205,121 197,122"))
    out += eye(146, 80, "open", (4, 3), 11) + eye(182, 72, "lid", (4, 3), 9.5, dark)
    # pencil behind the ear
    out += P(GOLD, turn(box(98, 44, 146, 51), 16)) + P(INK, turn(poly("146,44 158,47.5 146,51"), 16, origin=(122, 47.5)))
    # two stones with a joint that comes apart, and a mallet to ask politely with
    a, b = "#c9b196", "#a8917a"
    out += P(a, poly("214,236 214,196 250,196 250,206 262,206 262,224 250,224 250,236")) + P(b, poly("214,236 214,228 250,228 250,236")) + P(a, poly("270,236 270,222 282,222 282,208 270,208 270,196 310,196 310,236")) + P(b, poly("270,236 270,228 310,228 310,236"))
    out += P("#c4824f", turn(box(228, 126, 236, 190), 24)) + P("#8a5f3c", turn(box(206, 104, 258, 132), 24, origin=(232, 158))) + P("#6f4a2d", turn(box(206, 104, 216, 132), 24, origin=(232, 158)))
    out += P(fur, tube("122,150 160,178 214,172", [30, 25, 20], 24, caps=True)) + P(dark, *[tube(f"{218 - 2 * k},{164 + 7 * k} {228 - 2 * k},{166 + 7 * k}", [7, 6], 8, caps=True) for k in range(3)])
    return out


def null():
    """Null, the mole: nobody has filled it in yet. That isn't the same as nothing."""
    fur, dark, skin = "#5d5573", "#453e5a", "#f0a8a0"
    out = shade(150, 236, 128, 7)
    # the heap it came up through, with a few coins nobody has counted
    out += P("#8a5f3c", shape("10,238! 30,208 66,190 110,186 150,194 190,212 214,238!")) + P("#6f4a2d", shape("110,186! 150,194 190,212 214,238! 150,238! 146,212"))
    out += P(GOLD, dot(36, 216, 11, 5), dot(58, 229, 11, 5)) + P(GOLD_DARK, poly("25,217 47,217 47,221 25,221"), poly("47,230 69,230 69,234 47,234"))
    # a mole is a sack with hands
    out += P(fur, shape("92,236! 74,186 82,122 112,78 152,66 192,84 214,130 220,190 206,236!")) + P(dark, shape("92,236! 74,186 82,122 112,78 134,68! 108,122 106,186 122,236!"))
    out += P(dark, shape("196,238! 200,224 222,222 236,238!"), shape("128,238! 132,224 154,222 168,238!"))
    # the nose knows more than the eyes do
    out += P(fur, shape("150,80! 190,78 226,96 250,112! 246,128! 212,136 166,136")) + P(skin, dot(250, 116, 13, 11)) + P("#d9857c", dot(254, 120, 4, 3)) + P(INK, tube("196,134 214,136 230,130", [2.4, 3.4, 2.4], 12))
    out += P("#d8d2e0", *[tube(t, [2, 1.2], 8) for t in ("222,122 240,138 252,144", "216,126 228,144 238,152")])
    out += eye(178, 100, "shut", r=8) + eye(208, 100, "shut", r=7)
    # helmet and lamp: it's for the others
    out += P(GOLD, shape("108,84! 114,48 146,30 182,38 202,66 206,84! 156,76")) + P(GOLD_DARK, shape("108,84! 114,48 134,34! 130,58 134,78!"), poly("98,82 212,72 214,82 100,92")) + P(VEST, dot(188, 54, 14)) + P("#fff1bd", dot(191, 54, 9.5))
    # the ledger, and the one row that isn't filled in
    out += P("#a83222", turn(box(196, 146, 302, 222), -6)) + P(CREAM, turn(box(202, 150, 297, 216), -6, origin=(249, 184)))
    rows = ((160, 62), (176, 48), (208, 56))
    out += P("#b98f5d", *[turn(box(210, y - 2.5, 210 + w, y + 2.5), -6, origin=(249, 184)) for y, w in rows]) + P(INK, *[turn(box(279, y - 3, 290, y + 3), -6, origin=(249, 184)) for y, _ in rows])
    out += P("#fffdf7", turn(box(206, 184, 294, 200), -6, origin=(249, 184))) + text(252, 197, "NULL", 14, "#d2452f", -6)
    hand = lambda x, y, n: P(skin, turn(shape(f"{x - 17},{y - 12}! {x + 8},{y - 17} {x + 18},{y} {x + 8},{y + 17} {x - 17},{y + 12}!"), n, origin=(x, y)), *[turn(tube(f"{x + 8},{y + d} {x + 27},{y + d * 1.35}", [8, 4], 8, caps=True), n, origin=(x, y)) for d in (-12, -4, 4, 12)])
    return out + P(fur, tube("120,128 138,176 178,196", [40, 34, 24], 24, caps=True)) + hand(196, 198, 4) + P(dark, tube("150,176 166,186 180,190", [3, 3.4, 2], 10))


def await_():
    """Await, the heron: on one leg until the answer comes. It has a number."""
    grey, dark, white, leg = "#8fa3c4", "#5f7299", "#f4efe6", "#e08b3a"
    out = shade(118, 236, 82, 6)
    # one leg on the ground, the other put away for now
    out += P(leg, tube("118,160 120,196 116,232", [8, 7, 7], 20), *[tube(f"116,232 {x},{y}", [6, 3], 8, caps=True) for x, y in ((146, 235), (134, 238), (96, 236))], dot(119, 196, 6))
    out += P("#c2722a", tube("136,158 160,178 130,190", [8, 7, 6], 24, caps=True), tube("130,190 118,188 108,192", [5, 4, 2], 10))
    # body: a coat with the collar up
    out += P(dark, shape("20,172! 46,136 84,110 122,104! 120,170! 78,182 44,182!")) + P(grey, shape("36,162! 62,118 104,96 146,100 164,122 158,148 132,168 88,172 56,170!"))
    out += P(dark, shape("30,178! 62,146 104,134 134,140! 110,166 70,182!"), shape("22,164! 54,128 96,114! 76,140 44,166!")) + P(white, shape("134,108! 158,104 170,126 158,154 140,160! 146,134"), dot(152, 120, 16))
    # the neck is most of the patience
    out += P(white, tube("146,126 176,108 158,78 148,52 168,30", [34, 24, 18, 17, 20], 40, caps=True)) + P(grey, tube("138,110 160,98 146,74 138,52 152,30", [10, 8, 7, 6, 5], 40))
    out += P(INK, *[dot(x, y, 2.3, 3.2) for x, y in ((168, 100), (164, 88), (158, 74), (168, 114), (160, 126))])
    out += P(white, shape("146,34 158,14 182,10 200,20 204,34! 188,44 162,46")) + P(INK, shape("196,17! 178,8 156,14 138,8 112,12! 138,20 156,26 176,20!")) + P(leg, poly("198,20 270,33 200,38")) + P("#c2722a", poly("199,31 270,33 200,38"))
    out += eye(184, 25, "lid", (3, 1), 8, "#d9d2c4")
    # the number in its beak
    out += P(CREAM, turn(box(232, 34, 282, 92), 7)) + P("#d2452f", turn(box(232, 34, 282, 48), 7, origin=(257, 63))) + text(254, 78, "404", 20, INK, 7)
    # and a clock on the post beside it, which doesn't help
    out += P(VEST, box(28, 74, 36, 236), box(18, 230, 46, 238)) + P(VEST, dot(32, 54, 27)) + P(WHITE, dot(32, 54, 21)) + P(INK, tube("32,54 32,39", [3.4, 3.4], 6, caps=True), tube("32,54 43,60", [3.4, 3.4], 6, caps=True))
    return out


def div():
    """Div, the silkworm: wraps things, and then wraps the wrapping."""
    a, b, c = "#f3ead8", "#d8c7a6", "#e9a79a"
    out = shade(160, 236, 140, 7)
    # what is inside all that? Nobody has asked
    out += P("#5a6fc4", turn(box(206, 128, 302, 234), 0)) + P("#8fa0e0", box(216, 140, 292, 234)) + P("#5a6fc4", box(226, 152, 282, 234)) + P("#8fa0e0", box(235, 163, 273, 234)) + P(GOLD, star(254, 198, 14))
    out += P("#43549c", poly("292,128 302,128 302,234 292,234"))
    # one segment for every level
    segs = [(40, 204, 27), (70, 212, 28), (102, 207, 30), (130, 186, 32), (148, 152, 33), (150, 114, 34)]
    for i, (x, y, r) in enumerate(segs):
        out += P(b, dot(x, y, r)) + P(a, dot(x - 1 if i < 3 else x + 3, y - 4, r - 5))
    out += P("#8a5f3c", *[tube(f"{x},{y + r - 6} {x + 2},{y + r + 4}", [8, 5], 6, caps=True) for x, y, r in segs[:3]])
    out += P(b, dot(20, 178, 6), tube("26,186 20,178", [9, 7], 6))
    # head up, thread out
    out += P(b, dot(168, 70, 42)) + P(a, dot(172, 66, 38)) + P(c, dot(150, 84, 7, 5), dot(200, 82, 7, 5)) + P(VEST, tube("152,32 142,12 126,8", [5, 4, 3], 14, caps=True), tube("180,30 184,8 200,2", [5, 4, 3], 14, caps=True), dot(124, 8, 6), dot(202, 2, 6))
    out += eye(166, 62, "open", (4, 2), 12) + eye(194, 60, "open", (3.5, 2), 10) + P(INK, shape("176,86! 186,92 198,84! 196,98 182,98"))
    out += P(GOLD, LineString(curve(pts("190,96 214,116 236,106 254,118 282,106 300,124"))).buffer(1.9), LineString([(206, 140), (302, 132)]).buffer(1.9), LineString([(206, 222), (302, 176)]).buffer(1.9), LineString([(206, 180), (302, 214)]).buffer(1.9))
    # the arms it types with
    out += P(b, tube("168,124 192,132 206,126", [14, 12, 10], 14, caps=True), tube("172,150 194,160 210,156", [14, 12, 10], 14, caps=True)) + P("#8a5f3c", dot(208, 125, 6), dot(212, 156, 6))
    return out + P(VEST, turn(box(52, 190, 120, 214), 5)) + text(86, 207, "&lt;div>".replace("&lt;", "<"), 16, GOLD, 5)


def memo():
    """Memo, the elephant: remembers what it said last time, and says it again without working it out."""
    a, b, c = "#8b93b5", "#686f93", "#e9a79a"
    out = shade(150, 236, 136, 7)
    # standing in the shallow end
    out += P(b, tube("60,150 44,172 40,200", [7, 5, 4], 16)) + P(VEST, dot(40, 204, 7, 9))
    out += P(b, box(82, 178, 116, 234), box(160, 184, 192, 234)) + P(a, shape("54,196! 54,140 88,106 140,102 186,116 204,150 200,196! 150,206 96,206")) + P(b, shape("54,196! 54,140 76,114! 74,150 84,178 104,206! 76,204"))
    out += P(a, box(58, 176, 94, 234), shape("168,234! 168,180 176,150! 204,150! 206,190 204,234!")) + P(CREAM, *[dot(x, 233, 5, 4) for x in (64, 75, 86, 176, 186, 196)])
    # ear, head, trunk
    out += P(a, shape("150,120 142,76 166,42 204,36 236,56 244,92 230,124 196,138 168,136")) + P(b, tube("232,92 262,122 262,164 288,178", [40, 30, 22, 16], 40, caps=True)) + P(a, tube("228,88 256,118 256,160 284,172", [38, 28, 19, 13], 40, caps=True))
    out += f'<path d="M240 124L262 116M245 138L266 132M246 152L266 148" stroke="{b}" stroke-width="3" stroke-linecap="round"/>'
    out += P(CREAM, shape("222,116! 236,118! 250,140 266,142! 246,150 230,138")) + P(b, shape("176,54! 142,34 108,44 96,78 104,114 128,132 160,124! 178,96")) + P(c, shape("168,62! 144,48 118,56 110,80 116,106 134,118 156,112! 168,90"))
    out += eye(212, 78, "open", (4, 2), 11.5) + P(b, turn(box(198, 60, 226, 66), -10)) + P(INK, tube("206,120 214,126 222,124", [2.4, 3.4, 2.4], 10))
    # the answers so far, where it can find them
    note = lambda x, y, n, s, f=GOLD: P(f, turn(box(x - 19, y - 16, x + 19, y + 16), n)) + P(GOLD_DARK if f == GOLD else "#d9a7b6", turn(box(x - 19, y - 16, x + 19, y - 9), n, origin=(x, y))) + text(x, y + 9, s, 14, INK, n)
    out += note(104, 148, -7, "42") + note(150, 166, 6, "42", "#f2c6d1") + note(96, 186, 5, "42", "#f2c6d1") + note(208, 48, 12, "42")
    # the water it stands in
    out += P("#8fd6e0", shape("4,238! 30,222 62,228 96,218 130,228 168,219 204,228 240,220 272,228 296,238!"), *[dot(x, y, r, r * 1.3) for x, y, r in ((296, 158, 4), (304, 172, 3), (298, 190, 3.4))])
    return out


FOLK = {
    "folk-python": ("0 30 326 214", del_), "folk-csharp": ("8 0 252 244", linq), "folk-blazor": ("0 8 300 236", bind),
    "folk-rest-apis": ("14 18 288 226", patch), "folk-cybersecurity": ("14 44 292 200", salt), "folk-machine-learning": ("12 40 290 204", epoch),
    "folk-algorithms": ("14 14 280 230", mid),
    "folk-networking": ("-6 -4 296 270", ping), "folk-git-docker-cloud": ("14 20 272 224", stash), "folk-architecture": ("4 24 312 220", seam),
    "folk-sql": ("4 22 304 218", null), "folk-javascript": ("0 2 288 238", await_), "folk-html-css": ("8 -8 300 248", div), "folk-react": ("0 24 312 216", memo),
}

"""The four heroes in parts, so that a learner can dress them.

A hero is six layers on top of each other, all in the box of heroes.py: base, hair (back), clothes, armour, hair, clothes (front).
Cloth and skin are CSS variables, so a colour never needs a drawing of its own:
--hc cloth, --hd its darker side, --ht the trim, --hs skin, --hs2 its darker side.
The first choice in every slot, in the first colours, is the hero from heroes.py.
"""
from shapes import *

C, D, T, S, S2 = "var(--hc)", "var(--hd)", "var(--ht)", "var(--hs)", "var(--hs2)"
STEEL, STEEL2, WOOD, LEATHER, LEATHER2, LEG = "#aebbd6", "#8494b8", "#8a5f3c", "#a5643a", "#7d4727", "#4a3a5c"
SCALE, SCALE2, SCALE3 = "#2f8f83", "#22736a", "#48a899"
DARK_HAIR, RED_HAIR, FAIR, BROWN, GREY = "#3c2a33", "#b5482f", "#e0b04f", "#7a2e1d", "#8a8fa3"

# cloth, darker side, trim: the first one is what the class wears today
COLOURS = {
    "violet": ("#6c57b0", "#51408c", "#f2a93b"), "moss": ("#5f8a4a", "#466a35", "#f6d9b0"), "brick": ("#c2503a", "#97392a", "#f2a93b"),
    "night": ("#3f5a8f", "#2d4270", "#8fd6c9"), "royal": ("#3f5bb5", "#2f478f", "#ee6a5f"), "ember": ("#d9573f", "#5a3447", "#f2a93b"), "teal": ("#2f8f83", "#22736a", "#f2a93b"),
}
SKIN = {"a": ("#8d5a3c", "#6f4329"), "b": ("#c98b62", "#a86d47"), "c": ("#e0a57a", "#c4865c"), "d": ("#70462f", "#553322")}


def smile(x, y, w=9):
    return P(INK, tube(f"{x},{y} {x + w * .55},{y + 1.5} {x + w},{y - .5}", [1.8, 2.4, 1.8], 10))


def look(x, y, gap=10, r=2.4):
    return P(INK, dot(x, y, r, r * 1.25), dot(x + gap, y + .5, r * .92, r * 1.17))


def boards(plate, spine, corners):
    """Armour made of old book covers. Corners are brass, as on any book worth wearing."""
    out = P(LEATHER, plate) + P(LEATHER2, plate.intersection(box(spine + 3, 0, 200, 200)))
    out += P(GOLD, *[c.intersection(plate) for c in corners], box(spine - 3, 0, spine + 3, 200).intersection(plate))
    x0, _, x1, y1 = plate.bounds
    return out + P(CREAM, plate.difference(move(plate, 0, -5)).intersection(box(x0 + 2, y1 - 26, x1 - 2, y1)))


def scaled(body, w=14, h=11):
    """The snake under the woods sheds one of these a year."""
    x0, y0, x1, y1 = body.bounds
    out, rows = P(SCALE2, body), []
    for j in range(int((y1 - y0) / h) + 1):
        row = [move(shape("-6.4,-9! 6.4,-9! 6.4,2 0,8 -6.4,2"), x0 + w * i + (w / 2 if j % 2 else 0), y0 + 8 + h * j, w / 14) for i in range(int((x1 - x0) / w) + 2)]
        rows.append((join(*row).intersection(body), SCALE3 if j % 2 else SCALE))
    return out + "".join(P(tone, g) for g, tone in reversed(rows))


# ---------- Code Mage ----------
def mage_base():
    return shade(58, 164, 46, 5) + P(WOOD, tube("104,164 101,100 106,40", [5, 5, 4])) + P(T, dot(106, 34, 9))


def mage_arm(tone=C):
    return P(tone, tube("62,92 86,98 101,92", [17, 14, 11], caps=True)) + P(S, dot(102, 92, 6.5))


def mage_robe():
    return mage_arm() + P(C, shape("44,70! 78,70! 88,120 98,162! 14,162! 32,116")) + P(D, shape("56,70! 78,70! 88,120 98,162! 66,162! 64,110")) + P(T, poly("33,113 91,120 93,128 30,121"))


def mage_cloak():
    out = mage_arm() + P(D, shape("44,68! 26,96 8,142! 24,140 38,150! 52,120"))
    out += P(LEG, poly("42,130 58,130 56,158 38,158"), poly("64,130 80,130 86,158 68,158")) + P(LEATHER, shape("36,142! 57,142! 58,163! 30,163! 32,156"), shape("66,142! 86,142! 98,158 98,163! 68,163!"))
    out += P(C, shape("46,70! 78,70! 86,112 92,138! 34,138! 40,104")) + P(D, shape("64,70! 78,70! 86,112 92,138! 70,138! 72,104"))
    out += P(LEATHER2, poly("38,108 87,112 88,119 37,115")) + P(T, box(60, 108, 70, 119))
    return out + P(C, shape("40,72! 60,64 82,72! 80,88 60,94 42,88")) + P(T, dot(74, 84, 4))


def mage_coat():
    out = mage_arm(D) + P(LEG, poly("46,124 62,124 60,163 42,163"), poly("64,124 80,124 84,163 66,163")) + P(CREAM, shape("50,70! 78,70! 82,128! 46,128!")) + P(INK, *[dot(68, y, 1.8) for y in (90, 102, 114)])
    out += P(C, shape("42,72! 58,68! 56,110 52,154! 18,154! 32,112")) + P(D, shape("76,70! 82,74! 92,116 98,154! 80,154! 78,110"))
    out += P(CREAM, turn(box(32, 111, 42, 126), 8)) + P(GOLD, turn(box(27, 108, 30, 126), -6)) + P(D, poly("26,124 48,124 47,138 23,138"))
    return out + P(T, tube("44,76 60,86 80,78", [11, 13, 10], 24, caps=True), poly("50,80 60,84 54,108 44,104"))


def mage_covers():
    out = boards(shape("42,74! 80,72! 84,106 62,114 38,106!"), 62, [poly("42,74 53,73 42,85"), poly("80,72 70,72 82,83")])
    return out + P(LEATHER2, shape("30,86! 34,70 50,64 60,72! 56,86 42,92!")) + P(GOLD, tube("32,86 43,90 57,82", [3.5] * 3, 14)) + P(LEATHER, shape("72,72! 84,66 94,76 94,90! 82,90!"))


def mage_scales():
    out = scaled(shape("38,72! 60,64 84,72! 90,96 86,118! 60,126 34,116! 34,92")) + P(GOLD, tube("40,74 60,82 82,74", [5] * 3, 16))
    return out + P(SCALE, shape("28,92! 32,74 48,66 58,76! 54,90 40,96!")) + P("#8fd6c9", *[dot(x, y, 2.4) for x, y in ((38, 82), (46, 76), (45, 87))])


MAGE_NOSE = shape("76,56! 91,64 76,67!")
MAGE_FACE = P(S, shape("42,60 43,40 58,29 74,33 81,48 80,68 66,82 48,74"), MAGE_NOSE)
MAGE_EYES = P(INK, dot(66, 62.5, 2.4, 3), dot(76, 63, 2.2, 2.8))


def mage_beard():
    out = P(S, shape("44,50! 80,50! 80,68 66,82 48,74"), MAGE_NOSE) + P("#fffaf0", shape("44,64! 56,72 77,72! 76,96 58,112! 46,92")) + MAGE_EYES
    return out + P(C, shape("24,54! 60,42 98,56! 64,60"), shape("40,52! 44,26 24,6! 60,8 80,52!")) + P(D, shape("41,46! 60,44 79,49! 80,56 60,51 40,54!"))


def mage_curls():
    return MAGE_FACE + smile(70, 73) + P(DARK_HAIR, *[dot(*k) for k in ((46, 42, 11), (56, 33, 12), (69, 31, 11), (78, 38, 8), (45, 56, 7))]) + MAGE_EYES


def mage_curls_back():
    return P(DARK_HAIR, *[dot(*k) for k in ((40, 50, 13), (35, 64, 11), (40, 77, 9))])


def mage_braid():
    out = MAGE_FACE + smile(70, 73) + P(RED_HAIR, shape("40,62! 42,38 58,26 76,32 82,46! 66,42 54,46 50,62!"), tube("46,64 42,82 48,98 44,112", [11, 12, 10, 7], 30, caps=True), shape("40,109! 49,110! 47,122 40,120"))
    return out + P(T, turn(box(39, 104, 51, 109), 8)) + MAGE_EYES


def mage_braid_back():
    return P(RED_HAIR, shape("36,46! 50,30 60,40! 54,76 40,84!"))


# ---------- Sharp Knight ----------
KNIGHT_ARM = tube("94,72 106,92 106,112", [24, 20, 17], caps=True)


def knight_plate():
    out = P(STEEL2, poly("30,140 52,140 52,162 26,162"), poly("66,140 90,140 94,162 66,162"))
    return out + P(STEEL, shape("12,70! 34,52 84,52 106,70! 102,142! 18,142!")) + P(STEEL2, shape("70,52! 84,52 106,70! 102,142! 74,142! 78,96")) + P(STEEL, KNIGHT_ARM)


def knight_surcoat():
    """The long one, for people who meet clients."""
    out = P(STEEL2, poly("34,140 52,140 52,162 28,162"), poly("68,140 88,140 94,162 68,162")) + P(STEEL, KNIGHT_ARM, shape("12,72! 34,52 84,52 106,70! 100,92! 18,92!"))
    out += P(C, shape("30,56! 60,62 90,55! 94,100 102,152! 78,148 60,154 40,148 16,152! 26,100")) + P(D, shape("68,61! 90,55! 94,100 102,152! 78,148! 72,104"))
    return out + P(LEATHER2, poly("25,106 96,104 97,112 24,114")) + P(T, box(66, 103, 77, 114), move(poly("0,-9 7,0 0,9 -7,0"), 80, 82))


def knight_quilt():
    """A padded coat. Every seam is a test."""
    out = P(LEG, poly("32,136 54,136 52,154 28,154"), poly("66,136 90,136 92,154 66,154")) + P(LEATHER, shape("28,146! 53,146! 53,163! 22,163! 24,156"), shape("66,146! 91,146! 102,158 102,163! 66,163!"))
    coat = shape("14,72! 34,53 84,53 106,71! 102,140! 18,140!")
    out += P(C, coat) + P(D, coat.intersection(shape("72,40! 120,40! 120,150! 76,150! 80,96")))
    seams = [LineString([(x, 40), (x + s * 110, 150)]).buffer(.9) for s in (1, -1) for x in range(-100, 230, 21)]
    return out + P(T, join(*seams).intersection(coat.buffer(-3))) + P(C, KNIGHT_ARM) + P(T, tube("36,58 60,66 84,58", [9, 10, 9], 20, caps=True), box(20, 134, 101, 140))


def knight_front():
    out = P(CREAM, poly("99,40 105,30 111,40 111,102 99,102")) + P(GOLD, poly("91,101 119,101 119,108 91,108")) + P(WOOD, box(101, 108, 109, 126)) + P(STEEL, dot(105, 115, 9))
    return out + P(C, shape("8,78! 34,72 60,78! 60,116 34,140! 8,116")) + P(CREAM, poly("22,90 27,90 24,122 19,122"), poly("36,90 41,90 38,122 33,122"), poly("16,97 47,97 46,102 15,102"), poly("14,109 45,109 44,114 13,114"))


def knight_covers():
    out = boards(shape("30,62! 60,56 90,61! 95,112 62,122 26,112!"), 66, [poly("90,60 74,58 92,78"), poly("95,113 80,117 93,98")])
    return out + P(LEATHER, shape("8,80! 14,58 32,50 44,58! 40,76 24,86!"), shape("78,57! 94,52 110,64 114,84! 98,86 84,74!")) + P(GOLD, tube("11,79 26,83 41,69", [4] * 3, 14), tube("84,73 98,83 113,81", [4] * 3, 14))


def knight_scales():
    out = scaled(shape("26,62! 60,54 94,61! 99,116 80,124 62,130 42,124 22,116!")) + P(GOLD, tube("36,57 60,65 84,57", [6] * 3, 16))
    return out + P(SCALE, shape("6,84! 12,60 32,50 44,60! 36,78 22,88!"), shape("78,58! 94,51 112,64 116,86! 98,88 84,76!")) + P("#8fd6c9", *[dot(x, y, 2.6) for x, y in ((20, 70), (30, 62), (28, 74), (94, 62), (104, 70), (96, 74))])


def knight_helmet():
    out = P(STEEL, shape("44,54! 44,34 60,26 76,34 76,54!")) + P(INK, poly("52,38 78,38 78,46 52,46")) + P(WHITE, dot(63, 42, 2.4), dot(72, 42, 2.4))
    return out + P(T, shape("58,28! 46,10 30,16! 40,22 48,32!"))


KNIGHT_FACE = P(S, shape("45,60! 43,38 54,27 70,28 78,40 77,54 68,61!"), shape("76,42! 86,49 76,51!"))


def knight_crop():
    out = KNIGHT_FACE + P(DARK_HAIR, shape("43,50! 39,32 50,18 68,17 80,27 78,36! 64,32 54,36 51,50!"), poly("62,37 70,36 70,39 62,40")) + look(66, 44, 9)
    return out + P(DARK_HAIR, shape("56,53! 66,50 77,53! 74,62 64,64 55,60!")) + P(S2, tube("67,56 71,57 75,56", [2, 2.4, 2], 8))


def knight_knot():
    out = KNIGHT_FACE + P(FAIR, shape("43,54! 39,34 50,20 68,19 80,30 77,38! 66,30 56,36 51,44 50,56!"), dot(48, 14, 9)) + P(T, turn(box(46, 19, 58, 24), -20)) + look(66, 44, 9)
    return out + smile(67, 54, 8)


def knight_knot_back():
    return P(FAIR, shape("40,36! 52,34! 50,58 40,72 28,74! 36,58"))


# ---------- Web Weaver ----------
SMITH_NEAR = "22,64 10,96 34,118"


def smith_apron():
    out = P("#3c3154", poly("42,132 58,132 58,162 36,162"), poly("64,132 80,132 86,162 64,162")) + P(S2, tube("88,66 106,90 100,116", [24, 30, 22], caps=True))
    out += P(C, shape("14,58! 40,44 82,44 106,60! 88,104 82,140! 40,140! 32,100"))
    return out + P(D, shape("42,66! 80,66! 84,112 86,146! 36,146! 38,110")) + P(GOLD, box(38, 104, 85, 110))


def hammer():
    return P(WOOD, tube("18,150 34,118 46,92", [6, 6, 6])) + P(GREY, turn(box(30, 72, 66, 94), 25))


def smith_front():
    return hammer() + P(S, tube(SMITH_NEAR, [24, 31, 23], caps=True))


def smith_overalls():
    """All the pockets a component could ask for."""
    out = P(S2, tube("88,66 106,90 100,116", [24, 30, 22], caps=True)) + P(CREAM, shape("14,58! 40,44 82,44 106,60! 90,100 84,120! 38,120! 32,100"))
    out += P("#d9b98a", *[box(20, y, 104, y + 5).intersection(shape("14,58! 40,44 82,44 106,60! 90,100 84,120! 38,120! 32,100")) for y in (56, 70, 84, 98)])
    out += P(C, shape("38,72! 84,72! 86,120 90,162! 64,162! 62,142! 58,162! 32,162! 34,120")) + P(D, shape("64,72! 84,72! 86,120 90,162! 64,162! 62,142! 68,110"))
    out += P(C, poly("40,46 50,45 50,76 40,76"), poly("74,45 84,46 84,76 74,76")) + P(T, dot(45, 76, 4), dot(79, 76, 4))
    return out + P(D, box(46, 88, 62, 104)) + P(T, box(46, 88, 62, 92)) + P(LEATHER, shape("30,152! 59,152! 59,164! 24,164!"), shape("64,152! 91,152! 98,164! 64,164!"))


def smith_jacket():
    """Quilted once, by the forge, after the first spark."""
    out = P(LEG, poly("42,128 58,128 58,162 36,162"), poly("64,128 80,128 86,162 64,162")) + P(D, tube("88,66 106,90 100,112", [27, 32, 25], caps=True)) + P(S2, dot(99, 118, 10))
    out += P(CREAM, box(50, 46, 78, 130)) + P(C, shape("12,58! 40,43 58,46! 58,100 54,142! 32,142! 28,100")) + P(D, shape("70,45! 84,43 108,60! 90,102 90,142! 68,142! 72,100"))
    out += P(T, *[poly(f"54,{y} 74,{y} 74,{y + 5} 54,{y + 5}") for y in (72, 92, 112)], tube("44,48 60,56 80,48", [10, 11, 10], 20, caps=True))
    return out + P(D, poly("34,112 50,112 49,130 33,130")) + P(T, poly("34,112 50,112 50,116 34,116"))


def smith_jacket_front():
    return hammer() + P(C, tube("22,62 10,92 24,112", [27, 33, 26], caps=True)) + P(T, turn(box(12, 104, 38, 110), 28)) + P(S, dot(34, 119, 11.5))


def smith_covers():
    out = boards(shape("38,62! 82,62! 88,112 62,122 34,112!"), 64, [poly("38,61 52,61 37,76"), poly("82,61 69,61 85,76")])
    return out + P(LEATHER2, shape("80,60! 86,44 104,48 112,66! 102,78 88,76!")) + P(LEATHER, shape("8,72! 10,52 28,40 46,48! 42,66 26,78!")) + P(GOLD, tube("10,71 26,74 42,62", [4] * 3, 14), tube("88,74 100,76 111,65", [4] * 3, 14))


def smith_scales():
    out = scaled(shape("30,56! 60,48 90,56! 92,112 80,126 62,132 44,126 32,112!")) + P(GOLD, tube("40,52 60,60 82,52", [6] * 3, 16))
    return out + P(SCALE, shape("80,60! 86,43 106,48 114,68! 102,80 88,76!"), shape("6,74! 8,52 28,39 48,48! 42,68 26,80!")) + P("#8fd6c9", *[dot(x, y, 2.6) for x, y in ((18, 62), (30, 54), (28, 66), (96, 58), (104, 66))])


SMITH_FACE = P(S, shape("44,24! 60,16 80,22 82,42 68,54 46,48"))
GOGGLES = P("#3c3154", poly("48,29 84,29 84,34 48,34")) + P("#9fd6d2", dot(63, 32, 6.4), dot(77, 32, 6.4)) + P(INK, dot(65, 33, 2.3), dot(79, 33, 2.3))


def smith_bun():
    return SMITH_FACE + P(BROWN, shape("42,34! 42,16 62,8 82,20! 64,24 50,30"), dot(40, 14, 10)) + GOGGLES


def smith_moustache():
    out = SMITH_FACE + P(S2, dot(47, 36, 4.5)) + P(DARK_HAIR, shape("60,42! 70,39 82,42! 90,50! 74,48 58,53!")) + look(66, 32, 10)
    return out + P(LEATHER, shape("40,28! 42,10 62,3 82,12 84,24! 62,20")) + P(LEATHER2, shape("76,16! 96,18 96,24! 76,25!")) + P(GOLD, dot(62, 11, 3.4))


def smith_wrap():
    """Hair tied up in a cloth, with the knot in front."""
    out = SMITH_FACE + P(GOLD, dot(47, 45, 4)) + smile(66, 43) + look(64, 33, 11)
    return out + P(C, shape("42,34! 34,16 52,3 74,6 83,24! 62,20 50,28")) + P(T, shape("60,18! 72,6 84,20! 74,26!"), poly("76,16 92,6 90,20"), poly("78,18 94,24 82,28"))


# ---------- API Ranger ----------
def ranger_legs(tone="#5a3447", tone2="#6b4054"):
    return P(tone, tube("54,104 40,132 22,158", [13, 10, 8]), poly("14,156 32,160 30,166 10,164")) + P(tone2, tube("60,104 78,130 74,160", [14, 11, 9]), poly("68,157 92,160 92,166 68,166"))


def satchel():
    return P(CLAW, turn(box(30, 92, 58, 114), 8)) + P(CREAM, turn(poly("36,82 58,82 58,96 36,96"), -8)) + P(TONGUE, dot(47, 92, 2.6))


def ranger_cape():
    out = ranger_legs() + P(D, shape("52,44! 30,70 10,116! 34,108 60,112!")) + P(T, shape("46,58! 70,54 78,82 68,112! 42,110!"))
    return out + P(C, shape("46,46! 74,44! 82,72 58,80 40,112! 32,86")) + satchel()


def ranger_front(tone=C):
    return P(tone, tube("68,62 86,78 104,72", [13, 11, 9], caps=True)) + P(S, dot(106, 71, 5.6)) + P(CREAM, turn(box(100, 54, 120, 68), 12)) + P(TONGUE, dot(110, 61, 2.4))


def ranger_poncho():
    """For 429 weather: too much, too fast, from above."""
    out = ranger_legs() + P(C, shape("50,46! 74,46! 84,80 90,108! 74,104 62,114 46,106 20,116! 28,80")) + P(D, shape("64,46! 74,46! 84,80 90,108! 74,104 62,114! 68,80"))
    band = shape("50,46! 74,46! 84,80 90,108! 74,104 62,114 46,106 20,116! 28,80")
    return out + P(T, band.intersection(move(band.difference(move(band, 0, -7)), 0, -9)), dot(60, 64, 2.6), dot(61, 76, 2.6))


def ranger_jacket():
    """A proper uniform. The buttons go in order: 200, 201, 204."""
    out = ranger_legs("#2d4270", "#3a5080") + P(C, shape("44,48! 74,45! 80,78 74,112! 38,114! 36,80")) + P(D, shape("66,46! 74,45! 80,78 74,112! 58,113! 66,80"))
    out += P(LEATHER2, tube("46,50 58,76 70,106", [5, 5, 5], 20), poly("37,102 76,99 76,106 37,109")) + P(T, *[dot(70, y, 2.4) for y in (62, 74, 86)], shape("42,50! 60,58 76,47! 76,54 60,66 42,58!"))
    return out + satchel()


def ranger_covers():
    out = boards(shape("40,56! 76,52! 80,84 62,98 38,90!"), 60, [poly("76,51 66,52 78,64"), poly("40,56 50,54 40,66")])
    return out + P(LEATHER2, shape("30,72! 34,54 48,46 60,52! 54,68 42,76!")) + P(GOLD, tube("32,72 43,73 55,64", [3.6] * 3, 14))


def ranger_scales():
    out = scaled(shape("38,56! 58,48 76,52! 82,84 76,102! 56,108 36,100!"), 12, 9.5) + P(GOLD, tube("44,52 60,58 76,50", [5] * 3, 16))
    return out + P(SCALE, shape("28,76! 32,54 48,45 62,53! 54,71 40,80!")) + P("#8fd6c9", *[dot(x, y, 2.3) for x, y in ((38, 65), (47, 56), (46, 68))])


def ranger_hood():
    out = P(C, shape("44,46! 46,16 66,2! 78,12 88,24! 78,48!")) + P(S, shape("58,24! 84,20! 88,34 76,48 58,44"))
    return out + P(INK, dot(74, 31, 2.3, 2.9), dot(83, 31, 2.3, 2.9)) + P(D, shape("56,22! 72,14 90,22! 76,24 60,30"))


RANGER_FACE = P(S, shape("50,50! 47,28 56,15 74,13 86,24 86,38 74,49!"), shape("85,28! 95,34 85,37!"), poly("52,42 70,44 70,56 52,56"))


def ranger_cap():
    """Short hair under a postal cap."""
    out = RANGER_FACE + P(FAIR, shape("46,38! 45,22 56,18! 58,30 53,42!")) + look(74, 30, 9, 2.3) + smile(74, 41, 8)
    return out + P(C, shape("44,22! 48,6 66,3 84,8 88,20! 66,16")) + P(D, shape("80,14! 102,18 102,24! 80,23!")) + P(T, dot(70, 9, 3.6))


def ranger_locs():
    out = RANGER_FACE + P(DARK_HAIR, shape("46,40! 42,18 58,4 78,6 88,20! 72,17 60,21 53,40!")) + look(74, 30, 9, 2.3) + smile(74, 41, 8)
    return out + P(DARK_HAIR, *[tube(p, [7, 7.5, 5], 20, caps=True) for p in ("50,24 47,44 50,60", "46,24 38,46 38,66")]) + P(T, turn(box(44, 48, 54, 52), -6), turn(box(33, 52, 43, 56), 4))


def ranger_locs_back():
    return P(DARK_HAIR, tube("48,18 30,38 24,62", [10, 8, 6], 20, caps=True))


# ---------- Lint ----------
# pose: what lint.py was given for the head, then where the scarf goes round and where its end hangs
LINT = {
    "lint": (dict(), "48,96 82,108 122,98", "60,104 46,124 52,146"),
    "lint-point": (dict(head="92,72 130,58 172,62 214,80", at=(132, 58), ear=(94, 42)), "54,98 90,110 130,98", "66,104 50,122 54,146"),
    "lint-hint": (dict(head="92,72 128,68 164,92 192,128", at=(132, 67), ear=(94, 46)), "56,96 90,108 130,102", "66,104 50,122 54,146"),
    "lint-cheer": (dict(head="80,72 112,58 148,50 188,34", at=(114, 54), ear=(74, 46)), "52,96 86,106 126,92", "118,98 140,112 160,104"),
    "lint-think": (dict(head="78,64 116,62 148,84 164,120", at=(116, 62)), "48,96 82,108 122,100", "60,104 46,124 52,146"),
    "lint-brave": (dict(head="84,46 118,38 156,46 200,64", at=(122, 37), ear=(82, 20)), "52,80 88,92 126,80", "62,86 34,96 14,88"),
    "lint-rest": (dict(head="84,112 118,104 154,130 176,184", at=(122, 112), ear=(80, 88)), "52,134 82,148 122,146", "62,142 48,160 52,182"),
    "lint-head": (dict(), None, None),
}
JUMPS = ("lint-cheer",)  # drawn 17 higher, like the pose itself


def lamp(head="76,66 112,60 152,72 194,92", widths=(48, 54, 29, 16), at=(117, 57), ear=(80, 38)):
    """A headlamp for the deeper tunnels."""
    skull = join(tube(head, widths, 60).buffer(3), dot(*at, 24))
    mx, my = ear[0] * .42 + at[0] * .58, ear[1] * .42 + at[1] * .58
    band = turn(box(mx - 5, my - 60, mx + 5, my + 24), 14, origin=(mx, my)).intersection(skull.buffer(1.5))
    top = min(band.exterior.coords, key=lambda p: p[1])
    x, y = top[0] + 6, top[1] - 1
    return P("#bf3b2f", band) + P(VEST, turn(box(x - 13, y - 12, x + 9, y + 12), 12, origin=(x, y))) + P("#fff3cf", dot(x + 9, y + 2, 7, 11)) + P(WHITE, dot(x + 10, y + 2, 3.6, 7))


def scarf(route, tail):
    end, line = tube(tail, [15, 17, 15], 24), path(tail)
    stripes = [LineString([(x - ty * 14, y + tx * 14), (x + ty * 14, y - tx * 14)]).buffer(2.6) for x, y, tx, ty in (frame(line, k) for k in (.62, .82))]
    return P(SCALE2, end) + P(CREAM, join(*stripes).intersection(end)) + P(SCALE, tube(route, [18, 22, 17], 30, caps=True))


def crown(head="76,66 112,60 152,72 194,92", widths=(48, 54, 29, 16), at=(117, 57), ear=(80, 38)):
    """Where a hat sits: puts shapes drawn around 0,0 on top of the head, turned the way the head is."""
    skull = join(tube(head, widths, 60).buffer(3), dot(*at, 24))
    (x0, y0, _), (x1, y1, _) = pts(head)[:2]
    x = ear[0] * .5 + at[0] * .5
    y = box(x - .5, -99, x + .5, 300).intersection(skull).bounds[1]
    return lambda g: move(g, x, y, 1, math.degrees(math.atan2(y1 - y0, x1 - x0)))


def bobble(**head):
    """Winter: knitted by somebody who measured the head once, from memory."""
    on = crown(**head)
    cap = shape("-34,14! -33,-10 -18,-28 2,-32 22,-26 33,-8 32,14! 0,8")
    rib = shape("-37,8! 0,1 35,8! 36,22! 0,15 -37,22!")
    return (P("#3f6fb5", on(cap)) + P("#2c5290", on(shape("-34,14! -33,-10 -18,-28 -6,-31! -18,-14 -20,11!")))
            + P(CREAM, on(join(*[poly(f"{x},-4 {x + 6},-13 {x + 12},-4 {x + 6},5") for x in (-20, -4, 12)])))
            + P(TONGUE, on(rib)) + P("#c94c42", on(join(*[box(x, 4, x + 2.6, 19).intersection(rib) for x in range(-30, 34, 9)])))
            + P(CREAM, on(join(dot(2, -39, 11), *[dot(2 + 9 * math.cos(a * 1.047), -39 + 9 * math.sin(a * 1.047), 4.6) for a in range(6)]))) + P("#e2c9a0", on(dot(5, -35, 5))))


def flower(**head):
    """Spring: it was there this morning, and now it lives there."""
    on = crown(**head)
    petals = lambda x, y, r: join(*[dot(x + r * math.cos(a * 1.257 - 1.571), y + r * math.sin(a * 1.257 - 1.571), r * .74) for a in range(5)])
    return (P("#5f8a4a", on(join(shape("-12,0! -30,-4 -36,-16! -18,-14"), shape("6,0! 24,-2 32,-12! 14,-14"), tube("-6,4 -8,-10 -4,-20", [5, 4, 4], 12))))
            + P("#ee6a8f", on(petals(-4, -22, 13))) + P("#c94873", on(join(*[tube(f"-4,-22 {-4 + 15 * math.cos(a * 1.257 - 1.571)},{-22 + 15 * math.sin(a * 1.257 - 1.571)}", [2.4, 1], 6) for a in range(5)])))
            + P(GOLD, on(dot(-4, -22, 7))) + P("#8fa0e0", on(petals(17, -8, 6))) + P(GOLD, on(dot(17, -8, 3.2))))


def sunhat(**head):
    """Summer: straw, and wide enough for the snout to be in the sun anyway."""
    on = crown(**head)
    return (P("#c99a4a", on(shape("-58,14 -34,1 0,-3 36,1 60,12 38,20 0,13 -36,21"))) + P("#f3d48a", on(shape("-58,12 -34,-1 0,-6 36,-1 60,10 36,14 0,8 -36,16")))
            + P("#f3d48a", on(shape("-29,6! -28,-18 -14,-28 2,-25 18,-28 29,-16 29,5! 0,1"))) + P("#dcb565", on(shape("-29,6! -28,-18 -14,-28! -18,-12 -17,3!")))
            + P("#2f8f83", on(shape("-29.5,-7! 0,-12 29.5,-8! 30,5! 0,1 -29.5,6!"))) + P("#22736a", on(shape("24,-8! 42,2 50,16! 40,14 36,20! 30,8 22,4!"))))


def leaves(route):
    """Autumn: the collar came down by itself. Lint only stood under it."""
    leaf, tones, line, out = shape("0,-13! 9,-7 9,4 0,15! -9,4 -9,-7"), ("#d2452f", GOLD, "#a5643a", "#e0762c"), path(route), ""
    for row, count, grow in ((0, 7, 1.12), (1, 6, .95)):
        for i in range(count):
            x, y, tx, ty = frame(line, .02 + (i + row * .5) * .96 / 6)
            n = math.degrees(math.atan2(ty, tx)) + (-20, 14, -6, 22, -14, 8, -18)[i]
            at = lambda g: move(g, x, y + (6 if row == 0 else -3), grow, n)
            out += P(tones[(i + row * 2) % 4], at(leaf)) + P("#7a3b22", at(box(-.9, -10, .9, 11)))
    return out


def lint_wears():
    """What Lint can put on, one symbol per pose, to lay over the pose in the same box."""
    for pose, (head, route, tail) in LINT.items():
        for name, body in (
                ("lamp", lamp(**head)), ("scarf", scarf(route, tail) if route else ""), ("bobble", bobble(**head)), ("flower", flower(**head)),
                ("sunhat", sunhat(**head)), ("leaves", leaves(route) if route else "")):
            if body:
                yield f"{pose}-{name}", f'<g transform="translate(0 -17)">{body}</g>' if pose in JUMPS else body


nothing = lambda: ""
# class: colours, skin it has today, base, then what there is to choose from: name: (drawing, the part behind the hero or in front)
CLASSES = {
    "mage": dict(colours=("violet", "moss", "brick", "night"), skin="a", base=mage_base,
                 hair={"hat": (mage_beard, nothing), "curls": (mage_curls, mage_curls_back), "braid": (mage_braid, mage_braid_back)},
                 clothes={"robe": (mage_robe, nothing), "cloak": (mage_cloak, nothing), "coat": (mage_coat, nothing)},
                 armour={"covers": mage_covers, "scales": mage_scales}),
    "knight": dict(colours=("royal", "moss", "brick", "violet"), skin="b", base=lambda: shade(60, 164, 50, 5),
                   hair={"helmet": (knight_helmet, nothing), "crop": (knight_crop, nothing), "knot": (knight_knot, knight_knot_back)},
                   clothes={"plate": (knight_plate, knight_front), "surcoat": (knight_surcoat, knight_front), "quilt": (knight_quilt, knight_front)},
                   armour={"covers": knight_covers, "scales": knight_scales}),
    "smith": dict(colours=("ember", "moss", "night", "violet"), skin="c", base=lambda: shade(60, 164, 42, 5),
                  hair={"bun": (smith_bun, nothing), "moustache": (smith_moustache, nothing), "wrap": (smith_wrap, nothing)},
                  clothes={"apron": (smith_apron, smith_front), "overalls": (smith_overalls, smith_front), "jacket": (smith_jacket, smith_jacket_front)},
                  armour={"covers": smith_covers, "scales": smith_scales}),
    "ranger": dict(colours=("teal", "brick", "night", "violet"), skin="b", base=lambda: shade(62, 164, 40, 5),
                   hair={"hood": (ranger_hood, nothing), "cap": (ranger_cap, nothing), "locs": (ranger_locs, ranger_locs_back)},
                   clothes={"cape": (ranger_cape, ranger_front), "poncho": (ranger_poncho, ranger_front), "jacket": (ranger_jacket, ranger_front)},
                   armour={"covers": ranger_covers, "scales": ranger_scales}),
}


def parts():
    """Every layer with its symbol name. Layers with nothing on them are left out."""
    for c, k in CLASSES.items():
        layers = [("base", k["base"])]
        for slot, second in (("hair", "back"), ("clothes", "front")):
            for n, (f, g) in k[slot].items():
                layers += [(f"{slot}-{n}", f), (f"{slot}-{n}-{second}", g)]
        layers += [(f"armour-{n}", f) for n, f in k["armour"].items()]
        yield from ((f"{c}-{n}", f()) for n, f in layers if f())


def dressed(c, hair=None, clothes=None, armour=None, colour=None, skin=None):
    """A whole hero, for previews."""
    k = CLASSES[c]
    h, w = k["hair"][hair or next(iter(k["hair"]))], k["clothes"][clothes or next(iter(k["clothes"]))]
    cloth, face = COLOURS[colour or k["colours"][0]], SKIN[skin or k["skin"]]
    body = k["base"]() + h[1]() + w[0]() + (k["armour"][armour]() if armour else "") + h[0]() + w[1]()
    for name, tone in zip((C, D, T, S, S2), (*cloth, *face)):
        body = body.replace(name, tone)
    return body

"""The four heroes and the figure without a class. Each has its own build, so they differ as black shapes too."""
from shapes import *

BOX = "0 0 120 170"


def face(x, y, gap=10, r=2.5):
    return P(INK, dot(x, y, r, r * 1.25), dot(x + gap, y, r, r * 1.25))


def mage():
    """Tall and leaning: one long triangle from hem to hat."""
    robe, dark, skin = "#6c57b0", "#51408c", "#8d5a3c"
    out = shade(58, 164, 46, 5)
    out += P("#8a5f3c", tube("104,164 101,100 106,40", [5, 5, 4])) + P(GOLD, dot(106, 34, 9)) + P(robe, tube("62,92 86,98 101,92", [17, 14, 11], caps=True)) + P(skin, dot(102, 92, 6.5))
    out += P(robe, shape("44,70! 78,70! 88,120 98,162! 14,162! 32,116"))
    out += P(dark, shape("56,70! 78,70! 88,120 98,162! 66,162! 64,110"))
    out += P(GOLD, poly("33,113 91,120 93,128 30,121"))
    out += P(skin, shape("44,50! 80,50! 80,68 66,82 48,74")) + P(skin, shape("76,56! 91,64 76,67!"))
    out += P(CREAM, shape("44,64! 56,72 77,72! 76,96 58,112! 46,92"))
    out += P(INK, dot(66, 62.5, 2.4, 3), dot(76, 63, 2.2, 2.8))
    out += P(robe, shape("24,54! 60,42 98,56! 64,60")) + P(robe, shape("40,52! 44,26 24,6! 60,8 80,52!")) + P(dark, shape("41,46! 60,44 79,49! 80,56 60,51 40,54!"))
    return out


def knight():
    """Wide and square: a wall with a very small head."""
    steel, dark, blue = "#aebbd6", "#8494b8", "#3f5bb5"
    out = shade(60, 164, 50, 5)
    out += P(dark, poly("30,140 52,140 52,162 26,162"), poly("66,140 90,140 94,162 66,162"))
    out += ""
    out += P(steel, shape("12,70! 34,52 84,52 106,70! 102,142! 18,142!")) + P(dark, shape("70,52! 84,52 106,70! 102,142! 74,142! 78,96"))
    out += P(steel, tube("94,72 106,92 106,112", [24, 20, 17], caps=True))
    out += P(CREAM, poly("99,40 105,30 111,40 111,102 99,102")) + P(GOLD, poly("91,101 119,101 119,108 91,108")) + P("#8a5f3c", box(101, 108, 109, 126)) + P(steel, dot(105, 115, 9))
    out += P(blue, shape("8,78! 34,72 60,78! 60,116 34,140! 8,116")) + P(CREAM, poly("22,90 27,90 24,122 19,122"), poly("36,90 41,90 38,122 33,122"), poly("16,97 47,97 46,102 15,102"), poly("14,109 45,109 44,114 13,114"))
    out += P(steel, shape("44,54! 44,34 60,26 76,34 76,54!")) + P(INK, poly("52,38 78,38 78,46 52,46")) + P(WHITE, dot(63, 42, 2.4), dot(72, 42, 2.4))
    out += P(TONGUE, shape("58,28! 46,10 30,16! 40,22 48,32!"))
    return out


def smith():
    """All shoulders and forearms on short legs."""
    skin, dark, shirt, apron = "#e0a57a", "#c4865c", "#d9573f", "#5a3447"
    out = shade(60, 164, 42, 5)
    out += P("#3c3154", poly("42,132 58,132 58,162 36,162"), poly("64,132 80,132 86,162 64,162"))
    out += P(dark, tube("88,66 106,90 100,116", [24, 30, 22], caps=True))
    out += P(shirt, shape("14,58! 40,44 82,44 106,60! 88,104 82,140! 40,140! 32,100"))
    out += P(apron, shape("42,66! 80,66! 84,112 86,146! 36,146! 38,110")) + P(GOLD, box(38, 104, 85, 110))
    out += P("#8a5f3c", tube("18,150 34,118 46,92", [6, 6, 6])) + P("#8a8fa3", turn(box(30, 72, 66, 94), 25))
    out += P(skin, tube("22,64 10,96 34,118", [24, 31, 23], caps=True))
    out += P(skin, shape("44,24! 60,16 80,22 82,42 68,54 46,48"))
    out += P("#7a2e1d", shape("42,34! 42,16 62,8 82,20! 64,24 50,30"), dot(40, 14, 10))
    out += P("#3c3154", poly("48,29 84,29 84,34 48,34")) + P("#9fd6d2", dot(63, 32, 6.4), dot(77, 32, 6.4)) + P(INK, dot(65, 33, 2.3), dot(79, 33, 2.3))
    return out


def ranger():
    """Thin and long, bent forward like a hook, already on the way."""
    skin, cape, dark = "#c98b62", "#2f8f83", "#22736a"
    out = shade(62, 164, 40, 5)
    out += P("#5a3447", tube("54,104 40,132 22,158", [13, 10, 8]), poly("14,156 32,160 30,166 10,164")) + P("#6b4054", tube("60,104 78,130 74,160", [14, 11, 9]), poly("68,157 92,160 92,166 68,166"))
    out += P(dark, shape("52,44! 30,70 10,116! 34,108 60,112!"))
    out += P(GOLD, shape("46,58! 70,54 78,82 68,112! 42,110!"))
    out += P(cape, shape("46,46! 74,44! 82,72 58,80 40,112! 32,86"))
    out += P(CLAW, turn(box(30, 92, 58, 114), 8)) + P(CREAM, turn(poly("36,82 58,82 58,96 36,96"), -8)) + P(TONGUE, dot(47, 92, 2.6))
    out += P(cape, tube("68,62 86,78 104,72", [13, 11, 9], caps=True)) + P(skin, dot(106, 71, 5.6)) + P(CREAM, turn(box(100, 54, 120, 68), 12)) + P(TONGUE, dot(110, 61, 2.4))
    out += P(cape, shape("44,46! 46,16 66,2! 78,12 88,24! 78,48!"))
    out += P(skin, shape("58,24! 84,20! 88,34 76,48 58,44")) + face(74, 31, 9, 2.3) + P(dark, shape("56,22! 72,14 90,22! 76,24 60,30"))
    return out


def none():
    """Nobody yet: a paper figure waiting to be coloured in."""
    out = shade(60, 164, 36, 5) + P(CREAM, shape("38,76! 60,68 82,76! 92,130 88,162! 32,162! 28,130"), dot(60, 44, 25))
    out += P(CLAW, tube("52,38 60,28 69,36 61,46 60,52", [5, 5, 5, 5, 5]), dot(60, 60, 3.2))
    return out + f'<path d="M44 92Q60 98 76 92M40 128H80" fill="none" stroke="{CLAW}" stroke-width="3" stroke-dasharray="6 5"/>'


HEROES = {"fig-mage": mage, "fig-knight": knight, "fig-smith": smith, "fig-ranger": ranger, "fig-none": none}

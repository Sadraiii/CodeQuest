"""What you find in the regions, one thing at a time. Every one of them is a joke somebody who writes that code knows."""
from props import star
from shapes import *


def egg():
    g = shape("40,6 54,14 63,34 65,50 57,67 40,74 23,67 15,50 17,34 26,14")
    return P(CREAM, g) + P("#e2bf8d", g.difference(move(g, -13, -3))) + P("#2f8f83", dot(32, 30, 4), dot(28, 48, 5), dot(42, 58, 4), dot(41, 40, 3))


def wheel():
    spokes = [turn(box(37, 14, 43, 66), a, origin=(40, 40)) for a in (0, 60, 120)]
    return P("#5a3447", dot(40, 40, 34)) + P("#c4824f", dot(40, 40, 27)) + P("#5a3447", *[turn(poly("40,34 34,17 46,17"), a, origin=(40, 40)) for a in range(30, 390, 60)]) + P(GOLD, dot(40, 40, 8)) + P(INK, dot(40, 40, 3))


def pickle():
    return P("#bfe0dd", shape("16,20! 64,20! 68,32 68,74! 12,74! 12,32")) + P("#6f9a3a", tube("28,66 26,48 31,32", [13, 16, 11], 20, caps=True), tube("50,68 53,52 48,36", [13, 15, 11], 20, caps=True)) + P("#537a26", dot(26, 44, 2.2), dot(30, 56, 2.2), dot(51, 46, 2.2), dot(53, 60, 2.2)) + P(TONGUE, poly("13,8 67,8 67,22 13,22")) + P(WHITE, poly("34,46 60,44 61,62 35,64"))+ P(INK, poly("38,51 56,50 56,52.5 38,53.5"), poly("38,57 50,56 50,58.5 38,59.5"))


def tusk():
    """:= is called the walrus. This is all it left."""
    return P(CREAM, shape("22,10! 40,6 50,8! 60,34 50,58 34,76! 38,50 32,28")) + P("#e2bf8d", shape("42,7! 50,8! 60,34 50,58 34,76! 50,48 50,26")) + P("#8a5f3c", shape("18,14! 36,2 54,6! 54,16 38,14 24,22!"))


def comma():
    """The one that makes ("egg",) a tuple."""
    return P(TONGUE, shape("40,10 60,20 62,40 50,62 28,76! 38,56 32,48! 20,36 24,16")) + P("#c94c42", shape("52,14! 60,20 62,40 50,62 28,76! 46,54 52,34"))


def skin():
    """Shed when Python went from 2 to 3."""
    s = tube("8,62 26,70 36,50 26,30 44,14 62,24 58,46 70,60", [6, 13, 16, 16, 17, 16, 12, 5], 70)
    return P("#cfe3da", s) + P("#9cc4b8", *[move(poly("0,-6 6,0 0,6 -6,0"), x, y, .8, t) for x, y, t in ((24, 64, 0), (34, 48, 0), (29, 30, 0), (42, 17, 0), (58, 26, 0), (58, 44, 0))])


def semicolon():
    """C#. The program did nothing without it, and it is this small."""
    return P("#5a6fc4", dot(40, 20, 13), shape("40,42 54,46 55,62 44,74 28,78! 36,66 32,62! 26,50")) + P("#4356a3", shape("46,10! 53,20 46,30! 49,20"), shape("48,43! 55,52 54,64 44,74 28,78! 44,66 49,54"))


def sealed():
    """A sealed class. Nobody inherits this letter."""
    return P(CREAM, turn(box(8, 20, 72, 64), -6)) + P("#e2bf8d", turn(poly("8,20 72,20 42,46 38,46"), -6, origin=(40, 42))) + P("#c94c42", dot(41, 44, 12)) + P(TONGUE, dot(40, 43, 9)) + P("#c94c42", star(40, 43, 6))


def boxed():
    """42 in a box. It was a number before it became an object."""
    return P("#a5643a", poly("10,30 54,24 54,70 10,72")) + P("#8a4f2c", poly("54,24 70,32 70,66 54,70")) + P("#c4824f", poly("10,30 2,20 42,14 54,24"), poly("54,24 64,12 78,22 70,32")) + text(32, 58, "42", 24, CREAM, -4)


def fork():
    """It only plays one note: C sharp."""
    return P("#aebbd6", tube("28,6 28,34 40,46 52,34 52,6", [7, 7, 8, 7, 7], 40), box(36.5, 44, 43.5, 64)) + P("#8494b8", tube("46,42 52,34 52,6", [4, 4, 4], 20)) + P("#8494b8", dot(40, 69, 7)) + P(GOLD, *[tube(p, [3, 3, 3], 12, caps=True) for p in ("16,10 11,20 16,30", "64,10 69,20 64,30", "7,6 0,20 7,34", "73,6 80,20 73,34")])


def spool():
    """One thread. Somebody has been waiting at the other end of it since startup."""
    return P("#a5643a", box(18, 8, 62, 17), box(18, 63, 62, 72)) + P("#8a4f2c", box(46, 8, 62, 17), box(46, 63, 62, 72)) + P("#7d62b5", shape("24,17! 56,17! 53,40 56,63! 24,63! 27,40")) + P("#5f4894", *[turn(box(25, y, 55, y + 2.6), -7) for y in (24, 33, 42, 51)]) + P("#7d62b5", tube("54,56 70,52 66,66 78,74", [3, 3, 3, 3], 24, caps=True))


def parachute():
    """?. has saved more programs than any of them will admit."""
    return P("#2f8f83", shape("6,36! 14,12 40,4 66,12 74,36! 62,30 52,36! 40,30 28,36! 18,30")) + P("#22736a", shape("40,4! 66,12 74,36! 62,30 52,36! 50,16")) + P(CLAW, *[poly(f"{x},36 {x + 1.6},36 41,60 39,60") for x in (7, 28, 51, 72)]) + P(GOLD, turn(box(28, 56, 52, 76), 4)) + text(40, 72, "?.", 16, INK, 4)


def at_sign():
    """A branding iron. Everything it touches becomes C#."""
    ring = tube("48,44 40,52 30,44 32,32 44,28 50,36 50,48 60,48 64,36 54,18 36,14 18,26 16,46 28,62 46,64", [6] * 15, 90, caps=True)
    return P("#5a3447", tube("46,64 60,70 78,74", [7, 6, 6], 16, caps=True)) + P("#ee5f3f", ring)


def plug():
    """The live connection. Please do not step on it."""
    return P("#3c3154", tube("36,54 34,70 12,68 4,76", [7, 6, 6, 6], 24, caps=True)) + P(GOLD, turn(shape("22,28! 52,28! 52,44 44,56 30,56 22,44"), 14)) + P(GOLD_DARK, turn(shape("42,28! 52,28! 52,44 44,56! 38,56! 44,42"), 14, origin=(37, 42))) + P("#8a8fa3", turn(box(27, 12, 32, 29), 14, origin=(37, 42)), turn(box(42, 12, 47, 29), 14, origin=(37, 42))) + P(TONGUE, poly("62,6 54,20 61,20 56,34 72,16 64,16 70,6"))


def puzzle():
    """ChildContent. It fits wherever somebody left room for it."""
    piece = join(box(14, 24, 58, 68), dot(36, 18, 9), dot(65, 46, 9)).difference(join(dot(36, 62, 9), dot(20, 46, 8)))
    return P("#3f6f8f", piece) + P("#2f5570", piece.intersection(poly("46,0 80,0 80,80 52,80")))


def coal():
    """Hot reload. Still warm from the last save."""
    return P("#43354f", shape("10,58! 14,36 34,26! 58,32 72,52! 64,70 24,72!")) + P("#ee5f3f", poly("22,52 38,44 34,56"), poly("44,38 60,48 50,54"), poly("36,62 54,60 46,68")) + P(GOLD, poly("28,50 36,47 34,53"), poly("50,44 57,49 51,51")) + P("#b9b2c4", tube("30,20 24,12 32,4", [3, 4, 3], 14, caps=True), tube("48,22 42,12 50,2", [3, 4, 3], 14, caps=True))


def door_key():
    """@key. Without it the list forgets who is who."""
    return P(GOLD, dot(24, 26, 19).difference(dot(24, 26, 9)), turn(box(36, 22, 76, 31), 42, origin=(24, 26)), turn(box(58, 30, 64, 42), 42, origin=(24, 26)), turn(box(69, 30, 75, 40), 42, origin=(24, 26))) + P(GOLD_DARK, turn(box(40, 28, 76, 31), 42, origin=(24, 26)))


def mirror():
    """@bind. You change, it changes. It changes, you change."""
    return P("#a5643a", dot(38, 32, 28, 30), turn(box(33, 58, 43, 80), -8, origin=(38, 58))) + P("#8fd6c9", dot(38, 32, 21, 23)) + P("#fffdf7", *[turn(box(x, 14, x + w, 50), 30, origin=(38, 32)).intersection(dot(38, 32, 21, 23)) for x, w in ((30, 7), (42, 3))])


def teapot():
    """418. It was asked for coffee."""
    return P("#c94c42", tube("18,48 6,40 4,26", [13, 8, 7], 20), shape("58,30! 78,26 76,54 56,60! 58,52 68,46 68,36 58,38!")) + P(TONGUE, shape("18,62! 12,42 24,26 52,26 64,42 58,62! 48,70! 28,70!")) + P("#c94c42", shape("50,27! 64,42 58,62! 48,70! 42,70! 54,50")) + P("#c94c42", shape("24,26! 38,16 52,26!"), dot(38, 14, 5)) + text(36, 54, "418", 15, WHITE)


def signpost():
    """404. It used to point at something."""
    return P("#8a5f3c", poly("37,10 44,10 45,78 36,78")) + P(CREAM, turn(poly("6,18 58,18 72,29 58,40 6,40"), -5)) + P("#a5643a", turn(poly("20,46 66,46 66,62 20,62 10,54"), 6)) + text(34, 36, "404", 17, INK, -5)


def cookie():
    """Set-Cookie. You got it once, and now you have to show it every time."""
    c = dot(40, 42, 32).difference(join(dot(66, 14, 11), dot(74, 28, 8)))
    return P("#c9924f", c) + P("#a87338", c.difference(move(c, -6, -5))) + P("#5a3447", *[dot(x, y, r) for x, y, r in ((28, 30, 4.5), (46, 38, 4), (30, 52, 5), (50, 58, 4.5), (44, 20, 3), (18, 42, 3))])


def stamp():
    """POST. Every time you use it, something new exists."""
    edge = join(box(12, 10, 68, 70)).difference(join(*[dot(x, y, 3.4) for k in range(7) for x, y in ((14 + k * 8.7, 10), (14 + k * 8.7, 70), (12, 12 + k * 9.3), (68, 12 + k * 9.3))]))
    return P(CREAM, edge) + P("#3f6f8f", box(20, 18, 60, 62)) + P("#8fb98a", shape("20,62! 20,48 34,40 46,50 60,44! 60,62!")) + P(GOLD, dot(48, 30, 6)) + P(INK, *[tube(f"{44 + 2 * k},{y} {58 + k},{y - 4} {78},{y}", [2, 2, 2], 14) for k, y in ((0, 58), (1, 64))])


def bell():
    """A webhook. Don't call us."""
    return P(GOLD_DARK, dot(40, 68, 8)) + P(GOLD, shape("12,62! 20,50 22,28 40,14 58,28 60,50 68,62!"), dot(40, 12, 5)) + P(GOLD_DARK, shape("44,15! 58,28 60,50 68,62! 50,62! 52,36")) + P("#8a8fa3", tube("40,12 40,2 52,2 52,10", [3.4] * 4, 16, caps=True))


def token():
    """A bearer token. Whoever holds it is you."""
    return P("#a87338", dot(41, 43, 31)) + P(GOLD, dot(39, 40, 31)) + P(GOLD_DARK, dot(39, 40, 24)) + P(GOLD, dot(39, 40, 21)) + P("#a5643a", dot(39, 34, 7), shape("26,54! 30,44 39,42 48,44 52,54!"))


def hook():
    """It came with an e-mail from the boss."""
    return P("#8a8fa3", dot(46, 10, 7).difference(dot(46, 10, 3.4)), tube("46,16 47,44 40,66 22,62 20,48", [5, 5, 6, 5, 3], 50), poly("20,40 30,52 19,54")) + P(CREAM, turn(box(28, 26, 68, 52), 9)) + P("#e2bf8d", turn(poly("28,26 68,26 48,42"), 9, origin=(48, 39))) + P(TONGUE, dot(64, 30, 6))


def sticky():
    """It was under the keyboard. It is always under the keyboard."""
    return P("#f9d27a", turn(poly("12,12 68,12 68,54 54,68 12,68"), -5)) + P("#d9a640", turn(poly("68,54 54,68 54,54"), -5, origin=(40, 40))) + text(39, 36, "admin", 15, INK, -5) + text(38, 53, "1234", 15, INK, -5)


def moustache():
    """A forged identity. Three people have already let it in."""
    return P(VEST, shape("40,36! 30,26 14,30 2,48! 16,46 32,54 40,44!"), shape("40,36! 50,26 66,30 78,48! 64,46 48,54 40,44!")) + P("#8fd6c9", turn(box(34, 24, 46, 33), -8)) + P(VEST, dot(20, 16, 11).difference(dot(20, 16, 7.5)), dot(58, 16, 11).difference(dot(58, 16, 7.5)), box(30, 14, 48, 17.5))


def worm():
    """It opened one attachment. Now it lives in all the jars."""
    return P("#bfe0dd", shape("16,20! 64,20! 68,32 68,74! 12,74! 12,32")) + P("#c25b7c", tube("18,66 32,70 40,60 32,48 44,36 56,42 54,54", [9, 11, 11, 11, 11, 11, 9], 50, caps=True)) + P("#99425f", *[dot(x, y, 2) for x, y in ((32, 69), (39, 60), (34, 49), (42, 38))]) + eye(55, 52, "open", (1, 1), 5) + P("#8a8fa3", poly("13,8 67,8 67,22 13,22")) + P("#6d7288", *[box(x, 8, x + 3, 22) for x in (20, 32, 44, 56)])


def sandbox():
    """Strange programs may play here. They may not leave."""
    return P("#e9c98f", shape("12,46! 30,26 46,36 70,46!")) + P(TONGUE, turn(shape("44,10! 64,10! 60,32! 48,32!"), 18)) + P("#c94c42", turn(poly("42,7 66,7 66,13 42,13"), 18, origin=(54, 21))) + P("#c4824f", poly("4,44 76,44 72,72 8,72")) + P("#a5643a", poly("4,44 76,44 75,51 5,51"), poly("54,51 75,51 72,72 54,72"))


def honeypot():
    """Left out on purpose. Whoever takes some gets written down."""
    return P(GOLD, shape("18,24! 62,24! 72,46 62,72! 18,72! 8,46")) + P(GOLD_DARK, shape("48,24! 62,24! 72,46 62,72! 46,72! 58,48")) + P("#a5643a", box(14, 14, 66, 25)) + P("#f9d27a", shape("20,25! 60,25! 58,38 50,34 46,50 38,46 34,34 26,42!")) + P(CREAM, turn(box(24, 50, 56, 65), -3)) + text(40, 62, "root", 13, INK, -3)


def seeds():
    """Random seed 42. Same packet, same flowers, every time."""
    return P("#5f8a4a", turn(poly("18,8 62,8 62,76 18,76"), 4)) + P("#466a35", turn(box(18, 8, 62, 17), 4, origin=(40, 42))) + P(CREAM, dot(40, 40, 15)) + P(TONGUE, *[move(dot(0, -7, 4.4, 6), 40, 37, 1, a) for a in range(0, 360, 72)]) + P(GOLD, dot(40, 37, 4)) + text(38, 70, "42", 16, WHITE, 4)


def weight():
    """One of 7,000,000,000. Nobody knows what it does, but don't remove it."""
    return P("#43354f", tube("26,34 26,12 54,12 54,34", [8, 8, 8, 8], 40)) + P("#5b4a6e", shape("20,34! 60,34! 74,58 68,74! 12,74! 6,58")) + P("#43354f", shape("48,34! 60,34! 74,58 68,74! 48,74! 60,58")) + text(37, 63, "0.7", 20, CREAM)


def marble():
    """It rolled downhill until it stopped. There is a deeper bowl right next to this one."""
    return P("#7d62b5", shape("2,26! 10,48 24,58 36,46 42,40 48,50 58,70 70,54 78,26! 78,78! 2,78!")) + P("#5f4894", shape("58,70! 70,54 78,26! 78,78! 50,78!")) + P("#8fd6c9", dot(23, 46, 11)) + P(WHITE, dot(19, 42, 3))


def cat():
    """The training data. 96 percent cat, 4 percent croissant."""
    return P("#8a5f3c", turn(box(8, 10, 72, 72), 3)) + P("#8fd6c9", turn(box(14, 16, 66, 66), 3)) + P("#d99a5b", shape("22,66! 24,44! 24,26! 34,34 46,34 57,28! 56,46 58,66!")) + P("#b5763b", poly("37,34 43,34 40,42"), shape("48,35! 57,28! 56,46 58,66! 50,66!")) + eye(33, 46, "open", (1.5, 0), 5) + eye(48, 46, "open", (-1.5, 0), 5) + P(TONGUE, dot(40, 53, 2.6))


def bulb():
    """Dropout: half the time it is off, and it learns better that way."""
    return P(GOLD, shape("40,4 62,16 64,36 52,52 50,58! 30,58! 28,52 16,36 18,16")) + P("#8a8fa3", shape("40,4! 62,16 64,36 52,52 50,58! 40,58!")) + P("#6d7288", box(30, 59, 50, 65), box(31, 67, 49, 72)) + P(WHITE, dot(29, 24, 4, 7)) + P(INK, tube("36,56 33,38 40,42 47,38 44,56", [2.4] * 5, 30))


def cone():
    """From a random forest. A hundred trees voted on where it should fall."""
    body = shape("40,8 58,24 62,46 50,68 40,76! 30,68 18,46 22,24")
    rows = [move(shape("-8,-6! 8,-6! 8,2 0,9 -8,2"), x, y, .95) for y, xs in ((62, (34, 46)), (50, (26, 40, 54)), (38, (24, 40, 56)), (26, (32, 48)), (16, (40,))) for x in xs]
    return P("#8a5f3c", body) + "".join(P("#a87338" if i % 2 else "#c4824f", r.intersection(body.buffer(3))) for i, r in enumerate(rows)) + P("#466a35", tube("40,12 42,4 50,2", [4, 4, 3], 12, caps=True))


def hourglass():
    """O(2ⁿ). You can turn it over as often as you like."""
    return P("#bfe0dd", shape("20,14! 60,14! 58,30 44,40! 58,50 60,66! 20,66! 22,50 36,40! 22,30")) + P(GOLD, shape("26,26! 54,26! 50,32 41,39! 39,39! 30,32"), box(39, 38, 41, 60), shape("22,66! 28,58 40,54 52,58 58,66!")) + P("#a5643a", box(14, 6, 66, 15), box(14, 65, 66, 74)) + P("#8a4f2c", box(48, 6, 66, 15), box(48, 65, 66, 74))


def plates():
    """A stack. The one you want is at the bottom."""
    out = ""
    for i, (x, tone) in enumerate(((40, "#3f6f8f"), (38, CREAM), (42, TONGUE), (39, CREAM), (41, "#2f8f83"))):
        y = 68 - i * 12
        out += P(tone, shape(f"{x - 32},{y - 6}! {x + 32},{y - 6}! {x + 18},{y + 5}! {x - 18},{y + 5}!")) + P(INK, shape(f"{x + 12},{y - 6}! {x + 32},{y - 6}! {x + 18},{y + 5}! {x + 8},{y + 5}!"), extra=' opacity=".16"')
    return out


def ticket():
    """A queue. Number 1 was served in 1970."""
    t = turn(box(12, 14, 68, 68).difference(join(dot(12, 48, 6), dot(68, 48, 6))), -7)
    return P(TONGUE, t) + P("#c94c42", *[turn(box(x, 47, x + 5, 49), -7, origin=(40, 41)) for x in range(21, 60, 9)]) + text(39, 40, "97", 26, WHITE, -7) + text(42, 61, "FIFO", 11, WHITE, -7)


def doll():
    """Recursion. The smallest one is the base case, and somebody has lost it."""
    a = shape("26,76! 16,58 24,38 22,20 40,6 58,20 56,38 64,58 54,76!")
    return P("#d2452f", a) + P("#a83222", a.intersection(poly("50,0 80,0 80,80 46,80 58,56"))) + P(CREAM, dot(40, 25, 12)) + P("#5a3447", shape("28,24! 30,12 50,12 52,24! 40,16")) + P(INK, dot(36, 26, 1.8), dot(45, 26, 1.8), tube("37,31 40.5,32.5 44,31", [1.6, 2, 1.6], 8)) + P(GOLD, shape("40,46! 54,56 40,72! 26,56")) + P("#d2452f", dot(40, 58, 5))


def tree_():
    """A binary tree, the way programmers draw them: root at the top."""
    return P("#8a5f3c", tube("40,2 40,20 40,30", [9, 8, 7], 12), *[tube(p, [6, 5, 3], 16) for p in ("40,26 28,38 20,48", "40,26 52,38 60,48", "20,46 14,56 10,64", "20,46 27,56 30,64", "60,46 53,56 50,64", "60,46 67,56 70,64")]) + P("#5f8a4a", *[dot(x, 67, 9) for x in (10, 50)]) + P("#8fb98a", *[dot(x, 67, 9) for x in (30, 70)]) + P(GOLD, dot(20, 47, 6), dot(60, 47, 6))


def bubble():
    """From a bubble sort. It is still on its way up."""
    return P("#8fd6c9", dot(42, 30, 25)) + P("#bfe0dd", dot(40, 28, 21)) + P(WHITE, dot(31, 19, 4, 6)) + text(42, 37, "9", 24, "#22736a") + P("#8fd6c9", dot(20, 62, 11), dot(48, 70, 7)) + P("#bfe0dd", dot(19, 61, 8.5), dot(47.4, 69.4, 5)) + text(20, 66, "4", 13, "#22736a")


# region: its six things, in the order they can be found
THINGS = {
    "python": {"egg": egg, "comma": comma, "skin": skin, "wheel": wheel, "pickle": pickle, "tusk": tusk},
    "csharp": {"semicolon": semicolon, "parachute": parachute, "boxed": boxed, "sealed": sealed, "fork": fork, "spool": spool},
    "blazor": {"at": at_sign, "puzzle": puzzle, "mirror": mirror, "key": door_key, "coal": coal, "plug": plug},
    "rest-apis": {"signpost": signpost, "stamp": stamp, "cookie": cookie, "teapot": teapot, "token": token, "bell": bell},
    "cybersecurity": {"sticky": sticky, "hook": hook, "moustache": moustache, "worm": worm, "sandbox": sandbox, "honeypot": honeypot},
    "machine-learning": {"cat": cat, "seeds": seeds, "marble": marble, "weight": weight, "bulb": bulb, "cone": cone},
    "algorithms": {"plates": plates, "ticket": ticket, "bubble": bubble, "doll": doll, "tree": tree_, "hourglass": hourglass},
}


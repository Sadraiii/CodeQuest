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


def can():
    """Layer 1. The string is the whole network."""
    return P("#aebbd6", poly("8,30 40,20 48,56 18,66")) + P("#8494b8", poly("32,22 40,20 48,56 40,59")) + P("#d2452f", poly("11,40 42,31 45,46 15,55")) + P(INK, turn(dot(13, 48, 5, 18), -16)) + P("#8a5f3c", tube("44,38 58,44 62,26 78,20", [2.6, 2.6, 2.6, 2.6], 24))


def bottle():
    """UDP. It was sent. That is all anybody can promise."""
    g = lambda *s: [turn(x, 24, origin=(40, 40)) for x in s]
    return P("#8fd6c9", *g(shape("28,76! 24,70 24,38! 33,26 34,12! 46,12! 47,26 56,38! 56,70 52,76!"))) + P(CREAM, *g(box(32, 42, 48, 70))) + P("#e2bf8d", *g(box(44, 42, 48, 70))) + P("#a5643a", *g(box(34, 3, 46, 15))) + P("#3f6f8f", shape("0,70! 14,62 28,70 44,62 60,70 80,62! 80,80! 0,80!"))


def glove():
    """SYN, SYN-ACK, ACK. It shakes hands before it says anything."""
    return P(TONGUE, tube("30,46 27,26 27,12", [12, 12, 11], 12, caps=True), tube("41,44 41,20 42,8", [12, 12, 11], 12, caps=True), tube("52,46 55,26 57,14", [12, 12, 11], 12, caps=True), tube("28,56 16,46 10,36", [14, 13, 11], 12, caps=True), shape("23,36! 58,36! 60,58 54,66! 28,66! 22,56")) + P("#c94c42", shape("50,38! 58,36! 60,58 54,66! 46,66!")) + P(CREAM, poly("24,64 58,64 59,78 23,78")) + P("#e2bf8d", poly("24,69 58,69 58.4,72 23.6,72")) + text(41, 57, "3", 20, WHITE)


def phonebook():
    """DNS. Everybody looks you up in it, and half the pages are yesterday's."""
    return P("#c98b1e", poly("12,16 58,8 66,62 20,72")) + P(WHITE, poly("18,70 64,60 67,68 22,78")) + P(CLAW, poly("20,73 65,63 65.6,64.6 20.6,74.6")) + P(GOLD, poly("10,14 56,6 64,60 18,70")) + P(GOLD_DARK, poly("10,14 17,12.8 25,68.5 18,70")) + text(41, 34, "DNS", 16, INK, -10) + P(INK, *[poly(f"{27 + i},{44 + 6 * i} {53 + i},{39.5 + 6 * i} {53.4 + i},{42 + 6 * i} {27.4 + i},{46.5 + 6 * i}") for i in range(2)], extra=' opacity=".45"')


def candle():
    """TTL. It burns one notch at every router, and then it is dark."""
    return P("#a5643a", shape("12,66! 68,66! 62,78! 18,78!")) + P("#8a4f2c", tube("64,68 76,64 72,54 62,58", [5, 5, 5, 5], 16, caps=True)) + P(CREAM, poly("28,34 52,34 52,68 28,68")) + P("#e2bf8d", poly("46,34 52,34 52,68 46,68")) + P(CREAM, shape("26,36! 30,30 42,32 54,30! 55,44 50,46 49,38!")) + P(TONGUE, *[box(28, y, 38, y + 2.6) for y in (44, 52, 60)]) + P(INK, box(38.8, 25, 41.2, 34)) + P(GOLD, shape("40,4! 50,16 48,26 40,29 32,26 31,16")) + P("#fff3cf", shape("40,14! 45,21 43,26 40,27 37,26 36,21"))


def doorplate():
    """Port 443. The same door as 80, with a lock on it."""
    return P("#22736a", shape("10,20! 40,8 70,20! 72,62! 40,70 8,62!")) + P("#2f8f83", shape("13,22! 40,12 67,22! 68,59! 40,66 12,59!")) + text(40, 47, "443", 27, CREAM) + P(GOLD, dot(40, 20, 2.6), dot(40, 60, 2.6)) + P(GOLD, dot(62, 64, 11)) + P(INK, dot(62, 61.5, 3.4), poly("60.4,62 63.6,62 65,70 59,70"))


def blame():
    """git blame. It points at whoever touched the line last. Often that is you."""
    return P("#8a5f3c", box(36, 40, 44, 80)) + P(CREAM, shape("6,26! 20,18 42,18! 46,46! 18,46 6,42!")) + P("#e2bf8d", tube("10,33 22,33", [2, 2], 6), tube("10,39 22,39", [2, 2], 6)) + P(CREAM, tube("38,25 58,25 76,25", [13, 12, 10], 12, caps=True)) + P("#3f6f8f", poly("0,16 10,16 10,48 0,48")) + P(CREAM, tube("28,20 32,10 40,8", [10, 9, 8], 10, caps=True))


def cherry():
    """A cherry-pick: one commit, from somebody else's tree."""
    return P("#5f8a4a", tube("46,6 30,26 24,46", [4, 3.4, 3.4], 16), tube("46,6 54,28 56,48", [4, 3.4, 3.4], 16), shape("46,8! 60,0 76,8! 64,18 50,14!")) + P("#d2452f", dot(24, 58, 16), dot(57, 60, 15)) + P("#a83222", dot(24, 58, 16).difference(dot(20, 54, 16)), dot(57, 60, 15).difference(dot(53, 56, 15))) + P(WHITE, dot(18, 52, 3, 4.4), dot(51, 54, 3, 4.2))


def sock():
    """git stash. Put away for a minute, in March."""
    s = shape("28,6! 54,6! 54,38 60,50! 74,58 72,74 54,76! 34,68 26,52! 30,30")
    return P("#5a6fc4", s) + P(CREAM, *[s.intersection(box(0, y, 80, y + 6)) for y in (20, 32)]) + P("#43549c", s.intersection(shape("20,48! 38,50 40,66 30,74! 10,70!")), s.intersection(shape("62,48! 84,50! 84,80! 60,80! 58,64"))) + P("#43549c", poly("27,4 55,4 55,13 27,13"))


def shipbottle():
    """A container. It runs on everybody's machine, and nobody knows how it got in."""
    return P("#a5643a", box(66, 34, 78, 46)) + P("#bfe0dd", shape("6,26! 14,20 44,20! 54,32 68,34! 68,46! 54,48 44,60! 14,60 6,54!")) + P("#3f6f8f", shape("7,48! 20,46 34,49 50,46! 50,54 44,60! 14,60 6,54!")) + P("#a83222", poly("14,42 42,42 37,50 19,50")) + P("#5a3447", box(27, 24, 29, 42)) + P(WHITE, shape("31,25! 41,32 41,39! 31,40!"), shape("25,27! 17,34 16,39! 25,40!")) + P("#8a5f3c", poly("14,60 20,60 17,68 10,68"), poly("40,60 46,60 50,68 43,68"))


def cloudjar():
    """The cloud. Somebody else's computer."""
    return P("#bfe0dd", shape("14,20! 66,20! 70,32 70,76! 10,76! 10,32")) + P(WHITE, shape("18,62! 16,50 28,48! 30,36 46,34 50,44! 62,44 64,60!")) + P("#9fb3c9", shape("18,62! 64,60! 62,68 20,68!")) + P(GOLD, poly("40,64 46,64 43,69 47,69 39,76 41,70 37,70")) + P(TONGUE, poly("11,8 69,8 69,21 11,21")) + P("#c94c42", box(11, 16, 69, 21))


def tag():
    """latest. It doesn't say latest what."""
    g = turn(Polygon([(4, 40), (20, 22), (76, 22), (76, 58), (20, 58)]).difference(dot(19, 40, 5)), -14)
    return P("#8a5f3c", tube("20,46 8,58 14,74", [2.4, 2.4, 2.4], 16)) + P(CREAM, g) + P("#e2bf8d", turn(box(20, 52, 76, 58), -14, origin=(40, 40))) + text(49, 43, "latest", 14, "#a83222", -14)


def menhir():
    """A monolith. It has been in one piece for four thousand years."""
    return P("#5f8a4a", shape("4,76! 14,66 24,72 40,68 58,72 68,64 76,76!")) + P("#a7a2b4", shape("20,72! 18,40 28,10 42,4 54,14 62,44 60,72!")) + P("#7f7a90", shape("42,4! 54,14 62,44 60,72! 48,72! 52,44 46,20")) + P("#c9c5d3", dot(30, 34, 3, 4), dot(36, 52, 2.4), dot(28, 56, 2))


def napkin():
    """The whole architecture. The coffee ring is a service now."""
    ring = dot(54, 52, 15).difference(dot(54, 52, 12))
    return P(CREAM, turn(box(8, 10, 70, 70), 6)) + P("#e2bf8d", turn(box(62, 10, 70, 70), 6, origin=(39, 40))) + P("#a5643a", ring) + P("#5a6fc4", turn(box(16, 20, 34, 32), 4), turn(box(44, 20, 60, 31), 8), turn(box(16, 48, 32, 59), 3)) + P(INK, *[LineString(s).buffer(1.1) for s in ([(34, 26), (44, 26)], [(25, 32), (24, 48)], [(32, 54), (40, 53)], [(52, 31), (53, 38)])])


def onion():
    """Layers. The rules are in the middle, and somebody always cries."""
    o = shape("40,2! 46,18 68,30 72,52 58,72 40,76 22,72 8,52 12,30 34,18!")
    k = lambda f: affinity.scale(shape("40,20! 60,32 64,52 54,68 40,72 26,68 16,52 20,32"), f, f, origin=(40, 50))
    return P("#a8436b", o) + P("#f1dfe8", k(.98)) + P("#d98aa5", k(.8)) + P("#f1dfe8", k(.66)) + P("#d98aa5", k(.46)) + P(GOLD, k(.3)) + P("#8a5f3c", tube("32,75 30,79", [2, 1.4], 4), tube("40,76 40,80", [2, 1.4], 4), tube("48,75 50,79", [2, 1.4], 4))


def fuse():
    """A circuit breaker. It gives up quickly, so the rest doesn't have to."""
    g = lambda s, n=-28: turn(s, n, origin=(40, 40))
    return P("#bfe0dd", g(box(20, 28, 60, 52))) + P("#8fb9c0", g(box(20, 46, 60, 52))) + P("#8494b8", g(box(4, 26, 22, 54)), g(box(58, 26, 76, 54))) + P("#aebbd6", g(box(4, 26, 22, 44)), g(box(58, 26, 76, 44))) + P("#5a3447", g(tube("22,40 30,36 35,42", [2.6, 2.6, 2], 12)), g(tube("58,40 50,43 45,37", [2.6, 2.6, 2], 12))) + P(GOLD, g(star(40, 39, 5)))


def adapter():
    """Fits every socket, so nobody in the house has to know what country this is."""
    return P("#aebbd6", box(4, 28, 20, 33), box(4, 46, 20, 51)) + P(VEST, shape("18,20! 52,14! 70,24 72,56 52,66! 18,60!")) + P("#5a4a6e", shape("18,20! 52,14! 52,66! 18,60!")) + P(CREAM, dot(35, 40, 13, 15)) + P(INK, dot(31, 35, 2.6), dot(39, 35, 2.6), box(33, 44, 37, 50)) + P(GOLD, dot(62, 40, 3.4))


def wedge():
    """It is temporary. It says so on the side, and a year, and the year is a long time ago."""
    return P("#7f7a90", poly("30,2 78,2 78,26 30,20")) + P("#a7a2b4", poly("30,2 78,2 78,10 30,10")) + P("#c4824f", poly("2,70 78,28 78,70")) + P("#8a4f2c", poly("2,70 78,70 78,78 2,78")) + P("#a5643a", poly("14,66 78,31 78,35 22,66")) + text(56, 64, "TEMP", 15, CREAM, -6)


def number():
    """A primary key. There is only one number 7, and it is on your coat."""
    g = dot(40, 44, 30).difference(dot(40, 22, 5.5))
    return P("#8a5f3c", tube("40,20 30,8 42,3 52,10", [3, 3, 3], 18, caps=True)) + P(GOLD_DARK, move(g, 2, 3)) + P(GOLD, g) + P(GOLD_DARK, dot(40, 44, 25).difference(dot(40, 44, 23)).difference(dot(40, 22, 9))) + text(40, 60, "7", 34, INK)


def colander():
    """WHERE. What doesn't fit the holes stays up here."""
    bowl = shape("8,30! 72,30! 68,54 52,66 28,66 12,54!")
    holes = join(*[dot(x, y, 2.5) for y, xs in ((40, (20, 30, 40, 50, 60)), (48, (25, 35, 45, 55)), (56, (31, 40, 49))) for x in xs])
    return P("#8494b8", tube("8,32 0,30 2,40 11,42", [3.4, 3.4, 3.4], 14), tube("72,32 80,30 78,40 69,42", [3.4, 3.4, 3.4], 14), box(28, 64, 52, 69)) + P("#aebbd6", bowl) + P("#8494b8", box(6, 27, 74, 33)) + P(INK, holes) + P("#8fd6e0", *[tube(f"{x},68 {x},{y}", [2.6, 3.6], 6, caps=True) for x, y in ((32, 74), (40, 77), (48, 73))]) + P(TONGUE, dot(26, 20, 8)) + P("#6f9a3a", dot(42, 17, 9)) + P(GOLD, dot(57, 21, 7))


def frame_():
    """NULL. It isn't a picture of nothing. Nobody has hung one up."""
    return P("#8a5f3c", tube("26,16 40,3 54,16", [2, 2, 2], 12)) + P("#a5643a", box(8, 14, 72, 74)) + P("#c4824f", poly("8,14 72,14 64,22 16,22"), poly("8,14 16,22 16,66 8,74")) + P(CREAM, box(17, 23, 63, 65)) + P("#e2bf8d", box(17, 23, 63, 26), box(17, 23, 20, 65)) + P("#b98f5d", *[turn(box(x, 42, x + 7, 45), n) for x, n in ((25, 0), (37, 0), (49, 0))])


def zipper():
    """A join. It only works if every tooth on one side finds its own on the other."""
    teeth = [box(33, y, 41, y + 3.4) for y in range(38, 72, 8)] + [box(39, y, 47, y + 3.4) for y in range(42, 72, 8)]
    return P("#5a6fc4", shape("4,4! 20,4! 30,22 38,36! 38,78! 14,78! 14,40")) + P("#43549c", shape("76,4! 60,4! 50,22 42,36! 42,78! 66,78! 66,40")) + P("#d8d2e0", *teeth, *[turn(box(x, y, x + 8, y + 3.4), n) for x, y, n in ((20, 8, 62), (24, 17, 60), (29, 26, 58), (52, 8, -62), (48, 17, -60), (43, 26, -58))]) + P(GOLD, shape("32,30! 48,30! 50,42 40,46 30,42!")) + P(GOLD_DARK, tube("40,42 40,60", [5, 7], 8, caps=True)) + P("#43549c", dot(40, 58, 1.8))


def drawer():
    """An index. It is slower to put things in, and you find them again."""
    cards = P(CREAM, *[poly(f"{18 + k * 2},{22 + k * 6} {58 + k * 2},{22 + k * 6} {58 + k * 2},52 {18 + k * 2},52") for k in range(3)])
    tabs = P(TONGUE, box(22, 17, 34, 23)) + P("#2f8f83", box(38, 23, 50, 29)) + P(GOLD, box(52, 29, 62, 35))
    return P("#6f4a2d", poly("10,28 66,28 74,44 74,50 6,50 6,44")) + tabs + cards + P("#b98f5d", box(26, 39, 54, 41), box(26, 44, 48, 46)) + P("#a5643a", box(4, 48, 76, 76)) + P("#c4824f", box(4, 48, 76, 53)) + P(CREAM, box(26, 56, 54, 65)) + text(40, 64, "A-F", 9, INK) + P(GOLD, dot(40, 70, 3.4))


def eraser():
    """DELETE without WHERE. It didn't ask which line."""
    g = lambda s: turn(s, -32, origin=(44, 34))
    return P("#dcc194", box(4, 66, 76, 78)) + P("#b98f5d", box(8, 70, 20, 73), box(66, 70, 73, 73)) + P("#5a6fc4", g(box(40, 20, 78, 48))) + P("#43549c", g(box(40, 40, 78, 48))) + P("#f2a6c0", g(shape("42,20! 20,20 14,28 14,42 22,48 42,48!"))) + P("#d98aa5", g(shape("42,40! 42,48! 22,48 15,42 20,40!"))) + P(CREAM, g(box(48, 20, 53, 48))) + P("#d98aa5", *[turn(box(x, y, x + 6, y + 3), n) for x, y, n in ((44, 63, 20), (54, 58, -30), (12, 60, 40), (60, 64, 10))])


def banana():
    """"b" + "a" + +"a" + "a". JavaScript spells it baNaNa."""
    return P(GOLD, shape("62,6! 72,10! 72,24 68,48 48,68 18,74 6,68! 8,62! 30,56 48,40 56,20")) + P(GOLD_DARK, shape("72,24! 68,48 48,68 18,74 6,68! 28,66 52,54 64,36!")) + P("#6f4a2d", poly("60,4 73,7 71,13 60,10"), poly("5,62 11,62 9,70 4,69")) + text(50, 54, "NaN", 12, INK, -42)


def arrow():
    """=>. A function that couldn't be bothered with a name."""
    g = lambda s: turn(s, -24, origin=(40, 40))
    return P("#8a5f3c", g(box(2, 32, 56, 37)), g(box(2, 45, 56, 50))) + P("#6f4a2d", g(box(2, 35.4, 56, 37)), g(box(2, 48.4, 56, 50))) + P(TONGUE, g(poly("52,20 80,41 52,62 57,41"))) + P("#c94c42", g(poly("57,41 80,41 52,62"))) + P("#2f8f83", g(poly("-4,24 8,24 14,34 2,34")), g(poly("-4,58 8,58 14,48 2,48")))


def backpack():
    """A closure. It went home with everything that was in the room when it was made."""
    return P("#22736a", tube("30,14 32,3 48,3 50,14", [5, 5, 5], 20), shape("8,40! 12,34 20,36! 20,68! 10,66")) + P("#22736a", shape("72,40! 68,34 60,36! 60,68! 70,66")) + P("#2f8f83", shape("16,76! 14,34 22,14 40,10 58,14 66,34 64,76!")) + P("#22736a", shape("16,40! 15,28 22,14 40,10 58,14 65,28 64,40! 40,46")) + P("#e2bf8d", turn(box(50, -2, 57, 20), 18)) + P(GOLD, box(36, 38, 44, 50)) + P("#1b5d56", box(24, 52, 56, 72)) + P("#2f8f83", box(24, 52, 56, 57)) + text(40, 69, "x=1", 11, CREAM)


def pager():
    """A promise. It will buzz. It doesn't say with what."""
    ring = lambda r, a0: LineString([(40 + r * math.cos(math.radians(a)), 42 + r * math.sin(math.radians(a))) for a in range(a0, a0 + 44, 4)]).buffer(1.9)
    return P(VEST, turn(shape("16,24! 64,24! 68,30 68,56 64,62! 16,62! 12,56 12,30"), -8)) + P("#8fd6c9", turn(box(20, 30, 60, 46), -8, origin=(40, 43))) + text(40, 42, "...", 18, INK, -8) + P(TONGUE, turn(dot(25, 54, 3.6), -8, origin=(40, 43))) + P(GOLD, turn(dot(55, 54, 3.6), -8, origin=(40, 43)), turn(box(36, 51, 46, 57), -8, origin=(40, 43))) + P(GOLD, ring(36, -50), ring(36, 142))


def knife():
    """Spread. Three dots, and it is all over the place."""
    bread = shape("12,44! 8,34 18,26 34,26 46,32 50,44! 50,76! 12,76!")
    return P("#a5643a", bread) + P(CREAM, affinity.scale(bread, .84, .86)) + P(GOLD, shape("16,46! 22,36 38,36 44,46! 46,58 38,62 34,72 28,62 18,62")) + P("#aebbd6", turn(shape("38,20! 74,18 82,24 76,30! 38,30!"), -38, origin=(50, 26))) + P(TONGUE, turn(box(8, 20, 40, 30), -38, origin=(50, 26))) + P(INK, dot(24, 50, 2), dot(31, 50, 2), dot(38, 50, 2))


def jar():
    """any. TypeScript stopped asking what is in it."""
    return P("#bfe0dd", shape("16,22! 64,22! 70,32 70,76! 10,76! 10,32")) + P("#8d8798", shape("14,72! 14,46 24,40 34,48 46,38 58,44 66,50 66,72!")) + P("#6c667a", shape("36,72! 40,54 54,50 66,56! 66,72!")) + eye(26, 56, "open", (2, -1), 5) + P("#a83222", box(12, 8, 68, 22)) + P("#d2452f", box(12, 8, 68, 15)) + P(CREAM, turn(box(20, 58, 62, 73), -4)) + text(41, 70, "any", 15, INK, -4)


def bubblewrap():
    """Padding. Inside the border, so it counts when you are being measured."""
    return P("#8fd6e0", turn(box(8, 10, 72, 72), -5)) + P("#64b3c4", turn(poly("72,54 72,72 52,72"), -5, origin=(40, 41))) + P("#dff3f4", *[turn(dot(18 + 15 * i + (7 if j % 2 else 0), 20 + 14 * j, 6), -5, origin=(40, 41)) for j in range(4) for i in range(4) if not (j % 2 and i == 3)]) + P(WHITE, *[turn(dot(16 + 15 * i + (7 if j % 2 else 0), 18 + 14 * j, 1.7), -5, origin=(40, 41)) for j in range(4) for i in range(4) if not (j % 2 and i == 3)]) + P("#dff3f4", turn(poly("72,54 52,72 54,56"), -5, origin=(40, 41)))


def postcard():
    """alt. The picture is gone, but somebody wrote on the back what it was."""
    o = (40, 40); g = lambda s: turn(s, -7, origin=o)
    return P(CREAM, g(box(3, 16, 77, 66))) + P("#e2bf8d", g(box(3, 62, 77, 66)), g(box(41, 22, 43, 58))) + P("#b98f5d", *[g(box(9, y, x, y + 2.6)) for y, x in ((26, 36), (33, 33), (40, 37), (47, 24))], *[g(box(48, y, 71, y + 2.2)) for y in (46, 53)]) + P(TONGUE, g(box(57, 21, 71, 38))) + P("#f6d9b0", g(poly("59,35 64,27 67,31 69,29 69,36 59,36"))) + P("#5a3447", *[g(LineString([(44, 24 + k * 4), (56, 22 + k * 4)]).buffer(.7)) for k in range(3)])


def hexnut():
    """#b98f5d. Ask it what colour it is, and that is what it says."""
    hexa = Polygon([(40 + 34 * math.cos(math.radians(a)), 38 + 34 * math.sin(math.radians(a))) for a in range(0, 360, 60)])
    return P("#8a6a42", join(move(hexa, 0, 8), box(6, 38, 74, 46)).difference(dot(40, 38, 15))) + P("#b98f5d", hexa.difference(dot(40, 38, 15))) + P("#d9b384", poly("23,8.6 57,8.6 50,24 30,24")) + P("#6f5433", dot(40, 38, 15).difference(dot(40, 42, 14))) + text(40, 66, "#", 16, INK)


def rubberband():
    """flex. It grows when there is room, and shrinks when there isn't."""
    ring = shape("6,40 14,22 34,16 48,24 66,16 76,34 70,54 52,60 36,54 18,62")
    return P("#a83222", move(ring.difference(ring.buffer(-6)), 1, 4)) + P(TONGUE, ring.difference(ring.buffer(-6))) + P("#f7a49d", tube("14,30 22,22 32,20", [1.4, 2.4, 1.4], 10)) + P(GOLD, poly("32,34 20,40 32,46"), box(30, 38.4, 50, 41.6), poly("48,34 60,40 48,46"))


def tapemeasure():
    """A breakpoint. At 600 pixels it suddenly changes its mind."""
    return P(GOLD, poly("36,58 78,58 78,70 36,70")) + P("#a83222", box(74, 55, 78, 75)) + P(INK, *[box(x, 58, x + 1.6, 58 + (7 if k % 2 else 4.5)) for k, x in enumerate(range(50, 74, 5))]) + P("#2f8f83", shape("4,70! 4,36 14,16 34,10 52,20 58,40 58,70!")) + P("#22736a", box(4, 62, 58, 70)) + P(CREAM, dot(31, 38, 17)) + text(31, 43, "600", 14, INK)


def seedtray():
    """grid. Every seed has its own place, and the tall one got two."""
    cells = [(x, y) for y in (30, 48) for x in (8, 30, 52)]
    return P("#6f4a2d", poly("2,24 78,24 74,74 6,74")) + P("#3f2a1c", *[box(x, y, x + 20, y + 15) for x, y in cells[:2] + cells[3:5]], box(52, 30, 72, 63)) + P("#8a5f3c", box(2, 22, 78, 28)) + P("#5f8a4a", *[tube(f"{x},{y} {x},{y - 9}", [2.4, 2.4], 6) for x, y in ((18, 44), (40, 44), (18, 62), (40, 62))], *[shape(f"{x},{y - 7}! {x - 9},{y - 14} {x - 3},{y - 15}! {x},{y - 8}! {x + 3},{y - 15}! {x + 9},{y - 14}") for x, y in ((18, 44), (40, 44), (18, 62), (40, 62))], tube("62,60 61,30 63,12", [3.4, 3, 2.6], 16), shape("62,40! 50,32 48,24! 60,28"), shape("62,34! 74,28 76,18! 64,22")) + P(TONGUE, *[dot(63 + 6 * math.cos(k * 1.257), 9 + 6 * math.sin(k * 1.257), 4.4) for k in range(5)]) + P(GOLD, dot(63, 9, 3.6))


def paperboat():
    """Props. They only sail one way, and that is down."""
    return P(TONGUE, poly("40,8 58,42 22,42")) + P("#c94c42", poly("40,8 58,42 40,42")) + P(CREAM, poly("4,36 24,44 56,44 76,36 62,64 18,64")) + P("#e2bf8d", poly("4,36 24,44 40,44 40,64 18,64")) + P("#5fb3c9", shape("0,66! 12,58 24,64 38,58 52,64 66,58 80,64! 80,78! 0,78!")) + P("#8fd6e0", tube("6,70 18,67 30,71", [1.4, 2.6, 1.4], 10), tube("44,72 56,69 70,72", [1.4, 2.6, 1.4], 10))


def thermos():
    """useMemo. Still warm from last time, so nobody put the kettle on."""
    return P("#a83222", shape("24,24! 56,24! 58,30 58,76! 22,76! 22,30")) + P("#d2452f", shape("24,24! 46,24! 46,76! 22,76! 22,30")) + P("#aebbd6", box(24, 14, 56, 25)) + P("#8494b8", box(46, 14, 56, 25), box(22, 70, 58, 76)) + P("#d8d2e0", box(28, 3, 52, 15)) + P("#b9b2c4", box(44, 3, 52, 15), tube("52,5 62,6 52,12", [3, 3, 3], 10)) + P(CREAM, turn(box(26, 38, 54, 56), -4)) + text(40, 52, "42", 16, INK, -4)


def ducks():
    """StrictMode. In development, everything is said twice. Everything is said twice."""
    duck = lambda x, y, k, t, t2: P(t, move(shape("4,26! 18,30 26,24 22,12 30,2 42,4 46,14 42,24 54,32 52,46 36,52 16,48 6,38"), x, y, k)) + P(t2, move(shape("14,34! 26,30 36,36! 30,44 18,42"), x, y, k)) + P("#e08b3a", move(shape("44,10! 56,13 54,18 44,19!"), x, y, k)) + P(INK, move(dot(37, 11, 2.4), x, y, k))
    return duck(-2, 0, .86, "#e0b04f", "#c08f32") + duck(18, 20, 1.08, "#ffd166", GOLD)


def periscope():
    """Context. You see the roof from the cellar, and nobody on the floors between had to pass it on."""
    return P("#22736a", box(30, 18, 46, 66)) + P("#2f8f83", box(30, 18, 40, 66)) + P("#2f8f83", shape("30,26! 30,10 38,4 50,4! 62,4! 62,20! 46,20! 46,26!")) + P(INK, shape("60,3! 67,3! 67,21! 60,21!")) + P("#8fd6e0", box(62, 6, 67, 18)) + P("#2f8f83", shape("46,58! 46,76! 24,76! 14,76! 14,60! 30,60! 30,54!")) + P(INK, box(9, 59, 15, 77)) + P(GOLD, tube("40,44 58,44", [5, 5], 6, caps=True), tube("36,44 20,44", [5, 5], 6, caps=True), box(28, 32, 48, 36))


def stopper():
    """Cleanup. Pull it on your way out, or the water keeps running."""
    return P("#b9b2c4", *[dot(x, y, 3.4).difference(dot(x, y, 1.5)) for x, y in ((40, 34), (42, 28), (46, 23), (52, 19), (58, 15), (62, 9), (64, 3))]) + P("#8494b8", dot(40, 40, 5.4).difference(dot(40, 40, 2.6))) + P(VEST, shape("14,50! 20,42 60,42 66,50! 66,56! 14,56!")) + P("#5a4a6e", shape("18,56! 62,56! 56,74! 24,74!")) + P("#3f3358", shape("44,56! 62,56! 56,74! 42,74!"))


def bag():
    """<>. It keeps things together, and afterwards nobody knows it was there."""
    return P(TONGUE, dot(30, 48, 12)) + P(GOLD, star(52, 42, 13)) + P("#5a6fc4", turn(box(32, 54, 54, 70), 12)) + P("#dff3f4", shape("14,22! 66,22! 70,50 66,76! 14,76! 10,50"), extra=' opacity=".45"') + P("#bfe0dd", shape("14,22! 30,18 50,18 66,22! 58,14 62,4! 48,9 40,4 32,9 18,4! 22,14"), tube("18,30 15,50 18,70", [2, 3, 2], 14)) + P(GOLD_DARK, tube("20,17 40,21 60,17", [4, 4, 4], 14, caps=True)) + P(CREAM, turn(box(44, 19, 70, 33), 8)) + text(57, 31, "<>", 13, INK, 8)


# region: its six things, in the order they can be found
THINGS = {
    "python": {"egg": egg, "comma": comma, "skin": skin, "wheel": wheel, "pickle": pickle, "tusk": tusk},
    "csharp": {"semicolon": semicolon, "parachute": parachute, "boxed": boxed, "sealed": sealed, "fork": fork, "spool": spool},
    "blazor": {"at": at_sign, "puzzle": puzzle, "mirror": mirror, "key": door_key, "coal": coal, "plug": plug},
    "rest-apis": {"signpost": signpost, "stamp": stamp, "cookie": cookie, "teapot": teapot, "token": token, "bell": bell},
    "cybersecurity": {"sticky": sticky, "hook": hook, "moustache": moustache, "worm": worm, "sandbox": sandbox, "honeypot": honeypot},
    "machine-learning": {"cat": cat, "seeds": seeds, "marble": marble, "weight": weight, "bulb": bulb, "cone": cone},
    "algorithms": {"plates": plates, "ticket": ticket, "bubble": bubble, "doll": doll, "tree": tree_, "hourglass": hourglass},
    "networking": {"can": can, "bottle": bottle, "glove": glove, "candle": candle, "phonebook": phonebook, "doorplate": doorplate},
    "git-docker-cloud": {"cherry": cherry, "blame": blame, "sock": sock, "shipbottle": shipbottle, "cloudjar": cloudjar, "tag": tag},
    "architecture": {"menhir": menhir, "napkin": napkin, "onion": onion, "fuse": fuse, "adapter": adapter, "wedge": wedge},
    "sql": {"number": number, "colander": colander, "frame": frame_, "zipper": zipper, "drawer": drawer, "eraser": eraser},
    "javascript": {"banana": banana, "arrow": arrow, "backpack": backpack, "pager": pager, "knife": knife, "jar": jar},
    "html-css": {"bubblewrap": bubblewrap, "postcard": postcard, "hexnut": hexnut, "rubberband": rubberband, "tapemeasure": tapemeasure, "seedtray": seedtray},
    "react": {"paperboat": paperboat, "thermos": thermos, "ducks": ducks, "periscope": periscope, "stopper": stopper, "bag": bag},
}


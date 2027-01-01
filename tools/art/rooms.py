"""The secret room, and the wall in front of it. SecretRoom.razor writes the labels and the code, which differ per region."""
from shapes import *


def secret_room():
    """The room behind the comment. Somebody meant to come back for it."""
    W, H, cx = 1200, 520, 760
    dug, lit, soil, wood, wood2 = "var(--dug)", "var(--lit)", "var(--soil)", "#c4824f", "#8a5f3c"
    out = P(soil, box(0, 0, W, H)) + P("var(--soil2)", *[move(shape("-14,7! -10,-6 5,-10 15,7!"), x, y, k) for x, y, k in ((60, 90, 2.2), (210, 200, 1.4), (470, 60, 1.6), (W - 60, 90, 2), (W - 30, 330, 1.5), (120, 470, 1.8))] )
    out += P(lit, box(0, 330, cx, 440))  # the passage you dug
    room = shape(f"{cx - 252},440! {cx - 252},270 {cx - 170},100 {cx},60 {cx + 170},100 {cx + 252},270 {cx + 252},440!")
    out += P(lit, room)
    # a lantern somebody left burning
    out += P(wood2, box(cx - 2, 58, cx + 2, 104)) + P("#fff3cf", dot(cx, 138, 60)) + P(GOLD_DARK, poly(f"{cx - 20},104 {cx + 20},104 {cx + 15},114 {cx - 15},114"), poly(f"{cx - 18},158 {cx + 18},158 {cx + 18},165 {cx - 18},165")) + P(GOLD, shape(f"{cx - 15},114! {cx + 15},114! {cx + 20},136 {cx + 15},158! {cx - 15},158! {cx - 20},136")) + P(WHITE, dot(cx, 139, 8, 11))
    # shelves with jars that are labelled by the app, with names nobody should have used
    for x0, y in ((cx - 212, 226), (cx + 104, 226)):
        out += P(wood2, box(x0 - 10, y, x0 + 118, y + 9))
        for i in range(2):
            x = x0 + 24 + i * 60
            out += P("#fffdf7", shape(f"{x - 22},{y - 48}! {x + 22},{y - 48}! {x + 25},{y - 38} {x + 25},{y}! {x - 25},{y}! {x - 25},{y - 38}")) + P(("#ee6a5f", "#2f8f83", "#5a6fc4", "#7d62b5")[i + (2 if x0 > cx else 0)], box(x - 23, y - 57, x + 23, y - 46))
    # the machine with the task on it: old, but it still blinks
    x = cx + 6
    out += P(wood2, poly(f"{x - 96},366 {x + 176},366 {x + 176},380 {x - 96},380"), box(x - 84, 380, x - 70, 440), box(x + 150, 380, x + 164, 440))
    out += P("#5a4a86", poly(f"{x - 14},262 {x + 122},256 {x + 128},366 {x - 18},366")) + P("#43356a", poly(f"{x + 104},257 {x + 122},256 {x + 128},366 {x + 108},366")) + P(INK, poly(f"{x},276 {x + 92},272 {x + 94},342 {x - 1},344"))
    out += P(GOLD, turn(box(x + 48, 311, x + 58, 326), -2)) + P(TONGUE, dot(x + 114, 350, 4))
    out += P(CREAM, turn(box(x - 82, 340, x - 34, 366), -3)) + P(INK, *[turn(box(x - 76, 346 + 6 * i, x - 44 - 6 * i, 348 + 6 * i), -3, origin=(x - 58, 353)) for i in range(3)])
    # the planks, off the wall, with the comment still on them
    out += P(wood, turn(box(cx - 330, 346, cx - 186, 370), 62)) + P(wood2, turn(box(cx - 330, 372, cx - 206, 394), 78))
    out += P(wood, turn(box(cx - 520, 398, cx - 330, 434), -2)) + text(cx - 425, 425, "# TODO", 25, INK, -2)
    return out + P("var(--grass)", box(0, 440, W, 447)) + P(soil, box(0, 446, W, H))


def wall():
    """The same place before you find it: planks, a comment, and light that comes from behind."""
    wood, wood2 = "#c4824f", "#8a5f3c"
    out = P(GOLD, shape("14,96! 14,46 34,14 60,8 88,14 108,46 108,96!"))
    for y, a in ((18, -3), (42, 2), (66, -2)):
        out += P(wood, turn(box(4, y, 118, y + 19), a)) + P(wood2, turn(box(4, y + 14, 118, y + 19), a, origin=(61, y + 9.5))) + P(INK, dot(13, y + 9, 1.8), dot(109, y + 9, 1.8))
    return out + text(60, 56, "# TODO", 19, INK, 2)


ROOMS = {"secret-room": ("0 0 1200 520", secret_room), "secret-wall": ("0 0 122 98", wall)}

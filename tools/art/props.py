"""Rewards, signs and the logo."""
from shapes import *

G = "0 0 24 24"


def star(x, y, r, inner=.45, points=5):
    return Polygon([(x + math.cos(i * math.pi / points - 1.571) * (r if i % 2 == 0 else r * inner), y + math.sin(i * math.pi / points - 1.571) * (r if i % 2 == 0 else r * inner)) for i in range(points * 2)])


def logo():
    """Lint's head, small enough for a tab."""
    head = join(tube("14,22 26,18 38,26 45,34", [24, 25, 13, 8], 40), dot(14, 22, 12), dot(25, 18.5, 12))
    neck = shape("3,20! 26,28 30,46! 4,46!")
    tip = head.intersection(turn(box(38.5, 10, 60, 50), 42, origin=(40, 29)))
    return (P(GOLD_DARK, dot(20, 7, 5.5)) + P(GOLD, neck, head) + P(VEST, poly("3,37 29,37 30,46 4,46")) + P(VEST, tip, dot(44.5, 33.5, 4)) +
            P(GOLD, dot(11, 9, 6.6)) + P(INK, dot(11.4, 9.4, 3.6)) + eye(26, 18, "open", (1.4, .6), 5.4))


PROPS = {
    "logo": ("0 0 48 48", logo),
    "prop-chest": ("0 0 64 56", lambda: shade(32, 52, 28, 4) + P("#a5643a", poly("5,26 59,24 57,52 7,52")) + P("#c4824f", shape("4,26! 8,8 20,5 46,4 58,10 60,24!")) +
                   P(GOLD, poly("12,5 19,5 19,52 12,52"), poly("45,4 52,6 51,52 44,52")) + P(INK, poly("4,24 60,22 60,26 4,28")) + P(GOLD, shape("25,20! 39,19! 39,34 32,38 25,34")) + P(INK, dot(32, 27, 2.6), poly("31,28 33,28 34,33 30,33"))),
    "prop-coin": (G, lambda: P(GOLD_DARK, dot(12.6, 12.6, 10.8)) + P(GOLD, dot(11.4, 11.6, 10.2)) + P("#7a4a12", tube("13.5,6 10,6.5 10,10 7.5,11.6 10,13.2 10,16.8 13.5,17.3", [2.2] * 7, 40))),
    "prop-gem": (G, lambda: P("#2f8f83", poly("2,9 7,3 17,2 22,9 12,22")) + P("#8fd6c9", poly("7,3 17,2 15,9 9,9")) + P("#22736a", poly("15,9 22,9 12,22"))),
    "prop-flame": (G, lambda: P("#ee6a5f", shape("13,1! 15,7 21,12 19,20 12,23 4,20 4,12! 7,14 9,8")) + P(GOLD, shape("13,11! 16,16 14,21 10,21 8,17! 11,16"))),
    "prop-star": (G, lambda: P(GOLD_DARK, star(12.6, 13.2, 11.2, .5)) + P(GOLD, star(11.6, 12, 11, .5))),
    "prop-flag": (G, lambda: P("#8a5f3c", poly("4,1 7,1 7,23 4,23")) + P("#ee6a5f", poly("7,3 22,5 17,9 21,14 7,14"))),
    "prop-lock": (G, lambda: f'<path d="M7 12V8.5a5 5 0 0 1 10 0V12" fill="none" stroke="#8a8fa3" stroke-width="3"/>' + P(GOLD, poly("3,11 21,10 20,22.5 4,22.5")) + P(INK, dot(12, 15, 2.1), poly("11,15 13,15 13.8,20 10.2,20"))),
    "prop-skull": (G, lambda: P(CREAM, shape("12,2 21,6 21,14 17,17! 17,22! 7,22! 7,17! 3,14 3,6")) + P(INK, dot(8.4, 11, 2.8), dot(16, 11, 2.3), poly("12,14 13.5,17 10.5,17"))),
}

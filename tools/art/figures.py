"""Heroes, bosses and the owl. Every figure uses the same three inks at most, plus paper and the key block."""
from lino import *

HALO = "var(--halo,none)"  # a cleared edge, for figures that stand in front of dark trees
KEY = "var(--key,#1b1613)"
PAPER = "var(--paper,#f7efdd)"
RED = "var(--p1,#d93a22)"
YELLOW = "var(--p2,#f0b32e)"
BLUE = "var(--p3,#2a4fbd)"
GREEN = "var(--p4,#1f7a4d)"
TEAL = "var(--p5,#157684)"
PLUM = "var(--p6,#7a3b78)"
SKIN1 = "var(--p7,#e9b384)"
SKIN2 = "var(--p8,#a4643d)"
SKIN3 = "var(--p9,#c98a5b)"


def mage():
    p = Print("fig-mage", 120, 170)
    hat = shape("34,66! 43,50 53,30 60,14 74,3 93,9! 82,14 79,25 84,44 92,62!")
    brim = shape("12,73! 26,63 46,59 70,56 92,55 111,60! 100,70 76,74 48,77 27,78!")
    face = shape("42,70! 88,66! 89,84 84,96 50,98 43,86!")
    nose = shape("57,75! 66,76 62,86 55,95 45,96 41,90 47,83!")
    beard = shape("43,92! 50,97 58,95 66,90 76,92 88,80! 90,96 85,118 75,140 65,156! 58,142 49,128 42,110!")
    robe = shape("46,92! 34,108 24,134 14,163! 34,160 52,166 74,161 92,166 106,160! 104,134 97,108 88,86!")
    sleeve = shape("88,94! 101,99 109,108 107,119! 96,122 86,117!")
    hand = shape("100,107 109,105 114,112 110,121 101,121 98,114!")
    staff = tube("105,167 108,130 105,92 109,56 107,38 98,31 91,37 95,44", [5, 4.4, 5, 4.4, 4.2, 3])
    star = shape("60,39! 64,44 70,44! 66,49 68,55! 62,52 56,55! 57,48 52,44! 58,43!")
    folds = cuts("41,108>25,156:5:4 34,122>18,158:3.4:2 50,130>38,162:5:3 60,150>54,163:3.4 45,120>42,138:2.4 "
                 "87,120>93,162:4.4:-3 80,140>80,160:3.4 96,116>101,150:3:-2 73,154>73,161:2 70,158>69,161:1.5 30,140>27,150:1.5")
    hatcut = cuts("54,32>41,64:5:4 61,18>54,40:3.4:3 67,10>61,24:2.6 76,6>68,17:3 72,24>70,38:2.2 77,40>82,60:3:-1 72,54>74,61:2.2 50,54>47,63:2.4 81,10>87,9:1.4")
    brimcut = cuts("22,71>46,64:3:1.4 49,64>72,61:2.6:.8 76,60>98,59:2.2 34,76>52,72:1.4 58,72>74,70:1.2")
    hair = cuts("52,100>52,126:2:-3 59,99>58,136:2.4:-2 66,95>64,146:2.6:-1 74,95>71,138:2.2 81,90>79,126:2:2 47,99>46,112:1.4:-1 62,130>62,148:1.6 86,90>85,108:1.4 70,120>68,142:1.3")
    whites = join(shape("50,78! 57,77 60,80! 55,83 51,82!"), shape("71,77! 78,75 84,78! 78,82 72,81!"))
    pupils = join(shape("51,78! 55,78 55,82 51,82!"), shape("72,77! 76,76 76,81 72,81!"))
    under = join(cuts("49,84>58,85:1:-1 72,84>82,83:1:-1 86,82>88,74:1.2"), nose.difference(shift(nose, -1.1, -1.3)))
    brows = join(shape("46,77! 53,72 61,76! 53,76!"), shape("69,75! 78,69 88,72! 78,74!"))
    p.ink(HALO, join(robe, sleeve, hat, brim, staff, hand).buffer(3.2))
    p.ink(BLUE, robe, sleeve, hat, brim, slip=(1.2, 1))
    p.ink(SKIN1, face, nose, hand)
    p.ink(PAPER, beard, brows, whites, staff)
    p.ink(YELLOW, star, slip=(0.8, 0.5))
    key = join(hat.difference(join(hatcut, star.buffer(1.1))), brim.difference(brimcut),
               robe.difference(join(folds, beard.buffer(-.2), face)), hair, sleeve.difference(cuts("90,100>105,107:3:1 90,106>101,111:2.4 90,112>99,116:2")),
               pupils, under, contour(brows, .8, .3), contour(staff, 1.1, .6), cuts("106,70>105,86:1.2 107,130>106,150:1.3"))
    key = key.difference(join(hand.buffer(.8), nose.buffer(-1.3).intersection(brim)))
    p.ink(KEY, key, contour(hand, 1, .5), cuts("101,111>108,110:1 101,115>109,114:1 102,118>109,118:.9"))
    return p


def hydra():
    p = Print("fig-hydra", 220, 170)
    # The necks leave the body at 0, 4 and 8 spaces.
    necks = [("70,150 48,128 52,104 38,84 40,62 58,50", [30, 26, 21, 18, 16, 15]),
             ("112,146 104,116 118,88 104,62 108,36 128,24", [34, 29, 24, 20, 17, 16]),
             ("150,150 160,126 150,104 166,84 164,64 182,56", [32, 26, 22, 18, 16, 14])]
    body = shape("22,164! 30,142 54,128 84,126 116,120 146,126 176,136 190,151 202,150 208,138 217,127! 217,146 210,161 196,166 180,165!")
    head = shape("0,10! 6,1 18,-4 30,0 44,3 58,9! 56,13 40,14 58,19! 48,23 30,22 14,24 4,20!")
    tongue = shape("50,15! 62,14 73,9! 67,16 75,22! 62,19 50,19!")
    place = [(52, 40, 176, .8, True), (118, 14, 0, .92, False), (170, 47, 8, .74, False)]
    p_heads, p_tongues, eyes, whites, headcuts = [], [], [], [], []
    for x, y, a, k, mirrored in place:
        def put(g):
            g = scale(g, k)
            if mirrored:
                g = flip(g, 0)
                return shift(turn(g, 6, (0, 0)), x + 10, y)
            return shift(turn(g, a, (0, 0)), x, y)
        p_heads.append(put(head)); p_tongues.append(put(tongue))
        eyes.append(put(shape("20,5! 27,4 29,8 23,10!"))); whites.append(put(shape("15,5! 22,0 31,4 29,10 20,11!")))
        headcuts.append(put(cuts("5,9>15,1:3.4 33,3>52,8:2.6 5,14>15,20:3 17,15>34,16:2.4:1 18,20>34,20:1.8 36,17>50,20:1.6")))
    tubes = [tube(t, w) for t, w in necks]
    belly = [tube(t, [x * .42 for x in w]) for t, w in necks]
    p.ink(HALO, join(body, *tubes, *p_heads).buffer(4))
    p.ink(GREEN, body, *tubes, *p_heads, slip=(1.2, 1))
    ringcut = join(*[ribs(t, w, 15, start=.03, reach=.62, w=4, side=s, seed=i + 3) for i, ((t, w), s) in enumerate(zip(necks, (1, 1, 1)))])
    back = join(*[ribs(t, w, 19, start=.05, reach=.24, w=2.6, side=-1, seed=i + 13, bend=-.06) for i, (t, w) in enumerate(necks)])
    p.ink(YELLOW, join(*tubes).intersection(ringcut), slip=(.6, .4))
    p.ink(PAPER, *whites)
    p.ink(RED, *p_tongues)
    scales = hatch(body, -12, 8, 4.4, (8, 14), seed=5, bend=2.4, inset=4, fade=lambda x, y: 1.15 - (x - 20) / 260 - (y - 126) / 90)
    key = join(body.difference(scales), *[t.difference(join(ringcut, back)) for t in tubes])
    # A sliver of light between a neck and what is behind it
    for t in tubes:
        key = key.difference(t.buffer(1.3).difference(t).difference(box(0, 134, 220, 170)))
    heads = join(*p_heads)
    key = key.difference(heads.buffer(1.2))
    key = join(key, heads.difference(join(*headcuts, *whites)), *eyes, contour(join(*p_tongues), .7, .3))
    p.ink(KEY, key)
    return p


FIGURES = [mage, hydra]

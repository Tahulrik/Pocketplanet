# Draws the casino, the zoo, the theme park, the garden pyramid and the star observatory, and the pictures their moving parts step through.
# Ground floors, storeys, windows, doors and rooms follow docs/building-scale.md.
# "preview <file>" puts them in a row between older buildings.
import importlib.util, math, os, sys
from blockwork import *
import pictures

spec = importlib.util.spec_from_file_location("clean", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-clean-plant-art.py"))
clean = importlib.util.module_from_spec(spec)
spec.loader.exec_module(clean)
image, lay, stand, shrub, footing = clean.image, clean.lay, clean.stand, clean.shrub, clean.footing

GOLD, GOLD_LIGHT, GOLD_DARK = (232, 164, 60), (255, 214, 112), (176, 112, 50)
WINE, WINE_DARK, ROSE = (150, 50, 84), (112, 38, 72), (214, 92, 112)
PURPLE, PURPLE_DARK, LILAC = (112, 84, 164), (84, 64, 132), (168, 142, 208)
SAND, SAND_DARK, SAND_LIGHT = (222, 184, 124), (188, 146, 96), (244, 216, 162)
LEAF, LEAF_DARK, LEAF_LIGHT, TEAL, RED = clean.LEAF, clean.LEAF_DARK, clean.LEAF_LIGHT, clean.TEAL, clean.RED
WOOD, WOOD_LIGHT, WOOD_DARK, WATER, FOAM = clean.WOOD, clean.WOOD_LIGHT, clean.WOOD_DARK, clean.WATER, clean.FOAM
STAR = ("...Y...", "...Y...", "YYYYYYY", ".YYYYY.", "..YYY..", ".YY.YY.", ".Y...Y.")
SUITS = ((".R.R.", "RRRRR", "RRRRR", ".RRR.", "..R.."), ("..I..", ".III.", "IIIII", "IIIII", "..I.."), ("..R..", ".RRR.", "RRRRR", ".RRR.", "..R.."))
PAW = (".P.P.P.", ".P.P.P.", ".......", "..PPP..", ".PPPPP.", ".PPPPP.", "..P.P..")


def wall(front, x, y, width, height, colour, shade, edge):
    """One plain colour with a light edge on the left, shaded on the right."""
    clean.plain_wall(front, x, y, width, height, (colour, edge, shade))

def plinth(front, x, width, door, wide=28):
    front.block(x, 0, width, 3, INK)
    front.block(x + 1, 3, width - 2, 3, SLATE)
    front.block(x + 1, 6, width - 2, 1, STEEL)
    front.block(door - 2, 1, wide + 4, 2, STEEL)

def slab(front, x, y, width, colour=STEEL):
    front.block(x, y, width, 3, INK)
    front.block(x + 1, y + 1, width - 2, 1, colour)

def double_door(front, x, colour):
    front.door(x, 3, colour)
    front.door(x + 14, 3, colour)

sign = clean.board


CASINO = (110, 78)
CASINO_WINDOWS = (9, 25, 73, 89)

def casino():
    front = Front(*CASINO)
    wall(front, 1, 3, 108, 52, WINE, WINE_DARK, GOLD)
    plinth(front, 0, 110, 41)
    for x in CASINO_WINDOWS:
        front.window(x, 8, x in (25, 73))
    double_door(front, 41, GOLD_DARK)
    for x in (37, 70):
        front.block(x, 3, 3, 21, INK)
        front.block(x + 1, 3, 1, 20, GOLD_LIGHT)
    slab(front, 0, 24, 110, GOLD)
    for x in (9, 25, 41, 57, 73, 89):
        front.window(x, 28, x not in (41, 73))
        front.window(x, 43, x in (9, 41, 89))
    front.block(3, 39, 104, 2, INK)
    front.block(3, 40, 104, 1, GOLD)
    slab(front, 0, 54, 110, GOLD)
    for x in (4, 94):
        front.box(x, 57, 12, 6, GOLD)
        front.block(x + 1, 61, 10, 1, GOLD_LIGHT)
        front.box(x + 3, 62, 6, 4, GOLD_LIGHT)
    front.box(30, 57, 50, 19, NIGHT, GOLD_DARK)
    front.block(29, 56, 52, 1, INK)
    for turn, suit in enumerate(SUITS):
        x = 35 + turn * 14
        front.box(x, 59, 11, 15, CREAM)
        front.stamp(x + 3, 64, suit, {"R": RED, "I": INK})
        front.dot(x + 2, 71, RED if turn != 1 else INK)
        front.dot(x + 8, 61, RED if turn != 1 else INK)
    return front

def casino_lights(step):
    """Lamps that run around the sign and along the canopy."""
    front = Front(*CASINO)
    frame = [(x, 75) for x in range(30, 80, 2)] + [(79, y) for y in range(73, 57, -2)] + [(x, 57) for x in range(78, 30, -2)] + [(30, y) for y in range(59, 75, 2)]
    for turn, (x, y) in enumerate(frame + [(x, 25) for x in range(2, 109, 2)]):
        front.dot(x, y, (CREAM, AMBER, GOLD_DARK)[(turn - step) % 3])
    return front


def lay_casino(front, left):
    """The ground floor and its rooms stay the same at every level."""
    house = casino()
    for y in range(27):
        for x in range(CASINO[0]):
            front.dot(left + x, y, house.rows[CASINO[1] - 1 - y][x])

def cards(front, left, bottom):
    house = casino()
    for y in range(56, 76):
        for x in range(29, 81):
            if (paint := house.rows[CASINO[1] - 1 - y][x]) is not CLEAR:
                front.dot(left + x - 29, bottom + y - 56, paint)

def casino_floors(front, left, width, windows, bottom, count):
    for floor in range(count):
        y = bottom + floor * 15
        wall(front, left, y - 1, width, 16, WINE, WINE_DARK, GOLD)
        for turn, x in enumerate(windows):
            front.window(x, y + 1, (turn * 3 + floor) % 4 != 1)
        front.block(left + 2, y + 12, width - 4, 2, INK)
        front.block(left + 2, y + 13, width - 4, 1, GOLD)

def pillar(front, x, bottom, height):
    front.block(x, bottom, 4, height, INK)
    front.block(x + 1, bottom, 2, height, GOLD)
    front.block(x + 1, bottom, 1, height, GOLD_LIGHT)

def star(front, x, y):
    front.block(x - 2, y - 1, 11, 9, INK)
    front.stamp(x, y, STAR, {"Y": GOLD_LIGHT})

TALL_CASINO = (110, 120)

def tall_casino():
    front = Front(*TALL_CASINO)
    lay_casino(front, 0)
    casino_floors(front, 1, 108, (9, 25, 41, 57, 73, 89), 27, 4)
    for x in (4, 102):
        pillar(front, x, 27, 60)
    slab(front, 0, 86, 110, GOLD)
    for x in (4, 94):
        front.box(x, 89, 12, 9, GOLD)
        front.block(x + 1, 96, 10, 1, GOLD_LIGHT)
        star(front, x + 3, 99)
    cards(front, 29, 89)
    star(front, 52, 110)
    return front

GRAND_CASINO, GRAND_SIDE, ROULETTE = (170, 178), 30, (85, 131, 24)

def dome(front, middle, bottom, radius):
    """A golden onion with a point on top."""
    for row in range(radius * 2):
        share = row / (radius * 2)
        half = round(radius * (1 + .25 * math.sin(share * math.pi * 1.1)) * math.sqrt(max(0, 1 - share ** 2.2)))
        front.block(middle - half - 1, bottom + row, half * 2 + 3, 1, INK)
        front.block(middle - half, bottom + row, half * 2 + 1, 1, GOLD)
        front.block(middle - half + 1, bottom + row, max(1, half // 2), 1, GOLD_LIGHT)
        front.block(middle + half - half // 2, bottom + row, half // 2, 1, GOLD_DARK)
    front.block(middle - 1, bottom + radius * 2 - 1, 3, 8, INK)
    front.block(middle, bottom + radius * 2, 1, 6, GOLD_LIGHT)

def grand_casino():
    front = Front(*GRAND_CASINO)
    for left in (0, 138):
        footing(front, left, 32)
        front.box(left + 2, 3, 28, 6, SAND_LIGHT)
        front.block(left + 4, 6, 24, 2, WATER)
    lay_casino(front, GRAND_SIDE)
    casino_floors(front, 48, 74, (55, 71, 87, 103), 27, 5)
    for left in (31, 121):
        casino_floors(front, left, 18, (left + 3,), 27, 7)
        for x in (left - 1, left + 15):
            pillar(front, x, 27, 105)
        slab(front, left - 3, 131, 24, GOLD)
        dome(front, left + 9, 134, 9)
    for x in (51, 67, 83, 99, 115):
        pillar(front, x, 27, 75)
    slab(front, 46, 101, 78, GOLD)
    for row in range(46):
        half = round(36 * math.sqrt(1 - (row / 52) ** 2))
        front.block(85 - half, 104 + row, half * 2, 1, INK)
        front.block(86 - half, 104 + row, half * 2 - 2, 1, PURPLE)
        front.block(87 - half, 104 + row, 5, 1, LILAC)
        front.block(75 + half, 104 + row, 8, 1, PURPLE_DARK)
    front.block(80, 149, 11, 12, INK)
    front.block(81, 149, 9, 11, GOLD)
    star(front, 82, 162)
    return front

def roulette(front, step):
    middle, height, radius = ROULETTE
    for row in range(-radius, radius + 1):
        for x in range(-radius, radius + 1):
            far = math.hypot(x, row)
            if far > radius + .3:
                continue
            slot = int((math.degrees(math.atan2(row, x)) + step * 7.5) % 360 // 22.5)
            paint = (INK if far > radius - 1 else GOLD if far > radius - 4 else INK if far > radius - 5
                else (RED, NIGHT)[slot % 2] if far > 11 else INK if far > 10 else WINE if far > 5 else GOLD_LIGHT)
            front.dot(middle + x, height + row, LEAF if slot == 0 and 11 < far <= radius - 5 else paint)
    for turn in range(16):
        angle = math.radians(turn * 22.5)
        front.block(round(middle + 22 * math.cos(angle)), round(height + 22 * math.sin(angle)), 2, 2, (CREAM, GOLD_DARK)[(turn + step) % 2])
    ball = math.radians(step * 30)
    front.block(round(middle + 13 * math.cos(ball)), round(height + 13 * math.sin(ball)), 3, 3, CREAM)

def fountain(front, middle, step):
    for jet, high in ((-9, 14), (0, 24), (9, 14)):
        high += (0, 2, 3, 2, 0, -2)[(step + jet // 9 * 2) % 6]
        front.block(middle + jet, 8, 2, high, FOAM)
        for side in (-1, 1):
            for along in range(1, 5):
                y = 8 + high - along * along * high // 22
                if (along + step) % 3:
                    front.block(middle + jet + side * along, y, 1, 3, (FOAM, WATER)[along % 2])

def run_lights(front, places, step):
    for turn, (x, y) in enumerate(places):
        front.dot(x, y, (CREAM, AMBER, GOLD_DARK)[(turn - step) % 3])

def tall_casino_lights(step):
    front = Front(*TALL_CASINO)
    frame = [(x, 108) for x in range(30, 80, 2)] + [(79, y) for y in range(106, 90, -2)] + [(x, 90) for x in range(78, 30, -2)] + [(30, y) for y in range(92, 108, 2)]
    run_lights(front, frame + [(x, y) for y in (25, 87) for x in range(2, 109, 2)], step)
    return front

def grand_casino_lights(step):
    front = Front(*GRAND_CASINO)
    roulette(front, step)
    for middle in (15, 153):
        fountain(front, middle, step)
    lines = [(x, 25) for x in range(32, 139, 2)] + [(x, 102) for x in range(48, 123, 2)] + [(x, 132) for left in (29, 119) for x in range(left, left + 22, 2)]
    run_lights(front, lines + [(x, y) for x in (52, 116) for y in range(30, 100, 2)], step)
    return front


CIRCUS = (184, 104)
CIRCUS_MIDDLE, CIRCUS_WIDTH = 66, 124

def circus():
    front = Front(*CIRCUS)
    footing(front, 0, 184)
    left = CIRCUS_MIDDLE - CIRCUS_WIDTH // 2
    for x in range(left, left + CIRCUS_WIDTH):
        front.block(x, 3, 1, 24, (CREAM, RED)[(x - left) // 6 % 2])
    for x in (left, left + CIRCUS_WIDTH - 1):
        front.block(x, 3, 1, 24, INK)
    for x in (10, 30, 90, 110):
        front.window(x, 8, x in (30, 90))
    front.block(50, 3, 32, 22, INK)
    front.block(51, 3, 30, 21, GOLD)
    double_door(front, 52, WINE)
    for row in range(48):
        half = round(66 - 62 * (row / 47) ** .62)
        for x in range(-half, half + 1):
            stripe = int((x + half) * 13 / (half * 2 + 1))
            front.dot(CIRCUS_MIDDLE + x, 30 + row, INK if abs(x) == half else (RED, CREAM)[stripe % 2])
    for x in range(-66, 67):
        front.dot(CIRCUS_MIDDLE + x, 30, INK)
        low = 25 if (x + 66) % 12 in (4, 5, 6, 7) else 27
        front.block(CIRCUS_MIDDLE + x, low, 1, 30 - low, GOLD if (x + 66) // 12 % 2 else TEAL)
        front.dot(CIRCUS_MIDDLE + x, low - 1, INK)
    front.block(CIRCUS_MIDDLE - 5, 77, 11, 3, INK)
    front.block(CIRCUS_MIDDLE, 78, 1, 14, INK)
    sign(front, CIRCUS_MIDDLE - 6, 33, STAR, {"Y": AMBER})
    circus_wagon(front, 148)
    return front

def circus_wagon(front, left):
    front.box(left, 9, 35, 24, TEAL)
    front.block(left + 1, 10, 33, 2, GOLD)
    front.block(left + 1, 29, 33, 2, GOLD)
    front.window(left + 4, 15, True)
    front.window(left + 19, 15, True)
    for row in range(5):
        front.block(left - 1 + row * 2, 33 + row, 37 - row * 4, 1, INK if row in (0, 4) else RED)
    for x in (left + 8, left + 26):
        for row in range(-6, 7):
            for along in range(-6, 7):
                far = math.hypot(row, along)
                if far < 6.4:
                    front.dot(x + along, 7 + row, INK if far > 5 or far < 1.5 else GOLD if row == 0 or along == 0 or abs(row) == abs(along) else WINE)

def circus_lights(step):
    front = Front(*CIRCUS)
    places = [(CIRCUS_MIDDLE + side * (66 - along), 30 + round(47 * (along / 62) ** (1 / .62))) for side in (-1, 1) for along in range(2, 62, 4)]
    for turn, (x, y) in enumerate(places):
        front.block(x, y, 2, 2, (PALE, AMBER, GOLD_DARK)[(turn - step) % 3])
    return front

def juggler(step):
    """Three balls that go around above a small artist."""
    front = Front(19, 30)
    lift = step // 2 % 2
    figure(front, 6, 1, ((0, 0, 2, 5, INK), (4, 0, 2, 5, INK), (0, 5, 6, 7, PURPLE), (-2, 8 + lift, 2, 2, (244, 196, 160)), (6, 9 - lift, 2, 2, (244, 196, 160)),
        (1, 12, 4, 5, (244, 196, 160)), (0, 16, 6, 2, RED)))
    front.dot(8, 15, INK)
    front.dot(10, 15, INK)
    front.block(6, 9, 6, 1, AMBER)
    for ball, colour in enumerate((RED, AMBER, TEAL)):
        turn = (step + ball * 2) % 6
        angle = math.radians(180 - turn * 36)
        front.block(round(8 + 7 * math.cos(angle)), round(13 + 12 * math.sin(angle)), 3, 3, colour)
    return front


def figure(front, x, y, parts):
    """Something alive: blocks with one line around all of them together."""
    for left, bottom, width, height, _ in parts:
        front.block(x + left - 1, y + bottom - 1, width + 2, height + 2, INK)
    for left, bottom, width, height, colour in parts:
        front.block(x + left, y + bottom, width, height, colour)


ZOO = (200, 66)
SPOTTED, SPOT, GREY, GREY_DARK, GREY_LIGHT = (240, 190, 96), (176, 108, 56), (142, 156, 176), (108, 122, 148), (172, 186, 200)
STRAW, STRAW_DARK = (226, 184, 100), (182, 136, 74)

def fence(front, x, width):
    for post in range(x, x + width - 2, 10):
        front.block(post, 1, 3, 7, INK)
        front.block(post + 1, 2, 1, 5, WOOD_LIGHT)
    front.block(x, 4, width, 3, INK)
    front.block(x + 1, 5, width - 2, 1, WOOD_LIGHT)

def zoo():
    front = Front(*ZOO)
    footing(front, 0, 200)
    for x, width in ((1, 62), (121, 78)):
        front.block(x, 3, width, 4, LEAF)
        front.block(x, 6, width, 1, LEAF_LIGHT)
    front.block(5, 3, 5, 36, INK)
    front.block(6, 3, 3, 36, WOOD)
    for x, y, width in ((0, 44, 22), (3, 50, 15), (0, 37, 12)):
        shrub(front, x, y, width)
    wall(front, 64, 3, 56, 23, STRAW, STRAW_DARK, CREAM)
    plinth(front, 63, 58, 85, 14)
    front.window(68, 12, True)
    front.window(104, 12)
    front.door(85, 3, LEAF_DARK)
    for row in range(20):
        left = 59 + row * 4 // 3
        front.block(left, 25 + row, 184 - left * 2, 1, STRAW if row % 4 else STRAW_DARK)
        front.block(left, 25 + row, 3, 1, INK)
        front.block(181 - left, 25 + row, 3, 1, INK)
    front.block(59, 24, 66, 1, INK)
    front.block(84, 45, 16, 1, INK)
    sign(front, 85, 29, PAW, {"P": AMBER})
    front.block(169, 3, 30, 5, WATER)
    front.block(169, 7, 30, 1, FOAM)
    for x, y, width, height in ((176, 3, 23, 12), (187, 14, 12, 11)):
        front.box(x, y, width, height, (222, 242, 250))
        front.block(x + 1, y + height - 2, width - 2, 1, (255, 255, 255))
        front.block(x + width - 5, y + 1, 4, height - 3, (160, 208, 234))
    return front

def zoo_fences():
    front = Front(200, 8)
    fence(front, 0, 62)
    fence(front, 121, 48)
    return front

def giraffe(step):
    """Chews, and bends down to its tree now and then."""
    front = Front(46, 62)
    bend = (0, 0, 0, 0, 1, 2, 2, 1)[step]
    legs = [(left, 1, 3, 20, SPOTTED) for left in (17, 22, 33, 38)]
    neck = [(18 - bend, 29, 7, 8, SPOTTED), (16 - bend * 2, 36, 6, 8, SPOTTED), (14 - bend * 3, 43 - bend, 6, 8, SPOTTED)]
    x, y = 6 - bend * 4, 48 - bend * 2
    head = [(x, y, 13, 7, SPOTTED), (x - 2, y, 4, 4, STRAW), (x + 8, y + 7, 2, 3, SPOT), (x + 12, y + 5, 4, 2, SPOTTED)]
    figure(front, 2, 0, legs + [(17, 19, 24, 13, SPOTTED), (41, 20, 2, 10, SPOT)] + neck + head)
    for left, bottom, width, height in ((20, 26, 4, 4), (27, 22, 5, 4), (34, 27, 5, 4), (28, 29, 3, 2), (36, 21, 3, 3), (20, 32, 3, 3)):
        front.block(2 + left, bottom, width, height, SPOT)
    front.block(20 - bend * 2, 39, 3, 3, SPOT)
    front.block(18 - bend * 3, 46 - bend, 3, 2, SPOT)
    for left in (17, 22, 33, 38):
        front.block(2 + left, 1, 3, 2, SPOT)
    front.block(x + 6, y + 4, 2, 2, INK)
    front.block(x + 1, y + 1, 2 + step % 2, 1, SPOT)
    return front

def elephant(step):
    """Swings its trunk and flaps its ears."""
    front = Front(51, 38)
    lift = (0, 1, 2, 3, 3, 2, 1, 0)[step]
    trunk = {0: [(1, 2, 4, 17, GREY)], 1: [(1, 7, 4, 12, GREY), (-2, 5, 4, 4, GREY)],
        2: [(0, 13, 5, 6, GREY), (-4, 13, 4, 9, GREY)], 3: [(-1, 16, 6, 5, GREY), (-4, 18, 4, 14, GREY)]}[lift]
    legs = [(left, 1, 6, 11, GREY_DARK if left in (23, 30) else GREY) for left in (16, 23, 30, 37)]
    figure(front, 6, 0, legs + [(15, 9, 28, 18, GREY), (43, 14, 1, 8, GREY_DARK)] + trunk + [(5, 15, 15, 14, GREY)])
    front.block(22, 25, 26, 2, GREY_LIGHT)
    front.block(12, 27, 12, 2, GREY_LIGHT)
    ear = 9 if step in (2, 5) else 12
    figure(front, 20, 14, [(0, 0, ear, 13, GREY_DARK)])
    front.block(22, 16, ear - 4, 8, (190, 140, 150))
    front.block(14, 23, 2, 2, INK)
    figure(front, 13, 14, [(0, 0, 4, 2, CREAM)])
    for left in (16, 23, 30, 37):
        front.block(6 + left, 1, 6, 1, GREY_LIGHT)
    return front

def penguin(step):
    front = Front(13, 18)
    hop = (0, 1, 3, 1)[step]
    wing = 2 if hop == 3 else 0
    figure(front, 2, 1 + hop, [(1, 1, 7, 12, (52, 62, 92)), (0 - wing // 2, 5 + wing, 1, 5, (52, 62, 92)), (8 + wing // 2, 5 + wing, 1, 5, (52, 62, 92))])
    front.block(4, 3 + hop, 5, 6, CREAM)
    front.block(4, 11 + hop, 2, 2, CREAM)
    front.block(7, 11 + hop, 2, 2, CREAM)
    front.block(5, 9 + hop, 3, 2, AMBER)
    for left in (3, 7):
        front.block(left, 1 + hop, 3, 1, AMBER)
    return front


PARK = (150, 92)
HUB, WHEEL = (43, 47), 33

def theme_park():
    return lay_park(Front(*PARK))

def arch(front, middle, bottom):
    """A bow of coloured bands over the entrance, like the top of a ride."""
    for row in range(33):
        for x in range(-33, 34):
            far = math.hypot(x, row)
            if far < 14 or far > 32.5:
                continue
            band = int(far - 14) // 6
            edge = far < 15 or far > 31.5 or band < 3 and int(far - 14) % 6 == 0
            front.dot(middle + x, bottom + row, INK if edge else (AMBER, TEAL, PURPLE)[min(band, 2)])
    for turn in range(13):
        angle = math.radians(turn * 15)
        front.block(middle + round(29 * math.cos(angle)), bottom + round(29 * math.sin(angle)), 2, 2, PALE)

def lay_park(front):
    for side in (-1, 1):
        for row in range(3, HUB[1]):
            x = HUB[0] + side * round((HUB[1] - row) * .45)
            front.block(x - 2, row, 5, 1, INK)
            front.block(x - 1, row, 3, 1, PURPLE if side < 0 else PURPLE_DARK)
    front.block(HUB[0] - 15, 16, 31, 3, INK)
    front.block(HUB[0] - 14, 17, 29, 1, LILAC)
    footing(front, 16, 54)
    shrub(front, 1, 3, 12)
    footing(front, 0, 16)

    wall(front, 81, 3, 68, 23, CREAM, SHADE, (255, 255, 250))
    plinth(front, 80, 70, 101)
    front.window(84, 8, True)
    front.window(134, 8)
    double_door(front, 101, TEAL)
    slab(front, 79, 24, 71, AMBER)
    arch(front, 115, 27)
    sign(front, 109, 29, STAR, {"Y": AMBER})
    front.block(114, 59, 1, 11, INK)
    front.box(70, 3, 10, 14, AMBER)
    front.block(72, 9, 6, 5, NIGHT)
    front.block(69, 16, 12, 2, INK)
    return front

SIDE, LOOP = 32, (186, 42, 20)
SMALL_HILLS = ((0, 10), (20, 62), (62, 26), (136, 84), (184, 20), (204, 46), (213, 14))
TALL_HILLS = ((0, 10), (22, 84), (64, 30), (132, 104), (172, 24))

def hills(points):
    """The track from hill to hill, in small steps."""
    path = []
    for (x, y), (right, top) in zip(points, points[1:]):
        for along in range((right - x) * 2):
            share = along / ((right - x) * 2)
            path.append((x + along / 2, y + (top - y) * (1 - math.cos(math.pi * share)) / 2))
    return path

def tall_track():
    x, y, radius = LOOP
    around = [(x + (radius + 1) * math.sin(math.radians(turn)) + turn / 360 * 8 - 4, y - radius * math.cos(math.radians(turn))) for turn in range(0, 361, 2)]
    return hills(TALL_HILLS) + hills(((172, 24), (182, 22))) + around + hills(((190, 22), (213, 12)))

def coaster(front, path, colour, shine):
    lowest = {}
    for x, y in path:
        lowest[round(x)] = min(lowest.get(round(x), 999), round(y))
    for x in range(6, 213, 13):
        high = lowest.get(x, 0)
        if high < 12:
            continue
        front.block(x - 1, 3, 4, high - 3, INK)
        front.block(x, 3, 2, high - 3, MIST)
        for brace in range(12, high - 12, 14):
            for step in range(13):
                if lowest.get(x + step, 0) > brace + step:
                    front.block(x + step, brace + step, 1, 2, STEEL)
    for thick, paint in ((3, INK), (2, colour), (1, shine)):
        for x, y in path:
            reach = {3: 2, 2: 1, 1: 0}[thick]
            front.block(round(x) - reach, round(y) - reach, reach * 2 + 1, reach * 2 + 1, paint)

def bigger_park(height, path, colour, shine):
    front = Front(PARK[0] + SIDE * 2, height)
    coaster(front, path, colour, shine)
    footing(front, 0, front.width)
    park = lay_park(Front(*PARK))
    for y in range(park.height):
        for x in range(park.width):
            paint = park.rows[park.height - 1 - y][x]
            if paint is not CLEAR:
                front.dot(x + SIDE, y, paint)
    return front

def coaster_park():
    return bigger_park(92, hills(SMALL_HILLS), RED, (244, 128, 104))

def loop_park():
    return bigger_park(112, tall_track(), (52, 150, 196), (128, 212, 230))

def coaster_car():
    front = Front(11, 11)
    front.box(0, 0, 11, 6, AMBER)
    front.block(1, 1, 9, 1, GOLD_DARK)
    return front

def even(path):
    """The same track with one point for every art pixel of its length."""
    points, left = [path[0]], 0
    for (x, y), (right, top) in zip(path, path[1:]):
        length = math.hypot(right - x, top - y)
        while length and left + 1 <= length:
            left += 1
            points.append((x + (right - x) * left / length, y + (top - y) * left / length))
        left -= length
    return points

def paths():
    """For the prefab: where the cars go, from the middle of the front's bottom edge, and where the tent hides them."""
    park, middle = lay_park(Front(*PARK)), PARK[0] / 2 + SIDE
    for level, track in ((2, hills(SMALL_HILLS)), (3, tall_track())):
        for x, y in even(track)[14:-14]:
            left, row = round(x) - SIDE, park.height - 1 - round(y + 4)
            hidden = 70 <= left < PARK[0] and row >= 0 and park.rows[row][left] is not CLEAR
            print(level, f"{(x - middle) / 100:.3f} {(y + 2) / 100:.3f}", int(hidden))


def big_wheel(step):
    size = WHEEL * 2 + 17
    front, middle = Front(size, size), size // 2
    def line(angle, start, end, colour, edge):
        for along in range(start * 4, end * 4):
            x, y = middle + along / 4 * math.cos(angle), middle + along / 4 * math.sin(angle)
            for spot in ((1, 0), (0, 1)) if edge else ((0, 0),):
                front.dot(round(x) + spot[0], round(y) + spot[1], colour)
    turn = math.radians(step * 45 / 6)
    for spoke in range(8):
        line(math.radians(spoke * 45) - turn, 3, WHEEL, INK, True)
        line(math.radians(spoke * 45) - turn, 3, WHEEL, MIST, False)
    for radius, colour in ((WHEEL, INK), (WHEEL - 1, LILAC), (WHEEL - 2, PURPLE), (WHEEL - 3, INK), (17, INK), (16, LILAC)):
        for part in range(720):
            front.dot(round(middle + radius * math.cos(math.radians(part / 2))), round(middle + radius * math.sin(math.radians(part / 2))), colour)
    for cabin in range(8):
        angle = math.radians(cabin * 45) - turn
        x, y = round(middle + WHEEL * math.cos(angle)), round(middle + WHEEL * math.sin(angle))
        front.box(x - 4, y - 7, 9, 7, CREAM)
        front.block(x - 3, y - 6, 7, 2, RED)
        front.block(x - 3, y - 3, 7, 1, NIGHT)
        front.block(x - 1, y - 1, 3, 2, INK)
    front.box(middle - 4, middle - 4, 9, 9, GOLD)
    front.block(middle - 2, middle, 3, 3, GOLD_LIGHT)
    return front

def flag(step):
    front = Front(14, 9)
    for x in range(13):
        lift = (0, 1, 1, 0)[(x // 3 + step) % 4]
        front.block(x, lift, 1, 8, INK)
        front.block(x, lift + 1, 1, 6, AMBER if x < 12 else INK)
    return front


PYRAMID = (130, 82)
TERRACES = ((0, 3, 130), (17, 25, 96), (34, 40, 62), (49, 55, 32))

def garden_pyramid():
    front = Front(*PYRAMID)
    for level, (x, y, width) in enumerate(TERRACES):
        high = 22 if level == 0 else 15
        wall(front, x, y, width, high, SAND, SAND_DARK, SAND_LIGHT)
        slab(front, x, y + high - 2, width, SAND_LIGHT)
        if level == 0:
            continue
        below = TERRACES[level - 1]
        for left, right in ((below[0] + 1, x - 1), (x + width + 1, below[0] + below[2] - 1)):
            shrub(front, left, y, right - left)
            front.block(left + 3, y + 5, 4, 3, LEAF)
            front.block(left + 9, y - 6, 2, 6, LEAF_DARK)
            front.block(left + 5, y - 4, 2, 4, LEAF)
    plinth(front, 0, 130, 51)
    for x in (8, 25, 93, 110):
        front.window(x, 8, x == 25)
    double_door(front, 51, TEAL)
    for x in (22, 39, 79, 96):
        front.window(x, 28, x == 79)
    for x in (39, 79):
        front.window(x, 43, x == 39)
    front.window(59, 58, True)
    for x in (52, 74):
        front.block(x, 70, 3, 9, INK)
        front.block(x + 1, 70, 1, 9, SAND_LIGHT)
    front.block(49, 77, 31, 4, INK)
    front.block(50, 78, 29, 2, TEAL)
    front.block(60, 70, 9, 3, INK)
    front.block(61, 71, 7, 1, FOAM)
    front.block(59, 25, 11, 30, INK)
    front.block(60, 25, 9, 29, WATER)
    return front

def pyramid_water(step):
    front = Front(9, 29)
    front.block(0, 0, 9, 29, WATER)
    for column, shift, long, colour in ((1, 0, 5, FOAM), (3, 7, 4, clean.DEEP), (5, 4, 6, FOAM), (7, 9, 4, clean.DEEP)):
        for row in range(-12, 29, 12):
            front.block(column, row + (shift - step * 3) % 12, 1, long, colour)
    front.block(0, 0, 9, 1 + step % 2, FOAM)
    return front


OBSERVATORY = (100, 94)
DOME, MIDDLE = 30, 50

def observatory():
    front = Front(*OBSERVATORY)
    wall(front, 1, 3, 98, 23, MIST, STEEL, CREAM)
    plinth(front, 0, 100, 36)
    for x in (6, 22, 66, 82):
        front.window(x, 8, x in (22, 82))
    double_door(front, 36, TEAL)
    slab(front, 0, 24, 100)
    wall(front, 18, 27, 64, 14, MIST, STEEL, CREAM)
    for x in (24, 44, 64):
        front.window(x, 28, x == 44)
    for x in (2, 83):
        shrub(front, x, 27, 14)
    slab(front, 16, 40, 68, GOLD)
    for row in range(DOME):
        half = round(DOME * math.sqrt(1 - (row / DOME) ** 2))
        front.block(MIDDLE - half, 43 + row, half * 2, 1, INK)
        if row == DOME - 1:
            continue
        front.block(MIDDLE - half + 1, 43 + row, half * 2 - 2, 1, PURPLE)
        front.block(MIDDLE - half + 2, 43 + row, max(1, half // 3), 1, LILAC)
        front.block(MIDDLE + half - 1 - half // 2, 43 + row, half // 2, 1, PURPLE_DARK)
    front.block(MIDDLE - 29, 50, 58, 1, INK)
    front.block(MIDDLE - 7, 43, 14, 31, INK)
    front.block(MIDDLE - 6, 44, 12, 29, NIGHT)
    return front

def telescope(step):
    """Looks slowly from one side of the sky to the other."""
    angle = math.radians((64, 72, 81, 90, 99, 108, 116, 108, 99, 90, 81, 72)[step])
    front = Front(51, 38)
    for along in range(0, 33 * 4):
        far = along / 4
        wide = 5 if far > 21 else 4
        for across in range(-wide * 2, wide * 2 + 1):
            side = across / 2
            x = round(25 + far * math.cos(angle) + side * math.sin(angle))
            y = round(2 + far * math.sin(angle) - side * math.cos(angle))
            edge = abs(side) >= wide - .6 or far > 31.5 or 20.5 < far < 22
            front.dot(x, y, INK if edge else GOLD if 8 < far < 11 else MIST if side < -1 else STEEL)
    return front

def stars(step):
    front = Front(*OBSERVATORY)
    for turn, (x, y) in enumerate(((8, 62), (17, 80), (34, 88), (68, 90), (84, 78), (93, 60))):
        shine = (step + turn) % 4
        if shine < 2:
            front.block(x, y, 2, 2, PALE)
        if shine == 1:
            for spot in ((-2, 0), (2, 0), (0, 2), (0, -2)):
                front.block(x + spot[0], y + spot[1], 2, 2, AMBER)
    return front


GLASS, GLASS_DARK, CONCRETE, CONCRETE_DARK = (108, 190, 206), (66, 136, 168), (226, 230, 226), (188, 198, 204)
CASE = ("...HHH...", "...H.H...", "CCCCCCCCC", "CCCCCCCCC", "CCCLLCCCC", "DDDLLDDDD", "DDDDDDDDD")

def office(storeys, garden=False, tower=False):
    """A ground floor with two rooms beside the door, and the same storey again and again."""
    top = 25 + 15 * (storeys - 1)
    front = Front(92, top + (36 if tower else 18))
    wall(front, 1, 3, 90, top - 2, CONCRETE, CONCRETE_DARK, CREAM)
    plinth(front, 0, 92, 32)
    for x in (4, 17, 62, 75):
        front.window(x, 8, x in (17, 62))
    double_door(front, 32, TEAL)
    slab(front, 0, 24, 92, TEAL)
    for storey in range(1, storeys):
        floor = 25 + 15 * (storey - 1)
        for column in range(5):
            front.window(8 + column * 16, floor + 3, (storey * 3 + column * 2) % 5 < 2)
        slab(front, 0, floor + 14, 92, CONCRETE)
    roof = top + 2
    front.box(38, roof, 17, 13, NIGHT)
    front.stamp(42, roof + 3, CASE, {"H": GOLD_DARK, "C": AMBER, "L": CREAM, "D": GOLD})
    if garden:
        for x in (3, 20, 60, 76):
            shrub(front, x, roof, 13)
    if tower:
        front.block(70, roof, 3, 30, INK)
        front.block(71, roof, 1, 29, MIST)
        front.box(67, roof + 29, 9, 4, RED)
        front.block(8, roof + 5, 23, 3, INK)
        front.block(9, roof + 6, 21, 1, clean.CELL_LIGHT)
    return front


GEAR = ("...G.G...", "..GGGGG..", ".GG...GG.", "..G.L.G..", ".GG.LLGG.", "..GGGGG..", "...G.G...")

def clean_factory(storeys):
    """Halls like those of the ordinary factory, with glass and sun on the roof instead of chimneys."""
    top = 25 + 15 * (storeys - 1)
    front = Front(92, top + 34)
    wall(front, 1, 3, 90, top - 2, CONCRETE, CONCRETE_DARK, CREAM)
    plinth(front, 0, 92, 33, 14)
    front.window(4, 12, True)
    front.window(18, 12)
    front.door(33, 3, clean.GREEN)
    front.box(50, 3, 24, 20, AMBER)
    front.window(75, 12, True)
    for row in range(6, 22, 3):
        front.block(51, row, 22, 1, GOLD_DARK)
    for x in (53, 64):
        front.block(x, 16, 7, 3, NIGHT)
    slab(front, 0, 24, 92, clean.GREEN)
    for storey in range(1, storeys):
        floor = 25 + 15 * (storey - 1)
        for column in range(5):
            front.window(8 + column * 16, floor + 3, (storey + column * 2) % 5 < 2)
        slab(front, 0, floor + 14, 92, CONCRETE)
    roof = top + 2
    for tooth in range(5):
        for step in range(12):
            left = 1 + tooth * 18 + step
            front.block(left, roof + step, 18 - step, 1, INK)
            front.block(left + 1, roof + step, 3, 1, clean.CELL_LIGHT if step % 4 else STEEL)
            if step < 11:
                front.block(left + 4, roof + step, max(0, 13 - step * 1), 1, CONCRETE_DARK)
    front.box(8, roof + 10, 17, 13, NIGHT)
    front.stamp(12, roof + 13, GEAR, {"G": MIST, "L": LEAF_LIGHT})
    if storeys > 1:
        for x in (34, 62) if storeys > 2 else (48,):
            for leg in (x + 5, x + 19):
                front.block(leg, roof + 5, 3, 9, INK)
            clean.panel(front, x, roof + 13)
    return front


LOOPS = (("CasinoLights", casino_lights, 3, (.5, 0)), ("TallCasinoLights", tall_casino_lights, 3, (.5, 0)), ("GrandCasinoLights", grand_casino_lights, 12, (.5, 0)),
    ("CircusLights", circus_lights, 3, (.5, 0)), ("Juggler", juggler, 6, (.5, 0)),
    ("Giraffe", giraffe, 8, (0, 0)), ("Elephant", elephant, 8, (0, 0)),
    ("Penguin", penguin, 4, (0, 0)), ("ZooFences", lambda _: zoo_fences(), 1, (.5, 0)), ("CoasterCar", lambda _: coaster_car(), 1, (.5, 0)),
    ("BigWheel", big_wheel, 6, (.5, .5)), ("Flag", flag, 4, (0, 0)), ("PyramidWater", pyramid_water, 4, (0, 0)),
    ("Telescope", telescope, 12, (.5, 0)), ("Stars", stars, 4, (.5, 0)))
HOUSES = (("Casino", casino), ("Zoo", zoo), ("ThemePark", theme_park), ("Circus", circus), ("GardenPyramid", garden_pyramid), ("StarObservatory", observatory),
    ("Office", lambda: office(2)), ("OfficeTall", lambda: office(4, garden=True)),
    ("CleanFactory", lambda: clean_factory(1)), ("CleanFactoryTall", lambda: clean_factory(2)))
LEVELS = (("Casino2", tall_casino), ("Casino3", grand_casino), ("ThemePark2", coaster_park), ("ThemePark3", loop_park), ("OfficeTallLarge", lambda: office(6, garden=True, tower=True)),
    ("CleanFactoryTallLarge", lambda: clean_factory(3)))

# Where each part goes on its house: the left and bottom edge in art pixels, and the picture that a preview shows.
WHEEL_PARTS = (("BigWheel", HUB[0] - WHEEL - 8, HUB[1] - WHEEL - 8, 1), ("Flag", 115, 61, 0))
RIDES = tuple((name, x + SIDE, y, step) for name, x, y, step in WHEEL_PARTS)
PARTS = {"Casino": (("CasinoLights", 0, 0, 0),), "Casino2": (("TallCasinoLights", 0, 0, 0),), "Casino3": (("GrandCasinoLights", 0, 0, 0),),
    "Circus": (("CircusLights", 0, 0, 0), ("Flag", 67, 83, 0), ("Juggler", 129, 2, 1)),
    "Zoo": (("Giraffe", 16, 6, 0), ("Elephant", 121, 6, 3), ("Penguin", 174, 14, 2), ("Penguin", 187, 24, 0), ("ZooFences", 0, 0, 0)),
    "ThemePark": WHEEL_PARTS, "ThemePark2": RIDES, "ThemePark3": RIDES,
    "GardenPyramid": (("PyramidWater", 60, 25, 1),), "StarObservatory": (("Telescope", MIDDLE - 25, 50, 1), ("Stars", 0, 0, 1))}
CARS = {"ThemePark2": (hills(SMALL_HILLS), 268), "ThemePark3": (tall_track(), 300)}


def preview(path, names):
    sky, grass = (108, 164, 222, 255), (38, 176, 78, 255)
    canvas = [[sky if y < 182 else grass for _ in range(1200)] for y in range(190)]
    draws, fronts = {name: draw for name, draw, _, _ in LOOPS}, dict(HOUSES + LEVELS)
    at = stand(canvas, "Graphics/Blockwork/Police.png", 6, 8)
    for name in names:
        front = fronts[name]()
        lay(canvas, front, at, 8)
        for part, x, y, step in PARTS.get(name, ()):
            lay(canvas, draws[part](step), at + x, 8 + y)
        if name in CARS:
            track, first = CARS[name]
            for car in range(3):
                x, y = track[first - car * 22]
                lay(canvas, coaster_car(), at + round(x) - 5, 8 + round(y) + 2)
        at += front.width + 10
    pictures.write(path, [[colour for colour in line[:at] for _ in range(3)] for line in canvas for _ in range(3)])


if __name__ == "__main__":
    if len(sys.argv) > 2 and sys.argv[1] == "preview":
        preview(sys.argv[2], sys.argv[3:] or [name for name, _ in HOUSES])
    elif sys.argv[1:] == ["paths"]:
        paths()
    else:
        for name, draw in HOUSES:
            pictures.save(f"Graphics/Blockwork/{name}.png", image(draw()), (.5, 0))
        for name, draw in LEVELS:
            pictures.save(f"Resources/StationFronts/{name}.png", image(draw()), (.5, 0))
        for name, draw, steps, pivot in LOOPS:
            for step in range(steps):
                pictures.save(f"Graphics/Attractions/{name}{step}.png", image(draw(step)), pivot)

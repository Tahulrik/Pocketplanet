# Draws the rooms of the casino, the garden pyramid, the star observatory and the circus: four in a row, two rows for each room level, in the order of WorkplaceArt.
# "preview <file>" enlarges them.
import importlib.util, math, os, sys
import pictures
from blockwork import *

spec = importlib.util.spec_from_file_location("attraction", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-attraction-art.py"))
outside = importlib.util.module_from_spec(spec)
spec.loader.exec_module(outside)
GOLD, GOLD_LIGHT, GOLD_DARK, WINE, WINE_DARK, ROSE = outside.GOLD, outside.GOLD_LIGHT, outside.GOLD_DARK, outside.WINE, outside.WINE_DARK, outside.ROSE
PURPLE, PURPLE_DARK, LILAC, SAND, SAND_DARK, SAND_LIGHT = outside.PURPLE, outside.PURPLE_DARK, outside.LILAC, outside.SAND, outside.SAND_DARK, outside.SAND_LIGHT
LEAF, LEAF_DARK, LEAF_LIGHT, TEAL, RED, WATER, FOAM = outside.LEAF, outside.LEAF_DARK, outside.LEAF_LIGHT, outside.TEAL, outside.RED, outside.WATER, outside.FOAM
WOOD, WOOD_LIGHT, WOOD_DARK = outside.WOOD, outside.WOOD_LIGHT, outside.WOOD_DARK

WIDTH, HEIGHT, FLOOR, LEVELS, COLUMNS = 160, 96, 24, 3, 4
FELT, FELT_DARK, WHITE = (40, 138, 96), (26, 100, 76), (255, 255, 250)


def room(level, wall, seam, floor, joint):
    front = Front(WIDTH, HEIGHT)
    front.block(0, FLOOR, WIDTH, HEIGHT - FLOOR, wall)
    for x in range(0, WIDTH, 20):
        front.block(x, FLOOR, 1, HEIGHT - FLOOR, seam)
    front.block(0, FLOOR, WIDTH, 4, seam)
    front.block(0, 0, WIDTH, FLOOR, floor)
    for row in range(3):
        front.block(0, row * 8 + 7, WIDTH, 1, joint)
        for x in range(row % 2 * 16, WIDTH, 32):
            front.block(x, row * 8, 1, 8, joint)
    front.block(0, 88, WIDTH, 8, INK)
    if level > 0:
        front.block(0, 86, WIDTH, 2, GOLD)
    if level > 1:
        front.block(0, 28, WIDTH, 2, GOLD)
    return front

def lamp(front, x, colour=AMBER):
    front.block(x, 80, 2, 8, INK)
    front.block(x - 4, 76, 10, 4, colour)
    front.block(x - 2, 74, 6, 2, PALE)

def disc(front, x, y, radius, colour, edge=INK):
    for row in range(-radius, radius + 1):
        for column in range(-radius, radius + 1):
            far = math.hypot(row, column)
            if far <= radius + .3:
                front.dot(x + column, y + row, edge if far > radius - 1.2 else colour)

def plant(front, x, tall=18):
    front.box(x, FLOOR, 10, 8, WOOD_LIGHT)
    for side, high in ((-4, tall - 6), (0, tall), (4, tall - 4)):
        front.block(x + 4 + side, FLOOR + 8, 2, high, LEAF_DARK)
        front.block(x + 2 + side, FLOOR + 8 + high // 2, 6, high // 2, LEAF if side else LEAF_LIGHT)

def rug(front, x, width, colour, trim=GOLD):
    front.block(x, 12, width, 6, colour)
    front.block(x, 14, width, 1, trim)


def slots(front, x, lights):
    front.box(x, FLOOR, 18, 38, RED)
    front.block(x + 2, FLOOR + 2, 2, 34, ROSE)
    front.box(x + 2, FLOOR + 17, 14, 11, CREAM)
    for turn, colour in enumerate((RED, GOLD, TEAL)):
        front.block(x + 4 + turn * 4, FLOOR + 20, 3, 5, colour)
    front.block(x + 4, FLOOR + 9, 10, 3, INK)
    front.box(x + 2, FLOOR + 32, 14, 9, GOLD_LIGHT, GOLD_DARK)
    for along in range(4):
        front.block(x + 4 + along * 3, FLOOR + 36, 2, 2, (RED, WHITE)[(along + lights) % 2])
    front.block(x + 18, FLOOR + 18, 3, 2, STEEL)
    front.block(x + 19, FLOOR + 20, 2, 8, STEEL)
    front.block(x + 18, FLOOR + 27, 4, 4, AMBER)

def game_room(level):
    front = room(level, WINE, WINE_DARK, WOOD, WOOD_DARK)
    rug(front, 10, 140, WINE_DARK)
    for turn, x in enumerate((6, 29, 130)[:level + 1]):
        slots(front, x, turn)
    disc(front, 80, 66, 15, GOLD)
    disc(front, 80, 66, 13, NIGHT)
    for turn in range(12):
        angle = math.radians(turn * 30)
        for far in range(7, 12):
            front.block(round(80 + far * math.cos(angle)), round(66 + far * math.sin(angle)), 2, 2, (RED, WHITE)[turn % 2])
    disc(front, 80, 66, 4, GOLD_LIGHT)
    front.block(62, FLOOR, 4, 15, WOOD_DARK)
    front.block(104, FLOOR, 4, 15, WOOD_DARK)
    front.box(54, FLOOR + 13, 62, 8, FELT)
    front.block(55, FLOOR + 14, 60, 2, FELT_DARK)
    for x, colour in ((62, RED), (68, GOLD), (74, WHITE), (98, TEAL), (104, RED)):
        front.block(x, FLOOR + 21, 4, 3 + x % 3, colour)
    for x in (84, 89):
        front.box(x, FLOOR + 21, 5, 7, WHITE)
        front.dot(x + 2, FLOOR + 24, RED)
    for x in (54, 106) if level < 2 else (54, 106, 122, 14):
        lamp(front, x)
    return front

def cocktail_bar(level):
    front = room(level, NIGHT, (43, 58, 90), WOOD, WOOD_DARK)
    colours = (TEAL, ROSE, AMBER, LEAF_LIGHT, LILAC, RED)
    front.box(40, 44, 90, 36, WINE_DARK)
    for shelf in range(2 + (level > 0)):
        y = 47 + shelf * 11
        front.block(42, y, 86, 2, GOLD if level > 1 else WOOD_LIGHT)
        for turn, x in enumerate(range(46, 124, 9)):
            front.block(x, y + 2, 4, 5, colours[(turn * 5 + shelf) % 6])
            front.block(x + 1, y + 7, 2, 2, CREAM)
    front.box(34, FLOOR, 102, 20, WINE)
    for x in range(44, 130, 16):
        front.block(x, FLOOR + 3, 1, 13, WINE_DARK)
    front.box(31, FLOOR + 18, 108, 5, GOLD if level > 1 else WOOD_LIGHT)
    for x, colour in ((58, ROSE), (88, TEAL), (112, AMBER)):
        front.block(x, FLOOR + 27, 6, 4, colour)
        front.block(x + 2, FLOOR + 23, 2, 4, MIST)
    for x in (10, 146) if level else (10,):
        front.block(x + 3, FLOOR, 2, 14, STEEL)
        front.block(x, FLOOR, 8, 2, STEEL)
        front.box(x - 1, FLOOR + 13, 10, 5, RED)
    if level > 1:
        disc(front, 18, 68, 8, MIST)
        for x, y in ((14, 70), (18, 66), (21, 71), (17, 73)):
            front.block(x, y, 2, 2, WHITE)
    for x in (30, 84, 138):
        lamp(front, x, ROSE)
    return front

def palm(front, x, tall):
    front.block(x, FLOOR, 5, tall, INK)
    front.block(x + 1, FLOOR, 3, tall, WOOD_LIGHT)
    for y in range(FLOOR + 4, FLOOR + tall, 6):
        front.block(x + 1, y, 3, 1, WOOD)
    top = FLOOR + tall
    for side in (-1, 1):
        for along in range(14):
            fall = along * along // 14
            front.block(x + 2 + side * along, top + 3 - fall, 2, 4, LEAF_DARK if along % 4 == 3 else LEAF)
            front.block(x + 2 + side * along, top + 7 - fall, 2, 1, LEAF_LIGHT)

def water_garden(level):
    front = room(level, SAND, SAND_DARK, SAND_LIGHT, SAND_DARK)
    front.box(52, 42, 56, 44, (126, 200, 222))
    for x in (70, 88):
        front.block(x, 43, 2, 42, INK)
    front.block(53, 43, 54, 5, LEAF_LIGHT)
    front.box(72, 36, 16, 34, WATER)
    for x, y in ((75, 40), (79, 50), (83, 44), (76, 58), (81, 62)):
        front.block(x, y, 2, 6, FOAM)
    front.box(44, FLOOR - 4, 72, 12, SAND_LIGHT)
    front.block(47, FLOOR + 2, 66, 5, WATER)
    front.block(70, FLOOR + 6, 20, 2, FOAM)
    for x, colour in ((52, ROSE), (100, (255, 255, 250))):
        front.block(x, FLOOR + 7, 10, 2, LEAF)
        front.block(x + 3, FLOOR + 9, 4, 3, colour)
    palm(front, 16, 34)
    if level:
        palm(front, 138, 40)
    for x, y in ((6, 76), (30, 82), (118, 80), (150, 76))[:2 + level]:
        for down in range(3 + level * 2):
            front.block(x + down % 2, y - down * 4, 3, 4, (LEAF, LEAF_LIGHT)[down % 2])
    if level > 1:
        for x, colour in ((34, ROSE), (40, AMBER), (122, LILAC), (128, ROSE)):
            front.block(x + 1, FLOOR, 2, 9, LEAF_DARK)
            front.block(x - 1, FLOOR + 8, 6, 5, colour)
            front.block(x + 1, FLOOR + 10, 2, 2, PALE)
    return front

def books(front, x, y, width, shelves):
    front.box(x, y, width, shelves * 15 + 2, WOOD)
    for shelf in range(shelves):
        bottom = y + 2 + shelf * 15
        front.block(x + 2, bottom, width - 4, 12, WOOD_DARK)
        for turn, left in enumerate(range(x + 3, x + width - 5, 4)):
            front.block(left, bottom, 3, 8 + (turn * 7 + shelf) % 4, (RED, TEAL, AMBER, LILAC, CREAM, LEAF)[(turn * 5 + shelf * 2) % 6])

def armchair(front, x, colour, shade):
    front.box(x, FLOOR + 3, 32, 14, shade)
    front.box(x + 5, FLOOR + 12, 22, 16, colour)
    front.box(x + 5, FLOOR + 6, 22, 9, colour)
    for left in (x + 2, x + 27):
        front.block(left, FLOOR, 3, 3, INK)

def reading_room(level):
    front = room(level, (66, 136, 128), (50, 112, 110), WOOD, WOOD_DARK)
    rug(front, 42, 78, SAND, WINE)
    books(front, 4, FLOOR, 34, 3)
    if level:
        books(front, 122, FLOOR, 34, 3)
    front.box(62, 52, 36, 26, (126, 200, 222))
    front.block(63, 53, 34, 6, LEAF)
    front.block(79, 53, 2, 24, INK)
    armchair(front, 44, ROSE, WINE)
    if level > 1:
        armchair(front, 84, AMBER, GOLD_DARK)
    else:
        plant(front, 100)
    lamp(front, 50)
    lamp(front, 108)
    return front

def star_room(level):
    front = room(level, PURPLE_DARK, (70, 54, 112), SLATE, NIGHT)
    front.block(34, 40, 92, 46, INK)
    front.block(36, 42, 88, 42, (30, 36, 72))
    for x, y in ((42, 74), (52, 60), (66, 78), (84, 72), (96, 80), (112, 64), (118, 78), (74, 62), (104, 52), (46, 48))[:6 + level * 2]:
        front.block(x, y, 2, 2, PALE)
    disc(front, 108, 73, 6, SAND_LIGHT, SAND)
    if level:
        disc(front, 56, 70, 6, ROSE, WINE)
        front.block(46, 69, 21, 2, AMBER)
    for along in range(96):
        x, y = 62 + along * .42, 40 + along * .3
        for across in range(-5, 6):
            side = across
            front.block(round(x - side * .55), round(y + side * .8), 2, 2, INK if abs(side) > 3 or along > 91 else GOLD if 20 < along < 27 or 70 < along < 76 else MIST if side > 0 else STEEL)
    for side in (-1, 1):
        for down in range(18):
            front.block(80 + side * down // 2, FLOOR + 20 - down, 3, 2, INK)
    front.block(79, FLOOR, 4, 24, INK)
    for x in (6, 128) if level > 1 else (6,):
        front.box(x, FLOOR, 26, 18, STEEL)
        front.box(x + 2, FLOOR + 15, 22, 15, NIGHT)
        front.block(x + 5, FLOOR + 19, 5, 2, TEAL)
        front.block(x + 12, FLOOR + 23, 8, 2, AMBER)
        for turn, colour in enumerate((RED, AMBER, LEAF_LIGHT)):
            front.block(x + 5 + turn * 6, FLOOR + 8, 3, 3, colour)
    lamp(front, 18, LILAC)
    lamp(front, 142, LILAC)
    return front

def lecture_room(level):
    front = room(level, (66, 92, 140), (54, 76, 120), WOOD, WOOD_DARK)
    front.box(42, 44, 76, 38, (34, 44, 84), GOLD if level > 1 else WOOD_LIGHT)
    disc(front, 58, 63, 7, AMBER, GOLD_DARK)
    for x, size, colour in ((72, 2, MIST), (81, 3, SAND_LIGHT), (92, 3, TEAL), (105, 4, ROSE))[:2 + level]:
        disc(front, x, 63, size, colour, colour)
    for x in range(10, 150, 48):
        front.box(x, FLOOR + 10, 38, 6, WOOD_LIGHT)
        for leg in (x + 4, x + 31):
            front.block(leg, FLOOR, 3, 10, INK)
    if level:
        disc(front, 20, 62, 9, TEAL)
        front.block(15, 62, 7, 5, LEAF_LIGHT)
        front.block(21, 56, 5, 4, LEAF_LIGHT)
        front.block(19, 46, 3, 7, INK)
        front.block(13, 44, 15, 3, INK)
    if level > 1:
        books(front, 128, 44, 26, 2)
    lamp(front, 30)
    lamp(front, 130)
    return front

def circus_ring(level):
    front = room(level, RED, RED, SAND, SAND_DARK)
    for x in range(0, WIDTH, 20):
        front.block(x, FLOOR, 10, 64 - (level > 0) * 2, CREAM)
    front.block(0, FLOOR, WIDTH, 20, WINE)
    for row in range(2):
        front.block(0, FLOOR + 8 + row * 10, WIDTH, 2, GOLD_DARK)
    for side in (28, 130):
        front.block(side, FLOOR + 2, 3, 62, INK)
        front.block(side + 1, FLOOR + 2, 1, 62, WOOD_LIGHT)
    front.block(28, 66, 105, 1, INK)
    if level:
        front.block(74, 42, 1, 46, INK)
        front.block(88, 42, 1, 46, INK)
        front.block(72, 40, 20, 3, AMBER)
    for x in range(14, 146, 22):
        front.box(x, FLOOR - 6, 22, 10, RED if x // 22 % 2 else CREAM)
        front.block(x + 9, FLOOR - 3, 4, 4, AMBER)
    for turn, x in enumerate(range(4, 156, 10)):
        front.block(x, 80 - (turn % 4 in (1, 2)) * 2, 3, 3, (AMBER, TEAL, ROSE)[turn % 3])
    if level > 1:
        for x in (8, 142):
            front.box(x, FLOOR - 2, 12, 9, TEAL)
            disc(front, x + 6, FLOOR + 13, 6, (AMBER, ROSE)[x > 9])
    return front

def dressing_wagon(level):
    front = room(level, TEAL, (28, 110, 112), WOOD, WOOD_DARK)
    front.box(56, FLOOR, 50, 16, WOOD_LIGHT)
    front.box(62, FLOOR + 16, 38, 34, (190, 228, 232), GOLD)
    front.block(68, FLOOR + 26, 3, 18, WHITE)
    for x in range(64, 100, 8):
        front.block(x, FLOOR + 50, 3, 3, PALE)
    for x, colour in ((66, RED), (74, AMBER), (88, ROSE)):
        front.block(x, FLOOR + 16, 4, 5, colour)
    front.block(6, FLOOR + 42, 42, 2, INK)
    for turn, colour in enumerate((RED, LILAC, AMBER, LEAF_LIGHT)[:2 + level]):
        front.box(8 + turn * 10, FLOOR + 16, 9, 26, colour)
        front.block(10 + turn * 10, FLOOR + 30, 2, 2, GOLD_LIGHT)
    front.box(116, FLOOR, 30, 14, WINE)
    front.block(118, FLOOR + 6, 26, 2, GOLD)
    front.box(122, FLOOR + 14, 18, 4, INK)
    front.box(125, FLOOR + 17, 12, 12, NIGHT)
    front.block(126, FLOOR + 19, 10, 2, RED)
    if level > 1:
        front.box(122, 62, 24, 20, CREAM)
        front.block(128, 66, 12, 10, RED)
        front.block(132, 70, 4, 4, AMBER)
    lamp(front, 30)
    lamp(front, 112)
    return front

ROOMS = (game_room, cocktail_bar, water_garden, reading_room, star_room, lecture_room, circus_ring, dressing_wagon)

def sheet():
    rows = []
    for level in range(LEVELS):
        for first in range(0, len(ROOMS), COLUMNS):
            drawn = [draw(level) for draw in ROOMS[first:first + COLUMNS]]
            rows += [[paint + (255,) for front in drawn for paint in front.rows[line]] for line in range(HEIGHT)]
    return rows

if __name__ == "__main__":
    if sys.argv[1:2] == ["preview"]:
        pictures.write(sys.argv[2], [[paint for paint in line for _ in range(2)] for line in sheet() for _ in range(2)])
    else:
        pictures.LIKE = "Resources/ResortRooms.png"
        pictures.save("Resources/AttractionRooms.png", sheet(), (.5, .5))

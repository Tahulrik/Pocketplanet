# Draws the two armored fronts of the bunker entrance over its first one. They are no taller than that one: first steel plates,
# shutters and sandbags, then walls of thick concrete behind sloping armor. Run again after changing BunkerEntrance.png.
from blockwork import *

FIRST = "Graphics/Blockwork/BunkerEntrance.png"
PLATE, PLATE_LIGHT, PLATE_DARK = (124, 140, 148), (166, 182, 186), (88, 104, 116)
ARMOR, ARMOR_LIGHT, ARMOR_DARK = (78, 92, 96), (112, 128, 126), (54, 66, 76)
SAND, SAND_LIGHT, SAND_DARK = (196, 164, 108), (224, 198, 142), (150, 118, 78)
BEACON, GLASS = (232, 84, 64), (174, 232, 224)
WALLS = ((6, 11), (43, 11))
SLITS = (9, 44)

def first_front():
    rows = art.read(FIRST)
    front = Front(len(rows[0]) // (4 * CELL), len(rows) // CELL)
    for down, row in enumerate(rows[CELL // 2::CELL]):
        for along in range(front.width):
            *colour, solid = row[(along * CELL + CELL // 2) * 4:][:4]
            front.dot(along, front.height - 1 - down, tuple(colour) if solid else CLEAR)
    return front

def plate(front, x, y, width, height, colours):
    light, middle, dark = colours
    front.box(x, y, width, height, middle)
    front.block(x + 1, y + height - 2, width - 2, 1, light)
    front.block(x + 1, y + 1, width - 2, 1, dark)
    for bolt in (x + 2, x + width - 3):
        for up in (y + 2, y + height - 3):
            front.dot(bolt, up, INK)

def slit(front, x, colours):
    """A narrow window behind a steel shutter."""
    front.box(x, 17, 7, 9, colours[2])
    front.block(x + 1, 23, 5, 2, colours[0])
    front.block(x + 1, 20, 5, 2, GLASS)
    front.block(x + 1, 19, 5, 1, INK)

def sandbags(front, x, bags, rows):
    for row in range(rows):
        for bag in range(bags - row % 2):
            left = x + bag * 6 + row % 2 * 3
            front.box(left, 3 + row * 4, 7, 5, SAND)
            front.block(left + 1, 6 + row * 4, 5, 1, SAND_LIGHT)
            front.block(left + 2, 4 + row * 4, 4, 1, SAND_DARK)

def hazard(front, x, y, width, height):
    for row in range(height):
        for column in range(width):
            front.dot(x + column, y + row, AMBER if (column + row) % 8 < 4 else INK)

def frame(front, colours):
    """A steel frame around the way in."""
    light, middle, dark = colours
    for x in (16, 39):
        front.box(x, 3, 5, 26, middle)
        front.block(x + 1, 3, 1, 25, light)
        for bolt in range(6, 28, 5):
            front.dot(x + 3, bolt, INK)
    front.box(16, 25, 28, 6, middle)
    front.block(17, 29, 26, 1, light)
    hazard(front, 20, 26, 20, 2)

def plated():
    front = first_front()
    colours = (PLATE_LIGHT, PLATE, PLATE_DARK)
    for x, width in WALLS:
        for y, height in ((3, 11), (13, 16), (28, 7)):
            plate(front, x, y, width, height, colours)
    for x in SLITS:
        slit(front, x - (x < 30), colours)
    frame(front, colours)
    front.block(17, 31, 26, 3, PLATE_DARK)
    front.block(6, 33, 48, 1, INK)
    sandbags(front, 1, 2, 2)
    sandbags(front, 46, 2, 2)
    return front

def armored():
    front = first_front()
    colours = (ARMOR_LIGHT, ARMOR, ARMOR_DARK)
    for row in range(31):
        lean = (30 - row) // 6
        front.block(5 - lean, 3 + row, 50 + lean * 2, 1, INK)
        front.block(6 - lean, 3 + row, 48 + lean * 2, 1, ARMOR)
        front.block(6 - lean, 3 + row, 2, 1, ARMOR_LIGHT)
        front.block(51 + lean, 3 + row, 3, 1, ARMOR_DARK)
    for y in (13, 28):
        front.block(3, y, 54, 1, INK)
    for x in (4, 14, 45, 55):
        for y in (5, 10, 15, 26):
            front.dot(x, y, INK)
    front.block(20, 3, 20, 23, (21, 27, 46))
    original = first_front()
    for row in range(3, 26):
        for column in range(20, 40):
            front.dot(column, row, original.rows[original.height - 1 - row][column])
    for x in SLITS:
        slit(front, x - (x < 30), colours)
    frame(front, colours)
    for x, back in ((20, 1), (35, 0)):
        front.box(x, 3, 5, 22, PLATE_DARK)
        front.block(x + 1, 3, 1, 21, PLATE)
        for bar in (8, 15, 21):
            front.block(x, bar, 5, 1, INK)
    front.box(1, 32, 58, 9, ARMOR)
    front.block(2, 39, 56, 1, ARMOR_LIGHT)
    hazard(front, 2, 33, 56, 3)
    front.block(1, 36, 58, 1, INK)
    for x in (4, 46):
        front.box(x, 41, 10, 5, PLATE)
        front.block(x + 2, 42, 6, 2, GLASS)
        front.box(x + 3, 45, 4, 4, BEACON)
    sandbags(front, 0, 2, 1)
    sandbags(front, 47, 2, 1)
    return front

for level, draw in ((2, plated), (3, armored)):
    draw().save(f"Resources/StationFronts/BunkerEntrance{level}.png", FIRST)

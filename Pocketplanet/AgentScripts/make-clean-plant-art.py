# Draws the solar farm, the wind farm and the spring waterworks, and the pictures their moving parts step through.
# Each has the ground floor of an ordinary plant: two rooms with a window each, and the door between them.
# "preview <file>" puts them in a row between older buildings.
import math, os, sys
from blockwork import *
import pictures

WIDTH, HOUSE, FLOOR = 124, 60, 30
PLASTER = (236, 224, 196)
TEAL, GREEN, LEAF, LEAF_DARK, LEAF_LIGHT = (29, 138, 135), (52, 128, 84), (64, 156, 86), (40, 112, 70), (118, 196, 104)
IRON = (MIST, STEEL, SLATE)
WHITE = ((252, 252, 246), (224, 230, 232), (164, 180, 194))
CELL_BLUE, CELL_DARK, CELL_LIGHT = (40, 88, 158), (28, 60, 116), (88, 150, 214)
ROCK, ROCK_LIGHT, ROCK_DARK, CRACK = (134, 142, 152), (172, 180, 184), (100, 108, 124), (76, 84, 104)
WATER, FOAM, DEEP = (76, 158, 208), (202, 240, 248), (46, 112, 170)
WOOD, WOOD_LIGHT, WOOD_DARK = (172, 112, 68), (212, 152, 96), (120, 74, 54)
RED = (200, 72, 62)
BIG_BOLT = ("......IIIIIII.", ".....IIIIIII..", "....IIIIIII...", "....IIIIIII...", "...IIIIIII....", "...IIIIIII....", "..IIIIIII.....",
    ".IIIIIIIIIIIII", "..IIIIIIIIIIII", "......IIIIIII.", ".....IIIIIII..", ".....IIIIII...", "....IIIII.....", "....IIII......", "...III........",
    "...II.........", "..I...........")
BIG_DROP = ("......DD......", "......DD......", ".....DDDD.....", ".....DDDD.....", "....DDDDDD....", "....DDDDDD....", "...DDDDDDDD...",
    "..OOOOOOOOOO..", ".OOWWWOOOOOOO.", ".OOWWWOOOOOOO.", ".OOWWWOOOOOOO.", ".OOOOOOOOOOOO.", ".OOOOOOOOOOOO.", "...OOOOOOOO...", "...OOOOOOOO...")


# The wall, the light ledges on it and its shaded edges, like those of the ordinary plants.
SUN_WALL, WIND_WALL, SPRING_WALL = (PLASTER, (255, 246, 220), (190, 166, 146)), ((120, 184, 128), (196, 232, 170), (62, 120, 92)), ((89, 189, 213), (185, 244, 244), (53, 114, 153))

def plain_wall(front, x, y, width, height, colours):
    """One plain colour with a light edge on the left, shaded on the right and along the ground."""
    wall, light, shade = colours
    front.block(x, y, width, height, INK)
    front.block(x + 1, y, width - 2, height, shade)
    front.block(x + 2, y + 1, width - 6, height - 1, wall)
    front.block(x + 2, y + 1, 1, height - 1, light)

def ledged_window(front, x, y, colours, lit=False):
    front.window(x, y, lit)
    front.block(x - 1, y - 2, 14, 2, colours[1])

def board(front, x, y, lines, colours):
    """The dark board with cut corners that names a place."""
    wide, high = len(lines[0]) + 6, len(lines) + 4
    front.block(x + 1, y, wide - 2, high, INK)
    front.block(x, y + 1, wide, high - 2, INK)
    front.block(x + 2, y + 1, wide - 4, high - 2, NIGHT)
    front.block(x + 1, y + 2, wide - 2, high - 4, NIGHT)
    front.stamp(x + 3, y + 2, lines, colours)

def house(front, x, walls, door, sign, colours):
    """The ground floor of the ordinary plants, so the rooms fit behind it in the same way."""
    plain_wall(front, x + 1, 3, 58, 24, walls)
    front.block(x + 1, 0, 58, 3, INK)
    front.block(x + 20, 1, 20, 2, STEEL)
    front.block(x + 21, 2, 18, 1, CREAM)
    front.door(x + 23, 3, door)
    for left, lit in ((5, True), (43, False)):
        ledged_window(front, x + left, 12, walls, lit)
        front.block(x + left, 6, 12, 2, walls[2])
    front.block(x, 26, HOUSE, 5, INK)
    front.block(x + 1, 28, 58, 2, STEEL)
    board(front, x + 20, 27, sign, colours)

def footing(front, x, width):
    front.block(x, 0, width, 3, INK)
    front.block(x + 1, 1, width - 2, 1, STEEL)

def shrub(front, x, y=3, width=9):
    front.block(x, y, width, 5, INK)
    front.block(x + 1, y + 5, width - 2, 1, INK)
    front.block(x + 1, y, width - 2, 5, LEAF)
    front.block(x + 2, y + 3, width - 5, 1, LEAF_LIGHT)
    front.block(x + width - 3, y, 2, 3, LEAF_DARK)


PANEL_WIDE, PANEL_HIGH = 25, 15

def panel(front, x, y):
    """Three by two cells in a steel frame. It leans back, one step for every three rows."""
    for row in range(PANEL_HIGH):
        left = x + row // 3
        front.block(left, y + row, PANEL_WIDE, 1, INK)
        if row in (0, PANEL_HIGH - 1):
            continue
        front.block(left + 1, y + row, PANEL_WIDE - 2, 1, STEEL if row in (1, 7, 13) else CELL_BLUE)
        if row in (1, 7, 13):
            continue
        for seam in (1, 9, 17, PANEL_WIDE - 2):
            front.dot(left + seam, y + row, STEEL)
        for cell in (2, 10, 18):
            front.dot(left + cell + 5, y + row, CELL_DARK)
            if row in (5, 6, 11, 12):
                front.block(left + cell + (row % 2), y + row, 2, 1, CELL_LIGHT)

def rack(front, x, y):
    for leg in (x + 5, x + 19):
        front.block(leg, 3, 4, y - 1, INK)
        front.block(leg + 1, 3, 2, y - 2, STEEL)
    panel(front, x, y)

RACKS = ((1, 9), (1, 27), (93, 9), (93, 27))
ROOF_PANELS = ((36, 41), (63, 41))

def solar_farm():
    front = Front(WIDTH, 58)
    for x, y in ((1, 27), (1, 9), (93, 27), (93, 9)):
        rack(front, x, y)
    footing(front, 0, 32)
    footing(front, 92, 32)
    for x, _ in ROOF_PANELS:
        for leg in (x + 3, x + 18):
            front.block(leg, 29, 3, 13, INK)
            front.block(leg + 1, 30, 1, 12, STEEL)
    for spot in ROOF_PANELS:
        panel(front, *spot)
    house(front, 32, SUN_WALL, TEAL, BIG_BOLT, {"I": AMBER})
    return front

def solar_shine(step):
    """One streak of light on all panels at once."""
    front = Front(WIDTH, 58)
    for x, y in (*RACKS, *ROOF_PANELS):
        for row in range(2, PANEL_HIGH - 2):
            for along in (step * 4, step * 4 + 1, step * 4 + 3):
                if row != 7 and 2 <= along + row // 3 * 0 < PANEL_WIDE - 2 and along not in (9, 17):
                    front.dot(x + row // 3 + along, y + row, PALE if along == step * 4 + 3 else CREAM)
    return front


MASTS = ((15, 66), (109, 74), (78, 92))

def mast(front, x, height):
    for row in range(3, height):
        half = 3 if row < height * .35 else 2
        front.block(x - half - 1, row, half * 2 + 2, 1, INK)
        front.block(x - half, row, half * 2, 1, WHITE[1])
        front.block(x - half, row, 1, 1, WHITE[0])
        front.block(x + half - 1, row, 1, 1, WHITE[2])
    for band in (height - 9, height - 15):
        front.block(x - 2, band, 4, 3, RED)
    front.box(x - 4, height - 2, 8, 7, WHITE[1])
    front.block(x - 3, height + 3, 6, 1, WHITE[0])

def wind_farm():
    front = Front(WIDTH, 100)
    for x, height in MASTS:
        mast(front, x, height)
    footing(front, 4, 24)
    footing(front, 88, 32)
    shrub(front, 22)
    shrub(front, 92)
    house(front, 30, WIND_WALL, GREEN, BIG_BOLT, {"I": AMBER})
    return front

BLADE, TURN = 27, 8

def wind_blades(step):
    size = BLADE * 2 + 5
    front, middle = Front(size, size), size // 2
    lit, edge = {}, set()
    for blade in range(3):
        angle = math.radians(90 + blade * 120 - step * 120 / TURN)
        for along in range(0, BLADE * 4):
            far = along / 4
            wide = 2 if far < BLADE * .55 else 1
            for across in range(-wide, wide + 1):
                x = round(middle + far * math.cos(angle) - across * .8 * math.sin(angle))
                y = round(middle + far * math.sin(angle) + across * .8 * math.cos(angle))
                lit[x, y] = RED if far > BLADE - 6 else WHITE[2] if across == -wide else WHITE[0]
    for x, y in lit:
        edge.update(((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)))
    for spot in edge:
        front.dot(*spot, INK)
    for spot, colour in lit.items():
        front.dot(*spot, colour)
    front.box(middle - 3, middle - 3, 7, 7, STEEL)
    front.block(middle - 2, middle, 3, 3, MIST)
    return front


def rocks(front, x, y, width, height):
    front.block(x, y, width, height, INK)
    for row in range(y + 1, y + height - 1, 7):
        high, shift = min(6, y + height - 1 - row), (row * 5) % 9
        for start in range(x + 1 - shift, x + width - 1, 13):
            left, right = max(x + 1, start), min(x + width - 1, start + 12)
            if right <= left:
                continue
            front.block(left, row, right - left, high, ROCK)
            front.block(left, row + high - 1, right - left, 1, ROCK_LIGHT)
            front.block(left, row, right - left, 1, ROCK_DARK)
            if right - left > 7:
                front.block(left + 3, row + 2, 3, 1, CRACK)

FALL = (17, 5, 10, 62)
WHEEL = (48, 24)

def waterworks():
    front = Front(WIDTH + 8, 78)
    rocks(front, 1, 2, 30, 30)
    rocks(front, 3, 31, 26, 24)
    rocks(front, 7, 54, 21, 16)
    for x, y, width in ((6, 69, 23), (1, 54, 7), (0, 31, 5)):
        shrub(front, x, y, width)
    x, y, width, height = FALL
    front.block(x - 1, y - 1, width + 2, height + 3, INK)
    front.block(x, y, width, height, WATER)
    front.block(26, 46, 42, 6, INK)
    front.block(27, 47, 40, 2, WOOD)
    front.block(27, 49, 40, 2, WATER)
    front.block(27, 50, 40, 1, FOAM)
    for post in (31, 62):
        front.block(post, 3, 4, 44, INK)
        front.block(post + 1, 3, 2, 43, WOOD)
        front.block(post + 1, 3, 1, 43, WOOD_LIGHT)
    front.block(0, 0, 72, 9, INK)
    for stone in range(1, 70, 9):
        front.block(stone, 1, 8, 4, ROCK)
        front.block(stone, 4, 8, 1, ROCK_LIGHT)
    front.block(16, 5, 54, 3, WATER)
    front.block(16, 7, 54, 1, FOAM)
    house(front, 72, SPRING_WALL, TEAL, BIG_DROP, {"D": (185, 244, 244), "O": (89, 189, 213), "W": CREAM})
    front.round(112, 30, 13, 15, ((150, 222, 232), (76, 158, 188), (46, 106, 142)))
    front.block(111, 43, 15, 2, INK)
    front.block(113, 45, 11, 1, INK)
    return front

def falling_water(step):
    x, y, width, height = FALL
    front = Front(width, height)
    front.block(0, 0, width, height, WATER)
    for column, shift, long in ((1, 0, 6), (4, 7, 4), (8, 3, 5)):
        for row in range(-12, height, 12):
            front.block(column, row + (shift - step * 3) % 12, 1, long, FOAM)
    for column, shift in ((2, 5), (6, 1)):
        for row in range(-12, height, 12):
            front.block(column, row + (shift - step * 3) % 12, 1, 5, DEEP)
    front.block(0, 0, width, 2 + step % 2, FOAM)
    return front

RIM = 18

def water_wheel(step):
    size = RIM * 2 + 7
    front, middle = Front(size, size), size // 2
    for x in range(size):
        for y in range(size):
            far = math.hypot(x - middle, y - middle)
            if RIM - 5 <= far <= RIM + .5:
                front.dot(x, y, INK if far > RIM - .6 or far < RIM - 4 else WOOD_LIGHT if y - middle > abs(x - middle) else WOOD)
    for spoke in range(8):
        angle = math.radians(spoke * 45 - step * 45 / 5)
        for along in range(0, (RIM + 3) * 4):
            far = along / 4
            for across, colour in ((-1, INK), (1, INK), (0, WOOD_DARK if far > RIM - 2 else WOOD)):
                front.dot(round(middle + far * math.cos(angle) - across * math.sin(angle)),
                    round(middle + far * math.sin(angle) + across * math.cos(angle)), colour)
    front.box(middle - 3, middle - 3, 7, 7, STEEL)
    front.block(middle - 2, middle, 3, 3, MIST)
    return front


def image(front):
    rows = [[(0, 0, 0, 0) if colour is CLEAR else (*colour, 255) for colour in row for _ in range(CELL)] for row in front.rows]
    return [row for row in rows for _ in range(CELL)]

LOOPS = (("SolarShine", solar_shine, 7, (.5, 0)), ("WindBlades", wind_blades, TURN, (.5, .5)),
    ("FallingWater", falling_water, 4, (0, 0)), ("WaterWheel", water_wheel, 5, (.5, .5)))
HOUSES = (("SolarFarm", solar_farm), ("WindFarm", wind_farm), ("SpringWaterworks", waterworks))

def lay(canvas, front, left, bottom):
    for y, row in enumerate(front.rows):
        for x, colour in enumerate(row):
            line = len(canvas) - bottom - front.height + y
            if colour is not CLEAR and 0 <= line < len(canvas) and 0 <= left + x < len(canvas[0]):
                canvas[line][left + x] = (*colour, 255)

def stand(canvas, name, left, bottom):
    picture = pictures.read(os.path.join(pictures.ASSETS, name))
    high, wide = len(picture) // CELL, len(picture[0]) // CELL
    for y in range(high):
        for x in range(wide):
            colour = picture[len(picture) - 1 - y * CELL - 5][x * CELL + 5]
            if colour[3] > 128:
                canvas[len(canvas) - 1 - bottom - y][left + x] = colour
    return left + wide + 8

def preview(path):
    sky, grass = (108, 164, 222, 255), (38, 176, 78, 255)
    canvas = [[sky if y < 142 else grass for _ in range(840)] for y in range(150)]
    at = 6
    for name in ("Graphics/Blockwork/PowerPlant.png", "Resources/StationFronts/PowerPlant2.png"):
        at = stand(canvas, name, at, 8)
    lay(canvas, solar_farm(), at, 8)
    lay(canvas, solar_shine(3), at, 8)
    at += WIDTH + 8
    lay(canvas, wind_farm(), at, 8)
    for turn, (x, height) in enumerate(MASTS):
        lay(canvas, wind_blades(turn * 3 % TURN), at + x - BLADE - 2, 8 + height + 1 - BLADE - 2)
    at += WIDTH + 12
    lay(canvas, waterworks(), at, 8)
    lay(canvas, falling_water(1), at + FALL[0], 8 + FALL[1])
    lay(canvas, water_wheel(2), at + WHEEL[0] - RIM - 3, 8 + WHEEL[1] - RIM - 3)
    at += WIDTH + 16
    for name in ("Resources/StationFronts/WaterPlant2.png", "Graphics/Blockwork/Police.png"):
        at = stand(canvas, name, at, 8)
    pictures.write(path, [[colour for colour in line[:at] for _ in range(3)] for line in canvas for _ in range(3)])


if __name__ == "__main__":
    if len(sys.argv) > 2 and sys.argv[1] == "preview":
        preview(sys.argv[2])
    else:
        for name, draw in HOUSES:
            pictures.save(f"Graphics/Blockwork/{name}.png", image(draw()), (.5, 0))
        for name, draw, steps, pivot in LOOPS:
            for step in range(steps):
                pictures.save(f"Graphics/CleanPlants/{name}{step}.png", image(draw(step)), pivot)

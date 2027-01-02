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
    for x in (2,18,93,110):
        shrub(front,x,3,12)
    for x in (32,88):
        front.box(x,3,4,26,TEAL)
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
    for x in (30,86):
        front.box(x,3,4,26,CREAM)
    for x in (32,72):
        shrub(front,x,28,16)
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


def waterworks():
    f = Front(132,78)
    footing(f,0,132)
    for x, height in ((3,49),(39,58)):
        f.box(x+3,4,27,height+2,SLATE)
        f.round(x,9,33,height-6,(FOAM,WATER,DEEP))
        for y in (8,17,height+1):
            f.box(x-1,y,35,5,MIST)
            f.block(x+1,y+3,31,1,CREAM)
        f.box(x+3,height+5,27,6,STEEL)
        f.box(x+11,height+10,11,4,TEAL)
        f.box(x+12,23,9,height-24,DEEP)
        f.block(x+13,24,7,height-32,FOAM)
        for y in range(24,height-3,5):
            f.block(x+21,y,4,1,NIGHT)
        f.box(x+5,3,7,10,STEEL)
        f.box(x+22,3,7,10,STEEL)
    for x,y,w,h in ((14,62,7,11),(14,68,46,6),(55,68,7,7),(70,13,16,6),(75,14,6,28),(75,37,14,6)):
        f.box(x,y,w,h,MIST)
        f.block(x+1,y+1,w-2,1,SLATE)
    house(f,72,SPRING_WALL,TEAL,BIG_DROP,{"D":FOAM,"W":CREAM,"O":WATER})
    for x in (74,101):
        f.box(x+12,29,4,18,STEEL)
        panel(f,x,44)
    for x in (3,26,54,76,114):
        shrub(f,x,3,13)
    return f

def filter_bubbles(step):
    f = Front(132,78)
    for x,h in ((3,49),(39,58)):
        for i in range(4):
            y = 22+(step*3+i*8)%(h-21)
            f.block(x+3+(i%2)*4,y,2,2,FOAM)
            f.block(x+25-i%3,y,2,2,CELL_LIGHT)
    return f

def image(front):
    rows = [[(0, 0, 0, 0) if colour is CLEAR else (*colour, 255) for colour in row for _ in range(CELL)] for row in front.rows]
    return [row for row in rows for _ in range(CELL)]

LOOPS = (("SolarShine", solar_shine, 7, (.5, 0)), ("WindBlades", wind_blades, TURN, (.5, .5)),
    ("FilterBubbles", filter_bubbles, 4, (0, 0)))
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
    lay(canvas, filter_bubbles(1), at, 8)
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

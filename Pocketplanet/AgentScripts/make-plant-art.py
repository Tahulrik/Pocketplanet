# Draws the three fronts of the power plant and of the water plant. The ground floor is the same at every level, so the rooms,
# windows and doors stay where FacadeMap and WorkplaceLayout look for them.
import math
from blockwork import *

WIDTH, GROUND = 60, 30
# The wall, the light ledges on it and its shaded edges.
ORANGE = ((237, 128, 71), (255, 206, 117), (180, 72, 67))
BLUE = ((89, 189, 213), (185, 244, 244), (53, 114, 153))
WHITE = ((229, 240, 229), AMBER, STEEL)
IRON = (MIST, STEEL, SLATE)
CONCRETE = ((238, 240, 232), (208, 216, 214), (160, 174, 180))
TANK = (BLUE[1], BLUE[0], BLUE[2])
RED, RED_DARK, TEAL, WINE = (234, 86, 79), (180, 72, 67), (29, 138, 135), (145, 61, 77)
BOLT = ("......#######.", ".....#######..", "....#######...", "....#######...", "...#######....", "...#######....", "..#######.....",
    ".#############", "..############", "......#######.", ".....#######..", ".....######...", "....#####.....", "....####......", "...###........",
    "...##.........", "..#...........")
DROP = ("......##......", "......##......", ".....####.....", ".....####.....", "....######....", "....######....", "...########...",
    "..OOOOOOOOOO..", ".OOWWWOOOOOOO.", ".OOWWWOOOOOOO.", ".OOWWWOOOOOOO.", ".OOOOOOOOOOOO.", ".OOOOOOOOOOOO.", "...OOOOOOOO...", "...OOOOOOOO...")

def block_of(front, x, y, width, height, colours):
    """A wall like those of the older fronts: one plain colour, shaded along the ground and on the right."""
    wall, _, shade = colours
    front.block(x, y, width, height, INK)
    front.block(x + 1, y, width - 2, height, shade)
    front.block(x + 2, y + 1, width - 6, height - 1, wall)

def roof_edge(front, x, y, width):
    front.block(x, y, width, 5, INK)
    front.block(x + 1, y + 2, width - 2, 2, STEEL)

def ledged_window(front, x, y, colours, lit):
    front.window(x, y, lit)
    front.block(x - 1, y - 2, 14, 2, colours[1])

def ground_floor(front, colours, door, lit):
    block_of(front, 1, 3, 58, 24, colours)
    front.block(1, 0, 58, 3, INK)
    front.block(20, 1, 20, 2, STEEL)
    front.block(21, 2, 18, 1, CREAM)
    front.door(23, 3, door)
    for x, glow in ((5, lit), (43, not lit)):
        ledged_window(front, x, 12, colours, glow)
        front.block(x, 6, 12, 2, colours[2])
    roof_edge(front, 0, 26, WIDTH)

def pipe(front, x, y, length, colours, thick=4):
    """A pipe along a wall, with a flange at both ends."""
    light, middle, dark = colours
    front.block(x, y, length, thick, INK)
    front.block(x, y + 1, length, thick - 2, middle)
    front.block(x, y + thick - 2, length, 1, light)
    for end in (x, x + length - 2):
        front.block(end, y - 1, 2, thick + 2, INK)
        front.block(end, y, 1, thick, middle)

def riser(front, x, y, height, colours, width=5):
    front.round(x, y, width, height, colours)
    for joint in range(y + 5, y + height - 2, 9):
        front.block(x - 1, joint, width + 2, 2, INK)
        front.block(x, joint + 1, width, 1, colours[0])

def stack(front, x, y, height):
    """A chimney with bands, like the older ones."""
    for row in range(height - 5):
        light, dark = ((CREAM, SHADE), (ORANGE[0], ORANGE[2]))[row // 5 % 2]
        front.block(x, y + row, 12, 1, INK)
        front.block(x + 1, y + row, 7, 1, light)
        front.block(x + 8, y + row, 3, 1, dark)
    front.block(x - 1, y + height - 5, 14, 5, INK)
    front.block(x, y + height - 2, 12, 2, STEEL)

def ladder(front, x, y, height):
    front.block(x, y, 1, height, INK)
    front.block(x + 3, y, 1, height, INK)
    for rung in range(y + 1, y + height, 3):
        front.block(x, rung, 4, 1, INK)

def sign(front, lines, colours, x=20, y=27):
    """The dark board with cut corners that names the service."""
    height = len(lines) + 4
    front.block(x + 2, y, 16, height, INK)
    front.block(x, y + 2, 20, height - 4, INK)
    front.block(x + 3, y + 1, 14, height - 2, NIGHT)
    front.block(x + 1, y + 3, 18, height - 6, NIGHT)
    front.stamp(x + 3, y + 2, lines, colours)

def power_sign(front):
    sign(front, BOLT, {"#": AMBER})

def water_sign(front, *at):
    sign(front, DROP, {"#": BLUE[1], "O": BLUE[0], "W": CREAM}, *at)

def boiler(front, x, y, width, height):
    front.round(x, y, width, height, IRON)
    front.block(x, y + height - 4, width, 1, INK)
    front.block(x + 2, y + height, width - 4, 1, INK)

def small_power():
    front = Front(WIDTH, 62)
    stack(front, 5, 29, 33)
    boiler(front, 42, 30, 15, 15)
    riser(front, 47, 45, 8, IRON)
    front.block(46, 53, 7, 2, INK)
    ground_floor(front, ORANGE, WINE, True)
    power_sign(front)
    return front

def middle_power():
    front = Front(WIDTH, 92)
    stack(front, 3, 29, 63)
    stack(front, 18, 29, 53)
    block_of(front, 32, 29, 27, 34, ORANGE)
    for y in (33, 48):
        ledged_window(front, 42, y, ORANGE, y > 40)
    roof_edge(front, 31, 62, 29)
    for x in (37, 50):
        front.round(x, 67, 5, 8, IRON)
        front.block(x - 1, 74, 7, 2, INK)
    ground_floor(front, ORANGE, WINE, False)
    power_sign(front)
    return front

def tower(front, middle, y, height, foot, waist, mouth):
    """A cooling tower. It narrows to its waist at two thirds of its height and opens again."""
    light, body, dark = CONCRETE
    narrow = height * 2 // 3
    for row in range(height):
        share = (row - narrow) / (narrow if row < narrow else height - narrow)
        half = round(waist + ((foot if row < narrow else mouth) - waist) * share * share)
        front.block(middle - half, y + row, half * 2, 1, INK)
        front.block(middle - half + 1, y + row, half * 2 - 2, 1, body)
        front.block(middle - half + 2, y + row, half // 3, 1, light)
        front.block(middle + half - 1 - half * 2 // 3, y + row, half * 2 // 3, 1, dark)
        if row in (height - 6, height - 7):
            front.block(middle - half + 1, y + row, half * 2 - 2, 1, RED)
            front.block(middle + half - 1 - half * 2 // 3, y + row, half * 2 // 3, 1, RED_DARK)
    front.block(middle - mouth - 1, y + height - 2, mouth * 2 + 2, 2, INK)
    front.block(middle - mouth + 1, y + height - 1, mouth * 2 - 2, 1, SLATE)

def dome(front, x, y, width, wall):
    """The reactor: a round wall with a half ball on top."""
    half = width // 2
    front.round(x, y, width, wall, CONCRETE)
    for row in range(half):
        reach = round((half * half - (row + .5) ** 2) ** .5)
        front.round(x + half - reach, y + wall + row, reach * 2, 1, CONCRETE)
    front.block(x + half - 3, y + wall + half - 1, 6, 1, INK)
    front.block(x, y + wall - 1, width, 1, INK)
    front.block(x + 1, y + wall - 2, width - 2, 1, AMBER)

def radiation(front, x, y, size=15):
    """The warning sign: three blades around a dot."""
    front.box(x, y, size, size, AMBER)
    middle = (size - 1) / 2
    for up in range(1, size - 1):
        for along in range(1, size - 1):
            far = math.hypot(along - middle, up - middle)
            turn = math.degrees(math.atan2(up - middle, along - middle)) % 120
            if far < 1.2 or 2.4 < far < size / 2 - 1.2 and turn < 60:
                front.dot(x + along, y + up, INK)

def nuclear_power():
    front = Front(WIDTH, 92)
    tower(front, 45, 28, 50, 15, 9, 11)
    tower(front, 22, 28, 64, 22, 13, 16)
    dome(front, 33, 30, 26, 17)
    radiation(front, 42, 32)
    ground_floor(front, WHITE, TEAL, True)
    power_sign(front)
    return front

def tank(front, x, y, width, height):
    front.round(x, y, width, height, TANK)
    front.block(x + 1, y + height - 7, width - 2, 1, TANK[0])
    front.block(x + 1, y + height - 8, width - 2, 1, INK)
    front.block(x - 1, y + height - 2, width + 2, 2, INK)
    front.block(x, y + height - 1, width, 1, MIST)
    front.block(x + 3, y + height, width - 6, 1, INK)

def valve(front, x, y):
    front.stamp(x, y, (".RRR.", "R.R.R", "RRRRR", "R.R.R", ".RRR."), {"R": RED})

def small_water():
    front = Front(WIDTH, 53)
    tank(front, 2, 30, 17, 18)
    riser(front, 48, 30, 13, IRON, 6)
    pipe(front, 18, 41, 35, IRON, 6)
    front.block(44, 47, 1, 2, INK)
    valve(front, 42, 48)
    ground_floor(front, BLUE, TEAL, True)
    water_sign(front)
    return front

def middle_water():
    front = Front(WIDTH, 76)
    tank(front, 2, 30, 24, 44)
    ladder(front, 18, 30, 42)
    tank(front, 35, 30, 23, 30)
    pipe(front, 25, 52, 11, IRON, 6)
    front.block(30, 58, 1, 3, INK)
    valve(front, 28, 60)
    riser(front, 45, 60, 9, IRON)
    front.block(44, 69, 7, 2, INK)
    ground_floor(front, BLUE, TEAL, False)
    water_sign(front)
    return front

def large_water():
    front = Front(WIDTH, 106)
    for leg in (4, 30):
        front.round(leg, 30, 5, 42, IRON)
    front.round(14, 30, 11, 42, IRON)
    front.block(4, 55, 31, 3, INK)
    front.block(5, 56, 29, 1, STEEL)
    for row in range(6):
        front.round(8 - row, 68 + row, 23 + row * 2, 1, TANK)
    front.round(2, 74, 35, 22, TANK)
    front.block(1, 73, 37, 2, INK)
    front.block(2, 75, 35, 1, TANK[0])
    front.block(1, 94, 37, 3, INK)
    front.block(2, 95, 35, 1, TANK[0])
    for row in range(5):
        front.round(5 + row * 3, 97 + row, 29 - row * 6, 1, TANK)
    front.block(13, 102, 13, 2, INK)
    front.block(14, 103, 11, 1, STEEL)
    water_sign(front, 10, 75)
    tank(front, 40, 30, 18, 34)
    riser(front, 46, 63, 14, IRON)
    pipe(front, 36, 75, 15, IRON, 5)
    ground_floor(front, BLUE, TEAL, True)
    return front

for name, fronts in (("PowerPlant", (small_power, middle_power, nuclear_power)), ("WaterPlant", (small_water, middle_water, large_water))):
    like = f"Graphics/Blockwork/{name}.png"
    for level, draw in enumerate(fronts, 1):
        draw().save(like if level == 1 else f"Resources/StationFronts/{name}{level}.png", like)

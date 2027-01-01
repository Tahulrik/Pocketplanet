# Draws the floors that levels 2 and 3 dig below a bunker, vault and generator, and the two taller bunker entrances.
# Run again after changing Districts.png or BunkerEntrance.png. Measurements are in art pixels from the top left.
import importlib.util, os
import pictures

spec = importlib.util.spec_from_file_location("plots", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-plot-art.py"))
plots = importlib.util.module_from_spec(spec)
spec.loader.exec_module(plots)

WIDTH, HEIGHT, MIDDLE = 160, 34, (.5, .5)
EDGE, DARK, INK, WALL, SEAM = (98, 122, 150, 255), (41, 56, 80, 255), (24, 32, 52, 255), (58, 74, 102, 255), (48, 62, 88, 255)
STEEL, LIGHT = (88, 104, 130, 255), (184, 203, 216, 255)
RED, BRIGHT, AMBER, PALE = (158, 52, 46, 255), (214, 84, 62, 255), (255, 189, 74, 255), (255, 225, 143, 255)
CLEAR = (0, 0, 0, 0)

def asset(path):
    return pictures.read(os.path.join(pictures.ASSETS, path))

def block(image, x, y, width, height, colour):
    for row in range(y, y + height):
        image[row][x:x + width] = [colour] * width

def room():
    """One low floor. Its ceiling is the slab under the floor above."""
    image = [[WALL] * WIDTH for _ in range(HEIGHT)]
    for seam in range(20, WIDTH - 5, 16):
        block(image, seam, 0, 1, HEIGHT, SEAM)
    block(image, 0, 0, WIDTH, 3, DARK)
    block(image, 0, 3, WIDTH, 1, INK)
    block(image, 0, 29, WIDTH, 3, DARK)
    block(image, 0, 28, WIDTH, 1, STEEL)
    for side in (2, 155):
        block(image, side, 0, 3, HEIGHT, DARK)
    for side in (0, 158):
        block(image, side, 0, 2, HEIGHT, EDGE)
    block(image, 0, 32, WIDTH, 2, EDGE)
    return image

def save(path, image):
    pictures.save(f"Resources/{path}.png", image, MIDDLE)

def vault():
    image = room()
    for at in range(8, 152, 8):
        block(image, at, 4, 4, 2, AMBER if at // 8 % 2 else INK)
    block(image, 6, 26, 148, 2, LIGHT)
    save("Vaults/Floor", image)
    stack = [line[2:16] for line in asset("Resources/Vaults/Stacks.png")]
    save("Vaults/FloorGold", [(line[:13] + [CLEAR]) * 10 for line in stack])

def generator():
    image = room()
    for left in (12, 86):
        block(image, left, 8, 62, 17, INK)
        block(image, left + 1, 9, 60, 15, RED)
        block(image, left + 1, 9, 60, 3, BRIGHT)
        block(image, left + 5, 14, 52, 6, INK)
        for foot in (left + 8, left + 48):
            block(image, foot, 25, 6, 3, INK)
    block(image, 74, 15, 12, 3, STEEL)
    block(image, 74, 15, 12, 1, LIGHT)
    save("Generators/Floor", image)
    fuel = [[CLEAR] * 126 for _ in range(6)]
    for left in (0, 74):
        block(fuel, left, 0, 52, 6, AMBER)
        block(fuel, left, 0, 52, 1, PALE)
    save("Generators/FloorFuel", fuel)

def bunker():
    tile = [line[:WIDTH] for line in asset("Resources/Districts.png")[62:96]]
    image = [list(line) for line in tile]
    for row in range(HEIGHT):
        image[row][84:152] = [tile[row][86]] * 68
        image[row][90:140] = tile[row][22:72]
    slab = tile[HEIGHT - 8]
    for row in range(4):
        image[row] = list(slab)
    for lamp in (80, 146):
        block(image, lamp - 5, 4, 10, 2, AMBER)
        block(image, lamp - 3, 6, 6, 1, PALE)
    save("Bunkers/Floor", image)

CELL = 10
STOREY, ROOF_ENDS = 15, 28

def entrance(level):
    source = plots.read("Graphics/Blockwork/BunkerEntrance.png")
    cells = [[bytes(row[x * 4:x * 4 + 4]) for x in range(CELL // 2, len(row) // 4, CELL)] for row in source[CELL // 2::CELL]]
    tall = cells[:ROOF_ENDS]
    for _ in range(level - 1):
        for row in range(33, 33 + STOREY):
            line = list(cells[row])
            line[17:43] = [line[7]] * 26
            line[25:34] = cells[row][8:17]
            tall.append(line)
        tall[-1] = list(cells[28])
    tall += cells[ROOF_ENDS:]
    rows = [b"".join(colour * CELL for colour in row) for row in tall]
    plots.save(f"Resources/StationFronts/BunkerEntrance{level}.png", [row for row in rows for _ in range(CELL)], "Graphics/Blockwork/BunkerEntrance.png")

for draw in (vault, generator, bunker):
    draw()
for level in (2, 3):
    entrance(level)

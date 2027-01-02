"""Retail architecture on the three plot sizes. Leave the left roof bracket and the product mount clear."""
from blockwork import Front, INK, SLATE, NIGHT, MIST, STEEL, CREAM, AMBER, PALE, art

RED, ROSE, PINK = (204, 59, 64), (242, 101, 135), (255, 195, 207)
BLUE, TEAL, AQUA = (48, 101, 173), (33, 134, 141), (111, 226, 218)
PINE, LEAF, LIME = (41, 101, 79), (78, 162, 86), (157, 213, 91)
WOOD, BRICK, HONEY = (144, 76, 52), (197, 92, 63), (232, 153, 72)
VIOLET, ORANGE = (109, 73, 147), (255, 125, 53)


def cornice(f, x, y, w, fill, shine=CREAM):
    f.box(x, y, w, 5, fill)
    f.block(x + 1, y + 3, w - 2, 1, shine)


def awning(f, x, y, span, trim, stripe, count):
    for i in range(count):
        left = x + span * i // count
        width = x + span * (i + 1) // count - left
        color = stripe if i % 2 else trim
        f.block(left, y + 1, width, 6, INK)
        f.block(left + 1, y, width - 2, 1, INK)
        f.block(left, y + 2, width, 4, color)
        f.block(left + 1, y + 1, width - 2, 1, color)
        f.block(left, y + 5, width, 1, CREAM)


def gable(f, centre, base, half, tile):
    for i in range(half // 2):
        width = half - 2 * i
        f.box(centre - width, base + i * 2, width * 2, 4, tile)
        f.block(centre - width + 1, base + i * 2 + 2, width * 2 - 2, 1, PALE)


def recess(f, top, left, right, trim, base=25):
    w = f.width
    for x, depth in ((0, left), (w - right, right)):
        f.block(x, base, depth, top - base, None)
    for x in (left, w - right - 2):
        f.block(x, base, 2, top - base, INK)
    f.box(3, top - 4, 17, 4, trim)


def grocery(f, top, door):
    w = f.width
    for x in (2, w - 6, door - 4, door + 14):
        f.box(x, 3, 4, 20, WOOD)
        f.block(x + 1, 4, 1, 18, HONEY)
    awning(f, 0, 18, w, PINE, CREAM, w // 7 | 1)
    cornice(f, door - 2, 22, 18, WOOD)
    recess(f, top, 6, 6, WOOD)
    gable(f, w - 16, top - 4, 16, PINE)
    f.box(w - 20, top - 2, 8, 8, WOOD)
    f.box(w - 18, top, 4, 4, PALE)
    for x in range(7, w - 8, 16):
        f.block(x, 25, 2, 15, WOOD)
    for x in (2, 12, w - 11):
        f.box(x, 3, 9, 5, HONEY)
        for k in (1, 4, 6):
            f.block(x + k, 7, 2, 2, RED if k == 4 else LEAF)


def patisserie(f, top, door):
    w = f.width
    recess(f, top, 6, 6, PINK)
    for x in (0, w - 8):
        f.box(x + 1, 3, 6, 16, PINK)
        f.block(x + 2, 4, 2, 14, CREAM)
    for x in range(7, w - 9, 16):
        f.box(x, top - 6, 16, 5, PINK)
        f.box(x + 2, top - 2, 12, 4, ROSE)
    for i, inset in enumerate((0, 3, 7, 11)):
        cornice(f, w - 29 + inset, top - 3 + i * 3, 27 - inset * 2, PINK, CREAM)
    f.box(w - 19, top + 5, 6, 6, RED)
    f.block(w - 18, top + 8, 2, 2, CREAM)
    for x, span in ((3, door - 4), (door + 15, w - door - 18)):
        awning(f, x, 18, span, ROSE, CREAM, span // 5 | 1)
        f.box(x, 4, span, 4, PINK)
    for i in range(3):
        cornice(f, door - 5 + i * 3, 22 + i * 2, 24 - i * 6, ROSE if i != 1 else PINK)
    for x in range(8, w - 8, 6):
        f.block(x, top - 5, 3, 2, CREAM)


def hardware(f, top, door):
    w = f.width
    for x in (0, w - 6):
        f.box(x, 2, 6, top - 1, SLATE)
        for y in range(6, top, 8):
            f.block(x + 2, y, 2, 2, STEEL)
    cornice(f, 0, 20, w, NIGHT, STEEL)
    for x in range(2, w - 4, 6):
        for i in range(3):
            f.block(x + i, 21 + i, 3, 1, AMBER)
    for x in range(1, w - 10, 12):
        f.box(x, top - 5, 11, 5, NIGHT)
        f.block(x + 2, top - 3, 7, 1, AMBER)
    for x in (w - 23, w - 12):
        for i in range(5):
            f.block(x, top - 2 + i * 2, 11 - 2 * i, 3, INK)
            f.block(x + 1, top - 2 + i * 2, 8 - 2 * i, 2, HONEY)
        f.block(x + 1, top, 2, 6, PALE)


def barber(f, top, door):
    recess(f, top, 5, 4, BLUE)
    f.box(1, 3, 5, 20, BLUE)
    x = f.width - 7
    f.box(x, 3, 7, top + 2, CREAM)
    for y in range(5, top + 4):
        for i in range(5):
            f.dot(x + i + 1, y, (RED, CREAM, BLUE, CREAM)[(y - i) % 16 // 4])
    cornice(f, x, top + 2, 7, STEEL)
    f.box(x + 1, top + 6, 5, 5, PALE)
    cornice(f, x, 3, 7, STEEL)
    cornice(f, 6, 20, f.width - 12, RED)
    f.box(door - 3, 22, 20, 5, BLUE)
    f.block(door - 1, 25, 16, 1, CREAM)


def electric(f, top, door):
    w = f.width
    recess(f, top, 6, 4, SLATE)
    for x in (4, w - 7):
        f.box(x, 3, 5, top - 2, NIGHT)
        f.block(x + 2, 5, 1, top - 7, AQUA)
    for i in range(3):
        cornice(f, 2 + i * 3, 18 + i * 2, w - 4 - 6 * i, BLUE, AQUA)
    f.box(18, top - 4, w - 34, 4, AQUA)
    for i in range(3):
        x = w - 7 - i * 5
        f.box(x, top - 6, 5, 17 - i * 4, NIGHT)
        f.block(x + 2, top - 4, 1, 13 - i * 4, AQUA)
    for x in range(6, w - 7, 4):
        f.block(x, 5, 2, 1, AQUA)


def market(f, top, door):
    w = f.width
    recess(f, top, 6, 6, WOOD)
    for y in range(38, top, 15):
        awning(f, 2, y, w - 4, LEAF, LIME, w // 7 | 1)
    for x in (1, w - 7):
        f.box(x, 4, 6, 18, WOOD)
    for x, span in ((1, door - 1), (door + 14, w - door - 15)):
        awning(f, x, 17, span, ORANGE, PALE, span // 5 | 1)
        f.box(x, 3, span, 4, WOOD)
        for i in range(1, span - 3, 4):
            f.block(x + i, 5, 3, 1, HONEY)
            f.block(x + i, 7, 3, 2, (LIME, RED, AMBER)[i % 3])
    for i, size in enumerate((5, 8, 6, 4)):
        x = w - 21 + i * 4
        f.box(x, top - 1, 6, size, LEAF)
        f.block(x + 1, top + size - 3, 4, 1, LIME)


def showroom(f, top, door):
    w = f.width
    for x in (0, w - 6):
        f.box(x, 1, 6, 23, MIST)
        f.block(x + 1, 3, 2, 18, CREAM)
    recess(f, top, 6, 6, STEEL)
    for y in range(25, top - 8, 15):
        f.block(7, y, w - 14, 14, NIGHT)
        f.block(8, y, w - 16, 2, AQUA)
    for y in (19, top - 4):
        cornice(f, 0, y, w, BLUE, AQUA)
        f.box(door - 2, y + 3, 18, 3, MIST)
    for i in range(3):
        x = w - 5 - i * 6
        f.block(x, top, 2, 11 - i * 2, INK)
        f.block(x - 4, top + 7 - i * 2, 5, 4, RED if i == 0 else BLUE)
        f.block(x - 4, top + 10 - i * 2, 5, 1, CREAM)


def supermarket(f, top, door):
    w = f.width
    for y in range(24, top - 7, 15):
        cornice(f, 3, y - 1, w - 6, RED)
    cornice(f, 0, 18, w, RED)
    cornice(f, door - 6, 22, 26, RED)
    for x in (0, w - 8):
        f.box(x, 3, 8, top - 2, RED)
        f.block(x + 2, 3, 2, top - 4, CREAM)
        cornice(f, x, top - 2, 8, RED)
    for i in range(3):
        f.box(w - 17, top + i * 3, 15, 4, RED if i != 1 else CREAM)


def garage(f, top, door):
    w = f.width
    for x in (0, w - 7):
        f.box(x, 3, 7, top + 2, ORANGE)
        for y in range(7, top, 6):
            f.box(x + 1, y, 5, 4, NIGHT)
    for y in (18, top - 5):
        f.box(0, y, w, 6, NIGHT)
        for i in range(1, w - 2, 2):
            f.block(i, y + 1 + (i // 2 % 2) * 2, 2, 2, MIST)
    f.box(w - 18, top - 1, 16, 8, SLATE)
    for i in range(3):
        f.block(w - 16, top + 2 * i, 12, 1, MIST)


def plaza(f, top, door):
    w = f.width
    recess(f, top, 6, 6, AMBER)
    for i in range(4):
        cornice(f, 2 * i, top - 5 + i * 2, w - 4 * i, VIOLET, AMBER)
    for x in (0, w - 7):
        f.box(x, 3, 7, top, VIOLET)
        f.block(x + 1, 4, 1, top - 2, ROSE)
        for y in range(6, top, 5):
            f.block(x + 2, y, 3, 2, PALE)
        f.box(x + 1, top + 2, 5, 6, AMBER)
    cornice(f, 0, 19, w, VIOLET, AMBER)
    for x in range(2, w - 2, 5):
        f.block(x, 20, 2, 2, PALE)
    cornice(f, door - 4, 23, 22, AMBER)

# Name, material, door and roof trim, architecture. Upgraded wide shops have two more floors.
STARTERS = (
    ("General store", (224, 179, 108), PINE, grocery),
    ("Doughnuts", (249, 160, 138), ROSE, patisserie),
    ("Tool shop", BRICK, SLATE, hardware),
    ("Barber", (87, 167, 179), RED, barber),
    ("Electronics", SLATE, BLUE, electric),
)
UPGRADES = (
    ("Market", (175, 198, 104), LEAF, market),
    ("Dealership", MIST, BLUE, showroom),
    ("Supermarket", CREAM, RED, supermarket),
    ("Auto mall", SLATE, ORANGE, garage),
    ("Car plaza", (169, 132, 194), VIOLET, plaza),
)


def display(f, x, style):
    if style in (grocery, supermarket, market):
        for i, colour in enumerate((RED, LEAF, AMBER)):
            f.block(x + 2 + i * 3, 9, 3, 2 + i % 2, colour)
            f.dot(x + 3 + i * 3, 10, CREAM)
    elif style == patisserie:
        for i, icing in ((2, PINK), (7, ROSE)):
            f.block(x + i, 9, 4, 2, WOOD)
            f.block(x + i, 10, 4, 1, icing)
            f.block(x + i + 1, 11, 2, 1, CREAM)
    elif style == electric:
        f.box(x + 2, 9, 8, 5, TEAL)
        f.block(x + 3, 12, 4, 1, AQUA)
    elif style == barber:
        for i in (2, 7):
            f.block(x + i, 9, 3, 3, BLUE if i == 2 else RED)
            f.dot(x + i + 1, 12, NIGHT)
    elif style == hardware:
        f.box(x + 1, 9, 10, 4, HONEY)
        f.block(x + 4, 12, 4, 2, NIGHT)
    else:
        f.box(x + 3, 9, 6, 6, SLATE)
        f.block(x + 5, 11, 2, 2, MIST)


def build(width, height, top, door, street, upstairs, wall, trim, style):
    f = Front(width // 10, height // 10)
    w = f.width
    f.box(2, 1, w - 4, top - 1, wall)
    f.block(3, 3, 2, top - 6, CREAM)
    f.block(w - 6, 3, 3, top - 6, NIGHT)
    f.box(0, 0, w, 4, SLATE)
    f.block(1, 2, w - 2, 1, STEEL)
    cornice(f, 0, top - 5, w, trim)
    cornice(f, 1, 20, w - 2, trim)
    for y in range(28, top - 6, 15):
        for x in upstairs:
            f.box(x - 1, y - 2, 14, 3, trim)
    style(f, top, door)
    f.box(3, top - 3, 17, 3, SLATE)
    f.box(w // 2 - 11, top - 2, 22, 3, trim)
    f.box(door - 1, 0, 16, 3, MIST)
    f.door(door, 3, trim)
    for i, x in enumerate(street):
        f.window(x, 8, i % 3 == 1)
        display(f, x, style)
    for y in range(28, top - 6, 15):
        for i, x in enumerate(upstairs):
            f.window(x, y, (i + y // 15) % 3 == 0)
    return f


def pixels(f, width, height):
    # Preserve the source canvases, including sub-cell padding at their left edges.
    left = 3 if width == 777 else (width % 10) // 2
    pad = bytes(width * 4)
    rows = [pad] * (height % 10)
    for line in f.rows:
        content = b"".join((bytes(color) + b"\xff" if color else bytes(4)) * 10 for color in line)
        rows.extend([bytes(left * 4) + content + bytes((width % 10 - left) * 4)] * 10)
    return rows


def restaurant():
    f = Front(77, 40)
    f.box(2, 1, 73, 24, (255, 202, 136))
    f.box(0, 0, 77, 4, BRICK)
    for x in (4, 16, 48, 60):
        f.window(x, 8, x in (4, 60))
        f.box(x, 4, 12, 4, WOOD)
        for i in range(1, 11, 3):
            f.block(x + i, 7, 2, 1, LEAF)
    f.door(31, 3, PINE)
    for x in (1, 45):
        awning(f, x, 18, 31, RED, CREAM, 7)
    for i in range(3):
        cornice(f, i * 3, 22 + i * 2, 77 - i * 6, BRICK, HONEY)
    f.box(60, 26, 10, 11, BRICK)
    cornice(f, 58, 34, 14, SLATE)
    cornice(f, 25, 25, 27, RED)
    f.box(3, 26, 17, 3, SLATE)
    art.save(art.FRONTS + "Restaurant.png", pixels(f, 777, 400), art.FRONTS + "Restaurant.png")


def draw():
    restaurant()
    for shop in STARTERS + UPGRADES:
        name, wall, trim, style = shop
        tall = shop in UPGRADES
        for size, w, h, top, door, street, upstairs in (
                ("Small", 633, 679, 44, 24, (9, 41), (9, 25, 41)),
                ("Medium", 781, 564, 44, 40, (13, 25, 57), (9, 25, 41, 57)),
                ("Wide", 983, 948 if tall else 648, 74 if tall else 44, 42,
                 (3, 15, 27, 59, 71, 83), (11, 27, 43, 59, 75))):
            f = build(w, h, top, door, street, upstairs, wall, trim, style)
            art.save(f"Resources/ShopFronts/{name}_{size}.png", pixels(f, w, h), art.FRONTS + "Barber.png")


if __name__ == "__main__":
    draw()

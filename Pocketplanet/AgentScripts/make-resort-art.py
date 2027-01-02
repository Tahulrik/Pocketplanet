"""Mountain lodges, their additions and the small structures above the tree line."""
from blockwork import Front, INK, SLATE, NIGHT, MIST, STEEL, CREAM, AMBER

PINE = (34, 96, 93)
LEAF = (68, 149, 122)
SCARLET = (186, 57, 57)
CORAL = (243, 97, 74)
TIMBER = (137, 72, 53)
CEDAR = (192, 106, 63)
HONEY = (229, 154, 82)
SAND = (230, 199, 144)
SNOW = (247, 253, 255)
ICE = (179, 216, 233)
ROOT = "Graphics/Blockwork/"


def save(f, key):
    f.save(ROOT + key + ".png", ROOT + "SkiLodge.png")


def wall(f, x, y, w, h, wood):
    face, side, light = (CEDAR, TIMBER, HONEY) if wood else (SAND, (186, 139, 102), CREAM)
    f.box(x, y, w, h, face)
    for row in range(y + 3, y + h - 1, 4):
        f.block(x + 1, row, w - 2, 1, light)
    f.block(x + w - 5, y + 1, 4, h - 2, side)
    for post in (x + 1, x + w - 4):
        f.box(post, y, 3, h, TIMBER)
    f.block(x + 4, y + h - 4, w - 8, 3, side)


def balcony(f, x, y, w, snowy):
    f.box(x, y, w, 3, TIMBER)
    for post in range(x + 1, x + w, 4):
        f.block(post, y + 2, 2, 4, INK)
        f.block(post, y + 2, 1, 3, HONEY)
    f.block(x, y + 5, w, 1, INK)
    f.block(x, y + 6, w, 1, SNOW if snowy else CREAM)


def roof(f, x, y, w, steps, snowy):
    color, light = (NIGHT, SLATE) if snowy else (PINE, LEAF)
    for i in range(steps):
        inset = (w - 6) * i // (steps * 2)
        left, span, base = x + inset, w - 2 * inset, y + i * 2
        f.box(left, base, span, 5, color)
        f.block(left + 1, base + 3, span - 2, 1, light)
    if snowy:
        for i in range(steps):
            inset = (w - 6) * i // (2 * steps)
            for edge in (x + inset, x + w - inset - 6):
                f.block(edge, y + i * 2 + 3, 6, 2, ICE)
                f.block(edge, y + i * 2 + 4, 6, 2, SNOW)
        inset = (w - 6) * (steps - 1) // (2 * steps)
        f.block(x + inset, y + steps * 2 + 2, w - inset * 2, 2, SNOW)
    f.box(x, y - 1, w, 3, TIMBER)


def chimney(f, x, y, snowy):
    f.box(x, y, 7, 17, SLATE)
    f.block(x + 1, y + 1, 2, 15, STEEL)
    f.box(x - 1, y + 14, 9, 4, SNOW if snowy else MIST)


def opening(f, x, y, snowy, lit):
    for edge in (x - 3, x + 12):
        f.box(edge, y, 3, 10, SCARLET if snowy else PINE)
    f.window(x, y, lit)
    f.block(x - 1, y - 1, 14, 1, INK)
    f.block(x, y - 1, 12, 1, ICE if snowy else CREAM)


def ground(f, snowy, grand):
    w = f.width
    wall(f, 2, 2, w - 4, 26, snowy)
    f.box(0, 0, w, 5, SLATE)
    f.block(1, 3, w - 2, 1, ICE if snowy else MIST)
    left = 26 if grand else 32
    for x in (4, 64) if grand else (9, 57):
        opening(f, x, 11, snowy, x < 30)
    for x in (left - 5, w - left + 1):
        f.box(x, 2, 4, 25, TIMBER)
        f.box(x - 1, 2, 6, 7, STEEL)
        f.box(x - 1, 15, 5, 6, AMBER)
    f.box(left - 2, 1, w - left * 2 + 4, 24, NIGHT)
    f.door(left, 3, SCARLET if snowy else PINE)
    if grand:
        f.door(left + 14, 3, SCARLET if snowy else PINE)
    f.box(left - 3, 0, w - left * 2 + 6, 3, MIST)


def lodge(snowy):
    f = Front(78, 56)
    ground(f, snowy, False)
    chimney(f, 58 if snowy else 10, 30, snowy)
    roof(f, 0, 25, 78, 9 if snowy else 6, snowy)
    wall(f, 27, 24, 24, 22, not snowy)
    opening(f, 33, 34, snowy, True)
    roof(f, 24, 44, 30, 4, snowy)
    f.box(28, 23, 22, 10, TIMBER)
    save(f, "SkiLodge" if snowy else "CountryHouse")


def hotel(snowy):
    f = Front(78, 84)
    chimney(f, 7, 53 if snowy else 46, snowy)
    wall(f, 3, 17, 72, 43, not snowy)
    ground(f, snowy, False)
    roof(f, 0, 56, 78, 9 if snowy else 5, snowy)
    for x in (9, 57):
        opening(f, x, 31, snowy, x > 40)
        opening(f, x, 45, snowy, True)
        balcony(f, x - 7, 23, 26, snowy)
        if snowy:
            balcony(f, x - 7, 38, 26, snowy)
    wall(f, 26, 24, 26, 49, snowy)
    opening(f, 33, 45, snowy, False)
    opening(f, 33, 61, snowy, True)
    balcony(f, 24, 37, 30, snowy)
    roof(f, 22, 70, 34, 5, snowy)
    f.box(27, 23, 24, 13, TIMBER)
    save(f, "SkiHotel" if snowy else "CountryHotel")


def grand_hotel(snowy):
    f = Front(80, 108)
    wall(f, 3, 12, 74, 67, snowy)
    ground(f, snowy, True)
    if snowy:
        chimney(f, 60, 82, True)
        roof(f, 0, 81, 80, 11, True)
        for x in (1, 61):
            wall(f, x, 24, 18, 59, False)
            balcony(f, x - 1, 23, 20, True)
    else:
        roof(f, 0, 71, 80, 5, False)
        wall(f, 1, 24, 18, 70, True)
        roof(f, 0, 90, 22, 7, False)
        f.box(5, 84, 10, 5, PINE)
        f.block(7, 86, 6, 2, HONEY)
        wall(f, 61, 24, 18, 60, True)
        roof(f, 58, 83, 22, 3, False)
        chimney(f, 48, 73, False)
    for y in (31, 45, 59, 72):
        for x in (4, 64):
            opening(f, x, y, snowy, (y + x // 4) % 3 != 0)
    for y in (31, 45, 59):
        for x in (24, 44):
            opening(f, x, y, snowy, (x + y) % 3 != 1)
        if snowy:
            balcony(f, 19, y - 7, 42, True)
        else:
            balcony(f, 0, y - 7, 80, False)
            for x in (2, 22, 42, 62):
                f.box(x, y - 6, 16, 4, PINE)
                for k in range(1, 14, 3):
                    f.block(x + k, y - 3, 2, 2, LEAF)
                    f.dot(x + k + 1, y - 2, CORAL if k % 2 else CREAM)
    if snowy:
        wall(f, 24, 70, 32, 15, False)
        roof(f, 21, 83, 38, 6, True)
        for x in (19, 57):
            f.box(x, 25, 4, 56, TIMBER)
    else:
        wall(f, 27, 70, 26, 13, True)
        roof(f, 24, 81, 32, 4, False)
    save(f, "SkiGrandHotel" if snowy else "CountryGrandHotel")


def lookout():
    f = Front(64, 30)
    for x in (4, 18, 43, 56):
        f.box(x, 0, 4, 15, TIMBER)
    f.box(0, 9, 64, 6, CEDAR)
    f.block(1, 13, 62, 1, SAND)
    balcony(f, 1, 13, 29, False)
    balcony(f, 47, 13, 16, False)
    f.box(43, 14, 4, 10, SLATE)
    f.box(38, 21, 14, 6, STEEL)
    f.box(49, 20, 5, 8, ICE)
    f.block(40, 25, 9, 1, CREAM)
    f.box(36, 22, 4, 4, NIGHT)
    save(f, "SummitDeck")
    f = Front(32, 34)
    for x in (3, 25):
        f.box(x, 0, 4, 21, CEDAR)
    f.box(2, 17, 28, 5, TIMBER)
    roof(f, 0, 21, 32, 5, False)
    save(f, "SummitShelter")
    f = Front(20, 33)
    f.box(1, 0, 3, 33, MIST)
    f.box(3, 20, 17, 12, SCARLET)
    f.block(4, 27, 15, 4, CORAL)
    f.block(4, 23, 6, 3, CREAM)
    save(f, "SummitFlag")


if __name__ == "__main__":
    for snow in (False, True):
        lodge(snow)
        hotel(snow)
        grand_hotel(snow)
    lookout()

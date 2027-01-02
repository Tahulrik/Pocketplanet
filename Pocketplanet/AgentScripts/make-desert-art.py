"""Layered sandstone, cactus terraces and adobe mountain lodges."""
from random import Random
from blockwork import Front, INK, AMBER, CREAM, NIGHT, art

PLUM = (91, 48, 65)
ROSE = (152, 65, 62)
RUST = (191, 81, 52)
OCHRE = (223, 119, 62)
APRICOT = (247, 158, 85)
GOLD = (255, 195, 110)
SAND = (255, 225, 160)
AQUA = (59, 174, 170)
TEAL = (36, 104, 119)
JADE = (56, 141, 91)
LIME = (150, 203, 98)
ROOT = "Graphics/Blockwork/"


def cactus(f, x, y, h):
    f.box(x - 2, y, 5, h, JADE)
    f.block(x - 1, y + 1, 1, h - 2, LIME)
    for side, offset in [(-1, h // 3), (1, h // 2)]:
        f.block(x - 6 if side < 0 else x + 2, y + offset, 5, 4, INK)
        arm = x - 6 if side < 0 else x + 3
        f.box(arm, y + offset, 4, 7, JADE)
        f.block(arm + 1, y + offset + 1, 1, 5, LIME)
        f.block(x - 4 if side < 0 else x + 1, y + offset + 1, 4, 2, JADE)
    f.block(x - 1, y + h, 3, 2, (244, 79, 89))


def mesa(f, left, right, top, rng):
    width = right - left
    cap = rng.choice((GOLD, APRICOT, SAND))
    bands = [OCHRE, RUST, ROSE, PLUM]
    offset = rng.randrange(5)
    for y in range(top):
        ledge = (y + offset) % 17
        tone = 1 if ledge in (0, 1, 6, 7, 8) else 0
        f.block(left, y, width, 1, PLUM)
        f.block(left + 1, y, width - 3, 1, bands[tone + 1])
        f.block(left + 2, y, width // 2, 1, bands[tone])
        f.block(left + 2, y, 2, 1, APRICOT)
        f.block(right - width // 4, y, width // 4 - 1, 1, bands[tone + 2])
    for _ in range(width // 6):
        x = rng.randint(left + 2, right - 4)
        y = rng.randrange(1, top - 4)
        f.block(x, y, 2, rng.randrange(1, 4), ROSE if x > left + width // 2 else APRICOT)
    f.box(left - 1, top - 6, width + 2, 6, OCHRE, PLUM)
    f.block(left, top - 2, width, 2, cap)
    f.block(left + 1, top - 3, width // 2, 1, GOLD)


def canyon(variant):
    rng = Random(23 + variant)
    f = Front(160, 88)
    mesa(f, 57, 103, 88, rng)
    for x, depth in ((47, 76), (93, 73), (33, 59), (107, 57), (17, 40), (123, 38), (1, 19), (138, 19)):
        mesa(f, x, x + 21, depth + rng.randrange(-3, 6), rng)
    for x, w, top in [(66, 21, 65), (86, 27, 47), (42, 30, 36), (66, 36, 22)]:
        start = x + rng.randrange(-6, 6)
        mesa(f, start, start + w, top + rng.randrange(-6, 7), rng)
    for x, w, top in [[(23, 12, 57), (111, 12, 68)], [(38, 13, 69), (123, 11, 51)],
                      [(33, 11, 74), (117, 12, 59)]][variant]:
        mesa(f, x, x + w, top, rng)
    for x, w in [(8, 24), (28, 22), (102, 23), (124, 28)]:
        top = rng.randrange(13, 25)
        mesa(f, x, x + w, top, rng)
        cactus(f, x + w // 2, top - 1, rng.randrange(12, 17))
    for x in range(0, 157, 17):
        mesa(f, x, x + 18, rng.randrange(7, 13), rng)
    rows = [b"".join((bytes(color) + bytes([255]) if color else bytes(4)) * 4 for color in row) for row in f.rows]
    art.save(f"Graphics/Nature/Mountain_Desert_0{variant + 1}.png", [row for row in rows for _ in range(4)],
             "Graphics/Nature/Mountain_Green_01.png")


def save(f, key):
    f.save(ROOT + key + ".png", ROOT + "SkiLodge.png")


def adobe(f, x, y, width, height):
    f.box(x, y, width, height, GOLD)
    f.block(x + 1, y + 1, 3, height - 2, SAND)
    f.block(x + width - 5, y + 1, 4, height - 2, OCHRE)
    f.box(x - 1, y + height - 5, width + 2, 5, RUST)
    f.block(x, y + height - 2, width, 1, CREAM)
    for column in range(x + 3, x + width - 2, 5):
        f.block(column, y + height - 6, 2, 2, PLUM)
    for column in (x, x + width - 5):
        f.box(column, y + height - 1, 5, 4, APRICOT)


def shade(f, x, y, width):
    f.box(x, y, width, 5, TEAL)
    for col in range(x + 1, x + width - 2, 4):
        f.block(col, y + 1, 2, 3, AQUA)
    f.block(x + 1, y + 3, width - 2, 1, (143, 226, 199))


def wind_tower(f, x, y):
    adobe(f, x, y, 14, 23)
    for i in range(3):
        f.box(x + 2 + i * 4, y + 6, 3, 10, NIGHT)
    f.block(x + 1, y + 3, 12, 2, TEAL)


def lodge(level):
    grand = level == 3
    w = 80 if grand else 78
    f = Front(w, [56, 84, 108][level - 1])
    if grand:
        adobe(f, 4, 20, 72, 62)
        for x in (1, 61):
            adobe(f, x, 20, 18, 69)
        for x in (26, 40):
            wind_tower(f, x, 82)
        for x in (3, 62):
            shade(f, x - 2, 85, 20)
        adobe(f, 26, 62, 28, 21)
        shade(f, 21, 82, 38)
        for x in (1, 60):
            shade(f, x, 55, 19)
    elif level == 2:
        adobe(f, 3, 20, 72, 42)
        adobe(f, 25, 20, 28, 61)
        wind_tower(f, 7, 51)
    else:
        adobe(f, 25, 20, 28, 33)
    adobe(f, 1, 1, w - 2, 28)
    f.box(0, 0, w, 4, ROSE)
    for y in ([11], [11, 31, 45, 61], [11, 31, 45, 59, 72])[level - 1]:
        bays = (4, 64) if grand else (9, 57)
        if grand and y not in (11, 72):
            bays = (4, 24, 44, 64)
        if level == 2 and y == 45:
            bays = (9, 33, 57)
        if y == 61:
            bays = (33,)
        for x in bays:
            f.window(x, y, (x + y) % 3 != 1)
            f.box(x - 1, y - 3, 14, 3, TEAL)
            if y == 11:
                shade(f, x - 3, 21, 18)
    if level == 1:
        f.window(33, 34, True)
    door = 26 if grand else 32
    f.door(door, 3, TEAL)
    if grand:
        f.door(door + 14, 3, TEAL)
    for x in (door - 6, w - door + 1):
        f.box(x, 12, 5, 7, AMBER)
    shade(f, door - 4, 23 if grand else 40 if level == 2 else 44, w - 2 * door + 8)
    f.box(door - 2, 0, w - 2 * door + 4, 3, SAND)
    save(f, ["DesertLodge", "DesertHotel", "DesertGrandHotel"][level - 1])


if __name__ == "__main__":
    for i in range(3):
        canyon(i)
        lodge(i + 1)
    f = Front(20, 32)
    cactus(f, 10, 0, 28)
    save(f, "ResortCactus")
    f = Front(34, 31)
    for x in (2, 28):
        f.box(x, 0, 4, 25, ROSE)
    shade(f, 0, 20, 34)
    shade(f, 5, 24, 24)
    f.box(11, 27, 12, 4, TEAL)
    save(f, "DesertCanopy")

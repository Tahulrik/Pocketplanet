"""Upper-floor trim and roofs for apartments and towers. All coordinates start at the street."""
from blockwork import Front, INK, SLATE, NIGHT, STEEL, MIST, AMBER, CREAM, art

CUT = (0, 2, 3, 1, 2)
TEAL = (50, 147, 149)
BRICK = (177, 64, 59)


SKY = object()
LEAF = (73, 156, 100)
GREEN = (40, 104, 85)
GOLD = (190, 118, 51)
BLUE = (100, 186, 212)


def ledge(f, x, y, w, fill, shine=CREAM):
    f.box(x, y, w, 4, fill)
    f.block(x + 1, y + 2, w - 2, 1, shine)


def garden(f, x, y):
    for i, size in enumerate((5, 9, 7)):
        left = x + 5 * i
        f.box(left, y, 7, size, GREEN)
        f.block(left + 1, y + size - 3, 5, 2, LEAF)
    ledge(f, x - 1, y - 2, 19, BRICK)


def tank(f, x, y):
    for leg in (x + 3, x + 13):
        f.box(leg, y, 3, 6, STEEL)
    f.round(x, y + 4, 19, 8, ((239, 167, 96), (180, 95, 62), (123, 66, 55)))
    for h in (5, 10):
        f.block(x, y + h, 19, 1, NIGHT)
    f.box(x - 1, y + 11, 21, 3, SLATE)
    f.box(x + 4, y + 13, 11, 3, STEEL)


def crown(f, look, base):
    w, c = f.width, f.width // 2
    if look == 1:
        ledge(f, 0, base, w, BRICK)
        tank(f, w - 26, base + 1)
        for x in (4, 15):
            f.box(x, base + 3, 7, 8, BRICK)
            ledge(f, x - 1, base + 9, 9, NIGHT, STEEL)
    elif look == 2:
        ledge(f, 1, base, w - 2, TEAL)
        garden(f, 5, base + 4)
        garden(f, w - 22, base + 4)
        for x in (6, 24):
            f.box(x, base + 3, 3, 11, MIST)
        ledge(f, 2, base + 13, 30, TEAL)
    elif look == 3:
        for i in range(5):
            inset = 4 + (c - 9) * i // 4
            ledge(f, inset, base + 3 * i, w - 2 * inset, GOLD, AMBER)
        for x in (c - 5, c, c + 5):
            f.box(x - 1, base, 3, 17 if x == c else 12, CREAM)
    elif look == 4:
        ledge(f, 0, base, w, NIGHT, BLUE)
        for i in range(6):
            x = 5 + (w - 10) * i // 6
            f.box(x, base + 2, (w - 10) // 6 + 2, 5 + i * 2, SLATE)
            f.block(x + 1, base + 5 + i * 2, (w - 10) // 6, 1, BLUE)
    else:
        for x in (1, w - 21):
            for i in range(4):
                ledge(f, x + 2 * i, base + 3 * i, 20 - 4 * i, NIGHT, (218, 136, 158))
            f.box(x + 8, base + 12, 4, 5, AMBER)
        ledge(f, 23 if w < 70 else 41, base, w - (44 if w < 70 else 62), SLATE)
        if w >= 70:
            ledge(f, 20, base, 17, SLATE)


def cut_edges(f, y, left, right, shade):
    for x, depth in ((0, left), (f.width - right, right)):
        f.block(x, y, depth, 15, SKY)
    for x in (left, f.width - right - 2):
        f.block(x, y, 2, 15, INK)
        f.block(x + 1, y + 1, 1, 13, shade)


def accents(f, look, count):
    w = f.width
    narrow = w < 70
    seam = 19 if narrow else 37
    for i in range(count):
        y = 28 + i * 15
        if look == 1:
            left = 0 if i % 2 else w - 22
            ledge(f, left, y - 4, 22, NIGHT, MIST)
            for x in range(left + 1, left + 21, 4):
                f.block(x, y, 1, 3, INK)
            f.block(left, y + 3, 22, 1, NIGHT)
            f.box(seam, y - 4, 4, 15, BRICK)
        elif look == 2:
            depth = 3 if i < 2 else 4
            cut_edges(f, y - 4, depth, depth, TEAL)
            ledge(f, 0, y - 4, w, TEAL)
            for x in (0, w - 18):
                f.block(x, y, 18, 2, MIST)
                f.block(x, y + 2, 18, 1, INK)
        elif look == 3:
            inset = min(4, i)
            cut_edges(f, y - 4, inset, inset, GOLD)
            for x in range(19 if narrow else 20, w - 10, 17):
                f.box(x, y - 4, 4, 16, GOLD)
                f.block(x + 1, y - 4, 1, 16, AMBER)
            if i % 3 == 0:
                ledge(f, 0, y - 4, w, GOLD, AMBER)
        elif look == 4:
            depth = 3 if i < 2 else 4
            cut_edges(f, y - 4, depth if i % 2 else 0, 0 if i % 2 else depth, BLUE)
            ledge(f, depth if i % 2 else 0, y - 4, w - depth, NIGHT, BLUE)
            for x in range(19 if narrow else 20, w - 10, 17):
                f.block(x, y, 4, 11, NIGHT)
                f.block(x, y + 1, 1, 9, BLUE)
        else:
            f.block(seam, y - 4, 4, 15, SKY if i >= 2 else NIGHT)
            for x in (seam - 1, seam + 4):
                f.block(x, y - 4, 1, 15, INK)
            if i % 3 == 0:
                f.box(seam - 1, y - 4, 6, 12, SLATE)
                f.block(seam, y, 4, 5, MIST)
                ledge(f, seam - 4, y - 4, 12, SLATE)
            for x in (1, w - 21):
                ledge(f, x, y - 4, 20, SLATE, MIST)


def finish(rows, look, floors):
    cut = CUT[look - 1]
    result = art.drop_floors(rows, 265, cut * art.FLOOR)
    width = len(rows[0]) // 4
    overlay = Front(width // 10, len(result) // 10)
    base = overlay.height - 17
    accents(overlay, look, floors - cut)
    crown(overlay, look, base)
    for i, row in enumerate(overlay.rows):
        start = len(result) - (overlay.height - i) * 10
        if not any(row) and i >= 17:
            continue
        for line in range(start, start + 10):
            data = bytearray(width * 4) if i < 17 else bytearray(result[line])
            for x, colour in enumerate(row):
                if colour is SKY:
                    data[x*40:x*40+40] = bytes(40)
                elif colour:
                    data[x*40:x*40+40] = (bytes(colour) + b"\xff") * 10
            result[line] = bytes(data)
    result[0] = bytes(width * 4)
    return result


def draw():
    source = "../AgentScripts/Sources/Homes/"
    for look in range(1, 6):
        flats = art.read(f"{source}Apartment{look}.png")
        tower = art.read(f"{source}Highrise{look}.png")
        plots = "Resources/HomeFronts/"
        for key, rows, floors in (
                (art.FRONTS + "Apartment", flats, 7), (art.FRONTS + "Highrise", tower, 14),
                (plots + "Tower_Small_", art.taller(flats), 14),
                (plots + "Flats_Medium_", art.shorter(tower), 7),
                (plots + "Flats_Wide_", art.shorter(art.wide_block(tower)), 7),
                (plots + "Tower_Wide_", art.wide_block(tower), 14)):
            path = f"{key}{look}.png"
            art.save(path, finish(rows, look, floors), path)

    for name in ("Apartment", "Highrise", "FlatsMedium", "FlatsWide", "TowerSmall", "TowerWide"):
        path = art.BOARDS + name
        boards = art.read(path + ".png")
        for cut in sorted(set(CUT) - {0}):
            reduced = art.drop_floors(boards, 265 // art.BOARD_SCALE, cut * art.FLOOR // art.BOARD_SCALE)
            art.save(f"{path}Less{cut}.png", reduced, path + ".png")


if __name__ == "__main__":
    draw()

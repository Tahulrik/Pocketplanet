"""Upper-floor trim and roofs for apartments and towers. All coordinates start at the street."""
from blockwork import Front, INK, SLATE, NIGHT, STEEL, MIST, AMBER, CREAM, art

CUT = (0, 2, 3, 1, 2)
TEAL = (50, 147, 149)
BRICK = (177, 64, 59)


def crown(f, look, base):
    w, c = f.width, f.width // 2
    f.box(0, base, w, 4, SLATE)
    f.block(1, base + 2, w - 2, 1, MIST)
    y = base + 3
    if look == 1:
        f.box(5, y, w - 10, 5, BRICK)
        for x in range(6, w - 9, 7):
            f.box(x, y + 4, 5, 4, (220, 122, 79))
        f.box(w - 18, y + 4, 7, 9, NIGHT)
        f.box(w - 19, y + 10, 9, 3, STEEL)
    elif look == 2:
        for i in range(4):
            inset = 2 + i * 5
            f.box(inset, y + i * 2, w - inset * 2, 4, TEAL)
        f.box(c - 7, y + 3, 15, 8, CREAM)
        f.box(c - 3, y + 5, 7, 4, NIGHT)
    elif look == 3:
        for x in (8, w - 19):
            f.box(x, y, 11, 6, STEEL)
            f.block(x + 2, y + 2, 7, 1, NIGHT)
        f.box(c - 9, y, 18, 12, (177, 100, 58))
        for x in range(c - 7, c + 8, 4):
            f.block(x, y + 1, 1, 10, AMBER)
        f.box(c - 11, y + 9, 22, 4, MIST)
    elif look == 4:
        f.box(6, y, w - 12, 4, STEEL)
        f.box(10, y + 3, w - 20, 4, NIGHT)
        f.box(c - 8, y + 6, 16, 4, MIST)
        f.box(c - 2, y + 9, 4, 5, AMBER)
    else:
        for x in (4, w - 23):
            f.box(x, y, 19, 9, NIGHT)
            f.box(x + 3, y + 8, 13, 4, (191, 117, 122))
            for k in (3, 7, 11, 15):
                f.block(x + k, y + 2, 2, 4, AMBER)
        f.box(c - 6, y, 12, 4, STEEL)


def accents(f, look, count):
    w = f.width
    for i in range(count):
        y = 28 + i * 15
        if look == 1:
            f.box(2 if i % 2 else w - 22, y - 4, 20, 4, CREAM)
        elif look == 2:
            f.box(1, y - 4, w - 2, 4, TEAL)
            for x in (2, w - 5):
                f.block(x, y, 3, 11, CREAM)
        elif look == 3:
            for x in (2, w - 5):
                f.block(x, y - 3, 3, 15, (173, 94, 55))
            if i % 3 == 0:
                f.box(0, y - 4, w, 4, AMBER)
        elif look == 4:
            for x in (1, w - 5):
                f.box(x, y - 4, 4, 16, MIST)
            if i % 2:
                f.box(0, y - 4, w, 3, NIGHT)
        elif i % 2 == 0:
            for x in (0, w - 22):
                f.box(x, y - 4, 22, 4, SLATE)
                f.block(x + 2, y - 2, 18, 1, MIST)


def finish(rows, look, floors):
    cut = CUT[look - 1]
    result = art.drop_floors(rows, 265, cut * art.FLOOR)
    width = len(rows[0]) // 4
    overlay = Front(width // 10, len(result) // 10)
    base = overlay.height - 17
    crown(overlay, look, base)
    accents(overlay, look, floors - cut)
    for i, row in enumerate(overlay.rows):
        start = len(result) - (overlay.height - i) * 10
        if not any(row) and i >= 17:
            continue
        for line in range(start, start + 10):
            data = bytearray(width * 4) if i < 17 else bytearray(result[line])
            for x, colour in enumerate(row):
                if colour:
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

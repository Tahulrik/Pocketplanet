"""Two-storey starters on the same three plots as their future apartment blocks."""
from blockwork import Front, INK, SLATE, NIGHT, MIST, STEEL, CREAM, AMBER, art

# Walls, shade, roof and roof highlight.
PALETTES = [
    ((244, 164, 111), (199, 98, 68), (167, 60, 53), (237, 98, 69)),
    ((236, 196, 128), (185, 128, 79), (38, 101, 124), (65, 155, 157)),
    ((240, 161, 156), (187, 98, 109), (100, 72, 131), (150, 103, 167)),
    ((142, 207, 175), (67, 144, 126), (39, 90, 110), (74, 145, 156))
]


def roof(f, look, colour, light):
    w = f.width
    f.box(0, 38, w, 4, colour)
    f.block(1, 40, w - 2, 1, light)
    if look == 2:
        f.box(4, 41, w - 8, 4, colour)
        f.block(5, 43, w - 10, 1, light)
        f.box(w - 18, 44, 9, 3, STEEL)
        return
    if look == 4:
        for step in range(5):
            for centre in (14, w - 14):
                half = 14 - 2 * step
                f.box(centre - half, 39 + step * 2, half * 2, 4, light)
        for centre in (14, w - 14):
            f.box(centre - 4, 41, 8, 5, NIGHT)
            f.block(centre - 2, 43, 4, 1, STEEL)
        return
    for step in range(4):
        inset = 2 + step * (5 if look == 1 else 2)
        f.box(inset, 41 + step * 2, w - inset * 2, 3, colour)
        f.block(inset + 1, 42 + step * 2, w - inset * 2 - 2, 1, light if step % 2 else colour)
    if look == 1:
        f.box(w - 14, 43, 6, 6, SLATE)
        f.box(w - 15, 48, 8, 3, MIST)
    else:
        f.box(3, 37, 20, 12, light)
        f.box(5, 48, 16, 3, colour)
        f.box(7, 40, 12, 6, NIGHT)
        for x in (9, 14):
            f.block(x, 42, 3, 3, AMBER)


def trim(f, bays, door, look, tile):
    if look == 1:
        for x in bays:
            for y in (8, 26):
                f.box(x - 3, y, 3, 10, tile)
                f.box(x + 12, y, 3, 10, tile)
    elif look == 2:
        for x in bays:
            f.box(x - 2, 20, 16, 4, SLATE)
            f.block(x - 1, 22, 14, 1, MIST)
            for rail in range(x - 1, x + 14, 3):
                f.block(rail, 23, 1, 3, INK)
            f.block(x - 2, 25, 16, 1, INK)
    elif look == 3:
        for x in bays:
            f.box(x - 1, 4, 14, 4, tile)
            for i in range(4):
                f.block(x + 3*i, 7, 3, 1, (55, 128, 99))
                f.dot(x + 3*i + 1, 7, CREAM if i % 2 else AMBER)
    else:
        for x in (door - 3, door + 14):
            f.box(x, 3, 3, 20, CREAM)
        for step in range(3):
            f.box(door - 5 + 2*step, 22 + 2*step, 24 - 4*step, 3, tile)


def board(f, x, y, w, h):
    for row in (3, h - 5):
        f.box(x - 1, y + row, w + 2, 3, (146, 97, 63))
        f.dot(x + 1, y + row + 1, MIST)
    for i in range(0, h, 2):
        f.box(x + i * (w - 4) // h, y + i, 5, 4, (188, 136, 83))


def starter(look, plot):
    w = 60 + plot * 17
    door = 40 if plot == 2 else 23
    bays = ((7, 41), (7, 41, 58), (7, 24, 58, 75))[plot]
    wall, shade, tile, shine = PALETTES[look - 1]
    f, boards = Front(w, 51), Front(w, 51)
    f.box(1, 1, w - 2, 38, wall)
    f.block(2, 2, 2, 36, CREAM)
    f.block(w - 6, 2, 4, 36, shade)
    f.box(0, 0, w, 4, SLATE)
    f.block(1, 2, w - 2, 1, STEEL)
    f.block(2, 36, w - 4, 2, shade)
    f.block(2, 21, w - 4, 2, shade)
    f.block(2, 23, w - 4, 1, CREAM)
    for y in (8, 26):
        for i, x in enumerate(bays):
            f.block(x - 1, y - 2, 14, 13, shade)
            f.window(x, y, (i + look + y // 10) % 3 == 0)
            f.block(x - 1, y - 1, 14, 1, CREAM)
            board(boards, x, y, 12, 10)
    f.door(door, 3, tile)
    f.box(door - 2, 22, 18, 3, shine)
    f.box(door - 1, 0, 16, 3, MIST)
    f.box(door + 4, 28, 6, 4, tile)
    f.block(door + 5, 30, 4, 1, AMBER)
    board(boards, door, 3, 14, 20)
    trim(f, bays, door, look, tile)
    roof(f, look, tile, shine)
    size = ("", "Medium", "Wide")[plot]
    key = f"Resources/HomeFronts/House_{size}_{look}" if plot else f"Graphics/Blockwork/Townhouse{look}"
    f.save(key + ".png", key + ".png")
    if look in (1, 3):
        name = "Townhouse" if look == 1 else "Cottage"
        path = f"Resources/Abandoned/{name}{size}.png"
        pixels = [b"".join((bytes(col) + b"\xff" if col else bytes(4)) * 2 for col in row) for row in boards.rows]
        art.save(path, [row for row in pixels for _ in range(2)], path)


def draw():
    for plot in range(3):
        for look in range(1, 5):
            starter(look, plot)


if __name__ == "__main__":
    draw()

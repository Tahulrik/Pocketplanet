from blockwork import *

BRICK, RED, SCARLET = (153, 55, 55), (202, 62, 53), (244, 99, 60)
COPPER, JADE, MINT = (28, 102, 102), (33, 155, 140), (109, 215, 187)
STONE, IVORY, WHITE = (176, 154, 126), (249, 222, 169), (250, 245, 219)
NAVY, BLUE, SKY = (41, 69, 118), (55, 111, 168), (140, 191, 224)
OLIVE, KHAKI, MOSS = (113, 127, 75), (171, 177, 108), (74, 88, 59)
GOLD, BRONZE = (255, 202, 66), (195, 110, 30)

def beam(f, x, y, w, colour):
    f.box(x, y, w, 4, colour)
    f.block(x+1, y+2, w-2, 1, CREAM if colour == IVORY else MIST)

def steps(f, x, y, half, rise, colour, light):
    for i in range(half // rise):
        w = half - i*rise
        f.block(x-w, y+2*i, w*2, 3, INK)
        f.block(x-w+1, y+2*i+1, w*2-2, 2, colour)
        f.block(x-w+1, y+2*i+1, w, 1, light)

def windows(f, y, *bays):
    for i, x in enumerate(bays):
        f.window(x, y, (i + y // 15) % 3 == 0)
        f.block(x, y - 1, 12, 1, INK)


def engine_house(f, tier):
    roof = (26, 44, 59)[tier - 1]
    if tier > 1:
        f.box(24, 23, 91, roof - 24, RED)
        masonry(f, 24, 23, 91, roof - 24)
        windows(f, 28, 30, 72, 87, 102)
        if tier == 3:
            beam(f, 24, 39, 92, BRICK)
            windows(f, 43, 30, 45, 60, 75, 90)
            f.box(105, 43, 8, 11, BRICK)
            for y in range(45, 53, 3):
                f.block(107, y, 4, 1, IVORY)
        beam(f, 23, roof - 4, 94, IVORY)
    else:
        steps(f, 53, 25, 15, 3, BRICK, SCARLET)

    centre = f.width // 2
    f.box(centre - 12, 23, 24, 17, BRICK)
    beam(f, centre - 13, 38, 26, IVORY)
    for edge in (0, f.width - 4):
        f.box(edge, 3, 4, 22, BRICK)
        for y in (5, 11, 17, 23):
            f.block(edge + 1, y, 2, 2, IVORY)
    bell_tower(f, roof - 2)


def bell_tower(f, y):
    f.box(1, 23, 23, y + 16, RED)
    masonry(f, 1, 23, 23, y + 16)
    for x in (2, 20):
        f.box(x, 24, 4, y + 14, BRICK)
        for row in range(26, y + 15, 6):
            f.block(x + 1, row, 2, 2, IVORY)
    for x in (7, 11, 15):
        f.box(x, 27, 3, y - 14, NIGHT)
    for step in range(32, y + 10, 10):
        f.block(6, step, 14, 2, BRICK)
    beam(f, 0, y + 13, 26, IVORY)
    f.box(1, y + 16, 23, 23, BRICK)
    f.box(4, y + 17, 17, 20, NIGHT)
    f.block(11, y + 29, 3, 7, BRONZE)
    f.box(10, y + 18, 5, 5, GOLD)
    for i, half in enumerate((7, 7, 5, 4, 4, 4, 4, 4, 4, 3, 2)):
        f.block(13 - half, y + 21 + i, half * 2, 1, BRONZE)
        f.block(13 - half, y + 21 + i, half + 1, 1, GOLD)
        f.dot(14 - half, y + 21 + i, CREAM)
    f.block(6, y + 22, 14, 1, PALE)
    beam(f, 0, y + 35, 26, IVORY)
    steps(f, 13, y + 39, 13, 2, COPPER, JADE)
    f.box(11, y + 48, 4, 4, GOLD)


def clock(f, centre, y):
    for i, half in enumerate((5, 7, 8, 9, 10, 10, 10, 10, 10, 10, 10, 10, 10, 9, 8, 7, 5)):
        f.block(centre - half, y + i, half * 2, 1, GOLD)
        f.block(centre - half + 1, y + i, half * 2 - 2, 1, CREAM)
    for x, row in ((-1, 1), (-1, 14), (-9, 7), (7, 7)):
        f.block(centre + x, y + row, 2, 2, BRONZE)
    f.block(centre - 1, y + 7, 2, 7, INK)
    f.block(centre, y + 7, 6, 2, INK)


def precinct(f, tier):
    c = f.width // 2
    roof = (26, 44, 59)[tier - 1]
    if tier > 1:
        f.box(1, 23, f.width - 2, roof - 23, NAVY)
        windows(f, 28, 6, 23, 85, 102)
        if tier == 3:
            windows(f, 43, 6, 23, 46, 62, 85, 102)
            f.box(c - 15, 58, 30, 16, NAVY)
            windows(f, 58, 46, 62)
            beam(f, c - 16, 70, 32, IVORY)
        for x in (1, 38, 77, f.width - 6):
            f.box(x, 3, 5, roof - 5, IVORY)
            f.block(x + 1, 4, 1, roof - 6, WHITE)
            for y in (3, roof - 7):
                beam(f, x - 1, y, 7, STONE)
        beam(f, 0, roof - 4, f.width, IVORY)
        for x in (6, 85):
            for i in range(0, 29, 4):
                f.block(x + i, roof - 5, 2, 1, GOLD)
    f.box(c - 14, 23, 28, 18, NAVY)
    beam(f, c - 16, 38, 32, IVORY)
    if tier == 1:
        for x in (2, 23, 45, 66):
            f.box(x, 3, 4, 29, IVORY)
            f.block(x + 1, 4, 1, 26, WHITE)
        for x in (0, 50):
            beam(f, x, 30, 22, IVORY)
            f.box(x + 1, 24, 20, 6, NAVY)
            for dx in (4, 10, 16):
                f.block(x + dx, 26, 2, 2, GOLD)
        for i in range(12):
            half = 36 - i * 3
            f.box(c - half, 33 + i * 3, 2 * half, 6, NAVY)
            f.block(c - half + 1, 37 + i * 3, 2 * half - 2, 1, IVORY)
        f.box(c - 12, 39, 24, 22, NAVY)
        clock(f, c, 42)
    else:
        base = 44 if tier == 2 else 74
        f.box(c - 15, base - 2, 30, 23, NAVY)
        for x in (c - 15, c + 11):
            f.box(x, base, 4, 21, IVORY)
        clock(f, c, base + 2)
        beam(f, c - 16, base + 19, 32, IVORY)
        steps(f, c, base + 22, 16, 2, NAVY, BLUE)
        f.box(c - 2, base + 36, 4, 6, GOLD)


def infirmary(f, tier):
    c = f.width // 2
    low, high = ((26, 44), (44, 74), (59, 104))[tier - 1]
    right = f.width - 2
    if tier > 1:
        f.box(3, 22, c, low - 22, WHITE)
        for y in range(28, low - 6, 15):
            windows(f, y, 10, 26)
            beam(f, 0, y + 12, c, JADE)
    f.box(c + 10, 23, right - c - 10, high - 24, WHITE)
    for y in range(28, high - 6, 15):
        f.block(c + 12, y, right - c - 13, 10, COPPER)
        windows(f, y, *((57,) if tier == 1 else (79, 95, 111)))
        beam(f, c + 8, y + 12, f.width - c - 8, JADE)
    shaft = c - 7 if tier == 1 else c - 8
    f.box(shaft, 24, 21, high - 10, WHITE)
    for x in range(shaft + 3, shaft + 18, 5):
        f.box(x, 39, 5, high - 27, COPPER)
        f.block(x + 1, 40, 2, high - 29, MINT)
    beam(f, shaft - 1, high + 11, 23, JADE)
    beam(f, shaft + 3, high + 14, 15, COPPER)
    f.box(c - 15, 22, 30, 20, WHITE)
    beam(f, c - 18, 23, 36, COPPER)
    beam(f, c - 16, 41, 32, JADE)
    if tier == 1:
        beam(f, 1, 25, 23, MINT)
        f.box(6, 29, 12, 5, STEEL)
        f.block(8, 31, 8, 1, NIGHT)
    else:
        for x in (44, 49):
            f.box(x, 27, 4, low - 32, MINT)
    for y in range(48, high + 6, 15):
        f.block(shaft + 2, y, 17, 2, JADE)
        f.block(shaft + 2, y + 2, 17, 1, MINT)
    for x in (1, f.width - 6):
        f.box(x, 3, 5, 20, COPPER)
        f.block(x + 1, 5, 2, 17, MINT)


def watch(f, x, y):
    f.box(x-5,y,10,23,MOSS)
    for i in range(3,19,4):
        f.block(x-4,y+i,8,2,OLIVE)
    f.box(x-6,y+18,12,11,KHAKI)
    f.box(x-5,y+20,10,7,NIGHT)
    f.block(x-4,y+22,8,4,COOL["O"])
    f.block(x-4,y+25,8,1,CREAM)
    f.block(x-1,y+21,2,5,INK)
    f.box(x-7,y+27,14,4,MOSS)
    f.box(x-5,y+31,10,3,OLIVE)
    f.box(x-2,y+34,4,3,RED)

def military(f, x, y):
    f.box(x-15,y,30,18,MOSS)
    for side in (-10,10):
        watch(f,x+side,y+1)
    f.box(x-6,y+13,12,9,SLATE)
    f.box(x-4,y+20,8,8,OLIVE)
    f.box(x-2,y+26,4,12,STEEL)
    for i in (27,31,35):
        f.block(x-1,y+i,2,2,IVORY)
    f.box(x-13,y+14,26,4,MOSS)
    for i in range(-13,10,7):
        f.box(x+i,y+18,5,4,KHAKI)

def masonry(f, x, y, w, h):
    for row in range(y+1,y+h-1,3):
        for i in range(x+2+(row%2)*3,x+w-5,7):
            f.block(i,row,4,1,SCARLET if (i+row)%3 else BRICK)

def wing(f, name, x, w, roof, wall, trim):
    f.box(x,3,w,roof-4,wall)
    if name == "FireStation":
        masonry(f,x,3,w,roof-4)
    if name == "MilitaryBase":
        for j in range(6,roof-5,4):
            for i in range(x+2,x+w-8,9):
                f.block(i+(j//4)%3,j,5,2,MOSS if (j+i)%3 else KHAKI)
    for dx in (x+1,x+w-3):
        f.block(dx,4,2,roof-7,trim)
    beam(f,x-1,roof-4,w+2,trim)

def garrison(f, first, floors, roof):
    c = f.width // 2
    for i in range(floors):
        y = 28 + i * 15
        f.block(2, y - 2, f.width - 4, 14, MOSS)
        for side in (first - 2, first + 78):
            f.box(side, y - 1, 32, 12, OLIVE)
        for column in range(7):
            x = first + column * 16
            f.window(x, y, (column + 2*i) % 5 == 0)
            f.block(x, y - 1, 12, 1, KHAKI)
    if floors:
        for d in (-26, 26):
            f.box(c + d - 2, 24, 4, roof - 26, KHAKI)
            f.block(c + d - 1, 26, 1, roof - 30, KHAKI)
        for dx in (-13, 13):
            f.box(c + dx - 2, 25, 4, roof - 27, OLIVE)
        beam(f, 0, roof - 4, f.width, KHAKI)
        beam(f, 0, 22, f.width, KHAKI)


def entrance(f, name, centre, first, small, trim, door):
    width = f.width
    f.box(0,0,width,4,SLATE)
    left = centre - (7 if small else 14)
    for side in (-1,1):
        a,b = (first+1,left-3) if side<0 else (width-left+3,width-first-1)
        if name=="FireStation":
            f.box(a-1,3,b-a+2,19,BRICK)
            for j in (5,8,11,14,17,20):
                f.block(a,j,b-a,1,SCARLET)
            f.block(a,19,b-a,2,IVORY)
        if name=="MilitaryBase":
            for j in (3,5):
                for i in range(a+(j-3),b-4,5):
                    f.block(i,j,4,2,STONE)
                    f.block(i,j+1,4,1,IVORY)
        if name=="Hospital":
            f.block(a-2,4,b-a+4,3,JADE)
            f.block(a-1,18,b-a+2,3,MINT)
        if name=="Police":
            for post in (a-3,b):
                f.box(post,3,3,20,IVORY)
                for yy in (3,19):
                    f.box(post-1,yy,5,4,STONE)
            f.block(a,18,b-a,2,IVORY)
        if small and name=="MilitaryBase":
            for block in (a,a+8):
                f.box(block,25,6,4,KHAKI)
    for dx in ((4,44) if small else (1,13,25,71,83,95)):
        f.window(first+dx,8)
    for x in (left-3,width-left):
        f.box(x,3,3,20,trim)
    f.door(left,3,door)
    if not small:
        f.stamp(centre,3,[row[::-1] for row in DOOR],{"A":INK,"S":door,**WARM})
    f.block(left-1,1,width-2*left+2,2,MIST)
    beam(f,left-4,22,width-2*left+8,trim)

def ramparts(f, first, floors, roof):
    for x in (0, f.width - 6):
        f.box(x, 3, 6, roof - 3, MOSS)
        for y in range(5, roof - 4, 4):
            f.block(x + 1, y, 4, 2, KHAKI)
    for x in range(2, f.width - 5, 8):
        f.box(x, roof - 5, 6, 5, KHAKI)
    if floors:
        for x in (first + 13, first + 93):
            f.box(x, 24, 3, roof - 26, MOSS)
    else:
        for x in (1, f.width - 18):
            f.box(x, 23, 17, 7, MOSS)
            for dx in (0, 6, 12):
                f.box(x + dx, 29, 5, 5, KHAKI)


def front(name, tier, first, wall, trim, door, heights):
    small = tier == 1
    centre = first + (30 if small else 54)
    f = Front(centre * 2, heights[tier - 1])
    roof = (26, 44, 59)[tier - 1] if name == "MilitaryBase" else 26
    wing(f, name, 1, f.width - 2, roof, wall, trim)
    if name == "MilitaryBase":
        garrison(f, first, tier - 1, roof)
    entrance(f, name, centre, first, small, trim, door)
    if name == "MilitaryBase":
        ramparts(f, first, tier - 1, roof)
        military(f, centre, roof - 2)
    else:
        {"FireStation": engine_house, "Police": precinct, "Hospital": infirmary}[name](f, tier)
    return f


def save(name, tier, frame, width, offset):
    path = ("Resources/StationFronts/" if tier==3 else "Graphics/Blockwork/") + name + ("Small","","Large")[tier-1] + ".png"
    rows = []
    for row in frame.rows:
        pixels = b"".join((bytes(4) if c is None else bytes(c)+(b"\xff")) * CELL for c in row)
        rows.extend([(bytes(4*offset)+pixels).ljust(4*width,b"\0")] * CELL)
    art.save(path,rows,path)

def stations():
    for name, widths, first, wall, trim, door, heights in (
        ("FireStation", (699,1179), 44, RED, IVORY, BRICK, (76, 94, 109)),
        ("Hospital", (805,1285), 102, WHITE, JADE, COPPER, (62, 95, 125)),
        ("Police", (726,1206), 63, BLUE, IVORY, NAVY, (71, 89, 119)),
        ("MilitaryBase", (726,1206), 63, OLIVE, KHAKI, MOSS, (62, 80, 95))):
        for tier in (1, 2, 3):
            frame = front(name, tier, first // CELL, wall, trim, door, heights)
            save(name, tier, frame, widths[0 if tier == 1 else 1], first % CELL)


if __name__ == "__main__":
    stations()

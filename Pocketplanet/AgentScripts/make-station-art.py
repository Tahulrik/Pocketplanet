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

def fire(f, x, y):
    f.box(x-13,y,26,38,BRICK)
    for side in (-12,9):
        f.block(x+side,y+1,3,36,SCARLET)
        for i in range(3,36,6):
            f.block(x+side,y+i,3,2,IVORY)
    beam(f,x-15,y+13,30,IVORY)
    f.box(x-9,y+17,18,19,NIGHT)
    for side in (-8,6):
        f.block(x+side,y+33,2,2,BRICK)
    f.block(x-1,y+30,2,6,BRONZE)
    f.block(x-2,y+18,4,3,GOLD)
    for i,w in enumerate((7,7,5,4,4,4,4,4,4,3,2)):
        f.block(x-w,y+21+i,w*2,1,BRONZE)
        f.block(x-w,y+21+i,w+1,1,GOLD)
        f.dot(x-w+1,y+21+i,CREAM)
    f.block(x-7,y+22,14,1,PALE)
    beam(f,x-16,y+35,32,BRICK)
    steps(f,x,y+39,15,3,COPPER,JADE)
    f.box(x-2,y+48,4,4,GOLD)

def police(f, x, y):
    f.box(x-15,y,30,17,IVORY)
    for dx in (-13,10):
        f.block(x+dx,y+1,3,15,STONE)
    f.box(x-11,y+15,22,21,NAVY)
    beam(f,x-16,y+13,32,IVORY)
    for i,half in enumerate((4,6,7,8,8,8,8,8,8,8,8,7,6,4)):
        f.block(x-half,y+18+i,half*2,1,GOLD)
        f.block(x-half+1,y+18+i,half*2-2,1,CREAM)
    for dx,dy in ((-1,19),(-1,30),(-7,24),(5,24)):
        f.block(x+dx,y+dy,2,2,BRONZE)
    f.block(x-1,y+24,2,5,INK)
    f.block(x,y+24,5,2,INK)
    beam(f,x-14,y+33,28,IVORY)
    steps(f,x,y+37,12,3,NAVY,BLUE)
    f.box(x-2,y+44,4,3,GOLD)

def hospital(f, x, y):
    f.box(x-18,y,36,10,JADE)
    f.box(x-14,y,28,20,WHITE)
    f.box(x-11,y+15,22,17,WHITE)
    for d in (-17,15):
        f.block(x+d,y+1,2,8,MINT)
    beam(f,x-16,y+13,32,JADE)
    f.block(x-2,y+18,4,12,RED)
    f.block(x-6,y+22,12,4,RED)
    beam(f,x-12,y+31,24,JADE)
    f.box(x-8,y+35,16,3,MINT)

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

def upper_floors(f, name, centre, first, floors, roof, trim):
    width = f.width
    for i in range(floors):
        y = 28 + i*15
        if name in ("Hospital","MilitaryBase"):
            f.block(2,y-2,width-4,14,WHITE if name=="Hospital" else MOSS)
            if name=="Hospital":
                f.block(centre-24,y-2,48,14,JADE)
                f.block(3,y+1,width-6,8,MINT)
            else:
                for side in (first-2,first+78):
                    f.box(side,y-1,32,12,OLIVE)
        if name=="Police":
            f.block(2,y-2,width-4,14,NAVY)
        for column in range(7):
            x = first + column*16
            f.window(x,y,(column+2*i)%5 == 0)
            f.block(x,y-1,12,1,trim)
    for d in (-26,-10,10,26) if name=="Police" else (-26,26):
        f.box(centre+d-2,24,4,roof-26,trim)
        f.block(centre+d-1,26,1,roof-30,WHITE if name!="MilitaryBase" else KHAKI)
    if name == "MilitaryBase":
        for dx in (-13,13):
            f.box(centre+dx-2,25,4,roof-27,OLIVE)
    if name == "Police":
        for dx in (-26,-10,10,26):
            f.box(centre+dx-3,roof-6,6,3,IVORY)
            f.box(centre+dx-3,25,6,3,IVORY)
    beam(f,0,roof-4,width,trim)
    if name=="Police":
        steps(f,centre,roof,16,3,NAVY,BLUE)
    elif name=="Hospital":
        f.box(centre-15,roof,30,5,COPPER)
    elif name=="FireStation":
        steps(f,centre,roof,14,3,BRICK,SCARLET)
    beam(f,0,22,width,trim)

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
            if small:
                f.box(centre+side*24-8,25,16,5,JADE)
        if name=="Police":
            for post in (a-3,b):
                f.box(post,3,3,20,IVORY)
                for yy in (3,19):
                    f.box(post-1,yy,5,4,STONE)
            f.block(a,18,b-a,2,IVORY)
        if small and name=="MilitaryBase":
            for block in (a,a+8):
                f.box(block,25,6,4,KHAKI)
        if small and name=="FireStation":
            steps(f,centre+side*22,26,10,5,BRICK,RED)
    for dx in ((4,44) if small else (1,13,25,71,83,95)):
        f.window(first+dx,8)
    for x in (left-3,width-left):
        f.box(x,3,3,20,trim)
    f.door(left,3,door)
    if not small:
        f.stamp(centre,3,[row[::-1] for row in DOOR],{"A":INK,"S":door,**WARM})
    f.block(left-1,1,width-2*left+2,2,MIST)
    beam(f,left-4,22,width-2*left+8,trim)

def fire_bays(f, first, floors, roof):
    for x in (0, f.width - 4):
        f.box(x, 3, 4, roof - 3, BRICK)
        for y in range(5, roof - 3, 5):
            f.block(x + 1, y, 2, 2, IVORY)
    for i in range(floors):
        y = 28 + i * 15
        for column in range(7):
            x = first + column * 16
            f.block(x - 1, y + 10, 14, 1, BRICK)
            f.block(x + 1, y + 11, 10, 1, IVORY)
            f.block(x + 5, y + 10, 2, 2, GOLD)
    if not floors:
        for x in (3, f.width - 19):
            beam(f, x, 24, 16, BRICK)
            steps(f, x + 8, 28, 8, 2, BRICK, SCARLET)


def precinct(f, first, floors, roof):
    for x in (1, f.width - 5):
        f.box(x, 3, 4, roof - 4, IVORY)
        f.block(x + 1, 4, 1, roof - 6, WHITE)
    if not floors:
        steps(f, f.width // 2, roof - 1, 34, 5, NAVY, BLUE)
        return
    for i in range(floors):
        for x in (first + 13, first + 93):
            f.box(x, 26 + i * 15, 3, 15, STONE)
    for x in (0, f.width - 31):
        beam(f, x, 22, 31, IVORY)
        for i in range(0, 29, 4):
            f.block(x + i, 20, 2, 2, NAVY)


def wards(f, first, floors, roof):
    w = f.width
    if floors:
        for i in range(floors):
            y = 26 + i * 15
            depth = 1 if i < floors // 2 else 6
            for edge in (0, w - depth):
                f.block(edge, y - 2, depth, 17, None)
            for x in (depth, w - depth - 3):
                f.box(x, y, 3, 14, JADE)
            beam(f, depth - 1, y - 2, w - 2 * depth + 2, COPPER)
        beam(f, 0, roof - 4, w, JADE)
    for x in (first - 4, w - first - 2):
        f.box(x, 3, 6, 21, COPPER)
        f.block(x + 1, 5, 2, 17, MINT)
    if not floors:
        for x in (1, w - 26):
            beam(f, x, 21, 25, COPPER)
            beam(f, x + 3, 25, 19, JADE)
            beam(f, x + 6, 29, 13, MINT)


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


WINGS = {"FireStation": fire_bays, "Police": precinct, "Hospital": wards, "MilitaryBase": ramparts}


def front(name, level, first, floors, wall, trim, door, crown, extra):
    small = level == 1
    floors = 0 if small else floors[level-2]
    roof = 26 if small else 44 + 15*(floors-1)
    centre = first + (30 if small else 54)
    width = centre*2
    f = Front(width,roof+extra)
    wing(f,name,1,width-2,roof,wall,trim)
    if not small:
        upper_floors(f,name,centre,first,floors,roof,trim)
    entrance(f,name,centre,first,small,trim,door)
    WINGS[name](f, first, floors, roof)
    crown(f,centre,roof-2)
    return f

def save(name, tier, frame, width, offset):
    path = ("Resources/StationFronts/" if tier==3 else "Graphics/Blockwork/") + name + ("Small","","Large")[tier-1] + ".png"
    rows = []
    for row in frame.rows:
        pixels = b"".join((bytes(4) if c is None else bytes(c)+(b"\xff")) * CELL for c in row)
        rows.extend([(bytes(4*offset)+pixels).ljust(4*width,b"\0")] * CELL)
    art.save(path,rows,path)

def stations():
    for name, widths, first, floors, wall, trim, door, crown, extra in (
        ("FireStation",(699,1179),44,(1,2),RED,IVORY,BRICK,fire,50),
        ("Hospital",(805,1285),102,(2,4),WHITE,JADE,COPPER,hospital,36),
        ("Police",(726,1206),63,(1,3),BLUE,IVORY,NAVY,police,45),
        ("MilitaryBase",(726,1206),63,(1,2),OLIVE,KHAKI,MOSS,military,36)):
        for tier in (1,2,3):
            frame = front(name,tier,first//CELL,floors,wall,trim,door,crown,extra)
            save(name,tier,frame,widths[0 if tier==1 else 1],first%CELL)

if __name__ == "__main__":
    stations()

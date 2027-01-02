"""Exhibits use a single native pixel per block. The outdoor paths and the street share the same frames."""
from blockwork import *
from math import sin, cos, pi
from pathlib import Path
import random, pictures

a = __import__("make-attraction-art")
c = a.clean
water, foam, teal, red = c.WATER, c.FOAM, c.TEAL, c.RED
grass, leaf, lime = c.LEAF, c.LEAF_DARK, c.LEAF_LIGHT
wood, tan, bark = c.WOOD, c.WOOD_LIGHT, c.WOOD_DARK
gold, rose, wine, purple = a.GOLD, a.ROSE, a.WINE, a.PURPLE
ice, snow = (166, 218, 234), (246, 254, 255)
blue, blue_l = (46, 105, 179), (94, 172, 226)

def save(name, front):
    path = f"Resources/Parks/{name}.png"
    rows = [[(0,0,0,0) if not col else (*col,255) for col in row] for row in front.rows]
    pictures.save(path, rows, (.5,0))
    meta = Path(pictures.ASSETS, path + ".meta")
    meta.write_text(meta.read_text().replace("spritePixelsToUnits: 1000", "spritePixelsToUnits: 100"), newline="\n")

def paste(f, other, left, bottom, scale=1):
    for y in range(round(other.height * scale)):
        for x in range(round(other.width * scale)):
            col = other.rows[-1-int(y / scale)][int(x / scale)]
            if col:
                f.dot(x+left, y+bottom, col)

def bush(f, x, y, w):
    f.box(x, y, w, 9, leaf)
    f.box(x+3, y+8, w-6, 6, grass)
    f.block(x+1, y+4, w-4, 4, grass)
    f.block(x+4, y+10, w-9, 3, lime)
    f.block(x+1, y+7, 5, 2, lime)

def tree(f, x, y, height):
    f.box(x, y, 6, height, wood)
    f.block(x+1, y+1, 1, height-2, tan)
    f.box(x-5, y+height-13, 7, 4, wood)
    bush(f, x-10, y+height-10, 25)
    bush(f, x-6, y+height, 17)

def pool(f, x, width, step):
    f.box(x, 2, width, 9, c.DEEP)
    f.block(x+1, 6, width-2, 4, water)
    for left in range(x+3, x+width-7, 11):
        f.block(left+step%3, 5+left%4, 4, 1, foam)

def habitat(kind, step):
    f = Front(84,70)
    arctic = kind in ('Penguins','PolarBears')
    f.box(1, 0, 82, 8, ice if arctic else leaf)
    f.block(2, 5, 80, 2, snow if arctic else lime)
    if arctic:
        for x, y, w, h in ((4,7,28,14),(7,20,19,10),(58,7,22,18),(67,24,11,9)):
            f.box(x,y,w,h,ice)
            f.block(x+1,y+h-5,w-2,4,snow)
    else:
        bush(f, 61, 6, 20)
        if kind != 'Crocodiles':
            tree(f, 11, 6, 39 if kind == 'Giraffes' else 28)
    if kind in ('PolarBears','Penguins','Crocodiles','Flamingos','Elephants'):
        pool(f, 5, 74, step)
    hop = (0,1,3,5,5,3,1,0)[step]
    if kind == 'Giraffes':
        paste(f, a.giraffe(step), 22, 7)
        f.box(6,7,10,6,tan)
    elif kind == 'Elephants':
        paste(f, a.elephant(step), 23, 8)
        if step in (3,4,5):
            for i in range(5):
                f.block(24-i*3,40+5*i-i*i+step-3,2,2,foam)
    elif kind == 'Penguins':
        for n,(x,y) in enumerate(((9,29),(24,10),(46,10),(60,24))):
            paste(f, a.penguin((step+n)%4), x, y)
    elif kind in ('Lions','PolarBears'):
        lion = kind == 'Lions'
        fur, shade = (gold,wood) if lion else (snow,ice)
        a.figure(f,0,0,[(x,8,7,13,shade if x in (37,52) else fur) for x in (29,37,52,60)] +
                 [(28,19,39,16,fur),(64,26,8,4,fur),(69,23-hop,3,5+hop,shade)])
        y = 25+hop//2
        if lion:
            f.box(17,y-5,26,25,bark)
            f.box(19,y-2,21,20,wood)
        f.box(21,y+12,6,6,shade)
        f.box(33,y+12,6,6,shade)
        f.box(21,y,17,15,fur)
        f.box(15,y,12,8,CREAM if lion else snow)
        f.block(15,y+5,5,3,INK)
        f.block(25,y+9,3,3,INK)
        if lion and step in (6,7):
            f.box(17,y-3,9,5,rose)
            f.block(19,y,2,2,CREAM)
    elif kind == 'Monkeys':
        tree(f, 68, 7, 43)
        f.box(14,32,55,4,wood)
        for x, y in ((22,10+hop*2),(48,36+5-hop)):
            a.figure(f,0,0,[(x,y,11,14,bark),(x-3,y+10,17,13,wood),(x-6,y+14,23,5,tan),
                         (x+10,y+3,10,3,bark),(x+18,y+5,3,6,bark)])
            f.block(x,y+12,11,8,CREAM)
            f.block(x+3,y+2,5,7,tan)
            for eye in (x+1,x+8):
                f.block(eye,y+16,2,3,INK)
            f.block(x+4,y+12,3,1+step%2,INK)
    elif kind == 'Crocodiles':
        a.figure(f,0,0,[(21,10,45,13,grass),(7,9,26,4,lime),(7,14+hop,25,5,grass),
                          (22,20,8,7,grass),(63,12,10,7,leaf),(72,12,6,3,leaf)])
        for x in range(10,21,4):
            f.block(x,13+hop,2,2,CREAM)
        for x in range(34,63,7):
            f.box(x,21,5,5,lime)
        f.block(24,22,3,3,INK)
    else:
        for x,h in ((24,0),(46,hop),(65,6-hop)):
            f.block(x,8,2,18,wine)
            f.box(x-7,22,16,9,rose)
            f.box(x-6,26,5,16+h,rose)
            f.box(x-10,37+h,11,7,rose)
            f.block(x-13,37+h,5,3,INK)
            f.block(x-8,40+h,2,2,INK)
            f.block(x,25,6,4,(255,160,169))
    return f

def beam(f, x, y, u, v, color):
    n = max(1,abs(u-x),abs(v-y))
    for w,col in ((5,INK),(3,color)):
        for i in range(n+1):
            f.block(x+round(i*(u-x)/n)-w//2,y+round(i*(v-y)/n)-w//2,w,w,col)

def ride(kind, t):
    f = Front(84,70)
    f.box(1,0,82,6,SLATE)
    f.block(2,3,80,2,CREAM)
    swing = round(20*sin(t*pi/4))
    if kind == 'FerrisWheel':
        paste(f,a.big_wheel(t*6/8),10,6,.76)
    elif kind == 'Carousel':
        f.box(38,5,8,57,gold)
        f.box(8,5,68,6,red)
        for n in range(4):
            x = 14+(n*16+2*t)%64
            y = 17 + round(3*sin((t+2*n)*pi/4))
            f.box(x-1,10,3,33,AMBER)
            f.box(x-6,y,12,7,(teal,rose,blue,AMBER)[n])
            f.box(x-7,y+4,5,7,CREAM)
            f.block(x-8,y+5,3,3,INK)
            for foot in (x-4,x+2):
                f.block(foot,y-3,2,4,INK)
        for i in range(10):
            for x in range(7+i*3,77-i*3):
                f.block(x,40+i*2,1,2,red if (x-7-i*3)*9//(70-i*6)%2==0 else CREAM)
        f.box(4,36,76,6,wine)
        for x in range(7,79,6):
            f.block(x,38,3,2,PALE)
        f.box(38,59,8,7,gold)
    elif kind in ('Coaster','LogFlume'):
        log = kind == 'LogFlume'
        track = a.hills(((3,16),(22,49),(48,16),(67,39),(81,12)))
        a.coaster(f,track,water if log else red,foam if log else rose)
        if log:
            pool(f,2,80,t)
        for n in range(2 if log else 3):
            x,y = track[(t*19-20*n)%len(track)]
            f.box(round(x)-5,round(y)+1,11,8,wood if log else AMBER)
            f.block(round(x)-3,round(y)+6,7,2,tan if log else PALE)
    elif kind == 'PirateShip':
        for x in (12,71):
            beam(f,x,7,42,59,teal)
        x,y = 42+swing,10+swing*swing//40
        for end in (-16,16):
            beam(f,42,59,x+end,y+9,wood)
        for i in range(3):
            f.box(x-12-4*i,y+4*i,24+8*i,5,(bark,wood,gold)[i])
        f.box(37,54,10,10,AMBER)
        for p in (x-9,x,x+9):
            f.block(p-1,y+4,3,3,INK)
    elif kind == 'DropTower':
        f.box(33,5,18,59,blue)
        for h in range(8,60,6):
            f.block(36,h,3,4,ice)
            f.block(45,h,3,4,SLATE)
        f.box(28,60,28,7,AMBER)
        y = (7,14,24,35,45,45,29,10)[t]
        f.box(19,y,46,13,red)
        for p in range(23,64,7):
            f.box(p,y+3,5,8,PALE)
    elif kind == 'BumperCars':
        for x in (7,73):
            f.box(x,5,4,36,teal)
        f.box(4,41,76,7,purple)
        for p in range(8,76,6):
            f.block(p,43,3,3,AMBER if (p//6+t)%2 else rose)
        for x,col in ((21+abs(swing)//2,red),(62-abs(swing)//2,blue_l)):
            f.box(x-1,14,3,28,STEEL)
            f.box(x-10,8,20,11,col)
            f.box(x-12,7,24,5,NIGHT)
            f.block(x-6,15,12,2,CREAM)
    else:
        for x,h in ((10,36),(51,46),(28,54)):
            f.box(x,4,23,h-4,purple)
            for i in range(6):
                f.box(x-2+2*i,h+2*i,27-4*i,3,NIGHT)
            for p in (x+4,x+13):
                f.box(p,h-12,6,9,AMBER if (x+t)%6 else SLATE)
        f.box(32,5,15,22,INK)
        f.block(36,15,2,3,PALE)
        f.block(42,15,2,3,PALE)
    return f

def woodland():
    f = Front(144,144)
    f.block(0,0,144,144,(23,55,60))
    rng = random.Random(37)
    for i in range(165):
        f.block(rng.randrange(144),rng.randrange(144),rng.randrange(1,5),2,(28,64,61))
    for row in reversed(range(4)):
        for col in range(4):
            x = col*36 + rng.randrange(3,10)
            y = row*36 + rng.randrange(3,9)
            w = rng.randrange(21,27)
            f.box(x-2,y-2,w+4,10,(18,47,51),(18,47,51))
            f.box(x,y,w,19,(27,75,63),(18,47,51))
            f.box(x+3,y+10,w-6,14,(36,85,66),(18,47,51))
            f.block(x+5,y+20,w-10,3,(49,103,74))
            f.block(x+5,y+15,4,4,(49,103,74))
            f.block(x+3,y+8,w-6,5,(36,85,66))
    return f

def locked():
    f = Front(26,26)
    f.box(5,9,16,16,STEEL)
    f.block(8,10,10,13,MIST)
    f.block(10,9,6,11,None)
    f.box(2,1,22,15,wood)
    f.block(4,4,18,11,AMBER)
    f.block(4,13,18,2,CREAM)
    f.block(10,8,6,4,NIGHT)
    f.block(12,5,2,4,NIGHT)
    return f

def grounds():
    f = Front(260,298)
    rng = random.Random(43)
    f.block(0,0,260,298,(61,147,98))
    for x in (10,130,250):
        f.box(x-8,0,17,298,wood,leaf)
        f.block(x-6,0,13,298,(247,204,133))
    for y in (7,102,197,292):
        f.block(4,y-7,252,14,wood)
        f.block(4,y-5,252,11,(247,204,133))
    for left in (20,140):
        for y in (16,111,206):
            f.box(left,y,100,77,(124,193,111),leaf)
            f.block(left+3,y+5,94,69,(153,212,117))
            for i in range(65):
                f.block(left+rng.randrange(3,94),y+rng.randrange(6,72),3,1,(132,198,103))
            for x in (left+1,left+84):
                bush(f,x,y+60,15)
                bush(f,x,y+51,13)
                for i in range(3):
                    f.block(x+2+4*i,y+54+i%2,2,2,rng.choice((AMBER,rose,CREAM)))
    for x in (10,130,250):
        for y in range(10,291,11):
            f.block(x-4,y,4,1,(221,176,112))
            f.block(x+2,y+5,3,1,(255,224,160))
    for y in range(298):
        for x in (0,258):
            f.block(x,y,2,1,leaf)
        if y%12 == 0:
            f.block(129,y,4,2,tan)
    return f

if __name__ == "__main__":
    save('Woodland',woodland())
    save('Locked',locked())
    save('Grounds',grounds())
    for name in "Giraffes Elephants Penguins Lions Monkeys Crocodiles PolarBears Flamingos".split():
        for step in range(8):
            save(name+str(step),habitat(name,step))
    for name in "FerrisWheel Carousel Coaster PirateShip DropTower BumperCars LogFlume HauntedHouse".split():
        for step in range(8):
            save(name+str(step),ride(name,step))
    for level, path, color, shine in ((2,a.hills(a.SMALL_HILLS),red,rose),(3,a.tall_track(),blue_l,foam)):
        front = Front(214,112)
        a.coaster(front,path,color,shine)
        save('Track'+str(level),front)

"""Orbital blockwork. One hull block is 1/50 of a world unit."""
from pathlib import Path
import re
import uuid
import pictures
from blockwork import Front, INK, NIGHT, SLATE, STEEL, MIST, CREAM, AMBER, PALE, COOL

WHITE, ICE, AQUA = (255,255,242), (207,230,232), COOL['P']
BLUE, SEA, TEAL = (43,101,151), (60,166,191), (21,120,133)
SKY, JADE, MINT = (98,216,234), (36,151,117), (107,225,172)
RED, DARK_RED, CORAL = (211,57,49), (137,45,59), (255,108,66)
GOLD, BRONZE = (255,201,60), (193,104,32)
ROOT = Path(pictures.ASSETS) / 'Resources'

def save(art, name, scale=4, folder='StationParts', like='Core', ppu=200):
    path = ROOT / folder / (name + '.png')
    meta = path.with_suffix('.png.meta')
    if meta.exists():
        data = meta.read_text()
    else:
        data = (path.parent / (like + '.png.meta')).read_text()
        data = re.sub(r'^guid: .*', 'guid: ' + uuid.uuid4().hex, data, flags=re.M)
    for key, value in [('filterMode',0), ('spritePixelsToUnits',ppu),
                       ('width',art.width*scale), ('height',art.height*scale)]:
        data = re.sub(rf'(?m)^( +{key}: )\d+', rf'\g<1>{value}', data)
    meta.write_text(data, newline='\n')
    def rgba(c):
        return (0,0,0,0) if c is None else c + (255,) if len(c)==3 else c
    rows = [[rgba(c) for c in row for _ in range(scale)] for row in art.rows]
    pictures.write(path, [row for row in rows for _ in range(scale)])

def plate(a,x,y,w,h,body=ICE,light=WHITE,shadow=STEEL):
    a.box(x,y,w,h,body)
    a.block(x+1,y+1,w-2,2,shadow)
    a.block(x+w-3,y+2,2,h-3,shadow)
    a.block(x+1,y+h-3,w-3,2,light)
    a.block(x+1,y+2,2,h-3,light)

def stepped(a,x,y,w,h,cut,body,lit,shade):
    for i in range(h):
        inset=max(0,cut-min(i,h-1-i))
        a.block(x+inset,y+i,w-inset*2,1,INK)
        if i in (0,h-1):
            continue
        rim=2 if inset else 1
        left=x+inset+rim
        span=w-2*(inset+rim)
        a.block(left,y+i,span,1,lit if i>=h-3 else shade if i<4 else body)
        if 3<i<h-3:
            a.block(left,y+i,2,1,lit)
            a.block(left+span-3,y+i,3,1,shade)

def pane(a,x,y,w,h):
    a.box(x-2,y-2,w+4,h+4,NIGHT)
    a.block(x,y,w,h,COOL['M'])
    a.block(x,y+h-5,w,5,COOL['K'])
    a.block(x,y+h-3,w-2,3,COOL['O'])
    a.block(x,y+h-2,w//2,2,AQUA)
    for i in range(4):
        a.block(x+2+i,y+h-5+i,2,1,WHITE)
    a.block(x+1,y,w-2,1,BLUE)

def fin(a,x,y,w,h,colour,lit,shade):
    a.box(x,y,w,h,colour)
    a.block(x+1,y+h-2,w-2,1,lit)
    a.block(x+1,y+1,w-2,1,shade)

def collar(a):
    mid=a.height//2
    a.box(0,mid-6,80,12,SLATE)
    a.block(1,mid+2,78,3,MIST)
    a.block(1,mid-4,78,2,NIGHT)
    for x in (2,74):
        fin(a,x,mid-7,4,14,STEEL,WHITE,NIGHT)
        a.block(x+1,mid-2,2,4,AMBER)
    a.box(34,0,12,a.height,SLATE)
    a.block(35,1,3,a.height-2,MIST)
    for y in (3,a.height-7):
        fin(a,32,y,16,4,STEEL,WHITE,NIGHT)
        a.block(38,y+1,4,2,AMBER)

def star(a,x,y,colour):
    a.block(x-2,y,5,1,colour)
    a.block(x,y-2,1,5,colour)
    a.dot(x,y,WHITE)

def planet(a,x,y):
    stepped(a,x-6,y-6,12,12,3,SEA,SKY,BLUE)
    a.block(x-3,y+2,3,2,AQUA)
    for i in range(7):
        a.block(x-10+i*3,y-4+i,3,2,GOLD if i>2 else AMBER)
    a.block(x-10,y-3,2,3,PALE)
    a.block(x-8,y,2,1,PALE)
    a.block(x+9,y,2,3,BRONZE)
    a.block(x+6,y-1,4,1,BRONZE)

def solar(a,x,y,w,h):
    a.box(x,y,w,h,NIGHT)
    a.block(x+1,y+h-2,w-2,1,ICE)
    a.block(x+1,y+1,w-2,1,STEEL)
    cw,ch=(w-2)//3,(h-4)//3
    for i in range(3):
        for j in range(3):
            u,v=x+2+i*cw,y+3+j*ch
            a.block(u,v,cw-1,ch-1,(47,77,151))
            a.block(u,v+ch-3,cw-1,2,(70,134,202))
            a.block(u,v+ch-2,cw-1,1,SKY)
            a.block(u,v,1,ch-2,BLUE)
    star(a,x+5,y+h-6,WHITE)

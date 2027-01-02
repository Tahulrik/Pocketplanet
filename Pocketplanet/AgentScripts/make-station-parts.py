"""Run from Pocketplanet with python AgentScripts/make-station-parts.py."""
from orbital_art import *

VIOLET, PLUM, LILAC = (140,88,194), (79,54,132), (213,163,247)
PORTS = {
    'Core': [(25,17,14,18),(41,17,14,18)],
    'Habitation': [(x,7,12,18) for x in (8,25,43,60)],
    'MedicalBay': [(12,7,18,18),(50,7,18,18)]
}

def vents(a,x,y,w,n):
    for i in range(n):
        a.block(x,y+i*3,w,2,NIGHT)
        a.block(x,y+i*3+1,w,1,SLATE)

def water_tank(a,x):
    stepped(a,x+1,3,16,22,4,STEEL,ICE,SLATE)
    a.round(x,7,18,14,(AQUA,BLUE,TEAL))
    fin(a,x-1,5,20,4,STEEL,ICE,SLATE)
    fin(a,x-1,19,20,4,STEEL,ICE,SLATE)
    a.block(x+4,9,10,10,COOL['M'])
    a.stamp(x+5,9,[
        '...aa...', '...aa...', '..asss..', '..asss..', '.awsssb.',
        'awsssssb', 'awsssssb', 'asssssbb', '.ssbbbb.', '..bbbb..'
    ],{'a':AQUA,'s':SKY,'w':WHITE,'b':SEA})

def core(a):
    for x in (5,60):
        plate(a,x,19,15,23,SLATE,MIST,NIGHT)
        vents(a,x+3,26,9,3)
    stepped(a,13,6,54,48,7,ICE,WHITE,STEEL)
    stepped(a,18,7,44,43,5,RED,CORAL,DARK_RED)
    plate(a,22,10,36,31)
    for x in (16,60):
        fin(a,x,21,4,16,GOLD,PALE,BRONZE)
    stepped(a,26,36,28,19,4,SLATE,MIST,NIGHT)
    a.box(28,38,24,15,INK)
    planet(a,40,45)
    for x in (3,55):
        solar(a,x,36,22,19)
    for x in (3,59):
        water_tank(a,x)
    fin(a,28,9,24,5,NIGHT,SLATE,INK)
    for x in (31,37,43):
        a.block(x,11,5,2,SKY)

def habitation(a):
    stepped(a,4,4,72,29,4,ICE,WHITE,STEEL)
    for x in (7,55):
        plate(a,x,26,18,9)
        vents(a,x+4,29,10,1)
    fin(a,4,25,72,6,RED,CORAL,DARK_RED)
    fin(a,9,3,62,4,STEEL,MIST,SLATE)
    for x in (21,38,55):
        fin(a,x,8,4,16,RED,CORAL,DARK_RED)
        a.block(x+1,19,2,2,AMBER)

def medical(a):
    for x in (7,47):
        stepped(a,x,4,26,26,4,ICE,WHITE,STEEL)
        fin(a,x,24,26,5,JADE,MINT,TEAL)
        fin(a,x+4,3,18,4,RED,CORAL,DARK_RED)
    plate(a,30,7,20,27)
    stepped(a,28,18,24,19,3,CREAM,WHITE,MIST)
    a.block(37,21,6,13,RED)
    a.block(33,25,14,5,RED)
    a.block(38,32,4,2,CORAL)
    a.box(32,5,16,14,NIGHT)
    a.stamp(34,6,[
        '.....yy.....','..gg.yyg....','..gggggggg..','.....yy.gg..',
        '....gggggg..','..gggggg....','..gg.yy.....','..ggggggg...',
        '....gggggg..','.....yy.gg..','....gggg....','.....yy.....'
    ],{'y':GOLD,'g':MINT})

def garden(a):
    for x in (6,63):
        plate(a,x,9,11,20)
        vents(a,x+3,15,5,4)
    stepped(a,12,5,56,30,8,BLUE,SKY,TEAL)
    a.block(23,29,34,3,AQUA)
    for x in (17,36,55):
        a.block(x,10,7,17,SEA)
        a.block(x,24,7,2,SKY)
    for x in (31,48):
        a.block(x,10,2,22,TEAL)
    for x,y in ((23,18),(55,18),(39,22)):
        a.box(x-2,10,5,y-7,BRONZE)
        stepped(a,x-7,y-3,16,11,3,JADE,MINT,TEAL)
        a.block(x-4,y+1,2,2,GOLD)
        a.block(x+3,y-1,2,2,CORAL)
    for x in range(17,63,4):
        a.block(x,10,4,2+(x%3),MINT if x%8==1 else JADE)
    star(a,26,28,WHITE)
    fin(a,12,5,56,6,JADE,MINT,TEAL)
    a.box(33,4,14,9,NIGHT)
    for i in range(4):
        a.block(36+i,5+i,4,2,MINT)
    a.block(40,8,4,3,JADE)

def laboratory(a):
    for x in (7,51):
        plate(a,x+3,5,16,28)
        a.round(x+1,9,20,20,(AQUA,SEA,BLUE))
        for y in (6,27):
            fin(a,x,y,22,6,VIOLET,LILAC,PLUM)
        a.block(x+4,13,14,6,PLUM)
        a.block(x+4,18,14,2,LILAC)
        for i in range(3):
            a.block(x+6+4*i,15+4*i,2,2,WHITE)
    stepped(a,25,4,30,32,6,ICE,WHITE,STEEL)
    stepped(a,28,8,24,24,4,PLUM,VIOLET,NIGHT)
    for i in range(8):
        a.block(31+i,12+i,18-2*i,1,CREAM)
    a.block(37,17,6,10,CREAM)
    a.block(35,26,10,2,WHITE)
    for i in range(4):
        a.block(34+i,13+i,12-i*2,1,MINT)
    a.block(39,18,2,7,PLUM)
    star(a,33,23,SKY)
    a.block(44,20,2,2,LILAC)

def laser(a):
    for x in (6,49):
        stepped(a,x,11,25,18,3,NIGHT,STEEL,INK)
        for k in range(3):
            u=x+(2 if x==6 else 6)+k*6
            fin(a,u,7,5,26,RED,CORAL,DARK_RED)
            a.block(u+1,13,3,14,BRONZE)
            a.block(u+1,19,3,6,AMBER)
        for y in (8,28):
            fin(a,x if x==6 else x+2,y,23,5,STEEL,ICE,SLATE)
    for i,colours in enumerate([(SLATE,MIST,NIGHT),(AMBER,PALE,BRONZE),(NIGHT,SLATE,INK),(RED,CORAL,DARK_RED)]):
        w=34-6*i
        stepped(a,40-w//2,20-w//2,w,w,min(8,w//3),*colours)
    a.box(34,14,12,12,CORAL,DARK_RED)
    a.block(36,16,8,8,AMBER)
    a.block(37,17,6,6,WHITE)
    a.block(35,19,10,2,WHITE)

def shield(a):
    for x in (7,53):
        stepped(a,x+2,5,16,30,4,BLUE,SKY,NIGHT)
        for y in (9,15,21,27):
            fin(a,x,y,20,5,TEAL,AQUA,SKY)
        a.block(x+3,14,2,12,AQUA)
    stepped(a,23,5,34,30,6,SLATE,ICE,NIGHT)
    for i in range(25):
        half=min(13,2+i*3//2)
        y=7+i
        a.block(40-half,y,half*2,1,INK)
        if i>0:
            a.block(41-half,y,half*2-2,1,SKY)
        if 2<i<23:
            a.block(43-half,y,half-3,1,SEA)
            a.block(40,y,half-3,1,BLUE)
    for i in range(5):
        a.block(32+i*2,24-i,2,3,AQUA)
        a.block(46-i*2,24-i,2,3,SKY)
    a.block(38,15,4,5,AQUA)
    star(a,49,30,WHITE)

# Small sealed planters share the side panels with the cabin louvres.
SILLS = {'Core':(6,25,11), 'Habitation':(9,28,14), 'Garden':(6,16,10),
         'MedicalBay':(13,25,13), 'Laser':(7,8,13),
         'Shield':(10,6,14), 'Laboratory':(12,7,12)}

def finish(name,art):
    worn,polished = Front(80,art.height),Front(80,art.height)
    metal = {WHITE:PALE,ICE:GOLD,STEEL:BRONZE,MIST:AMBER}
    oxide = {WHITE:(177,155,122),ICE:(128,116,112),STEEL:(87,78,87),MIST:(147,117,96)}
    for row,line in enumerate(art.rows):
        for x,c in enumerate(line):
            y=art.height-1-row
            if c in metal:
                if c==WHITE and row>0 and art.rows[row-1][x] not in (WHITE,ICE,INK):
                    continue
                polished.dot(x,y,metal[c])
                patch=(x//3+5*(y//2)+x//11)%11
                worn.dot(x,y,(156,80,49) if patch<2 else oxide[c])
            elif c not in (None,INK,CREAM) and not any(l<=x<l+w and b<=y<b+h for l,b,w,h in PORTS.get(name,())):
                worn.dot(x,y,(56,43,48,80))
    save(worn,name+'Worn',1,ppu=50)
    save(polished,name+'Gold',1,ppu=50)
    x,y,w=SILLS[name]
    for fresh in (True,False):
        layer=Front(80,art.height)
        for left in (x,80-x-w):
            layer.box(left,y,w,7,NIGHT)
            if fresh:
                layer.block(left+1,y+1,w-2,2,JADE)
                for k,colour in enumerate((CORAL,GOLD,AQUA)):
                    u=left+2+k*(w-4)//2
                    layer.block(u,y+2,1,3,MINT)
                    layer.block(u-1,y+3+k%2,3,2,colour)
                    layer.dot(u,y+4+k%2,WHITE)
            else:
                for i in (1,3,5):
                    layer.block(left+1,y+i,w-2,1,SLATE)
                layer.block(left+2,y,2,7,(122,80,66))
                layer.block(left+w-4,y,2,7,(122,80,66))
        save(layer,name+('Bloom' if fresh else 'Shut'),1,ppu=50)

def module(name,draw):
    art=Front(80,60 if name=='Core' else 40)
    collar(art)
    draw(art)
    for opening in PORTS.get(name,()):
        pane(art,*opening)
    save(art,name)
    finish(name,art)
    if name=='Core':
        save(art,'CoreIcon')
    if name in PORTS:
        for x,y,w,h in PORTS[name]:
            art.block(x,y,w,h,None)
        save(art,name+'Frame',1,ppu=50)

def bubble():
    art=Front(270,160)
    for y in range(160):
        for x in range(270):
            dx,dy=abs(134.5-x),abs(79.5-y)
            # A chamfered envelope leaves space around both ends of a full wing.
            distance=max(dx-134,dy-79,(dx+dy-170)*.707)
            if distance>0:
                continue
            if distance>-2:
                colour=(190,251,255,255)
            elif distance>-5:
                colour=(75,210,255,165)
            elif distance>-8:
                colour=(67,149,244,95)
            else:
                colour=(78,171,255,22)
            art.dot(x,y,colour)
    for x,y in ((48,8),(212,149),(260,49),(10,95)):
        star(art,x,y,WHITE)
    save(art,'ShieldBubble',2,ppu=100)

if __name__=='__main__':
    for name,draw in [('Core',core),('Habitation',habitation),('Garden',garden),('MedicalBay',medical),
                      ('Laboratory',laboratory),('Laser',laser),('Shield',shield)]:
        module(name,draw)
    bubble()

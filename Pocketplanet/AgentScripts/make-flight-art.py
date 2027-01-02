"""Launch stack, passenger craft and orbital hardware. Run with python AgentScripts/make-flight-art.py."""
from orbital_art import *

def vehicle(a,name):
    save(a,name,5,'SiloParts',ppu=1000)

def engines(a,x,y):
    a.round(x+2,y+5,12,7,(MIST,SLATE,NIGHT))
    plate(a,x,y,16,7,SLATE,STEEL,NIGHT)
    a.block(x+3,y+1,10,2,SKY)

def plane():
    hull,glass,lower = (Front(72,108) for _ in range(3))
    for x in (14,42):
        engines(hull,x,0)
    for i in range(5):
        x=i*2
        fin(hull,x,4+i*8,72-x*2,10,RED,CORAL,DARK_RED)
    stepped(hull,12,13,48,95,21,CREAM,WHITE,STEEL)
    stepped(hull,20,76,32,28,12,RED,CORAL,DARK_RED)
    plate(hull,9,65,54,24)
    stepped(hull,15,74,42,16,6,NIGHT,SLATE,INK)
    for x in (22,37):
        pane(hull,x,77,13,8)
    plate(hull,7,9,58,66,ICE,WHITE,STEEL)
    for x in (4,62):
        fin(hull,x,9,6,40,RED,CORAL,DARK_RED)
        hull.block(x+2,37,2,8,CREAM)
    for x in (23,49):
        for y in (34,62):
            pane(glass,x-11,y-12,22,24)
            if y==34:
                pane(lower,x-11,y-12,22,24)
            hull.box(x-13,y-14,26,28,None)
    fin(hull,8,9,56,10,RED,CORAL,DARK_RED)
    hull.box(24,7,24,14,NIGHT)
    planet(hull,36,14)
    vehicle(hull,'Spaceplane')
    vehicle(glass,'SpaceplaneCabin')
    vehicle(lower,'SpaceplaneLowerCabin')
    for line, row in zip(hull.rows,glass.rows):
        line[:]=[c or g for c,g in zip(line,row)]
    vehicle(hull,'SpaceplaneIcon')

def capsule():
    pod=Front(28,24)
    stepped(pod,2,2,24,22,8,CREAM,WHITE,STEEL)
    fin(pod,0,1,28,7,RED,CORAL,DARK_RED)
    pane(pod,9,10,10,7)
    for x in (4,21):
        pod.block(x,4,3,2,GOLD)
    vehicle(pod,'EscapeCapsule')
    helmet=Front(22,22)
    stepped(helmet,0,0,22,22,6,CREAM,WHITE,MIST)
    stepped(helmet,2,2,18,18,5,None,None,None)
    for x in (0,19):
        fin(helmet,x,8,3,6,BRONZE,AMBER,DARK_RED)
    vehicle(helmet,'Helmet')

def rocket():
    ship=Front(24,54)
    engines(ship,4,0)
    plate(ship,4,7,16,35,CREAM,WHITE,MIST)
    for x in (0,18):
        fin(ship,x,2,6,16,RED,CORAL,DARK_RED)
        ship.block(x+2,12,2,4,PALE)
    for y in (17,36):
        fin(ship,3,y,18,6,RED,CORAL,DARK_RED)
    pane(ship,9,26,6,6)
    for i in range(6):
        w=9-i
        fin(ship,12-w,40+i*2,2*w,4,RED,CORAL,DARK_RED)
        if i:
            ship.block(13-w,40+i*2,2*w-2,2,RED)
        ship.block(13-w,41+i*2,2,2,CORAL)
    vehicle(ship,'Rocket')
    for name,y,h in [('Booster',0,22),('Tank',22,18),('Nose',40,14)]:
        piece=Front(24,h)
        piece.rows=ship.rows[54-y-h:54-y]
        vehicle(piece,'Rocket'+name)
    flame=Front(24,18)
    for i in range(9):
        w=1+i
        flame.block(12-w,i*2,2*w,2,CORAL)
        if i>1:
            flame.block(14-w,i*2,2*w-4,2,AMBER)
        if i>3:
            flame.block(16-w,i*2,2*w-8,2,WHITE)
    vehicle(flame,'RocketFlame')
    launch=Front(24,72)
    launch.rows=ship.rows+flame.rows
    vehicle(launch,'RocketLaunch')

def satellite():
    art=Front(80,48)
    art.box(6,23,68,6,STEEL)
    for x in (0,57):
        solar(art,x,12,23,28)
    plate(art,26,12,28,25)
    fin(art,28,15,24,19,GOLD,PALE,BRONZE)
    art.box(32,18,16,13,NIGHT)
    for i in range(3):
        art.block(35+i*4,20,2,3+3*i,SKY)
    art.box(38,36,4,9,STEEL)
    art.box(37,42,6,6,CORAL)
    art.box(38,1,4,13,STEEL)
    for i in range(5):
        art.block(28+i*2,4+2*i,24-4*i,2,ICE if i else SLATE)
    art.block(38,0,4,3,GOLD)
    save(art,'Satellite',2,ppu=160)

if __name__=='__main__':
    plane()
    capsule()
    rocket()
    satellite()

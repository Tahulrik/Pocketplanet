from pathlib import Path
from blockwork import Front, CREAM, SLATE, STEEL, MIST, INK, NIGHT, AMBER
import re
import pictures

guests = __import__("make-guest-art")
signs = __import__("make-building-signs")
assets = Path(pictures.ASSETS)
mint, lake, blue = (105, 255, 210), (51, 180, 177), (46, 103, 148)
iris, plum = (150, 124, 222), (92, 75, 162)


def saucer():
    f = Front(120, 59)
    for y, width, height, colour in (
            (0, 22, 5, lake), (3, 74, 6, SLATE), (6, 96, 7, NIGHT),
            (10, 106, 9, STEEL), (15, 116, 9, MIST), (19, 120, 10, NIGHT),
            (28, 108, 5, iris), (31, 94, 5, plum), (34, 76, 5, SLATE)):
        f.box(60-width//2, y, width, height, colour)
    for y, width in ((36, 68), (40, 62), (44, 54), (48, 44), (52, 30)):
        f.round(60-width//2, y, width, 5, (mint, lake, blue))
    f.box(45, 54, 30, 5, MIST)
    f.block(41, 46, 5, 6, CREAM)
    f.block(36, 41, 5, 5, CREAM)
    f.block(2, 27, 116, 1, CREAM)
    f.block(6, 21, 108, 1, plum)
    f.block(13, 9, 94, 2, iris)
    for x in (13, 28, 83, 98):
        f.box(x, 12, 9, 6, plum)
        f.block(x+2, 14, 5, 2, mint)
    for y,width,color in ((10,40,blue),(7,32,lake),(4,24,mint),(2,16,CREAM)):
        f.box(60-width//2,y,width,5,color)
    f.save("Graphics/Blockwork/AlienShip.png", "Graphics/Blockwork/Circus.png")


def raider():
    f = Front(120,59)
    scarlet, coal, ruby = (252,67,67), (32,26,52), (144,35,73)
    for side in (-1,1):
        for i in range(12):
            x = 60+side*(52-2*i)
            f.box(x-5,46-2*i,10+i,6,ruby,coal)
            f.box(x-4,2*i,9,7,NIGHT,coal)
            f.block(x-2,2*i+1,3,3,scarlet)
    for y,width,height,color in ((4,26,10,ruby),(10,64,15,SLATE),(17,104,11,coal),
                                  (23,118,9,coal),(30,88,9,NIGHT),(37,68,9,SLATE),
                                  (44,48,8,NIGHT),(50,26,6,ruby)):
        f.box(60-width//2,y,width,height,color,coal)
    for i in range(7):
        for side in (-1,1):
            x = 60+side*(12+4*i)
            f.block(x-2,33+i,5,4,scarlet)
            f.block(x-2,34+i,5,1,AMBER)
    for i in range(9):
        f.block(40+i*5,12,2,7,coal)
    f.box(48,2,24,7,scarlet)
    f.block(52,4,16,3,AMBER)
    f.save("Graphics/Blockwork/Raider.png", "Graphics/Blockwork/Circus.png")


def prefab(name):
    folder = assets / "Resources/Buildings/Landmarks"
    def guid(path):
        return re.search(r"guid: (\w+)", (assets / (path+".meta")).read_text()).group(1)
    source = (folder / "TimeMachine.prefab").read_text()
    source = source.replace("TimeMachine", "AlienShip").replace("m_Name: AlienShip", "m_Name: "+name)
    source = source.replace(guid("Scripts/Buildings/TimeMachine.cs"), guid("Scripts/Buildings/AlienShip.cs"))
    sprite = guid("Graphics/Blockwork/"+name+".png")
    source = re.sub(r"m_Sprite: .*", f"m_Sprite: {{fileID: 21300000, guid: {sprite}, type: 3}}", source)
    source = source.replace("m_LocalPosition: {x: 0, y: 0,", "m_LocalPosition: {x: 0, y: 1.25,", 1)
    source = source.replace("x: 5.97, y: 8.01", "x: 1.2, y: 0.59")
    source = source.replace("0.17325582", "1.2").replace("0.30116278", "0.59")
    source = source.replace("0.15058139", "1.545").replace("0.27325583", "1.6")
    source = source.replace("m_IsTrigger: 0", "m_IsTrigger: 1")
    source += "  raider: "+str(int(name == "Raider"))+"\n"
    (folder / (name+".prefab")).write_text(re.sub(r" +\n", "\n", source), encoding="utf-8")
    guests.fresh(folder / (name+".prefab.meta"), (folder / "TimeMachine.prefab.meta").read_text())


if __name__ == "__main__":
    saucer()
    raider()
    for name in ("AlienShip", "Raider"):
        prefab(name)
    for key, name, draw in guests.GUESTS:
        if key.startswith("Alien_"):
            guests.save(key, name, draw())
    for name, paint in (("Alien", signs.alien), ("Raider", signs.raider)):
        signs.save_board("", name, signs.sign(paint), 7)
        signs.save_board("Mounted/", name, signs.mounted(paint, False), 5)

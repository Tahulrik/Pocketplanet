from pathlib import Path
import re
import pictures
from blockwork import Front, INK, SLATE, NIGHT, MIST, STEEL, AMBER, CREAM

people = __import__("make-guest-art")
signs = __import__("make-building-signs")
assets = Path(pictures.ASSETS)
wine, rose, violet = (98, 36, 76), (212, 64, 80), (88, 59, 117)


def mansion():
    f = Front(96, 90)
    f.box(6, 0, 84, 47, violet)
    f.box(3, 0, 90, 4, SLATE)
    for x in (9, 63):
        f.box(x, 3, 24, 55, SLATE)
        for y in range(7, 57, 8):
            f.block(x+2, y, 4, 2, STEEL)
            f.block(x+18, y+1, 4, 2, NIGHT)
        for y in (9,27):
            f.window(x+6, y, True)
            f.box(x+5,y-2,14,3,MIST)
        f.box(x+8,44,8,11,NIGHT)
        f.block(x+10,46,4,7,AMBER)
        f.block(x+11,46,1,7,INK)
        f.box(x-2,55,28,5,STEEL)
        for i in range(7):
            f.box(x-2+i*2,59+i*3,28-i*4,5,wine)
            f.block(x+i*2,61+i*3,2,2,rose)
        f.block(x+11,81,2,7,INK)
        f.box(x+10,84,4,4,AMBER)
    f.box(30, 40, 36, 6, STEEL)
    for i in range(7):
        f.box(28+i*2,44+i*2,40-i*4,4,wine)
    f.box(42,43,12,11,INK)
    f.block(44,45,8,7,AMBER)
    f.block(47,45,2,7,INK)
    f.block(44,48,8,1,INK)
    f.box(38,1,20,23,STEEL)
    f.door(41,3,wine)
    f.box(34,0,28,3,MIST)
    for x in (34,58):
        f.box(x,14,4,6,AMBER)
    f.save("Graphics/Blockwork/BlockulaMansion.png", "Graphics/Blockwork/Circus.png")


def prefab():
    folder = assets / "Resources/Buildings/Landmarks"
    def guid(path):
        return re.search(r"guid: (\w+)", (assets / (path+".meta")).read_text()).group(1)
    source = (folder / "TimeMachine.prefab").read_text().replace("TimeMachine", "BlockulaMansion")
    source = source.replace(guid("Scripts/Buildings/TimeMachine.cs"), guid("Scripts/Buildings/BlockulaMansion.cs"))
    sprite = guid("Graphics/Blockwork/BlockulaMansion.png")
    source = re.sub(r"m_Sprite: .*", f"m_Sprite: {{fileID: 21300000, guid: {sprite}, type: 3}}", source)
    source = source.replace("x: 5.97, y: 8.01", "x: 0.96, y: 0.9").replace("Cost: 0", "Cost: 35")
    source = source.replace("0.17325582", "0.96").replace("0.30116278", "0.9")
    source = source.replace("0.15058139", "0.45").replace("0.27325583", "1.06")
    (folder / "BlockulaMansion.prefab").write_text(source, encoding="utf-8")
    people.fresh(folder / "BlockulaMansion.prefab.meta", (folder / "TimeMachine.prefab.meta").read_text())


def monster(key, skin, shade, outfit, eyes):
    p = people.Person(skin, shade, 15)
    p.clothes(outfit, shade, INK, NIGHT)
    if key == "Wolf":
        for x in (7,63):
            p.box(x,0,22,32,shade)
            p.box(x+5,7,12,22,skin)
        p.box(24,60,44,24,(216,164,108))
        p.box(34,60,24,12,INK)
    elif key == "Blockula":
        p.box(3,7,86,20,INK)
        for i in range(4):
            p.box(26+4*i,27+4*i,40-8*i,4,INK)
        for x in (0,78):
            p.box(x,78,14,62,wine)
            p.box(x,79,14,7,rose)
        p.box(31,86,30,36,CREAM)
        p.box(31,91,30,8,rose)
        p.box(22,67,48,8,wine)
        for x in (26,60):
            p.box(x,67,6,13,CREAM)
    else:
        p.box(7,12,60,16,shade)
        p.box(7,24,17,12,shade)
        p.box(27,65,41,15,INK)
        for x in (30,39,56):
            p.box(x,65,6,6,CREAM)
        p.box(8,95,20,10,shade)
    for x in (15,53):
        p.box(x,42,24,16,INK)
        p.box(x+4,45,16,9,eyes)
        p.box(x+10,45,5,9,INK)
    path = assets / ("Resources/Night/"+key+".png")
    pictures.write(path, p.rows)
    people.fresh(str(path)+".meta", (assets / "Resources/CitizenParts/Special/Soldier_01.png.meta").read_text())


if __name__ == "__main__":
    mansion()
    prefab()
    folder = assets / "Resources/Night"
    folder.mkdir(exist_ok=True)
    people.fresh(str(folder)+".meta", (assets / "Resources/Signs.meta").read_text())
    monster("Blockula",(201,196,233),(139,119,164),NIGHT,rose)
    monster("Wolf",(153,103,84),(87,58,68),violet,AMBER)
    monster("Zombie",(157,202,99),(67,126,93),violet,CREAM)
    for key in ("Blockula","Zombie","Wolf"):
        paint = signs.symbols[key]
        signs.save_board("",key,signs.sign(paint),7)
        if key == "Blockula":
            signs.save_board("Mounted/",key,signs.mounted(paint,False),5)

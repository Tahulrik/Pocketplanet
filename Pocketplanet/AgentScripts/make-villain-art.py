from pathlib import Path
import re
import pictures
from blockwork import Front, INK, SLATE, NIGHT, MIST, STEEL, CREAM

people = __import__("make-guest-art")
assets = Path(pictures.ASSETS)
shadow, plum, purple, light = (35, 29, 59), (70, 45, 99), (121, 71, 179), (179, 120, 226)
green, acid, glow = (55, 166, 132), (160, 238, 85), (236, 255, 171)


def coil(f, x, y):
    f.box(x-5, y, 11, 23, NIGHT)
    f.block(x-2, y+1, 5, 21, green)
    f.block(x-1, y+1, 2, 21, acid)
    for i in range(4):
        f.box(x-7, y+5*i, 15, 3, STEEL)
    f.box(x-2, y+19, 5, 8, SLATE)
    f.box(x-3, y+24, 7, 7, acid)
    f.block(x-2, y+28, 4, 2, glow)


def lair():
    f = Front(96, 90)
    for i in range(6):
        f.box(3+4*i, 1+7*i, 90-8*i, 10, NIGHT)
        f.block(5+4*i, 4+7*i, 6, 6, SLATE)
        f.block(83-4*i, 4+7*i, 8, 6, shadow)
    f.box(10, 3, 76, 25, plum)
    f.box(18, 27, 60, 16, plum)
    f.box(13, 23, 70, 5, purple)
    f.block(15, 26, 64, 1, light)
    for x in (15, 69):
        f.window(x, 9)
        f.box(x-1, 6, 14, 4, STEEL)
    for x in (24, 60):
        f.window(x, 29)
    for x in (8, 80):
        f.box(x, 3, 8, 35, shadow)
        f.box(x-3, 32, 14, 7, purple)
        f.block(x+2, 10, 3, 18, green)
        f.block(x+2, 10, 1, 18, acid)
        coil(f, x+4, 37)
    f.box(20, 40, 56, 6, purple)
    f.block(21, 44, 54, 1, light)
    for x in (28, 56):
        f.box(x, 4, 12, 24, NIGHT)
        for y in range(8, 24, 4):
            f.block(x+3, y, 6, 2, shadow)
    f.box(37, 2, 22, 24, STEEL)
    f.door(41, 3, purple)
    f.box(34, 0, 28, 4, SLATE)
    f.box(37, 25, 22, 16, shadow)
    for sign in (-1, 1):
        for i in range(3):
            f.block(46+sign*(3+3*i), 29+2*i, 4, 3, acid)
    for i in range(4):
        f.box(26+3*i, 45+4*i, 44-6*i, 6, SLATE)
        f.block(28+3*i, 48+4*i, 38-6*i, 2, STEEL)
    f.box(39, 59, 18, 8, plum)
    f.block(41, 62, 14, 2, acid)
    for i in range(5):
        for x in (36-2*i, 54+2*i):
            f.box(x, 63+4*i, 6, 7, purple)
            f.block(x+1, 66+4*i, 2, 3, light)
    for i, width in enumerate((6, 12, 16, 16, 12, 6)):
        f.block(48-width//2, 69+3*i, width, 3, green)
        f.block(48-width//2, 70+3*i, width-2, 2, acid)
    f.block(43, 78, 4, 4, glow)
    f.save("Graphics/Blockwork/VillainLair.png", "Graphics/Blockwork/BlockulaMansion.png")


def villain():
    p = people.Person(plum, shadow, 13)
    p.clothes(purple, plum, shadow, plum)
    p.box(9, 9, 74, 31, purple)
    p.box(15, 9, 10, 29, light)
    p.box(34, 2, 24, 34, shadow)
    p.box(39, 2, 14, 30, green)
    p.box(39, 2, 6, 26, acid)
    p.box(3, 34, 86, 33, shadow)
    for x in (10, 53):
        p.box(x, 44, 29, 14, green)
        p.box(x, 49, 29, 7, acid)
        p.box(x+8, 50, 11, 4, glow)
    for i in range(4):
        p.box(10+8*i, 40+i*3, 9, 6, shadow)
        p.box(73-8*i, 40+i*3, 9, 6, shadow)
    for x in range(26, 71, 9):
        p.box(x, 69, 5, 12, STEEL)
    for x in (0, 69):
        p.box(x, 86, 23, 16, shadow)
        p.box(x, 86, 23, 5, light)
        p.box(x, 104, 23, 17, SLATE)
        p.box(x+4, 107, 15, 7, acid)
    p.box(38, 94, 16, 16, shadow)
    p.box(42, 98, 8, 8, acid)
    path = assets / "Resources/Night/Villain.png"
    pictures.write(path, p.rows)
    people.fresh(str(path)+".meta", (assets / "Resources/Night/Blockula.png.meta").read_text())


def prefab():
    def guid(path):
        return re.search(r"guid: (\w+)", (assets / (path+".meta")).read_text()).group(1)
    folder = assets / "Resources/Buildings/Landmarks"
    source = (folder / "BlockulaMansion.prefab").read_text()
    for path in ("Scripts/Buildings/{}.cs", "Graphics/Blockwork/{}.png"):
        source = source.replace(guid(path.format("BlockulaMansion")), guid(path.format("VillainLair")))
    source = source.replace("BlockulaMansion", "VillainLair").replace("Cost: 35", "Cost: 0")
    (folder / "VillainLair.prefab").write_text(source, encoding="utf-8")
    people.fresh(folder / "VillainLair.prefab.meta", (folder / "BlockulaMansion.prefab.meta").read_text())


if __name__ == "__main__":
    lair()
    villain()
    prefab()

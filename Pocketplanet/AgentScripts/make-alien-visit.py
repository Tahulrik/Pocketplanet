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
    for x in (22, 37, 71, 86):
        f.window(x, 10)
    for x in (12, 103):
        f.box(x, 13, 5, 5, AMBER)
    f.box(50, 2, 20, 25, STEEL)
    f.door(53, 3, plum)
    f.block(51, 2, 18, 1, CREAM)
    f.save("Graphics/Blockwork/AlienShip.png", "Graphics/Blockwork/Circus.png")


def prefab():
    folder = assets / "Resources/Buildings/Landmarks"
    def guid(path):
        return re.search(r"guid: (\w+)", (assets / (path+".meta")).read_text()).group(1)
    source = (folder / "TimeMachine.prefab").read_text()
    source = source.replace("TimeMachine", "AlienShip")
    source = source.replace(guid("Scripts/Buildings/TimeMachine.cs"), guid("Scripts/Buildings/AlienShip.cs"))
    sprite = guid("Graphics/Blockwork/AlienShip.png")
    source = re.sub(r"m_Sprite: .*", f"m_Sprite: {{fileID: 21300000, guid: {sprite}, type: 3}}", source)
    source = source.replace("m_LocalPosition: {x: 0, y: 0,", "m_LocalPosition: {x: 0, y: 0.95,", 1)
    source = source.replace("x: 5.97, y: 8.01", "x: 1.2, y: 0.59")
    source = source.replace("0.17325582", "1.2").replace("0.30116278", "0.59")
    source = source.replace("0.15058139", "1.245").replace("0.27325583", "1.3")
    (folder / "AlienShip.prefab").write_text(source, encoding="utf-8")
    guests.fresh(folder / "AlienShip.prefab.meta", (folder / "TimeMachine.prefab.meta").read_text())


if __name__ == "__main__":
    saucer()
    prefab()
    for key, name, draw in guests.GUESTS:
        if key.startswith("Alien_"):
            guests.save(key, name, draw())
    signs.save_board("", "Alien", signs.sign(signs.alien), 7)
    signs.save_board("Mounted/", "Alien", signs.mounted(signs.alien, False), 5)

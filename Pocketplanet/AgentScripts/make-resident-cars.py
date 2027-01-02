# Draws the residents' cars into Assets/Resources/ResidentCars. The windows are see-through, so the driver behind them shows.
import os, struct, sys, uuid, zlib

SCALE = 10
OUTLINE, TYRE, HUB = (39, 49, 74, 255), (39, 49, 74, 255), (130, 152, 176, 255)
GLASS, LAMP, TAIL = (168, 220, 230, 70), (255, 240, 160, 255), (222, 74, 62, 255)
CARS = {
    "Coral": ((236, 112, 92, 255), (250, 158, 132, 255), (190, 74, 70, 255)),
    "Yellow": ((250, 200, 76, 255), (255, 228, 140, 255), (212, 148, 50, 255)),
    "Teal": ((66, 178, 160, 255), (132, 216, 196, 255), (40, 128, 124, 255)),
    "Violet": ((150, 116, 206, 255), (190, 164, 232, 255), (108, 78, 164, 255)),
}
# o outline, b body, l light body, d dark body, g glass, w tyre, h hub, y headlight, r tail light
SHAPE = """
......oooooooooooooooooooooooo...........
......ollllllllllllllllllllllo...........
......obgggggggggbbgggggggggbo...........
......obgggggggggbbgggggggggbo...........
......obgggggggggbbgggggggggbo...........
......obgggggggggbbgggggggggbooo.........
......obgggggggggbbgggggggggbbbo.........
......obgggggggggbbgggggggggbbbo.........
ooooooobgggggggggbbgggggggggbbboooooooooo
olllllllllllllllllllllllllllllllllllllllo
orrbbbbbbbbbbbbbbdbbbbbbbbbbbdbbbbbbbyyyo
orrbbbbbbbbbooobbdbooobbbbbbbdbbbbbbbyyyo
orrbbwwwwwwwbbbbbdbbbbbbbbbbbwwwwwwwbbbbo
ollllwwwwwwwbbbbbdbbbbbbbbbbbwwwwwwwblllo
oddddwwhhhwwdddddddddddddddddwwhhhwwddddo
ooooowwhhhwwooooooooooooooooowwhhhwwooooo
.....wwhhhww.................wwhhhww.....
.....wwwwwww.................wwwwwww.....
.....wwwwwww.................wwwwwww.....
""".strip("\n").split("\n")
WIDTH = 41

def chunk(kind, data):
    body = kind + data
    return struct.pack(">I", len(data)) + body + struct.pack(">I", zlib.crc32(body))

def write(path, colours):
    body, light, dark = colours
    ink = {".": (0, 0, 0, 0), "o": OUTLINE, "b": body, "l": light, "d": dark, "g": GLASS, "w": TYRE, "h": HUB, "y": LAMP, "r": TAIL}
    raw = b""
    for row in SHAPE:
        line = b"\0" + b"".join(bytes(ink[c]) * SCALE for c in row.ljust(WIDTH, "."))
        raw += line * SCALE
    head = struct.pack(">IIBBBBB", WIDTH * SCALE, len(SHAPE) * SCALE, 8, 6, 0, 0, 0)
    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", head) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))

root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "Resources")
folder = os.path.join(root, "ResidentCars")
os.makedirs(folder, exist_ok=True)
template = open(os.path.join(root, "StationVehicles", "PoliceCar.png.meta"), encoding="utf-8").read().split("\n")
for name, colours in CARS.items():
    path = os.path.join(folder, name + ".png")
    write(path, colours)
    if not os.path.exists(path + ".meta"):
        guid = uuid.uuid4().hex
        meta = [f"guid: {guid}" if line.startswith("guid:") else line.replace("DeliveryVan_0", name + "_0") for line in template]
        open(path + ".meta", "w", encoding="utf-8", newline="\n").write("\n".join(meta))
        print(guid)

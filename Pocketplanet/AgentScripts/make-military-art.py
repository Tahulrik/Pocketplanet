# Draws the military vehicles, uniform and armory. The base is drawn in make-station-art.py.
import os, struct, uuid, zlib

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
OUTLINE, CLEAR = (41, 52, 81, 255), (0, 0, 0, 0)
OLIVE, LIGHT, DARK, SAND = (112, 126, 74, 255), (172, 180, 122, 255), (80, 93, 56, 255), (150, 142, 92, 255)
YELLOW, STEEL, TYRE, GLASS = (255, 190, 74, 255), (126, 142, 150, 255), (52, 58, 66, 255), (168, 220, 230, 255)

TANK = """
................oooooooooo......................
................ollllllllo......................
.........ooooooooooooooooooooo.............ooooo
.........ollllllbbyybbbggggboooooooooooooooolllo
.........obddddbbbyybbbggggboohhhhhhhhhhhhhodddo
.........obddddbyybbyybbbbbboooooooooooooooodddo
.........obbbbbbyybbyybbbbbbbo.............ooooo
.ooooooooooooooooooooooooooooooooooooooo........
.olllllllllllllllllllllllllllllllllllllo........
oobbbbbbbsssssssssbbbbbbbddddddddddbbbyyoo......
obbbbbbbbsssssssssbbbbbbbddddddbbbbbbbyybo......
oobbbbbbbbbbddddddddbbbbbddddddbbbbbbbbooo......
.woooooooooooooooooooooooooooooooooooooow.......
.wwwhhhhwwhhhhwwhhhhwwhhhhwwhhhhwwhhhhwww.......
.wwwhwwhwwhwwhwwhwwhwwhwwhwwhwwhwwhwwhwww.......
..wwhhhhwwhhhhwwhhhhwwhhhhwwhhhhwwhhhhww........
..wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwww........
"""
JET = """
...oooooo.......................................
...obbbbo.......................................
...oyyyyo...........oooooooooooo................
...obbbboooo........ogggggoggggo................
...obbbbbbbo........ogggggoggggo................
..ooooooooooooooooooooooooooooooooooooo.........
ooobbbbbbbbllllllllllllllllllllllllloooooooo....
hhobbbbbssssssbbbbbboooooooooobbbboobbbbbbboooo.
hhobbbbbssssssbbooooohhhhhhhhobbbboddddddddoooo.
ooooodddddddddddodddddddddooooooooooooooooooooo.
....ooooooooooooooooooooooooooooooo.............
.................wwwwwwwwwrr....................
"""
UNIFORM = """
.......................
......bbbbbbbbbbb......
....bbbllllllbbbbbb....
...bblllssbbbbbbssbb...
...bbbbsssbbbddbbssb...
...bbbbbbbbbbdddbbbb...
..bbssbbbbbbbbbbbbbbb..
..bbbssbbddbbbbssbbbb..
..ddddddddddddddddddd..
..ooooooooooooooooooo..
...o...............o...
...o...............o...
.......................
.......................
.......................
.......................
.......................
.......................
.......................
.......................
.......................
..bbbbddbbbbbbbsssbbb..
..bbbddddbbbwbbbsssbb..
..bbbbddbbbbwbbbbsbbb..
..bbwbbbsbbbwbbbbbwbb..
..bbwbbsssbbwbddbbwbb..
..bswbbbssbbwbdddbwbb..
..bswbbbbbbbwbbbbbwsb..
..bbwbddbbbbwbbbbbwss..
..tttttttttyyyttttttt..
..tttttttttyyyttttttt..
..ddbbbbbsbbwbbbbbbdd..
..dbbbbbsssbwbbddbbbd..
..bbbbbbbsbbwbbdddbbb..
..bddbbbbbbbwbbbbbbsb..
..bbddbbbbbbwbbbbbssb..
.wwwwwwwwwwwowwwwwwwww.
.ooooooooooooooooooooo.
"""
INK = {".": CLEAR, "o": OUTLINE, "b": OLIVE, "l": LIGHT, "d": DARK, "s": SAND, "y": YELLOW, "w": TYRE,
    "h": STEEL, "g": GLASS, "r": (222, 74, 62, 255), "t": (88, 66, 48, 255)}

CELL = 10

def rows(shape):
    return shape.strip("\n").split("\n")

def draw(shape, ink, scale):
    lines = rows(shape)
    width = max(map(len, lines))
    return [[ink[c] for c in line.ljust(width, ".") for _ in range(scale)] for line in lines for _ in range(scale)]

def read(path):
    data = open(path, "rb").read()
    at, packed = 8, b""
    while at < len(data):
        size, kind = struct.unpack(">I4s", data[at:at + 8])
        body = data[at + 8:at + 8 + size]
        at += 12 + size
        if kind == b"IHDR":
            width, height, depth, colour = struct.unpack(">IIBB", body[:10])
            assert (depth, colour) == (8, 6), path
        elif kind == b"IDAT":
            packed += body
    raw, stride, before, image = zlib.decompress(packed), width * 4, bytearray(width * 4), []
    for y in range(height):
        start = y * (stride + 1)
        line = bytearray(raw[start + 1:start + 1 + stride])
        for x in range(stride):
            line[x] = (line[x] + predict(raw[start], line[x - 4] if x > 3 else 0, before[x], before[x - 4] if x > 3 else 0)) & 255
        image.append([tuple(line[x:x + 4]) for x in range(0, stride, 4)])
        before = line
    return image

def predict(kind, left, up, corner):
    if kind == 4:
        return min((left, up, corner), key=lambda v: abs(left + up - corner - v))
    return (0, left, up, (left + up) // 2)[kind]

def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

def write(path, image):
    raw = b"".join(b"\0" + b"".join(map(bytes, line)) for line in image)
    head = struct.pack(">IIBBBBB", len(image[0]), len(image), 8, 6, 0, 0, 0)
    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", head) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))

def save(path, image, like):
    path = os.path.join(ASSETS, path)
    write(path, image)
    if os.path.exists(path + ".meta"):
        return
    lines = open(os.path.join(ASSETS, like + ".meta"), encoding="utf-8").read().split("\n")
    guid = uuid.uuid4().hex
    with open(path + ".meta", "w", encoding="utf-8", newline="\n") as file:
        file.write("\n".join(f"guid: {guid}" if line.startswith("guid:") else line for line in lines))
    print(guid, path)

def armoured(pixel):
    r, g, b, a = pixel
    if r > 1.45 * g and r > 1.45 * b:
        light = r / 236
        return tuple(min(255, int(c * light)) for c in LIGHT[:3]) + (a,)
    return pixel

ROOM, LEVELS, ROWS_PER_LEVEL = (160, 96), 3, 4
def armory():
    rooms = read(os.path.join(ASSETS, "Resources", "WorkRooms.png"))
    image = []
    for level in range(LEVELS):
        top = (level * ROWS_PER_LEVEL + 1) * ROOM[1]
        for line in rooms[top:top + ROOM[1]]:
            image.append([armoured(p) for p in line[2 * ROOM[0]:3 * ROOM[0]]] + [CLEAR] * (3 * ROOM[0]))
    return image

CAR = "Resources/StationVehicles/PoliceCar.png"
save("Resources/StationVehicles/MilitaryTank.png", draw(TANK, INK, CELL), CAR)
save("Resources/StationVehicles/MilitaryJet.png", draw(JET, INK, CELL), CAR)
save("Resources/CitizenParts/Special/Soldier_01.png", draw(UNIFORM, INK, 4), "Resources/CitizenParts/Special/Brandmand_01.png")
save("Resources/MilitaryRooms.png", armory(), "Resources/WorkRooms.png")

# Draws Resources/Critters.png: one row per animal, one column per pose, all facing right with their feet on the bottom line.
# Poses: stand, step one, step two, head down, wings up, wings down. Animals that can't fly repeat their steps there.
import os, struct, sys, uuid, zlib

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
CELL = 16
INK = {".": (0, 0, 0, 0), "k": (38, 34, 44, 255), "w": (252, 250, 244, 255), "o": (255, 156, 52, 255), "y": (255, 214, 84, 255)}

def ink(**colours):
    return {**INK, **{key: value + (255,) for key, value in colours.items()}}

RABBIT = [
    """
.......bb.b
.......bp.b
.......bpbb
.......bbbb
.......bbkbb
..bbbbbbbbbp
.bbbbbbbbbw
wbbbbbbbbbw
wbbsbbbbbb
.bsssbbwbb
.bbbb..bb
""", """
......bb
.....bpbb
......bbbbb
..bbbbbbbkbb
.bbbbbbbbbbp
wbbsbbbbbbw
wbsssbbbbw
bbb.....bbb
bb.......bb
""", """
.......bb.b
.......bp.b
.......bpbb
.......bbbb
..bbb..bbkbb
.bbbbbbbbbbp
wbbbbbbbbbw
wbbssbbbbb
.bsssbwbb
..bbbbbb
""", """
..bbb
.bbbbb.bbbb
.bbbbbbbppb
wbbbbbbbbbbb
wbbsbbbbbkbb
.bsssbbbbbbp
.bbbb..bbbw
"""]

DUCK_BODY = """
.........gg
........gggg
........gkgoo
........gggo
........www
l.......cc
llbbbbbcccc
.bbssssbcccc
.bbbsssbbccc
..bbbbbbbcc
"""
DUCK = [DUCK_BODY + "....o..o\n....oo.oo", DUCK_BODY + "...o....o\n...oo...oo", DUCK_BODY + ".....oo\n.....ooo", """
l
llbbbbbcc
.bbssssbccc
.bbbsssbbccww
..bbbbbbbccggg
....o..o.ggkg
....oo.oo.ggoo
............o
""", """
....ss
....sbs
....bbbs
.....bbb...gg
.....bbb..ggkgoo
l.bbbbbbwgggg
llbbbbbbcwg
..bbbbcccc
...bbccc
""", """
...........gg
l.bbbbbb..ggkgoo
llbbbbbbwgggg
..bbsbbbcwg
...bsbbccc
....bbbs
....sbs
....ss
"""]

DUCKLING_BODY = """
....yy
...yykyo
...yyyy
y.yyyy
yyyyyy
.yyyyy
"""
DUCKLING = [DUCKLING_BODY + "..o.o", DUCKLING_BODY + ".o..o", DUCKLING_BODY + "...o", DUCKLING_BODY + "..o.o"]

BIRD_BODY = """
.....bbb
....bbkboo
....bbrr
..bbbbrrr
.bssbbrrr
bbsssbrr
b..bbww
"""
BIRD = [BIRD_BODY + "....k.k", """
.....bbb
....bbkboo
.bbbbbrr
bbssbbrrr
b.ssbbrr
...bbww
""", BIRD_BODY + "....k.k", """
b
bbsbbb
.bssbbrr
..sbbrrbb
..bbwwbbkb
...k.k..oo
""", """
..ss
..sbs
...bbs.bbb
bb.bbbbbkboo
.bbbbbbrrr
..bbwwrr
""", """
.......bbb
bb.bbbbbkboo
.bbbbbbrrr
..bbsbrr
...bbs
...ss
"""]

GULL_BODY = """
.......www
......wwkwoo
......wwwwo
.....www
..ggggwww
.gggggwww
kkgggwwww
.kkwwwww
"""
GULL = [GULL_BODY + "....o.o\n....oo.oo", GULL_BODY + "...o...o\n...oo..oo", GULL_BODY + ".....oo\n.....oo", """
k
kkggggww
.gggggwwww
..ggggwwwww
...wwwwwwkw
....o.o..ooo
....oo.oo
""", """
..kk
...ggg
....ggg
.....ggg.www
.w..gggwwwkwoo
wwwwwwwwwwww
..wwwwwww
""", """
.........www
.w..gggwwwkwoo
wwwwggwwwwww
..wwggwww
....ggg
...ggg
..kk
"""]

PENGUIN_BODY = """
.....bbbb
....bbbbbb
....bbwkwoo
....bbwwwo
....bbyyw
...bbbwwww
...bbwwwww
..bbbbwwww
..bbbwwwww
..b.bwwwww
....bwwwww
....bbwww
"""
PENGUIN = [PENGUIN_BODY + "....oo.oo", PENGUIN_BODY + "...oo..oo", PENGUIN_BODY + ".....ooo", """
.....bbbb
....bbbbbb
....bbbbbb
....bbwwkw
...bbbwwwoo
.bbbbwwwww
.b.bbwwwww
....bwwwww
....bbwww
....oo.oo
"""]

TORTOISE_TOP = """
.....sss
...sshhss
..shhsshhs
.shhshhshhs.gg
.sshhsshhssgggg
sshhshhshhsggkg
ssssssssssssggg
"""
TORTOISE = [TORTOISE_TOP + ".ggg....ggg\n.ggg....ggg", TORTOISE_TOP + "ggg......ggg\nggg......ggg",
    TORTOISE_TOP + "..ggg..ggg\n..ggg..ggg", """
.....sss
...sshhss
..shhsshhs
.shhshhshhs
.sshhsshhss
sshhshhshhsgg
ssssssssssgggg
.ggg....gggkgg
.ggg....ggg.gg
"""]

BLUSH, CREAM = (240, 158, 158), (255, 236, 196)
SHEET = [
    (RABBIT, ink(b=(158, 112, 76), s=(128, 88, 60), p=BLUSH)),
    (RABBIT, ink(b=(226, 232, 240), s=(190, 202, 218), p=BLUSH)),
    (DUCK, ink(g=(22, 122, 84), b=(176, 168, 156), s=(112, 104, 104), c=(132, 78, 54), l=(70, 66, 74))),
    (DUCK, ink(g=(150, 108, 70), b=(178, 134, 88), s=(128, 92, 62), c=(190, 148, 100), l=(128, 92, 62), w=(190, 148, 100))),
    (DUCKLING, ink()),
    (BIRD, ink(b=(70, 132, 220), s=(44, 92, 172), r=(246, 142, 84))),
    (BIRD, ink(b=(122, 94, 78), s=(92, 68, 58), r=(228, 76, 56))),
    (GULL, ink(g=(160, 174, 192))),
    (PENGUIN, ink(b=(46, 54, 78))),
    (TORTOISE, ink(g=(132, 168, 84), h=(196, 142, 78), s=(128, 84, 50))),
]
POSES = 6

def cell(shape, colours):
    lines = shape.strip("\n").split("\n")
    assert len(lines) <= CELL and max(map(len, lines)) <= CELL, shape
    lines = [""] * (CELL - len(lines)) + lines
    return [[colours[c] for c in line.ljust(CELL, ".")] for line in lines]

def sheet():
    image = []
    for shapes, colours in SHEET:
        poses = shapes + shapes[1:3] if len(shapes) < POSES else shapes
        cells = [cell(shape, colours) for shape in poses]
        image += [sum((c[y] for c in cells), []) for y in range(CELL)]
    return image

def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

def write(path, image):
    raw = b"".join(b"\0" + b"".join(map(bytes, line)) for line in image)
    head = struct.pack(">IIBBBBB", len(image[0]), len(image), 8, 6, 0, 0, 0)
    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", head) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))

def enlarged(image, scale, ground):
    return [[p if p[3] else ground for p in line for _ in range(scale)] for line in image for _ in range(scale)]

def save(path, like):
    write(path, sheet())
    if os.path.exists(path + ".meta"):
        return
    lines = open(like + ".meta", encoding="utf-8").read().split("\n")
    with open(path + ".meta", "w", encoding="utf-8", newline="\n") as file:
        file.write("\n".join(f"guid: {uuid.uuid4().hex}" if line.startswith("guid:") else line for line in lines))

save(os.path.join(ASSETS, "Resources", "Critters.png"), os.path.join(ASSETS, "Resources", "HomeRooms.png"))
if len(sys.argv) > 1:
    write(sys.argv[1], enlarged(sheet(), 8, (110, 190, 235, 255)))

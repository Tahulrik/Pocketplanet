# Draws the symbols for the cards of the Build menu and for the upgrades of homes, 16 x 16 pixels each.
import sys
sys.dont_write_bytecode = True
art = __import__("make-plot-art")

INK = {".": (0, 0, 0, 0), "o": (41, 52, 81, 255), "w": (255, 246, 216, 255), "y": (255, 190, 74, 255), "r": (235, 87, 80, 255),
    "g": (88, 184, 112, 255), "b": (92, 146, 214, 255), "c": (171, 230, 223, 255), "s": (146, 164, 184, 255), "d": (82, 103, 136, 255),
    "n": (168, 104, 70, 255), "k": (252, 190, 214, 255), "m": (112, 126, 74, 255)}
SCALE = 4

ICONS = {
"Robot": """
.............oo.
.............oo.
..o..oooo...odo.
.obo.orro..obbo.
.oboowrrwooobbo.
..oowwrrwwwobo..
..owwwrrwwwwoo..
..owwwwwwwwwwo..
..oooooooooooo..
..occcccccccco..
..obbbbbbbbbbo..
..oooooooooooo..
..owwwwwwwwwwo..
..owwssssssswo..
...owwwwwwwwo...
....oooooooo....
""",
"House": """
.......oo.......
......orro......
.....orrrro.ooo.
....orrrrrrooso.
...orrrrrrrroso.
..orrrrrrrrrrso.
.orrrrrrrrrrrro.
orrrrrrrrrrrrrro
ooowwwwwwwwwwooo
..owwwwwwwwwwo..
..owoowwwoooow..
..owccowwonnoo..
..owccowwonnoo..
..owoowwwonyoo..
..owwwwwwonnoo..
..oooooooooooo..
""",
"Shop": """
................
.....oooooo.....
....oo....oo....
....o......o....
.oooooooooooooo.
.orrwwrrwwrrwwo.
.orrwwrrwwrrwwo.
.orrwwrrwwrrwwo.
..oooooooooooo..
..oyyyyyyyyyyo..
..oyyyoyyoyyyo..
..oyyyoyyoyyyo..
..oyyyyooyyyyo..
..oyyyyyyyyyyo..
..oyyyyyyyyyyo..
..oooooooooooo..
""",
"Bank": """
.......oo.......
.....oowwoo.....
...oowwwwwwoo...
.oowwwwyywwwwoo.
owwwwwwyywwwwwwo
oooooooooooooooo
..owo.owwo.owo..
..owo.owwo.owo..
..owo.owwo.owo..
..owo.owwo.owo..
..owo.owwo.owo..
..owo.owwo.owo..
.oooooooooooooo.
.owwwwwwwwwwwwo.
owwwwwwwwwwwwwwo
oooooooooooooooo
""",
"Hospital": """
................
.oooooooooooooo.
.owwwwwwwwwwwwo.
.owwwwooooowwwo.
.owwwworrrowwwo.
.owwwworrrowwwo.
.owoooorrrooowo.
.oworrrrrrrrrowo
.oworrrrrrrrrowo
.oworrrrrrrrrowo
.owoooorrrooowo.
.owwwworrrowwwo.
.owwwworrrowwwo.
.owwwwooooowwwo.
.oooooooooooooo.
................
""",
"Fire": """
.......o........
......oro.......
......orro......
.....orrro......
.....orrrro.o...
..o.orrrrrooro..
.orooorrrrrorro.
.orrorryrrrrrro.
.orrrryyrrrrrro.
orrrryyyyrryrrro
orrryyyyyryyrrro
orrryywyyyyyrrro
.orryywwwyyyrro.
.orryywwwwyyrro.
..ooyywwwwyyoo..
....oooooooo....
""",
"Police": """
.......oo.......
.oooooobboooooo.
.obbbbbbbbbbbbo.
.obbbbbyybbbbbo.
.obbbbbyybbbbbo.
.obbbbyyyybbbbo.
.obyyyyyyyyyybo.
.obbyyyyyyyybbo.
.obbbyyyyyybbbo.
.obbbyyyyyybbbo.
..obbyybbyybbo..
..obbybbbbybbo..
...obbbbbbbbo...
....obbbbbbo....
.....oobboo.....
.......oo.......
""",
"Military": """
................
......ooooo.....
.....ommmmmooooo
.....ommymmmmmmo
.....omyyymooooo
.....ommymmo....
.ooooommmmmoooo.
ommmmmmmmmmmmmmo
ommmmmmmmmmmmmmo
.oooooooooooooo.
.oddddddddddddo.
oddoodddoodddood
odowsoowsoowsodo
oddoodddoodddoo.
.oddddddddddddo.
..oooooooooooo..
""",
"Factory": """
..ooo...........
..oro...........
..owo..ooo......
..oro..oro......
..owo..owo......
..oro..oro......
..oro..oro......
.oorooooroo...oo
.oddoo.oddoo.odo
.oddddooddddoodo
.oddddddddddddo.
.odyyddyyddyydo.
.odyyddyyddyydo.
.oddddddddddddo.
.oddddddddddddo.
.oooooooooooooo.
""",
"Airport": """
.............ooo
............owwo
...........owwwo
.oo.......owwwo.
owwooooo.owwwo..
.oowwwwwowwwo...
...ooowwwwwo....
.....owwwwo.....
....owwwwwo.....
.oo.owwwowwo....
owwowwwo.owo....
.owwwwo..owwo...
.owwwo....owo...
..owwwo...owwo..
..owoowo...owo..
...o..oo....o...
""",
"Harbor": """
......oooo......
.....obbbbo.....
.....obo.obo....
.....obbbbo.....
......obbo......
..oooobbbboooo..
..obbbbbbbbbbo..
..oooobbbboooo..
......obbo......
.oo...obbo...oo.
obbo..obbo..obbo
obbbo.obbo.obbbo
.obbboobboobbbo.
..obbbbbbbbbbo..
...oobbbbbboo...
.....oooooo.....
""",
"Subway": """
...oooooooooo...
..oggggggggggo..
.oggggwwwwggggo.
.oggggggggggggo.
.ogoooooooooogo.
.ogocccoocccogo.
.ogocccoocccogo.
.ogocccoocccogo.
.ogoooooooooogo.
.oggggggggggggo.
.ogyyggggggyygo.
.ogyyggggggyygo.
.oggggggggggggo.
..oooooooooooo..
...oso....oso...
..oso......oso..
""",
"Bridge": """
................
...oo......oo...
...oro....oro...
...oroo..ooro...
..oorosoosoroo..
.ososrossoorsoso
osososoroorososo
oooooooooooooooo
orrrrrrrrrrrrrro
oooooooooooooooo
...oro....oro...
...oro....oro...
..bbbbbbbbbbbb..
bbcbbbbcbbbbcbbb
bbbbcbbbbbcbbbbb
.bbbbbbbbbbbbbb.
""",
"Entrance": """
................
.oooooooooooooo.
.oyyyyyyyyyyyyo.
.oyyyyyyyyyyyyo.
.oyyyyyooyyyyyo.
.oyyyyyooyyyyyo.
.oyyyyyooyyyyyo.
.oyyyyyooyyyyyo.
.oyyoyyooyyoyyo.
.oyyooyooyooyyo.
.oyyyooooooyyyo.
.oyyyyooooyyyyo.
.oyyyyyooyyyyyo.
.oyyyyyyyyyyyyo.
.oooooooooooooo.
................
""",
"Bunker": """
ggggggggggggggggg
nnnnnnnnnnnnnnnn
nnoooooooooooonn
noosssssssssssoon
nossssooosssssson
nossosdddosossson
nosssodyydossssn
nossodyooydosssn
nossodyooydosssn
nosssodyydosssson
nossosdddosossson
nossssooossssssn
noosssssssssssoon
nnoooooooooooonn
nnnnnnnnnnnnnnnn
nnnnnnnnnnnnnnnn
""",
"Silo": """
.......oo.......
......orro......
......orro......
.....orrrro.....
.....owwwwo.....
.....owwwwo.....
.....owccwo.....
.....owccwo.....
.....owwwwo.....
....oowwwwoo....
...orowwwworo...
..orrowwwworro..
..orrowwwworro..
..ooooooooooooo.
......oyyo......
.......oo.......
""",
"Resort": """
.......oo.......
......owwo......
.....owwwwo.....
.....owwwwwo....
....owwwwwwwo...
...owwsswwsswo..
...osssssssssso.
..ossssssssssso.
.osssssossssssso
.ossssorrosssss.
osssoorrrroossso
ossorrrrrrrrosso
ossoowwwwwwoosso
ossowwwoowwwosso
ossowwwnnwwwosso
oooooooooooooooo
""",
"Vault": """
.oooooooooooooo.
.oddddddddddddo.
.odssssssssssdo.
.odssssoossssdo.
.odsssoyyossssdo
.odssoyyyyosssdo
.odsoyyooyyossdo
.odsoyyooyyossdo
.odssoyyyyosssdo
.odsssoyyossssdo
.odssssoossssdo.
.odssssssssssdo.
.oddddddddddddo.
.oooooooooooooo.
..ooo......ooo..
................
""",
"Generator": """
................
...ooo..........
...oso..........
.oooooooooooooo.
.orrrrrrrrrrrro.
.orrrrrryyrrrro.
.orrrrryyrrrrro.
.orrrryyrrrrrro.
.orrryyyyyyrrro.
.orrrrrryyrrrro.
.orrrrryyrrrrro.
.orrrryyrrrrrro.
.orrrrrrrrrrrro.
.oooooooooooooo.
..oddo....oddo..
..oooo....oooo..
""",
"BiggerHome": """
.......oo.......
......oggo......
.....oggggo.....
....oggggggo....
...oggggggggo...
...ooooggoooo...
......oggo......
......oggo......
.......oo.......
......orro......
....oorrrroo....
..oorrrrrrrroo..
.orrrrrrrrrrrro.
.oowwwoooowwwoo.
..owwwonnowwwo..
..oooooooooooo..
""",
"Look": """
.............oo.
............onno
...........onnno
..........onnno.
.........onnno..
........onnno...
.......onnno....
......ossoo.....
.....osssso.....
....orrsso......
...orrrro.......
..orrrrro.......
..orrrro........
.orrrro.........
orrroo..........
ooo.............
""",
}

# The roof signs stand for the goods of a shop. A general store had none yet.
STORE_SIGN = """
.....oooooo.....
....oo....oo....
....o......o....
.oooooooooooooo.
.oggggggggggggo.
.oggggggggggggo.
.oggwwwwwwwwggo.
.oggwoowwoowggo.
.oggwwwwwwwwggo.
.oggwowwwwowggo.
.oggwwoooowwggo.
.oggwwwwwwwwggo.
.oggggggggggggo.
.oggggggggggggo.
.oggggggggggggo.
.oooooooooooooo.
"""

def draw(shape, scale=SCALE):
    image = []
    for line in shape.strip("\n").split("\n"):
        row = b"".join(bytes(INK[c]) * scale for c in line.ljust(16, ".")[:16])
        image += [row] * scale
    assert len(image) == 16 * scale
    return image

for name, shape in ICONS.items():
    art.save(f"Resources/Icons/{name}.png", draw(shape), "Resources/ShopSigns/Market.png")
art.save("Resources/ShopSigns/Store.png", draw(STORE_SIGN, 3), "Resources/ShopSigns/Market.png")

# Draws the giant robot in parts, each around its joint, and the gantry it sleeps in. "preview <file>" puts them together in one picture.
import importlib.util, math, os, sys

HERE = os.path.dirname(os.path.abspath(__file__))
spec = importlib.util.spec_from_file_location("pictures", os.path.join(HERE, "pictures.py"))
pictures = importlib.util.module_from_spec(spec)
spec.loader.exec_module(pictures)

O = (41, 52, 81, 255)
CREAM, CREAM_L, CREAM_D = (236, 226, 200, 255), (255, 248, 226, 255), (190, 180, 168, 255)
TEAL, TEAL_L, TEAL_D = (38, 134, 138, 255), (88, 184, 176, 255), (27, 94, 108, 255)
RUST, RUST_L, RUST_D = (232, 122, 58, 255), (255, 170, 92, 255), (182, 82, 50, 255)
STEEL, STEEL_L, STEEL_D = (112, 128, 142, 255), (160, 176, 184, 255), (74, 88, 106, 255)
GLASS = (36, 60, 84, 255)
GLOW, GLOW_L, GLOW_D = (110, 236, 240, 255), (226, 255, 250, 255), (48, 170, 196, 255)
GOLD = (255, 190, 74, 255)
BACK, BACK_D = (70, 80, 108, 255), (54, 62, 88, 255)
CELL = 10


class Part:
    """Blocks of one hundredth of a unit, measured from the ground between the robot's feet."""
    def __init__(self, name, pivot):
        self.name, self.pivot, self.cells = name, pivot, {}

    def rect(self, x0, y0, x1, y1, colour):
        for x in range(x0, x1):
            for y in range(y0, y1):
                self.cells[x, y] = colour
        return self

    def slab(self, x0, y0, x1, y1, colours):
        """A plain block: light on top, in the shade below."""
        colour, light, dark = colours
        return self.rect(x0, y0, x1, y1, colour).rect(x0, y1 - 5, x1, y1, light).rect(x0, y0, x1, y0 + 5, dark)

    def framed(self, x0, y0, x1, y1, colours):
        """A piece of a building, with the dark edge that buildings have."""
        self.rect(x0, y0, x1, y1, O)
        return self.slab(x0 + 1, y0 + 1, x1 - 1, y1 - 1, colours)

    def bounds(self):
        xs, ys = [c[0] for c in self.cells], [c[1] for c in self.cells]
        return min(xs), min(ys), max(xs) + 1, max(ys) + 1


STEELS, TEALS, CREAMS, RUSTS = (STEEL, STEEL_L, STEEL_D), (TEAL, TEAL_L, TEAL_D), (CREAM, CREAM_L, CREAM_D), (RUST, RUST_L, RUST_D)
# Every edge of the robot lies on a grid of five, so that it is as blocky as the people and the monster.
HIP, KNEE, SHOULDER, ELBOW, NECK, WAIST = (20, 40), (20, 20), (45, 80), (50, 60), (0, 90), (0, 45)


def armor(p,x,y,right,top,colors):
    base,light,dark=colors
    p.rect(x,y,right,top,O).rect(x+3,y+3,right-3,top-3,base)
    p.rect(x+3,top-7,right-3,top-3,light).rect(x+3,y+3,right-3,y+7,dark)
    return p.rect(right-7,y+6,right-3,top-6,dark)

def thigh():
    p = armor(Part("Thigh",HIP),10,15,30,45,STEELS)
    return p.rect(11,26,29,31,O)

def shin():
    p = armor(Part("Shin",KNEE),5,0,35,25,TEALS)
    p.rect(5,0,35,5,O).rect(9,5,31,9,STEEL_L)
    return p.rect(13,14,27,22,O).rect(16,16,24,20,GOLD)

def torso():
    p = armor(Part("Torso", WAIST),-35,40,35,90,CREAMS)
    armor(p,-30,35,30,51,TEALS)
    p.rect(-10,36,10,50,O).rect(-6,40,6,46,STEEL_L)
    for x in (-30,19):
        for y in (57,65,73):
            p.rect(x,y,x+11,y+4,STEEL_D)
    p.rect(-18,53,18,87,O).rect(-15,56,15,84,RUST)
    return p.rect(-11,59,11,81,GLASS)

def pack():
    p=Part("Pack",WAIST)
    for x in (-50,25):
        armor(p,x,75,x+25,110,STEELS)
        p.rect(x+6,91,x+19,99,O).rect(x+8,93,x+17,97,GOLD)
    return p

def head():
    p = armor(Part("Head", NECK),-30,90,30,140,CREAMS)
    for x in (-35,24):
        p.rect(x,103,x+11,127,O).rect(x+3,106,x+8,124,TEAL)
    p.rect(27,123,32,151,O).rect(24,145,35,155,O).rect(27,148,32,153,RUST_L)
    p.rect(-10,126,10,143,O).rect(-6,130,6,140,RUST)
    p.rect(-26,103,26,125,O).rect(-22,106,22,121,GLASS)
    for x in (-10,-2,6):
        p.rect(x,94,x+4,100,STEEL_D)
    return p

def visor():
    p = Part("Visor",NECK)
    for x in (-19,6):
        p.rect(x,106,x+13,120,GLOW_D).rect(x,110,x+13,120,GLOW)
        p.rect(x+2,115,x+7,120,GLOW_L)
    return p

def core():
    p=Part("Core", WAIST).rect(-10,60,10,80,GLOW_D).rect(-7,63,7,77,GLOW)
    return p.rect(-3,62,3,78,GLOW_L).rect(-8,67,8,73,GLOW_L)

def upper_arm():
    p=armor(Part("UpperArm",SHOULDER),40,50,55,75,STEELS)
    armor(p,35,65,65,95,RUSTS)
    return p.rect(41,74,59,85,O).rect(44,77,56,82,GOLD)

def forearm():
    p=armor(Part("Forearm",ELBOW),39,20,61,38,STEELS)
    armor(p,35,32,65,60,CREAMS)
    return p.rect(38,40,62,48,TEAL).rect(48,21,52,29,O)

def shield():
    p=armor(Part("Shield",(50,45)),25,10,75,80,TEALS)
    armor(p,31,17,69,73,CREAMS)
    p.rect(36,31,64,59,O).rect(39,34,61,56,GLOW_D)
    p.rect(39,43,50,56,TEAL).rect(50,34,56,44,TEAL)
    return p.rect(43,63,57,67,RUST)

def blade():
    p=Part("Blade",(50,25)).rect(45,15,55,35,RUST)
    p.rect(42,-46,58,18,O).rect(45,-50,55,-42,O)
    p.rect(45,-43,55,15,GLOW).rect(50,-43,55,15,GLOW_L).rect(48,-47,52,-40,GLOW)
    return p.rect(32,12,68,22,O).rect(35,15,65,19,GOLD)


BAY_X, STANDS = 21, 10


def operations():
    from blockwork import Front
    f = Front(43, 76)
    f.box(1, 0, 41, 58, CREAM[:3])
    f.block(36, 1, 5, 56, CREAM_D[:3])
    f.block(3, 25, 37, 17, TEAL_D[:3])
    f.box(0, 0, 43, 4, STEEL[:3])
    f.door(22, 3, TEAL[:3])
    for x, y in ((6, 8), (6, 28), (23, 28)):
        f.window(x, y, x == 23)
        f.block(x - 1, y - 1, 14, 1, RUST[:3])
    for y in (22, 41, 57):
        f.box(0, y, 43, 4, TEAL[:3])
        f.block(1, y + 2, 41, 1, TEAL_L[:3])
    for x in (4, 33):
        for y in (47, 50, 53):
            f.block(x, y, 6, 2, STEEL_D[:3])
    f.box(5, 60, 16, 6, STEEL[:3])
    f.box(30, 60, 4, 13, STEEL_L[:3])
    f.box(29, 70, 6, 6, RUST_L[:3])
    return {(x - 90, f.height - y - 1): (*colour, 255)
            for y, row in enumerate(f.rows) for x, colour in enumerate(row) if colour}


def gantry():
    p = Part("Gantry", (0, 0))
    p.framed(-47, 5, 90, 164, (BACK, BACK, BACK_D))
    for x in range(-39, 90, 20):
        p.rect(x, 12, x + 3, 164, BACK_D)
    for y in (55, 105, 150):
        p.rect(-46, y, 89, y + 5, BACK_D)
    for x in (-47, 80):
        p.framed(x, 9, x + 10, 168, STEELS)
        for y in (32, 85, 140):
            p.rect(x + 2, y, x + 8, y + 12, O).rect(x + 3, y + 1, x + 7, y + 11, GLOW_D)
        p.framed(x, 171, x + 10, 180, RUSTS)
    p.framed(-47, 163, 90, 174, TEALS)
    p.framed(-47, 0, 90, STANDS, STEELS)
    for x in range(-42, 84, 20):
        for y in (3, 166):
            p.rect(x, y, x + 10, y + 5, GOLD)
    return p


def hangar(occupied):
    p = Part("RobotHangar" if occupied else "RobotHangarEmpty", (0, 0))
    p.cells.update(gantry().cells)
    if occupied:
        p.cells.update({(x + BAY_X, y + STANDS): colour for (x, y), colour in assemble(awake=False, armed=False).items()})
    p.cells.update(operations())
    return p


BODY = [pack, upper_arm, forearm, thigh, shin, torso, core, head, visor, shield, blade]
MIRRORED = {"UpperArm", "Forearm", "Thigh", "Shin"}

def picture(part):
    x0, y0, x1, y1 = part.bounds()
    clear = (0, 0, 0, 0)
    return [[part.cells.get((x, y), clear) for x in range(x0, x1) for _ in range(CELL)] for y in range(y1 - 1, y0 - 1, -1) for _ in range(CELL)]

def pivot(part):
    x0, y0, x1, y1 = part.bounds()
    return (part.pivot[0] - x0) / (x1 - x0), (part.pivot[1] - y0) / (y1 - y0)

def turned(cells, around, degrees):
    """What the cells look like after turning, sampled back so there are no holes."""
    a = math.radians(degrees)
    c, s, out = math.cos(a), math.sin(a), {}
    if not cells:
        return out
    reach = int(max(math.hypot(x - around[0], y - around[1]) for x, y in cells)) + 2
    for x in range(around[0] - reach, around[0] + reach):
        for y in range(around[1] - reach, around[1] + reach):
            dx, dy = x + .5 - around[0], y + .5 - around[1]
            found = cells.get((math.floor(around[0] + dx * c + dy * s), math.floor(around[1] - dx * s + dy * c)))
            if found:
                out[x, y] = found
    return out

def flipped(cells):
    return {(-x - 1, y): colour for (x, y), colour in cells.items()}

def assemble(awake=True, blade_arm=0, blade_elbow=0, shield_arm=0, shield_elbow=0, armed=True):
    scene = {}
    parts = {make.__name__: make().cells for make in BODY}
    scene.update(parts["pack"])
    for side in (1, -1):
        for name in ("thigh", "shin"):
            scene.update(parts[name] if side > 0 else flipped(parts[name]))
    scene.update(parts["torso"])
    if awake:
        scene.update(parts["core"])
    scene.update(parts["head"])
    if awake:
        scene.update(parts["visor"])
    def arm(held, shoulder, elbow):
        lower = dict(held) if held is not None and held is not parts["shield"] else {}
        lower.update(parts["forearm"])
        if held is parts["shield"]:
            lower.update(held)
        lower = turned(lower, ELBOW, elbow) if elbow else lower
        lower.update(parts["upper_arm"])
        return turned(lower, SHOULDER, shoulder) if shoulder else lower
    scene.update(flipped(arm(parts["shield"] if armed else None, shield_arm, shield_elbow)))
    scene.update(arm(parts["blade"] if armed else None, blade_arm, blade_elbow))
    return scene

def put(canvas, scene, x0, y0):
    for (x, y), colour in scene.items():
        if 0 <= y0 - y < len(canvas) and 0 <= x0 + x < len(canvas[0]):
            canvas[y0 - y][x0 + x] = colour

def stand(canvas, name, left, ground):
    """One of the game's own pictures, for comparison."""
    image = pictures.read(os.path.join(HERE, "..", "Assets", name))
    for y in range(5, len(image), 10):
        for x in range(5, len(image[0]), 10):
            if image[y][x][3] > 128:
                canvas[ground - (len(image) - 1 - y) // 10][left + x // 10] = image[y][x]

def preview(path):
    sky, grass, soil = (108, 164, 222, 255), (38, 176, 78, 255), (22, 130, 64, 255)
    canvas = [[sky if y < 215 else grass if y < 222 else soil for _ in range(700)] for y in range(240)]
    stand(canvas, "Graphics/Blockwork/Police.png", 5, 214)
    put(canvas, hangar(occupied=True).cells, 225, 214)
    put(canvas, assemble(blade_arm=45, blade_elbow=80, shield_arm=10, shield_elbow=10), 405, 214)
    stand(canvas, "Resources/Graphics/BlockZilla/Blockzilla_01.png", 565, 214)
    stand(canvas, "Resources/CitizenParts/Special/Blockman_001.png", 322, 214)
    pictures.write(path, [[p for p in line for _ in range(3)] for line in canvas for _ in range(3)])


if __name__ == "__main__":
    if len(sys.argv) > 2 and sys.argv[1] == "preview":
        preview(sys.argv[2])
    else:
        robot = "Resources/GiantRobot/"
        for part in [make() for make in BODY]:
            pictures.save(robot + part.name + ".png", picture(part), pivot(part))
        for folder, occupied in (("Graphics/Blockwork/", True), (robot, False)):
            part = hangar(occupied)
            pictures.save(folder + part.name + ".png", picture(part), pivot(part))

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


def thigh():
    return Part("Thigh", HIP).slab(10, 15, 30, 45, STEELS)

def shin():
    return Part("Shin", KNEE).slab(5, 0, 35, 25, TEALS)

def torso():
    p = Part("Torso", WAIST).slab(-35, 45, 35, 90, CREAMS).slab(-35, 35, 35, 50, TEALS)
    return p.rect(-15, 55, 15, 85, RUST).rect(-10, 60, 10, 80, GLASS)

def pack():
    p = Part("Pack", WAIST)
    return p.slab(-50, 75, -25, 110, STEELS).slab(25, 75, 50, 110, STEELS)

def head():
    p = Part("Head", NECK).slab(-30, 90, 30, 140, CREAMS)
    p.rect(-35, 105, -30, 135, TEAL).rect(30, 105, 35, 155, TEAL).rect(-5, 125, 5, 145, RUST)
    return p.rect(-25, 105, 25, 120, GLASS)

def visor():
    return Part("Visor", NECK).rect(-25, 105, 25, 120, GLOW).rect(-25, 105, 25, 110, GLOW_D)

def core():
    return Part("Core", WAIST).rect(-10, 60, 10, 80, GLOW).rect(-5, 65, 5, 75, GLOW_L)

def upper_arm():
    return Part("UpperArm", SHOULDER).slab(40, 50, 55, 75, STEELS).slab(35, 65, 65, 95, RUSTS)

def forearm():
    p = Part("Forearm", ELBOW).slab(40, 20, 60, 35, STEELS)
    return p.slab(35, 30, 65, 60, CREAMS).rect(35, 40, 65, 45, TEAL)

def shield():
    p = Part("Shield", (50, 45)).slab(25, 10, 75, 80, TEALS).rect(30, 15, 70, 75, CREAM)
    p.rect(40, 35, 60, 55, (76, 158, 196, 255)).rect(40, 45, 50, 55, (82, 176, 104, 255))
    return p.rect(55, 35, 60, 45, (82, 176, 104, 255))

def blade():
    p = Part("Blade", (50, 25)).rect(45, 15, 55, 35, RUST).rect(35, 15, 65, 20, GOLD)
    return p.rect(45, -50, 55, 15, GLOW).rect(50, -50, 55, 15, GLOW_L)


BAY, WIDE, ROOF = 65, 90, 180

def stripes(p, y):
    for x in range(-WIDE + 5, WIDE - 5, 20):
        p.rect(x, y, x + 10, y + 5, GOLD)

def gantry():
    p = Part("RobotGantry", (0, 0)).framed(-BAY - 2, 5, BAY + 2, ROOF - 10, (BACK, BACK, BACK_D))
    for y in (55, 105):
        p.rect(-BAY, y, BAY, y + 5, BACK_D)
    p.framed(-WIDE, ROOF - 15, WIDE, ROOF, STEELS)
    stripes(p, ROOF - 10)
    return p.framed(-25, ROOF - 1, 25, ROOF + 14, TEALS).rect(-15, ROOF + 4, 15, ROOF + 9, CREAM_L)

def towers():
    """In front of the robot, so it stands in the bay."""
    p = Part("RobotTowers", (0, 0))
    for side in (-1, 1):
        left = -WIDE + 1 if side < 0 else BAY - 1
        p.framed(left, 9, left + 25, ROOF - 14, CREAMS)
        for y in (45, 85, 125):
            p.rect(left + 5, y, left + 20, y + 20, O).rect(left + 6, y + 1, left + 19, y + 19, GLOW_D)
            p.rect(left + 6, y + 10, left + 19, y + 19, GLASS)
    p.framed(-WIDE, 0, WIDE, 10, STEELS)
    stripes(p, 3)
    return p.rect(-84, 10, -70, 30, O).rect(-83, 10, -71, 29, TEAL).rect(-83, 20, -71, 29, GLASS).rect(-74, 16, -72, 19, GOLD)

STANDS = 10

def hangar(occupied):
    p = Part("RobotHangar" if occupied else "RobotHangarEmpty", (0, 0))
    p.cells.update(gantry().cells)
    if occupied:
        p.cells.update({(x, y + STANDS): colour for (x, y), colour in assemble(awake=False, armed=False).items()})
    p.cells.update(towers().cells)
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

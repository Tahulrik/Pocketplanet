# Draws the small fronts that the harbor, airport, factory and subway station start with, the taller ones they and the missile silo end with,
# and the two taller ones of the power plant, water plant and bank,
# put together from pieces of the full pictures. Run again after changing a full front. Measurements are in art pixels of 10 source pixels, from the top left.
import importlib.util, os

spec = importlib.util.spec_from_file_location("plots", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-plot-art.py"))
art = importlib.util.module_from_spec(spec)
spec.loader.exec_module(art)

FOLDER, CELL, CLEAR = "Graphics/Blockwork/", 10, bytes(4)

class Picture:
    def __init__(self, name, width, height):
        full = art.read(f"{FOLDER}{name}.png")
        self.name, self.full = name, [[row[x * 4:x * 4 + 4] for x in range(CELL // 2, len(row) // 4, CELL)] for row in full[CELL // 2::CELL]]
        self.cells = [[CLEAR] * width for _ in range(height)]

    def copy(self, left, top, width, height, x, y):
        for row in range(height):
            for column in range(width):
                colour = self.full[top + row][left + column]
                if colour[3]:
                    self.cells[y + row][x + column] = colour

    def fill(self, left, top, x, y, width, height):
        """Paints a block in the colour of one art pixel of the full picture."""
        for row in range(y, y + height):
            self.cells[row][x:x + width] = [self.full[top][left]] * width

    def save(self, path=None):
        rows = [b"".join(colour * CELL for colour in row) for row in self.cells]
        art.save(path or f"{FOLDER}{self.name}Small.png", [row for row in rows for _ in range(CELL)], f"{FOLDER}{self.name}.png")

    def stretch(self, left, top, x, y, width, height):
        """Draws one clean column of the full picture over and over."""
        for column in range(width):
            self.copy(left, top, 1, height, x + column, y)

class TallerPicture(Picture):
    """The full picture with room for one more storey. What is above the cut moves up."""
    def __init__(self, name, storey):
        full = art.read(f"{FOLDER}{name}.png")
        super().__init__(name, -(-len(full[0]) // (4 * CELL)), len(full) // CELL + storey)
        self.storey = storey

    def open(self, left, right, cut):
        self.copy(left, 0, right - left, cut, left, 0)
        self.copy(left, cut, right - left, len(self.full) - cut, left, cut + self.storey)

    def save(self):
        super().save(f"Resources/StationFronts/{self.name}Large.png")

def harbor():
    small = Picture("Harbor", 56, 50)
    small.copy(25, 48, 14, 3, 14, 0)
    small.copy(43, 48, 14, 3, 28, 0)
    small.copy(0, 57, 28, 10, 0, 3)
    small.copy(52, 57, 28, 10, 28, 3)
    small.copy(4, 67, 3, 32, 4, 13)
    small.copy(73, 67, 3, 32, 49, 13)
    small.stretch(8, 67, 7, 13, 42, 32)
    small.copy(20, 64, 41, 12, 7, 10)
    small.copy(10, 78, 16, 15, 9, 24)
    small.copy(32, 77, 16, 22, 30, 23)
    small.copy(0, 99, 55, 5, 0, 45)
    small.copy(117, 99, 1, 5, 55, 45)
    small.save()

def subway():
    small = Picture("SubwayStation", 56, 50)
    small.copy(0, 49, 28, 5, 0, 0)
    small.copy(92, 49, 28, 5, 28, 0)
    small.copy(35, 42, 50, 12, 3, 5)
    small.copy(7, 67, 5, 29, 3, 17)
    small.copy(108, 67, 5, 29, 48, 17)
    small.copy(36, 67, 48, 9, 4, 17)
    small.copy(40, 76, 40, 20, 8, 26)
    for side in (8, 45):
        small.fill(30, 60, side, 26, 3, 15)
        small.fill(8, 91, side, 41, 3, 1)
        small.fill(8, 92, side, 42, 3, 4)
    small.copy(4, 96, 28, 4, 0, 46)
    small.copy(88, 96, 28, 4, 28, 46)
    small.save()

def airport():
    small = Picture("Airport", 78, 44)
    small.copy(39, 55, 16, 12, 0, 0)
    small.copy(183, 55, 16, 12, 62, 0)
    small.copy(96, 55, 45, 12, 16, 0)
    small.fill(96, 55, 61, 0, 1, 12)
    small.copy(39, 67, 39, 5, 0, 12)
    small.copy(160, 67, 39, 5, 39, 12)
    small.copy(43, 85, 27, 21, 6, 17)
    small.copy(70, 85, 36, 21, 33, 17)
    small.copy(190, 85, 3, 21, 69, 17)
    small.copy(0, 106, 77, 6, 0, 38)
    small.copy(199, 106, 1, 6, 77, 38)
    small.save()

def factory():
    small = Picture("Factory", 82, 53)
    for tooth in (4, 32):
        small.copy(4, 45, 28, 22, tooth, 0)
    small.copy(145, 18, 16, 16, 61, 3)
    small.copy(148, 64, 18, 3, 60, 19)
    small.fill(4, 67, 60, 19, 1, 3)
    small.copy(4, 67, 74, 3, 4, 22)
    for bricks in range(6, 78, 8):
        small.copy(60, 84, 8, 24, bricks, 25)
    small.copy(4, 84, 2, 24, 4, 25)
    small.fill(4, 67, 76, 25, 2, 24)
    small.copy(9, 89, 14, 12, 9, 30)
    small.copy(98, 77, 30, 12, 27, 28)
    small.copy(98, 99, 30, 9, 27, 40)
    small.copy(136, 88, 14, 20, 60, 29)
    small.copy(0, 108, 82, 4, 0, 49)
    small.save()

def tall_harbor():
    tall = TallerPicture("Harbor", 20)
    tall.open(0, 81, 77)
    tall.copy(0, 77, 76, 20, 0, 77)
    tall.copy(10, 77, 16, 20, 32, 77)
    tall.open(81, 118, 28)
    tall.copy(81, 28, 37, 20, 81, 28)
    tall.save()

def tall_subway():
    tall = TallerPicture("SubwayStation", 20)
    tall.open(0, 120, 58)
    for row in range(20):
        brick = 58 + row % 8
        tall.copy(0, brick, 120, 1, 0, 58 + row)
        for lamp in (16, 96):
            tall.copy(24, brick, 8, 1, lamp, 58 + row)
    for blue, lit in ((12, 28), (78, 94)):
        tall.copy(12, 76, 14, 14, blue, 61)
        tall.copy(94, 76, 14, 14, lit, 61)
    tall.copy(12, 76, 14, 14, 53, 61)
    tall.save()

def tall_airport():
    tall = TallerPicture("Airport", 17)
    tall.open(0, 37, 49)
    tall.copy(0, 49, 37, 14, 0, 49)
    tall.copy(0, 46, 37, 3, 0, 63)
    tall.open(37, 200, 72)
    tall.copy(37, 72, 163, 17, 37, 72)
    tall.stretch(72, 84, 46, 84, 25, 5)
    for row in range(84, 89):
        tall.copy(43, 80, 3, 1, 43, row)
    tall.save()

def tall_factory():
    tall = TallerPicture("Factory", 16)
    tall.open(0, 170, 70)
    for bricks in range(6, 158, 8):
        tall.copy(60, 86, 8, 16, bricks, 70)
    tall.copy(60, 86, 6, 16, 158, 70)
    tall.copy(4, 86, 2, 16, 4, 70)
    tall.copy(164, 72, 2, 16, 164, 70)
    for place, window in enumerate((9, 27, 9, 27, 27, 9, 27)):
        tall.copy(window, 89, 14, 12, 12 + 22 * place, 73)
    tall.save()

def tall_silo():
    tall = TallerPicture("Silo", 14)
    tall.open(0, 120, 35)
    tall.copy(38, 21, 44, 14, 38, 35)
    # The roof makes room for a bay. Only two thin masts stay, at its edges.
    for row in range(16):
        tall.cells[row] = [CLEAR] * 120
    tall.fill(46, 5, 39, 4, 1, 12)
    tall.fill(45, 0, 38, 2, 3, 2)
    tall.fill(45, 2, 38, 4, 3, 1)
    tall.fill(46, 5, 80, 9, 1, 7)
    tall.fill(66, 4, 79, 8, 3, 1)
    tall.fill(69, 3, 80, 6, 1, 2)
    tall.save()

class RaisedPicture(TallerPicture):
    """The full picture with one more storey for every level above the first."""
    def __init__(self, name, level, storey, cut):
        super().__init__(name, storey * (level - 1))
        self.level, self.one, self.cut = level, storey, cut
        self.open(0, len(self.cells[0]), cut)

    def storeys(self):
        return range(self.cut, self.cut + self.storey, self.one)

    def save(self):
        Picture.save(self, f"Resources/StationFronts/{self.name}{self.level}.png")

def plant_storeys(tall):
    for top in tall.storeys():
        for row in range(top, top + tall.one):
            tall.copy(0, 54, 60, 1, 0, row)
        tall.copy(4, 58, 15, 13, 4, top + 2)
        tall.copy(42, 58, 15, 13, 42, top + 2)
        tall.copy(5 if top == tall.cut else 43, 58, 12, 10, 24, top + 2)
        tall.copy(4, 68, 14, 2, 23, top + 12)

def tall_power(level):
    tall = RaisedPicture("PowerPlant", level, 16, 55)
    plant_storeys(tall)
    if level == 3:
        tall.copy(26, 10, 16, 21, 43, 6)
        for row in range(27, 39):
            tall.copy(26, 19 + (row - 27) % 12, 16, 1, 43, row)
    tall.save()

def tall_water(level):
    tall = RaisedPicture("WaterPlant", level, 16, 55)
    plant_storeys(tall)
    tall.save()

def tall_bank(level):
    tall = RaisedPicture("Bank", level, 15, 54)
    for top in tall.storeys():
        tall.copy(0, 39, 98, 15, 0, top)
    tall.save()

for raised in (tall_power, tall_water, tall_bank):
    for level in (2, 3):
        raised(level)

for draw in (harbor, subway, airport, factory, tall_harbor, tall_subway, tall_airport, tall_factory, tall_silo):
    draw()

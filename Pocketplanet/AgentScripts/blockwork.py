# A canvas for fronts in the style of Graphics/Blockwork. Measurements are in art pixels of 10 source pixels, from the bottom left.
import importlib.util, os

spec = importlib.util.spec_from_file_location("plots", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-plot-art.py"))
art = importlib.util.module_from_spec(spec)
spec.loader.exec_module(art)

CELL, CLEAR = 10, None
INK, NIGHT, SLATE, STEEL, MIST = (41, 52, 81), (53, 71, 105), (82, 103, 136), (128, 150, 172), (184, 203, 216)
CREAM, SHADE, AMBER, PALE = (255, 246, 216), (206, 185, 166), (255, 190, 74), (255, 229, 149)
COOL = {"K": (66, 119, 152), "M": (54, 87, 119), "O": (119, 201, 214), "P": (202, 246, 238), "Q": (171, 230, 223)}
WARM = {"K": (237, 146, 82), "M": (186, 102, 68), "O": AMBER, "P": CREAM, "Q": PALE}
POWER_BOLT = ("......#######.", ".....#######..", "....#######...", "....#######...", "...#######....", "...#######....", "..#######.....",
    ".#############", "..############", "......#######.", ".....#######..", ".....######...", "....#####.....", "....####......", "...###........",
    "...##.........", "..#...........")
WINDOW = ("AAAAAAAAAAAA", "AKKKKKHKKKKA", "AMMMMMHMMMMA", "HHHHHHHHHHHH", "AKOOPPHOOOOA", "AKOPPOHOOOOA", "AKPPQQHQQQQA", "AKQQQQHQQQQA",
    "AKQQQQHQQQQA", "AAAAAAAAAAAA")
DOOR = ("AAAAAAAAAAAAAA", "AAAAAAAAAAAAAA", "AAKKKKKKKKKKAA", "AAMMMMMMMMMMAA", "AAKOOOPPOOOOAA", "AAKOOPPOOOOOAA", "AAKOPPOOOOOOAA",
    "AAKPPQQQQQQQAA", "AAKQQQQQQQQQAA", "AAKQQQQQQQQQAA", "AAAAAAAAAAAOOA", "ASSSSSSSSSSOOA", "ASAAAAAAAAAOOA", "ASSSSSSSSSSOOA",
    "ASSSSSSSSSSSSA", "ASSSSSSSSSSSSA", "ASSSSSSSSSSSSA", "ASAAAAAAAAAASA", "ASSSSSSSSSSSSA", "AAAAAAAAAAAAAA")

class Front:
    def __init__(self, width, height):
        self.width, self.height = width, height
        self.rows = [[CLEAR] * width for _ in range(height)]

    def dot(self, x, y, colour):
        if 0 <= x < self.width and 0 <= y < self.height:
            self.rows[self.height - 1 - y][x] = colour

    def block(self, x, y, width, height, colour):
        for row in range(y, y + height):
            for column in range(x, x + width):
                self.dot(column, row, colour)

    def box(self, x, y, width, height, colour, edge=INK):
        self.block(x, y, width, height, edge)
        self.block(x + 1, y + 1, width - 2, height - 2, colour)

    def stamp(self, x, y, lines, colours):
        """Draws letters as colours. A point or an unknown letter stays clear."""
        for up, line in enumerate(reversed(lines)):
            for along, letter in enumerate(line):
                if letter in colours:
                    self.dot(x + along, y + up, colours[letter])

    def window(self, x, y, lit=False):
        self.stamp(x, y, WINDOW, {"A": INK, "H": NIGHT, **(WARM if lit else COOL)})

    def door(self, x, y, colour):
        self.stamp(x, y, DOOR, {"A": INK, "S": colour, **WARM})

    def round(self, x, y, width, height, colours, edge=INK):
        """Something round seen from the side: lit from the left, dark at the right."""
        light, middle, dark = colours
        self.block(x, y, width, height, edge)
        self.block(x + 1, y, width - 2, height, middle)
        self.block(x + 2, y, max(1, width // 6), height, light)
        self.block(x + width - 1 - max(1, width // 4), y, max(1, width // 4), height, dark)

    def save(self, path, like):
        clear = bytes(4)
        rows = [b"".join((clear if colour is CLEAR else bytes(colour) + b"\xff") * CELL for colour in row) for row in self.rows]
        art.save(path, [row for row in rows for _ in range(CELL)], like)

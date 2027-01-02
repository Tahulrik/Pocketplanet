"""Draws the sign of the build points, a gold coin with a hammer, and the counter frame that carries it."""
import pictures
import os

CLEAR = (0, 0, 0, 0)
NIGHT = (32, 48, 77, 255)
GOLD = (255, 202, 84, 255)
SHINE = (255, 236, 160, 255)
RUST = (219, 129, 56, 255)
WOOD = (150, 74, 46, 255)
COLOURS = {"=": WOOD, "#": NIGHT, "o": RUST, "+": GOLD, "*": SHINE, ".": CLEAR}

SIGN = """
.......######.......
.....##oooooo##.....
...##ooo****ooo##...
..##oo**+##+**oo##..
..#o**++####++++o#..
.#oo*++######+++oo#.
.#o*++++######+++o#.
#oo*+++++######++oo#
#o*+++++++######++o#
#o*++++++==######+o#
#o*+++++===+#####+o#
#o*++++===++++++++o#
#oo*++===++++++++oo#
.#o*+===+++++++++o#.
.#oo+==+++++++++oo#.
..#o++++++++++++o#..
..##oo++++++++oo##..
...##ooo++++ooo##...
.....##oooooo##.....
.......######.......
""".split()

COUNTER = "Graphics/Blockwork/Energy.png"
COUNTER_PIXEL = 4
WINDOW = [(x, y) for y in range(4, 24) for x in range(28, 48)]


def coin():
    return [[COLOURS[dot] for dot in row] for row in SIGN]


def counter(frame):
    rows = [row[::COUNTER_PIXEL] for row in frame[::COUNTER_PIXEL]]
    for (x, y), dot in zip(WINDOW, (dot for row in coin() for dot in row)):
        rows[y][x] = dot if dot != CLEAR else NIGHT
    return rows


def enlarge(rows, times):
    return [[dot for dot in row for _ in range(times)] for row in rows for _ in range(times)]


if __name__ == "__main__":
    pictures.save("Resources/Icons/Points.png", enlarge(coin(), 5), (.5, .5))
    path = os.path.join(pictures.ASSETS, COUNTER)
    pictures.write(path, enlarge(counter(pictures.read(path)), COUNTER_PIXEL))

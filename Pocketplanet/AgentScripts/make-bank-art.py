# Draws the small front that the bank starts with. Its level 2 is the picture StationFronts/Bank2, and make-landmark-art.py draws level 3 from that.
from blockwork import *

WALL, GROOVE, COLUMN, COLUMN_DARK = (243, 205, 141), (188, 121, 98), (255, 223, 154), (223, 171, 119)
COIN, COIN_DARK, WINE = (255, 213, 85), (230, 144, 48), (145, 61, 77)
WIDTH, HEIGHT = 64, 53
LETTERS = ("####...##..#...#.#..#", "#...#.#..#.##..#.#.#.", "#...#.#..#.#.#.#.##..", "####..####.#..##.#.#.", "#...#.#..#.#...#.#..#", "####..#..#.#...#.#..#")

def steps(front):
    for step in range(2):
        for row, colour in enumerate((SLATE, STEEL, CREAM)):
            front.block(step, step * 3 + row, WIDTH - 2 * step, 1, colour)

def column(front, x):
    front.block(x, 6, 7, 24, CREAM)
    front.block(x + 3, 8, 2, 20, COLUMN)
    front.block(x + 5, 8, 2, 20, COLUMN_DARK)
    for end in (6, 28):
        front.block(x - 1, end, 9, 2, CREAM)
        front.block(x - 1, end, 9, 1, WALL)

def wall(front):
    front.block(3, 6, 58, 24, GROOVE)
    front.block(4, 6, 56, 24, WALL)
    for joint in (11, 17, 23):
        front.block(4, joint, 56, 1, COLUMN_DARK)
    for x, lit in ((11, False), (41, True)):
        front.window(x, 13, lit)
        front.block(x - 1, 11, 14, 2, GROOVE)
        front.block(x - 1, 23, 14, 1, CREAM)
    front.block(24, 6, 16, 21, CREAM)
    front.block(22, 27, 20, 2, SLATE)
    front.door(25, 6, WINE)
    for x in (4, 53):
        column(front, x)

def roof(front):
    for level in range(6):
        inset = level * 4
        front.block(inset, 40 + level * 2, WIDTH - 2 * inset, 2, SLATE)
        front.block(inset, 41 + level * 2, WIDTH - 2 * inset, 1, INK)
        for edge in (inset, WIDTH - 1 - inset):
            front.dot(edge, 40 + level * 2, INK)
    front.block(1, 30, 62, 10, GROOVE)
    front.block(1, 31, 62, 8, WALL)
    front.block(0, 36, WIDTH, 4, CREAM)
    front.block(0, 39, WIDTH, 1, INK)
    for tooth in range(2, 62, 5):
        front.block(tooth, 33, 3, 2, CREAM)
    front.box(16, 29, 32, 11, NIGHT)
    front.stamp(21, 31, LETTERS, {"#": CREAM})
    front.box(27, 41, 10, 10, COIN)
    for x in (27, 36):
        for y in (41, 50):
            front.dot(x, y, SLATE)
    front.block(31, 43, 2, 6, COIN_DARK)
    front.block(29, 47, 1, 2, CREAM)

front = Front(WIDTH, HEIGHT)
steps(front)
wall(front)
roof(front)
front.save("Graphics/Blockwork/Bank.png", "Graphics/Blockwork/Bank.png")

# Draws the symbols for the cards of the Build menu and for the upgrades of homes. They are one set: 24 x 24 pixels, light
# from the top left, a dark outline and around it a light rim that keeps the shape clear of the dark cards.
import sys
sys.dont_write_bytecode = True
art = __import__("make-plot-art")

SIZE, SCALE, SIGN_SCALE = 24, 4, 3
INK, CREAM, SHADE, WHITE = (35, 44, 72), (255, 246, 216), (221, 202, 166), (255, 255, 255)
RED, ROSE, WINE = (235, 87, 80), (255, 138, 116), (178, 56, 68)
GOLD, LEMON, AMBER = (255, 190, 74), (255, 226, 128), (222, 138, 50)
GREEN, LIME, MOSS = (84, 184, 108), (144, 222, 134), (48, 128, 88)
BLUE, SKY, NAVY = (72, 138, 222), (132, 198, 250), (48, 92, 168)
STEEL, SILVER, SLATE = (146, 164, 188), (200, 214, 228), (92, 110, 144)
BROWN, TAN, EARTH = (168, 104, 70), (208, 146, 98), (118, 72, 56)
OLIVE, SAGE, KHAKI = (118, 138, 74), (164, 182, 104), (82, 98, 58)
GLASS = (164, 232, 230)

class Canvas:
    def __init__(self):
        self.pixels = {}

    def rect(self, left, top, right, bottom, colour):
        for y in range(top, bottom + 1):
            for x in range(left, right + 1):
                self.pixels[x, y] = colour

    def shape(self, inside, colour):
        for y in range(SIZE):
            for x in range(SIZE):
                if inside(x + .5, y + .5):
                    self.pixels[x, y] = colour

    def disc(self, x, y, radius, colour):
        self.shape(lambda a, b: (a - x) ** 2 + (b - y) ** 2 <= radius ** 2, colour)

    def ring(self, x, y, inner, outer, colour):
        self.shape(lambda a, b: inner ** 2 <= (a - x) ** 2 + (b - y) ** 2 <= outer ** 2, colour)

    def polygon(self, points, colour):
        def inside(x, y):
            odd = False
            for (ax, ay), (bx, by) in zip(points, points[1:] + points[:1]):
                if (ay > y) != (by > y) and x < ax + (y - ay) * (bx - ax) / (by - ay):
                    odd = not odd
            return odd
        self.shape(inside, colour)

    def dots(self, colour, *places):
        for place in places:
            self.pixels[place] = colour

    def grid(self, left, top, rows, colours):
        for y, row in enumerate(rows):
            for x, key in enumerate(row):
                if key in colours:
                    self.pixels[left + x, top + y] = colours[key]

    def surround(self, colour, corners):
        near = [(1, 0), (-1, 0), (0, 1), (0, -1)] + ([(1, 1), (1, -1), (-1, 1), (-1, -1)] if corners else [])
        for x, y in list(self.pixels):
            for dx, dy in near:
                self.pixels.setdefault((x + dx, y + dy), colour)

BOLT = ("...##", "..##.", ".##..", "#####", "..##.", ".##..", "##...")

def house(c):
    c.rect(16, 3, 18, 9, STEEL)
    c.rect(4, 12, 19, 21, CREAM)
    c.rect(17, 12, 19, 21, SHADE)
    c.polygon([(12, 2), (22, 12), (22, 13), (2, 13), (2, 12)], RED)
    c.polygon([(12, 2), (12, 4), (4, 12), (2, 12)], ROSE)
    c.rect(2, 12, 21, 12, WINE)
    c.rect(6, 15, 9, 18, GLASS)
    c.dots(WHITE, (6, 15), (7, 15), (6, 16))
    c.rect(12, 15, 15, 21, BROWN)
    c.dots(LEMON, (14, 18))

def shop(c):
    c.rect(3, 10, 20, 21, CREAM)
    c.rect(18, 10, 20, 21, SHADE)
    for i in range(5):
        left, colour = 2 + i * 4, RED if i % 2 == 0 else WHITE
        c.rect(left, 3, left + 3, 9, colour)
        c.rect(left + 1, 10, left + 2, 10, colour)
    c.rect(2, 3, 21, 3, ROSE)
    c.rect(5, 13, 11, 18, GLASS)
    c.dots(WHITE, (5, 13), (6, 13), (7, 13), (5, 14), (6, 14), (5, 15))
    c.rect(14, 13, 17, 21, GREEN)
    c.dots(LEMON, (16, 17))

def restaurant(c):
    c.polygon([(3, 7), (21, 7), (12, 22.5)], GOLD)
    c.polygon([(3, 7), (7, 7), (12, 20), (12, 22.5)], LEMON)
    c.rect(2, 3, 21, 6, TAN)
    c.rect(2, 3, 21, 3, GOLD)
    c.rect(2, 6, 21, 6, BROWN)
    for x, y in ((7, 8), (14, 8), (10, 13)):
        c.rect(x, y, x + 2, y + 2, RED)
        c.dots(ROSE, (x, y))
    c.dots(MOSS, (11, 10), (12, 10), (11, 18), (12, 18))

def bank(c):
    c.polygon([(12, 1.5), (22, 7), (22, 9), (2, 9), (2, 7)], CREAM)
    c.rect(2, 8, 21, 8, SHADE)
    c.rect(11, 4, 12, 6, GOLD)
    c.rect(3, 9, 20, 18, SLATE)
    for left in (3, 8, 13, 18):
        c.rect(left, 9, left + 2, 18, CREAM)
        c.rect(left + 2, 9, left + 2, 18, SHADE)
    c.rect(3, 18, 20, 19, CREAM)
    c.rect(2, 20, 21, 21, SHADE)

def hospital(c):
    c.rect(2, 2, 21, 21, CREAM)
    c.rect(20, 2, 21, 21, SHADE)
    c.rect(2, 20, 21, 21, SHADE)
    c.rect(9, 4, 14, 19, RED)
    c.rect(4, 9, 19, 14, RED)
    c.rect(9, 4, 9, 9, ROSE)
    c.rect(4, 9, 9, 9, ROSE)
    c.rect(14, 15, 14, 19, WINE)
    c.rect(15, 14, 19, 14, WINE)

def fire(c):
    c.rect(2, 5, 15, 7, SILVER)
    for x in (4, 7, 10, 13):
        c.dots(INK, (x, 6), (x + 1, 6))
    c.rect(17, 5, 19, 6, BLUE)
    c.rect(2, 9, 21, 18, RED)
    c.rect(15, 7, 20, 9, RED)
    c.rect(2, 9, 14, 9, ROSE)
    c.rect(2, 17, 21, 18, WINE)
    c.rect(16, 9, 20, 12, GLASS)
    c.dots(WHITE, (16, 9), (17, 9), (16, 10))
    c.rect(2, 13, 14, 14, CREAM)
    c.rect(20, 15, 21, 15, LEMON)
    for x in (7, 17):
        c.disc(x, 19, 3, INK)
        c.disc(x, 19, 1.2, SILVER)

def police(c):
    c.polygon([(12, 1.5), (15, 4), (21, 4), (21, 13), (18, 18), (12, 22), (6, 18), (3, 13), (3, 4), (9, 4)], BLUE)
    c.polygon([(12, 1.5), (12, 22), (18, 18), (21, 13), (21, 4), (15, 4)], NAVY)
    c.grid(6, 6, (".....##.....", ".....##.....", "....####....", "############", ".##########.", "..########..", "..########..",
        "..########..", ".####..####.", ".##......##."), {"#": GOLD})
    c.dots(LEMON, (11, 6), (11, 7), (10, 8), (6, 9), (7, 9), (8, 9), (9, 9), (10, 9), (7, 10), (8, 10))

def military(c):
    c.rect(14, 7, 21, 8, KHAKI)
    c.rect(6, 5, 14, 11, OLIVE)
    c.rect(6, 5, 14, 5, SAGE)
    c.rect(9, 3, 12, 4, KHAKI)
    c.grid(8, 7, ("..#..", "#####", ".###.", ".#.#."), {"#": LEMON})
    c.rect(2, 12, 21, 15, OLIVE)
    c.rect(3, 12, 20, 12, SAGE)
    c.rect(2, 15, 21, 20, SLATE)
    c.rect(3, 21, 20, 21, SLATE)
    for x in (5, 10, 14, 19):
        c.disc(x, 18, 1.6, SILVER)

def silo(c):
    c.rect(2, 19, 21, 21, STEEL)
    for x in range(2, 22):
        if x // 2 % 2:
            c.rect(x, 19, x, 21, GOLD)
    c.polygon([(8, 11), (8, 18), (4, 18), (4, 15)], RED)
    c.polygon([(16, 11), (16, 18), (20, 18), (20, 15)], WINE)
    c.rect(8, 7, 15, 18, CREAM)
    c.rect(14, 7, 15, 18, SHADE)
    c.polygon([(12, 1), (16, 7), (16, 8), (8, 8), (8, 7)], RED)
    c.dots(ROSE, (11, 3), (10, 4), (10, 5), (9, 6))
    c.rect(10, 10, 13, 13, BLUE)
    c.dots(SKY, (10, 10), (11, 10), (10, 11))

def robot(c):
    c.rect(11, 2, 12, 5, STEEL)
    c.rect(10, 2, 13, 3, RED)
    c.rect(2, 10, 21, 15, SLATE)
    c.rect(4, 6, 19, 19, SILVER)
    c.rect(4, 6, 19, 6, WHITE)
    c.rect(18, 7, 19, 19, STEEL)
    c.rect(6, 9, 17, 13, INK)
    c.rect(7, 10, 9, 12, GOLD)
    c.rect(14, 10, 16, 12, GOLD)
    c.dots(LEMON, (7, 10), (14, 10))
    c.rect(7, 16, 16, 17, INK)
    c.dots(WHITE, *((x, y) for x in (8, 10, 12, 14) for y in (16, 17)))
    c.rect(8, 20, 15, 21, SLATE)

def factory(c):
    c.rect(4, 5, 7, 12, BROWN)
    c.rect(4, 5, 4, 12, TAN)
    c.rect(4, 7, 7, 8, CREAM)
    c.rect(4, 2, 9, 3, SILVER)
    c.rect(7, 1, 12, 2, SILVER)
    c.rect(2, 13, 21, 21, RED)
    for left in (9, 15):
        c.polygon([(left, 13), (left + 6.5, 7), (left + 6.5, 13)], RED)
        c.rect(left + 5, 8, left + 6, 12, WINE)
    c.rect(2, 13, 8, 13, ROSE)
    c.rect(2, 20, 21, 21, WINE)
    for left in (4, 10, 16):
        c.rect(left, 15, left + 3, 17, LEMON)

def airport(c):
    c.polygon([(12, 8), (22, 14), (22, 17), (12, 14), (2, 17), (2, 14)], SILVER)
    c.polygon([(12, 8), (22, 14), (22, 17), (12, 14)], STEEL)
    c.polygon([(12, 16), (17, 20), (17, 22), (12, 20.5), (7, 22), (7, 20)], BLUE)
    c.rect(10, 4, 13, 20, WHITE)
    c.rect(13, 4, 13, 20, SILVER)
    c.rect(11, 2, 12, 3, WHITE)
    c.rect(10, 5, 13, 6, NAVY)
    for x in (5, 17):
        c.rect(x, 11, x + 1, 13, BLUE)

def harbor(c):
    c.ring(12, 11, 7.2, 10.4, BLUE)
    c.pixels = {(x, y): colour for (x, y), colour in c.pixels.items() if y >= 14}
    c.polygon([(1, 15), (4, 10.5), (7.5, 15)], BLUE)
    c.polygon([(16.5, 15), (20, 10.5), (23, 15)], BLUE)
    c.rect(9, 2, 14, 6, BLUE)
    c.rect(11, 3, 12, 5, INK)
    c.rect(11, 7, 12, 21, BLUE)
    c.rect(7, 8, 16, 9, BLUE)
    c.rect(7, 8, 16, 8, SKY)
    c.rect(11, 10, 11, 20, SKY)
    c.rect(9, 2, 14, 2, SKY)

def subway(c):
    c.polygon([(5, 19), (8, 19), (5, 22), (2, 22)], STEEL)
    c.polygon([(19, 19), (16, 19), (19, 22), (22, 22)], STEEL)
    c.rect(4, 3, 19, 19, GREEN)
    c.rect(6, 2, 17, 2, LIME)
    c.rect(4, 3, 4, 18, LIME)
    c.rect(19, 3, 19, 19, MOSS)
    c.rect(4, 18, 19, 19, MOSS)
    c.rect(8, 3, 15, 5, LEMON)
    c.rect(6, 7, 11, 12, GLASS)
    c.rect(13, 7, 17, 12, GLASS)
    c.rect(12, 7, 12, 12, INK)
    c.dots(WHITE, (6, 7), (7, 7), (6, 8), (13, 7), (14, 7), (13, 8))
    c.rect(6, 15, 8, 16, LEMON)
    c.rect(15, 15, 17, 16, LEMON)

def bridge(c):
    c.rect(2, 18, 21, 21, BLUE)
    c.dots(SKY, (2, 18), (3, 18), (9, 18), (10, 18), (14, 18), (20, 18), (12, 20), (13, 20), (3, 20), (19, 20))
    c.polygon([(6, 3), (6, 13), (2, 13), (2, 10)], INK)
    c.polygon([(17, 3), (18, 3), (22, 10), (22, 13), (17, 13)], INK)
    c.rect(7, 4, 16, 12, INK)
    for x, y in ((2, 10), (3, 8), (4, 6), (8, 5), (9, 7), (10, 9), (11, 9), (12, 9), (13, 9), (14, 7), (15, 5), (19, 6), (20, 8), (21, 10)):
        c.rect(x, y, x, y + 1, LEMON)
    for left in (5, 16):
        c.rect(left, 2, left + 2, 19, RED)
        c.rect(left, 2, left, 19, ROSE)
    c.rect(2, 13, 21, 15, STEEL)
    c.rect(2, 13, 21, 13, SILVER)

def entrance(c):
    c.rect(2, 3, 21, 21, STEEL)
    c.rect(2, 3, 3, 21, SILVER)
    c.rect(20, 3, 21, 21, SLATE)
    for x in range(2, 22):
        for y in range(3, 7):
            c.pixels[x, y] = GOLD if (x + y) // 3 % 2 else INK
    c.rect(5, 8, 18, 21, INK)
    for i in range(4):
        c.rect(5 + i * 3, 12 + i * 3, 18, 12 + i * 3, SLATE)
        c.rect(5, 12 + i * 3, 7 + i * 3, 21, SLATE)
        c.rect(5 + i * 3, 12 + i * 3, 7 + i * 3, 12 + i * 3, SILVER)
    for i in range(4):
        c.rect(8 + i * 3, 12 + i * 3, 18, 12 + i * 3, INK)

def bunker(c):
    c.rect(2, 2, 21, 4, GREEN)
    c.rect(2, 2, 21, 2, LIME)
    c.rect(2, 5, 21, 21, BROWN)
    c.dots(EARTH, (3, 7), (20, 8), (3, 13), (20, 15), (6, 6), (17, 6))
    c.polygon([(8, 7), (16, 7), (20, 11), (20, 20), (4, 20), (4, 11)], SILVER)
    c.polygon([(9, 9), (15, 9), (18, 12), (18, 18), (6, 18), (6, 12)], GOLD)
    c.rect(11, 9, 12, 10, WHITE)
    c.rect(7, 16, 16, 17, RED)
    c.rect(7, 15, 9, 15, WHITE)
    c.rect(7, 13, 7, 18, EARTH)
    c.rect(16, 15, 16, 18, EARTH)

def vault(c):
    c.rect(2, 2, 19, 19, STEEL)
    c.rect(2, 2, 19, 2, SILVER)
    c.rect(2, 2, 2, 19, SILVER)
    c.rect(4, 4, 17, 17, SLATE)
    c.ring(10.5, 10.5, 2.5, 5, SILVER)
    c.disc(10.5, 10.5, 1.6, GOLD)
    for x, y in ((10, 5), (10, 15), (5, 10), (15, 10)):
        c.dots(WHITE, (x, y))
    c.rect(4, 20, 6, 21, SLATE)
    for y in (20, 17, 14):
        c.rect(15, y, 21, y + 1, GOLD)
        c.rect(15, y, 19, y, LEMON)
        c.rect(15, y - 1, 21, y - 1, INK)

def generator(c):
    c.rect(4, 3, 6, 7, STEEL)
    c.rect(3, 2, 7, 3, SLATE)
    c.rect(11, 4, 18, 5, SLATE)
    c.rect(11, 4, 12, 7, SLATE)
    c.rect(17, 4, 18, 7, SLATE)
    c.rect(2, 7, 21, 18, RED)
    c.rect(2, 7, 21, 7, ROSE)
    c.rect(2, 17, 21, 18, WINE)
    c.rect(4, 19, 7, 21, SLATE)
    c.rect(16, 19, 19, 21, SLATE)
    c.grid(5, 9, BOLT, {"#": LEMON})
    c.rect(13, 10, 19, 11, INK)
    c.rect(13, 13, 19, 14, INK)

def resort(c):
    c.disc(5, 5, 3.2, LEMON)
    c.rect(2, 19, 21, 21, GOLD)
    c.rect(2, 19, 21, 19, LEMON)
    c.rect(12, 10, 13, 19, BROWN)
    c.shape(lambda x, y: y <= 12 and (x - 12.5) ** 2 / 92 + (y - 12) ** 2 / 72 <= 1, RED)
    c.shape(lambda x, y: y <= 12 and (x - 12.5) ** 2 / 30 + (y - 12) ** 2 / 72 <= 1, WHITE)
    c.shape(lambda x, y: y <= 12 and (x - 12.5) ** 2 / 5 + (y - 12) ** 2 / 72 <= 1, RED)
    c.polygon([(3, 15), (5, 15), (8, 18), (11, 18), (11, 19), (7, 19)], BLUE)
    c.polygon([(15, 17), (20, 17), (20, 19), (15, 19)], GREEN)

def power(c):
    c.rect(7, 2, 12, 3, WHITE)
    c.rect(10, 1, 16, 2, WHITE)
    c.polygon([(6, 5), (18, 5), (17, 11), (20, 22), (4, 22), (7, 11)], SILVER)
    c.polygon([(15, 5), (18, 5), (17, 11), (20, 22), (16, 22), (14, 11)], STEEL)
    c.rect(6, 5, 17, 5, SLATE)
    c.grid(8, 8, ("....###", "...###.", "..###..", ".###...", "#######", "...###.", "..###..", ".###...", ".##....", ".#....."), {"#": GOLD})
    for x, y in [place for place, colour in c.pixels.items() if colour == GOLD]:
        for place in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
            if c.pixels.get(place) in (SILVER, STEEL):
                c.pixels[place] = INK

def water(c):
    c.disc(12, 14.5, 7.4, BLUE)
    c.polygon([(12, 1.5), (18.5, 11.5), (5.5, 11.5)], BLUE)
    c.shape(lambda x, y: (x - 12) ** 2 + (y - 14.5) ** 2 <= 55 and (x - 10) ** 2 + (y - 12.5) ** 2 > 55, NAVY)
    c.rect(7, 13, 8, 16, SKY)
    c.rect(8, 17, 9, 18, SKY)
    c.dots(WHITE, (7, 13), (7, 14))
    c.dots(SKY, (11, 5), (10, 6), (10, 7), (9, 8))

def bigger_home(c):
    c.polygon([(12, 1.5), (19, 8), (5, 8)], GREEN)
    c.rect(10, 8, 13, 11, GREEN)
    c.dots(LIME, (11, 2), (10, 3), (9, 4), (8, 5), (7, 6), (6, 7))
    c.rect(5, 16, 18, 21, CREAM)
    c.rect(17, 16, 18, 21, SHADE)
    c.polygon([(12, 11.5), (21, 16), (21, 18), (3, 18), (3, 16)], RED)
    c.rect(10, 11, 13, 11, INK)
    c.rect(10, 19, 13, 21, BROWN)

def look(c):
    c.polygon([(19, 2), (22, 5), (14, 14), (10, 10)], TAN)
    c.polygon([(22, 5), (14, 14), (12, 12), (20.5, 3.5)], BROWN)
    c.polygon([(10, 9), (15, 14), (12.5, 16.5), (7.5, 11.5)], SILVER)
    c.polygon([(7.5, 11.5), (12.5, 16.5), (9, 20), (2, 22), (4, 15)], RED)
    c.polygon([(7.5, 11.5), (9, 13), (4, 19), (2, 22), (4, 15)], ROSE)

def office(c):
    c.rect(8,3,15,7,AMBER)
    c.rect(10,5,13,7,INK)
    c.rect(3,8,20,20,BROWN)
    c.rect(3,7,20,12,GOLD)
    c.rect(3,13,20,14,EARTH)
    c.rect(10,12,13,15,WHITE)

def attraction(c):
    c.polygon([(12,1),(15,8),(23,8),(17,14),(19,22),(12,17),(5,22),(7,14),(1,8),(9,8)], GOLD)
    c.rect(11,7,12,11,LEMON)
    c.rect(8,10,10,11,LEMON)

def cart(c):
    c.rect(2,4,6,6,GOLD)
    for i in range(10):
        c.rect(5+i//3,5+i,7+i//3,5+i,CREAM)
    for i in range(7):
        c.rect(7+i//3,7+i,21-i//3,7+i,SKY)
    for x in (11,16):
        c.rect(x,7,x+1,13,BLUE)
    c.rect(8,10,20,10,BLUE)
    c.rect(8,14,19,15,CREAM)
    for x in (10,18):
        c.disc(x,19,2,GOLD)

def medicine(c):
    c.rect(11,3,12,21,GOLD)
    c.disc(12,4,2.4,LEMON)
    for x,y,w in ((6,6,10),(5,8,3),(6,10,11),(16,12,3),(9,14,9),(7,16,3),(9,18,5)):
        c.rect(x,y,x+w-1,y+1,LIME)
    c.rect(14,5,18,8,GREEN)
    c.dots(INK,(17,6))

def clock(c):
    c.disc(12,12,9,SKY)
    c.disc(12,12,7,CREAM)
    c.rect(11,6,12,12,INK)
    c.rect(12,11,16,12,INK)

def rainbow(c):
    for outer, colour in ((10.4, RED), (8.6, GOLD), (6.8, GREEN), (5, BLUE)):
        c.shape(lambda x, y: y <= 17 and 10 <= (x - 12) ** 2 + (y - 15) ** 2 <= outer ** 2, colour)
    for x in (5, 19):
        c.disc(x, 18, 3, WHITE)
        c.rect(x - 3, 19, x + 2, 20, SILVER)

def storm(c):
    c.disc(7, 9, 4.5, STEEL)
    c.disc(13, 7, 5.5, SILVER)
    c.disc(18, 10, 3.8, STEEL)
    c.rect(4, 10, 20, 13, SLATE)
    c.polygon([(13, 11), (17, 11), (14, 15), (17, 15), (9, 23), (11, 17), (8, 17)], GOLD)
    c.polygon([(13, 11), (14.5, 11), (10, 17), (8, 17)], LEMON)

def birds(c):
    for x, y, colour in ((12, 7, SKY), (6, 15, BLUE), (18, 16, BLUE)):
        c.polygon([(x - 5, y - 4), (x - 3, y - 4), (x, y), (x + 3, y - 4), (x + 5, y - 4), (x + 1, y + 3), (x - 1, y + 3)], colour)
        c.rect(x - 1, y - 1, x, y + 2, WHITE)
        c.dots(GOLD, (x - 1, y + 3), (x, y + 3))

def flame(c):
    c.polygon([(3, 15), (6, 8), (8, 11), (12, 6), (11, 1), (16, 5), (18, 12),
               (20, 9), (21, 16), (18, 20), (14, 22), (9, 22), (5, 20)], RED)
    c.polygon([(6, 16), (9, 12), (10, 15), (14, 8), (18, 16), (16, 20),
               (13, 22), (10, 22), (7, 20)], GOLD)
    c.polygon([(9, 19), (13, 14), (15, 19), (13, 22), (10, 22)], CREAM)
    c.rect(6, 3, 7, 4, GOLD)

def flare(c):
    c.polygon([(3, 10), (6, 8), (5, 3), (10, 5), (13, 1), (15, 6), (21, 5),
               (19, 10), (23, 13), (17, 15), (19, 21), (12, 18), (8, 22)], RED)
    c.disc(9, 15, 7, AMBER)
    c.disc(8, 14, 6, GOLD)
    c.disc(7, 13, 4, LEMON)
    c.grid(12, 5, BOLT, {"#": WHITE})

def debris(c):
    for x, y, length in ((8, 12, 10), (12, 13, 9), (15, 15, 5)):
        for i in range(length):
            c.rect(x + i, y - i, x + i + 1, y - i + 1, RED if i > 5 else GOLD)
    c.rect(2, 14, 14, 15, AMBER)
    c.rect(4, 11, 12, 18, SILVER)
    for x in (5, 9):
        c.rect(x, 12, x + 2, 14, BLUE)
        c.rect(x, 16, x + 2, 17, NAVY)
    c.rect(3, 6, 5, 8, SKY)
    c.rect(15, 19, 17, 21, STEEL)
    c.dots(WHITE, (4, 11), (5, 11), (4, 12), (3, 6), (15, 19))

def fireworks(c):
    for dx, dy, colour in ((0, -1, GOLD), (1, -1, RED), (1, 0, SKY), (1, 1, LIME), (0, 1, GOLD), (-1, 1, RED), (-1, 0, SKY), (-1, -1, LIME)):
        reach = 7 if dx and dy else 9
        for i in range(3, reach + 1):
            c.rect(11 + dx * i, 11 + dy * i, 12 + dx * i, 12 + dy * i, colour)
    c.rect(10, 10, 13, 13, WHITE)

def guest(c):
    c.polygon([(12, 1), (15, 8), (22.5, 8.5), (17, 13.5), (19, 21.5), (12, 17), (5, 21.5), (7, 13.5), (1.5, 8.5), (9, 8)], GOLD)
    c.polygon([(12, 1), (12, 12), (1.5, 8.5), (9, 8)], LEMON)
    c.polygon([(12, 12), (19, 21.5), (12, 17)], AMBER)

ICONS = {"Rainbow": rainbow, "Storm": storm, "Birds": birds, "Fireworks": fireworks, "Guest": guest, "Office": office, "Attraction": attraction, "House": house, "Shop": shop, "Restaurant": restaurant, "Bank": bank, "Hospital": hospital, "Fire": fire, "Police": police,
    "Military": military, "Silo": silo, "Robot": robot, "Factory": factory, "Airport": airport, "Harbor": harbor, "Subway": subway,
    "Bridge": bridge, "Entrance": entrance, "Bunker": bunker, "Vault": vault, "Generator": generator, "Resort": resort, "Power": power,
    "Water": water, "BiggerHome": bigger_home, "Look": look, "Flare": flare, "Debris": debris, "Flame": flame}

def icon(paint):
    canvas = Canvas()
    paint(canvas)
    canvas.surround(INK, corners=False)
    canvas.surround(CREAM, corners=True)
    return [[canvas.pixels.get((x, y), (0, 0, 0, 0)) for x in range(SIZE)] for y in range(SIZE)]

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
SIGN_INK = {".": (0, 0, 0, 0), "o": (41, 52, 81), "w": CREAM, "g": (88, 184, 112)}

def enlarge(image, scale):
    return [b"".join(bytes(colour if len(colour) == 4 else colour + (255,)) * scale for colour in row) for row in image for _ in range(scale)]

if __name__ == "__main__":
    for name, paint in ICONS.items():
        art.save(f"Resources/Icons/{name}.png", enlarge(icon(paint), SCALE), "Resources/ShopSigns/Market.png")
    sign = [[SIGN_INK[key] for key in row] for row in STORE_SIGN.split()]
    art.save("Resources/ShopSigns/Store.png", enlarge(sign, SIGN_SCALE), "Resources/ShopSigns/Market.png")

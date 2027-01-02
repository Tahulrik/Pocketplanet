# Draws the guests of the hotels, on the same template as the other special characters: 92 x 152, one picture from hair to shoes.
# "preview <file>" puts them next to older ones.
import os, re, sys, uuid
import pictures

WIDTH, HEIGHT = 92, 152
FOLDER = os.path.join(pictures.ASSETS, "Resources", "CitizenParts", "Special")
INK, CREAM, GOLD, GOLD_DARK = (41, 52, 81), (255, 246, 216), (255, 206, 92), (206, 148, 52)
EYE = (70, 176, 216)


class Person:
    def __init__(self, skin, blush, top=18):
        self.rows = [[(0, 0, 0, 0)] * WIDTH for _ in range(HEIGHT)]
        self.box(7, top, 78, 86 - top, skin)
        self.box(7, 80, 78, 6, blush)
        self.box(0, 88, 7, 32, skin)
        self.box(85, 88, 7, 32, skin)

    def box(self, x, y, width, height, colour):
        for row in range(y, y + height):
            for column in range(x, x + width):
                self.rows[row][column] = (*colour, 255)

    def eyes(self, colour=EYE):
        self.box(28, 51, 10, 10, colour)
        self.box(54, 51, 10, 10, colour)

    def clothes(self, body, shade, legs, shoes):
        self.box(7, 86, 78, 38, body)
        self.box(0, 88, 7, 22, shade)
        self.box(85, 88, 7, 22, shade)
        self.box(7, 118, 78, 6, shade)
        self.box(7, 124, 78, 20, legs)
        self.box(44, 130, 4, 14, tuple(int(part * .75) for part in legs))
        self.box(3, 142, 38, 9, shoes)
        self.box(51, 142, 38, 9, shoes)


def singer():
    person = Person((150, 96, 68), (132, 80, 60))
    hair, shine = (92, 48, 128), (150, 84, 184)
    person.box(3, 4, 86, 26, hair)
    person.box(0, 14, 12, 74, hair)
    person.box(80, 14, 12, 74, hair)
    person.box(12, 30, 20, 10, hair)
    person.box(12, 8, 34, 6, shine)
    person.box(3, 20, 4, 44, shine)
    person.eyes((116, 226, 190))
    person.box(38, 70, 16, 5, (196, 60, 92))
    person.clothes(GOLD, GOLD_DARK, (92, 48, 128), (240, 110, 150))
    for x, y in ((14, 92), (30, 100), (50, 92), (68, 102), (22, 110), (60, 112), (78, 92)):
        person.box(x, y, 5, 5, CREAM)
    person.box(84, 92, 8, 9, INK)
    person.box(85, 101, 6, 14, (128, 150, 172))
    return person

def investor():
    person = Person((250, 208, 160), (236, 182, 140), 28)
    hat, hair = (36, 66, 60), (222, 226, 226)
    person.box(1, 30, 12, 34, hair)
    person.box(79, 30, 12, 34, hair)
    person.box(17, 1, 58, 22, hat)
    person.box(17, 15, 58, 6, GOLD)
    person.box(4, 22, 84, 8, hat)
    person.eyes()
    for side in ((50, 47, 18, 3), (50, 62, 18, 3), (48, 47, 3, 18), (67, 47, 3, 18), (69, 64, 3, 18)):
        person.box(*side, GOLD)
    person.box(36, 72, 20, 4, (190, 84, 84))
    person.clothes((44, 104, 88), (32, 80, 70), (52, 58, 78), (30, 34, 52))
    person.box(36, 86, 20, 32, CREAM)
    person.box(42, 88, 8, 24, (200, 72, 62))
    person.box(14, 96, 12, 12, GOLD)
    person.box(18, 99, 4, 6, GOLD_DARK)
    return person

def engineer():
    person = Person((234, 180, 130), (214, 154, 110))
    hair, shine = (230, 112, 48), (250, 154, 76)
    for x, y, width in ((4, 8, 16), (22, 2, 16), (42, 6, 14), (58, 1, 16), (76, 9, 14)):
        person.box(x, y, width, 30 - y, hair)
        person.box(x, y, width - 6, 4, shine)
    person.box(2, 24, 10, 34, hair)
    person.box(80, 24, 10, 34, hair)
    person.box(7, 36, 78, 5, INK)
    for x in (22, 50):
        person.box(x, 30, 20, 16, INK)
        person.box(x + 3, 33, 14, 10, (119, 201, 214))
        person.box(x + 3, 33, 6, 4, (202, 246, 238))
    person.eyes((92, 124, 72))
    person.box(36, 71, 22, 5, CREAM)
    person.clothes((244, 246, 240), (206, 214, 218), (82, 103, 136), (120, 74, 54))
    person.box(43, 86, 4, 32, (206, 214, 218))
    person.box(56, 96, 18, 14, (206, 214, 218))
    person.box(60, 90, 4, 12, (200, 72, 62))
    person.box(67, 88, 4, 14, (76, 158, 208))
    return person

def naturalist():
    person = Person((198, 134, 92), (178, 114, 80), 28)
    hat, band, hair = (206, 176, 112), (92, 120, 66), (84, 50, 40)
    person.box(0, 28, 11, 72, hair)
    person.box(81, 28, 11, 72, hair)
    person.box(16, 5, 60, 20, hat)
    person.box(16, 17, 60, 6, band)
    person.box(0, 23, 92, 8, hat)
    person.box(60, 3, 6, 16, (240, 110, 150))
    person.box(64, 1, 6, 12, (255, 246, 216))
    person.eyes((74, 148, 84))
    person.box(36, 70, 20, 5, (166, 76, 70))
    person.clothes((116, 148, 82), (92, 120, 66), (176, 140, 92), (104, 66, 50))
    person.box(12, 94, 20, 14, (92, 120, 66))
    person.box(60, 94, 20, 14, (92, 120, 66))
    person.box(36, 86, 4, 20, INK)
    person.box(52, 86, 4, 20, INK)
    person.box(32, 104, 12, 12, INK)
    person.box(48, 104, 12, 12, INK)
    person.box(35, 108, 6, 5, (119, 201, 214))
    person.box(51, 108, 6, 5, (119, 201, 214))
    return person

def architect():
    person = Person((122, 78, 58), (104, 64, 50), 24)
    hair, shine, coat, scarf = (196, 200, 212), (236, 238, 242), (52, 84, 148), (236, 158, 60)
    for x, y, width in ((10, 12, 18), (24, 4, 20), (42, 1, 20), (60, 6, 20), (72, 14, 14)):
        person.box(x, y, width, 34 - y, hair)
        person.box(x + 2, y + 2, width - 10, 4, shine)
    person.box(3, 26, 9, 26, hair)
    person.box(80, 26, 9, 26, hair)
    person.box(72, 20, 18, 4, (255, 206, 92))
    person.box(86, 20, 5, 4, (240, 110, 150))
    for x in (22, 48):
        person.box(x, 45, 22, 20, (214, 66, 74))
        person.box(x + 4, 49, 14, 12, (226, 240, 238))
    person.box(44, 52, 4, 4, (214, 66, 74))
    person.eyes((84, 60, 48))
    person.box(36, 72, 18, 4, (150, 62, 66))
    person.clothes(coat, (38, 62, 116), (72, 66, 88), (150, 84, 56))
    person.box(4, 82, 84, 10, scarf)
    person.box(56, 90, 14, 30, scarf)
    person.box(56, 112, 14, 4, (198, 116, 42))
    person.box(20, 98, 18, 14, (38, 62, 116))
    person.box(26, 88, 2, 14, (72, 140, 80))
    person.box(23, 84, 8, 7, (214, 66, 74))
    person.box(78, 78, 9, 46, (150, 200, 232))
    person.box(78, 78, 9, 4, CREAM)
    person.box(81, 84, 2, 38, (96, 150, 200))
    return person

def walker():
    person = Person((238, 190, 148), (222, 150, 120), 24)
    curl, shine, cloak, clasp = (122, 72, 40), (170, 106, 60), (70, 122, 96), (255, 206, 92)
    for x, y, size in ((4, 16, 16), (16, 6, 18), (34, 2, 18), (52, 5, 18), (68, 14, 18), (2, 32, 12), (78, 32, 12), (24, 20, 14), (48, 22, 14)):
        person.box(x, y, size, size, curl)
        person.box(x + 3, y + 3, 6, 5, shine)
    person.eyes((96, 132, 72))
    person.box(20, 64, 8, 5, (222, 150, 120))
    person.box(64, 64, 8, 5, (222, 150, 120))
    person.box(36, 71, 20, 5, (160, 74, 64))
    person.clothes((232, 214, 168), (52, 96, 76), (134, 92, 60), (238, 190, 148))
    for x in (0, 62):
        person.box(x, 84, 30, 40, cloak)
    person.box(0, 84, 92, 8, cloak)
    person.box(30, 92, 3, 26, (52, 96, 76))
    person.box(59, 92, 3, 26, (52, 96, 76))
    person.box(42, 84, 8, 8, clasp)
    for x, y, width, height in ((40, 100, 12, 3), (40, 109, 12, 3), (40, 100, 3, 12), (49, 100, 3, 12)):
        person.box(x, y, width, height, clasp)
    for x in (5, 53):
        person.box(x, 141, 34, 4, curl)
        for toe in range(4):
            person.box(x + 7 + toe * 8, 147, 2, 4, (196, 140, 104))
    return person

def villain():
    person = Person((226, 206, 214), (204, 176, 192), 26)
    hair, streak, gown, collar = (38, 32, 52), (236, 240, 244), (104, 36, 84), (200, 48, 72)
    person.box(8, 10, 76, 22, hair)
    person.box(22, 0, 48, 14, hair)
    person.box(3, 22, 12, 34, hair)
    person.box(77, 22, 12, 34, hair)
    person.box(38, 0, 9, 32, streak)
    for side in ((0, 68, 12, 32), (80, 68, 12, 32), (8, 80, 10, 20), (74, 80, 10, 20)):
        person.box(*side, collar)
    person.eyes((150, 84, 184))
    for x, tilt in ((24, 44), (54, 44)):
        person.box(x, tilt, 16, 4, hair)
    for side in ((50, 47, 18, 3), (50, 62, 18, 3), (48, 47, 3, 18), (67, 47, 3, 18), (69, 64, 3, 16)):
        person.box(*side, GOLD)
    person.box(34, 71, 24, 5, collar)
    person.box(50, 69, 8, 3, collar)
    person.clothes(gown, (76, 26, 64), (76, 26, 64), (38, 32, 52))
    person.box(18, 86, 10, 14, collar)
    person.box(64, 86, 10, 14, collar)
    person.box(42, 90, 8, 8, GOLD)
    for x in (0, 85):
        person.box(x, 98, 7, 22, hair)
    person.box(54, 100, 30, 20, CREAM)
    person.box(54, 100, 30, 3, GOLD_DARK)
    person.box(54, 117, 30, 3, GOLD_DARK)
    for x, y, width in ((58, 106, 10), (72, 106, 8), (58, 111, 18)):
        person.box(x, y, width, 2, collar)
    return person

def gamer():
    person = Person((178, 120, 84), (158, 102, 72), 26)
    hair, cap, shade, glow = (44, 36, 48), (118, 76, 190), (86, 52, 146), (126, 240, 180)
    person.box(3, 24, 11, 40, hair)
    person.box(78, 24, 11, 40, hair)
    person.box(8, 4, 76, 26, cap)
    person.box(8, 24, 76, 6, shade)
    person.box(18, 30, 30, 7, hair)
    person.box(38, 9, 6, 14, CREAM)
    person.box(34, 13, 14, 6, CREAM)
    person.box(56, 10, 6, 6, (255, 110, 120))
    person.box(64, 15, 6, 6, glow)
    person.box(0, 44, 9, 22, INK)
    person.box(83, 44, 9, 22, INK)
    person.box(2, 50, 4, 10, glow)
    person.box(86, 50, 4, 10, glow)
    person.box(4, 64, 4, 12, INK)
    person.box(8, 73, 18, 4, INK)
    person.eyes((60, 150, 120))
    person.box(36, 71, 22, 5, CREAM)
    person.clothes((52, 62, 96), (36, 44, 72), (88, 98, 120), (126, 240, 180))
    heart = ("0110110", "1111111", "1111111", "0111110", "0011100", "0001000")
    for row, line in enumerate(heart):
        for column, filled in enumerate(line):
            if filled == "1":
                person.box(32 + column * 4, 92 + row * 4, 4, 4, (240, 84, 104))
    person.box(36, 96, 4, 4, (255, 190, 196))
    return person

def crown(person, x, width, jewel):
    person.box(x, 12, width, 8, GOLD)
    person.box(x, 18, width, 3, GOLD_DARK)
    for step in range(3):
        left = x + step * (width - 8) // 2
        person.box(left, 2, 8, 12, GOLD)
        person.box(left + 2, 0, 4, 4, jewel)

def ermine(person, top):
    person.box(3, top, 86, 9, CREAM)
    for x in range(8, 86, 14):
        person.box(x, top + 3, 3, 4, INK)

def penguin_king():
    coat, sheen, belly, beak, robe = (46, 66, 104), (74, 100, 146), (246, 248, 244), (246, 160, 52), (178, 44, 66)
    person = Person(coat, coat, 20)
    person.box(13, 20, 30, 5, sheen)
    person.box(16, 38, 26, 34, belly)
    person.box(50, 38, 26, 34, belly)
    person.box(26, 50, 40, 32, belly)
    person.box(26, 48, 9, 12, INK)
    person.box(57, 48, 9, 12, INK)
    person.box(28, 50, 3, 4, belly)
    person.box(59, 50, 3, 4, belly)
    person.box(36, 60, 20, 6, beak)
    person.box(40, 66, 12, 5, (214, 122, 36))
    for x in (26, 52):
        person.box(x, 73, 14, 5, (206, 212, 220))
    crown(person, 20, 52, (92, 196, 222))
    person.clothes(coat, (34, 50, 82), coat, beak)
    person.box(24, 90, 44, 52, belly)
    person.box(3, 92, 16, 48, robe)
    person.box(73, 92, 16, 48, robe)
    ermine(person, 84)
    person.box(41, 92, 10, 10, GOLD)
    person.box(44, 95, 4, 4, (92, 196, 222))
    person.box(85, 70, 5, 54, GOLD)
    person.box(82, 62, 10, 10, (92, 196, 222))
    return person

def kangaroo_queen():
    fur, shade, belly, gown, pearl = (196, 128, 78), (164, 100, 60), (240, 206, 160), (62, 112, 150), (250, 246, 236)
    person = Person(fur, shade, 30)
    for x in (10, 62):
        person.box(x, 2, 20, 34, fur)
        person.box(x + 6, 7, 8, 24, (232, 158, 142))
    person.box(28, 58, 36, 24, belly)
    person.box(39, 59, 14, 8, INK)
    person.box(44, 67, 4, 6, shade)
    person.box(38, 73, 16, 3, (150, 74, 64))
    for x in (22, 60):
        person.box(x, 46, 10, 11, INK)
        person.box(x + 2, 48, 3, 4, pearl)
    person.box(17, 43, 15, 3, INK)
    person.box(60, 43, 15, 3, INK)
    crown(person, 31, 30, (240, 110, 150))
    person.clothes(gown, (46, 86, 120), gown, shade)
    person.box(26, 104, 40, 28, belly)
    person.box(26, 102, 40, 5, GOLD)
    person.box(38, 92, 16, 14, fur)
    person.box(36, 86, 6, 9, fur)
    person.box(50, 86, 6, 9, fur)
    person.box(41, 97, 3, 3, INK)
    person.box(48, 97, 3, 3, INK)
    for x in range(20, 72, 8):
        person.box(x, 84, 5, 5, pearl)
    return person

def ringmaster():
    person = Person((240, 196, 152), (222, 166, 126), 28)
    hat, coat, shade, hair = (40, 36, 52), (196, 48, 60), (150, 34, 50), (62, 42, 38)
    person.box(3, 28, 9, 30, hair)
    person.box(80, 28, 9, 30, hair)
    person.box(18, 0, 56, 26, hat)
    person.box(18, 17, 56, 6, coat)
    person.box(5, 25, 82, 7, hat)
    person.eyes((92, 124, 72))
    person.box(28, 66, 36, 5, hair)
    person.box(23, 62, 7, 6, hair)
    person.box(62, 62, 7, 6, hair)
    person.box(38, 73, 16, 4, (150, 62, 66))
    person.clothes(coat, shade, CREAM, hat)
    person.box(34, 86, 24, 32, CREAM)
    person.box(38, 86, 16, 7, hat)
    for x in (24, 63):
        for y in (92, 101, 110):
            person.box(x, y, 5, 5, GOLD)
    for x in (0, 76):
        person.box(x, 86, 16, 5, GOLD)
    return person

def clown():
    person = Person((250, 240, 228), (236, 218, 208), 22)
    curl, shine, suit, dots = (240, 124, 44), (255, 172, 84), (92, 176, 226), (255, 214, 92)
    for x, y in ((0, 24), (0, 40), (4, 12), (74, 24), (74, 40), (70, 12)):
        person.box(x, y, 18, 18, curl)
        person.box(x + 3, y + 3, 6, 5, shine)
    person.box(34, 2, 24, 18, (88, 172, 98))
    person.box(28, 18, 36, 5, (64, 132, 80))
    person.box(54, 0, 6, 10, (240, 110, 150))
    for x in (26, 52):
        person.box(x, 46, 14, 20, (96, 150, 220))
    person.eyes(INK)
    person.box(39, 58, 14, 12, (222, 52, 60))
    person.box(42, 60, 4, 4, (255, 150, 150))
    person.box(26, 72, 40, 6, (222, 52, 60))
    person.box(32, 73, 28, 2, CREAM)
    person.clothes(suit, (66, 140, 196), dots, (222, 52, 60))
    person.box(3, 82, 86, 9, (240, 110, 150))
    for x in range(6, 86, 14):
        person.box(x, 84, 6, 7, CREAM)
    for x, y in ((16, 98), (38, 104), (62, 97), (24, 112), (72, 110)):
        person.box(x, y, 8, 8, dots)
    return person

def strongman():
    skin = (206, 142, 100)
    person = Person(skin, (184, 122, 84), 16)
    beard, leopard, spot = (54, 38, 40), (238, 184, 84), (134, 84, 44)
    person.box(18, 16, 20, 5, (228, 168, 126))
    person.eyes((84, 60, 48))
    person.box(25, 43, 16, 5, beard)
    person.box(51, 43, 16, 5, beard)
    person.box(24, 64, 44, 7, beard)
    person.box(18, 58, 8, 9, beard)
    person.box(66, 58, 8, 9, beard)
    person.clothes(skin, skin, leopard, (120, 62, 48))
    person.box(20, 86, 14, 20, leopard)
    person.box(7, 102, 78, 24, leopard)
    for x, y in ((24, 90), (14, 108), (34, 112), (54, 106), (72, 114), (20, 130), (62, 131)):
        person.box(x, y, 6, 5, spot)
    person.box(7, 120, 78, 7, (120, 62, 48))
    person.box(38, 118, 16, 11, GOLD)
    person.box(52, 92, 20, 3, (184, 122, 84))
    for x in (0, 83):
        person.box(x, 110, 9, 6, (120, 62, 48))
    return person

def acrobat():
    person = Person((226, 168, 122), (206, 140, 102), 22)
    hair, shine, suit, shade = (58, 40, 64), (98, 68, 108), (232, 86, 138), (186, 58, 108)
    person.box(3, 14, 86, 20, hair)
    person.box(3, 30, 8, 24, hair)
    person.box(81, 30, 8, 24, hair)
    for x in (6, 62):
        person.box(x, 2, 24, 18, hair)
        person.box(x + 4, 5, 9, 5, shine)
    person.box(7, 32, 78, 5, GOLD)
    person.box(42, 28, 8, 10, (116, 226, 190))
    person.eyes((60, 150, 120))
    for x in (22, 62):
        person.box(x, 62, 8, 5, (240, 130, 130))
    person.box(37, 70, 18, 5, (190, 60, 84))
    person.clothes(suit, shade, CREAM, suit)
    for row in range(8):
        person.box(44 - row * 4, 88 + row * 3, 5 + row * 8, 3, GOLD if row % 2 else suit)
    for x in (12, 74):
        person.box(x, 90, 6, 6, CREAM)
    person.box(0, 116, 92, 8, (116, 226, 190))
    return person

def mime():
    person = Person((246, 246, 244), (226, 226, 228), 26)
    hair, beret = (36, 34, 46), (44, 52, 84)
    person.box(3, 24, 10, 38, hair)
    person.box(79, 24, 10, 38, hair)
    person.box(8, 8, 80, 18, beret)
    person.box(20, 3, 50, 8, beret)
    person.box(44, 0, 6, 5, beret)
    person.box(13, 26, 66, 5, hair)
    person.eyes(INK)
    for x in (31, 57):
        person.box(x, 41, 4, 8, INK)
        person.box(x, 63, 4, 9, INK)
    person.box(38, 72, 16, 5, (200, 48, 72))
    person.clothes(CREAM, (226, 226, 228), (40, 42, 58), INK)
    for y in range(88, 118, 10):
        person.box(0, y, 92, 5, INK)
    for x in (22, 62):
        person.box(x, 86, 7, 40, (200, 48, 72))
    for x in (0, 85):
        person.box(x, 110, 7, 10, (255, 255, 255))
    return person

def magician():
    person = Person((140, 90, 64), (120, 74, 54), 26)
    hat, fold, cape, lining = (76, 60, 156), (112, 92, 198), (44, 38, 92), (236, 158, 60)
    for row in range(8):
        person.box(34 - row * 3, row * 3, 24 + row * 6, 3, hat)
    person.box(2, 24, 88, 8, hat)
    person.box(12, 20, 68, 5, GOLD)
    for x, y in ((40, 6), (28, 13), (54, 13)):
        person.box(x + 2, y, 3, 7, GOLD)
        person.box(x, y + 2, 7, 3, GOLD)
    person.eyes(GOLD)
    person.box(26, 43, 14, 4, (38, 28, 36))
    person.box(52, 43, 14, 4, (38, 28, 36))
    person.box(34, 68, 24, 4, (38, 28, 36))
    person.box(41, 76, 10, 9, (38, 28, 36))
    person.clothes((112, 92, 198), hat, (44, 38, 92), GOLD_DARK)
    for x in (0, 76):
        person.box(x, 84, 16, 48, cape)
    person.box(14, 90, 4, 42, lining)
    person.box(74, 90, 4, 42, lining)
    for x, y in ((32, 96), (54, 102), (40, 110)):
        person.box(x + 2, y, 3, 7, GOLD)
        person.box(x, y + 2, 7, 3, GOLD)
    person.box(84, 92, 4, 32, INK)
    person.box(84, 88, 4, 6, CREAM)
    return person

def explorer(skin, shade, suit):
    person = Person(skin, shade, 27)
    person.box(15, 18, 62, 18, skin)
    for x in (20, 64):
        person.box(x, 8, 6, 13, shade)
        person.box(x-3, 1, 12, 12, GOLD)
        person.box(x-1, 2, 5, 4, CREAM)
    for x in (15, 51):
        person.box(x, 41, 26, 22, INK)
        person.box(x+5, 37, 16, 30, INK)
        person.box(x+5, 43, 7, 7, CREAM)
        person.box(x+15, 54, 4, 4, EYE)
    person.box(40, 73, 12, 4, INK)
    person.clothes(suit, INK, (68, 87, 120), INK)
    person.box(7, 86, 78, 7, CREAM)
    person.box(43, 93, 6, 25, INK)
    person.box(58, 97, 13, 9, GOLD)
    return person

GUESTS = (("Alien_Luma", "Luma", lambda: explorer((148,238,172), (72,194,158), (105,92,190))),
    ("Alien_Orbi", "Orbi", lambda: explorer((194,170,248), (140,107,205), (42,172,184))),
    ("Alien_Vela", "Vela", lambda: explorer((132,220,253), (69,143,205), (226,101,132))),
    ("Alien_Pico", "Pico", lambda: explorer((255,193,113), (215,127,81), (46,172,145))),
    ("Guest_Stella", "Stella Nova", singer), ("Guest_Goldie", "Goldie Penny", investor),
    ("Guest_Bolt", "Professor Bolt", engineer), ("Guest_Fern", "Fern Wilder", naturalist),
    ("Guest_Archie", "Archie Beam", architect), ("Guest_Pip", "Pip Longway", walker),
    ("Guest_Baroness", "Baroness Monologue", villain), ("Guest_PlayerOne", "Player One", gamer),
    ("Guest_Pingu", "King Pingu", penguin_king), ("Guest_Kanguu", "Queen Kanguu", kangaroo_queen),
    ("Circus_Ringmaster", "Maestro Bravo", ringmaster), ("Circus_Clown", "Bobo Noodle", clown),
    ("Circus_Strongman", "Hugo Heavy", strongman), ("Circus_Acrobat", "Tilda Tumble", acrobat),
    ("Circus_Mime", "Silent Pierre", mime), ("Circus_Magician", "The Great Presto", magician))
TEMPLATE, TYPE = "Soldier_01", 9


def fresh(path, text):
    """A copy of a template's meta file with an id of its own, unless there is one already."""
    if os.path.exists(path):
        return re.search(r"guid: (\w+)", open(path, encoding="utf-8").read()).group(1)
    guid = uuid.uuid4().hex
    with open(path, "w", encoding="utf-8", newline="\n") as file:
        file.write(re.sub(r"guid: \w+", f"guid: {guid}", text, count=1))
    return guid

def save(name, shown, person):
    def old(ending):
        return open(os.path.join(FOLDER, TEMPLATE + ending), encoding="utf-8").read()
    path = os.path.join(FOLDER, name)
    pictures.write(path + ".png", person.rows)
    picture = fresh(path + ".png.meta", old(".png.meta").replace(TEMPLATE, name))
    template = re.search(r"guid: (\w+)", old(".png.meta")).group(1)
    prefab = old(".prefab").replace(TEMPLATE, name).replace(template, picture)
    prefab = re.sub(r"  type: \d+\n(  headgear: \d+\n)?(  displayName:.*\n)?", f"  type: {TYPE}\n  displayName: {shown}\n", prefab, count=1)
    with open(path + ".prefab", "w", encoding="utf-8", newline="\n") as file:
        file.write(prefab)
    fresh(path + ".prefab.meta", old(".prefab.meta"))


def preview(path):
    people = [pictures.read(os.path.join(FOLDER, name + ".png")) for name in ("Doctor Who 11", "Ninja_01")]
    people += [draw().rows for key, name, draw in GUESTS if key.startswith(("Alien_", "Circus_", "Guest_Pingu", "Guest_Kanguu"))] + [pictures.read(os.path.join(FOLDER, "Tronald Dump.png"))]
    sky = (108, 164, 222, 255)
    lines = [[colour if colour[3] > 128 else sky for person in people for colour in list(person[row]) + [(0, 0, 0, 0)] * 14] for row in range(HEIGHT)]
    pictures.write(path, [[colour for colour in line for _ in range(2)] for line in lines for _ in range(2)])


if __name__ == "__main__":
    if len(sys.argv) > 2 and sys.argv[1] == "preview":
        preview(sys.argv[2])
    else:
        for name, shown, draw in GUESTS:
            save(name, shown, draw())

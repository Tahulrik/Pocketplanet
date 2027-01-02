# Draws what the poorest and the richest residents wear: python make-wealth-outfits.py
# Same canvas as the other clothes, 92 by 152, where the body is 78 wide from x 6 and its clothes start at y 84.
import pictures

WIDTH, HEIGHT, LEFT, RIGHT, NECK, WAIST, FEET = 92, 152, 6, 84, 84, 120, 152
BLOCK = 6

def sheet():
    return [[(0, 0, 0, 0)] * WIDTH for _ in range(HEIGHT)]

def fill(image, x, y, across, down, colour):
    for row in range(max(y, 0), min(y + down, HEIGHT)):
        for column in range(max(x, 0), min(x + across, WIDTH)):
            image[row][column] = colour + (255,)

def body(image, top, legs, shoes):
    fill(image, LEFT, NECK, RIGHT - LEFT, WAIST - NECK, top)
    fill(image, LEFT, WAIST, RIGHT - LEFT, 24, legs)
    fill(image, LEFT, 144, RIGHT - LEFT, 8, shoes)

def rags(coat, patch, trousers):
    image = sheet()
    body(image, coat, trousers, (74, 60, 52))
    for x, y, colour in ((12, 96, patch), (54, 90, (150, 120, 70)), (60, 108, patch), (18, 126, (126, 100, 74)), (60, 132, (92, 104, 112))):
        fill(image, x, y, 3 * BLOCK, 2 * BLOCK, colour)
        fill(image, x, y, 3 * BLOCK, 2, (60, 48, 42))
    fill(image, 42, NECK, BLOCK, WAIST - NECK, (64, 50, 42))
    for x in (12, 36, 66):
        fill(image, x, 138, BLOCK, BLOCK, (196, 150, 118))
    return image

def patched():
    image = sheet()
    for x, y, colour in ((12, 102, (150, 112, 70)), (60, 126, (104, 92, 78))):
        fill(image, x, y, 3 * BLOCK, 2 * BLOCK, colour)
        fill(image, x, y, 3 * BLOCK, 2, (70, 54, 44))
    return image

def tie(colour):
    image = sheet()
    fill(image, 30, NECK, 30, BLOCK, (250, 248, 240))
    fill(image, 42, NECK, BLOCK, 26, colour)
    fill(image, LEFT, WAIST - 4, RIGHT - LEFT, 4, (96, 64, 44))
    fill(image, 42, WAIST - 4, BLOCK, 4, (242, 188, 66))
    return image

def pearls(colour):
    image = sheet()
    for x in range(24, 66, 2 * BLOCK):
        fill(image, x, NECK + 2, BLOCK, BLOCK, (250, 246, 236))
    fill(image, LEFT, WAIST - 6, RIGHT - LEFT, BLOCK, colour)
    fill(image, 42, WAIST - 6, BLOCK, BLOCK, (242, 188, 66))
    return image

def tuxedo(coat, trousers):
    image = sheet()
    body(image, coat, trousers, (12, 12, 20))
    for row in range(5):
        fill(image, 30 + row * 3, NECK + row * BLOCK, 30 - row * 6, BLOCK, (255, 255, 255))
    fill(image, 33, NECK, 24, BLOCK, (242, 188, 66))
    fill(image, 42, 102, BLOCK, 4, (242, 188, 66))
    fill(image, LEFT, WAIST - 4, RIGHT - LEFT, 4, (242, 188, 66))
    fill(image, 66, 96, BLOCK, BLOCK, (226, 50, 72))
    return image

def gown(dress, fold):
    image = sheet()
    fill(image, 12, NECK, 66, 12, (255, 226, 130))
    fill(image, LEFT, NECK + 6, RIGHT - LEFT, WAIST - NECK - 6, fold)
    fill(image, LEFT, WAIST - 6, RIGHT - LEFT, BLOCK, (255, 214, 92))
    fill(image, 0, WAIST, WIDTH, 32, dress)
    for x in range(0, WIDTH, 2 * BLOCK):
        fill(image, x, WAIST + 6, BLOCK, 20, fold)
    fill(image, 0, 146, WIDTH, 4, (255, 214, 92))
    return image

def top_hat():
    image = sheet()
    fill(image, 14, 0, 62, 26, (34, 34, 52))
    fill(image, 14, 18, 62, BLOCK, (242, 188, 66))
    fill(image, 2, 24, 86, BLOCK, (34, 34, 52))
    return image

def tiara():
    image = sheet()
    fill(image, 12, 20, 66, BLOCK, (242, 188, 66))
    for x, up in ((12, 6), (27, 10), (42, 16), (57, 10), (72, 6)):
        fill(image, x, 20 - up, BLOCK, up, (255, 226, 130))
    fill(image, 42, 20, BLOCK, BLOCK, (226, 50, 72))
    return image

def knit_cap():
    image = sheet()
    fill(image, LEFT, 10, RIGHT - LEFT, 18, (98, 92, 84))
    fill(image, LEFT, 24, RIGHT - LEFT, 8, (124, 114, 100))
    fill(image, 60, 12, 12, 10, (150, 112, 70))
    return image

RAGS = (((112, 88, 66), (88, 100, 92), (84, 76, 72)), ((92, 96, 84), (136, 104, 70), (92, 78, 66)), ((122, 98, 92), (140, 116, 78), (84, 84, 92)))
TIES = ((190, 60, 66), (52, 104, 168), (64, 132, 88))
COATS = (((34, 34, 52), (28, 28, 42)), ((36, 54, 104), (26, 38, 74)), ((110, 30, 52), (34, 30, 42)))
GOWNS = (((192, 62, 156), (164, 46, 134)), ((46, 142, 150), (32, 112, 126)), ((206, 54, 66), (166, 36, 54)))

outfits = {"AbysmalHatMan": knit_cap(), "WealthyHatMan": top_hat(), "WealthyHatWoman": tiara()}
for i in range(3):
    outfits[f"AbysmalMan{i}"] = outfits[f"AbysmalWoman{i}"] = rags(*RAGS[i])
    outfits[f"PoorMan{i}"] = outfits[f"PoorWoman{i}"] = patched()
    outfits[f"ComfortableMan{i}"] = tie(TIES[i])
    outfits[f"ComfortableWoman{i}"] = pearls(TIES[i])
    outfits[f"WealthyMan{i}"] = tuxedo(*COATS[i])
    outfits[f"WealthyWoman{i}"] = gown(*GOWNS[i])
for name, image in outfits.items():
    pictures.save(f"Resources/WealthOutfits/{name}.png", image, (0.5, 0.5))

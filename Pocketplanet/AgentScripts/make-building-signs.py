from blockwork import *
import pictures

icons = __import__("make-building-icons")
symbols = dict(icons.ICONS, Shop=icons.cart, Hospital=icons.medicine, Factory=icons.office, TimeMachine=icons.clock)

def alien(c):
    c.polygon([(5, 5), (9, 3), (15, 3), (19, 5), (21, 12), (14, 20), (10, 20), (3, 12)], icons.LIME)
    c.rect(8, 4, 14, 5, icons.GLASS)
    for x in (6, 13):
        c.rect(x, 9, x + 4, 13, icons.INK)
        c.rect(x + 1, 9, x + 2, 10, icons.WHITE)
    c.rect(10, 16, 13, 16, icons.MOSS)

symbols["Alien"] = alien

def raider(c):
    c.polygon([(2,4),(12,8),(21,4),(19,15),(12,21),(4,15)], icons.RED)
    c.polygon([(4,8),(10,11),(10,13),(6,12)], icons.INK)
    c.polygon([(20,8),(14,11),(14,13),(18,12)], icons.INK)
    c.rect(10,16,14,17,icons.WINE)

symbols["Raider"] = raider

def blockula(c):
    c.polygon([(1,5),(8,9),(9,6),(12,9),(15,6),(16,9),(22,5),(21,15),(16,14),(12,19),(8,14),(2,15)], icons.ROSE)
    c.rect(10,11,10,12,icons.WHITE)
    c.rect(13,11,13,12,icons.WHITE)

def zombie(c):
    c.rect(5, 4, 18, 19, icons.GREEN)
    c.rect(5, 4, 15, 7, icons.MOSS)
    c.rect(7, 10, 10, 12, icons.CREAM)
    c.rect(14, 9, 17, 12, icons.LEMON)
    c.rect(8, 15, 15, 17, icons.INK)
    c.rect(12, 15, 13, 16, icons.WHITE)

def wolf(c):
    c.polygon([(3,3),(10,7),(14,7),(21,3),(19,15),(12,21),(5,15)], icons.SLATE)
    c.rect(7, 10, 9, 12, icons.GOLD)
    c.rect(14, 10, 16, 12, icons.GOLD)
    c.rect(10, 15, 13, 17, icons.INK)

symbols.update(Blockula=blockula, Zombie=zombie, Wolf=wolf)

def sign(paint):
    f = Front(30, 28)
    f.box(1,0,28,28,NIGHT)
    f.box(0,1,30,26,NIGHT)
    f.block(2,1,26,26,NIGHT)
    f.block(2,25,26,2,STEEL)
    f.block(2,1,26,2,SLATE)
    for x in (2,26):
        for y in (4,22):
            f.block(x,y,2,2,AMBER)
    for y,row in enumerate(icons.icon(paint)):
        for x,col in enumerate(row):
            if len(col)==3:
                f.dot(x+3,25-y,col)
    return f

def mounted(paint, billboard):
    bottom = 12 if billboard else 0
    f = Front(40, bottom + 28)
    if billboard:
        for x in (8, 26):
            f.box(x, 2, 6, 12, SLATE)
            f.block(x + 1, 3, 2, 8, MIST)
            f.box(x - 2, 2, 10, 4, STEEL)
        f.box(0, 0, 40, 4, SLATE)
        f.block(1, 2, 38, 1, MIST)
    f.box(2, bottom, 36, 28, NIGHT)
    f.box(0, bottom + 24, 40, 4, STEEL)
    f.block(1, bottom + 26, 38, 1, MIST)
    f.box(0, bottom, 40, 4, SLATE)
    for x in (4, 33):
        f.block(x, bottom + 5, 3, 18, SLATE)
        for y in (6, 19):
            f.block(x, bottom + y, 3, 3, AMBER)
            f.block(x, bottom + y + 2, 3, 1, CREAM)
    canvas = icons.Canvas()
    paint(canvas)
    for (x, y), colour in canvas.pixels.items():
        f.dot(x + 8, bottom + 25 - y, colour)
    return f

def save_board(folder, key, board, scale):
    pixels = [[(*col,255) if col else (0,0,0,0) for col in row for _ in range(scale)]
              for row in board.rows for _ in range(scale)]
    pictures.save(f"Resources/Signs/{folder}{key}.png", pixels, (.5,0))

def planter(bloom):
    f = Front(26,12)
    f.box(1,0,24,5,(159,83,56))
    f.block(2,3,22,1,(243,166,88))
    for i, x in enumerate((2,7,12,17,22)):
        h = (6,8,7,8,6)[i]
        f.block(x,5,1,h-4,(47,105,73) if bloom else (102,69,55))
        f.block(x-1,5,3,1,(69,170,84) if bloom else (154,112,68))
        if bloom:
            f.box(x-2,h,5,4,((238,86,121),AMBER,CREAM)[i%3])
            f.block(x,h+1,1,1,NIGHT)
        else:
            f.block(x+1,h-1,2,1,(108,78,51))
    return f

def fascia(path, x, top, width, height, accent):
    """Build the inset band behind the category plate. The outer frame belongs to the building."""
    rows = art.read(path)
    base = rows[top * CELL][x * CELL * 4:x * CELL * 4 + 4]
    band = Front(width, height)
    band.block(0, 0, width, height, tuple(base[:3]))
    length = max(1, (width - 20) // 2)
    for edge in (2, width - length - 2):
        band.block(edge, height//2, length, 2, accent)
        band.block(edge, height//2-2, length, 1, STEEL)
    left, right = x * CELL * 4, (x + width) * CELL * 4
    for i, line in enumerate(band.rows):
        pixels = b"".join((bytes(c) + b"\xff") * CELL for c in line)
        for j in range((top+i)*CELL, (top+i+1)*CELL):
            rows[j] = rows[j][:left] + pixels + rows[j][right:]
    art.save(path, rows, path)

def marquees():
    block = "Graphics/Blockwork/"
    raised = "Resources/StationFronts/"
    for name, x, y, width, height, accent in (
        ("SubwayStation", 39, 44, 42, 9, icons.LIME),
        ("Airport", 96, 57, 45, 9, icons.SKY),
        ("Harbor", 21, 65, 39, 10, icons.SKY)):
        fascia(block + name + ".png", x, y, width, height, accent)
        fascia(raised + name + "Large.png", x, y, width, height, accent)
    fascia(block + "SubwayStationSmall.png", 7, 7, 42, 9, icons.LIME)
    fascia(block + "AirportSmall.png", 16, 2, 45, 9, icons.SKY)
    fascia(block + "HarborSmall.png", 8, 11, 39, 10, icons.SKY)
    fascia(block + "Bank.png", 17, 14, 30, 9, AMBER)
    for level in (2, 3):
        fascia(raised + f"Bank{level}.png", 21, 23, 56, 11, AMBER)
    fascia(block + "Factory.png", 11, 73, 58, 9, AMBER)
    fascia(raised + "FactoryLarge.png", 11, 89, 58, 9, AMBER)
    for region in ("Beach", "Country", "Ski"):
        fascia(block + region + "Hotel.png", 28, 46, 22, 7, AMBER)
        fascia(block + region + "GrandHotel.png", 18, 28, 44, 8, AMBER)

def planters():
    for key in ("Flowers", "Wilted"):
        board = planter(key == "Flowers")
        pixels = [[(*col,255) if col else (0,0,0,0) for col in row] for row in board.rows]
        pictures.save("Resources/Signs/"+key+".png", pixels, (.5,0))

if __name__ == "__main__":
    marquees()
    planters()
    for key, paint in symbols.items():
        if key in {"Rainbow","Storm","Birds","Fireworks","Guest","BiggerHome","Look"}:
            continue
        save_board("", key, sign(paint), 7)
        if key not in {"House", "Shop", "Restaurant", "Bunker", "Generator", "Vault"}:
            save_board("Mounted/", key, mounted(paint, False), 5)
        if key in {"Shop", "Restaurant"}:
            save_board("Billboard/", key, mounted(paint, True), 5)

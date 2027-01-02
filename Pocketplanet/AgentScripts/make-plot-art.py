"""Regenerates homes, shopfronts and their matching boards on each plot size."""
import os, struct, uuid, zlib

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
FRONTS, BOARDS = "Graphics/Blockwork/", "Resources/Abandoned/"
BOARD_SCALE = 5
FLOOR, BAY, SHOP_BAY = 150, 170, 160

def predict(kind, left, up, corner):
    if kind == 4:
        return min((left, up, corner), key=lambda v: abs(left + up - corner - v))
    return (0, left, up, (left + up) // 2)[kind]

# Rows that look the same are the same object, so they only have to be changed once.
def read(path):
    data = open(os.path.join(ASSETS, path), "rb").read()
    at, packed = 8, b""
    while at < len(data):
        size, kind = struct.unpack(">I4s", data[at:at + 8])
        body = data[at + 8:at + 8 + size]
        at += 12 + size
        if kind == b"IHDR":
            width, height, depth, colour = struct.unpack(">IIBB", body[:10])
            assert (depth, colour) == (8, 6), path
        elif kind == b"IDAT":
            packed += body
    raw, stride, before, seen, image = zlib.decompress(packed), width * 4, bytes(width * 4), {}, []
    for y in range(height):
        start = y * (stride + 1)
        kind, line = raw[start], bytearray(raw[start + 1:start + 1 + stride])
        if kind == 2 and not any(line):
            line = before
        elif kind:
            for x in range(stride):
                line[x] = (line[x] + predict(kind, line[x - 4] if x > 3 else 0, before[x], before[x - 4] if x > 3 else 0)) & 255
        before = bytes(line)
        image.append(seen.setdefault(before, before))
    return image

def each_row(image, change):
    done = {}
    for row in image:
        if row not in done:
            done[row] = change(row)
    return [done[row] for row in image]

def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

def write(path, image):
    previous, raw = None, []
    for row in image:
        raw.append(b"\2" + bytes(len(row)) if row == previous else b"\0" + row)
        previous = row
    head = struct.pack(">IIBBBBB", len(image[0]) // 4, len(image), 8, 6, 0, 0, 0)
    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", head) + chunk(b"IDAT", zlib.compress(b"".join(raw), 9)) + chunk(b"IEND", b""))

def save(path, image, like):
    full = os.path.join(ASSETS, path)
    os.makedirs(os.path.dirname(full), exist_ok=True)
    write(full, image)
    if os.path.exists(full + ".meta"):
        return
    lines = open(os.path.join(ASSETS, like + ".meta"), encoding="utf-8").read().split("\n")
    with open(full + ".meta", "w", encoding="utf-8", newline="\n") as file:
        file.write("\n".join(f"guid: {uuid.uuid4().hex}" if line.startswith("guid:") else line for line in lines))

def repeat_columns(image, start, width):
    return each_row(image, lambda row: row[:(start + width) * 4] + row[start * 4:])

def drop_columns(image, start, width):
    return each_row(image, lambda row: row[:start * 4] + row[(start + width) * 4:])

# Heights are measured from the ground, like in FacadeMap.
def repeat_floors(image, bottom, height):
    low, high = len(image) - bottom, len(image) - bottom - height
    return image[:low] + image[high:]

def drop_floors(image, bottom, height):
    low, high = len(image) - bottom, len(image) - bottom - height
    return image[:high] + image[low:]

def split(image, height, upper, lower):
    at = len(image) - height
    return upper(image[:at]) + lower(image[at:])

# The middle plot has one bay less than the widest two-storey shop.
def medium_shop(image, s=1):
    return split(image, 260 // s,
        lambda top: drop_columns(top, 560 // s, SHOP_BAY // s),
        lambda street: drop_columns(drop_columns(street, 815 // s, 40 // s), 690 // s, 120 // s))

def wide_block(image, s=1):
    return split(image, 250 // s,
        lambda top: repeat_columns(top, 380 // s, BAY // s),
        lambda street: repeat_columns(street, 560 // s, BAY // s))

SEVEN = 7 * FLOOR
def taller(image, s=1):
    return repeat_floors(image, 265 // s, SEVEN // s)

def shorter(image, s=1):
    return drop_floors(image, 265 // s, SEVEN // s)

def shops():
    import shop_fronts
    shop_fronts.draw()
    save(BOARDS + "ShopWide.png", drop_floors(read(BOARDS + "Bakery.png"), 400 // BOARD_SCALE, 2 * FLOOR // BOARD_SCALE), BOARDS + "Bakery.png")
    save(BOARDS + "ShopMedium.png", medium_shop(read(BOARDS + "Electric.png"), BOARD_SCALE), BOARDS + "Electric.png")

def home_fronts():
    import starter_fronts
    starter_fronts.draw()
    import skyline
    s = BOARD_SCALE
    flats, tower = read(BOARDS + "Apartment.png"), read(BOARDS + "Highrise.png")
    save(BOARDS + "TowerSmall.png", taller(flats, s), BOARDS + "Electric.png")
    save(BOARDS + "FlatsMedium.png", shorter(tower, s), BOARDS + "Electric.png")
    save(BOARDS + "FlatsWide.png", shorter(wide_block(tower, s), s), BOARDS + "Electric.png")
    save(BOARDS + "TowerWide.png", wide_block(tower, s), BOARDS + "Electric.png")
    skyline.draw()

if __name__ == "__main__":
    shops()
    home_fronts()

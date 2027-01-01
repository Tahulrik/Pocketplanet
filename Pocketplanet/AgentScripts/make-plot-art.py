# Draws the fronts of shops and homes for every plot from the existing ones: whole bays and floors are repeated or left
# out, and shops change colour with what they sell. FacadeMap knows the layouts. Run again after changing a source front.
import os, struct, sys, uuid, zlib

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
FRONTS, BOARDS = "Graphics/Blockwork/", "Resources/Abandoned/"
BOARD_SCALE = 5
FLOOR, BAY, SHOP_BAY, COTTAGE = 150, 170, 160, 6

# Wall and trim of each shop type.
SHOPS = {
    "General store": ((214, 196, 150, 255), (72, 150, 96, 255)),
    "Doughnuts": ((238, 146, 122, 255), (252, 190, 214, 255)),
    "Tool shop": ((206, 116, 74, 255), (250, 208, 96, 255)),
    "Barber": ((87, 167, 179, 255), (235, 87, 80, 255)),
    "Electronics": ((104, 137, 190, 255), (255, 190, 74, 255)),
    "Market": ((150, 190, 104, 255), (246, 138, 62, 255)),
    "Dealership": ((158, 170, 186, 255), (62, 118, 200, 255)),
    "Supermarket": ((240, 226, 196, 255), (226, 76, 88, 255)),
    "Auto mall": ((98, 112, 156, 255), (240, 112, 72, 255)),
    "Car plaza": ((166, 130, 190, 255), (255, 206, 92, 255)),
}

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

def paint(image, old, new, keep=()):
    swap = {bytes(a): bytes(b) for a, b in zip(old, new) if a != b}
    def change(y, row):
        pixels = [row[x:x + 4] for x in range(0, len(row), 4)]
        kept = [(l, r) for l, b, r, t in keep if b <= y < t]
        return b"".join(p if any(l <= x < r for l, r in kept) else swap.get(p, p) for x, p in enumerate(pixels))
    done = {}
    result = []
    for i, row in enumerate(image):
        y = len(image) - 1 - i
        key = (row, tuple(k for k in keep if k[1] <= y < k[3]))
        if key not in done:
            done[key] = change(y, row)
        result.append(done[key])
    return result

# The middle plot has one bay less than the widest two-storey shop.
def medium_shop(image, s=1):
    return split(image, 260 // s,
        lambda top: drop_columns(top, 560 // s, SHOP_BAY // s),
        lambda street: drop_columns(drop_columns(street, 815 // s, 40 // s), 690 // s, 120 // s))

# The bay right of the door, from the frame of its window to the next wall. Cottages lie a little further left.
def wider_home(image, left=0, s=1):
    return repeat_columns(image, (401 - left) // s, BAY // s)

# The canopy and the step reach past the first bay. In the copy the wall goes on instead.
def widest_home(image, left=0, s=1):
    start, width, door, strip = (41 - left) // s, BAY // s, 300 // s, 10 // s
    end = start + width
    def change(row):
        wall, seam = row[(start + 2) * 4:(start + 3) * 4], row[(end - strip) * 4:end * 4]
        plain = row[(end - 1) * 4:end * 4] == row[door * 4:(door + 1) * 4]
        return row[:(end - strip) * 4] + (wall * strip if plain else seam) + row[start * 4:]
    return each_row(wider_home(image, left, s), change)

def wide_block(image, s=1):
    return split(image, 250 // s,
        lambda top: repeat_columns(top, 380 // s, BAY // s),
        lambda street: repeat_columns(street, 560 // s, BAY // s))

SEVEN = 7 * FLOOR
def taller(image, s=1):
    return repeat_floors(image, 265 // s, SEVEN // s)

def shorter(image, s=1):
    return drop_floors(image, 265 // s, SEVEN // s)

def shop_fronts():
    small, wide, electric = read(FRONTS + "Barber.png"), read(FRONTS + "Bakery.png"), read(FRONTS + "Electric.png")
    medium = medium_shop(electric)
    # Lit windows and the door handle have the same yellow as the trim.
    glass = [(x, 280, x + 120, 380) for x in range(90, 730, SHOP_BAY)] + [(x, 80, x + 120, 180) for x in (130, 250, 570)] + [(400, 30, 540, 230)]
    for name, colours in SHOPS.items():
        like = FRONTS + "Barber.png"
        save(f"Resources/ShopFronts/{name}_Small.png", paint(small, SHOPS["Barber"], colours), like)
        save(f"Resources/ShopFronts/{name}_Medium.png", paint(medium, SHOPS["Electronics"], colours, glass), like)
        save(f"Resources/ShopFronts/{name}_Wide.png", paint(wide, SHOPS["Doughnuts"], colours), like)
    save(BOARDS + "ShopMedium.png", medium_shop(read(BOARDS + "Electric.png"), BOARD_SCALE), BOARDS + "Electric.png")

def home_fronts():
    for look in range(1, 5):
        house = read(f"{FRONTS}Townhouse{look}.png")
        like = f"{FRONTS}Townhouse{look}.png"
        left = COTTAGE if look > 2 else 0
        save(f"Resources/HomeFronts/House_Medium_{look}.png", wider_home(house, left), like)
        save(f"Resources/HomeFronts/House_Wide_{look}.png", widest_home(house, left), like)
    for look in range(1, 6):
        flats, tower = read(f"{FRONTS}Apartment{look}.png"), read(f"{FRONTS}Highrise{look}.png")
        like = f"{FRONTS}Highrise{look}.png"
        save(f"Resources/HomeFronts/Tower_Small_{look}.png", taller(flats), like)
        save(f"Resources/HomeFronts/Flats_Medium_{look}.png", shorter(tower), like)
        save(f"Resources/HomeFronts/Flats_Wide_{look}.png", shorter(wide_block(tower)), like)
        save(f"Resources/HomeFronts/Tower_Wide_{look}.png", wide_block(tower), like)
    s = BOARD_SCALE
    for name, left in (("Townhouse", 0), ("Cottage", COTTAGE)):
        boards = read(f"{BOARDS}{name}.png")
        save(f"{BOARDS}{name}Medium.png", wider_home(boards, left, s), BOARDS + "Electric.png")
        save(f"{BOARDS}{name}Wide.png", widest_home(boards, left, s), BOARDS + "Electric.png")
    flats, tower = read(BOARDS + "Apartment.png"), read(BOARDS + "Highrise.png")
    save(BOARDS + "TowerSmall.png", taller(flats, s), BOARDS + "Electric.png")
    save(BOARDS + "FlatsMedium.png", shorter(tower, s), BOARDS + "Electric.png")
    save(BOARDS + "FlatsWide.png", shorter(wide_block(tower, s), s), BOARDS + "Electric.png")
    save(BOARDS + "TowerWide.png", wide_block(tower, s), BOARDS + "Electric.png")

if __name__ == "__main__":
    shop_fronts()
    home_fronts()

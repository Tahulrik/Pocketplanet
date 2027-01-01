# Reads and writes the game's pictures, each with its import settings.
import os, struct, uuid, zlib

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
LIKE = "Resources/StationVehicles/PoliceCar.png"

def read(path):
    data = open(path, "rb").read()
    at, packed, palette = 8, b"", None
    while at < len(data):
        size, kind = struct.unpack(">I4s", data[at:at + 8])
        body = data[at + 8:at + 8 + size]
        at += 12 + size
        if kind == b"IHDR":
            width, height, depth, colour = struct.unpack(">IIBB", body[:10])
            assert depth == 8 and colour in (2, 6), (path, depth, colour)
        elif kind == b"IDAT":
            packed += body
    wide = 4 if colour == 6 else 3
    raw, stride, before, image = zlib.decompress(packed), width * wide, bytearray(width * wide), []
    for y in range(height):
        start = y * (stride + 1)
        line = bytearray(raw[start + 1:start + 1 + stride])
        for x in range(stride):
            left, corner = (line[x - wide], before[x - wide]) if x >= wide else (0, 0)
            line[x] = (line[x] + predict(raw[start], left, before[x], corner)) & 255
        image.append([tuple(line[x:x + wide]) + ((255,) if wide == 3 else ()) for x in range(0, stride, wide)])
        before = line
    return image

def predict(kind, left, up, corner):
    if kind == 4:
        return min((left, up, corner), key=lambda v: abs(left + up - corner - v))
    return (0, left, up, (left + up) // 2)[kind]

def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

def write(path, image):
    raw = b"".join(b"\0" + b"".join(map(bytes, line)) for line in image)
    head = struct.pack(">IIBBBBB", len(image[0]), len(image), 8, 6, 0, 0, 0)
    with open(path, "wb") as file:
        file.write(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", head) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b""))

def save(path, image, pivot):
    """The pivot is the point it turns around, as a share of its width and height."""
    path = os.path.join(ASSETS, path)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    write(path, image)
    guid = uuid.uuid4().hex
    if os.path.exists(path + ".meta"):
        guid = next(line for line in open(path + ".meta", encoding="utf-8") if line.startswith("guid:"))[5:].strip()
    changed = {"guid:": f"guid: {guid}", "  alignment:": "  alignment: 9",
        "  spritePivot:": f"  spritePivot: {{x: {pivot[0]:.6f}, y: {pivot[1]:.6f}}}"}
    lines = open(os.path.join(ASSETS, LIKE + ".meta"), encoding="utf-8").read().split("\n")
    with open(path + ".meta", "w", encoding="utf-8", newline="\n") as file:
        file.write("\n".join(next((new for start, new in changed.items() if line.startswith(start)), line) for line in lines))
    print(guid, path)

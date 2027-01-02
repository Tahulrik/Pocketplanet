"""Original terrain on the 40 x 22 lava grid, with four small blocks per cell."""
from random import Random
from blockwork import Front, INK, art

ROCK = [(173, 187, 193), (133, 152, 167), (99, 121, 145), (76, 94, 122), (55, 72, 100)]
GREEN = [(185, 222, 108), (126, 194, 85), (79, 156, 80), (54, 121, 85), (38, 90, 83)]
SNOW = [(255, 255, 251), (228, 245, 253), (184, 219, 239), (132, 177, 209), (93, 134, 177)]
PINES = [(100, 188, 94), (49, 140, 80), (32, 98, 79), (37, 67, 82)]
# Bounds of successive ledges, from the summit down.
RIDGES = [
    [(56, 104), (49, 111), (43, 116), (32, 122), (22, 130), (18, 142), (13, 146), (5, 151), (0, 160)],
    [(56, 104), (50, 109), (43, 126), (39, 130), (31, 136), (24, 140), (10, 145), (6, 155), (0, 160)],
    [(56, 104), (45, 110), (33, 115), (28, 122), (25, 137), (18, 141), (11, 150), (7, 153), (0, 160)]
]
HEIGHTS = [(88, 81, 69, 60, 53, 39, 31, 21, 12),
           (88, 76, 70, 56, 48, 41, 32, 18, 10),
           (88, 80, 71, 65, 50, 35, 29, 17, 9)]


def fir(f, x, y, size, snowy):
    f.block(x - 1, y, 3, 5, INK)
    f.block(x, y, 1, 4, (166, 112, 74))
    for k in range(size):
        half = size + 1 - k
        base = y + 3 + k * 3
        f.block(x - half, base, half * 2 + 1, 4, PINES[3])
        f.block(x - half + 1, base + 1, half * 2 - 1, 3, PINES[2])
        f.block(x - half + 1, base + 1, half, 3, PINES[1])
        f.block(x - half + 1, base + 3, half, 1, PINES[0])
        if snowy:
            f.block(x - half, base + 2, half * 2 + 1, 2, SNOW[2])
            f.block(x - half, base + 3, half + 1, 1, SNOW[0])
    f.block(x - 1, y + 3 + size * 3, 3, 3, SNOW[0] if snowy else PINES[1])


def rock_face(f, left, right, top, rng):
    h = top + 2
    f.block(left, 0, 3, h, INK)
    f.block(right - 3, 0, 3, h, INK)
    x = left + 2
    while x < right - 2:
        span = min(right - x - 2, rng.randrange(7, 19))
        tone = rng.choice([0, 1, 1] if x < 69 else [1, 2, 2, 3])
        peak = top - rng.choice((0, 2, 4))
        f.block(x, 0, span, peak, ROCK[tone + 1])
        f.block(x, 0, span * 2 // 3, peak, ROCK[tone])
        y = top - rng.randrange(5, 12)
        f.block(x, y, span // 2, 2, ROCK[max(0, tone - 1)])
        f.block(x + span - 2, y - 5, 2, 6, ROCK[min(4, tone + 2)])
        x += span


def ledge(f, left, right, top, coat, rng, deep):
    length = right - left
    f.block(left, top - 4, length, 4, INK)
    shade = 0 if left < 75 else 1
    f.block(left + 1, top - 3, length - 2, 3, coat[shade + 1])
    f.block(left + 1, top - 2, length - 3, 2, coat[shade])
    x = left + 2
    while x < right - 3:
        width = min(rng.randrange(3, 10), right - x - 1)
        depth = rng.randint(2, 9 if deep else 5)
        f.block(x, top - depth - 2, width, depth, coat[shade + 3])
        f.block(x, top - depth, width - 1, depth - 1, coat[shade + 1])
        f.block(x, top - depth + 1, width // 2, depth - 1, coat[shade])
        x += width + rng.randrange(1, 5)


def buttress(f, x, y, width, coat, rng):
    shift = rng.choice((-1, 1))
    for k in range(y):
        left = x + shift * ((y - k) // 6)
        w = width + (y - k) // 8
        f.block(left, k, w, 1, ROCK[3])
        f.block(left, k, w // 2, 1, ROCK[1])
        f.block(left, k, 3, 1, ROCK[0])
        f.block(left + w - 4, k, 4, 1, ROCK[4])
        if k % 13 < 4:
            f.block(left + w // 2 - 3, k, 5, 1, ROCK[2])
    ledge(f, x - 1, x + width + 1, y, coat, rng, True)


def mountain(variant, snowy):
    f = Front(160, 88)
    rng = Random(107 + variant)
    coat = SNOW if snowy else GREEN
    for i, ((left, right), top) in enumerate(zip(RIDGES[variant], HEIGHTS[variant])):
        if i == 0:
            f.block(left, 0, right - left, top - 1, ROCK[3])
            rock_face(f, left, right, top - 2, rng)
        else:
            a, b = RIDGES[variant][i - 1]
            f.block(left, 0, a - left, top - 1, ROCK[2])
            f.block(b, 0, right - b, top - 1, ROCK[3])
            rock_face(f, left, a + 8, top - 2, rng)
            rock_face(f, b - 8, right, top - 2, rng)
        if i == 0:
            ledge(f, left, right, top, coat, rng, True)
            continue
        a, b = RIDGES[variant][i - 1]
        reach = rng.randrange(4, 15)
        ledge(f, left, a + reach, top, coat, rng, snowy)
        ledge(f, b - rng.randrange(3, 12), right, top, coat, rng, snowy)
    for x, y, w in [(60, 75, 17), (84, 61, 24), (45, 50, 26), (69, 39, 15),
                    (94, 31, 25), (39, 22, 23), (59, 15, 36)]:
        buttress(f, x + rng.randrange(-4, 5), y - rng.randrange(6), w, coat, rng)
    for i, (x, y, w) in enumerate([
            (40, 61, 20), (27, 38, 27), (105, 25, 30), (19, 17, 26)]):
        x += rng.randrange(-5, 6)
        y += rng.randrange(-4, 5)
        ledge(f, x, x + w, y, coat, rng, snowy and i == 0)
        if i < 2 and snowy:
            continue
        for offset in range(5, w - 4, 9):
            if rng.random() < .62:
                fir(f, x + offset, y - 1, rng.randint(2, 4), snowy)
    for side in (-1, 1):
        for i in (2, 4, 6, 8):
            if snowy and i < 5:
                continue
            left, right = RIDGES[variant][i]
            x = left + 6 if side < 0 else right - 7
            y = HEIGHTS[variant][i] - 1
            if i != 2:
                fir(f, x - 7 * side, y, 2, snowy)
            fir(f, x, y, 3 if i == 2 else 4, snowy)
    path = "Graphics/Nature/Mountain_" + ("" if snowy else "Green_") + f"0{variant + 1}.png"
    # Each block fills a 4x4 compression tile. Width stays above Foliage's 600px tree cutoff.
    lines = [b"".join((bytes(color) + b"\xff" if color else bytes(4)) * 4 for color in row) for row in f.rows]
    art.save(path, [line for line in lines for _ in range(4)], path)


if __name__ == "__main__":
    for variant in range(3):
        mountain(variant, False)
        mountain(variant, True)

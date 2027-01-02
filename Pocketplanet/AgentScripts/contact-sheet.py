# Puts screenshots side by side: contact-sheet.py <out> <columns> <width of each> <pictures...>
import sys
import pictures

out, columns, wide, names = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4:]

def small(path):
    image = pictures.read(path)
    step = len(image[0]) / wide
    return [[image[int(y * step)][int(x * step)] for x in range(wide)] for y in range(int(len(image) / step))]

shots, rows = [small(name) for name in names], []
for first in range(0, len(shots), columns):
    line = shots[first:first + columns]
    blank = [(255, 255, 255, 255)] * wide
    for y in range(max(map(len, line))):
        rows.append([p for shot in line for p in (shot[y] if y < len(shot) else blank) + blank[:8]])
    rows += [[(255, 255, 255, 255)] * len(rows[-1])] * 8
width = max(map(len, rows))
pictures.write(out, [row + [(255, 255, 255, 255)] * (width - len(row)) for row in rows])

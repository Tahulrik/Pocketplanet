# Draws the small fronts that fire station, hospital, police and military base start with: the ground floor of the full
# picture with one window on either side of the door, and the sign on its roof. Run again after changing a full front.
import importlib.util, os

spec = importlib.util.spec_from_file_location("plots", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-plot-art.py"))
art = importlib.util.module_from_spec(spec)
spec.loader.exec_module(art)

FOLDER, GROUND, CUT, CAP, SIGN, LEAF = "Graphics/Blockwork/", 220, 240, 20, 240, 140

# Left edge of the first window, the row below the roof, and the left edge and width of the sign.
STATIONS = {
    "FireStation": (44, 306, 344, 480),
    "Hospital": (102, 233, 402, 480),
    "Police": (63, 192, 483, 240),
    "MilitaryBase": (63, 192, 483, 240),
}

def small_roof(image, sign, width):
    spare = (width - SIGN) // 2
    if spare:
        image = art.drop_columns(art.drop_columns(image, sign + width - CAP - spare, spare), sign + CAP, spare)
    side = CUT - spare
    return art.drop_columns(art.drop_columns(image, len(image[0]) // 4 - CAP - side, side), CAP, side)

def widen(image, column, by, like=None):
    """Adds wall that looks like a plain column of it."""
    plain = (like or column) * 4
    return [row[:column * 4] + row[plain:plain + 4] * by + row[column * 4:] for row in image]

def small_street(image, first):
    """One window in the middle of each side and one leaf of the double door between them, so that a room fits beside it."""
    image = widen(widen(image, first + 1075, 30), first + 700, 40)
    image = art.drop_columns(image, first + 750, CUT)
    image = art.drop_columns(image, first + 540, LEAF)
    return widen(widen(art.drop_columns(image, first + 130, CUT), first + 145, 40), first + 10, 30, first + 145)

for name, (first, roof, sign, width) in STATIONS.items():
    full = art.read(f"{FOLDER}{name}.png")
    top = [row for row in small_roof(full[:roof], sign, width) if any(row[3::4])]
    art.save(f"{FOLDER}{name}Small.png", top + small_street(full[-GROUND:], first), f"{FOLDER}{name}.png")

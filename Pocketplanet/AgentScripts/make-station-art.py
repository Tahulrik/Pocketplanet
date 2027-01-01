# Draws the small fronts that fire station, hospital, police and military base start with: the ground floor of the full
# picture with one window on either side of the door, and the sign on its roof. Run again after changing a full front.
import importlib.util, os

spec = importlib.util.spec_from_file_location("plots", os.path.join(os.path.dirname(os.path.abspath(__file__)), "make-plot-art.py"))
art = importlib.util.module_from_spec(spec)
spec.loader.exec_module(art)

FOLDER, GROUND, CUT, CAP, SIGN = "Graphics/Blockwork/", 220, 240, 20, 240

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

def small_street(image, first):
    return art.drop_columns(art.drop_columns(image, first + 710, CUT), first + 130, CUT)

for name, (first, roof, sign, width) in STATIONS.items():
    full = art.read(f"{FOLDER}{name}.png")
    top = [row for row in small_roof(full[:roof], sign, width) if any(row[3::4])]
    art.save(f"{FOLDER}{name}Small.png", top + small_street(full[-GROUND:], first), f"{FOLDER}{name}.png")

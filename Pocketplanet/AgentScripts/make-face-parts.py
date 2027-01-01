# Draws brows, mouths, marks and the lines of age: python make-face-parts.py
# Same canvas as the other parts, 92 by 152. The eyes are at y 50 to 60, from x 29 and from x 55; the mouth is around x 46, y 73.
# Covers take the color of the skin and hide the brows and the mouth that the face already has.
import pictures

WIDTH, HEIGHT = 92, 152
WHITE, LIP, DARK, TEETH = (255, 255, 255, 255), (200, 84, 110, 255), (110, 52, 72, 255), (255, 252, 244, 255)
LINE, FRECKLE, BLUSH = (84, 50, 36, 92), (150, 84, 48, 170), (240, 96, 96, 92)

def draw(name, *boxes):
    image = [[(0, 0, 0, 0)] * WIDTH for _ in range(HEIGHT)]
    for x, y, across, down, colour in boxes:
        for row in range(y, y + down):
            for column in range(x, x + across):
                image[row][column] = colour
    pictures.save(f"Resources/FaceParts/{name}.png", image, (0.5, 0.5))

def both(*boxes):
    """The same on the other half of the face; the front of it runs from x 7 to 75."""
    return [box for x, y, w, h, colour in boxes for box in ((x, y, w, h, colour), (94 - x - w, y, w, h, colour))]

draw("Brows_Flat", *both((27, 46, 12, 3, WHITE)))
draw("Brows_Bushy", *both((25, 44, 15, 5, WHITE)))
draw("Brows_Raised", *both((25, 46, 4, 3, WHITE), (29, 43, 7, 3, WHITE), (36, 46, 4, 3, WHITE)))
draw("Brows_Stern", *both((25, 43, 5, 3, WHITE), (30, 45, 5, 3, WHITE), (35, 47, 5, 3, WHITE)))
draw("Brows_Worried", *both((25, 47, 5, 3, WHITE), (30, 45, 5, 3, WHITE), (35, 43, 5, 3, WHITE)))
draw("Brows_Single", (27, 45, 41, 4, WHITE))

draw("Cover_Brows", (27, 45, 41, 3, WHITE))
draw("Cover_Mouth", (36, 70, 20, 7, WHITE))

draw("Mouth_Line", (38, 73, 16, 3, DARK))
draw("Mouth_Smile", (34, 70, 4, 4, DARK), (54, 70, 4, 4, DARK), (38, 74, 16, 4, DARK))
draw("Mouth_Grin", (34, 69, 24, 10, DARK), (37, 71, 18, 4, TEETH), (41, 75, 10, 3, LIP))
draw("Mouth_Lips", (40, 70, 4, 3, LIP), (48, 70, 4, 3, LIP), (36, 73, 20, 3, LIP), (40, 76, 12, 2, LIP))
draw("Mouth_Frown", (38, 71, 16, 4, DARK), (34, 75, 4, 4, DARK), (54, 75, 4, 4, DARK))
draw("Mouth_Open", (40, 68, 12, 11, DARK), (42, 75, 8, 4, LIP))
draw("Mouth_Tooth", (36, 71, 20, 4, DARK), (41, 73, 5, 5, TEETH))

draw("Marks_Freckles", *both((18, 64, 3, 3, FRECKLE), (24, 67, 3, 3, FRECKLE), (30, 64, 3, 3, FRECKLE)))
draw("Marks_Blush", *both((16, 62, 12, 8, BLUSH)))
draw("Marks_Mole", (60, 70, 4, 4, (70, 42, 32, 255)))
draw("Marks_Plaster", (57, 64, 17, 7, (236, 190, 140, 255)), (63, 64, 5, 7, (204, 148, 100, 255)))

crows = both((19, 51, 7, 2, LINE), (19, 56, 7, 2, LINE))
bags = both((28, 63, 10, 2, LINE))
folds = both((28, 70, 2, 6, LINE), (26, 76, 2, 5, LINE))
brow = [(30, 42, 32, 2, LINE)]
deep = both((19, 61, 7, 2, LINE))
draw("Age_1", *crows)
draw("Age_2", *crows, *bags, *folds)
draw("Age_3", *crows, *bags, *folds, *brow, *deep)

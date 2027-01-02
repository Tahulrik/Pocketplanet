# Character editor

Ulrik, 2027-01-01: "a character editor/customizer. A separate edit screen/scene that you can click on a character and click the edit button to go to. There you can change their clothing, colors, facial features etc. But also their name. I would also want an age that is static but can be used to visualize if they are old or not for extra visual variety."

## What the player gets

- A resident's round menu has **Edit**. It opens a full screen with the resident large on a stage. The city is paused (`Time.timeScale` 0) and its camera does not move. Closing returns to the same view with the resident still selected.
- Name and age are always visible. Tabs: Face, Hair, Clothes, Extras. Each tab has slots, each slot has pictures to choose from and, where it makes sense, colors.
- Every tap changes the resident at once. **Undo all** puts back how they were when the screen opened. **Done**, the city button and Back close it.

## Rules

- **Who**: ordinary residents (`Citizen_Civilian`), and a crew member out on a call through the resident they stand in for. Not special characters, Blockman, criminals: they are one picture from head to toe, and saves find special characters by their name.
- **Name**: stored apart from the object's name, because code looks objects up by name. Shown through `CharacterNames.Of`. At most 28 characters, no line breaks. An empty name gives the original one back.
- **Age**: 18 to 90, random for everybody new, never changes by itself. Gray hair from 45, white at 80. Lines around the eyes from 45, more at 60 and 75. It has no effect on play. Adults only, as all residents work.
- **Hair color** the player picks is dye: it stays whatever the age is. Changing the age takes the dye out only when the player has not picked a color.
- **Clothes against wealth**: as soon as the player picks clothes, a hat or a tie, the resident stops dressing like their home. A switch in Clothes hands it back to the home. Changing face, hair, glasses, name or age leaves it alone.
- **Uniform**: always shows at work, over whatever was picked. The edit screen shows the own clothes underneath.
- **Crew** who stand in for a resident copy everything, name and age too.

## Parts

- `CitizenStyle` (component on every `Citizen`): age, chosen name, whether clothes and hair color are the player's, natural hair color, added face parts. Draws wrinkles, brows, mouth and marks as extra layers.
- `AgeLook` (static): years to grayness and wrinkle picture.
- `CharacterWardrobe`: the slots, what fits in each and the rules between them, such as a suit taking the place of trousers and jacket.
- `CharacterEditor`, `CharacterEditorView` and small widgets in `UI/CharacterEditor`: the screen.
- New pictures in `Resources/FaceParts`, drawn by `AgentScripts/make-face-parts.py` on the 92 by 152 canvas of the other parts.

## Saving

New values on a resident's record, written and read by `SavedLooks` through `CitizenStyle`: `age`, `chosen name`, `chosen clothes`, `dyed hair`, `natural hair`, and one per face part. An older save has none of them: the resident gets a random age, which the next save keeps, their saved hair color counts as their natural one, and everything else stays. A face picture that no longer exists is left out.

## Approaches

1. Full-screen overlay over the paused city (chosen): nothing is unloaded, so the same place is free.
2. A second Unity scene, like the old unused `CharacterGenerationTest`: the city would have to be saved, unloaded and restored, which loses walks, fights and fires.
3. A popup next to the resident: too small for touch, and not the separate screen he asked for.

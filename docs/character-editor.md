# Character editor

**Edit** in a resident's round menu opens a screen of its own (`CharacterEditor`). The city stands still meanwhile, and closing it returns to the same view.

- **Who**: residents, and a crew member out on a call through the resident they stand in for. Special characters, Blockman and criminals are one picture from head to toe, and saves find special characters by name, so they have no Edit.
- **Name**: kept in `CitizenStyle.ChosenName`, next to the object's own name, which code and saves still use. Always show a name through `CharacterNames.Of`.
- **Age**: 18 to 90, random for everybody new. It never changes by itself and has no effect on play. Hair turns gray from 45 and is white at 80; lines come at 45, 60 and 75 (`AgeLook`). Somebody from a save without ages gets one when it loads.
- **Hair color** the player picks stays whatever the age.
- **Clothes**: once the player picks clothes, a hat, a tie or their color, the resident no longer dresses like their home. The bar in the Clothes tab hands it back. A uniform still goes over everything at work.
- **A suit or dress** takes the place of trousers and jacket, and picking a top, jacket or trousers takes it off. To wear another top under a suit, pick the top first.

## Adding something

- A new part in `Resources/CitizenParts` shows up by itself.
- Brows, mouths and marks are pictures in `Resources/FaceParts`, named `Brows_…`, `Mouth_…` or `Marks_…`, drawn by `AgentScripts/make-face-parts.py`. Never rename one: saves look for it. `Cover_Brows` and `Cover_Mouth` are patches of skin that hide the brows and the mouth every face is drawn with.
- Another slot goes into `CharacterWardrobe`.

`AgentScripts/CharacterEditorCheck.cs` taps through the screen in Play Mode and takes pictures in `Temp`. Start a test level first.

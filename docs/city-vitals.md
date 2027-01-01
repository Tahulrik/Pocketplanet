# City vitals

Happiness and wealth are on the main screen, under the planet panel, above and below ground. Each has a picture, its state, a bar and an arrow.

- **Happiness** is the average of all residents, from 0 to 100 (`CityMood.Average`). The face smiles from 60 and frowns below 40. 100 is not the end: people back from space can be happier.
- **Wealth** is the average wealth level of all working buildings (`WealthGrowth.Average`): Abysmal, Poor, Modest, Comfortable or Wealthy. It is not the number of power points.
- **The arrow** compares with 20 seconds ago (`Trend`): green up, red down, a grey bar for steady. Happiness has to move by 1 point, the wealth average by 0.003 of a level, which is less than one building growing in a city of fifty.

## The land in a bad mood

Everything here follows `WorldMoodController`, the smoothed happiness, where 50 is the middle. `Hellscape` adds the parts. They are decoration: they never block building, walking or driving, and they leave the streets free.

1. **Withering** comes first and is complete at 30 happiness (`Withering.Dryness`). The land turns to its brown doom color and the sea turns gray and lifeless; it never becomes lava. Everything drawn with the `Foliage` material (trees and mountains) turns brown where it was green. Further down the plants drop leaves and char (`Withering.Charring`).
2. **Lava cracks** break through the land from about 37 happiness and grow until 0. They are the cracks of the underground, in the same places, so the two layers belong together. Above ground they fade out between 0.8 and 2 units below the street, so the planet is not covered in lava when seen from afar. `SurfaceCracks` traces them once on a worker thread with `SurfaceCrackMap`, and `PlanetSurface.shader` draws them under the streets.
3. **Volcanoes** are the mountains outside the snow zones (`Volcano`). They erupt only below 10 happiness: the crater opens, lava runs further down the slopes towards 0, and smoke and embers rise. A mountain with something built on it stays asleep, and snowy mountains never erupt.

`MoodGrading` only tints the picture a little, because a strong filter turned the lava pink.

## The ground below the street

The underground follows the same mood as the surface.

- **Worse:** the earth turns to ash and cracks open from deep down towards the street. They start as thin dark splits, get wider and fill with lava that slowly pulses. The deepest earth glows.
- **Better:** the earth stays plain brown, roots grow under the grass and crystals appear and twinkle.

`SubsoilPattern` makes one picture of 768 by 768 at the start, which says for every texel how early lava or a crystal shows there. `PlanetSubsoil.shader` draws the whole ground with it in one pass. The colors are in `SubsoilPalette`, and both shaders share the lava colors in `Lava.hlsl`.

## Poor and rich on the outside

Wealth shows on buildings, streets and people, and happiness on the land and the sky, so the two can be told apart. A Modest building looks as it was drawn. Everything here is decoration.

- **Buildings** show their own wealth, in steps of a twentieth of a level (`WealthFacade`). `WealthFacade.shader` paints dirt, damp and missing plaster on the walls of a poor building and mouldings on a rich one, cream first and gold near the top. `FacadeDetails` adds rubbish, weeds and washing, or flower boxes, hedges, lanterns and a carpet, one by one. It needs the windows and the door of the building in `FacadeMap`. Abandoned buildings show none of it.
- **Streets** take the average of the buildings within 2.5 units, the nearest counting most (`WealthAlongStreet`, drawn in `PlanetSurface.shader`). Empty stretches stay ordinary.
- **Residents** dress like their home (`WealthOutfit`): rags, patches, their own clothes, a tie or pearls, evening wear. It lies over their own clothes, which stay as they are. A uniform and clothes picked in the [character editor](character-editor.md) go before it, and special characters keep their own look. `AgentScripts/make-wealth-outfits.py` draws the pictures.

The **Wealth** row in the debug menu sets one level for the whole city.

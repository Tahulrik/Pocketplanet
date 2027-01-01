# City vitals

Happiness and wealth are on the main screen, under the planet panel, above and below ground. Each has a picture, its state, a bar and an arrow.

- **Happiness** is the average of all residents, from 0 to 100 (`CityMood.Average`). The face smiles from 60 and frowns below 40. 100 is not the end: people back from space can be happier.
- **Wealth** is the average wealth level of all working buildings (`WealthGrowth.Average`): Abysmal, Poor, Modest, Comfortable or Wealthy. It is not the number of power points.
- **The arrow** compares with 20 seconds ago (`Trend`): green up, red down, a grey bar for steady. Happiness has to move by 1 point, the wealth average by 0.003 of a level, which is less than one building growing in a city of fifty.

## The land in a bad mood

Everything here follows `WorldMoodController`, the smoothed happiness, where 50 is the middle. `Hellscape` adds the parts. They are decoration: they never block building, walking or driving, and they leave the streets free.

1. **Withering** comes first and is complete at 30 happiness (`Withering.Dryness`). The land turns to its brown doom color, and everything drawn with the `Foliage` material (trees and mountains) turns brown where it was green. Below that the plants drop leaves and char (`Withering.Charring`).
2. **Lava** breaks through from about 35 happiness and grows until 0 (`PlanetCrust`). `CrustPattern` makes one picture of 640 by 640 on a worker thread at the start. It says for every texel how early the rock scorches there and how early lava shows, along the seams between plates and in pools. `PlanetCrust.shader` draws it over the planet's face, and a change of mood only sets one number. The sea becomes lava with dark floes.
3. **Vents** are small volcanoes with smoke and embers on free ground along the rim (`VentRange`). They give way to anything that is built. `PoolPlumes` adds embers above the pools.

`MoodGrading` only tints the picture a little, because a strong filter turned the lava pink.

## The ground below the street

The underground follows the same mood as the surface.

- **Worse:** the earth turns to ash and cracks open from deep down towards the street. They start as thin dark splits, get wider and fill with lava that slowly pulses. The deepest earth glows.
- **Better:** the earth stays plain brown, roots grow under the grass and crystals appear and twinkle.

`SubsoilPattern` makes one picture of 768 by 768 at the start, which says for every texel how early lava or a crystal shows there. `PlanetSubsoil.shader` draws the whole ground with it in one pass. The colors are in `SubsoilPalette`, and both shaders share the lava colors in `Lava.hlsl`.

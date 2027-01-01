# City vitals

Happiness and wealth are on the main screen, under the planet panel, above and below ground. Each has a picture, its state, a bar and an arrow.

- **Happiness** is the average of all residents, from 0 to 100 (`CityMood.Average`). The face smiles from 60 and frowns below 40. 100 is not the end: people back from space can be happier.
- **Wealth** is the average wealth level of all working buildings (`WealthGrowth.Average`): Abysmal, Poor, Modest, Comfortable or Wealthy. It is not the number of power points.
- **The arrow** compares with 20 seconds ago (`Trend`): green up, red down, a grey bar for steady. Happiness has to move by 1 point, the wealth average by 0.003 of a level, which is less than one building growing in a city of fifty.

## The ground below the street

The underground follows `WorldMoodController`, the same smoothed mood as the surface, so both always agree. 50 happiness is the middle and shows plain earth.

- **Worse:** the earth turns to ash and cracks open from deep down towards the street. They start as thin dark splits, get wider and fill with lava that slowly pulses.
- **Better:** the layers of earth get their own colors, roots grow under the grass and crystals appear and twinkle.

`SubsoilPattern` makes one picture of 768 by 768 at the start, which says for every texel how early lava or a crystal shows there. `PlanetSubsoil.shader` draws the whole ground with it in one pass; a change of mood only sets one number. The colors are in `SubsoilPalette`.

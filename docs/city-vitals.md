# City vitals

Happiness and wealth are on the main screen, under the planet panel, above and below ground. Each has a picture, its number, a bar that grows from the middle and an arrow. Both go from -100 to 100 and start at 10 (`CityScale`).

- **Happiness** is the average of all residents, from -100 to 100 (`CityMood.Average`). The face smiles from 20 and frowns below -20. 100 is not the end: people back from space can be happier.
- **Wealth** is the average of all working buildings (`WealthGrowth.Average`). A level is 40 points: Abysmal below -60, Poor below -20, Modest below 20, Comfortable below 60, then Wealthy. It is not the number of power points.
- **The arrow** compares with 20 seconds ago (`Trend`): green up, red down, a grey bar for steady. Happiness has to move by 1 point, the wealth average by 0.12, which is less than one building growing in a city of fifty.

## What changes happiness

**The rule:** whatever happens to somebody changes their happiness once, and they keep the change. Nothing fades, drains or comes back by itself, and nothing is taken back because its source is gone. Everything goes through `PersonMood.Feel(change, limit)`, or `CityMood.Feel` for everybody. The numbers are in `HappinessRules`.

| Gain | Amount | At most up to |
| --- | --- | --- |
| Chat, counted once in 3 minutes | 3 | 30 |
| Happiness room at home, resort, attraction, guest | its own number | 30 |
| New home after losing one | 10 | 30 |
| Each kind of shop they never had near home or work, four kinds at most | 5 | 100 |
| A bank day on budget, for everybody | 5 | 50 in total from the budget |
| A satellite or the core of the station reaches orbit, for everybody | 3 | 100 |
| First trip to space | 30 and more | 130 |
| Later trips | the same | 30 |

Joys that can come again and again must use `HappinessRules.EverydayLimit` (30), or everybody would end at 100. The limit never lowers anybody who is happier.

| Loss | Amount |
| --- | --- |
| Fainting | 10 |
| Robbed or extorted | 10 |
| Losing a home | 15 |
| Losing a job because the workplace is gone | 5 |
| A bank day over budget, for everybody | 5, at most 50 below zero in total |
| A satellite or the core is shot down, for everybody | 3 |

**Lasting problems** cost happiness when they begin and when they get worse, not for going on. They count again only after they were gone for two minutes of play (`Trouble`, `LivingConditions`).

| Problem | Amount |
| --- | --- |
| Hungry for a minute with no food shop in range | 10 |
| Factory or plant near the home | see [ranges](building-ranges.md) |
| Each abandoned building near the home | 10 |
| Damaged or wrecked home | 5 or 10 |
| Home on fire | 10 |
| Home without power or water | 5 |
| In a bunker, and when its food runs out | 4, then 15 in all |
| Extra shifts | 10 each, up to 30 |
| A building destroyed within 2.5 units of them or their home | 5 |

A save from before this rule turns what people felt at that moment into lasting happiness when it is loaded.

## The land in a bad mood

Everything here follows `WorldMoodController`, the smoothed happiness. Nothing changes until it falls below -20 (`CityScale.Look`), and the land is at its best from 60. `Hellscape` adds the parts. They are decoration: they never block building, walking or driving, and they leave the streets free.

1. **Withering** comes first and is complete at -52 happiness (`Withering.Dryness`). The land turns to its brown doom color and the sea turns gray and lifeless; it never becomes lava. Everything drawn with the `Foliage` material (trees and mountains) turns brown where it was green. Further down the plants drop leaves and char (`Withering.Charring`).
2. **Lava cracks** break through the land from about -41 happiness and grow until -100. They are the cracks of the underground, in the same places, so the two layers belong together. Above ground they fade out between 0.8 and 2 units below the street, so the planet is not covered in lava when seen from afar. `SurfaceCracks` traces them once on a worker thread with `SurfaceCrackMap`, and `PlanetSurface.shader` draws them under the streets.
3. **Volcanoes** are the mountains outside the snow zones (`Volcano`). They erupt only below -84 happiness: the crater opens, lava runs further down the slopes towards -100, and smoke and embers rise. A mountain with something built on it stays asleep, and snowy mountains never erupt.

`MoodGrading` only tints the picture a little, because a strong filter turned the lava pink.

## Windows

`WindowMood` shows how happy the people of each building are. In a home that is the average of its residents, and everywhere else the city average.

- **Happy:** flower boxes appear window by window from 10 and hang at every window from 60.
- **Unhappy:** shutters close window by window below -20 until all are closed at -80. Below -60 half of the closed ones are boarded up.

They change only after happiness moved by 5, so a chat doesn't open and close shutters. `WindowDressing` draws them in front of the lit glass. `WindowMood.IsOpen` says whether someone could look out of a window.

## The ground below the street

The underground follows the same mood as the surface.

- **Worse:** the earth turns to ash and cracks open from deep down towards the street. They start as thin dark splits, get wider and fill with lava that slowly pulses. The deepest earth glows.
- **Better:** the earth stays plain brown, roots grow under the grass and crystals appear and twinkle.

`SubsoilPattern` makes one picture of 768 by 768 at the start, which says for every texel how early lava or a crystal shows there. `PlanetSubsoil.shader` draws the whole ground with it in one pass. The colors are in `SubsoilPalette`, and both shaders share the lava colors in `Lava.hlsl`.

## Poor and rich on the outside

Wealth shows on walls, streets and clothes as the material things are made of. Happiness shows on the land, the sky, the windows and the streets as what people do with their surroundings, so the two can be told apart. A building looks as it was drawn from -20 to 10. Everything here is decoration.

- **Buildings** show their own wealth, in steps of a twentieth of a level (`WealthFacade`). `WealthFacade.shader` paints dirt, damp and missing plaster on the walls of a poor building and mouldings on a rich one, cream first and gold near the top. `FacadeDetails` adds rubbish, weeds and washing, or hedges, lanterns and a carpet, one by one. It needs the windows and the door of the building in `FacadeMap`. Abandoned buildings show none of it.
- **Streets** take the average of the buildings within 2.5 units, the nearest counting most (`StreetCondition` and `StreetBlend`, drawn by `Street.hlsl`). Empty stretches stay ordinary. Poor streets get potholes and lose slabs, rich ones get polished slabs and a golden curb. Unhappy people leave graffiti, cracks and dead weeds, happy ones flower beds and chalk drawings. A home counts with the happiness of its residents, and any other building with that of the city, at a quarter of the weight.
- **Bridges** go from the look of one shore to that of the other (`BridgeSurface.shader`): rust, missing rails, dead lamps and graffiti, or gold, white stone and flower boxes. Neglect never breaks a bridge.
- **Residents** dress like their home (`WealthOutfit`): rags, patches, their own clothes, a tie or pearls, evening wear. It lies over their own clothes, which stay as they are. A uniform and clothes picked in the [character editor](character-editor.md) go before it, and special characters keep their own look. `AgentScripts/make-wealth-outfits.py` draws the pictures.

The **Wealth** row in the debug menu sets one value for the whole city.

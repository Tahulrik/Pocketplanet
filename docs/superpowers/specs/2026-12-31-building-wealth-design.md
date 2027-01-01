# Building wealth

Status: agreed with Ulrik on 2026-12-31, except where marked *default*. Since 2027-01-01 homes no longer get wealthier from services nearby but from [jobs](2027-01-01-worker-wealth-design.md). This is step 2 of "interiors show condition and wealth". Step 1 is [interior damage](2026-12-31-interior-damage-design.md).

## Decisions

- Every building has one of five wealth levels: **abysmal, poor, modest, comfortable, wealthy**. Abysmal and poor exist to show the state of the planet. New buildings start modest. *Default:* so do the buildings the city starts with.
- Wealth rises over time, never at once. A building grows when enough supporting buildings are in range **and** its people are happy enough. Growth pauses otherwise, and in any week that is over budget.
- A random positive event on a day within budget adds one full level to a building, whatever its neighbours and happiness. The level still fills in gradually.
- Bad budget days take wealth away. Losing a neighbour or happiness only stops growth.
- Homes are supported by services: shops, restaurants, banks, police, fire stations and hospitals. Every other building is supported by homes. Its happiness is the average of the residents of those homes.
- Wealth never blocks upgrades the player pays for, and it only changes the look for now.
- Residents never leave because a building is poor. They lose a home only when housing is removed, and even then stay on the planet.

## Numbers (*defaults*, to be judged by playing)

| Next level | Supporting buildings within 2.5 units (about four small houses to each side) | Average happiness |
| --- | --- | --- |
| Poor | 1 | 20 |
| Modest | 1 | 30 |
| Comfortable | 2 | 50 |
| Wealthy | 4 | 60 |

- Slow growth takes 120 seconds per level. A step from an event, up or down, takes 30.
- A home without residents, or a workplace without residents in range, does not grow by itself. A burning, unpowered or abandoned building does not grow either. Without bank data, growth runs as if within budget.
- `ShopUpgrade` and `NeededShop` days raise one random building. `Demotion` days lower a quarter of the buildings and `Abandonment` days half, at least one. Buildings already at the top or bottom are not picked. Ulrik was first offered one building per bad day. That would almost never show an abysmal building, which is why he wanted the level.

## Structure

- `Buildings/Wealth/BuildingWealth.cs` (new, plain class, one per `Building`): a value from 0 to 4 whose whole part is the level, and an optional goal set by an event, exactly one level away. `Grow(seconds)`, `Settle(seconds)`, `Raise()`, `Lower()`. A goal takes precedence over slow growth, and events add up on it.
- `WealthRules.cs` (new, pure): the table above.
- `WealthGrowth.cs` (new, component added by `GameHandler`): once per second of game time moves every ready building. It reads happiness through `PersonMood.Happiness` only.
- `WealthEvents.cs` (new): picks the random buildings. `BudgetEffects` calls it next to the existing building events.
- An upgraded or downsized home keeps its wealth through the construction site, like its rooms.
- `UI/Interiors/RoomWealth.cs` and `WealthPattern.cs` (new): a layer over the room picture and under the damage, the same technique as `RoomScars`. The marks of two neighbouring levels cross-fade with the value.
- Info in the building menu names the level and what the next one still needs.

## Look

Room levels change furniture. Damage is cracks, soot and rubble. Wealth changes surfaces and light: abysmal is dark, with mould, drips and puddles. Poor is dull, with peeling wallpaper and a patched floor. Modest is faded, with worn ceiling edges and a scuffed floor. Comfortable has cream trim and warm light. Wealthy adds gold trim, drapes and a chandelier. The marks keep to the ceiling, side walls and floor so they do not float over furniture.

## Known limits

- Like room levels, wealth lasts for the play session. The bank plays one day per real day, so outside the day simulator slow growth does most of the work.
- **Abysmal cannot appear in one normal session:** buildings start modest, one bad day takes one level, and a session plays one day. It needs the day simulator until the city is saved between sessions.
- Happiness starts at 50 and hunger takes 15. The starting city sells no food, so its buildings stop just short of comfortable until the player opens a food shop. Wealthy also needs better rooms or a satellite. [City mood](2026-12-31-city-mood-design.md) adds up to 50 happiness for budget days within budget and takes up to 50 for days over it. Judge the table again with that in place.
- An upgraded home keeps its wealth and its residents. People who move in to fill it start at happiness 50. See [rehousing](2026-12-31-rehousing-design.md).

## Find out by playing

- Whether the speeds, range and counts feel right.
- Whether every level is easy to tell from the next. Ulrik wants the difference to be noticeable.
- Whether abysmal and wrecked are easy to tell apart.

## Parked

3. **Wealth art** for every building and room type, inside, and whether wealth should also show on the outside of the building. This first version draws the same marks in every room.
4. **Neglected buildings become abandoned.** Ulrik: "A building where wealth or happiness will become abandoned after a little where it is below, but long enough so players have time to react." Open: which wealth level and happiness count as below, how long the grace period is and how the player is warned. Each abandoned lot takes 10 happiness from homes within 2.5 units, so abandonment could spread from building to building. It also removes housing, so it depends on [rehousing](2026-12-31-rehousing-design.md), which is now built.

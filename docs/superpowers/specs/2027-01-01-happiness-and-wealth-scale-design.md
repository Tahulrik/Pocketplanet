# Happiness and wealth from -100 to 100

Ulrik: "Happiness and wealth should go from -100 to 100. Visuals wont change before you reach something like -20, though bad events can. The game should start at 5 or 10 or similar low number, so it doesnt immediately just go into the bad."

## Scale

`CityScale` holds what both values share: `Lowest` -100, `Highest` 100, `Start` 10, `BadFrom` -20, a signed text, and `Look(value, best)`, which says how good or bad something looks from -1 to 1: 0 between `BadFrom` and `Start`, down to -1 at `Lowest` and up to 1 at `best`.

## Happiness

- Everything that adds or takes happiness keeps its size in points (chat +3, robbery -10, smoke -10, budget ±50).
- A resident starts at 10 instead of 50 and the sum is clamped to -100..100. The space trip may still go past 100.
- Every threshold moves down by 40 with the start: smiling and hopping from 20 and 25 (60, 65), frowning below -20 (40), wealth growth at -20, -10, 10 and 20 (20, 30, 50, 60).
- The planet gets `Look(average, 60)`. 60 is the old 100, so a happy saved city looks as before. Withering, cracks and volcanoes keep their own thresholds on -1..0, so they are spread over -20 to -100.

## Wealth

- `BuildingWealth.Value` goes from -100 to 100 and starts at 10. A level is 40 points: Abysmal below -60, Poor below -20, Modest below 20, Comfortable below 60, Wealthy from 60.
- Growth stays one level in two minutes, an event or a mobster stays one level. The needs of a Comfortable building also apply while a Wealthy one grows on to 100.
- `BuildingWealth.Look` gives the pictures of walls, rooms and street what they get today, 0 to 4 with 2 for ordinary, from `Look(value, 100)`. Clothes follow the level.

## Saved cities

New names `happinessPoints`, `wealthPoints` and `wealthPointsGoal`. Without them the old ones are read: happiness minus 40, wealth (old - 2) * 50, which never lowers a level. Budget morale is not saved; it is replayed and keeps its limit of 50.

## Events

No event asks for happiness or wealth before it happens, so bad events already can happen at any value. Only rain and rainbows follow the look of the sky.

## Screen

Both chips show the signed number, with a bar that grows from the middle to the right or left. Happiness and wealth texts on people, rooms and buildings show signed numbers. The debug menu offers -100, -50, 0, 50, 100 for both.

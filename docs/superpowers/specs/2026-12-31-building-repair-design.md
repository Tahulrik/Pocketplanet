# Building repair

**Why:** damage was permanent. On-budget days earn build points, so a good week should be able to pay for the damage
from a bad one.

## Behaviour

- Tapping a damaged building shows **Repair** with its price. It is hidden at full health and on abandoned buildings.
- 1 point down to 35% health, 2 points below that, matching the crack stages.
- Scaffolding with opaque sheeting covers the walls, so cracks and windows are never seen changing. Signs and roofs stay
  visible above it. Health climbs steadily to full. From the health at the start, light damage takes 5 seconds and heavy damage 10.
- When it ends, broken windows are whole, the scaffolding goes and the building sound plays.
- The building stays open: it sells, houses, supplies and launches as usual.
- A hit during repair takes health and restarts the clock: 5 or 10 seconds from the new damage, at no extra cost.
- A fire pauses the repair. It cannot be started during a fire.
- If the building is destroyed or abandoned, the repair ends and the points are lost.
- No change of trade or home size, and no second repair, while one is running. Room upgrades still work. Budget events
  pick another building.

## Approaches

- **Timed repair behind scaffolding, building open (chosen).**
- Instant repair: smaller, but less to look at.
- Budget days mend buildings: strongest budget link, but nothing for the player to do. Can be added later.
- Closing during repair: rejected, because repairing the only power plant would black out the city.

## Build

- `BuildingRepair` (component, added when a repair starts): price, progress, pause and finish.
- `WorkScaffold`: its own look, so repair is never mistaken for construction. Construction is a black frame with blue
  tarps and a red and white barrier; repair is yellow poles, wooden decks and green sheeting. Drawn in code to fit
  each building. It reserves no land and spawns nothing.
- `ConstructionCrane`: a yellow crane behind every construction site, tall enough for the finished building, that swings
  loads across. Repair has none.
- `Building`: `IsUnderRepair`, `TryRepair(GameHandler)`, and a way to restore the windows using the existing reset.
- `BuildingActionProvider`: the Repair action. `ActionIcons`: its icon.
- Upgrades, demotion and trade changes check `IsUnderRepair`.

## Find out by playing

- Prices and repair times. The main scene starts with 100 points, which hides the price.
- Whether damaged buildings should also work worse.
- Upgrading a damaged home still gives a new building at full health. Left as it is.

# Moving buildings

## Request

Ulrik: "I think we should make a move action though, where both locations will get a scaffolding placed, both where the building is now, and where its going to be placed, so you always can move buildings."

Every surface building can be moved, the bank included. It keeps residents, staff, rooms, upgrades, vehicles, damage and type. A move takes time, survives saving and obeys the placement rules of the new spot.

## Approaches

1. **Relocate the living building (chosen).** The GameObject stays; on completion its plot and transform change. Nothing has to be copied. Parts that remember their place are told to look again.
2. Save the building's record, destroy it and load the record at the new spot. Reuses saving, but everyone inside, every running trip and every reference from other buildings would be lost or need relinking.
3. Demolish and build anew. Loses what the player wants to keep.

## Rules

- Price: 2 points for every building. Time: as long as building it new (`WorkTimes.ToBuild`), 20 to 60 seconds. Both in one place.
- The building goes on working at the old spot during the move, behind green scaffolding. An identical scaffolding stands on the new plot. When the time is up, both come down and the building stands at the new spot.
- Both plots stay reserved until the building has arrived. The old plot is then free.
- A move can't start while the building burns, or while other work on it runs; the button is greyed. Abandoned buildings can move too. During a move, no other work starts on it (`IsUnderWork`), except silo modules, which are independent.
- Fire or somebody looking inside (`HouseInterior.Observed`) makes the move wait, as with upgrades.
- When the building is destroyed, the move ends and the new plot is free again. Points are not refunded, as with upgrades.
- A resort keeps its kind: ski needs a mountain with snow, beach a coast, garden grassland. Refused otherwise.
- The new plot may not overlap the building's own present plot in the same layer.
- Underground buildings and bunker yards do not move: tunnels are tied to them.

## Choosing the spot

"Move" in the arch menu, before Demolish. The menu closes. The building's shadow stands on the ground in the middle of the view, in the active layer; the player drags the planet, swipes layers and zooms under it as usual. A bar at the bottom has "Cancel" and "Move here · 2 pt · 45 seconds". Where it doesn't fit, the shadow is red with the reason over it, as when building. Back/Escape cancels. `WorldTapSelector.IsPlacingSomething` is true meanwhile, so taps select nothing. Losing the building or the points meanwhile cancels or greys.

## Parts (`Buildings/Moving/`)

- `BuildingMove`: component on the building, `IWorkInProgress`. Owns the clock, both stands and the ending.
- `MoveStand`: one of the two places, with the cover. The one at the destination holds the plot (`PlanetOccupant`, kind ConstructionSite, with the ground markers of the building) and shows a faint picture of the building, so a tap finds it.
- `MoveRules`: price, time and footprint (from the prefab with the building's saved name, as the live object has the size of its layer).
- `MoveSearch`: whether the building fits at a place, checked again only when the place changes or a quarter second has passed.
- `Building.Moving.cs`: `Move`, `Plot`, `CanMove`, `TryMove`, `Relocate` and the hooks `CanLeaveNow`, `ObjectionTo`, `LookAt`, `RaiseCoverOn`, `OnRelocated`.
- `MoveSpotPicker` and `MoveBar`: choosing. `BuildingShadow`: the drawing, shared with `PlacementShadow`.

`Relocate`: the destination gives up its plot, the building releases its own and settles on the new one within one frame. `Ready` never reads false: patients would be thrown out, visits end and the power go for the whole city. People inside keep their place relative to the building. If settling fails, the building settles back on its old plot.

Parts that remember their place:

| Part | What happens |
|---|---|
| Subway station, harbor, airport, bunker entrance | Their lines notice that the stop is no longer where the building stands, close and open again from the new place |
| `BoardingArea` | rebuilt |
| Resort grounds | replaced by a fresh copy from the prefab and built for the new place |
| Bridge | crossings closed, walkers brought ashore, then sea, collider and picture computed again |
| Cars in a home's garage | moved along |
| Silo | stays while a spaceplane is in the air |

Everything else reads the transform each time.

## Saving

`MovesPart` after `BuildingsPart`: building link, elapsed seconds, destination plot through `PlotReservations`. Loading places a destination stand and resumes the move. Without land for it the move is dropped and the building stays. Old saves have no section and load as before. The building itself is saved at its old plot, so the bank is never missing.

## Tests

PlayMode: residents, rooms, health and `Ready` kept; both scaffolds stand; both plots reserved and the old one freed; destroyed halfway frees the new plot; refused spots; save and load halfway; subway station, harbor, bridge and resort after a move; bank stays the treasury's bank.

# Special buildings when space is tight

Ulrik on 2027-01-02: "When a building like the circus or the tardis appears (temporary ones) i think we should allow them to attach to any of the layers but overlap a building if there is no space otherwise for it. We just need to make sure the building it covers is still sufficiently clickable. Other special buildings should, in case there is no space for them, go into a special tab, where you can see a number on them for how many you can build. They should be greyed out in the tab when you have no more available, and dissappear from the menu alltogether if you dont have any of that building type in the world"

Everything marked *default* is Claude's choice, to be judged by playing. Builds on [arrivals](2027-01-01-clean-plants-and-arrivals-design.md).

## Temporary buildings: the circus and the time machine

1. They look for a free plot on all three surface layers, all around the planet, as today. Only when there is none do they overlap buildings of one layer.
2. An overlapping one takes no ground. What stands there keeps its plot, and can be upgraded, moved, demolished and rebuilt as if the visitor were not there. The player can't place buildings on top of each other, only this event can.
3. Only finished buildings get covered. Mountains, construction sites, plots kept for a move and another overlapping visitor don't. Of all places the one that hides the least is taken: as little as possible of low buildings (*default*).
4. Whatever is wider than half a unit (the circus) stands behind the buildings it overlaps, so they are seen whole and a tap on them selects them. The tent is tapped where it shows above and between them. What is narrower (the time machine) stands in front, and every building is at least twice as wide, so most of it stays free to tap (*default*). A tap selects the building right under the finger before one that is only within the tolerance, which at a wide zoom is as large as the time machine.
5. It is saved as overlapping and comes back at the same place.

## Special buildings that stay

These are the robot hangar, the clean plants, the attractions except the circus, and the clean factory.

1. With a free plot they turn up as today. Without one, one more of them is available in the Build menu, and a notice says so.
2. Their cards are in the existing Special tab (*default*), also those of the clean plants and the clean factory. A card shows how many are available. It is there while at least one is available or one stands in the city, as a building or a construction site. With none available it is greyed out and can't be dragged out. Otherwise there is no card.
3. Building one is free, takes a normal free plot and the normal building time, and uses up one. A release on a place that doesn't fit uses up nothing.
4. "One of each kind at a time" stays (*default*): what is available counts as being there, so a full planet doesn't collect a pile of zoos.
5. In god mode every card is shown and can always be placed. Placing one uses up an available one if there is one.
6. The numbers are saved.

## How it gets made

- `SurfaceLayer.Overlays(row)`: an `OccupancyTrack` for what overlaps, next to `Row` and `Slopes`. `PlacementResult.Overlaps` says that a plot is on it, like `OnMountain`. `PlanetOccupant.Reserve` and `Placement` pass it on, `PlotReservations` saves it as `overlaps`.
- `PlacementValidator.FindOverlapping(footprint, startArc, costOfCovering, allowed)` walks the rim once for each layer the footprint allows. `costOfCovering(occupant)` gives the height that gets hidden for each unit of width, or null for what must not be covered. The lowest sum wins, and the place closest to `startArc` among equals.
- `RowDepthKind` for an overlapping one: the order of flora (behind the buildings) or of scaffolding (in front). In front it is also a little nearer than the scaffolding of a move. `TreeGrove` and `FlowerMeadow` keep clear of overlays.
- `ITemporaryBuilding : IComesByItself` marks the circus and the time machine.
- `BuildingReserve` (component on the `GameHandler` object) holds the numbers by prefab name, with `Changed`. `ReservePart` saves them.
- `BuildingArrival.TryRaise`: free plot, else overlap (temporary) or reserve (the rest). `Missing` leaves out what is in the reserve.
- `CardInfo.IsReserved` marks the cards of those that stay and puts them in Special. `BuildDrawer` decides which are shown and looks again when the reserve changes, something arrives or is destroyed, or a city is loaded, without moving the tray. `DragObjectToWorld` shows the number and greys the card out. `ObjectSpawner.Place` takes one from the reserve once the site stands.

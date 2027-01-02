# Three levels for every building

Ulrik (1 January 2027): "All buildings should come in 3 levels initially." Ulrik has not confirmed the numbers or the choices below. They are the recommendations that were posted, started so the work isn't waiting.

## Steps

1. The nine buildings that had two levels: harbor, airport, subway station, factory, fire station, hospital, police, military base, missile silo. The silo has its own section below.
2. Power plant, water plant and bank. They have their own section below.
3. Bunker, vault, generator and entrance. Parked.

Homes, shops and the resort have three levels already.

## Rules

- A building is built at level 1. Level 2 costs 25 and level 3 costs 35 (`UpgradePrice`), so they need one and two extra vaults.
- Every level has its own front on the same plot: the small one, the full one and a taller one from `Resources/StationFronts/<name>Large`.
- Every level does something:

| | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Health | as built | 100 more | 100 more |
| Work | – | 90 s | 150 s |
| Harbor | | 2 more seats on its ship | 2 more |
| Airport | | 2 more seats on its plane | 2 more |
| Subway station: time on its stairs | 1.6 s | 1.1 s | 0.6 s |
| Subway station: every train | | 1 more carriage (3 seats) | 1 more, 2 at most |
| Factory: range / shops / vans | 8 / 4 / 1 | 10 / 5 / 2 | 12 / 6 / 3 |
| Stations: range on foot | 3 | 5 | 7 |
| Stations: damage kept out | 0 | 20% | 30% |
| Stations: garages and helipads | none | 2 garages | 3 in all, at most 2 of a kind, helipads too |

- All of these numbers are in `Buildings/LevelRules.cs`.
- A ship or plane belongs to two terminals and gets the extra seats of both. All trains share one tunnel and get the carriages of all stations, at most 2 extra, so two cheap stations can't grow the whole fleet without end. That is why a station also gets faster stairs: its upgrade is never empty. The question before the upgrade says so once they are at their longest.
- Whoever has no window on the ship or plane travels below deck. The report counts them.
- Seats are added while it is under way. When a terminal is lost, the extra seats close to new passengers and go once the last one in them has left, whole carriages at a time.
- Nothing gets worse for a city that stands: level 1 is as good as today.
- A building is worth 1 per level (`BuildingWorth`). Two worth make one point of the daily award.
- Waiting rooms take two full loads. They are not on `Development` yet. When they come they have to follow `TransitNetwork.Seats` instead of `TransitSettings.Windows`.

## Old cities

What a building looked like decides its level. A station that had the full front is level 2, one with the taller front is level 3. Each gets the health of its level, and a helipad it already has stays and keeps working, also at level 2. A new helipad needs level 3, also for a station that had its upgrade before. A landmark without a mark is level 2.

Saved as `level` (`SavedLevel`). Older saves have `small`, `grown` and `core`, which are still read. Progress stays in `growth`, `pending` and `work`.

## Building it

- `LevelRules`: the numbers. `StationFront.At(full, level)` picks the front of level 2 or 3.
- `GrowingLandmark`: `Level` 1 to 3 in place of small or grown, `NextBenefit` and `NextReach` for the question, `ExtraSeats` on `Terminal` and `ExtraCarriages` on `SubwayStation`.
- `EmergencyStation`: `Level`, and `StationCore` is gone. At level 2 the Upgrade button offers the bigger building next to the garage.
- `StationModules` keeps the garage doors and helipads it made and puts them in place again when the front changes.
- `TransitNetwork.Seats` and `FitSeats(seats)`, `TransitTrain.Fit(seats)`. `PairRoute` and `Subway` set the seats each tick from the terminals and stations they serve. `SubwayMap` also takes carriages away.
- `Factory.Range` and `Factory.MostCustomers` follow its level. Each van is parked when its level is reached.
- Rooms stay on the ground floor of the taller landmarks. `WorkplaceLayout` scales their opening by the height of the front.
- `FacadeMap` and `SmokeStacks` know the taller fronts.

## Missile silo

Level 2 is the second bay it already had. Level 3 costs 35 and 150 seconds of work and adds a third bay. The two bays fill the plot, so the third one stands on the roof of a bunker that is one storey taller. It takes the same parts as the others: missiles, a rocket pad or a spaceplane. Its missiles rise through the building, behind its front. It gets no extra health, as the second bay gives none either.

`SiloSlots.Bays` counts the open bays (1 to 3) and is saved as `bays`. Older saves only have `core`, which means two. Earlier versions still read `core`.

## Power plant, water plant and bank

Level 1 stays exactly what it is today: one plant of each kind supplies the whole city, and the bank works as before. Nothing ever needs a higher level, so a new city can't get stuck on an upgrade it can't pay. During the work everything keeps running. Prices and work times are those of the other buildings (25 and 35 points, 90 and 150 seconds).

| | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Both plants: run on without staff | 90 s | 5 min | for ever |
| Both plants: health | as built | 100 more | 100 more |
| Both plants: workers needed | 1 | 1 | none |
| Water plant: damage by fire in the whole city | | 25% less | 50% less |
| Bank: room for points | 20 | 30 | 40 |
| Bank: interest with the daily award | none | 1 for every 10 points saved, at most 3 | 2 for every 10, at most 5 |

- **A plant at level 3** has no job any more, so its worker is free for another place. Keeping the job would hold them there, because a plant pays twice what a shop does. Losing the building still cuts the service.
- **Water** helps with fires only while a plant supplies water. The best working water plant counts, several don't add up.
- **Interest** is worked out once, when a new day starts, from the points held then. It is a third part of `DailyAward`, saved with it, shown in the award message, and limited by the vaults like every other point. Missed days give none. Somebody who keeps the vaults nearly full loses some of it, so it pays to have room to spare.
- **Only one bank counts.** In old cities with a spare bank it is the one with the highest level, then the one that is being raised, so a paid upgrade always belongs to the bank that counts. Only that one offers the upgrade.
- The bank can't be damaged, so it gets no health.
- The gold below the bank fills its shelves by how full its own room is. At level 1 a bar is one point, as today.
- Worth: one more per level, like every building. Two worth make one point of the daily award.

### Building it

- `BuildingGrowth`: the level, the work, its scaffold, saving and resuming. `IGrows` is what a building tells it: fronts, the benefit for the question, and what happens when it grows. Landmarks, both plants and the bank have one. Saved as `level` and `growth`; a plant or bank without them is level 1.
- `UtilityPlant.RunsAlone` is true at level 3. Its `Posts` are 0 then, and `LabourMarket` lets the worker go. `PlanetUtilities`, `IsVital` and `SupplyRisk` ask it.
- `PlanetUtilities.BestLevel` gives the level of the best working plant. `Building.OnFire` uses it for water.
- `Treasury.BaseRoom` follows the bank, `Interest` works out what it pays, `BankEventHandler.CatchUp` adds it to the award.
- The pictures of each level are in `Blockwork` (level 1) and `StationFronts` (2 and 3). `FacadeMap` and `SmokeStacks` know them.

### Looks

Ulrik on 2027-01-01, after seeing the first version: the bank should start much smaller, the plants should look industrial and the last power plant nuclear.

- **Bank**: one storey, then the front it used to start with, then two storeys more. The plot is as wide as before (`width` of its `PlanetFootprint`), so cities keep their places and the mountains of a new one don't move.
- **Power plant**: a brick boiler house with one chimney, then two taller chimneys and a turbine hall, then two cooling towers and a reactor. Coal smoke is gray, the cooling towers give white steam.
- **Water plant**: a pump house with one tank, then two big tanks with pipes, then a water tower beside a tank.
- A bank or plant that stands in a saved city at level 1 gets the new small front. What it does stays the same.

## Underground

Bunker, vault, backup generator and bunker entrance. A bunker costs 2 points, a vault 5, a generator 2 and an entrance 1, so 25 and 35 would be out of proportion: a second vault would always beat a better one. Their levels cost 5 and 8 (`BuriedRules`), which also fits in the pocket of a city without a bank. Work times are those of the other buildings, 90 and 150 seconds.

| | Level 1 | Level 2 | Level 3 |
|---|---|---|---|
| Bunker: beds, with two more for each of its two bed upgrades | 4 | 8 | 12 |
| Vault: room for points | 10 | 20 | 30 |
| Generator: fuel | 90 s | 180 s | 300 s |
| Generator: reach each way | 6 | 8 | 10 |
| Entrance: how far away people run to it | 3.5 | 5 | 7 |
| Entrance: how far its corridors go | 3.2 | 4.2 | 5.2 |
| All: health | as built | 100 more | 100 more |

- **A level digs one more floor** below the room, as wide as the room and a third as high. Two of them end just above the subway, so the ground a room takes stays the same. Beds, gold and fuel tanks stand on it, people sleep there and the gold and fuel show how full it is. The entrance gets more armor with each level and stays as tall as it was, because Ulrik asked for that: first steel plates, shutters and sandbags, then thick sloping walls.
- The dig for it looks like the one for a new room, with green tarps instead of blue. The room above stays in use.
- **A collapse takes a room back to level 1**, as it already takes the beds and stores of a bunker. Other buildings lose their levels too when they are lost. Work that was going on is lost with it.
- Rooms underground count for no worth, so their levels don't either.

### Building it

- `BuriedBuilding.Levels` holds the level and its `TimedWork`, which construction uses too. Saved as `level` and `growth`; a room without them is level 1.
- `BuriedFloors` draws the floors for all three kinds. `DigSites` keeps a site for each piece of work, not for each room, so the next level can start while the last tarps come down.
- The entrance is a `Building` and uses `BuildingGrowth`. `IGrows.PriceOf` lets it ask the lower price.
- `make-underground-art.py` draws the floors, `make-entrance-art.py` both armored entrances.

# Three levels for every building

Ulrik (1 January 2027): "All buildings should come in 3 levels initially." Ulrik has not confirmed the numbers or the choices below. They are the recommendations that were posted, started so the work isn't waiting.

## Steps

1. The nine buildings that had two levels: harbor, airport, subway station, factory, fire station, hospital, police, military base, missile silo. The silo has its own section below.
2. Power plant, water plant and bank. Parked.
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
- A building counts for one daily point per level (`BuildingWorth`).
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

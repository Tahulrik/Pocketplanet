# Buildings that turn up by themselves, and clean plants

Ulrik: "random buildings that can spawn with events, be for instance a solar plant, or a windmill farm that does not give unhappiness, and the same for water plants." Attractions for hotel guests will use the same arrivals later.

## Arrivals

`RobotArrival` becomes `BuildingArrival`, one component on the game handler that knows a list of `ArrivalGroup`s. It is data only, so a new building needs one line.

| Group | Buildings | On average every | Smallest city | At most |
|---|---|---|---|---|
| Robot | RobotHangar | 25 min | 5 | 1 |
| Clean plants | SolarFarm, WindFarm, SpringWaterworks | 20 min | 5 | 3 |

- Every 60 seconds of play each group rolls once with chance 1 / minutes. Nothing rolls while the city loads or an interior is open (as today).
- Only kinds that do not stand yet, as a building or as a construction site, can come. A group rolls nothing when it holds its maximum.
- Arriving is unchanged: a free plot anywhere, `PlanetOccupant.Settle`, `HangarRise`, `ArrivalNotice` with the text of that building. No free plot means no arrival.
- `IsOn` stays the switch for tests. `Summon(group)` is for the events menu and only works in god mode.
- Marker `IComesByItself` on `RobotHangar` and `CleanPlant`: the build menu offers such a card only in god mode. It replaces the check for `RobotHangar`.

## Clean plants

`CleanPlant : Building, ILandmark, IUtilitySource, IComesByItself`, with its service serialized on the prefab.

- Supplies the whole city as soon as it has risen. Needs no worker, has no levels, cannot burn, costs nothing and is worth nothing (`BuildingWorth` 0, like the hangar).
- It is not an `IBadNeighbour`, so it bothers nobody.
- `IUtilitySource { Service, IsOperational, RunsAlone, Level }` is implemented by `UtilityPlant` and `CleanPlant` (`RunsAlone` true, `Level` 1). `PlanetUtilities` keeps one set of sources. `Has`, `BestLevel`, `RunsAlone` and `HasOtherWorkers` read the sources. `Plants` still returns only `UtilityPlant`s, for everything about staff.
- With a clean plant standing, an ordinary plant of that service is no longer vital, so its worker may be used elsewhere. When the clean plant is lost the ordinary plant is vital again and `VitalPosts` staffs it.
- `BuildingNeeds` reports the service as supplied when it runs alone. A clean plant itself needs no power or water.
- Saving needs nothing of its own: the building comes back by prefab name, and the service is on the prefab.

## Looks

Blocky pictures from `AgentScripts/make-clean-plant-art.py`, each with something that moves through one small component, `PictureLoop` (pictures on the pixel grid, one after the other): the blades of the wind farm and the wheel of the waterworks. The solar farm gets a moving glint. Parts sit under the building's graphics, so they rise, hide and sort with it.

## Tests (written, not run)

A clean plant supplies the city without a worker; no home loses happiness; an ordinary plant is vital again once it is gone; a kind that stands does not come twice; the group stops at its maximum; the card needs god mode; save and load keep it.

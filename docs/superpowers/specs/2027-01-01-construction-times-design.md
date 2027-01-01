# Construction times, progress and living through an upgrade

Status: asked for by Ulrik on 2027-01-01. Quotes are Ulrik's, the numbers and the rest are my call.

- "rebalance construction time so its not nearly instant. Its nice if it takes a little. Especially higher level upgrades"
- "Construction sites should be able to be clicked and have a progressbar and an estimated time completion."
- Residents "should stay there while its being upgraded". "The same for rooms".
- "A building under construction should still be possible to zoom into and see the rooms as well"

The city is paused while the game is closed and sessions are short, so nothing above ground takes longer than two minutes.

## Times

All in `Buildings/WorkTimes.cs`, in seconds. Nothing derives a time from a price any more.

| Work | Was | Now |
| --- | --- | --- |
| New small house / medium / large | 3 / 7 / 20 | 20 / 40 / 60 |
| New shop | 3 | 30 |
| New service or plant | 10 | 45 |
| New landmark (resort, airport, factory, bridge...) | 10 | 60 |
| House to medium / to large | 7 / 20 | 45 / 90 |
| Shop, first step / second step | 6 / 12 | 30 / 75 |
| Room to level 2 / 3 | 6 / 12 | 20 / 45 |
| Station core / tank, garage or other place outside | 36 / 18 | 90 / 45 |
| Bridge look / walkway | 6 / 12 | 20 / 45 |
| Resort to level 2 / 3 | at once | 60 / 120 |

`Building_ConstructionSite.buildingSpeed` is set from `WorkTimes` when a site is made, instead of in five prefabs. Saves keep progress as a share, so they stay valid. The silo's second bay, missiles and pads are instant today and follow in a second step.

Building underground takes longer, because Ulrik found it too fast: 2 min for a bunker or a generator, 3 min for a vault and 2 min 30 s for a silo or a subway station.

Ulrik liked neither the first digging nor tarps inside buildings. Inside, a new room is a blue plan that the finished room replaces piece by piece, behind an open scaffold (`RoomSite`). An upgraded room stays in sight behind the same scaffold. On the street the crane stands in front of the tarps.

Underground (`DigSchedule`, `DigView`) "a first layer of dirt" is removed, "then steel beams get added there.. then more dirt, then more beams". When all the beams are up, tarp is hung. When the work is complete the tarp is removed, and then the beams.

In god mode every job is done within 10 seconds (`WorkTimes.Pace`), also one that was already going on. Questions and countdowns show the real time.

## A house is upgraded in place

Before this, `ConstructionHandler.TryUpgrade` removed the house at once, made its residents homeless and put a site on the plot. Now the same house becomes the new one:

1. `TryUpgrade` checks `CanRenovate` and finds room for the new footprint. A wider house settles on its new placement at the start (a shift of at most 1.5) and its foundation is widened. A smaller one keeps its plot. Without room nothing changes.
2. `Renovate(prefab)` starts an `UpgradeWork`. `IsUnderWork` is true, so no second upgrade, repair or downsizing starts meanwhile. Residents come and go, and it can be opened with "Inside".
3. The green scaffold is measured on the bigger of the two facades.
4. Fire pauses the work. A lost or abandoned house ends it. While the player is inside, the result waits until they step out.
5. At the end `HouseFront.Become` gives the house the picture, collider, animator, size, places, health and name of the new prefab. Rooms, wealth and residents stay, because the object stays. Whoever no longer fits goes to `Rehousing`.
6. The residence saves `renovation` (prefab name) and `renovationWork` (share), and `ResumeWork` starts it again. Old saves with an upgrade site still load through `SitesPart`; that path stays for them only.

Downsizing by the budget (`BuildingEvents.Demote`) goes the same way. Resorts use `UpgradeWork` too, with `Rise` at the end. Bridges and resorts save pending work as a share; an older save has the pending bridge look as done.

## Progress bar

`IWorkInProgress { float Progress; float SecondsLeft; }`, implemented by `UpgradeWork`, `BuildingRepair` and `Building_ConstructionSite`. `Building.Work` gives the running one or null. When the selected object has work in progress, `ArcMenuView` shows a bar with "1:20 left" under the building, above the ring when there is no room below. It hides while the info panel is open. Info texts say the time left too, and so does the room panel. A burning building shows "Paused". Work that waits for the player to step out shows 100%.

## Looking inside a new building

A blue site has no building yet. `SitePlan` keeps a copy of the prefab under an inactive parent, so it never wakes up or registers, and draws its facade at the site. The copy gets full health, and a resort the kind its plot decides. Its rooms start as blue plans, which the rooms themselves replace from the floor up, one room after the other, as the site progresses. Nobody is inside and nothing can be upgraded. The view closes when the site is done or lost. `CityInterior.HasInside/Open` accept a site whose prefab has an inside, so both the "Inside" button and the second tap work.

## Checks

Written, and run by the background suite: residents keep their home and may be inside during an upgrade; it is saved and continued; a smaller house lets people go; a lost house ends the work; the site's progress gives the right time left; the plan of a site never registers as a building.

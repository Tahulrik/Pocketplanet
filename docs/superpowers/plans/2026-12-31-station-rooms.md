# Station rooms: beds, cells, crew and water

Second part of the [station upgrades](../specs/2026-12-31-emergency-station-upgrades-design.md), after [range and core upgrade](2026-12-31-station-range.md). Garages and helipads follow separately.

Ulrik, 2026-12-31: "The internals is what allows you to serve more 'customers' that will stay in there for a while before they are coming out again. And other room types will allow for more crew." and "Any citizen can be injured and must be brought to the hospital." Numbers and the "full" rule are proposals he has not confirmed. They must be easy to change.

## Rooms

Each station keeps two rooms at 1 point per level (`WorkplaceRooms.Station`). They replace damage reduction and building health. The core upgrade gives +100 health and takes over the 20% damage reduction.

- Hospital, treatment ward: 2 beds, then 3, then 4. Police, cells: 2, 3, 4. Fire station, equipment bay: water 50% then 100% stronger.
- Dispatch, in all three: 1 then 2 more posts, by raising `MaxWorkers`. The jobs system fills posts.
- New `RoomBenefit` values `Places`, `Crew`, `Water`, applied in `WorkplaceRoom.ApplyUpgrade`. Text in `RoomInspector`. Station info shows beds or cells in use and the number of posts.

## Guests

- `StationGuests` (new, abstract): who stays, for how long, and the capacity. `Admit`, `Tick`, `Evacuate` move here from `HospitalWard`. Subclasses decide what happens at the end of a stay and when the building is lost.
- `HospitalWard`: 15 seconds, then leaves in full health. Evacuated patients call for help again, as today.
- `CellBlock` (new): 30 seconds. At the end `Building_PublicService_PoliceStation.SentenceServed(person)` is called once. While nobody handles it the robber is removed. If the station is lost, prisoners go free. The hook and the loss share one release: arrest ended, status from their health, no longer wanted, and a new crime planned, because a robber only plans one when they appear. A robber whose own home is lost still leaves with it, also from a cell, and then the hook is not called. Today an arrested robber is removed on arrival.
- The loss is handled on `Building.OnDestroyed`, before `Kill` removes the crew. An escorted robber follows the officer by position instead of being parented to them, so losing the officer frees the robber too.
- `HasRoomFor(target)` on the station: true when the target needs no bed or cell, otherwise guests plus own crew bringing someone must stay below the capacity. `Answer`, each candidate in `NearestFreeStation` and a crew's search for its next job ask it. A crew member looking for a job doesn't count itself. Fire stations always have room.
- The guest list remembers which crew was sent for a guest, at most one per post, and checks whether they still are. No scan of all people.
- In the room view guests are in the ward or cells, and staff in Dispatch.

## Every injured citizen goes to hospital

Today only fainted civilians are carried and injured ones are patched up in the street. Now both are carried. When the medic arrives, an injured civilian falls asleep (`CitizenStats` status `Incapacitated`, health unchanged) and then follows the path of the fainted. They stop walking and still wake after 2 minutes if the medic disappears. Crew and robbers are treated on the spot as today, although the first draft of the design wanted them carried too. Ulrik can overrule this: a crew member belongs to a call, and the jobs thread decides what happens to residents on duty.

## Tests to write

Beds full: a third patient waits until one is free. Cells: a robber stays 30 seconds, then is gone, and the hook fires once. A demolished police station frees its prisoners. A room level adds a bed, a post, water. An injured walking citizen is brought in. Existing `EmergencyCrewTests` expect the robber to vanish on arrival and need the new timing.

## Also in this step: the core upgrade takes time

- After paying: `coreWork = UpgradeWork.Begin(this, StationCore.UpgradeSeconds, EndCoreUpgrade)`, then `RefreshActions`. That is 36 seconds, with green scaffolding. The price is 25 points because of Ulrik's vault rule and no longer sets the time. It pauses during a fire and doesn't finish while the player is inside. The station keeps working.
- `EndCoreUpgrade(completed)`: clear `coreWork`. If completed, raise range and health and swap the picture. Refresh actions and condition either way. When the building is lost first, the points are lost.
- Override `IsUnderWork` with `|| coreWork != null`, so repairs and a second upgrade are refused meanwhile. Info shows `coreWork.Progress`. The question names the seconds, as the shops do.
- `StationRangeTests` expects an instant upgrade and has to wait for the work.

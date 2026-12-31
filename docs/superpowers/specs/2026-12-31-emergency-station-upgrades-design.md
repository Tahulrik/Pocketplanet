# Emergency station upgrades

Status: draft, waiting for Ulrik's answers to the open questions. Nothing here is built. Covers the hospital, police station and fire station, and the core requirement for the silo.

## Decided by Ulrik on 2026-12-31

- Upgrades are modular, like the launch station and similar buildings.
- External modules are car garages and helipads.
- They need an upgraded core building to have space. The missile silo gets the same requirement.
- Internal rooms let the building serve more "customers", who stay for a while before they come out.
- Other room types allow more crew.
- An upgraded building has a better service range. Helicopters go across the planet.
- Any citizen can be injured and must be brought to the hospital.

Jobs, shifts, uniforms and citizens turning to crime belong to the thread "Give citizens jobs, shifts and uniforms".

## Steps

Each is built and seen working before the next.

1. **Bigger building, range and rooms.** The core upgrade, a limited service range, beds, cells and crew rooms. Every injured person is carried to hospital, robbers and crew included.
2. **Garages.** Crew drive, which is faster and reaches further.
3. **Helipads.** Crew fly anywhere on the planet, across the sea too.
4. **Silo.** It needs the core upgrade before it has all its space. Being built by the session "Silo rockets and space station", which reports that Ulrik told it to go ahead. It follows proposal 4 below, with the core upgrade at 6 points. The stations should match its names and menu layout.

## Open questions, with the proposal

1. **Range.** Today one station covers the whole planet. Proposal: a new station reaches a quarter of the planet (6 units each way of 48 around), an upgraded one almost half (10), one with a garage two thirds (16), and one with a helipad everything. Nobody comes to an emergency outside every station's range.
2. **Outside space.** Proposal: the core upgrade opens two places, filled with garages and helipads in any mix. Garages stand on the ground floor and helipads on the roof, so no extra land is needed.
3. **Full building.** Proposal: with no free bed or cell the station doesn't answer. Fainted people wake after two minutes and robbers get away. A fire station has no guests, so its room makes the water stronger instead.
4. **Silo.** Proposal: the hatch slot is open from the start and the roof slot needs the core upgrade. With both locked, a new silo could do nothing.

## Defaults, to be judged by playing

Core upgrade 6 points, each module 3, each room level 1.

## Boundary with the jobs thread

- `Building_PublicService.MaxWorkers` is the number of posts. Crew rooms raise it here. A post may be empty.
- Jobs owns `Recruit`, `TakeCrewMember`, `CreateCrewMember`, `crewSize` and `Building.RemoveCitizens`.
- This work owns dispatch, range, vehicles, beds and cells. It calls one hook when a robber's sentence ends, and jobs decides what the person does next.

## Known consequences

- The two current station rooms give damage reduction and building health. They would become the guest room and the crew room, and the core upgrade gives the health instead.
- Limited range makes today's stations weaker until they are upgraded.
- The [blocked sea](2026-12-31-blocked-sea-design.md) check and the range check both belong in `EmergencyStation.NearestFreeStation`.

## Agreed with the subway work

- "Is it in range" and "can they get there" stay two separate checks, so either can change alone. Crews ride the subway to connected continents.
- Walking distance comes from `LandMap.Walk` in `Scripts/Planet/Transit`, which is infinite across the sea. Plain arc distance would be wrong once the sea is blocked.
- Decided by Ulrik, as reported by the subway session: crews take the train beyond their station's range. An emergency on a connected continent is answered, only slower than from a local station. Still open: whether range limits calls on the station's own continent when a train would bring the crew closer.
- Helicopters are the exception to the blocked sea, through a "can fly" property. An unconnected continent then needs its own crews or a station with a helipad.
- A crew action exposes who it carries or escorts, because that person needs their own window on the train.

## Notes for the silo step

- The core requirement replaces an earlier decision: a new silo has two open slots. Its cost of 12 points and 3 per slot stay.
- `SiloSlots.Capacity` stays the maximum, because it sizes arrays in `RocketYard` and `RocketPads`. A separate count of open slots drives `HasRoom`.
- `HasRoom` also drives `OrbitFleet.Rank`, `OrbitMenu`, `CanInstall` and the Upgrade button. "Every silo is full of missiles" would be wrong for a silo that only needs the core upgrade.
- Leave room in the Upgrade menu for the approved spaceplane pad (6 points, replaces an empty rocket pad).
- Rerun `SiloSlotsTests`, `RocketYardTests`, `SiloTests`, `RocketTests`, `StationTests` and `AgentScripts/DistrictCheck.cs`. Most install two parts at once, so they need the core upgrade first.
- Update the [silo design](2026-12-31-silo-slots-design.md) and the Spaceport section of `docs/districts.md`.
- The silo session leaves these files alone until it hears that this step is done.

## Confirmed by the jobs thread

- Dispatch uses only `HasFreeCrew` and `TakeCrewMember`. The first can be false while `MaxWorkers` is higher. The second is only valid after the first.
- Two hooks, each called once per person: a patient is released, and a sentence ends.
- While nothing handles the sentence hook, a robber is removed after the sentence, because today's robbers have no life to return to.
- A worker in hospital keeps their post. Don't put them back on the `Resting` list from the ward.
- The jobs thread changed `CreateSpecial` to `CreateWorker` inside `CreateCrewMember` in all three station files. Re-read those files before editing, so the change survives.

## Match the finished silo

The silo session reports its core upgrade as built and tested, uncommitted. The starting rule and prices are not yet confirmed by Ulrik.

- Names on `SiloSlots`: `Capacity`, `IsExpanded`, `HasRoom`, `CanStillGrow`, `TryExpand()`. On the building: `CoreUpgradeCost`, `CanUpgradeCore`, `TryUpgradeCore(payer)`. Extract a shared class if the stations need the same.
- Menu: "Core upgrade" is the last choice inside "Upgrade", with the detail "6 pt · Second bay". The Upgrade button shows the part price while a slot is free and 6 pt when only the core is left. It disappears when nothing is left to buy.
- Look, redesigned and reported as approved by Ulrik: a central bunker with a bay on each side in the town's block style. The right bay is open from the start. The left one is fenced off until the core upgrade opens it (`SiloParts.OpenBay`). Previews: [new](../previews/silo-bays-new.png), [menu](../previews/silo-bays-menu.png), [full](../previews/silo-bays-full.png)

## The subway is in the shared folder

- `EmergencyStation.NearestFreeStation` now requires `Reach.Connected` and ranks same-land stations first with `Reach.Remoteness`. The range check goes on top of that.
- `PublicServantAction.Passenger` and `OnUnreachable` exist, so don't build them again. `Reach` and `Traveller` in `Citizens/Travel` are the places to add flying. Overview: [subway](../../subway.md).

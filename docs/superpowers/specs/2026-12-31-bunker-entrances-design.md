# Bunker placement and entrances

**Status:** steps 1 and 2 are built. Step 2 was approved by Ulrik on 2026-12-31 ("yes to the bunker entrances"). More underground building types are asked for, chosen: bank vault first, then backup generator (step 1b). 

Ulrik, 2026-12-31: underground placement should work the same as above ground, not bound to certain spots, and the player has to create entrances on the surface that connect to the bunkers.

## Step 1: free placement

- The bunker is a card in the Build menu, held and dragged like any other (`BunkerSite`, from the [one set of controls](../plans/2026-12-31-one-set-of-controls.md) work, which replaced the first version in the underground panel). The plus signs and the tap-then-Build preview are gone.
- `ShelterNetwork.Vacant` decides where a bunker fits, as before: free ground in the first band, under land. It never had fixed spots, the plus signs only suggested them.
- Read from "the same as above": placement is free along the planet. Bunkers keep one depth.

## Step 1b: more underground buildings

Ulrik, 2026-12-31: the build menu should only show the buildings for the current layer, and "I dont think bunkers should be the only underground building possible". Subway stations stay surface buildings: the subway is a layer of its own, separate from the bunkers.

- Proposed marker: a card whose prefab has an `IBuried` component is placed underground; the player is underground when `PlanetDistricts.IsUnderground`.
- `BunkerSite` and `ShelterNetwork.Vacant` become one rule for any underground building's width, once the first extra building is chosen.
- Chosen by Ulrik on 2026-12-31: "Bank vault (built, see 2026-12-31-vaults-design.md), then backup generator". A clinic was suggested too, not chosen yet.

## Step 2: entrances (approved)

Decided by Ulrik: an entrance stands within tunnel range (3.2 units) of a bunker, and joined bunkers can share one. Changed by Ulrik later that day: "If all entrances are destroyed the same rules count as for citizens trapped otherwise. When you look away they get teleported home".

### Rules
- **Entrance**: a small surface building (`BunkerEntrance : Building, ILandmark`), 1 point, any row, land only, built through a construction site like every building. The city never builds one by itself. It reserves no ground below.
- **Bunker**: 2 points instead of 3, so bunker plus entrance still costs 3. It has no street hatch of its own any more.
- **Route**: an entrance leads to every standing bunker within 3.2 units along the rim, if no launch shaft or subway stairwell lies between and both are on the same land. This is worked out from the current state, never stored as a decision. Building another bunker therefore never cuts one off. Tunnels and other bunkers don't block a route.
- **Placing** outside the range of any standing bunker is refused, with the reason "No bunker within reach".
- **Usable**: finished, standing and not on fire. Power and water don't matter.
- **Evacuation**: a person runs to the nearest usable entrance within 3.5 units from which a free bed can be reached through open tunnels. A drill remembers the selected bunker, not only its place: people use only entrances that reach that bunker, and its joined bunkers take the overflow. As now, someone on other land than that entrance stays put.
- **On the way**: if the entrance is destroyed, burns or no longer reaches the bed, the person gives up the bed and the next scan (0.4 s) finds another.
- **Inside**: losing one entrance changes nothing while another finished entrance reaches the bunker through open tunnels. When the alarm ends people come up at the entrance they used if it still reaches them, else at the nearest one that does. A burning entrance lets people out but not in.
- **Trapped**: people inside a bunker that no finished entrance reaches stay there, also after the alarm. As soon as the player can't see that bunker they are home, during an alarm too. This is the visibility rule rehousing already uses (`HomeSeeker.IsVisible`: on screen with a margin, and zoomed in enough to see people), moved to a shared helper and asked of the bunker's middle and both ends. If their home is on fire or out of use they wait. If they have none, they appear on the street above the bunker once that spot is unseen too, and rehousing takes over. A new entrance frees them at once: then they walk out normally.
- **Collapse or removal** of the bunker itself still puts its people on the street right away, as now.
- **No entrance**: a bunker that no usable entrance reaches through open tunnels shows "No entrance" underground and in its Info, and its Shelter command is unavailable. "All clear" is always available, or a drill could never be ended.

### Structure
- `BunkerEntrance` keeps a static list like `SubwayStation`, with `Open => Ready && !IsOnFire`.
- `EntranceRoutes` (new class next to `ShelterNetwork`): `Leads(entrance)` (all bunkers it reaches), `InReach(arc)` for placing, `Usable(arc, limit)` returning entrance and bed, `HasEntrance(bunker)`. Leads are cached and recalculated after a change in the underground track, the network or any entrance's finished or burning state. The states are checked every frame from `PlanetDistricts.Update`, as `Subway` does with stations.
- `ShelterNetwork.FindBed` stays as it is and starts at the bunkers the entrance leads to. `Closest` goes. Free beds are looked up once per entrance and scan, and again only after one is given out.
- `SeekShelter` takes a `BunkerEntrance` instead of a bunker as entrance. `Evacuation.Tick` ends a stay only when there is a way out, and otherwise sends unseen people home with a `HomeVisit`, as `HomeSeeker.MoveIn` does, but without registering them as residents again. Only living people who are inside with this as their current action can be trapped: runners, removed people and replaced actions free their bed as now. `Release()` stays unconditional, because a collapse empties the beds with it, and it comes before the `HomeVisit`.
- `EntranceSite : IBuildSite` wraps `SurfaceSite` and adds the range rule. `PlacementReason.NoBunker` goes at the end of the enum.
- `UndergroundMap`: the hatch per bunker is replaced by a ladder per entrance, down to the bunker's roof when it stands over the bunker, else down to tunnel depth and along to the bunker. While an entrance is held the underground is revealed and its route is previewed.
- `Bunker.ActionState` includes whether an entrance reaches it, and the map redraws when leads or entrance states change.
- `BuildingActionProvider` describes where an entrance leads. `CardInfo` and `SelectionNameplate` get its name.

### Tests to write
Every bunker in range is reached; out of range and behind a silo shaft gives none; an extra bunker next to the entrance doesn't cut off the first; a drill fills the selected bunker's network and can always be ended; collapse and rebuild; drill without an entrance shelters nobody; one entrance fills two joined bunkers and a sealed tunnel stops that; burning entrance is skipped; entrance destroyed on the way; last entrance destroyed while inside: nobody moves while the bunker is in view, everyone is home once it isn't, also without a home; a new entrance frees them; placing out of range costs nothing. `BlockedSeaTests`, `ReachTests` and `PanicAudioTests` use bunkers as entrances and change.

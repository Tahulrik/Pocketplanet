# Spaceplane (space station, part 2)

Builds part 2 of the approved [space station design](../specs/2026-12-31-space-station-design.md). Player rules, prices and times are in that spec and don't change. This plan says how they fit today's code, which has gained the subway, airports, `Rehousing`, fading moods and one set of controls since.

## Parts

**Slots.** `SiloPart.SpaceplanePad`. `SiloSlots.TryReplace(slot, part)` only replaces a rocket pad. `RocketYard.FreePad` becomes public and gives the empty pad. `Building_PublicService_MissileSilo.TryFitSpaceplane(payer)`: needs `CanBuild`, a free pad and 6 points; swaps the pad picture and creates a `Spaceport` for that slot. `HasPad` still means a rocket pad.

**Berths.** `StationPlan.Reserve()` returns a `Berth` for a docked habitation wing that nobody reserved, or null. `Release(berth)` frees it. `TakeHit` marks the berth of the lost wing `Lost` and drops it, so a new wing in that dock starts free. `Berth.Visitors` is set while a plane is docked. `SpaceStation.Bonus` = 3 for the core + min(12, 3 x visitors on all current berths).

**Spaceport** (`Districts/Spaceport.cs`, one per spaceplane pad, ticked by its silo's `Update`). Stages Home, Boarding, Climbing, Docked, Landing.

- `Accepts(person)`: person is on the same land (`Reach.SameLand`), silo operational, no fire or repair, and either Home for at least 20 s after the last landing with a free berth, or Boarding with fewer than four bookings that still hold.
- `Book(person)` reserves the berth on the first booking and returns a `BoardPlane`.
- A booking holds while it is still its person's `CurrentAction`, not paused, and the person is on their feet. Every tick first drops the others for good, so there are never more than four, and an old `BoardPlane` that comes back after a stun or talk is refused and ends itself.
- Boarding is cancelled when the berth is lost, the silo stops operating or burns, or no booking holds. It departs when every holding booking is inside, or 40 s after the first one entered. During a repair neither happens and the clock stands still.
- Departure: each `BoardPlane` inside is stopped, then its person gets a `SpaceTrip`.
- Flight is one number from 0 to 1 along `DockCourse`. Climbing raises it, landing lowers it, so turning back halfway needs no extra path. The plane keeps its nose up and lands tail first.
- Berth lost while Climbing or Docked: passengers leave by capsule, the plane turns back empty. Lost while Landing: nothing changes.
- Landed: every trip ends with the boost, the berth is released.
- Silo no longer `Ready` (destroyed or demolished), or disabled while its scene stays loaded: passengers leave by capsule, the plane and berth are gone. Safe to call twice.

**BoardPlane** : `BuildingVisit`, endless duration, `CanStay` = base and still expected by the port.

**SpaceTrip** : `CitizenAction`. Hides the person with colliders off, as `SeekShelter` does, and leaves them standing at the silo, so homes, land and distance checks keep working. They can't be robbed or hired meanwhile. No target. `End(bonus)` is the only way out, works once, and is called by the port or the capsule, so a fainted passenger also returns. `StopAction` from elsewhere does nothing while they are away. When a stun brings back a finished trip, it ends itself.

**EscapeCapsule**, owned and moved by `OrbitFleet` because the silo may be gone. Three seconds from the station to the shore nearest the silo, then every trip ends without a boost.

**Choosing.** In `Citizen_Civilian.GetNewTask`, the existing 25% outing roll first asks `OrbitFleet.PortFor(person)`, then the resorts. Errands and work still come first.

**Boost.** `PersonMood.ReturnFromSpace(30)`: a flat +30 for 120 s, added after the clamp to 100, restarted and never stacked. `TravellerStar` floats over their head until it ends and hides indoors. Citizen Info adds "Back from space".

**Menus.** **Upgrade** also shows when a rocket pad is free, with **Spaceplane** ("6 pt · Replaces a rocket pad", with confirmation). Silo Info gets one line per plane. The station's Info shows visitors, and a wing's launch text says it needs a spaceplane until one exists.

## Tests

Edit Mode: replacing only a rocket pad; berths reserved, released, lost and free again after a new wing. Play Mode (`SpaceportTests`): price and availability; full trip with boost over 100; four seats, also after a stun; latecomers; every row of the spec's "When something goes wrong" table; bonus from docking to undocking, at most 12; two planes never share a wing; no one stays hidden after any interruption. Written, not run, per the project's test rules. A play-through on a separate copy checks the real flow and takes the screenshots.

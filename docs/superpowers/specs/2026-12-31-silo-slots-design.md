# Two-slot silo

**Changed on 2026-12-31 by Ulrik:** a building needs an upgraded core before it has space for all its modules. The hatch slot is open from the start. The roof slot opens with a core upgrade for 25 points (6 before the vaults), shown as a deck on the roof. Where this document says a new silo has two open slots, that no longer applies.

**Changed again on 2026-12-31 by Ulrik:** all missiles are underground, the silo doors visibly open and shut around a launch, and the silo is redrawn in the town's block style. This replaces the launcher on the hatch, the launcher on the roof and the roof deck.

- The slots are two bays beside a central command bunker, inside the same width. The right one is open from the start. The core upgrade opens the left one.
- Missiles in either bay rise from a shaft. The bay's own two doors open 0.8 seconds before a launch and start to shut 1 second after it. Several launches close together keep them open.
- A rocket pad stands on top of its bay. Both pads are the same size now, and so are their rockets.
- The missile is redrawn about 40% smaller so it fits between the doors. What it hits, and how fast it flies, is unchanged.
- `SiloParts` places everything, `SiloDoors` moves one pair of doors. The old lid, its animation and the grow-out-of-the-launcher effect are no longer used.
- [Sketch](../previews/silo-redesign-sketch.png)

Step 1 of 4 on the way to rockets and a space station. A new silo is an empty base. The player decides whether it becomes a missile defence, a spaceport or both.

## Intent

The missile silo should not be committed to anything when it is built. The upgrade is a choice, and what was chosen is visible on the building from the street.

## Decided by Ulrik

- A new silo has two free slots and no function until one is filled.
- Each slot takes **missiles** or a **rocket pad**. Both slots may hold the same thing.
- The parts are drawn over the silo, inside its current width. The silo needs no extra land.
- Missiles above ground open up expansion below ground.
- The silo costs 12 points (was 15). Each slot costs 3.
- The first slot is on the low hatch, the second on the roof of the control building. They fill in that order.

## Behaviour

- **Upgrade:** tapping the silo shows **Upgrade · 3 pt** with **Missiles** and **Rocket pad**, in the same menu shops use. It disappears when both slots are full. It is unavailable during construction, a repair or a fire, or with too few points. A power or water outage doesn't block it.
- **Missiles:** each launcher lets the silo have four missiles in the air at once. One missile is still sent per meteor, and with two launchers they take turns. The second launcher therefore helps in meteor showers, not against a single meteor. If meteors are already falling when the launcher is added, the silo fires at those no missile is chasing yet.
- **Aiming:** each missile goes for the meteor it was sent after. If that one is gone, it picks another that is still falling, preferring one no missile is chasing. Today every missile picks for itself, so several can chase the same meteor or one that has already exploded, and extra missiles would be wasted.
- **Leaving the roof:** a missile is twice as tall as the silo, so on the roof it stays hidden during the two-second countdown, then grows out of the launcher as it climbs. From the hatch it still rises from underground.
- **Rocket pad:** satellites launch from the pad for 1 point, exactly as today. The limit of four and the +3 happiness each are unchanged. A second pad has no extra effect until step 2, and the menu says so before you buy it.
- **Empty silo:** never fires. **Info** says "No missiles or rocket pad yet". With parts installed it lists them.
- **Below ground:** the launch bay is locked and shows no missile until a launcher is installed. Its two upgrades still add one missile each to the silo's total. The other two rooms work from the start.
- **Orbit view:** the tracking radar and the pad purchase are removed. The view uses the nearest finished silo with a pad, then the nearest with a free slot. The satellite rises from the pad itself.

  | City has | Orbit view shows |
  | --- | --- |
  | A silo with a pad | **Launch**, as today |
  | A silo with a free slot, no pad | "Add a rocket pad from the silo's Upgrade menu" |
  | Only silos full of missiles | The option to build another silo |
  | No silo | The option to build a silo, now 12 points |

- A filled slot is permanent. The parts share the silo's health and are lost with it.

## Art

New launcher and pad pictures in the silo's flat grey, white and red, each fitted to its slot. The pad shows a crane and an empty stand, because the rocket itself arrives in step 2. The antenna stays where it is: the roof has room beside it. The silo picture is therefore unchanged, and so are its measured window and door.

## Approaches

1. **The silo owns two slots, and each part is a picture placed on the building** (chosen). Follows how shop signs are mounted. The plot, health, fire and cracks keep working untouched.
2. A separate building picture for every combination. Seven pictures to draw and measure, and more again when rockets are added.
3. Swap the silo for a different building, as house upgrades do. It would rebuild the plot, and lose damage and room upgrades.

## How it is built

- `SiloSlots` (new, plain class): what each slot holds, whether another part fits, how many of each. No Unity objects, so it gets Edit Mode tests. It lives in `Scripts/Planet`, the only code those tests can reach.
- `SiloParts` (new): draws a part at its slot, tints it with the building's row and gives the launch point of each slot. Parts draw in front of the walls and behind flames and repair scaffolding.
- `Building_PublicService_MissileSilo`: owns both, charges for a part and fires missiles. `MaxWorkers` starts at 0 and rises by 4 per launcher, so launch bay upgrades keep adding to it. It passes the meteor to the missile. The hatch opens only when the missile leaves through slot 1. `PortLevel` and `UpgradePort` go away.
- `MissileBehaviour`: keeps the meteor it is given, looks for a new one at most a few times a second instead of every physics step, and has no collider until launch and then only touches meteors, so the planet, the silo and other missiles can't push it.
- `OrbitFleet` and `OrbitMenu`: use "has a pad" in place of port level. Silos rank by pad, then free slot, then distance.
- `InteriorRoom`: a room can be locked with a reason. The launch bay asks the silo each time, because rooms are only created when Inside is first opened. The lock also blocks the purchase itself. The room popup shows the reason and disables its button.
- `BuildingActionProvider`: adds the silo's Upgrade menu and Info line.
- Silo prefab: cost 12, `MaxWorkers` 0.

## Checks

- Edit Mode: slots fill in order, accept duplicates and refuse a third part.
- Play Mode: a new silo ignores a meteor; a launcher makes it fire; two launchers allow eight; missiles in a shower take different meteors and ignore exploded ones; points are charged once and only on success; the launch bay unlocks whether or not Inside was opened first; orbit launches only with a pad.
- `AgentScripts/DistrictCheck.cs` and `WorkplaceCheck.cs` follow the new flow.
- Screenshots: empty, missiles, pad, mixed, a damaged silo with parts, a roof launch, and the upgrade menu.
- `docs/districts.md` and `docs/house-interiors.md` describe the new silo.

## Left out

Building or storing rockets, swapping or removing a part, new sounds, save data.

## Later steps

2. **Rockets:** settled in the [rocket design](2026-12-31-rocket-launch-design.md).
3. **Danger on the way up:** a climbing rocket can be destroyed. Open: which disasters reach it, and whether debris falls. Meteors can already hit a climbing satellite.
4. **Space station:** citizens travel there and come back happier. Open: how they get there, and how large the boost is next to +3 per satellite.

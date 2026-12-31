# Rockets on the pad

Step 2 of 4 on the way to a space station. Follows the [two-slot silo](2026-12-31-silo-slots-design.md). A rocket is built on the silo's rocket pad, waits there in view, and is launched to release a satellite.

## Intent

A satellite should be something the player saved for, watched being built and sent up. One good budget day pays 3 points and buys one rocket.

## Decided by Ulrik

- A rocket costs 3 points and takes 20 seconds to build. Launching is free.
- Each rocket pad holds one rocket, so a silo with two pads can build and store two.
- A fire or a repair pauses construction and blocks launching. The rocket survives both. It is lost, without a refund, only when the silo is destroyed or demolished.
- The limit of four satellites at +3 happiness each stays. A rocket can still be built when four are up, and waits as a spare.

## Behaviour

- **Build:** a silo with a free pad shows **Rocket · 3 pt** in its own menu. It is unavailable with too few points, or during a fire or a repair. A power or water outage does not stop construction.
- **Assembly:** three sections come down from the crane one after another: booster, tank, nose. The rocket is ready when the nose lands. A paused rocket hangs where it is.
- **Launch:** a silo with a finished rocket shows **Launch** in its menu, and the orbit view offers it too. It needs power and water, no fire, no repair and fewer than four satellites, counting those still climbing.
- **Flight:** the rocket lifts off from its own pad, tilts as it climbs and grows so it stays visible from orbit. After four seconds it releases the satellite, then shrinks away. No debris. The climbing rocket cannot be tapped. The satellite can, from release.
- **Happiness:** the +3 starts at release, not at liftoff.
- **Meteors:** a meteor that meets a climbing rocket destroys both, as it does with a climbing satellite today. The empty rocket after release stops nothing. Other disasters are step 3.
- **Info:** lists the parts, then one entry per rocket: "Rocket ready", "Rocket 40%", or both, as in "Rocket ready + Rocket 40%".
- **Second pad:** the upgrade menu says "One more rocket" instead of "No effect yet".
- **Orbit view:** it prefers a silo that can launch now, then one with a finished rocket, then one with a pad, then one with a free slot, then the nearest. A spare therefore stays visible when four satellites are up or the power is out.

  | The chosen silo has | Orbit view shows |
  | --- | --- |
  | A finished rocket | **Launch**, disabled with the reason when it can't launch |
  | Only rockets under construction | The progress of the one closest to done, no button |
  | An empty pad | "Build a rocket from the silo's menu" |
  | No pad | As today |

## Art

One rocket in the silo's flat grey, white and red, drawn as three sections and a flame. It stands between the pad's two arms, below the crane hook. The hatch leaves about 280 pixels of height and the roof about 215, so the roof rocket is the same picture at 70%.

![Assembly, hatch, roof and flight](../previews/rocket-art.png)

## Approaches

1. **The silo owns a small rocket yard, and the orbit fleet flies the rocket** (chosen). Construction rules stay in a plain class that can be tested without a scene. The fleet already owns the limit, the happiness and the meteor check.
2. The rocket is its own building or construction site. It would need land, health and fire of its own.
3. The satellite wears a rocket picture while it climbs. Least code, but one class would then do construction, flight and orbit, and step 3 would have to pull it apart.

## How it is built

- `RocketYard` (new, plain class beside `SiloSlots`): progress per pad slot. Starts a rocket on the first free pad, advances every rocket being built, hands over a finished one. Knows nothing about points or fires.
- `RocketModel` (new): draws one rocket on a pad from its progress. The sections and their positions come from `SiloParts`, which gains the stand height and rocket scale for each slot. They are read once per rocket. Its pictures are forgotten by the row tint when it leaves.
- `Building_PublicService_MissileSilo`: charges for a rocket, advances the yard while it is standing with no fire or repair, so nothing is built in a collapsing silo, and hands a finished rocket to the fleet. Menus are refreshed when a rocket finishes, without closing a panel the player has open.
- `RocketFlight` (new, beside `Satellite`): the climb, the tilt and the shrinking empty rocket. It starts at the position and size of the rocket that stood on that pad.
- `Satellite`: starts in orbit, with no climb of its own.
- `OrbitFleet`: holds flights and satellites. At release the satellite takes the flight's place in one step, so a launch never counts twice. The empty rocket is only a picture, outside the limit and the meteor check.
- `OrbitMenu`, `BuildingActionProvider`: the texts and buttons above. The 1-point launch cost goes away.
- `Building`: one protected method that raises the existing condition event.

## Checks

- Edit Mode: one rocket per pad, 20 seconds each, both pads at once, only finished rockets are handed over, a taken pad is free again.
- Play Mode: 3 points charged once and only on success; fire and repair pause construction and block launching; an outage blocks only launching; the rocket is still there after a fire; demolition removes it; liftoff from the right pad; no happiness before release; five rockets can't exceed four satellites; the count stays right through release; a meteor destroys a climbing rocket but passes an empty one; a silo destroyed mid-build stops building; the orbit view finds a spare in a farther silo. The existing pad launch test changes to match.
- `AgentScripts/DistrictCheck.cs` builds a rocket before it launches and waits for release.
- Screenshots: assembly, a waiting rocket on the hatch and on the roof, both menus, a damaged silo with all six menu buttons, liftoff, release in orbit.
- `docs/districts.md` describes rockets.

## Left out

Other disasters hitting a rocket, debris, the space station, new sounds, save data, cancelling or refunding a rocket.

## To find out by playing

- Is a waiting rocket exciting or only slow? With a free launch there is no reason to wait until four satellites are up.
- Is 20 seconds long enough to notice and short enough to wait for?

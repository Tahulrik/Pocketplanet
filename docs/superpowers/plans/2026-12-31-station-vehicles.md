# Garages and helipads

Third part of the [station upgrades](../specs/2026-12-31-emergency-station-upgrades-design.md), after [range](2026-12-31-station-range.md) and [rooms](2026-12-31-station-rooms.md).

Ulrik, 2026-12-31: "I'd expect external upgrades being car garages, and helipads. It needs to be and upgraded core building to have space for this." and "An upgraded building gives better service range, and helicopters will go across the planet." Numbers and the two-places rule are proposals he has not confirmed. They stay easy to change.

## Modules

- `StationFleet` (new, plain class held by `EmergencyStation`): two places, open once the core is upgraded. Each takes a garage or a helipad in any mix, 3 points, 18 seconds behind the green scaffold through `UpgradeWork`. A garage holds one car, a helipad one helicopter.
- The menu's Upgrade entry offers the core first, then "Garage" and "Helipad" with a question and the range preview, until both places are taken. Nothing can be bought during work or a fire.
- `StationModules` (new, view): a garage door in front of the ground floor, a pad on the roof. They follow the facade, no extra plot. The parked vehicle is visible there while it is home.

## Which way a crew goes

`EmergencyStation.WayTo(target)` picks the first that works, or none:

1. Free car, and the target is within 8 units by road (`Reach.IsWithinDrive`, crosses bridges).
2. On foot within the core's range.
3. Free helicopter: anywhere on the planet.
4. Train, ship or plane, as today (`Reach.JoinedByRide`).

`Serves` becomes "some way exists right now". It replaces today's two checks in `Answer` and `NearestFreeStation`. A crew on the road keeps its vehicle and takes a next job only if that vehicle can do it: `PublicServantAction.IsServed` asks the station with the crew member. The vehicle is free again when its crew is back on the Resting list or gone. That is derived from the crew, so nothing can leak.

## Travel

`Traveller` gets a `Vehicle` (none, car, helicopter) set at dispatch and cleared on return.

- Car: speed 3 times running. Uses `Reach.Roads` instead of `Reach.Land`. Never boards a train.
- Helicopter: speed 4 times running, straight over sea, shortest way round. The person's root rises to a cruise height above the tallest buildings and descends in proportion to the distance left, so it lands at the target. `Reach.CanReach` is always true for it.
- The crew member stays the acting object and the vehicle is a picture parented to them, shown while they travel. At the scene the vehicle waits on the ground while they work.
- A patient or arrested robber rides inside: hidden and moved along with the vehicle. Whoever ends the trip shows them again, also when the crew member is destroyed on the way.
- Someone in the air can't be hit or stunned.
- If the helicopter's crew loses its target over the sea, it flies home. Nobody lands on water: a target that runs into another building or ride is handled as today.

- Agreed with the bridges session: the vehicle on `Traveller` knows nothing about stations, because residents will drive later. `Travel.Driving` and `Travel.Airborne` tell a falling bridge whom to bring ashore and whom to leave alone. Cars drive at height 0 like `DeliveryVan`, sorting order -1.

## Tests to write

A car crew overtakes one on foot and crosses a bridge. A target 7 units away is answered with a garage and not without. A helicopter answers on an unconnected continent and brings the patient home alive. With the only helicopter out, a second overseas call waits. Demolishing the station with a patient on board leaves the patient visible on land. Modules need the core upgrade and are paid once.

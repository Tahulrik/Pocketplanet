# Garages and helipads

Third part of the [station upgrades](../specs/2026-12-31-emergency-station-upgrades-design.md), after [range](2026-12-31-station-range.md) and [rooms](2026-12-31-station-rooms.md).

Ulrik, 2026-12-31: "I'd expect external upgrades being car garages, and helipads. It needs to be and upgraded core building to have space for this." and "An upgraded building gives better service range, and helicopters will go across the planet." Numbers and the two-places rule are proposals he has not confirmed. They stay easy to change.

Status: built. Seen in the running game: ambulance, police car, fire engine, a helicopter to an unconnected continent, parking on another layer, and a station demolished while its helicopter was over the sea.

## Modules

- `StationFleet` holds two places, open once the core is upgraded. Each takes a garage or a helipad in any mix: 3 points, 18 seconds through `UpgradeWork`. A garage holds one car, a helipad one helicopter.
- Upgrade offers the core first, then "Garage" and "Helipad" with a question. The entry disappears when both places are taken.
- `StationModules` draws the garage door on the ground floor and the pad on the roof, shaded with the building's layer. A helicopter is visible on its pad while it is home, a car is out of sight.

## Which way a crew goes

`CrewRoute.Find` returns the vehicle and the seconds needed, or no way. It picks the first that works:

1. A free car, with the target within 8 units by road, bridges included.
2. On foot within the core's range.
3. A free helicopter, anywhere on the planet.
4. Train, ship or plane (`Reach.JoinedByRide`).

The same value decides whether a station serves a call and which station is quickest. A crew that is already out only takes a next job its own vehicle can reach (`CrewRoute.Allows`). A vehicle is free again once its driver rests or is gone, which `StationFleet.Settle` reads from the crew.

## Travel

A trip by car or helicopter is a ride, like the trains. The vehicle is an object of its own that carries crew and passenger, so hiding, stuns and falling bridges already treat them as riders.

- `IRide` is what a train ride and a `Vehicle` have in common. `Vehicle` knows nothing about stations, so residents can use it later.
- `Traveller.Step` starts a trip when the goal is more than .8 away or on other land. Shorter ways are walked.
- The vehicle follows a moving goal. When the goal is gone or the errand changes, it sets everyone down on the nearest land at height 0. A vehicle whose station is gone still brings its passengers ashore first.
- `CitizenAction.StandOff` keeps a fire engine 1 unit from the fire.
- A target in open water counts as unreachable. The game never leaves anyone there.

## Checks

Tests are in `StationVehicleTests`. `AgentScripts/StationVehicleCheck.cs` plays everything in the open editor (`Run`, or `RunCrews` for police and fire only). The art comes from `Temp/station-vehicle-art.cjs`, which is not in the repository.

Not tested: a car on a bridge that falls, a second overseas call while the only helicopter is out, and a fire that ends while the crew is on its way.

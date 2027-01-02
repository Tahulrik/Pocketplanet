# Residents' cars

Step 8 of [getting around](2026-12-31-getting-around-notes.md), after [bridges](2026-12-31-bridges-design.md) and the crews' [cars and helicopters](../plans/2026-12-31-station-vehicles.md).

Decided by Ulrik, 2026-12-31: a bridge is for vehicles and gets a walkway for people as an upgrade. One car window is one seat, the number depends on the model, and you can see who sits in each window. He was asked whether residents who own a car should drive and has not answered; this is the announced default. The numbers below are proposals and stay easy to change.

## What the player sees

- A resident who has bought a car (Car plaza, exists already) drives it to shops, work, the bank, the resort and home when the way is longer than 3 units. Shorter ways are walked.
- The driver's face is in the window. The car comes in a few colours, one per owner.
- It waits at the kerb a little beside the door while its owner is inside, and is out of sight in the garage while they are at home.
- Residents with a car use a bridge without a walkway. Their neighbours on foot can't.
- A resident's Info says where the car is: in the garage, parked or driving.

## Rules

1. **Where the car is.** Always in one place on natural ground, never on a bridge: out of sight in the garage, parked at the kerb, or driving. To use it the owner walks to it. A new or just loaded car is out of sight where its owner is at that moment.
2. **Garage.** When the owner comes home and the car is within 1.5 units, it is put away. A car left elsewhere stays there, unless neither a walk nor a ride leads back to it: then it is home again too, or an injured owner taken across by an ambulance would never have a car again. If the home is lost, the car waits out of sight at that place.
3. **Can drive.** The car stands on land the owner can walk to, and `Reach.Roads` joins it to the goal. `Reach.CanReach`, `Reach.Connected`, the labour market and the trip itself all use this one rule, so nobody is promised a trip they can't make.
4. **When they drive.** Only a `Citizen_Civilian` on a `BuildingVisit`, when the way on foot is longer than 3 units or doesn't exist. If there is another way, the car must also be within 4 units and be quicker, walk to the car included. If there is no other way, they fetch it from any distance, by train, ship or plane if they have to.
5. **One trip per errand.** Decided once, fetched, driven once. The rest of the way, from the kerb to the door, is walked. If a bridge falls while they walk to the car, they look for another way.
6. **Shops by car** have the full appeal of shops on the same land instead of the .2 of an overseas one. Jobs count the distance by road.
7. **Trouble.** The car is an `IRide`, so everything that holds for people on a train holds here. In an alarm drivers finish their trip first, like train passengers. If the errand ends on the way (stun, shop lost, bridge fallen) `Vehicle` sets the driver down on the nearest natural ground and the car is parked there.
8. **Owner gone:** the car goes too.
9. **On the road** (Ulrik, 2027-01-01: cars drive on the actual road, with a lane for each direction). `RoadLanes` holds the heights for every car and the factory's van: to the right in the lane nearest the viewer, to the left in the far one, parked at the kerb, always drawn in front of people on the pavement. `RoadMap` lays road between all buildings and bridges on the same land, so nobody drives over open ground. The camera stays at street level when it follows a car.
10. **Saving:** ownership is saved already. The place of the car is not.

Seats: the first model has two windows and carries one person. Passengers are left for later.

## How it gets made

- **`PrivateCar`** (Citizens/Travel): one per owner, made on first use by `Citizen_Civilian.Car`. Rules 1 to 4. `ShoppingNeeds.OwnsCar` stays the truth about ownership.
- **`CarTrip`**: rule 5, the state of one errand, held by `Traveller`. While the car is fetched no travel plan is made.
- **`Vehicle`**: `Assign` names a driver without making it `Travel.Vehicle`, which still means a crew that goes everywhere with it. `ParkBesideDoors` lets it stop .2 to .35 beside a door, so cars at one door don't cover each other completely.
- **`LandMap.Ashore`**: the nearest natural ground, which a bridge deck is not.
- **`CarWindow`**: the driver as a `MiniFigure` behind the car, in one `SortingGroup` so it stays in front of a bridge. Built when boarding, removed when leaving, mirrored when the car turns.
- **Art:** four PNGs from `AgentScripts/make-resident-cars.py`, listed in `VehicleSprites` so that a car can be tapped and followed like the crews' cars.

## Costs

At most one GameObject with a sprite per owner. `CanDrive` is a few array lookups. The comparison with other ways runs once per errand. A parked car's `Update` returns at once.

## Checks

Play Mode tests: an owner crosses a bridge without a walkway and somebody without a car doesn't; the car waits outside and the owner drives home with it; a short way is walked; a bridge that falls brings car and driver ashore; an owner who left the car behind can still get home. Then watch it in the running game.

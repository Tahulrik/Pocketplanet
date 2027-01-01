# Subway

People can't walk across the sea. To reach another continent they ride the subway, as soon as there is a station on both sides.

## Playing with it

- Drag a **Subway station** from the Build menu. It costs 3 points, needs land, and its stairwell takes the ground below, so a bunker can't share the spot. It starts as just the [entrance](building-scale.md#station-sizes); its upgrades build the hall, make its stairs faster and the trains longer.
- Stations join on their own. Two make a line, three or more make a loop around the planet. A continent without a station stays cut off.
- To watch the trains, drag down past the bunkers. Dragging up stops at the street. The station's **Info** counts stations, riders and people waiting.
- Every window is one seat, and shows the person sitting there. The sign counts down to departure.

## Rules

- Trains wait six seconds at every stop, then leave. Passengers don't change that, and people who find a full train wait for the next.
- Everyone rides: residents, criminals and emergency crews. A medic brings the patient and an officer brings the suspect, in two seats.
- People walk when that is quicker, and only choose shops, banks, homes and victims they can reach.
- A station only answers calls its crew can get to.
- During a meteor, Blockzilla or a drill, residents stop travelling and come up at the next station. Crews keep riding. A fire elsewhere doesn't stop anyone.
- A burning station stays open. When a station is demolished, its riders carry on to the next one, or come up on the nearest land when none is left.
- With no way to get anywhere, residents stay on their own continent, crews report back at their station and criminals disappear.

## Code

| Part | Where |
| --- | --- |
| Continents and seas | `Planet/Transit/LandMap` |
| Timetable, trains and seats | `Planet/Transit/TransitNetwork`, `TransitTrain`, `TransitTrip` |
| Walk or ride | `Planet/Transit/TravelPlanner` |
| Can someone get there? | `Citizens/Travel/Reach` |
| Moving one person | `Citizens/Travel/Traveller` (every action walks through it) |
| A party underground | `Citizens/Travel/SubwayRide`, `SubwayRider` |
| Stations opening and closing | `Districts/Subway`, `Buildings/Subway/SubwayStation` |
| Underground view | `Districts/SubwayView` |

Speed, stop time, trains, carriages and windows per carriage are in `TransitSettings`. `TransitNetwork.FitSeats(seats)` makes all trains longer or shorter, and the view follows. `Subway` calls it with the carriages its stations add, at most two.

`Reach.Connected` says whether a way exists; `Reach.CanReach` also asks whether that person may ride right now, which residents may not during an alarm. Crews and their stations pick the nearest target on their own land before anything overseas.

Tests: `LandMapTests`, `TransitNetworkTests` and `TravelPlannerTests` in Edit Mode; `BlockedSeaTests`, `ReachTests`, `SubwayTests` and `SubwayViewTests` in Play Mode. `AgentScripts/SubwayCheck.cs` lets a town live for ten minutes and reports anyone in the sea or stuck.

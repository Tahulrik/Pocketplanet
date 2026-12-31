# Harbors and ships

Step 4 of [getting around](2026-12-31-getting-around-notes.md). Status: Ulrik asked for it on 2026-12-31: "Two harbors and a ship between them. Airports come later and reuse the boarding". Being built. Concept: [harbors](../previews/harbor-concept.html).

## Decided by Ulrik

- A route needs two harbors, anywhere on the planet, with a navigable seaway between them.
- The ship sails through the water on the planet's own map, as a miniature that looks different from everything on the surface.
- Fixed timer, with or without passengers. One window is one seat, and you see who sits there.
- One rule for everyone: residents, criminals and crews.

## My calls

- **Harbor:** an ordinary card, 2 points (a subway station is 3). It takes 1.2 units of land and snaps to the waterline like the beach resort. No power needed, and it stays open during a fire, like a station. The city never builds one.
- **Pairs join by themselves.** A new harbor pairs with a free harbor it can sail to: one on another continent first, then the shortest seaway. One ship per pair. A third harbor waits for a fourth. When one is demolished, the other looks for a new partner.
- **Slow and small:** 1.6 units a second (a train does 6), 8 seconds at each quay, four windows.
- **Trips with several legs.** Someone may take a ship, walk, and take a train. Otherwise a ship between A and B and a subway between B and C would not join A and C.
- **What you see:** people waiting on the quay, the full-size ship moored with a face in every taken window, and the miniature on the map in between. The big ship sails off and fades as the miniature appears. Ships hide while you look underground.
- **Alarms:** as in the subway. Residents get off at the next harbor. Crews ride on.
- **Demolished harbor:** the ship sails its course to an end and brings everyone to the harbor that is left. With both gone, people wash up on the nearest shore.
- **Blocked seas:** a harbor without a partner it can sail to says so in its Info. The planet generator stays as it is.

Left out: upgrades, choosing routes by hand, storms and Blockzilla against ships, prices for tickets, a line on the map.

## How it gets made

- **`SeaChart`** (pure): finds the cheapest path through water blocks of the `BlockMap`, deep water preferred, and smooths it into a `Course` with a length and a position along it.
- **`PairRoute`**: one pair, for ships and later planes. It runs an ordinary `TransitNetwork` with one ship, on a circle twice as long as the seaway with the harbors at 0 and halfway. Both halves map to the same seaway, so timer, seats, queue, leaving early and demolition work as they do for trains.
- **`TransitStop.Street`**: where on the planet a stop's street is. For trains that is `Arc`. For ships `Arc` is the place along the route.
- **`TransitRide`** (now `SubwayRide`) carries a party on any network. It asks an `ITransitCarrier` where a trip is in the world. `Subway` and `PairRoute` are carriers and share `RideList`. The airport becomes a third.
- **`TravelPlanner`** plans over several networks with a shortest-path search over all stops, and returns the first leg. People plan again when they get off.
- **`Transit`** replaces `Reach.Subway` as the one that knows about every carrier: who may ride, which continents are joined (kept until a stop changes), plan and board.
- **`Terminal`** (a harbor or airport), **`BoardingArea`** (pier, queue, moored ship), **`RouteMiniature`** (on the map).

## Changed after the design review

- The ship finishes its last voyage before the remaining harbor gets a new partner. One ship never has two routes.
- Residents choose a shop overseas one fifth as often as one on their own land, and people already in line count as extra waiting time. Otherwise one ship could never keep up with a big town.
- For targets on other continents, emergency crews compare travel time, so a station with a direct train answers before one that needs a ship.
- Harbors have their own placement rule (`Beach`) and their own refusal, "Needs a coast".
- The quay and ship undo the smaller scale of back layers, so they always reach the water.

## Checks

- Edit Mode: seaway only through water, none when blocked, same path both ways; pairing; planner with ship then train; the two halves of the circle map alike.
- Play Mode: an errand by ship; an errand by ship and train; harbor demolished during the voyage; alarm at sea; nobody ends up standing in the sea.
- Watch it: people waiting, faces in windows, the miniature on the map.

## What comes after

On 2026-12-31 Ulrik said to go on with the other buildings without confirming each: "Continue off with the other tasks when this is done, no need for me to confirm, i will test later". Order: airport (reuses the boarding), grass hotel, factory. Choices made along the way are recorded as "my calls" in each design, for Ulrik to judge by playing.

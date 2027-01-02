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

## Changed after Ulrik played (2026-12-31)

Ulrik: "The ships should take the shortest path when sailing "in front of the planet" to reach the circumference as quickly as possible. When it reaches there, let it turn into its normal sprite and sail towards the harbor destination." And: "the ship should also scale up at its final "descent" to the circumferences of the planet, so it looks like it gets closer".

- Deep water is no longer preferred. `SeaChart` looks for the shortest crossing between the two seas, and counts a unit along the rim as 0.3 (my call), so ships use the rim where they can. `SeaLine` pulls the crossing tight around the coasts.
- `Mooring` is where a ship lies and how far it can sail along the rim. A `Course` starts and ends with such an approach.
- `ShipApproach` and `PlaneApproach` place the full-size ship or plane. A ship grows from half its size over its first 1.2 units on the rim; the miniature doubles over its last 1.5 units on the map (my numbers).
- Ships leave the same way (my call): along the rim first, then smaller as they turn onto the map.

Later that day, after seeing the voyage with a top-down miniature: "I honestly think i would keep the sideview sprite, and just minimize it, still with the passengers onboard and everything".

- `ShipMiniature` shows the same `Vessel` as the harbor, with its riders, at 0.4 of its size, growing to 0.55 where the ship on the rim takes over (my numbers). It stands upright, away from the planet's middle, and turns around only when it clearly sails the other way.
- The top-down ship picture is gone.
- Ulrik again: "Ferries need to be slow though". They stay at 1.6 units a second.

## Waiting rooms (2026-12-31)

People wait in a hall in the Inside view, by the rules in [waiting rooms](2026-12-31-waiting-rooms-design.md). The line of people outside is gone. A terminal without a partner shows an empty hall.

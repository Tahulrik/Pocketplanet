# Harbors and airports

Two harbors get a ship between them, two airports a plane. Everyone uses them the way they use the [subway](subway.md): residents on errands, criminals, and crews with their patients and suspects. Both start [small](building-scale.md#station-sizes). Each level above the first adds two seats to the ship or plane, and both ends of a route count.

[Harbor](superpowers/previews/harbor.png) · [Ship at sea](superpowers/previews/harbor-ship-at-sea.png) · [Take-off](superpowers/previews/airport-take-off.png) · [Crash](superpowers/previews/airport-crash.png)

| | Subway station | Harbor | Airport |
| --- | --- | --- | --- |
| Price | 3 pt | 2 pt | 4 pt |
| Place | any land | 1.2 units at a coast | 2.2 units of any land |
| Speed (units a second) | 6 | 1.6 | 9 |
| Stop | 6 s | 8 s | 10 s |
| Seats | 6 a train | 4 | 5 |

- **Pairs.** Terminals of a kind pair up by themselves: one on another continent first, then the shortest course, and never shorter than 3 units. One ship or plane per pair. A third one waits for a fourth. The building's Info says so.
- **Seaway.** Ships sail through the water on the planet's map and prefer deep water. Without a way through, a harbor stays without a ship.
- **Timer.** They leave on time, full or empty. Whoever doesn't fit waits for the next one.
- **Several rides.** People can take a ship, walk and then take a train. They plan the next part when they get off.
- **Alarms.** Residents get off at the next terminal and stay off. Crews ride on.
- **Demolished.** The ship or plane finishes its trip at the terminal that is left, and only then does that one get a new partner. With both gone, people come ashore at the nearest land.
- **Shops overseas** are chosen one fifth as often as shops on the same land.
- No power needed, open during a fire, never built by the city.

**Crashes.** In the air, a meteor, Blockzilla, lightning or a flock of birds can hit a plane: see [air accidents](air-accidents.md). Trains and ships are safe.

## Code

`Transit` knows every way to travel. `Subway` and each `PairRoute` are an `ITransitCarrier` with their own `TransitNetwork`. `Shipping` and `Flights` are `PairService`s that chart a `Course`. `Terminal` is the building, `BoardingArea` shows the queue and the full-size ship or plane, `RouteMiniature` the small one on its way. Speeds and the seats at level 1 are the `Settings` in `Shipping` and `Flights`, what a level adds is in `LevelRules`. `PairRoute` fits the seats while it is under way. Seats that go stay until whoever sits in them gets off. Passengers without a window of their own travel below deck.

Designs: [harbors](superpowers/specs/2026-12-31-harbors-design.md), [airports](superpowers/specs/2026-12-31-airports-design.md).

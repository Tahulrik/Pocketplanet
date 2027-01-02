# Harbors and airports

Two harbors get a ship between them, two airports a plane. Everyone uses them the way they use the [subway](subway.md): residents on errands, criminals, and crews with their patients and suspects. Both start [small](building-scale.md#station-sizes). Each level above the first adds two seats to the ship or plane, and both ends of a route count.

[Harbor](superpowers/previews/harbor.png) · [Voyage](superpowers/previews/harbor-voyage.png) · [Route](superpowers/previews/harbor-route.png) · [Flight](superpowers/previews/airport-flight.png) · [Waiting rooms](superpowers/previews/terminal-halls.png) · [Crash](superpowers/previews/airport-crash.png)

| | Subway station | Harbor | Airport |
| --- | --- | --- | --- |
| Price | 3 pt | 2 pt | 4 pt |
| Place | any land | 1.2 units at a coast | 2.2 units of any land |
| Speed (units a second) | 6 | 1.6 | 6.25 |
| Stop | 6 s | 8 s | 10 s |
| Seats | 6 a train | 4 | 5 |
| Places to wait | 12 | 8 | 10 |

- **Pairs.** Terminals of a kind pair up by themselves: one on another continent first, then the shortest course, and never too close together (3 units for planes, 1.5 for ships). One ship or plane per pair. A third one waits for a fourth. The building's Info says so.
- **Seaway.** The normal ship sails along the rim beside its harbor. To reach another sea it crosses the front of the planet by the shortest way over water, and gets back to the rim as soon as it can. There it sails on to the harbor. It is the same ship all the way, seen from the side with its passengers in the windows. Harbors that face each other over one sea never leave the rim. Without a way through, a harbor stays without a ship.
- **Closer and further.** Crossing the front, the ship is shrunk to 0.4 of its size. It grows as it nears the rim and goes on growing along it until it has its own size. Leaving works the other way round.
- **Airway.** Planes follow the shorter arc around the planet. The same plane and its passengers shrink together to 72% of their ground size at cruise. The wheels retract during the climb and come down again on approach. Short hops stay closer to full size.
- **Fleet.** The Cityliner and Jumbo each come in ten colours. Each pair of airports keeps the same model and paint. Both models have five passenger windows. The pictures are in `Graphics/NonChangeable/Aircraft` (elsewhere the import script changes their scale). Each entry under `fleet` in the airport prefab specifies the hulls, cabin, wheels and seat positions for one model.
- **Ferries are slow**, planes are fast. Ulrik asked for ferries to stay slow.
- **Timer.** They leave on time, full or empty. Whoever doesn't fit waits for the next one.
- **Waiting room.** People wait inside, on the seats in the **Inside** view, not on the pier or apron. It holds two full loads. When it is full, everyone has to find another way or wait, crews too: see [subway](subway.md). Info shows how many wait.
- **Several rides.** People can take a ship, walk and then take a train. They plan the next part when they get off.
- **Alarms.** Residents get off at the next terminal and stay off. Crews ride on.
- **Demolished.** The ship or plane finishes its trip at the terminal that is left, and only then does that one get a new partner. With both gone, people come ashore at the nearest land.
- **Shops overseas** are chosen one fifth as often as shops on the same land.
- No power needed, open during a fire, never built by the city.

**Crashes.** In the air, a meteor, Blockzilla, lightning or a flock of birds can hit a plane: see [air accidents](air-accidents.md). Trains and ships are safe.

## Code

`Transit` knows every way to travel. `Subway` and each `PairRoute` are an `ITransitCarrier` with their own `TransitNetwork`. `Shipping` and `Flights` are `PairService`s that chart a `Course`. `Terminal` is the building, `BoardingArea` shows the pier and the ship or plane beside it, `RouteMiniature` the small one on its way. Both draw the same `Vessel`. Speeds and the seats at level 1 are the `Settings` in `Shipping` and `Flights`, what a level adds is in `LevelRules`. `PairRoute` fits the seats while it is under way. Seats that go stay until whoever sits in them gets off. Passengers without a window of their own travel below deck.

Designs: [harbors](superpowers/specs/2026-12-31-harbors-design.md), [airports](superpowers/specs/2026-12-31-airports-design.md).

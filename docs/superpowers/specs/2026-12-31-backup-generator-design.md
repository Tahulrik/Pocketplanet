# Backup generator

**Status:** chosen by Ulrik on 2026-12-31 ("Bank vault, then backup generator"). Built, uncommitted. The rules are defaults Ulrik has not judged. How it works now: [backup generator](../../backup-generator.md).

Today one missing power plant stops every building on the planet at once. A generator keeps one neighbourhood going until the player can afford a new plant (5 points). A damaged or burning plant keeps working, so only losing it causes an outage.

## Rules

- An underground card for 2 points, placed like a bunker and a vault (`BuriedBuilding`), with the same health, damage, repair (1 point) and rebuilding (2 points).
- It starts by itself when the city has no working power plant, and supplies every building within 6 units along the street, on any layer. The planet is 48 units around, so one generator covers a quarter of it. A second plant covers everything without a time limit, but costs 5 and stands on the surface where meteors fall.
- It holds fuel for 90 seconds. Fuel is used only while no power plant works and water does, since power alone runs nothing, and comes back while a plant works, twice as slowly. A new or rebuilt one is full. Without fuel its neighbourhood goes dark until a plant works again.
- It makes power, not water. A lost water plant still stops everything.
- People whose own home is dark still go to work in a building that has power. Today `GetNewTask` stops them.
- Several in reach all run at once and don't add up.
- The HUD says "Backup power" instead of "No power" while at least one runs. The "Service outage" line stays, because the rest of the city is dark.
- Its room shows a diesel engine with a fuel gauge that follows the fuel. The exhaust is lit while it runs. Info shows the fuel in seconds and how many buildings it reaches.

## Structure

- `Generator : BuriedBuilding` with `Fuel`, `CanSupply => Standing && Fuel > 0` and `Tick(seconds, needed)`. Supply is worked out live and never latched, so nobody walks out in the frame the plant is lost. `Tick` only changes fuel, and `LoseFurnishings` refuels.
- `GeneratorYard` and `VaultYard` share `BuriedYard<T>`, and their pictures share `BuriedPictures`. `PlanetDistricts` ticks it, and `Impact` shakes it. `Dig`, `UndergroundView.Pick`, `BuriedPart.Of`, `UndergroundMap`, `CardInfo`, `SelectionNameplate` and `ContextActionCatalog` each need a line for the new kind.
- `PlanetUtilities.Supplies(Building)` replaces `Supplied` in `Building.IsOperational`: water, and either a plant or a running generator in reach. `PlanetUtilities` gets the generators through a small `IBackupPower { bool Supplies(float arc); bool Any; }`, so it doesn't know the districts. The search happens only during an outage. A building's arc is worked out only during an outage, so it isn't kept.
- `GeneratorPicture`, `GeneratorActionProvider`, card "Backup generator" in Utilities, name plate.

## Tests to write

A building in reach still works in the same frame the plant is lost; fuel stays while water is out too; a worker with a dark home reaches a lit workplace; the card builds a `Generator`. Without a plant a building in reach works and one out of reach does not; fuel runs out and the building stops; fuel returns while a plant works; no water means nothing works; a collapsed generator supplies nothing; the card charges once; a generator refuses a vault's ground.

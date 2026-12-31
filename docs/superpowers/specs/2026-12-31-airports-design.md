# Airports and planes

Step 7 of [getting around](2026-12-31-getting-around-notes.md). Status: Ulrik said to go on without confirming on 2026-12-31. Being built on the [harbor](2026-12-31-harbors-design.md) code.

## Decided by Ulrik

- Airports reuse the boarding of harbors: pairs, a fixed timer, one window per person, the same rules for everyone.
- Planes are fast and risky. Trains are safe, ships are slow.
- A meteor or Blockzilla can hit a plane. It explodes, and everyone aboard is flung out and lands on the ground, fainted.

## My calls

- **Card:** 4 points, 2.2 units of ordinary land, any layer. No coast needed, so it reaches continents that ships can't. No power needed, like the other stations.
- **Pairs:** as with harbors, one on another continent first, then the shortest flight. At least 3 units of flight.
- **Fast:** 9 units a second (a train does 6), 10 seconds at each airport, five windows.
- **What you see:** people wait on the apron, the plane stands in front of the terminal with a face in every taken window, takes off to the right, and a miniature flies over the surface to the other airport.
- **New plane** 20 seconds after a crash. Planes keep flying during an alarm, because crews need them. The travel notes proposed keeping them on the ground.
- Five windows. The travel notes proposed four.

## How it gets made

`Airport` is a `Terminal`, `Flights` is a `PairService` that charts a curve over the rim, and `BoardingArea` gets the plane's pictures. Nothing in the boarding changes.

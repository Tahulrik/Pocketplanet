# Getting around, fainting and leaving: decisions so far

Not an approved design. These are Ulrik's decisions from the subway discussion, the order of work, and what is still open. Playable concepts: [subway](../previews/subway-concept.html) and [harbors](../previews/harbor-concept.html).

## Decided by Ulrik

**Crossing the sea**
- Nobody walks across the sea. The sea itself stays open: ships sail on it.
- Bridges are for vehicles. An upgrade adds a walkway for people on foot (changed by Ulrik later on 2026-12-31, see [bridges](2026-12-31-bridges-design.md)).
- People can cross by subway, ship or airplane.
- Ships sail between two harbors. A route needs both.
- The two harbors can be anywhere on the planet, not only on either side of the same sea. The only requirement is a navigable seaway between them.
- Ships sail through the water visible on the planet's map texture, as a miniature that looks different from everything on the surface.
- Subway stations join their neighbours by themselves.
- Emergency crews follow the same rule as everyone. They ride the subway, and an unconnected continent needs its own crews.
- Once stations have a limited range, a connected subway still carries their crews beyond it: a fire station on one continent also answers fires on a continent it can reach by train. A local station stays better because it is faster. Decided by Ulrik on 2026-12-31; range itself is not built yet.
- Airplanes are quicker, but meteors and Blockzilla can hit them.

**Timetable**
- Trains, ships and planes leave on a fixed timer, with or without passengers. A full one still waits for the timer.
- Every transport building has a waiting room with limited space: two full loads (subway 12, airport 10, harbor 8). When it is full, people take another way or don't travel. Crews get no exception. The hall is seen in the Inside view only. Decided by Ulrik on 2026-12-31.  See [waiting rooms](2026-12-31-waiting-rooms-design.md).

**Seats and windows**
- One window is one slot for one citizen. The number of windows is the capacity.
- A subway carriage has three windows, so three slots. Expect carriages to be upgradable later, so nothing may assume three.
- Cars and airplanes follow the same rule. The number depends on the model.
- You can see who sits in each window.

**No deaths**
- Nobody dies in this game. People faint.
- A fainted person needs a medic to bring them to a hospital.
- A fainted person keeps their place in their home, so no new resident moves in.
- A plane hit by a meteor explodes. The people on board are flung out and land on the ground, fainted.
- People inside a building when it is demolished are flung out and faint too.

**Leaving**
- Changed by Ulrik on 2026-12-31: nobody leaves the planet. People who lose their home move to a free one, or stay homeless until there is one. See [rehousing](2026-12-31-rehousing-design.md).

## What the game does today (checked 2026-12-31)

- All walking goes straight around the planet, across water.
- Bridges: built, see [bridges](2026-12-31-bridges-design.md). Residents who own a car drive, see [residents' cars](2026-12-31-resident-cars-design.md).
- Cars: citizens can own one. Nobody drives.
- Harbors: a coastal placement rule (`CoastalRule`, needs land and water) exists and is tested. Nothing uses it. There are no ships.
- Seaways, measured with the game's map generator at default settings on 2,000 planets: all three seas joined on 37%, two of three on 40%, none on 23%. A sea that isn't joined still links the two coasts beside it. On the planet saved in the settings (seed 0) all three are joined, so any two harbors connect.
- Airplanes and airport: not in the project. The ski resort session lists an airport as a later building, with nothing decided. The air layer already has a flight band (2 to 5 units up) and no-fly zones meant for planes.
- Car art: two sports cars, a truck and two trailers. All windows are painted solid black, so the art needs see-through windows before anyone can be shown. One sports car has one side window, the other has two, the truck has two.
- Citizens can already be drawn from their real clothes and hair (`CitizenPortrait`, used in bunkers and homes).
- Fainting (changed later on 2026-12-31): nobody dies. At 0 health a person faints. With no medic they wake after 2 minutes (`CitizenStats`). The wake-up follows the step 5 proposal and is not yet confirmed by Ulrik.
- Medics treat the injured on the spot and carry fainted residents to the hospital, where they recover for 15 seconds and walk out healthy (`HealPerson`, `HospitalWard`). Fainted robbers, mobsters and crew are treated where they lie.
- Losing a home sends its residents to `Rehousing`, also those inside a shelter. `SeekShelter.LoseHome` is gone.
- Demolition already flings people out and stuns them for 5 to 10 seconds.

## Steps

Each is settled, built and seen working before the next.

1. **Block the sea.** [Design](2026-12-31-blocked-sea-design.md). Citizens only pick destinations they can reach. Done when nobody walks on water and nobody gets stuck.
2. **The first train.** [Design](2026-12-31-first-train-design.md), built together with step 1. Stations on every continent, simple tunnels, citizens and crews using it. Carriages with three windows that show the riders.
3. **Growing the subway.** Prices, upgrades, more carriages, a warning when building where people can't get food.
4. **Harbors and ships.** Two harbors make a route. People wait, board and ride as with the subway.
5. **Fainting.** Replaces death. Medics carry people to hospital. Demolition flings people out fainted.
6. **Moving.** Built, see [rehousing](2026-12-31-rehousing-design.md). Riding the subway home still has to be connected.
7. **Airports and airplanes.** Planned below. Needs step 5 for crashes.
8. **Bridges and cars.**
9. **Subway in emergencies.** Alarms, damage and closures. Riders in a hit train or station faint.

Steps 5 and 6 don't depend on the subway and could go first.

## Airports (plan for step 7)

From Ulrik's rules:
- Planes cross any sea, are quicker than trains and ships, leave on the fixed timer and seat one person per window.
- A meteor or Blockzilla can hit one. It explodes, and everyone on board is flung out and lands fainted.

Proposals, to settle when we get there:
- Two airports make a route, anywhere on the planet, like harbors. There is no seaway to check, so any two always work.
- An airport is a wide building with a runway on land. It is the most expensive of the three.
- A plane takes the shorter way round, in the flight band above the rooftops.
- The first model is small, with four windows.
- During a meteor or Blockzilla alarm, planes on the ground stay there. This is the one exception to the timer. Planes in the air keep flying and are at risk.
- People flung out over the sea wash up on the nearest shore.
- It reuses the train's route, timetable and windows. New are the flight path, the art and the crash.

The three differ on purpose: trains are safe and have the most seats, ships need a seaway and are slow, planes are fast and risky.

## Open

- Step 4: planets whose seas don't join. Proposal: leave the generator alone while the game uses one fixed planet, and guarantee joined seas if planets become random.
- Step 4: the miniature is too small to show faces. Proposal: full-size ship with visible passengers at the harbor, and tapping the miniature shows who is on board.
- Step 4: the underground view lies over the same map. Proposal: ships hide while looking underground.
- Step 4: do ships count as one window per person too? Proposal: yes.
- Step 5: what happens to a fainted person no medic can reach. Without deaths they would lie there and hold their home slot forever. Proposal: they wake up by themselves after a couple of minutes.
- Step 5: does this cover robbers, mafia and emergency crews too?
- Step 6, answered by Ulrik: yes. They disappear once they are off screen and appear at the new home.
- Step 7: the airport proposals above, including where people land when a plane explodes over the sea.

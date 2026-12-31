# No walking on water

Step 1 of [getting around](2026-12-31-getting-around-notes.md). Status: approved by Ulrik on 2026-12-31. Built together with step 2, the first train, so no continent is cut off in between. Not built yet.

## Intent

Make the sea matter, so that a subway, a ship or an airplane is what connects the continents. Today everyone walks straight across the water.

## Decided by Ulrik

- Nobody walks across the sea. Bridges are for cars. The sea stays open to ships, which come in a later step.
- One rule for everyone: citizens, criminals and emergency crews.
- An unconnected continent needs its own crews. Crews will ride the subway once it exists (step 2).

## Behaviour

- People turn around at the shore. They never step into the sea.
- People only choose places and people they can reach: shops, the bank, neighbours, the ski resort, someone to talk to, someone to rob.
- With no reachable food shop a citizen stays hungry, with the usual unhappiness.
- A fire, crime or injury is answered by the nearest working station that can reach it. If none can, nobody comes. It works like a city without that station.
- A crew picks its next job only among the ones it can reach.
- With no reachable bank, a citizen who runs out of money can't shop. They still talk, stroll and go home.
- Someone in a bunker whose home is destroyed only gets a new home they can reach.
- If a trip becomes impossible halfway, nobody freezes. Citizens pick something else. Crews go home, or straight back on their station's roster if home is cut off too. Robbers and mobsters disappear, as they do today without a target.
- Evacuation uses only bunkers a person can reach. A manual drill leaves people on other continents alone.
- A budget robbery starts from a home that can reach the shop.
- Blockzilla, Blockman, meteors and missiles still cross the sea.

## My calls

- **Homes built by the game** (the budget bonus) go on a continent that already has a food shop and a bank, if there is room. Otherwise they go anywhere, as now. Without this, the bonus could place families where they can never eat or earn.
- **Puddles** narrower than 1 unit don't block. They come from rough coastlines, not from the seas between continents, which are about 4 to 8 units on the default planet.
- **Player-built homes** can still go on an empty continent. The city shows the result through hunger. A warning when building belongs in step 3.

## Approaches

1. **One "can they get there" question, asked when a target is picked and enforced when moving** (chosen). A small land map answers it. The subway, harbors and airports later add connections to the same answer. A connection joins any two stops on the planet, not only neighbouring continents, so target picking needs no second change.
2. Only stop movement at the shore. Tiny, but people would keep choosing shops overseas and stand at the beach.
3. A general path-finding graph. Handles anything, but three continents on a ring don't need it.

## How it gets made

- `LandMap` (Planet assembly, plain class, built once from `SurfaceProfile`): `SameLand(from, to)` and `Heading(from, to)`, the direction that stays on land. It merges puddles.
- `Reach` (game assembly): `CanReach(person or building, target)`, using `LandMap`. The only place other code asks. Step 2 extends it.
- Movement: `CitizenAction.MoveToTarget`, `IdleMovement.Move` and `SeekShelter` take their direction from the land map and refuse a step into the sea. If the target can't be reached, the action ends through a fallback per role (see Behaviour). A plain `StopAction` is not enough: crews would never rejoin their station's inactive list, and criminals only get a task in `Start`.
- Picking: `ShoppingNeeds.Destination`, the bank look-up in `Citizen_Civilian.GetNewTask` (falls through to talking or strolling when there is none), `Citizen_Civilian.Destination`, `SkiResort.Pick`, `WorldObjects.GetPersonTarget` and `GetBuildingTarget`, `ExtortStoreAction` (also guard its constructor against no target). Look-ups that return one arbitrary building list the candidates first, then filter.
- Crews: `Building_PublicService.FindClosestDepartment`, the three `ResumeService` methods, `FireFightAction.GetNewTarget`, `HealPerson.FindPatient`, `CatchCriminal.GetNewTarget`. `DispatchFireFighter` returns on an empty target before it takes a crew member, or the station loses its only firefighter.
- Remove the firefighter's `GetNewHome`: it runs when any building is destroyed and can move them to another station. The other `GetNewHome` methods never run, so they stay untouched.
- Shelter: `Evacuation.Tick` skips people who can't reach the entrance, instead of ending the drill for everyone. `ShelterNetwork.CanLink` refuses a passage under the sea. `SeekShelter.LoseHome` checks reach.
- Other: `BudgetEffects.StartRobbery`, `ConstructionHandler.TryBuildAtRandom` (the placement search needs a limit to one continent, since a start position alone can spill across the sea).
- Cost: a continent number per surface sample, looked up by index. No allocation per check.

## Checks

- Edit Mode: same and different continent, across arc zero, a continent longer than half the planet, puddles, all-land and all-water planets.
- Play Mode: ten minutes at high speed on several seeds with nobody in the sea and nobody walking on the spot; fire on another continent with and without its own station; a station that starts up while the only fire is overseas, then a local fire; a drill where the first citizen is overseas; a sheltered resident whose only free home is overseas; a continent without a bank; a budget robbery.

## Left out

The subway, harbors and ships, airplanes, bridges, cars, fainting, moving home, build warnings.

## Risk

Several sessions have uncommitted work in the same files (`CitizenAction`, `Citizen_Civilian`, `SkiResort`). Building this should wait until those are finished or committed.

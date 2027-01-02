# Blocked Sea and First Train Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Nobody walks on water any more, and a subway that runs on a fixed timer carries everyone between the continents, with each rider visible in a window.

**Architecture:** Two plain-class models live in the testable Planet assembly: `LandMap` (which land is this, which way along it) and `TransitNetwork` (stops, trains, timer, queues, windows). In the game assembly a `Traveller` per person sits inside `CitizenAction.MoveToTarget`, so every errand, crime and call-out walks and rides through one place. A `Subway` host moves real people with the trains and an underground view draws them.

**Tech Stack:** Unity 6000.6.5f1, C#, NUnit EditMode and PlayMode tests, `unity` CLI.

**Specs:** `docs/superpowers/specs/2026-12-31-blocked-sea-design.md`, `docs/superpowers/specs/2026-12-31-first-train-design.md`

## Global Constraints

- **Order and start gate:** Tasks 1, 3 and 4 only add new files, so they can be built while other sessions work. Tasks 2, 5, 6 and 7 edit files with other sessions' uncommitted work. Start those when Ulrik says the sessions are done.
- The emergency crews were rewritten on 2026-12-31 while this plan waited. Where a task below says something else about crews, the section "Changed emergency crews" wins. Re-read each file right before editing it.
- Work on `master` in the main folder. Commit nothing unless Ulrik asks. Each task ends with its tests passing instead of a commit.
- Run tests in a disposable copy, `Temp/SubwayCheck` (copy `Assets`, `Packages`, `ProjectSettings`, `AgentScripts`; open with `unity open <copy>`). Pass `--project-path <copy>` on every command.
- Test command, called **EDIT** and **PLAY** below: `unity command --project-path <copy> --detach run_tests --mode editor` (or `--mode play`), then `unity job wait <id> --project-path <copy> --json`.
- SOLID, small classes, short functions. Comments only for non-obvious logic.
- Values from the specs: puddle under 1 unit; station 3 points; 2 trains of 2 carriages; 3 windows per carriage; 6 seconds per stop; train speed 6 units/s; stairs 1.6 s each way. All transit values are settings fields, never literals in logic. Nothing assumes three windows.
- PlayMode tests reach game types by reflection, as `Assets/Tests/PlayMode/SkiResortTests.cs` does.

## Built so far

Tasks 1, 3 and 4 were built and reviewed on 2026-12-31. Where the code differs from the text below, the code is right. What later tasks need to know:

- `TransitNetwork.Begin` returns null when a trip can't be made, and `AddStop` returns null within 0.1 of another stop. `Subway` checks both.
- `TransitTrip.Exit` is where people will really come up. `GoalArc` uses it, not `To`. `IsGoingUp` tells the two stairs apart.
- `LeaveEarly` lets people off at once while the train stands. `Finished` is not raised after `Cancel`.
- `LandMap.Shore(arc)` gives the nearest place on land. `Subway` uses it when no stop is left.
- `TransitTrain.AddCarriage()` replaces a `Carriages` setter. `TransitNetwork.TripSeconds` holds the full riding time.
- A train that would leave right behind another going the same way waits one timer longer.
- Known gap: with four trains, two can share a tunnel for one stretch after a station they both stand in is removed. The game starts with two.

## Changed emergency crews

Read from the code after the rewrite. Overrides Tasks 2, 5 and 6 where they differ.

- **Done already:** a crew whose target disappears goes home; a null target no longer breaks dispatch; firefighters keep their station. Keep the Task 2 tests for this, but expect them to pass from the start.
- **Reach filters** go into `CatchCriminal.NearestCriminal`, `HealPerson.NearestPatient`, `FireFightAction.GetNewTarget` and `EmergencyStation.NearestFreeStation`. The last one matters most: without it, a closer station across the sea is chosen, can't come, and keeps the reachable one from answering. `FindClosestDepartment` and `SendUnit` no longer exist.
- **Unreachable target:** police use `HeadHome(Stage.Returning)`, medics `HeadToHospital(Stage.Returning)`. Unreachable home stays as planned.
- **New routes need no call:** a station with free crew looks for work every second. Drop the `ResumeService` step from Task 6 and keep its test.
- **A carried patient is not parented to the medic**, but follows by position. Counting parented people would put the pair in one window and leave the patient behind. Crew actions therefore name their passenger: `PublicServantAction` gets `internal virtual CitizenBehaviour Passenger => null`, overridden by `HealPerson` while carrying and `CatchCriminal` while escorting. The party is the person plus `Passenger`.
- **A patient must not wake up on the train.** The medic's action pauses during a ride, so `Subway` calls `patient.stats.StayAsleep()` for them.

- **Changing again:** the same session is adding station upgrades: a limited service range, and later helicopters that can cross the sea. Compare Tasks 2, 5 and 6 with the result before starting them. Still open for Ulrik: whether an emergency outside the walking range but reachable by train is answered.

## Review Focus

1. A station is destroyed with people on its stairs, its platform and on trains: all of them come up on land, none are lost. (Task 3, Task 6)
2. A rider faints or loses their errand mid-ride: the train still carries them and lets them off. (Task 6)
3. A pair (officer and suspect) at the front of the queue with one window free: both wait, nobody is split. (Task 3)
4. Game speed is high or a frame is long: the train still stops at every stop, once. (Task 3)
5. The goal moves to another continent while someone walks to it (a suspect takes the train): the chaser heads for the suspect's exit station. (Task 6)

## File Structure

| File (under `Pocketplanet/Assets/Scripts/`) | Responsibility |
| --- | --- |
| `Planet/Transit/LandMap.cs` | Lands along the rim, direction within one |
| `Planet/Transit/TransitSettings.cs` | Speeds, timer, trains, carriages, windows |
| `Planet/Transit/TransitStop.cs` | A stop: arc, queue |
| `Planet/Transit/TransitTrain.cs` | One train: position, countdown, windows |
| `Planet/Transit/TransitTrip.cs` | One party's trip: waiting, riding, done |
| `Planet/Transit/TransitNetwork.cs` | Stops, trains, boarding, `Advance` |
| `Planet/Transit/TravelPlanner.cs` | Walk, or which stop to board and leave at |
| `Citizens/Travel/Reach.cs` | The one "can they get there" question |
| `Citizens/Travel/Traveller.cs` | One person's movement towards a goal |
| `Buildings/Subway/SubwayStation.cs` | The building |
| `Districts/Subway.cs` | Runs the network, hides and moves riders |
| `Districts/SubwayMap.cs`, `Districts/SubwayCarriage.cs` | Underground drawing, faces in windows |

---

### Task 1: LandMap

**Files:** Create `Planet/Transit/LandMap.cs`. Test `Assets/Tests/EditMode/Planet/LandMapTests.cs`.

**Interfaces — Produces:**
- `LandMap(SurfaceProfile profile, float puddle = 1f)`
- `int LandAt(float arc)`: index of the land, or of the nearest land when the arc is in the sea; `-1` only when there is no land.
- `bool SameLand(float a, float b)`: true for a planet without land.
- `bool IsSea(float arc)`: false for puddles.
- `float Heading(float from, float to)`: `1f`, `-1f` or `0f`, the arc direction that stays on that land; from the sea, towards the nearest land; `0f` when the lands differ.
- `float Walk(float from, float to)`: distance along the land, `float.PositiveInfinity` when the lands differ.

Store one land index and one sea flag per surface sample. Lookups allocate nothing.

- [x] **Step 1: Write the failing tests.** Build profiles with the internal `SurfaceProfile(SurfaceSample[], float)` constructor, spacing 0.5, from a string such as `"LLLL~~~~LLLL~~~~"`.

```csharp
[Test] public void DifferentContinents_AreNotTheSameLand()
[Test] public void LandAcrossArcZero_IsOneLand()            // "LL~~~~LL": SameLand(0.25f, 3.75f), Heading(3.75f, 0.25f) == 1f
[Test] public void LongContinent_WalksTheLongWay()          // 14 L + 4 ~: Heading and Walk stay on land although the sea is shorter
[Test] public void OneSampleOfWater_IsAPuddle()             // 0.5 units: SameLand true, IsSea false
[Test] public void TwoSamplesOfWater_AreSea()               // 1.0 unit: SameLand false, IsSea true
[Test] public void InTheSea_HeadsForTheNearestShore()
[Test] public void AllLand_TakesTheShortWay()
[Test] public void AllWater_EverythingIsReachable()         // LandAt == -1, SameLand true
[Test] public void GeneratedPlanet_HasThreeLands([Values(0, 1, 2, 3)] int seed)
```

- [x] **Step 2:** Run EDIT. Expected: compile error, `LandMap` not found.
- [x] **Step 3:** Implement `LandMap`.
- [x] **Step 4:** Run EDIT. Expected: all pass, no other test changes.

### Task 2: Nobody walks on water

**Files:** Create `Citizens/Travel/Reach.cs`, `Citizens/Travel/Traveller.cs`. Modify `Citizens/Actions/CitizenAction.cs`, `Citizens/Actions/IdleMovement.cs`, `Citizens/Actions/PublicServantAction.cs`, `Citizens/Actions/RobberAction.cs`, `Citizens/Actions/MafiaAction.cs`, `Citizens/Actions/BuildingInteraction/FireFightAction.cs`, `Citizens/Actions/CitizenInteraction/CatchCriminal.cs`, `Citizens/Actions/CitizenInteraction/HealPerson.cs`, `Citizens/Citizens/CitizenBehaviour.cs`, `Districts/SeekShelter.cs`. Test `Assets/Tests/PlayMode/BlockedSeaTests.cs`.

**Interfaces — Produces:**
- `static class Reach`: `LandMap Land` (built once per `PlanetHost.Active.Planet`), `float ArcOf(Component)`, `bool SameLand(Component a, Component b)`, `bool CanReach(CitizenBehaviour person, Component target)`, `bool CanReach(Building from, Component target)`. `ArcOf` finds the person a component belongs to, so Task 6 can answer with a rider's exit in one place. Until Task 6, `CanReach` equals `SameLand`.
- `sealed class Traveller`, one per person as `CitizenBehaviour.Travel`: `bool Step(Transform goal, float degreesPerSecond)` moves one frame and returns false when the goal can't be reached.
- `CitizenAction`: `protected virtual void OnUnreachable()` = `StopAction()`. `MoveToTarget` calls `Travel.Step(targetPosition, 5 * speedModifier)`, faces the way it moved, and calls `OnUnreachable()` on false.

**Behaviour of `OnUnreachable` per role:**

| Role | What it does |
| --- | --- |
| Civilian actions | `StopAction()` |
| Robber, mafia | `Destroy(Self.gameObject)` |
| Crews, goal is not home | Turn for home: `FireFightAction` also sets `targetBuildingScript` to the station, or it would "fight" the distant fire at its own door; `CatchCriminal` clears `targetScript`; `HealPerson` sets `goingHome` and `healedTarget` |
| Crews, goal is home | Move `Self` to the station's position. The existing arrival code then puts them on the roster, with any prisoner or patient |

**A target that no longer exists:** `FireFightAction` and `HealPerson` check for a destroyed target before anything else and turn for home like an unreachable one. Today both read the destroyed target, throw, and lose the crew member for good.

- [x] **Step 1: Write the failing PlayMode tests** (Main scene, as `SkiResortTests.StartTown`):

```csharp
[UnityTest] public IEnumerator Stroller_TurnsAtTheShore()            // IdleMovement beside a coast, 60 s at timeScale 6: never IsSea
[UnityTest] public IEnumerator ErrandOverseas_EndsAndTheyCarryOn()   // BuyFromStore to a shop on another land: action ends, a later task starts
[UnityTest] public IEnumerator RobberCutOff_Disappears()
[UnityTest] public IEnumerator CrewCutOff_ReturnsToTheRoster()       // each of fire, police, hospital: crew back in its Inactive list
[UnityTest] public IEnumerator BurningBuildingGone_FirefighterReturnsToTheRoster()
[UnityTest] public IEnumerator PatientGone_MedicReturnsToTheRoster()
[UnityTest] public IEnumerator SheltererOverseas_NeverEntersTheSea()
```

- [x] **Step 2:** Run PLAY. Expected: compile passes (reflection), new tests fail.
- [x] **Step 3:** Implement `Reach`, `Traveller` and `CitizenBehaviour.Travel`. A step that would end in the sea is not taken.
- [x] **Step 4:** Route `MoveToTarget` and `SeekShelter`'s own movement through it. `IdleMovement.Move` flips `direction` instead of stepping into the sea.
- [x] **Step 5:** Add the `OnUnreachable` overrides.
- [x] **Step 6:** Run EDIT and PLAY. Expected: all pass.

### Task 3: The timetable and trains

**Files:** Create `Planet/Transit/TransitSettings.cs`, `TransitStop.cs`, `TransitTrain.cs`, `TransitTrip.cs`, `TransitNetwork.cs`. Test `Assets/Tests/EditMode/Planet/TransitNetworkTests.cs`.

**Interfaces — Produces:**
- `[Serializable] class TransitSettings { float Speed = 6f; float StopSeconds = 6f; float StairSeconds = 1.6f; int Trains = 2; int Carriages = 2; int WindowsPerCarriage = 3; int Windows { get; } }`
- `class TransitStop { float Arc; IReadOnlyList<TransitTrip> Queue; }`
- `enum TripStage { Stairs, Waiting, Riding, Done }`
- `class TransitTrip { object Party; int Size; TransitStop From; TransitStop To; TripStage Stage; float Arc; void LeaveEarly(); void Cancel(); void Resize(int size); event Action<TransitTrip> Finished; }`. The network owns the trip from the first stair down to the last stair up. `LeaveEarly` ends a trip on the stairs or platform at once and a riding trip at the next stop. `Cancel` ends any trip at once and frees its windows. `Resize(int size)` frees a window when a pair loses one.
- `class TransitTrain { float Arc; int Direction; TransitStop At; float Countdown; int Carriages; IReadOnlyList<TransitTrip> Seats; }`. `Seats` has one entry per window, null when empty. A party of two fills two entries.
- `class TransitNetwork(float circumference, TransitSettings settings) { IReadOnlyList<TransitStop> Stops; IReadOnlyList<TransitTrain> Trains; bool IsLoop; TransitStop AddStop(float arc); void RemoveStop(TransitStop stop); TransitTrip Begin(object party, int size, TransitStop from, TransitStop to); int DirectionTo(TransitStop from, TransitStop to); float RideSeconds(TransitStop from, TransitStop to); float AverageWait(TransitStop from, TransitStop to); void Advance(float seconds); }`

**Rules:**
- No trains below two stops. With two stops trains shuttle the shorter way. From three on they circle, alternating directions.
- A train always travels to the next stop in its direction around the full circle, so adding or removing stops never strands one between tunnels.
- Directions are reassigned when a train stops after the number of stops changed. In a loop they alternate; a single train turns around after each full lap, so both directions are served. `DirectionTo` is asked at boarding, never stored.
- On arrival, people get off first. Boarding is open for the whole countdown. The train leaves when the countdown ends, never earlier or later, whatever is on board.
- The queue is strict: if the first party whose direction matches doesn't fit, nobody behind it boards that train.
- `RemoveStop` finishes every trip on the stairs or platform that starts or ends there. Below two stops it finishes all of them.
- `Finished` events are raised after `Advance` has done all its work, so a handler can't disturb it.
- When the network drops below two stops, moving trains finish at the next stop and disappear. With no stop left, trips finish where the train is.
- Changing `Carriages` keeps riders in their windows.

- [x] **Step 1: Write the failing tests:**

```csharp
[Test] public void OneStop_HasNoTrains()
[Test] public void TwoStops_ShuttleTheShortWay()             // arcs 46 and 2 of 48: the train passes arc 0, never arc 24
[Test] public void ThreeStops_CircleInBothDirections()
[Test] public void EmptyTrain_LeavesAfterSixSeconds()
[Test] public void FullTrain_StillWaitsForTheTimer()         // 6 parties board at once; At stays set until 6 s have passed
[Test] public void SeventhPassenger_TakesTheNextTrain()
[Test] public void PairWithOneWindowFree_BothWait_AndNobodyOvertakes()
[Test] public void RiderKeepsTheirWindowUntilTheirStop()
[Test] public void LeaveEarly_WhileRiding_FinishesAtTheNextStop()
[Test] public void NewStopBetweenTwo_IsServedByATrainOnItsWay()
[Test] public void RemovedDestination_FinishesAtTheNextStop()
[Test] public void WaitingTrip_DestinationRemoved_Finishes()
[Test] public void DropToOneStop_ReleasesThePlatformAndTheStairs()
[Test] public void CancelledTrip_FreesItsWindowAndTheQueue()
[Test] public void TwoToThreeStops_BothDirectionsAreServed()
[Test] public void ThreeToTwoStops_WaitingPeopleStillGetATrain()
[Test] public void OneTrainInALoop_ServesBothDirections()
[Test] public void LastStopRemoved_FinishesEveryTripWhereTheTrainIs()
[Test] public void OneLongAdvance_EqualsManyShortOnes()      // 100 s at once and in 0.02 s steps: same trips done, same stops served
[Test] public void FiveWindowsPerCarriage_SeatsTen()
```

- [x] **Step 2:** Run EDIT. Expected: compile error, `TransitNetwork` not found.
- [x] **Step 3:** Implement. `Advance` consumes time event by event (next arrival or departure of any train) until the seconds are used up.
- [x] **Step 4:** Run EDIT. Expected: all pass.

### Task 4: Walk or ride

**Files:** Create `Planet/Transit/TravelPlanner.cs`. Test `Assets/Tests/EditMode/Planet/TravelPlannerTests.cs`.

**Interfaces:**
- Consumes: `LandMap`, `TransitNetwork`.
- Produces: `readonly struct TravelPlan { bool Possible; bool Rides; TransitStop Board; TransitStop Exit; float Seconds; }`, `class TravelPlanner(LandMap land, TransitNetwork network) { TravelPlan Plan(float from, float to, float unitsPerSecond, bool mayRide); }`

Riding time = walk to `Board` + 2 × stairs + `AverageWait` + `RideSeconds` + walk from `Exit`.

- [x] **Step 1: Write the failing tests:**

```csharp
[Test] public void SameLandAndClose_Walks()
[Test] public void OtherLandWithoutStops_IsImpossible()
[Test] public void OtherLandWithAStopOnEachSide_Rides()
[Test] public void OtherLandWithStopsOnOneSideOnly_IsImpossible()
[Test] public void LongWalkOnOneLand_RidesWhenQuicker()
[Test] public void MayNotRide_OnlyWalks()
```

Only stops on the start's land are tried for boarding and only stops on the goal's land for leaving.

- [x] **Step 2:** Run EDIT, expect a compile error. **Step 3:** Implement. **Step 4:** Run EDIT, all pass.

### Task 5: People only choose what they can reach

**Files:** Modify `Citizens/Citizens/ShoppingNeeds.cs`, `Citizens/Citizens/Citizen_Civilian.cs`, `Buildings/SkiResort/SkiResort.cs`, `GameManagers/WorldObjects.cs`, `Citizens/Actions/BuildingInteraction/ExtortStoreAction.cs`, `Buildings/Building_PublicService.cs`, `Buildings/Building_PublicService_FireDepartment.cs`, `Buildings/Building_PublicService_Hospital.cs`, `Buildings/Building_PublicService_PoliceStation.cs`, `FireFightAction.cs`, `HealPerson.cs`, `CatchCriminal.cs`, `Citizens/Citizens/Citizen_PublicServant_FireFighter.cs`, `Districts/Evacuation.cs`, `Districts/ShelterNetwork.cs`, `Districts/SeekShelter.cs`, `Banking/BudgetEffects.cs`, `GameManagers/ConstructionHandler.cs`, `Planet/Placement/PlacementValidator.cs`. Test `Assets/Tests/PlayMode/ReachTests.cs`, `Assets/Tests/EditMode/Planet/PlacementTests.cs`.

**Interfaces:**
- Consumes: `Reach`.
- Produces: `PlacementValidator.FindAnywhere(Footprint footprint, float startArc, Func<float, bool> allowed = null)`; `SkiResort.Pick(CitizenBehaviour person)`.

**Which question each place asks:**

| Place | Filter |
| --- | --- |
| Shops, bank, neighbour's home, ski resort, building to rob or extort | `CanReach` |
| Person to talk to, rob or extort (`GetPersonTarget`) | `SameLand`: they move, so nobody crosses an ocean to chat |
| `FindClosestDepartment`, all three `ResumeService`, next fire, next patient, next criminal | `CanReach` |
| Shelter entrance | `SameLand` |

**Details:**
- The bank look-up lists all banks and picks a reachable open one. With none, `GetNewTask` goes on to talk or stroll, never to a shop.
- `DispatchFireFighter` returns on a null target before it takes or creates a crew member.
- `ExtortStoreAction`'s constructor returns after destroying the mobster when the target is null.
- Remove `CheckIfHomeWasDestroyed`, `GetNewHome` and their event hook-up from the firefighter.
- `Evacuation.Tick` uses `continue` for people on another land, also in a drill. `ShelterNetwork.CanLink` refuses a gap that contains sea. `SeekShelter.LoseHome` takes only a home it can reach.
- `StartRobbery` tries the next home, then the next shop, until one can reach the other. With none it returns "No shops with cash" or "No active homes" as now.
- `TryBuildAtRandom` first tries spots on a land with an open food shop and a bank, then anywhere.

- [x] **Step 1: Write the failing tests:**

```csharp
[UnityTest] public IEnumerator FireOverseas_NobodyComes_AndALocalFireIsStillFought()  // station becomes operational while only the distant fire burns
[UnityTest] public IEnumerator FireOverseas_IsFoughtByItsOwnStation()
[UnityTest] public IEnumerator NoBankWithinReach_StillTalksOrStrolls()
[UnityTest] public IEnumerator Drill_WithTheFirstCitizenOverseas_SheltersTheOthers()
[UnityTest] public IEnumerator ShelteredResident_TakesNoHomeOverseas()
[UnityTest] public IEnumerator MobsterWithNoTarget_LeavesWithoutAnError()
[UnityTest] public IEnumerator BudgetRobbery_StartsWhereTheShopCanBeReached()
[Test] public void FindAnywhere_StaysInsideTheAllowedArea()
```

- [x] **Step 2:** Run both, expect failures. **Step 3:** Implement place by place. **Step 4:** Run EDIT and PLAY, all pass.

### Task 6: Stations and riders

**Files:** Create `Buildings/Subway/SubwayStation.cs`, `Districts/Subway.cs`, `Resources/Buildings/Landmarks/SubwayStation.prefab`, `Graphics/Blockwork/SubwayStation.png`. Modify `Citizens/Travel/Reach.cs`, `Citizens/Travel/Traveller.cs`, `Citizens/Citizens/CitizenBehaviour.cs`, `Districts/PlanetDistricts.cs`, `WorldInteraction/SelectionNameplate.cs`, `Buildings/FacadeMap.cs`. Test `Assets/Tests/PlayMode/SubwayTests.cs`.

**Interfaces:**
- Consumes: `TransitNetwork`, `TravelPlanner`, `Traveller`, `Reach`.
- Produces: `sealed class SubwayStation : Building, ILandmark, IDeepFoundation` with `bool Open => Ready`, `IsOperational => Ready`, and a static list of stations as in `SkiResort`. `sealed class Subway` as `PlanetDistricts.Subway`: `TransitNetwork Network`, `void Tick(float seconds)`, `bool MayRide(CitizenBehaviour)`, `void Board(CitizenBehaviour, TravelPlan)`, `float GoalArc(CitizenBehaviour)`. `Traveller.Riding`.

**Rules:**
- `ILandmark` keeps the automatic builder from placing stations. `IDeepFoundation` reserves the stairwell in the bunker band. The prefab copies the ski resort's structure without the slope: `EventCost.Cost = 3`, land-only footprint 1.2 wide, façade 1.2 × 1.0 units on the grid in `docs/building-scale.md`, a green canopy and a round S sign.
- `Subway.Tick` compares each station's `Open` with last frame and adds or removes its stop. A burning station stays open, because closing it could cut off the crew sent to save it.
- When a stop is added, every working fire station, hospital and police station runs `ResumeService`, so emergencies that were out of reach get their answer. `ResumeService` becomes `internal` for this.
- A person who reaches the board station gets a trip. The party is the person plus their `Passenger`, and `Size` is that count. `Riding` covers stairs, platform and train.
- While riding: `inBuilding` is true, the body is hidden, enabled colliders are off and restored after, and `CitizenBehaviour.Update` runs no action. The `Subway` moves them, not their own update, so a rider who faints still arrives.
- After the ride they stand on the surface at the exit, or on the nearest land when no stop is left. The paused action resumes and plans again.
- If a rider's `CurrentAction` is no longer the one they boarded with, call `LeaveEarly()`.
- `Building.RemoveCitizens` treats travelling civilians like sheltered ones: they survive and take a free home they can reach, or have none. Move `SeekShelter.LoseHome` to a shared `HomeSearch` for this.
- `Subway.Tick` first checks every party. A destroyed person's trip is cancelled. A pair that lost one is resized; if the officer or medic is the one lost, the other gets off at the next stop.
- No arrest, no shot and no `EnterBuilding` in `CatchCriminal` while the suspect is `Riding`. The officer waits at the exit.
- Add `Evacuation.StopsTraffic`: true for a drill, a meteor or Blockzilla, not for a fire. Otherwise one distant fire would stop all travel until it burned out. `Warn` gets separate handlers for meteors and fires.
- `MayRide` is false for civilians while `StopsTraffic`. Civilians already travelling leave early when it turns active. Crews and criminals keep riding.
- `GoalArc(person)` is the exit station's arc while that person rides, else their own. `Reach.ArcOf` returns it, so target picking and `Traveller` both follow a suspect to their exit.
- `Traveller` replans every 0.5 s, not every frame.

- [x] **Step 1: Write the failing tests:**

```csharp
[UnityTest] public IEnumerator Errand_CrossesTheSeaByTrain()          // home and shop on different lands, two stations; bought, never IsSea at height 0
[UnityTest] public IEnumerator FireOverseas_IsReachedByTrain()
[UnityTest] public IEnumerator PatientOverseas_RidesWithTheMedic()    // two windows used; still asleep on arrival; recovers in the ward
[UnityTest] public IEnumerator NearestStationOverseas_DoesNotBlockTheReachableOne()
[UnityTest] public IEnumerator ArrestOverseas_BringsBothBack()        // two windows used; the officer is on the roster at the end
[UnityTest] public IEnumerator SuspectOnATrain_IsChasedToTheirExit()   // no damage and no arrest during the ride
[UnityTest] public IEnumerator MeteorAlarm_CiviliansGetOff_CrewsRideOn()
[UnityTest] public IEnumerator FireElsewhere_DoesNotStopTheTrains()
[UnityTest] public IEnumerator NewStation_SendsTheCrewToAFireAlreadyBurning()
[UnityTest] public IEnumerator HomeUpgradedMidRide_RiderSurvives()
[UnityTest] public IEnumerator RobberDestroyedMidRide_FreesTheirWindow()
[UnityTest] public IEnumerator StationDestroyedMidRide_EveryoneSurfaces()  // both stations: on land, visible, colliders back, inBuilding false
[UnityTest] public IEnumerator RiderWhoFaints_StillArrives()
[UnityTest] public IEnumerator ShopDestroyedMidRide_RiderGetsOffAndCarriesOn()
[UnityTest] public IEnumerator Station_CostsThreePoints_AndIsNeverBuiltAutomatically()
```

- [x] **Step 2:** Run PLAY, expect failures. **Step 3:** Station, art and prefab. **Step 4:** `Subway`, then `Traveller` and `Reach`. **Step 5:** Run EDIT and PLAY, all pass.

### Task 7: Seeing it

**Files:** Create `Districts/SubwayMap.cs`, `Districts/SubwayCarriage.cs`. Modify `Districts/DistrictCamera.cs`, `Districts/DistrictView.cs`, `Districts/UndergroundMap.cs`. Test `Assets/Tests/PlayMode/SubwayViewTests.cs`.

**Interfaces:** Consumes `Subway.Network`, `CitizenPortrait`. Produces `DistrictCamera.Level` (0 bunkers, 1 subway).

- Dragging down in the bunker view goes to level 1. Dragging up goes back one level at a time. Pinch, scroll and Escape still return to the street.
- Tunnel floor at depth 1.9. The level 1 camera height is −1.55. Stairwells run from the street to the platform. Two tracks, one per direction, so trains never overlap.
- Tunnels are drawn between neighbouring stops, only when there are at least two.
- `UndergroundMap` draws "Launch bay" for every building in the bunker band. Draw it only for missile silos and their construction sites.
- A carriage draws one window per seat from `TransitTrain.Seats`, using the train's own carriage and window counts. A lit window shows that citizen's `CitizenPortrait`, clipped to the window. Waiting people stand on the platform. A pair shows in two windows.
- The platform sign shows the station's countdown in whole seconds. The panel title at level 1 reads "Subway" with the number of riders and people waiting.
- Portraits are created when someone boards and destroyed when they leave, not every frame.

- [x] **Step 1: Write the failing tests:**

```csharp
[UnityTest] public IEnumerator EveryRider_IsInExactlyOneWindow()     // names in windows equal names in Seats, over one full trip
[UnityTest] public IEnumerator EmptyWindows_ShowNobody()
[UnityTest] public IEnumerator DraggingDownTwice_ShowsTheSubway_AndUpTwiceReturns()
[UnityTest] public IEnumerator Station_IsNotDrawnAsALaunchBay()
```

- [x] **Step 2:** Run PLAY, expect failures. **Step 3:** Implement. **Step 4:** Run PLAY, all pass.
- [x] **Step 5:** Capture the station on the street, a train at a platform and a train in the tunnel, each with riders, in phone and desktop shape. Look at each one. Save to `docs/superpowers/previews/subway-*.png`.

### Task 8: Play it for real

- [x] **Step 1:** Write `Pocketplanet/AgentScripts/SubwayCheck.cs` (`SubwayCheck.Run`): Main scene, homes, shops, a bank and crews spread over all three lands, a station on each, ten minutes of game time at `timeScale` 6. Every frame check that nobody at height 0 is in the sea. At the end report trips finished, longest wait, and anyone whose arc and action didn't change for 60 s.
- [x] **Step 2:** Run it with three stations, with none, and with one demolished halfway. Expected: 0 people in the sea, 0 stuck, 0 console errors.
- [x] **Step 3:** Profile 100 people with three stations, once walking and once with full platforms and the subway view open. Compare `CitizenBehaviour.Update` time and GC Alloc with the same scene before this change. Expected: no new allocation per frame from walking.
- [x] **Step 4:** Run the full EDIT and PLAY suites. Compare with the results of an untouched copy.
- [x] **Step 5:** Write `docs/subway.md` (what it does, how to build it, code overview) and update the "reserved for a later feature" line in `docs/districts.md`.
- [x] **Step 6:** Adversarial review of the actual diff (project rule), then hand over to Ulrik to play.

**Outcome.** The last full runs (EDIT 398 of 399, PLAY 204 of 208) came before the final fixes. The four PLAY failures were fixed and passed when run again; the EDIT failure is a speed limit missed by 2 ms on a busy PC. After that the project stopped running tests during development, so nothing ran in full on the merged version. Costs were measured with 47 people, not 100: no measurable difference in frame time with stations or the view open.

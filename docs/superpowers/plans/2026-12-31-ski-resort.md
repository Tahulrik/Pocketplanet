# Ski Resort Implementation Plan

**Goal:** A player-built landmark on a mountain, with free citizen visits shown as miniature skiers, and an upgradable interior.

**Architecture:** `SurfaceLayer` gains a second `OccupancyTrack` per row for mountain slopes. Lift timing and the skiers' path are plain classes in the Planet assembly. `SkiResort` is a `Building`. `SkiSlope` draws the lift and the miniatures from `Building.PeopleInside`.

**Spec:** `docs/superpowers/specs/2026-12-31-ski-resort-design.md`

## Global constraints

- Several sessions have uncommitted work in this checkout. Keep edits to existing files to a few lines, re-read each file right before editing, commit nothing.
- Test in the disposable copy `Temp/SkiCheck`, never in another session's copy.
- Serialized enums grow at the end only.
- Art: 10 px blocks, 1000 px per unit, point filter, bottom-centre pivot (`docs/building-scale.md`).

## Review focus

1. Two finished resorts or a site and a resort on one mountain: the second is refused.
2. Finger over a mountain in another layer: refused while a layer is active.
3. Construction finishing hands over the mountain reservation, not a ground one.
4. Power cut with people on the slope: they come out, miniatures go away, the lift stops.
5. Chair upgrade while people ride: no exceptions, riders carry on.

### Task 1: Placement on mountains (Planet assembly, EditMode tests in `MountainPlacementTests.cs`)

- `SurfaceLayer.Slopes(SurfaceRow) : OccupancyTrack`; `SurfaceLayer.MountainAt(SurfaceRow, float arc) : MountainFeature` (null if none).
- `PlacementRuleKind.Mountain` (last). `Footprint` gets `bool onMountain = false` → `OnMountain`. `PlanetFootprint.ToFootprint` sets it from the rule.
- `PlacementReason.NoMountain` (last). `PlacementResult` gets `bool onMountain = false` → `OnMountain`.
- `PlacementValidator.Check(footprint, arc, rows)`: when `OnMountain`, the first row with a mountain at `arc` and a free slope wins, with `Range = mountain.Range`; otherwise `Occupied` if a mountain was there, else `NoMountain`. The ordinary rule, tags and width are not used.
- `PlanetOccupant.Reserve` uses `Slopes(row)` for such a result and adds no `BuildingFoundation`. `TransferTo` carries the flag over.
- `MountainView` sits slightly further back, so a resort in the same row draws in front of its mountain. Its root is on the rim and the sprite is sunk below it, so mountain and resort scale around the same point.
- Tests: valid on a mountain and snapped to its centre; `NoMountain` on open land; wrong row refused; `Occupied` when taken and valid again after removal; ordinary buildings still blocked; `FindAnywhere` finds a mountain.

### Task 2: Lift and run (Planet assembly, `SkiLiftTests.cs`)

- `ChairLift(float length, float speed, int chairs)`: eight fixed places, `Chairs` (settable, fills empty places), `Rotation`, `Interval`, `Advance(float seconds)`, `Chair(int index) : (float Share, bool Up)`. `TryBook(walk, patience, out wait, out pass)` reserves the next free chair and gives the wait before setting off. `Release(pass)` returns it.
- `SkiRun(MountainFeature, float radius)`: local points around the mountain's centre. `Base`, `Top`, `Ground(x)`, `At(seconds)`, `SecondsToLift`, `Duration`. Starts and ends at the lodge (0, 0).
- Tests: a booked rider meets a chair at the bottom; two bookings never share a chair; path is continuous, starts and ends at the lodge, reaches the peak, never goes below ground.

### Task 3: Building, visits, visuals

- `ILandmark` marker. `ConstructionHandler.Awake` leaves landmarks out of the automatic list. `Buildings/Landmarks/SkiResort.prefab` still loads into the build menu.
- `SkiResort : Building, ILandmark`: `Chairs`, `HasRoom`, `Running`, `static SkiResort Open()` picks a random open resort with room, registered in OnEnable/OnDisable.
- `SkiVisit : BuildingVisit`: `CanEnter => resort.HasRoom`, `Remaining`. No effect on departure.
- `Citizen_Civilian.GetNewTask`: after home and before the money check, 25% chance when `SkiResort.Open()` finds one.
- `SkiSlope` on a `Slope` child of the prefab root: cable, pylons, chairs, one `MiniSkier` per person inside. A skier starts a lap only when `Remaining` covers it, and gives the chair back when it leaves. Uses `RowDepthStyle.SetBaseColor` for shading and a new `RowDepthStyle.Forget(SpriteRenderer)` on removal.
- Name plate "Ski resort", a `FacadeMap` entry so fire and window damage show.

### Task 4: Interior

- `RoomBenefit.Chairs` (last), label "lift chairs". Rooms as in the spec, using `WorkplaceArt.Restaurant` and `WorkplaceArt.Power`. The lodge art matches the restaurant opening. `HouseInterior.Supports` includes `SkiResort`. Roster text "Visitor · Skiing".

### Task 5: Check in the running game

- PlayMode test `SkiResortTests.cs`: place, construct, visit, power cut, demolish and rebuild. Captures of empty, busy, interior and fire. Full EditMode and PlayMode suites against a baseline of the same copy.

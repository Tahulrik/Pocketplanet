# Giant robot

Requested by Ulrik: a giant robot ("gundam style", but our own design) as a random event. A building pops up somewhere on the planet. The player can't build it unless god mode is on. The robot wakes up and fights Blockzilla while Blockzilla is active.

## The look
Ulrik on the first, detailed drawing: "The robot should use a similar blocky style as to all other assets. This is way too detailed. Using some shading and similar is fine to give detail, but the overall silhuette should be blocky". So every edge of the robot lies on a grid of five blocks of ten pixels, its parts are plain rectangles without outline, and it has the proportions of the citizens: a big square head on a short body. Only light shading.

## The hangar
- `RobotHangar : Building, ILandmark`, prefab `Resources/Buildings/Landmarks/RobotHangar.prefab`, any row, land only, 1.9 wide. Landmarks are left out of the city's own random building.
- It doesn't burn and needs no power, water or workers. It can be damaged, repaired, demolished, moved (price as usual) and looked into (two rooms) like other buildings.
- The sleeping robot is part of the facade sprite `RobotHangar`. While it is out the facade shows `RobotHangarEmpty`, which has the same size and outline.
- It makes and saves a `RobotCondition` with the robot's health (180), which the robot shares, so it lives on when the hangar is lost. At home it recovers by 1.5 a second.
- `CanLeaveNow` is false while the robot is out, so a move waits for it.

## The event
- `RobotArrival` on the game handler: every 60 seconds of play a chance of 1 in 25. It is skipped while loading, while an interior is open, while there is a hangar or a construction site for one, and while fewer than five buildings are ready. `RobotArrival.IsOn` is off during tests.
- Random arc, `Placement.FindAnywhere(PlanetFootprint.For(prefab), arc)`, `PlanetOccupant.On(...).Settle(...)`, `WorldObjects.Targets.Add`, as the other finished buildings get.
- It rises from behind the rim in 6 seconds (only the `Graphics` child moves) and counts as under construction until it is up, with dust, a rumble and a message on screen. Tapping the message shows the place: camera and row.
- Debug menu: "Giant robot appears". It acts only in god mode, and then also when there is one already or the city is small.

## Building it in god mode
- `CardInfo.NeedsGodMode` is true for the hangar. `BuildDrawer.Fits` hides such a card unless god mode is on and refreshes when that changes, but not while a card is held. Costs 0 points. It is built at a construction site as usual (60 s, in god mode 10 s).

## The robot
- A hangar that is ready looks for the nearest monster with `Threats.IsInSight` that no other robot is after. With at least 60% of its health the robot wakes: an actor `GiantRobot` appears in the same pose, the facade becomes the empty one.
- `GiantRobot : MonoBehaviour, IMonsterRival`, drawn from parts in a `SortingGroup` at order 3000: above Blockzilla (1) and his effects (5, 6), below jets in front (4000) and Blockman in front (5000). It isn't a `Damageable` and has no collider, so area hits don't find it. It has a `WorldActor`, so it can be tapped, followed and asked about.
- States: Waking (1.2 s, visor and core light up), Flying (up, over, down, 3.5 units a second), Fighting, Fallen (kneels for 4 s, smoking), Returning, Leaving.
- It lands 1.35 units to the left of the monster. Blockman always fights on the right. Over the sea it hovers on its thrusters.
- Fighting: `monster.Intercept(this)` on landing, and the monster stops and turns to it. A move every 2.8 seconds, taking 9 health through `ArmyRules.Hurt` when it lands: sword from above, sword across, shield bash, beam from the chest. About 30 seconds for one monster alone.
- Blockzilla hits it with `TakeHit` (14 to 33 every 5 seconds). God mode protects it. At 0 it falls, `IsStanding` becomes false and the monster walks on. Then it flies home and recovers.
- When its monster is no longer a threat it takes the nearest next one, or flies home. `Release` whenever it leaves while standing.
- When the hangar is lost while it is out it finishes the fight, then climbs out of sight and is gone. When the hangar is lost while it sleeps it is gone too. A new one can arrive later.

The interface, made by the parallel work on Blockzilla's attacks:
```csharp
internal interface IMonsterRival { bool IsStanding { get; } Vector3 Place { get; } void TakeHit(float amount); }
// BlockZillaBehaviour
internal void Intercept(IMonsterRival rival);
internal void Release(IMonsterRival rival);
```
Several rivals are allowed. He faces the nearest standing one. A destroyed rival counts as gone.

## Saving
Saved as any building, by prefab name, plus `robot` with the robot's health. Monsters aren't saved, so a robot that was out is at home after loading. The time until the next arrival isn't saved, as the chance is the same every minute.

## Tests
Play mode: it wakes only for a monster, hurts it, stops it, comes home and the facade is whole again; stays home until it is repaired; falls and comes home; a lost hangar; no monster hit while it still rises from behind the planet; arrival only with five buildings and no other hangar; the card only in god mode; health through a save.

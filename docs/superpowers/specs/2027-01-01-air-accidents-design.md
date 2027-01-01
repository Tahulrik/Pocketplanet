# Air accidents

Ulrik: "We also need more events that can hit planes etc." Random events strike aircraft, with visible smoke, emergency landings and crashes that start fires. Each can be started from the Debug menu.

## What can be hit

| | Meteor | Thunderstorm | Birds | Blockzilla |
| --- | --- | --- | --- | --- |
| Plane between airports | crash (was: exploded at once) | damage or crash | damage or crash | crash (was: exploded at once) |
| Station helicopter in the air | crash (new) | crash | no | no, or no medic could get near him |
| Fighter jet in the air | crash (new) | crash | no | no, they circle him on purpose |

Spaceplanes, the orbit, ships and trains keep their own rules.

## Results

- **Damage** (planes only, 3 of 4 hits by lightning or birds): the engine smokes and the plane flies on at 60% speed to the airport it was heading for. Everyone gets off there as usual. It stands there, smoking, for 15 more seconds before its timer goes on. A second hit before that, while in the air, is a crash.
- **Crash**: the aircraft falls in an arc for a second or two with its nose down, trailing fire and smoke, with the same picture and faces. Where it lands it explodes. Buildings within .8 units take 6 damage and catch fire (a meteor does 10). At sea nothing burns. Everyone aboard lies fainted beside it or on the nearest shore, as today. A new plane comes after 20 seconds, a new helicopter or jet after 60.

## Events

- **Thunderstorm.** A wide cloud turns dark for 40 seconds and throws a bolt every 3 to 6 seconds. An aircraft in the air under the cloud or up to 2 units beside it is struck first. Otherwise the bolt goes to the ground somewhere below the cloud: a building there takes no damage but catches fire in 1 of 4 bolts. People are not hurt.
- **Bird strike.** A flock of seven comes from ahead and meets a plane in mid-flight. Feathers fly. The rest of the flock flies on.
- **How often.** Every 30 seconds of play (not in an interior or while loading): thunderstorm 6%, one at a time, about every 8 minutes. Birds 10%, about every 5 minutes, and only when there is a plane; the flock waits for the next plane in mid-flight. So about one plane crash in 20 minutes from birds.
- Nothing of it is saved. After loading, routes start anew anyway.

## Changed after the plan review

- The storm brings its own cloud (`CloudSky.GatherStorm`) instead of darkening one that may be too small or about to vanish.
- A falling plane leaves its stops alone until it has landed, and `RouteMiniature` draws the fall itself.
- The phase of a repair follows from whether the plane is at a terminal, so it never hangs in the air when its airport is demolished.
- A wrecked helicopter or jet stays hidden although its station takes it back at once.
- A crashed pilot walks home (`MachineDuty`) instead of vanishing where they wake up.

What was built is in [air accidents](../../air-accidents.md).

# Military base

Status: asked for by Ulrik on 2027-01-01: "We also need a military base building, where we can get tanks to combat events like blockzilla, soldiers and fighter jets". Everything below that is not in quotes is my call, for Ulrik to judge by playing.

## What the player gets

A building that fights back when Blockzilla comes. It works like the other stations, so there is nothing new to learn:

- **Card:** Services, "Military base", 15 points. It needs power, water and staff. Two posts, filled by citizens in a soldier's uniform.
- **Soldiers** come with it. They run out on foot within the station range (3 units, 5 after the core upgrade), keep their distance from him and shoot.
- **Core upgrade** (25 points, as for every station) opens two places outside, 3 points each, in any mix:
  - **Tank:** drives by road up to 12 units from the base, over bridges too, and fires shells from 2.6 units away.
  - **Fighter jet:** lifts off straight from the roof, flies anywhere on the planet and circles Blockzilla, firing missiles.
- **Rooms:** the armory makes every weapon 25% and then 50% stronger. The dispatch room adds one and then two posts.

A tank or a jet needs one person from the base as crew. Machines go first, whoever is left goes on foot.

## Blockman stays useful

Only Blockman makes Blockzilla stand still, and he wins fastest. The military wears Blockzilla down while he keeps walking and breaking things, and it runs out of ammunition.

| | Hits for, of his 100 health | Then |
| --- | --- | --- |
| Blockman | 12 every 2.5 seconds | |
| Soldier | 0.7 every 1.2 seconds | only while he is near the base |
| Tank | 4.5 every 3 seconds, 6 shells | home, 20 seconds to rearm |
| Jet | 4 on every pass, 4 missiles | home, 20 seconds to rearm |

He walks around the planet until he is beaten, so a jet alone does beat him in the end. It takes several trips, and he keeps wrecking the city meanwhile.

## Rules

- Nobody dies. A soldier who is stomped on is stunned, can faint and is patched up by a medic, like other crews. Tanks and jets can't be damaged in this version.
- Nobody fires while he is still rising behind the planet.
- Everyone goes home when no Blockzilla is left, or when he leaves their reach.
- When the base is destroyed its tank blows up and its jets fly off. Their crews go the way the crews of other stations do.
- Every number lives in `ArmyRules`.

## Drawing order

Blockzilla is drawn at order 1, and at -3 while he rises.

- A tank is on the road, which lies in front of him, so the tank and its shells are always in front.
- Soldiers and their shots are in front, like all citizens.
- A jet circles him: in front on the low pass (order 4000, also above his flames) and behind him on the high pass (order 0). It changes order at the far ends of the circle, where it doesn't touch him. Missiles and explosions keep the order the jet had when it fired, so a missile fired from behind bursts behind him.

## How it gets made

Nothing in Blockzilla's or Blockman's code changes. Another session is working there.

- `Building_PublicService_MilitaryBase : EmergencyStation`. `ResumeService`, which runs every second while somebody is free, sends one unit per second per monster: a free machine that can get there, else a soldier on foot if he is in range.
- The rule that one crew answers a call moves out of `EmergencyStation` into `CallStation`, which the fire station, police and hospital extend. The base has no calls: everybody goes.
- `EmergencyStation` gets two virtual members so a station decides what its modules are: `OfferOf(StationModule)` (name, benefit, picture) and `Equip(StationModule, Transform deck)`, which returns a `StationVehicle`. `Vehicle` and the new `WarMachine` extend it. `StationFleet` keeps `StationVehicle`s. `CrewRoute` only ever gets `Vehicle`s from it.
- `WarMachine : StationVehicle, IRide`, with `Tank` and `FighterJet`. It takes its crew aboard with `SubwayRider`, runs by itself and hands the crew back at the base. While aboard the crew's action stands still, as on a train.
- `SoldierDuty : PublicServantAction` for soldiers on foot. They walk with `Traveller.Stroll`, which never enters the sea, and go home with `MoveToTarget`. `MachineDuty : PublicServantAction` for a crew aboard, which only knows how to report back.
- `Threats` finds the living monsters for everybody, so a later kind of monster is added in one place.
- `Shell` is anything in flight: it follows a point on the monster, bursts there and calls `TakeDamage`. If he is gone first it bursts where it is, without damage.
- `Blast` and `Shell` draw on `EffectMesh` with an order of their own.
- A tank or soldier with no way home, because a bridge fell, reports back at once, like other crews.
- Parking on a deck moves out of `Vehicle` into `Perch`, which both kinds of vehicle use.
- A module in the save is stored by number, as today. The base needs no save code of its own. Crews that are out are not saved, as for other stations.
- New uniform type `Soldier = 8`, new room benefit `Firepower`, new room art `Armory`.

## Left out

Damage to tanks and jets, jets against meteors (the silo does that), soldiers riding trains, Blockzilla turning on the military.

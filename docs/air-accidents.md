# Air accidents

Random events that hit aircraft. Meteors and Blockzilla can do it too.

| | Meteor | Thunderstorm | Birds | Blockzilla |
| --- | --- | --- | --- | --- |
| Plane between airports | crash | damage or crash | damage or crash | crash |
| Station helicopter in the air | crash | crash | no | no |
| Fighter jet in the air | crash | crash | no | no |

Blockzilla leaves helicopters and jets alone, or no medic could get near him and no jet could circle him. [Spaceplanes](districts.md#spaceplane) can crash after a meteor, debris or Blockzilla hits them in flight. Ships and trains have their own rules, see [harbors and airports](harbors-and-airports.md).

- **Damage.** 3 of 4 planes survive lightning or birds. The engine smokes and the plane flies on at 60% speed to the airport it was heading for. Everyone gets off. It is repaired for 15 seconds before its timer goes on. A second hit on the way is a crash.
- **Crash.** The aircraft falls with its nose down, trailing fire, and explodes where it lands. Buildings within .8 units take 6 damage and catch fire (a meteor does 10). Everyone aboard lies fainted beside it or on the nearest shore. A suspect under arrest stays on their feet. Airports get a new plane after 20 seconds, stations a new helicopter or jet after 60. A pilot walks home after waking up, or is fetched unseen when no road leads there.
- **Thunderstorm.** A wide, dark rain cloud gathers over some building and stays for 40 seconds. Every 3 to 6 seconds it throws a bolt at the nearest aircraft under it or up to 2 units beside it. Without one the bolt goes to the ground, and a building that is hit catches fire 1 time in 4.
- **Birds.** A flock of seven comes towards the next plane in the air. Three hit an engine, the rest fly on.
- **How often.** Every 30 seconds of play there is a 6% chance of a storm (about every 8 minutes) and a 10% chance of birds (about every 5 minutes, only with airports). While a building is open from the inside nothing new begins and no lightning strikes. Nothing of it is saved.

The status line says "Plane in trouble" while one limps or falls.

## Choosing events

In **Debug**, turn on **God mode** to reveal **Events** beside **Build**. Turning it off closes Events and cancels any event card you are dragging. Random events continue in normal play.

Drag **Fire** over a building in the selected layer and release to ignite it for 3 points. An invalid drop costs nothing. Buildings that cannot burn, including the bank and bridges, stay fireproof. Tap **Thunderstorm**, **Bird strike**, **Solar flare** or **Space debris** to trigger those events for free.

**Protect city** is an independent switch in Debug. Both switches start off. Protection prevents new fires and damage to buildings, residents, street cars and the giant robot. It stops damage from existing fires without putting them out. It also protects the [hovering alien home](arrivals.md#visitors-from-space), prevents abductions and blocks new infections and scares. Criminals, monsters, ordinary aircraft and orbital hardware remain vulnerable.

## Code

`Scripts/AirAccidents`. `IAircraft` is anything that can be hit, `AirTraffic` knows all of them. `Airliner` does it for a `PairRoute`, `Vehicle` and `WarMachine` do it themselves with a `SmallCrash`. `CrashDive` (the fall) and `EngineTrouble` (limping and repair) are pure rules in `Scripts/Planet/AirAccidents`. `AirAccidents` decides when something happens; tests switch it off with `IsOn`. Plan: [design](superpowers/specs/2027-01-01-air-accidents-design.md).

# Space station

Step 4 of 4, after the [two-slot silo](2026-12-31-silo-slots-design.md) and [rockets](2026-12-31-rocket-launch-design.md). It needs the rockets to be finished first. Step 3, other disasters hitting a climbing rocket, stays parked.

Approved by Ulrik on 2026-12-31. All three parts are built. Ulrik later changed the spaceplane to follow the rules of trains, ships and airplanes: a fixed timer, four windows and crashes. Where this text differs, [districts](../../districts.md) is right. The orbit panel this text mentions has since been removed; its buttons are in the silo's Launch menu.

## Intent

A long-term project in the sky. The first rocket gives you something at once, there is always a next piece to add, and citizens visibly come home happier.

## Decided by Ulrik

- The station can be upgraded. The first station rocket builds the core, and wings are added over time, each with one rocket (3 points).
- The core has four docks. Wings can be repeated.

  | Part | Effect |
  | --- | --- |
  | Core | +3 city happiness, no visitors |
  | Habitation | Room for four visitors |
  | Garden dome | Visitors come home even happier |
  | Shield | Absorbs one meteor hit on the station, then has to be replaced |

- Citizens travel by spaceplane. It needs an upgraded launch facility: a rocket pad on the silo becomes a spaceplane pad for 6 points, plane included. That pad no longer holds rockets.
- Trips are free and automatic. They need power and water and stop during a fire.
- A traveller gets +30 of 100 happiness for two minutes after coming home, and +15 more per garden dome.
- The city gets +3 for each person on board, at most +12.
- There is one station. It stays above the place its core was launched from.
- A meteor destroys one wing, or the core when there are no wings. Everyone gets home safely in an escape capsule.

## Build order

Each part is built, tested and shown before the next starts.

1. **Core and habitation:** choosing a load, docking, the station in the orbit view, meteor hits.
2. **Spaceplane:** the facility, trips and the boost.
3. **Garden dome and shield.**

Until part 2 exists, the menu says a habitation wing has "No visitors yet".

## Behaviour

**Launching.** A finished rocket is generic. **Launch** asks what it carries: a satellite, the core, or a wing once the core is up. The limit of four satellites blocks only satellites. A core or wing that is still on its way counts, so there can never be two cores or five wings.

**Docking.** The rocket flies all the way to the dock itself, in four seconds from nearby and up to eight from the far side. The part works from the moment it docks. A meteor can hit the rocket on the way, as with satellites. If the core is destroyed while a wing is on its way, the wing is lost too, and the menu says so.

**Finding it.** On a phone the orbit view shows only about 8% of the way around the planet. It therefore turns to the station when a core or wing is launched, and the orbit panel gets a **Find station** button.

**Place.** The station hangs at about 7.5 units, below the satellites at about 10 and above the flight band that ends at 5. It is at most 7 units wide and reaches at most 1.5 above and below its centre, so no satellite passes through it. Its place is the launch pad's, not where the rocket drifted to. Tapping it opens Follow and Info, like a satellite. Info lists wings, visitors and free docks.

**The facility.** **Spaceplane · 6 pt** is a choice inside **Upgrade**, which therefore also shows when both slots are full but a rocket pad is empty. That keeps the ring at six buttons. It is unavailable while a rocket stands on or is being built on every pad, during a fire or a repair, and with too few points. Its detail line reads "Replaces a rocket pad". If the silo has one pad, it can build no more rockets.

**A trip**

1. When the plane is home, it reserves one free habitation wing as soon as the first citizen chooses the trip. Up to four idle citizens who can walk there join, the way they choose the ski resort. The reservation ends when the plane is back, or when nobody is walking or waiting any more.
2. They walk to the silo and wait inside. Room is checked again at the door. The plane leaves when everyone on the way has boarded, or at most 40 seconds after the first one did. Latecomers go back to their day.
3. It climbs, docks and stays 40 seconds. The city bonus counts people from docking until undocking.
4. It lands on its own pad and everyone steps out by the silo. Their two minutes start then. The next trip can start 20 seconds later.

Each plane carries four and needs four beds, so a second habitation wing only helps with a second plane. The menu says so.

**When something goes wrong**

| Event | Result |
| --- | --- |
| Fire, or no power or water, before departure | Boarding is cancelled. Citizens leave as they do from any building |
| Repair before departure | The plane and its passengers wait |
| Their wing or the core is lost before departure | Boarding is cancelled and people walk out |
| The same while the plane is away | It can still land |
| Danger alarm while walking or waiting | They go to a shelter, as they do from any visit |
| Danger alarm while away | They stay up and come home as usual |
| Silo destroyed or demolished while the plane is away | Everyone lands by capsule where the silo stood. The plane is lost without a refund |
| The wing their plane reserved, or the core, is destroyed while they are up | Capsule home beside their silo, without the boost. The plane flies back empty |
| A traveller's home is destroyed | They get another free home they can walk to, if there is one |
| A meteor crosses the flying plane | Nothing. The plane can't be hit until step 3 is designed |

**Boost.** A new trip restarts the two minutes and never stacks. The boost goes on top of the normal limit of 100, so a traveller can show 130/100. A small star floats above them, and Info says "Back from space".

**Meteors.** One that meets any part of the station explodes there. A shield is used up first. Without one, the newest wing is lost, then the core.

## Known limits

- **Going past 100 is new. Ulrik approved it.** Citizens start at 50, a full orbit adds up to 27, and upgraded rooms add up to 3 for good on every visit. Many sit at 100 before they travel, so inside the limit even the +30 would show nothing. The planet's mood is now the average of its residents' happiness, so every boosted traveller also lifts the city a little; the star shows who it is.
- **People must not walk across the sea.** Part 2 needs the [blocked sea](2026-12-31-blocked-sea-design.md) step first, for choosing travellers and for finding a new home.
- **Balance:** core plus four visitors is +15, or 0.30 of the planet's mood scale from -1 to 1. With four satellites it is 0.54. Heavy overspending still shows.
- **Shields protect only the station.** They don't stop meteors heading for the city.
- As with everything in the city, the station is gone when the game restarts.

## Approaches

1. **The station is its own object in orbit, and the spaceport flies the plane** (chosen). Rules for docks, beds and losses live in plain classes that can be tested without a scene.
2. The station is a building. It would bring health, fire, workers and land rules that make no sense in orbit.
3. The station is a special satellite. Least code, but satellites move and are counted, and the station does neither.

## How it is built

- `StationPlan` (new, plain, beside `SiloSlots`): core, docks, sections on the way, beds, and which part a hit takes.
- `SpaceStation` (new, `Districts/`): draws the parts, holds position and visitors, answers meteor hits.
- `RocketFlight`: gets a destination, either the satellite height or a dock.
- `OrbitFleet`: a launch carries a load, and arrival makes a satellite or a part of the station. `Bonus` includes the station.
- `SiloSlots`: a third part, `SpaceplanePad`, and one operation that replaces an empty rocket pad in its slot. Filled slots are otherwise still permanent.
- `Spaceport` (new, one per spaceplane pad): boarding, timing, the flight and capsules. Only it ends a `SpaceTrip`, through one release that is safe to call twice, because a citizen who has fainted doesn't run their own actions. It counts people on the way from their current action, since a talk or a stun can replace it.
- `BoardPlane` (new, a `BuildingVisit`): walking and waiting, so alarms and closures already work. `SpaceTrip` (new, a `CitizenAction`): being away, hidden with colliders off as in `SeekShelter`. `BoardPlane` is stopped before `SpaceTrip` starts, and the trip doesn't name the silo as its target; otherwise a destroyed silo would end the trip and leave the citizen hidden.
- `Building`: losing a home reaches people on a `SpaceTrip` as well as people in shelters.
- `PersonMood`: a timed boost, added after the limit of 100.
- `BuildingActionProvider`, `OrbitMenu`: load choice, facility, texts. The orbit panel holds three buttons, so it shows **Satellite**, **Wing** and **Find station**, and **Wing** swaps in the three wings. Tapping the sky goes back, which is new. The open silo menu refreshes when a part docks or is lost. The text "Every silo is full of missiles" must also cover spaceplane pads.

## Art

Flat grey, white and red like the silo and rocket: a core with four docks, one picture per wing, the spaceplane upright on its pad, one pad picture that fits either bay, and a capsule. Wings sit left, right, above and below the core.

```
          [garden]
[habitat]==(core)==[habitat]
          [shield]
```

## Checks

- Edit Mode: one core, four docks including sections on the way, beds, order of loss, replacing only an empty pad.
- Play Mode: loads charge nothing extra; launch from the far side docks in time; the satellite limit doesn't block the station; each row of the table above; two planes never share one wing; seats never overbooked, also after a stun; a passenger who faints comes home; a silo destroyed while its plane is away leaves nobody hidden; city bonus capped at 12 and gone after undocking; the boost shows above 100, ends and never stacks; no citizen stays hidden after any interruption.
- Existing silo, rocket, shelter and district tests still pass.
- Screenshots: core, each wing, a full station in the orbit view, both spaceplane pads, liftoff, landing, all menus.

## Left out

Other disasters in orbit, a view inside the station, more wing types, ticket prices, choosing who travels, the airport, save data.

## To find out by playing

- Is a core worth 3 points before anyone can visit?
- Do players notice the happier citizens?
- Are trips frequent enough to feel alive?

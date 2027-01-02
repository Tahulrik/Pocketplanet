# Waiting rooms

Asked for by Ulrik on 2026-12-31: "Airports, harbors, subways etc. Need a room on the building that is the waiting hub, where a limited number of citizens can wait. If no more spaces are available citizens will be blocked from travel or seek other means."

## Decided by Ulrik

- A room holds two full loads: subway 12, airport 10, harbor 8. Upgrades can add places later.
- The same rule for everyone. A full room stops fire crews, police and medics too.
- The hall is seen in the building's Inside view, not from the street.

## My calls

- **A place is taken at the door**, not when someone sets out. From far away a full room only counts as a longer wait, as today, because it empties at every departure.
- **Who counts:** everyone on the way in or waiting there. A medic with a patient needs two places. People who arrive and walk out don't count.
- **Turned away is not the same as "no way there".** Today "no way there" removes robbers and mafia from the game and puts crews straight back at their station. That must not happen because a room is full.
- At a full door everyone first looks for another way: another station, a harbor, an airport or on foot. They leave out rooms that turned them away in the last 15 seconds.
- With no other way:
  - **Residents** drop the errand and stay on their own land for 20 seconds, then may try again. They keep their job and home.
  - **Crews and criminals** wait outside the door and step in as soon as there is room. Nobody is moved or removed. A medic keeps the patient.
- People waiting outside stand on the street, can be tapped, and react to alarms as usual.
- The queue on the quay and apron goes, because waiting people are in the hall. The subway platform stays as it is: it is that station seen from the underground.
- **Info** shows "7 / 12 waiting", or "Full".

## How it fits together

- `TransitSettings.WaitingPlaces` = 2 × `Windows`. `TransitStop.Occupied` sums the sizes of trips from that stop that are on the stairs in or waiting. `TransitNetwork.HasRoom(stop, size)`. `Begin` returns null when there is no room.
- `Traveller` asks `HasRoom` with the size of the whole party just before it boards. `ITransitCarrier.Board` keeps its bool, where false still means the trip is gone. So `Districts/Routes` needs no change.
- `WaitingRoom` is a plain class with `Places`, `Taken` and `HasRoom(size)`. Each `TransitStop` has one. The spaceport, which has no stops, can use it on its own.
- `AddStop` takes an optional number of places, for upgrades later.
- `TravelPlanner.Plan` takes the stops to leave out as the first boarding stop. Later legs may still use them.
- `Traveller` keeps the refusals and their times. On `Full` it notes the stop and plans again. Without a way it sets `TurnedAway`. A person who waits keeps that plan and tries the same door every half second until they get in, the goal changes or the stop closes.
- `CitizenAction.OnTurnedAway()`: by default `StopAction` and `Travel.StayLocal(20)`. `PublicServantAction`, `RobberAction` and `MafiaAction` override it to wait. `MoveToTarget` calls it instead of `OnUnreachable` when `Travel.TurnedAway`.
- `Reach.CanReach` is false overseas while someone stays local. `Reach.Connected` is unchanged, so jobs, homes and rehousing don't react to a rush.
- The spaceplane has its own boarding (`BoardPlane`). It should use the same room size and the same hall. Its session does that.

## The hall

- `WorkplaceRooms` gets a "Waiting hall" for `SubwayStation` and `Terminal`, with new art `Hall`, so the building gets **Inside** in its menu and opens on double tap.
- `Household` shows at most four people per page from `PeopleInside`. Waiting people are not in `PeopleInside`, because that list decides who is hurt or thrown out. A new `Building.Occupants` (default `PeopleInside`) is overridden by the stations with the people waiting there. The hall shows all of them at once on benches, up to 12, with empty places visible.

## Tests

- Edit Mode: a full stop refuses and accepts again after a departure; a party of two needs two places; people arriving don't count; the planner leaves out refused stops and still finds another way; transfers still use them.
- Play Mode: a resident turned away does something at home and keeps the job; a fire crew and a robber at a full door wait, still exist and get in after the departure; a medic keeps the patient; closing the station while someone waits outside frees them.

## Risks

- Crews can be late because of shoppers. Ulrik chose this.
- Residents overseas for long, when every room stays full. They live on where they are. Nobody gets stuck, because every departure frees places.

## Who builds what

This session: the shared rule, the hall and the subway. "Ski resort, airport, factory buildings": the harbor and airport halls, and removing the queue outside, after the rule is in.

## Changed after the review (2026-12-31)

These replace the points above where they differ.

- A stop that refused someone can't be boarded on any leg of that trip. Otherwise people ride in circles back to the same full door.
- Refusals last for the whole trip instead of 15 seconds, so people don't swing between two full doors.
- Waiting is worked out again every half second. A target that moves, a new station or a closed line is noticed at once. When no way is left at all, today's rule for "no way there" applies, so robbers disappear and crews report back.
- People outside stand in line, first come first served. Otherwise a pair could be overtaken forever.
- A crew stuck outside doesn't count as answering a call for stations on the other side. It drops the job when one of those takes it.
- The hall can't be upgraded yet and offers no upgrade.

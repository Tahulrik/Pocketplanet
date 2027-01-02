# The first train

Step 2 of [getting around](2026-12-31-getting-around-notes.md). Built together with step 1, [no walking on water](2026-12-31-blocked-sea-design.md). Status: settled with Ulrik on 2026-12-31. Not built. [Build plan](../plans/2026-12-31-sea-and-first-train.md). Concept: [subway](../previews/subway-concept.html).

## Intent

Once nobody walks on water, the train is what joins the continents. It should be worth watching: you see who goes down, who waits and who sits in which window.

## Decided by Ulrik

- Trains, ships and planes run on a fixed timer. They leave on time without passengers, and a full one still waits for the timer.
- One window holds one citizen. A carriage starts with three. Carriages will be upgradable later.
- You can see who occupies each window.
- One rule for everyone: citizens, criminals and emergency crews ride.
- Stations join by themselves. Each new station links to its neighbours; there is nothing to choose.

## Behaviour

- People ride when the sea is in the way, or when it is quicker than walking. The timer counts as waiting time.
- They walk to a station, take the stairs, queue on the platform, ride and come up at the other end.
- First come, first served. Whoever doesn't fit waits for the next departure.
- Two stations share one tunnel, the shorter way round, and trains shuttle back and forth. From three stations on, the tunnels close into a loop around the planet.
- A new station between two others splits their tunnel. Removing one joins its neighbours again.
- During a meteor or Blockzilla alarm or a drill, citizens on a train get off at the next station and look for shelter there. Crews keep going. A fire doesn't stop the trains: otherwise one distant fire would halt all travel until it burned out.
- A burning station stays open, so the crew sent to save it can still arrive.
- Someone whose home disappears during the ride survives, like people in a bunker. They take a free home they can reach.
- A new station also brings help to emergencies that were out of reach until then.
- If a station closes or disappears, a train on its way finishes at the next open station. People on that platform come up to the street.
- Someone cut off from home lives on where they are: they shop and stroll there and go home once a route opens.

## My calls

- **All three continents.** Two stations would leave one continent cut off, so the first version allows any number of stations. This brings simple station building forward from step 3.
- **Station:** an ordinary building card, 3 points like a bunker. Tunnels are free for now. Real prices come in step 3.
- **Two trains of two carriages**, circling in opposite directions once there is a loop. In the concept, one train was barely better than walking.
- **Timer:** 6 seconds at each stop, shown as a countdown on the platform. To be tuned by playing.
- **No power needed** in this version, so an outage can't cut a continent off.
- **Someone being carried or arrested needs a window too.** The pair waits until two are free.
- **A deeper view:** pulling down again from the bunkers shows the platforms and trains.

## Approaches: how stations connect

1. **Every new station joins its neighbours by itself** (Ulrik's pick). Nothing to learn and no way to get it wrong. You shape the network by where you put stations.
2. Tap a station and dig east or west. More say, one more menu.
3. Pick two stations by hand underground. The other station is usually an ocean away and off screen.

## How it gets made

- **Shared by trains, ships and planes:** a route with stops, a timetable that decides departures, and a vehicle with a list of windows. The count is data, never a fixed three. Only trains are built now.
- **`Reach`** from step 1 asks the routes which places are joined.
- **One trip per person.** `CitizenAction.MoveToTarget` hands over to the trip when a ride is needed, so errands, crimes and call-outs all ride without each action knowing about trains.
- **Riders count as indoors** (`inBuilding`), so they can't be robbed, talked to or hit from the street. Their own action pauses during the ride and the subway moves them, so someone who faints on board still arrives.
- **Space:** a station takes surface land, a stairwell through the bunker band. Platforms and tunnels are drawn deeper, below the bunkers, so the two never compete for room.
- **Faces in windows** reuse the citizen drawing from the bunkers (`CitizenPortrait`).

## Checks

- Edit Mode: departures with empty, part-full and full trains; queue order; routes across arc zero and as a loop; reach with zero, one and all links.
- Play Mode: an errand, a fire, an arrest and a medic call across the sea; more people than windows; an alarm, a demolished station and a closed station mid-ride; ten minutes at high speed with nobody stuck, lost or in the sea.
- Watch it: every rider seen going down appears in one window and comes up again.

## Left out

Prices, upgrades, more carriages, damage to tunnels, final art, ships, planes.

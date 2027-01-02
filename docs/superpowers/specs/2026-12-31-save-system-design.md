# Save system

Ulrik: "Also start a save system. There should only ever be one save file, this is 100% intended as a mobile game"

## What the player gets

- The city saves and loads by itself. No slots, no save menu, no question at the start.
- There is one save file. Starting the game continues the city exactly there. Without a save the Main scene's starting town appears, as now.
- A phone can close the game at any moment, so nothing waits for a proper quit.

## Rules

- **When it saves:** when the app goes to the background or quits, every 30 seconds, and within 2 seconds after points are earned or spent, a building is finished or lost, or a budget day is applied. Never while a save is still loading, and never after leaving the scene.
- **Time away:** the game is paused while it is closed (Ulrik). Building work, fuel, shifts, hunger and moods go on where they stopped.
- **The opening:** when the game opens it finds the transactions since last time. The balance and the mood are right at once. After 3 seconds the points arrive, then one event every 4 seconds, while the player looks at the city (Ulrik: staggered, quickly after a short delay). What has not happened yet is saved, so closing the game halfway neither repeats nor loses an event.
- **Missed days (confirmed by Ulrik):** every real day is one bank day. All of them count for balance, mood and points. Events keep coming until every missed day is caught up, also in the next game when it is closed halfway. At most one of them is a robber or meteor, the newest. The points arrive as one sum, and what does not fit in the vaults is lost, as in play.
- **A budget day counts once.** The save holds the real date of the last bank day. On the same date nothing new happens. If that date is more than a day ahead of the phone (the clock was wrong), today becomes the new last date without paying, so the player is never locked out for long. A new city begins with the first bank day.
- **What is under way:** paid work continues with the progress it had. Rockets on their way up arrive. A burning building still burns. What is being built on a bridge is finished. A repair continues.
- **What is gone after loading:** monsters, meteors, missiles, criminals, emergency crews on the road (stations recruit crews when needed), vehicles in motion. Their timetables start again. Closing the game therefore also escapes a meteor or robber that was on its way. Patients stand at the hospital's door as the residents they are, and whoever had fainted has come round.
- **Cheats stay out:** God mode, staff-free buildings and fixed happiness are never written. A simulated bank day ends saving until the game starts again. Points under Unlimited funds are written as the real points. Under a fixed wealth the real wealth of each building is remembered and written. The keyboard cheats exist only in the editor and development builds. Things bought while cheating stay, they are part of that city.

## Structure

New folder `Assets/Scripts/Saving`. `docs/saving.md` explains how to add something to the save.

- `SavedValues`: a bag of named values (text, number, yes/no, list of numbers), culture-invariant, exact floats. Reading a missing name gives a default. This is what makes old saves loadable after an update: a new value simply has a default, a removed one is ignored.
- `SavedCity`: version and named sections. A section has one `SavedValues` and a list of `SavedValues` records. Written with `JsonUtility`. The version is there for the first change a default can't handle.
- `CityFile`: reads and writes the one file `city.json` in `Application.persistentDataPath`. It writes `city.json.new`, flushes, then `File.Replace` with `city.json.old` as the backup. Reading falls back to the backup when the file is missing or broken. The backup is internal, not a second save.
- `ISavedPart`: one per system. `Place` puts its things into the world, `Restore` gives them their state after they have run a frame. Adding a system means one class and one line in `CityArchive`. A missing section loads nothing.
- `SavedLinks`: gives buildings, sites and residents numbers, so others can refer to them.
- `PlotReservations`: gives every building and site its exact old plot first, and only then finds new land for what no longer fits.
- `CityLoad`: one go at loading. A record that fails is logged and skipped.
- `CitySaver` (component on `GameHandler`): reads the file in `Awake`, removes the scene's starting buildings when there is a city, loads it, then saves by the rules above. `CitySaver.IsLoading` is what others wait for.
- `CityWriter`: writes on a worker, one city at a time. On pause and quit it waits and writes at once.
- `SaveLocation`: decides whether this game is saved and where.

### Parts, in loading order

1. **Points**: `gamePoints`.
2. **Buildings** (surface): prefab name, row, exact range, on mountain, deep foundation. Then per building `Building.Save/Load(SavedValues)`, virtual and extended by the types: health, extra max health over the prefab, losses per room, wealth and its goal, room levels and room work, repair, fire, abandoned. Home: populated. Service: money, stock. Store: branch and commitment as a path from the root ("Market/Car plaza", as the name occurs twice), conversion. Station: core, modules, work. Silo: core, parts, rocket progress, spaceplane pads. Resort: level. Factory: product. Bridge: walkway, look, work.
3. **Construction sites**: prefab name, place, progress, upgrade or new, inherited rooms and wealth, bridge look.
4. **Underground**: bunkers (arc, health, bunks, stores), tunnels (two bunkers, open), vaults, generators (fuel).
5. **Orbit**: satellites, the station's arc and its parts in order of arrival.
6. **Budget day**: last real date, outcome text, points and events that have not arrived yet. Applied by `BankEventHandler`, which waits for `IsLoading`.
7. **Citizens**: civilians only. Name, gender, bonus type, looks, arc, home, awaited site when homeless, health, money, happiness and what is left of each passing mood, hunger, car, rest, errands, job (workplace, worker or relief, time worked, extra shifts).

Subway, harbor, airport, utilities, bunker entrance network, trees, gold and city mood are derived from the above and rebuild themselves.

### Loading a building

Buildings are placed in the first frame: instantiate, `PlanetOccupant.Settle` with the saved range, `populated` set so that no new family moves in. `Start` sets full health, so state is applied one frame later: type and layout first (level, branch, core), then room levels by repeating the upgrades one by one (so every benefit is applied by the code that already does it), then max health, health, losses, then work, repair, fire and abandonment last.

If the terrain under a building is another than it was, because an update changed the planet, or if its plot is taken, the building goes to the nearest valid place, and anywhere at last.

Residents stand where they were. Someone on a ride stands where they would have got off. Those at work or at home go back inside. Looks are written per layer as sprite name, colour and whether it shows. A look whose sprite no longer exists is generated anew.

### When something goes wrong

Each record loads on its own. A record that fails is logged and skipped. When anything failed, the file as it was is first kept as `city.json.failed` before the next save replaces it, so a bug never silently destroys a city. A save that throws leaves the previous file untouched.

### Tests and the editor

- Tests load Main.unity for every PlayMode test, so saving is off during test runs (`ITestRunCallback`, as `StaffingOffDuringTests`) and in batch mode.
- Several Claude sessions start Play Mode in the open editor from the command line and expect the starting town. In the editor saving works only when the editor window has the focus as Play starts, which is the case when Ulrik presses Play. A menu item under Pocket Planet turns it off, another deletes the saved city.
- `-simulateDay` starts without saving.

## Cost

Measured in the editor with 44 buildings and 51 residents: 4 to 6 ms to collect the city on the main thread, 97 KB. Writing happens on a worker. The final write on pause or quit took 41 to 48 ms including the collecting. A phone is not measured yet. The profiler marker is `Collect the city to save`.

## Tests to write

EditMode is not possible for Assembly-CSharp types, so PlayMode by reflection: values survive a round trip with a Danish culture; a broken file falls back to the backup; points under unlimited funds; one city with every kind of building saved, loaded in a fresh scene and compared (levels, rooms, health, wealth, work, bunkers, tunnels, vaults, fuel, residents, homes, jobs, money); a missing section and an unknown prefab don't stop the rest; the same day counts once and every missed day is read; news arrive one after another; starting buildings don't come back; a save from a different seed still places every building; no new family moves into a loaded home.

## Not included

Cloud saves, several devices, protection against editing the file, a way to start over inside the game.

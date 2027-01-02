# Jobs, shifts and wages

Status: rules decided by Ulrik on 2026-12-31. Entries marked *default* are choices made while building, to be judged by playing. Uniforms are built. Poor citizens turning to robbery, the wealthy mafia and white collar crime come later.

## Decided by Ulrik

- Police officer, medic and firefighter are jobs of ordinary citizens. They keep their own face and wear the uniform on the job.
- Shops and similar buildings need an employee to be open. A sign hangs on the door when nobody is there to work.
- A worker is occupied for a full day. Then someone else takes over, so the building is always staffed. With nobody to take over, the worker stays and gets unhappier.
- People must be able to get to work. Whoever no longer can, for example because a subway station is gone, loses the job.
- Distance doesn't matter for a job. Ulrik on 2027-01-02: "Job distance should not be calculated, as long as they can reach it." Work on a higher level comes first.
- Better upgraded buildings give their workers more wealth.
- A shop is closed without an active factory for its goods in range. Its worker earns nothing meanwhile. Factories are planned, not built.

## Behaviour

- Employers: shops, restaurants and banks with one post, emergency stations with `MaxWorkers` posts. *Default:* power and water plants, silos, subway stations, terminals and resorts run without staff. An unstaffed plant would black out the homes that its workers come from.
- *Default:* a work day is 180 seconds. Each extra shift costs 10 happiness, up to 30. It ends when they are relieved. After work someone rests 60 seconds before the next job.
- Once a shift is over, a rested jobless citizen is hired as relief and walks or rides in. The old worker leaves when the relief arrives. If nobody can be found, the extra shift begins at once, and the search goes on. Open posts are filled before tired workers are relieved. Otherwise one spare citizen would only ever replace others.
- **Emergency stations come first for free citizens.** Ulrik on 2027-01-02: "Emergency stations should be prioritized, but workers shouldnt move there if they already have a job elsewhere. That will be up to the player to figure out and balance". Their open posts are filled before those of ordinary workplaces, whatever the level. Only the player's First slots elsewhere, the city's last plants, and work that somebody's home needs (see [wealth levels](2027-01-01-wealth-levels-design.md)) come before them. In a fully employed city a new station stays empty until the player moves somebody. Somebody resting between shifts has a job too, so a station only takes them in a First slot or once their workplace is gone or closed to them. *Default:* a station's worker only leaves for a better job if their home needs it.
- *Default:* a worker nobody relieves moves to an open post on a higher level, but never to an emergency station, unless the player made that slot First. The last worker of a place only leaves for one that has nobody yet, or the extra hands of a better shop would close the others.
- Hiring takes the open post with the highest priority, then emergency stations, then the highest level, and the first jobless citizen with a way to get there.
- *Default:* pay is 20 money per shift, 40 at an emergency station, plus half of that for each upgrade step. Steps: shop branches, room levels above the first, a station's core upgrade. It is paid continuously while the building does business and comes from the city, not from the till. Building wealth is not an upgrade the player buys, so it doesn't count.
- The job is lost when the building is gone, abandoned, or unreachable for 30 seconds from where the worker is. Someone who is cut off from home while at work keeps the job and can afterwards only find work on that side. Existing connections decide, not a temporary traffic stop.
- A worker keeps the post while fainted, in hospital or in a shelter. The post is empty meanwhile.
- Hungry workers eat before they go in, if food is for sale. At the start of an extra shift they may step out to eat.
- Nobody can chat with, rob or extort someone at work, and people on their way to work don't stop to chat.
- A homeless worker steps outside between shifts, so that rehousing can reach them.
- A closed shop can still be upgraded, repaired and robbed. Only customers are turned away.
- Station workers stay during an alarm and when their own station burns. Shop workers go to the shelter.

## Structure (`Scripts/Citizens/Jobs`)

- `LabourMarket`: component on `GameHandler`, ticks twice a second. Drops lost jobs, pays, hands over shifts and makes at most one new hire. Employers come from `CityFinances.Services` and the list of stations. `StaffNeeded` switches the whole system off, for the debug menu and tests of other systems. Off means every employer counts as staffed and stations make their own crew, as before.
- `Staff`: the posts of one building, held by `Building.Staff`, null for buildings that employ nobody. `Building.Posts` says how many.
- `JobPost`: worker, relief, seconds worked, extra shifts. `Citizen_Civilian.Job` points back to it, for a relief too.
- `WorkVisit`: a `BuildingVisit` without a time limit. `Citizen_Civilian.GetNewTask` starts it after errands. `BuildingVisit` gets a virtual `CanStay`, today's check by default.
- `JobRules`: all numbers.
- `GoodsSupply`: shops ask it whether their goods are covered. The [factory](2026-12-31-factory-design.md) registers as `IGoodsSource`. *Default:* a kind of goods needs a factory only while some factory makes it, running or not. Applied strictly, every shop would close until the city has a factory for each kind. `Required` switches to the strict rule.
- `Building_Normal_Service.Trading`: `Open`, staffed and supplied. Customers use it. `Open` keeps its meaning for upgrades and budget events.
- `VacancySign`: the sign on the door, placed from `FacadeMap.Door`.

## Station crews

- Crew actions, dispatch, the subway and the hospital all rely on the separate `Citizen_PublicServant` component. A resident on duty therefore stays in the station as a `Citizen_Civilian`. When a call comes, the station's crew member takes on their face and uniform and goes out in their place, and the resident is taken off the list of people inside until the crew member is back.
- `CrewRoster` pairs residents with crew members. The same crew member is used again for the next call, by whoever is on duty then. If the resident left early, for example in a blackout, the crew member finishes the call first.
- A relief takes over only when the worker's crew member is back.
- `HasFreeCrew`: operational and a resident on duty who is not out. `TakeCrewMember` stays the way to get one. Dispatch does not change.
- Limit: someone injured who gets to work before the medic reaches them is not treated until they leave.
- Limit: an injury on a call belongs to the crew member and doesn't follow the resident home.

## Known consequences

- The starting city has two residents, one shop and one bank. Both work, nobody relieves them, and nobody is left to shop until more homes are built. Open for Ulrik.
- A new station does nothing until someone has arrived.
- Overtime (30) and hunger (15) add up, so a city that is short of people gets gloomy.
- An unstaffed building still supports the wealth of its neighbours.

## Costs

Up to 100 citizens and about 30 posts. A tick compares jobless citizens with open posts. Both are only high together right after many buildings are placed. Connection checks are a lookup of land groups. The travel planner is not used. Each place is looked up once per tick.

## The starting city

Main starts with four small homes, so four residents share two workplaces. With two residents both worked without relief and the mood fell to 10 in ten minutes; with four it stays at 40.

## Power and water plants

Ulrik, 2027-01-01: "please make sure that water and power supply buildings requires workers to actually function".

- Each plant has one post and supplies the city while its worker is there. It hangs the same sign as a shop when nobody is.
- *Default:* a plant **runs on for 90 seconds** without anybody (`JobRules.UnattendedSeconds`), refilled as soon as someone is at work. That covers the walk to work in a new or loaded city and a meal. It is saved and doesn't count down while a city loads. The info text says how long is left.
- Plants in saves from before this rule run without limit until their first worker arrives, so an old city whose plant nobody can reach stays lit.
- `Building.AdmitsStaff` decides who may work somewhere: `IsOperational` for all, `Ready` for a plant, or a dark plant could never take its worker back. Plant workers stay on duty in alarms, like station crews.
- **The city's only working plant of a kind comes first** (`Building.IsVital`, `VitalPosts`). Its open post is filled before all others, also by someone who is resting or injured, and if no jobless citizen can get there, by someone from another job that isn't vital. Once it has stopped, a worker who can't come (fainted, sheltering, trains stopped) is replaced. Its worker doesn't leave for a better paid job and doesn't go overseas for a meal.
- Pay is 40 per shift, like a station. Spare plants compete as ordinary workplaces.
- New homes only got residents once they had power and water. Without people that would never come back, so residents also move in when the plants stand and only lack workers.
- A plant nobody can reach stays dark until the player connects it or builds another. The readout on the main screen says "Plants need staff".
- Watched in the game: with four residents and four workplaces the power never failed, but everybody was overworked after one shift (mood 30). With six residents the mood held at 40 for 15 minutes. A dark, empty city came back 10 seconds after new homes. A saved city with everybody employed elsewhere staffed both plants within 40 seconds.

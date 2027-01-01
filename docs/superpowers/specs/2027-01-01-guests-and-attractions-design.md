# Special guests and attractions

Ulrik: "I would want hotels/resorts to also be able to have a room type, that is for 'guests' that can spawn in for a while. These special characters will provide various different benefits depending on who they are. Events could spawn in a bad one like the trump character. Special characters will require Casinos, or other attractions that can spawn through random events. I would imagine a zoo, a theme park, or various different 'wonders', we could always add more. Each visit to one extends their time in the city, leading to more benefits. They will disappear once out of frame again when their time is up. They will not give any more benefits if the player follows them during this time."

**Changed while building**, after Ulrik's comments. [The page on guests](../../guests-and-attractions.md) tells how it works now.

- The ninja teleports to every crime instead of foiling one before it starts.
- Tronald Dump also takes money from people, and it leaves with him.
- Doctor Who comes through an event of his own in a time machine, which is his home and can be sent away. He turns back time when a building is destroyed instead of waking people sooner.
- The theme park has three levels. Offices and a clean factory were added.
- The triggers are in the events menu in god mode, not in the debug menu.

## Guest suites

- A resort room with `RoomBenefit.Guests` ("Guest rooms" from the hotel on, "Suites" in the grand hotel) can be turned into a **guest suite** from its room panel: 10 points, timed like a room upgrade, for good. It stays in the same place behind the same windows, so the front doesn't change.
- A suite holds one special guest. The room's own beds no longer count for residents (4 fewer places, and its bed upgrades no longer count), and it can't be upgraded any more. `GuestPlaces` is worked out from the rooms that are no suite. Residents and special guests are counted apart, and residents never get a place in a suite. The flag and the progress of the conversion are saved per room, apart from the room's level.
- A lodge has no such room, a hotel can have one suite and a grand hotel two.

## Who comes

`GuestProfile` is data: the keys (Ninja has three, Doctor Who four; if one of them lives here or visits, none of them comes) of the character's picture, what they do for the city, which attraction they require (or none), text. `GuestBook` lists them.

| Guest | Requires | While their time lasts |
|---|---|---|
| Ninja (exists) | nothing | Foils the next crime that would have come by itself, and one more for each attraction visited. Crimes still to be foiled are kept after the visit, 3 at most |
| Doctor Who (exists) | nothing | Fainted people wake up twice as fast |
| Stella Nova, singer (new) | theme park | Every resident +6 happiness |
| Goldie Penny, investor (new) | casino | Gives 1 point when arriving and 2 for each attraction visited, outside the daily limit |
| Professor Bolt, engineer (new) | star observatory | The most damaged building mends 1 health a second, never one on fire |
| Fern Wilder, naturalist (new) | zoo or garden pyramid | Every resident +4 happiness, factories and plants bother homes half as much |
| Tronald Dump (exists) | nothing | Bad: every resident −6 happiness |

New characters are original drawings with a new `SpecialType` at the end of the list, so they never become residents. A guest is made by key and isn't counted among the bonus residents. The same effect from two guests doesn't add up, the strongest good and the strongest bad one count.

## Coming and going

- The clock of `BuildingArrival` rolls for buildings first and then for guests, and stops after one success, so two notices never cover each other. A guest comes with a chance of 1 in 4 a check, when a working resort has a free suite. It picks at random from those whose attraction works and can be reached from the resort, and who neither visit nor live in the city. One in six arrivals is the bad guest. `ArrivalNotice` tells it. Switched off in tests, and a debug menu row in god mode.
- `Citizen_Guest : CitizenBehaviour`, not a `Citizen_Civilian`: no home, job, needs or shopping. Guests don't count as population, city money or towards the 100 people limit, and the room inspector shows no mood for them. They take shelter like residents. Leaving a building is tidied up in the base class.
- **Stay:** 4 minutes of play. The guest sleeps in the suite, strolls, and goes to each working attraction they can reach. Every finished visit adds 90 seconds, each attraction once per stay, so a stay always ends.
- **Time up:** benefits stop at once and the suite is free. The guest keeps strolling, and disappears as soon as they are outside the camera's view. Somebody who is followed, also in the overview or aboard a train, or whose building is being looked into, stays and gives nothing. Otherwise a guest inside a building disappears at once. With two guests already leaving, no new one comes.
- A guest can be hurt and can faint like everybody else. Fainted, their clock goes on. Losing the resort or the suite ends the stay.

`CityGuests` on the game handler holds who is here and answers `Happiness`, `FoilsCrime()`, `WakingRate`, `NuisanceShare`, worked out only when a guest comes, goes or is loaded. The systems ask it: `PersonMood` (also for the nuisance share, so placement forecasts stay as they are), `CrimeEvents.Start` (never the event card), `CitizenStats`. They never know who the guests are.

## Attractions

`AttractionBuilding : Building, ILandmark, IComesByItself` with a kind: casino, zoo, theme park, garden pyramid, star observatory. Third `ArrivalGroup`, about every 12 minutes. They need power and water, no worker, are worth no points and have no levels. `AttractionVisit : BuildingVisit` lasts 20 seconds. Each has something that moves (`PictureLoop`). Their rooms follow the common room measurements that "Rebuild shops and homes around plot sizes" is writing down.

## Saving

`GuestsPart`: key, suite (resort and room), seconds left, attractions already visited. After loading the guest is in the suite. Somebody whose time was up is not saved. A suite is saved with the resort's rooms.

## Tests (written, not run)

A suite takes one guest and frees up afterwards; a required attraction decides who can come; a visit extends the stay once; benefits end with the time although the guest is still in view; the guest is gone once out of view; the bad guest lowers happiness; save and load.

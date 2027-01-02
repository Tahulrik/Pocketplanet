# Guests and attractions

Special guests visit the city for a while, and the city gets something out of it. The code is in `Scripts/Guests/`, `Scripts/Buildings/Attractions/` and `Citizen_Guest`.

- **Every attraction needs one worker.** Without one it takes no visitors, after 90 seconds for a meal or a change of shift. The worker and the visitors are in its rooms, where they can be tapped, and the work slot is in the room's pop-up like everywhere else.
- **The circus** has an event of its own. It gives twice the fun, takes visitors for 10 minutes of play, lets its worker go, and is gone once it is empty, all its artists are gone and nobody is looking. It brings six artists (`GuestProfile.IsTroupe`) who live in its dressing room. Each goes their own way, makes eight people 3 happier, and then goes back to the tent for good (`MostMeetings`).
- **A suite** is a hotel room turned into a room for one guest or a pair: 10 points, one minute of work, four beds less for tourists. Tap a guest room inside the resort to convert it. The small resort has none to convert.
- **A guest** stays 4 minutes. Each attraction they see adds 90 seconds once, with extra time at larger or upgraded attractions. When their time is up the benefit ends at once, and they vanish when nobody looks at or follows them. Following them doesn't make it last longer.
- **What guests do all day** (`Citizen_Guest.Plan`): between walks they do their own deed for a person or building they come across, see an attraction, drop in at a home or shop (`CityVisit`), or rest. Whatever isn't possible is skipped.
- **Happiness is given once** to each person they meet (`Meeting`, `PersonMood.Enjoy`) as a buff that stays when they leave. What a bad guest costs is a bad event (`PersonMood.Suffer`).
- **Who brings a building** (`GuestProfile.Home`: the time machine and the circus) lives in it. It is no home for residents, and a guest can't be moved or given a job. When their time is up they go back in and are gone.
- **Attractions** come [by themselves](arrivals.md): casino, zoo, theme park, garden pyramid and star observatory. The zoo, theme park and casino grow to level 3 (`GrowingAttraction`). The casino gets more floors and then golden towers, fountains and a roulette wheel. Whatever stands only at one level has a `LevelPart`. Some guests only come when the attraction they like is there.

| Guest | Benefit | Comes for |
| --- | --- | --- |
| Ninja | Teleports to every crime and sends the criminal away | |
| Stella | 6 happiness for each person she meets | Theme park |
| Goldie | 1 point on arrival, 2 at each attraction | Casino |
| Bolt | Walks to the nearest damaged building and mends it | Star observatory |
| Fern | 4 happiness for each person she meets, and factories and plants bother half as much | Zoo or garden pyramid |
| The Greatest business president (key `Tronald Dump`, never shown) | Bad: uses "The state of the art of the deal" to buy every business he drops in at, which a notice tells: shops, restaurants, offices, factories, hotels and attractions, but not the circus. Two minutes later (`BusinessSale`) it loses a level for good, and one on its first level or without levels is abandoned. A hotel loses the two rooms of that level, and a guest whose suite was there leaves. A park loses what stood on the slots that are gone. Its workers are then less wealthy, and so are their homes | |
| Archie Beam | Upgrades cost a fifth less | Garden pyramid or star observatory |
| Pip Longway | 5 happiness for each person he meets, volcanoes stay quiet, walks from shore to shore | Anything |
| Baroness Monologue | Explains her plan: the next attack of a bank day is called off. One more for each attraction, at most three waiting, and they stay after she has left | Casino |
| Player One | Smashes pots in homes: 1 point for each of five homes | Theme park |
| The old team | 1 point every 90 seconds and 1 at each attraction. Each of the six can come by themselves | Anything |
| King Pingu and Queen Kanguu | 4 happiness for each person they meet. The next building they drop in at gets a level wealthier, and one more for each attraction | Anything |
| Doctor Who | 3 happiness for each of at most eight people he meets. Turns back time: the next building that is destroyed stands again at full health. One more for each attraction, at most three waiting | Own event |

- Two guests with the same benefit don't add up.
- **Doctor Who** needs no hotel. The time machine fades in where there is space and is the guest's home. It can't be damaged, needs no power or water, and "Send away" in its menu ends the visit at once. It fades out when the visit is over and nobody is looking.
- Only damage is turned back. What the player demolishes stays demolished.
- **Residents** visit attractions in their time off (`AttractionTrip`), at most 12 in one, and are a little happier afterwards.
- **Inside or outside:** in the parks (theme park and zoo) people are seen outdoors. Everywhere else they stay in the rooms, whose pictures come from `AgentScripts/make-attraction-rooms.py`. `AgentScripts/AttractionInsideCheck.cs` looks into each of them.
- **A pair** (`GuestProfile.IsPair`) shares one `GuestStay`, so their time, the sights they saw and the moment they leave are the same. The first of them decides where to go and the other follows (`WalkAlong`).
- **Rides:** `AttractionCrowd` shows whoever is inside on a `Ride`: `BigWheel`, `Coaster`, or `Stroll` for places to walk to and look from. `MakeArrivals` puts them on the prefabs. `AgentScripts/RideCheck.cs` takes pictures of them.
- Guests can't give points while the vaults are full.
- A new guest is a line in `GuestProfile` and a picture in `Resources/CitizenParts/Special`.
- Saved are the guests whose time is not up, their room, the attractions they saw and the waiting rewinds and foiled attacks (`GuestsPart`).
- In god mode the events menu brings a guest or the time machine at once.

## Outdoor parks

Entering a zoo or theme park opens its grounds. **Rooms** switches to the cutaway and the people list. Only residents actually visiting the park appear on the paths. The circus has its own visiting troupe, so the tent artwork contains no performers.

- Each park has eight choices. It starts with two occupied plots and grows to four and then six. The zoo starts with giraffes and elephants. The theme park starts with a Ferris wheel and a carousel.
- The first expansion adds penguins if the zoo does not have them yet, or a rollercoaster for the theme park. The second expansion adds a loop to the city track when the rollercoaster is featured.
- Tap an open plot to build or an occupied one to upgrade or replace it. A new exhibit costs 6 points and starts at rank 1. Replacing an exhibit resets its rank. Ranks 2 and 3 cost 8 and 12 points. Each rank beyond the starting pair adds 0.05 appeal, worth 4.5 extra seconds on a special guest's first visit. Resident happiness is four times total appeal, rounded.
- Stars mark the first two plots at level 1 and the first three thereafter. **Show outside** swaps an exhibit and its rank with a starred plot for free. The wheel and coaster take riders on the city front when featured.
- `ParkPlan` saves the order and ranks with each building. Saves predating the plots start with the choices for their building level. `make-park-art.py` draws the grounds, rides and habitats. `ParkAudio` plays their effects when the building can take visitors.

## Offices

An office costs 6 points and can be built from the menu. It gives 3, 5 and 8 jobs by level, which make the workers as wealthy as the office is high, and nothing else. It bothers nobody.

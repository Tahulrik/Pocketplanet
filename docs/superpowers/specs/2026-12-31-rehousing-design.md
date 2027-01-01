# Moving instead of disappearing

Status: decided by Ulrik on 2026-12-31, except where marked *default*. This settles the "moving" half of step 6 in [getting around](2026-12-31-getting-around-notes.md).

## Decided by Ulrik

- Losing a home no longer deletes its residents. They move to another home if one has room.
- If they can travel there, they walk. If not, they phase out once they are off screen and appear at the new home. Zoomed out to the whole planet counts as off screen, because people are about 3 pixels tall there.
- Residents never leave the planet. With no room anywhere they stay as homeless citizens until there is.

## Behaviour

- Applies to civilians, for every way a home is lost: demolition, disasters, abandonment, upgrade and downsizing. Robbers, mobsters and emergency crews still go with their building.
- *Default:* homeless residents get the first places in a newly built home, before new citizens spawn. Homes always fill up when they open, so otherwise there would hardly ever be room.
- Residents of a home under upgrade go on living in it ([construction times](2027-01-01-construction-times-design.md), 2027-01-01). If it becomes smaller, the ones who don't fit look elsewhere when it is done.
- A resident prefers the nearest home they can walk to, then any home. They give up a promised home that catches fire, and swap an overseas one for a walkable one. A home has room when it is operational, not burning, and has fewer living residents than its maximum.
- "Can walk" means on the same continent, by `LandMap`. When the subway carries people, it should also count.
- They set off once free: awake, not stunned, not inside a building or shelter, not in the middle of something. Someone who has to teleport also waits until they are outside the camera view.
- A homeless citizen keeps their money, happiness, hunger and car, and goes on shopping and talking.
- Losing the new home before arriving starts the search again.

## Structure

- `Buildings/Housing/Rehousing.cs` (component on `GameHandler`) holds everyone without a home and checks twice a second. `HomeSeeker.cs` is one such person.
- A new home is first only promised. The place counts as taken, but the person becomes a resident when they set off. Otherwise they could start walking overseas on their own.
- `Building.RemoveCitizens` hands civilians to `Rehousing` and destroys the rest.
- `Building_Normal_Residence.SpawnCitizens` offers its places to the homeless before it creates people.
- Only a save from before 2027-01-01 can still hold an upgrade site that promises its residents the finished home.
- `TalkAction` leaves stunned people alone. Halting them kept them stunned for good, which nobody noticed while demolition deleted them.
- `Building.Kill` flings out everyone inside. The old loop skipped every second person, who would now have stayed invisible.
- Walking home is the existing `HomeVisit`.

## Known limits

- Demolishing a home in a full city leaves its residents homeless until a new home is built.
- Homeless citizens count towards the limit of 100 people.
- Walkers still cross the sea until the blocked sea step is built.

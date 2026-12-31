# Ski resort

A landmark the player builds on a mountain. First of three new buildings. The factory and the airport follow separately.

## Intent

Give mountains a use and the city something to watch. The resort is alive when people are there and still when they aren't.

## Decided by Ulrik

- It is a landmark. Visits are free and change neither money nor happiness.
- It goes on any mountain, in any climate.
- Citizens visit. Miniatures of the people actually inside ride the lift up and ski down again. With no visitors, nothing moves.
- It has an interior with rooms that can be upgraded.

## Behaviour

- It costs 5 build points and needs no road frontage.
- Drag the card onto a mountain in the active layer. The card is red anywhere else. The resort snaps to the middle of the mountain. One resort per mountain.
- The lodge stands at the foot. A chairlift runs up the left face to the peak. The run goes down the right face and back to the lodge.
- It needs power and water like other workplaces. An outage or a fire sends visitors out, which stops the lift.
- About one errand in four goes to a resort if one is open and has room. Hunger, buying a car and going home keep their priority.
- A visitor does one or two laps. A lap starts and ends inside the lodge, so miniatures don't pop in or out on the slope in normal play.
- The number of chairs is also the number of visitors it holds: 4, then 6, then 8.
- Demolishing or destroying it leaves the mountain, which can take a new resort.
- The city's automatic builder never builds one.

## Rooms (1 point per level, as elsewhere)

| Room | Level 2 | Level 3 |
| --- | --- | --- |
| Warming hut | Timber beams, +25 health | Stone hearth, +50 health |
| Lift engine | Bigger motor, +2 chairs | Twin motors, +4 chairs |

Both reuse existing room pictures. Visitors show in the warming hut.

## Approaches

1. **Mountains get their own occupancy track per layer** (chosen). The mountain keeps blocking ordinary buildings, and "one resort per mountain" follows from the track.
2. Let resorts overlap the mountain in the ordinary track. Every overlap check would need an exception.
3. Turn the mountain itself into a building. Demolition would have to restore the mountain, and it mixes terrain with buildings.

## Left out

Money, happiness, save data, sounds, new room pictures, snow-only placement. A planet without mountains has no spot for a resort.

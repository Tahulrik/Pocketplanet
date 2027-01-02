# Resorts that fit the land

Status: steps 1 to 3 built. Step 4 is Ulrik's direction from 2026-12-31 with open questions. Builds on the [ski resort](2026-12-31-ski-resort-design.md).

## Decided by Ulrik

- The hill is smoothed so people can ski down it, and the skiing is animated.
- Mountains appear only in alpine and grass zones, never in sand.
- The lodge is the resort's first level. Upgrades turn it into a hotel.
- The lift modernises with upgrades and gets small cabins.
- It is one building that adjusts to the terrain. On a mountain it is a ski resort, on a beach a beach resort with people on sun chairs, on grass a conventional hotel or casino. The same rules apply everywhere.

## Steps

Each is built and seen working before the next.

1. **Slope and mountains.** A smooth snow run that winds down the face of a mountain with a resort (first built along its right edge, moved to the face on Ulrik's request). Skiers swing from side to side, crouch and throw up snow. *My call:* forest counts as grass, and only mountains with a resort are smoothed.
2. **Lodge to hotel, chairs to cabins.** A building upgrade and a lift upgrade on the ski resort.
3. **Beach resort.** The same card on a beach.
4. **Grass hotel or casino.** The same card on ordinary land.

## Proposals for the open questions

- **Casino (step 4):** unanswered. The game is about keeping to a budget, for teenagers and young adults, so a casino needs a deliberate role. Proposal: a hotel first. A casino only if it shows the cost of gambling.

## Step 2: hotel levels and lift

Decided by Ulrik: lodge, hotel, grand hotel. Each adds rooms and guests. The rooms offer different upgrades, such as more guests and more happiness. This replaces the earlier "no happiness effect". The lift modernises into small cabins. Everything below is my call.

| Level | Price | Guests | Health | New rooms |
| --- | --- | --- | --- | --- |
| Lodge | with the card | 4 | 60 | Warming hut (health +25/+50), Lift engine (4, 6, 8 places) |
| Hotel | 25 pt | 8 | 120 | Guest rooms (guests +2/+4), Dining hall (happiness +1/+3) |
| Grand hotel | 35 pt | 12 | 180 | Suites (guests +2/+4), Spa (happiness +1/+3) |

- **Buying:** one Upgrade button in the building's menu, as for the silo's core. Unavailable during construction, fire or repair, or with too few points. A power cut doesn't block it. The change is instant, keeps the room levels and any damage, and needs no extra land.
- **Happiness:** a visitor who completes a stay gains the sum of the happiness rooms' bonuses, at most +6. It fades over three minutes and a later stay only counts when it gives more than what is left, so stays never pile up. Leaving early gives nothing. A lodge gives none. Visits stay free.
- **Guests and chairs are separate now.** The hotel's rooms decide how many guests fit. The lift decides how many can ski at once. Guests who find no free place on the lift stay inside.
- **Lift:** level 2 has six chairs, level 3 eight closed cabins. One rider per place, same speed, so a ride already booked is never disturbed.
- **Inside:** two rooms per floor, from the ground up. Guests are spread over the rooms, except the engine room.
- **Code:** `ResortLevel` holds the numbers. `SkiResort.TryUpgrade` pays, adds rooms through `WorkplaceRooms.GrowResort` and changes the picture through `ResortFront`. `LiftCars` draws chairs or cabins, taken out of `SkiSlope`. `HolidayMood` keeps the happiness from a stay. `RoomAtlas` picks a room's picture, with the new rooms in `Resources/ResortRooms.png`.

## Step 3: beach resort

Decided by Ulrik: the same card on any coast, with people on sun chairs. Prices, levels, guests, happiness, fire, repair and visits are the same as on a mountain. Everything below is my call.

- **Where:** on a mountain in the chosen layer it is a ski resort, as today. Anywhere else it takes 2.4 units of free, buildable land in one layer and snaps to the waterline, also when the finger is up to 0.6 out at sea. The sea means water at least 1 unit wide, so puddles don't count. While dragging, the picture changes to the beach house when that is what you'd get.
- **Look:** a strip of sand over whatever ground is there, out to the waterline. The same three building shapes in beach colours, so windows, doors, cracks and rooms keep their places. No stone foundation under the sand.
- **Guests:** a small copy of each visitor walks out, lies on a sun chair, goes for a swim and comes back. In the water only the head shows. One chair per guest. Guests without a chair stay inside until one is free, if there is time left.
- **Rooms:** Beach bar for the Warming hut, Beach club for the Lift engine (4, 6, 8 sun chairs, the last step with shades). The other rooms keep their names and get beach pictures.
- **Not included:** boats, waves, weather that empties the beach.

Code:

- `SkiResort` becomes `Resort` and `SkiVisit` becomes `ResortVisit`. `ResortKind` is Ski or Beach, found on first use from the reserved place, so rooms and pictures always agree.
- `ResortGrounds` is the shared base for `SkiSlope` and `BeachFront`: it welcomes and removes the small guests. `MiniFigure` is the copied body, used by `MiniSkier` and `MiniBather`.
- `BeachDay` is the timetable of one outing (pure, next to `SkiRun`), `SunChairs` hands out chairs, `BeachArt` paints the sand and `BeachFurniture` keeps real distances to the water in every layer.
- `Footprint.OrBeach` tries a beach where there is no mountain. `PlacementRuleKind.MountainOrBeach` is added at the end. `Beaches` decides what a beach is.
- `IShapesItsGround` on a building tells `PlanetOccupant` not to add a foundation.

## Step 4 as built

The same card on ordinary land is a country hotel: same prices, levels, guests and happiness. No casino. Guests lie in the garden and stroll to its edge, there is no water. My calls: the names, the garden instead of a pool, and that a coast always wins when it is within reach.

Ulrik on 2026-12-31, about a grand hotel half on grass and half on sand: "The grand hotel should not be able to be placed between two landscapes like it is here. Either it is next to the beach or it is on grass land and a different type of hotel". The country hotel now needs grassland under its whole width. Forest doesn't count (my call).

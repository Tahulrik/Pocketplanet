# Resort

One card offers four resorts. Each mountain holds one resort at its center, in the same row. Snow gives a ski lodge, woodland gives a country house and sandstone gives a desert lodge. By the sea it is a beach resort: it snaps so that its 2.4 units of sand end at the waterline, in any climate. The sea is water at least 1 unit wide. With its whole width on grassland it is a country hotel with a garden. Across two landscapes, or on inland forest, desert or snow, it can't be built. A mountain wins over a coast, and a coast over a garden. While dragging, the picture shows which one you get.

Each new planet chooses randomly among climates with room for an entire mountain. A planet can have repeated types or lack a type. Mountains keep 1 unit from any water and 5 units from the starting buildings (`MountainToCoast` and `MountainToCity`). The card costs 5 build points and the resort needs power and water. The city never builds one by itself.

[Lodge](superpowers/previews/ski-resort.png) · [Skier](superpowers/previews/ski-resort-skier.png) · [Hotel](superpowers/previews/ski-hotel.png) · [Grand hotel](superpowers/previews/ski-grand-hotel.png) · [Interior](superpowers/previews/ski-resort-inside.png) · [Beach house](superpowers/previews/beach-house.png) · [Beach hotel](superpowers/previews/beach-hotel.png) · [Beach grand hotel](superpowers/previews/beach-grand-hotel.png) · [Country house](superpowers/previews/country-house.png) · [Country grand hotel](superpowers/previews/country-grand-hotel.png)

## Levels

The Upgrade button in the building's menu turns the lodge into a hotel and then a grand hotel. The work preserves rooms, room levels and damage. It is unavailable during a fire or repair.

| Level | Price | Guests | Health | Rooms it adds |
| --- | --- | --- | --- | --- |
| Ski lodge / Beach house / Country house / Desert lodge | 5 pt, the card | 4 | 60 | Warming hut and Lift engine / Beach bar and Beach club / Fireside lounge and Camp shed / Tea lounge and Trail lodge |
| Ski hotel / Beach hotel / Country hotel / Desert hotel | 25 pt | 8 | 120 | Guest rooms, Dining hall |
| Grand hotel | 35 pt | 12 | 180 | Suites, Spa |

## Rooms

Each room upgrade costs 1 point.

| Room | Level 2 | Level 3 |
| --- | --- | --- |
| Warming hut, Beach bar, Fireside lounge | +25 health | +50 health |
| Lift engine | 6 chairs | 8 closed cabins |
| Beach club | 6 sun chairs | 8 shaded sun chairs |
| Camp shed | 6 log seats | 8 log seats and two tents |
| Guest rooms, Suites | +2 guests each | +4 guests each |
| Dining hall, Spa | +1 happiness each | +3 happiness each |

## Visitors

When a resort is open and has a free place, a civilian picks it for about one errand in four. Hunger, car shopping and going home come first. A visit is free. A completed stay gives the happiness of the dining hall and the spa together. They keep it as one buff, and another stay adds nothing unless the rooms got better.

On a snowy mountain, a small copy of each visitor takes the lift up and skis down a smooth run that winds down the face of the mountain. Skiers lean with the slope, crouch and throw up snow. Guests who find no free place on the lift stay inside. The lift stands still when nobody is inside.

On green land, the small copy walks to a free log by one of the two campfires, sits down with a marshmallow on a stick, strolls to the edge of the lawn and walks back. The fires burn only while someone is visiting.

On woodland and desert mountains, the guest with the first log stops at the fire, walks up the stepped trail, pauses by the telescope and comes back down. This fits into the same outing. The lodge adds the deck, the hotel adds a shelter and the grand hotel flies a summit flag. Desert guests walk past cacti to a shaded canopy above the sandstone. The ski resort marks the turns with slalom flags. All this equipment belongs to the resort and disappears when it moves or closes for demolition.

Run `AgentScripts/make-mountain-art.py`, `AgentScripts/make-desert-art.py` and `AgentScripts/make-resort-art.py` to redraw the terrain and resorts. Keep the middle 30% of the summit flat for the lift, lookout and volcano. The trail and its hiker use mountain-local coordinates. Only the lawn furniture and walkers on the lawn compensate for row scale.

By the sea, the small copy walks to a free sun chair, lies down, goes for a swim and walks back. Guests without a chair wait inside.

## Code

`SurfaceLayer.Slopes` tracks what stands on the mountains of a row, apart from the row itself. `PlacementRuleKind.MountainBeachOrGrassland` checks mountains, beaches and grassland in order. `Resort.Kind` follows from the reserved place. `SkiSlope`, `BeachFront` and `Garden` provide the outdoor activities. Desert and country resorts share `Garden`.

- **Slope:** `SkiPiste` is the shape of the snow run and `PisteArt` paints it. It must stay inside the outline of all three mountain sprites, so check `SkiLiftTests` when that art changes.
- **Lift:** `SkiRun` is the path of a lap. `ChairLift` decides which place a skier takes, `LiftCars` draws the chairs or cabins and `SkiSlope` ties them together.
- **Beach:** `BeachShape` is the strip of sand and `BeachArt` paints it. `BeachDay` is the timetable of one outing and `OutdoorSeats` hands out seats. Buildings in the back layers are drawn smaller but the coast is not, so `TerraceFurniture` stretches positions to match.
- **Levels:** `ResortLevel` holds the numbers, `WorkplaceRooms.GrowResort` the rooms and `ResortFront` changes the picture. A new façade also needs an entry in `FacadeMap`.
- **Room pictures:** `Resources/ResortRooms.png` (one row per level) and `BeachRooms.png` (two rows per level), found through `RoomAtlas`.

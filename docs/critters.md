# Critters

Animals appear while the city is happy. They are decoration: nothing can select, hit or save them, and they never block building.

- **When:** from happiness 60, where the face in the city vitals starts to smile (`CritterFlock.FirstMood`, mood 0.2). Four at first, up to 30 at 100. They follow `WorldMoodController`, like the flowers and the ground below.
- **Coming and going:** one at a time. Walkers come up from behind the curve of the planet and go back there, birds fly in and out. Each stays one to three minutes, then another takes its place. When happiness drops they leave until the number fits again; below 60 all of them go.
- **Where:** each layer has its own, on free ground that suits them, and they make way for whatever gets built. Where a layer is built up they use the pavement instead, in front of the buildings and behind people. They never step on the road.

| Animal | Lives on |
| --- | --- |
| Rabbit, bluebird | Grass and forest |
| Robin | Grass, forest and snow |
| Snow hare, penguin | Snow |
| Tortoise | Desert |
| Drake, duck with four ducklings, gull | Water and land near it |

`CritterKind` lists the animals with their speed, home and how many there may be at once. A new one needs a line there and a row in `AgentScripts/make-critter-art.py`, which draws `Resources/Critters.png`.

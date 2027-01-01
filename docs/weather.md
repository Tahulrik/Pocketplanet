# Rain and snow

Clouds that are wide enough may rain. What falls depends on the ground below, drop by drop, so a cloud drifting across the edge of a snow zone turns from rain to snow gradually and back again.

- **Where it snows:** everywhere over a snow zone. Just outside it, up to `ColdAir.Reach` from the edge, rain and snow mix and the rain takes over. Beyond that it only rains.
- **Sound:** the rain is as loud as the share of the shower that is rain (`RainShower.Wetness`). Snow is silent.
- **Effects:** rain and snow are only for show. Neither puts out fires nor changes what people do.

`RainShower` moves the drops, `Snowflake` draws the flakes, and `ColdAir` knows how much of a shower is snow at any place.

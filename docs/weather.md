# Rain and snow

Clouds that are wide enough may rain. What falls depends on the ground below, drop by drop, so a cloud drifting across the edge of a snow zone turns from rain to snow gradually and back again.

- **Where it snows:** everywhere over a snow zone. Just outside it, up to `ColdAir.Reach` from the edge, rain and snow mix. Beyond that it only rains. Drops and flakes already in the air change too, by where they are at that moment.
- **Sound:** the rain is as loud as the share of the shower that is rain (`RainShower.Wetness`). Snow is silent.
- **Effects:** rain and snow are only for show. Neither puts out fires nor changes what people do.

`RainShower` moves the drops, `Snowflake` draws the flakes, and `ColdAir` knows how much of a shower is snow at any place.

## Snowy buildings and roads

- **Buildings:** every building that stands in a snow zone has snow on its roof and window sills (`RoofSnow`). It looks again when the building moves. The shader finds the roof in the facade's own picture, so a new picture needs nothing. Sills come from `FacadeMap`.
- **Road:** covered in snow except for the tracks of the cars, patchy where the zone ends. `PlanetSurface.shader` reads it from the same `ColdAir`.

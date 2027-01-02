# Rain and snow

Clouds that are wide enough may rain. What falls depends on the ground below, drop by drop, so a cloud drifting across the edge of a snow zone turns from rain to snow gradually and back again.

- **Where it snows:** everywhere over a snow zone. Just outside it, up to `ColdAir.Reach` from the edge, rain and snow mix. Beyond that it only rains. Drops and flakes already in the air change too, by where they are at that moment.
- **Sound:** the rain is as loud as the share of the shower that is rain (`RainShower.Wetness`). Snow is silent.
- **Effects:** rain and snow are only for show. Neither puts out fires nor changes what people do.

`RainShower` moves the drops, `Snowflake` draws the flakes, and `ColdAir` knows how much of a shower is snow at any place.

## Snowy buildings and roads

- **Buildings:** every building that stands in a snow zone has snow on its roof and window sills (`RoofSnow`). It looks again when the building moves. The shader finds the roof in the facade's own picture, so a new picture needs nothing. Sills come from `FacadeMap`.
- **Road:** covered in snow except for the tracks of the cars, patchy where the zone ends. `PlanetSurface.shader` reads it from the same `ColdAir`.

## Rainbows

Now and then a rainbow fades in just behind a rain cloud, drifts along with it, outlives it if need be and fades out. There is at most one at a time.

- **Where:** only behind a cloud that rains and does not snow, and only where it is day. It fades as dusk comes near.
- **How often:** every 5 seconds there is a try, if no rainbow is out. `CloudLook` has the chance that it succeeds for each mood: more when happy, none when gloomy. Without a fitting cloud nothing happens. In a measured quarter of an hour in the starting city there were 7 on the whole planet.
- **To see one at once:** "Show a rainbow" in the Debug menu puts one where the camera looks, whatever the weather and the hour.

`RainbowSky` chooses the cloud and holds the size, the time it stays and the other numbers. `Rainbow` draws the arch, behind everything but the sky, and only redraws it while it fades.

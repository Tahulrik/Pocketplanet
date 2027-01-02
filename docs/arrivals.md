# Buildings that turn up by themselves

`BuildingArrival` checks once a minute of play whether a building comes up somewhere on the planet, in a city with at least five buildings. Design and reasons: [spec](superpowers/specs/2027-01-01-clean-plants-and-arrivals-design.md).

- **`ArrivalGroup`** lists what can come and how often: the giant robot about every 25 minutes, a clean plant about every 20, an attraction about every 12, the traveling circus about every 25, a clean factory about every 25, the time machine about every 30. One of each kind stands at a time, also counting construction sites. At most one building comes per check. Whatever needs a worker stands where residents can get to, as long as there is space.
- **To add a building**, make its prefab in `Resources/Buildings/Landmarks`, let its class implement `IComesByItself` and add an `Arrival` line. The build menu then offers it only in god mode, and the save finds it by its name.
- **`CleanPlant`** is the solar farm, the wind farm and the spring waterworks. The waterworks has two filtration tanks, pipework and solar panels. One of these plants supplies the whole city without a worker and without bothering anybody. An ordinary plant next to it is no longer vital and keeps its reserve, so the lights stay on for a while when the clean one is lost.
- **Attractions**, the circus, the clean factory and the time machine: see [guests and attractions](guests-and-attractions.md) and [factory](factory.md).
- **Moving parts** (`PictureLoop`) step through pictures on the pixel grid. They are children of `Graphics/Building`, so they rise and collapse with the wall.
- A building carries its type sign on the facade. `BuildingPlaque` positions it when the facade changes. `AgentScripts/make-building-signs.py` renders the symbols used by `BuildingIcons.Category` into `Resources/Signs`.
- **Pictures** come from `AgentScripts/make-clean-plant-art.py`, the prefabs from `AgentScripts/MakeArrivals.cs`.
- Tests switch `BuildingArrival.IsOn` off. In god mode the events menu calls one at once (`GodModeEvent`).

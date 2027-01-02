# Buildings that turn up by themselves

`BuildingArrival` checks once a minute of play whether a building comes up somewhere on the planet, in a city with at least five buildings. Design and reasons: [spec](superpowers/specs/2027-01-01-clean-plants-and-arrivals-design.md).

- **`ArrivalGroup`** lists what can come and how often: a clean plant about every 20, an attraction about every 12, the traveling circus about every 25, a clean factory about every 25, the time machine about every 30. One of each kind stands at a time, also counting construction sites. At most one building comes per check. Whatever needs a worker stands where residents can get to, as long as there is space.
- **On a full planet** a building that leaves again (`ITemporaryBuilding`: the circus and the time machine) overlaps others, where it hides the least (`PlacementValidator.FindOverlapping`). It takes no ground (`SurfaceLayer.Overlays`), so what stands there can still be moved, upgraded and replaced. The circus stands behind the buildings, the time machine in front, and a tap goes to what is right under the finger before what is only near it.
- **Whatever comes to stay** waits in the Special tab of the Build menu instead (`BuildingReserve`). Its card shows how many can be built for free, is grey at none while one stands, and is gone otherwise. What waits counts as being there, so a second one of its kind doesn't come. Design: [spec](superpowers/specs/2027-01-02-special-building-space-design.md).
- **To add a building**, make its prefab in `Resources/Buildings/Landmarks`, let its class implement `IComesByItself` and add an `Arrival` line. The build menu then offers it in god mode, and when one is waiting, and the save finds it by its name.
- **`CleanPlant`** is the solar farm, the wind farm and the spring waterworks. The waterworks has two filtration tanks, pipework and solar panels. One of these plants supplies the whole city without a worker and without bothering anybody. An ordinary plant next to it is no longer vital and keeps its reserve, so the lights stay on for a while when the clean one is lost.
- **Attractions**, the circus, the clean factory and the time machine: see [guests and attractions](guests-and-attractions.md) and [factory](factory.md).
- **Moving parts** (`PictureLoop`) step through pictures on the pixel grid. They are children of `Graphics/Building`, so they rise and collapse with the wall.
- Buildings with shared service categories carry a sign on the facade. Temporary visitors stay unsigned. The giant robot and Block Luthor’s lair use [happiness events](blockman.md). `BuildingPlaque` positions it when the facade changes. `AgentScripts/make-building-signs.py` renders the symbols used by `BuildingIcons.Category` into `Resources/Signs`.
- **Pictures** come from `AgentScripts/make-clean-plant-art.py`, the prefabs from `AgentScripts/MakeArrivals.cs`.
- Tests switch `BuildingArrival.IsOn` off. In god mode the events menu calls one at once (`GodModeEvent`).

## Visitors from space

Each saucer reserves a starting position in the air near homes. The two ships can coexist. Each is unique and the ground underneath stays available. God mode offers both events. The same uniqueness checks cover reserved special buildings, construction and completed buildings.

- **Alien visit** has a 1 in 25 chance at its minute check. Luma, Orbi, Pico and Vela live aboard the mint saucer. It circles the planet and hovers until all active beams finish. Explorers wait for it to pass overhead for pickup and beam back down over dry land. Saves keep its flight position and reunite the crew aboard. Meeting an explorer gives 5 happiness. The explorers use laser pistols to subdue zombies and fight Blockzilla. Tap the ship to see the flight deck. It stays until destroyed or demolished, when all four leave.
- **UFO raid** has a 1 in 50 chance at its check. The ship stays 48 seconds and warns for three seconds before each of four attacks. The first and third try to abduct an exposed resident. The other attacks and those without an eligible pedestrian fire a laser for 25 building damage. A resident who gets to safety during the warning escapes. Protect city prevents both attacks.
- Blockman, Blockwoman, Count Blockula and piloted fighter jets can drive off the dark red raider. Two superhero punches or four ordinary missiles deplete its 16 hull points. The ship remembers its hull, time and attacks used in a save. A pending shot gives a fresh warning on load.

Tap the friendly arrival notice or choose **Follow UFO** to track the ship. Opening its flight deck pauses flight until the view closes.

Run `python AgentScripts/make-alien-visit.py` from `Pocketplanet/` to rebuild the ship, sign and guest art.

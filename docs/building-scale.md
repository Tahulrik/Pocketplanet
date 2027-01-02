# Pocket Planet building scale

The façades in `Pocketplanet/Assets/Graphics/Blockwork` share a grid. One block is 10 source pixels or 0.01 Unity units. Use 1,000 pixels per unit, point filtering, bottom-centre pivots and unit scale. Measure the outside of each opening, including its dark frame. Decorative trim and steps sit outside it.

| Opening | Blocks | Source pixels | Unity units |
| --- | --- | --- | --- |
| Standard window | 12 × 10 | 120 × 100 | 0.12 × 0.10 |
| Shop display, two windows across and two high | 24 × 20 | 240 × 200 | 0.24 × 0.20 |
| Single door | 14 × 20 | 140 × 200 | 0.14 × 0.20 |
| Double door | 28 × 20 | 280 × 200 | 0.28 × 0.20 |

Use the hardware shop as a single-door reference and the bank as a double-door reference. The bank has two identical leaves with handles facing the centre. A citizen's body is 134 pixels tall before hair and hats. Leave enough headroom above the hair.

Keep the canvas size and collider of an existing lot. Add space between openings, extend the wall, or add another bay to fit a wider lot. Align the last grid row to the ground and put fractional blocks of unused space in the margins. The planet scales each row for perspective, so compare buildings on the same row.

The electricity and water plants use the same single doorway and window modules on a ground floor that is the same at every level. What stands on its roof tells the service and the level: chimneys, then cooling towers and a reactor, or tanks, pipes and a water tower. `AgentScripts/make-plant-art.py` draws them. The missile silo uses the same block style. Its bays, doors and rocket pads are separate pictures in `Resources/SiloParts`, placed by `SiloParts`.

## Homes and shops

Keep starter buildings to one or two storeys. Leave room for a shared service sign where applicable. Use `BuildingIcons.Load` for the same sign on the facade, in menus and in coverage. Preserve its aspect ratio. `make-building-signs.py` draws each plate once from `make-building-icons.py` and adds posts below it for rooftop billboards.

Run `AgentScripts/make-plot-art.py` to rebuild plots. `shop_fronts.py` gives each trade a facade in all three widths. The roof holds a cart billboard on the left and a rocking product above the middle, leaving the right edge for details such as flags and vents. `BuildingSign` reserves space for both edges. Rebuild the app icon with `AgentScripts/make-app-icon.ps1` when changing any of its buildings.

The home generators draw the four starter rooflines and five apartment profiles from `AgentScripts/Sources/Homes`. Match the floor counts in `FacadeMap`, the abandoned boards and the prefab colliders. Check door and window positions against `HomePlan` and `RoomPlans`.

## Station sizes

The fire station has a bell tower at the left of the engine bays, the police station a clock above a columned entrance, the hospital staggered wards and the military base a pair of lookout posts. Use the flame, police shield and red cross above the respective entrances and in menus and coverage. Level 2 gives them the full front (`fullFront` on the prefab) and level 3 the taller one in `Resources/StationFronts`. The plot is as wide as the full front from the start (`width` of `PlanetFootprint`). `AgentScripts/make-station-art.py` draws all three sizes. Match the upper storeys in `FacadeMap`. Keep `StationModules.LandingSite` aligned with both the level 2 and level 3 roofs, since older saves can have helipads at level 2. Fire crews land to the right of the bell tower. The hospital has a low and a high pad. Check the flag attachments in `Rooftop` after moving a tower.

Homes, banks, vaults, bridges and visiting buildings have no category sign. Keep visitor artwork on event buttons. Shops and restaurants share a cart, resorts and attractions a star, workplaces a briefcase, power plants and generators a bolt. The robot hangar and Blockula’s mansion share the Hero mask. Use a train for subway stations and platforms, an anchor for harbors and a plane for airports. Only bunker entrances carry the shelter sign. Leave the underground bunker and its card unsigned. Bases and silos share the defense sign. `SignMount` places other pictograms on entrance panels or supported billboards. After generating landmark, bank or hotel fronts, run `AgentScripts/make-building-signs.py` to finish their sign panels and draw the category art.

Harbor, airport, factory and subway station ([GrowingLandmark](../Pocketplanet/Assets/Scripts/Buildings/GrowingLandmark.cs)) work the same way. `make-landmark-art.py` draws their small and their taller fronts.

The bank starts with one storey (`make-bank-art.py`) on a plot for its full front. Both plants start with low roofs. A bunker entrance never gets taller: `make-entrance-art.py` gives it steel plates and sandbags at level 2 and thick armor at level 3.

Every level adds 100 health and something of its own:

| | Level 1 | Level 2 | Level 3 |
| --- | --- | --- | --- |
| Price / work | | 25 / 90 s | 35 / 150 s |
| Harbor, airport | | 2 more seats on its ship or plane | 2 more |
| Subway station: time on its stairs | 1.6 s | 1.1 s | 0.6 s |
| Subway station: trains | | 1 carriage longer, at most 2 in the whole city | |
| Factory: range / shops / vans | 8 / 4 / 1 | 10 / 5 / 2 | 12 / 6 / 3 |
| Stations: range on foot | 3 | 5 | 7 |
| Stations: damage kept out | 0 | 20% | 30% |
| Stations: garages and helipads | none | 2 garages | 3 in all, at most 2 of a kind |

The numbers are in [LevelRules](../Pocketplanet/Assets/Scripts/Buildings/LevelRules.cs). In a city saved before there were three levels, the front decides the level. A helipad that a station already has stays and works. `AgentScripts/LevelsCheck.cs` takes each of them through its levels in Play Mode, with pictures.

## Orbital buildings

The core and its six interchangeable wing types use the same palette as the street. In orbit a block is 0.02 world units. The core is 80 × 60 blocks and each wing is 80 × 40. Leave the docking collars centred on all four sides and the built-in solar arrays and water tanks clear of the crew windows and condition layers. The laser fires from the centre of its lens.

Run `python AgentScripts/make-station-parts.py` from `Pocketplanet/` to draw the modules, window frames, condition layers and shield. `StationWindows` places real passengers behind the openings defined in `PORTS`. Keep the round-trip spaceplane seats aligned with `SpaceplaneWindows` when running `python AgentScripts/make-flight-art.py` for the flight hardware.

`StationFinish` reads the city's wealth for weathered metal or gold trim and happiness for shuttered or flowering side panels. Neither layer covers the crew. A restored module uses the same art as a newly docked one.

## Façade openings

[FacadeMap](../Pocketplanet/Assets/Scripts/Buildings/FacadeMap.cs) pairs the active sprite name with its windows, doorway and optional boarding artwork. Add new layouts in source pixels from the bottom left, starting at the lowest sill and working up. The first window is the ignition point. Reuse a layout for colour variants with identical openings.

The map exposes local Unity units relative to `Facade.localBounds.min`. The façade transform handles row depth, planet rotation and shop scaling. Use `Building.Openings.GetWindow(index)` and `SetWindow(index, state)` for individual panes. Heat can crack and break the glass. Extinguishing leaves damage in place, while changing shop artwork resets it.

[Mapped windows in pink and doors in green](superpowers/previews/openings-map.png) · [First flame](superpowers/previews/openings-start.png) · [Spread](superpowers/previews/openings-spread.png) · [Full fire](superpowers/previews/openings-full.png) · [Staged pane states](superpowers/previews/openings-damage.png) · [Abandonment](superpowers/previews/openings-closed.png)

## Unity reference views

[Street and utilities](superpowers/previews/town-street.png) · [Shop and bank](superpowers/previews/town-facades.png) · [Citizen scale](superpowers/previews/town-people.png) · [Portrait HUD](superpowers/previews/town-portrait.png)

The street views use staged placements and a preview sky. The portrait uses the Main scene at city zoom.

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

## Storeys and rooms

Every front with rooms follows one set of storeys, so that the rooms fit behind its windows. In blocks from the bottom of the picture:

| Part | Blocks |
| --- | --- |
| Ground floor | room from 3 to 23, as high as a door, ceiling up to 25 |
| Storeys above | 15 each, floors at 25, 40, 55 and so on. A room is 14 high. Houses have 14 for each, a room is 13 high |
| Window sill | 8 above the ground (12 on the plants), 3 above the floor of a higher storey (2 in houses) |
| Windows | repeat every 16 or 17 |
| Outer wall | at least 2, 3 in a new front |
| Wall between rooms | at least 1 |
| Room | one storey high, at least 15 wide |

A room gets whole windows. Its edge never cuts through a window or a door, and it stands beside the door. Only a hall, such as the factory's, is higher than a storey. A front may have more windows than its rooms need, never fewer storeys.

[RoomPlans](../Pocketplanet/Assets/Scripts/UI/Interiors/RoomPlans.cs) lists the rooms of every workplace by the name of its picture. `HomePlan` finds those of a home, which takes up two storeys. Add a line there for a new front. `RoomPlanTests` checks all of them against `FacadeMap`.

Fronts share a look too: plain walls in one colour with a light edge on the left and a shaded one on the right, dark outlines, a two-tone edge on the roof and light ledges under the windows. Use `AgentScripts/blockwork.py` for new ones.

## Station sizes

Fire station, hospital, police and military base start with only their ground floor, about as wide as a small house and lower. Level 2 gives them the full front (`fullFront` on the prefab) and level 3 the taller one in `Resources/StationFronts`. The plot is as wide as the full front from the start (`width` of `PlanetFootprint`), so an upgrade never lacks room. `AgentScripts/make-station-art.py` draws the small fronts from the full ones.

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

## Façade openings

[FacadeMap](../Pocketplanet/Assets/Scripts/Buildings/FacadeMap.cs) pairs the active sprite name with its windows, doorway and optional boarding artwork. Add new layouts in source pixels from the bottom left, starting at the lowest sill and working up. The first window is the ignition point. Reuse a layout for colour variants with identical openings.

The map exposes local Unity units relative to `Facade.localBounds.min`. The façade transform handles row depth, planet rotation and shop scaling. Use `Building.Openings.GetWindow(index)` and `SetWindow(index, state)` for individual panes. Heat can crack and break the glass. Extinguishing leaves damage in place, while changing shop artwork resets it.

[Mapped windows in pink and doors in green](superpowers/previews/openings-map.png) · [First flame](superpowers/previews/openings-start.png) · [Spread](superpowers/previews/openings-spread.png) · [Full fire](superpowers/previews/openings-full.png) · [Staged pane states](superpowers/previews/openings-damage.png) · [Abandonment](superpowers/previews/openings-closed.png)

## Unity reference views

[Street and utilities](superpowers/previews/town-street.png) · [Shop and bank](superpowers/previews/town-facades.png) · [Citizen scale](superpowers/previews/town-people.png) · [Portrait HUD](superpowers/previews/town-portrait.png)

The street views use staged placements and a preview sky. The portrait uses the Main scene at city zoom.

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

The electricity and water plants use the same single doorway and window modules. Their rooftop silhouettes and signs identify the service from a distance. The missile silo uses the same block style. Its bays, doors and rocket pads are separate pictures in `Resources/SiloParts`, placed by `SiloParts`.

## Station sizes

Fire station, hospital, police and military base start with only their ground floor, about as wide as a small house and lower. Their first upgrade gives them the full front (`fullFront` on the prefab). The plot is as wide as the full front from the start (`width` of `PlanetFootprint`), so an upgrade never lacks room. Stations saved before this keep the size they had, and their upgrade still gives them the taller front in `Resources/StationFronts`. `AgentScripts/make-station-art.py` draws the small fronts from the full ones, and `AgentScripts/StationSizeCheck.cs` takes pictures of every step in Play Mode.

Harbor, airport, factory and subway station ([GrowingLandmark](../Pocketplanet/Assets/Scripts/Buildings/GrowingLandmark.cs)) work the same way. One upgrade for 25 points and 90 seconds of work gives them the full front and 100 more health. Nothing else depends on the size: seats, waiting places, range and rooms are the same from the start. One saved before this counts as grown. `make-landmark-art.py` draws their small fronts and `LandmarkSizeCheck.cs` takes the pictures.

## Façade openings

[FacadeMap](../Pocketplanet/Assets/Scripts/Buildings/FacadeMap.cs) pairs the active sprite name with its windows, doorway and optional boarding artwork. Add new layouts in source pixels from the bottom left, starting at the lowest sill and working up. The first window is the ignition point. Reuse a layout for colour variants with identical openings.

The map exposes local Unity units relative to `Facade.localBounds.min`. The façade transform handles row depth, planet rotation and shop scaling. Use `Building.Openings.GetWindow(index)` and `SetWindow(index, state)` for individual panes. Heat can crack and break the glass. Extinguishing leaves damage in place, while changing shop artwork resets it.

[Mapped windows in pink and doors in green](superpowers/previews/openings-map.png) · [First flame](superpowers/previews/openings-start.png) · [Spread](superpowers/previews/openings-spread.png) · [Full fire](superpowers/previews/openings-full.png) · [Staged pane states](superpowers/previews/openings-damage.png) · [Abandonment](superpowers/previews/openings-closed.png)

## Unity reference views

[Street and utilities](superpowers/previews/town-street.png) · [Shop and bank](superpowers/previews/town-facades.png) · [Citizen scale](superpowers/previews/town-people.png) · [Portrait HUD](superpowers/previews/town-portrait.png)

The street views use staged placements and a preview sky. The portrait uses the Main scene at city zoom.

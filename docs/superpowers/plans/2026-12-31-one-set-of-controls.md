# One set of controls from subway to space

Status: built and played in the editor on 2026-12-31. `AgentScripts/ControlsCheck.cs` repeats the check. Uncommitted.

Asked for by Ulrik on 2026-12-31: "Controls need to be the same as on the surface. I recall that it was possible to slowly focus up or down earlier, i couldnt make that work now. I would want that to be the case for the sky, space ground and underground layer. In the underground we should utilize the same kind of building system, and for pc right click should cancel the current action. The build system right now is different than on the surface."

## Cause
`CameraController.DragAroundPlanet` pans height freely (0 to 6) and stays where it is let go. `DistrictCamera.Step` runs first and turns every vertical drag at zoom >= .65 into a jump between fixed views (orbit, street, bunkers, subway). Those views disable Cinemachine, hide the HUD (and with it the Build menu), set `CityInterior.IsOpen` and bring their own panel, so nothing from the surface works there.

## Behaviour
1. **Camera.** One finger drags the planet and pans height, from the subway (-1.7) to above the orbit. It stays where it is let go. A drag never crosses the surface: the way up from underground stops at the street, and the next drag goes on through the sky to orbit in one movement (Ulrik, 2026-12-31). The way down stops there too. No separate views. Pinch, wheel, layer swipe, follow and focus work at every height. Zooming out to the planet recentres, as now.
2. **Underground drawing.** `UndergroundMap` fades in as the camera sinks below the street (0 at height -.05, full at -.35), under the HUD. It also shows while something that belongs underground is held. It fades out with the zoom towards the planet view.
3. **Building.** The bunker is a card in the normal Build menu (3 points). Hold and drag, preview green or dark, let go to build. Bunkers and subway stations show their preview at their own depth underground. The underground panel is removed.
4. **Tapping.** A tap underground selects a bunker, a tunnel or a sheltered person, with the same arc menu, highlight and off-screen arrow as on the surface.
   - Bunker: Repair or Rebuild, Upgrade (Beds, Stores), Link (Left, Right), Shelter or All clear, Info, Demolish (Cancel, Confirm).
   - Tunnel: Seal or Reopen, Info.
   - Person: existing citizen menu; Info adds the shelter penalty.
   - Taps on ground drawn by the map never select a building hidden behind it.
5. **Orbit.** The orbit panel is removed. Launching is already in the silo menu and building a silo in the Build menu. The silo menu gains "Find station", and its Info the satellite count and last loss.
6. **Cancel.** Right click or Escape cancels the current thing, one per press: the held card, else the open selection. In an interior or the bank it does what Escape does now. The right button no longer counts as a finger, so it never taps or drags.

## Structure
- Delete `DistrictCamera`, `DistrictView`, `DistrictPanel`, `ShelterMenu`, `OrbitMenu`, `SubwayMenu`, `BunkerPlacement`. `CityInterior.IsOpen` loses `PlanetDistricts.Focused`. `CityHudVisibility` stays for interiors.
- `CameraController`: pan limits -1.7 and 8 (prefab and defaults), `internal float Height` (0 when zoomed out). `PlanetDistricts.OrbitProgress` = InverseLerp(3, 7, Height), and `DepthProgress` for muffling street sound.
- `UndergroundView` (new MonoBehaviour, execution order 200 so it runs after Cinemachine at 100): owns canvas (sorting -20, no raycaster), shade, `UndergroundMap`, and the fade. Inactive canvas and no drawing at alpha 0.
- `UndergroundPicker` (new): `Covers(point)` and `Pick(point)` returning a GameObject. Used first by `WorldTapSelector`.
- `IBuildSite` (new) with `Vector2 Snap`, `bool Fits`, `void Build`; implementations `SurfaceSite`, `EventSite`, `BunkerSite`. `ObjectSpawner` picks one from the prefab and loses its own rules. The `Released` event stays for surface and events.
- `Resources/Buildings/Underground/Bunker.prefab`: `Bunker` (gains `ILandmark`, so the city never builds it), `EventCost` 3, `EventTypeTag` Building, a disabled-in-world `SpriteRenderer` for the card. `ShelterNetwork.Build` instantiates nothing new; it keeps creating its own object.
- `Passage` gets a small GameObject with `Tunnel : MonoBehaviour` so it can be selected; created in `Link`, destroyed when the passage goes.
- `ISelectable` shape: `SelectionShape.Of(target)` gives anchor, radius, height and visibility. Bunker, tunnel and sheltered person answer from the network; everything else keeps the sprite measurement. `ArcMenuView`, `OffscreenPointer` use it. The gold frame in `UndergroundMap` is the underground highlight.
- `BunkerActionProvider`, `TunnelActionProvider` (new) in `ContextActionCatalog`.
- `CancelInput.Pressed` (new static) = Escape or right button, used by `ObjectSpawner`, `WorldTapSelector`, `HouseInterior`, `BankDialog`. A cancel is consumed for that frame.

## Costs
Map drawing is unchanged from today but may now stay open longer. It must cost nothing on the surface (alpha 0). Measure frame time and garbage at street, bunker and subway height.

## Tests to write (not run during development)
Replace `BunkerPlacementTests` and the drag test in `SubwayViewTests`: slow pan stays where let go at sky, space, bunker and subway height; bunker card builds where let go and charges once; refusal is free; cancel builds nothing and charges nothing; the city never builds a bunker; tapping a bunker selects it and a hidden building is not selected; tunnel seals; removing a selected bunker clears the selection.

## Existing work by others
Uncommitted edits from several sessions share these files. Silo session owns `OrbitFleet`, `SpaceStation` and silo actions. Edit in place, small, never revert.

## Added after asking the silo session
- Launching a station part still turns the camera to the station, now through `CameraController.FocusOn`. A satellite launch does not.
- Before `OrbitMenu` goes, every reason it gives for a blocked launch (orbit or station full, no power or water, fire, repair) must be readable in the silo's own menu or Info.
- Update `AgentScripts/DistrictCheck.cs` to the new controls, and the silo and station sections of `docs/districts.md`.

## Changed after the design review (1 pass, all findings accepted)
- The map is a **world-space canvas** fixed at the planet's centre, sorted above the buildings and below the held card. It replaces the overlay canvas at -20, so held cards stay visible, interiors don't fade it and the camera doesn't move it. It is created at start.
- Menus of bunkers and tunnels refresh when their state changes. The alarm is two explicit commands, `CallDrill` and `AllClear`, instead of a toggle. Repair and Rebuild recheck that the bunker is still standing or collapsed.
- `FocusOn` takes a point. The arrow, the menu and the highlight all use `SelectionShape`. Follow is hidden while someone is sheltered. The bunker's transform stays at the street, because evacuation uses it.
- The upper pan limit follows `Orbit.Altitude` (about 10.5).
- Bunkers and tunnels keep the zoom when tapped, like buildings.
- The zoom fade ends at the snap threshold.
- "Find station" goes under Launch. The sheltered count goes to the bunker's Info, the train counts to the subway station's Info.
- Voices and panic calls are muffled underground too. Departure texts are cached per second, and the subway is skipped while out of view.
- `FacadeOpeningTests` and `BuildingRepairTests` skip prefabs without a `Building`.

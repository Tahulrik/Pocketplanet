# Station range, core upgrade and upgrade confirmation

First part of the [station upgrades](../specs/2026-12-31-emergency-station-upgrades-design.md).

Ulrik, 2026-12-31: "I also need to be able to see the range of a hospital etc every time i try and place one. Upgrading should probably show how much the range upgrades and have a little tooltip and a confirmation option as there is with demolish before the upgrading begins". Earlier the same day: "An upgraded building gives better service range". Also decided: crews take the train beyond their station's range.

## Range

- Measured on foot along the ground, each way from the station, and stops at the shore. New station: 3 units. Upgraded: 5. The continents on the current planet are 9.3 to 9.5 units wide and the planet is 48 around, so the earlier proposal (6 and 10) would have covered a whole continent from the start and shown no growth.
- On its own continent a station serves what is within that walking distance, whether or not a subway stop stands there. On another continent it serves what `Subway.Connects` reaches. A train shortcut on the own continent never extends the range, otherwise one stop would make the range and its upgrade meaningless.
- An emergency no station serves is not answered. Fainted people wake by themselves after 2 minutes. Injured people stay injured until a hospital covers them. Fires and crimes run their course.
- `EmergencyStation.Answer` asks `Serves` before anything that scans, because unanswered calls now come back every second. Stations are kept in a list instead of searched for.
- `EmergencyStation.NearestFreeStation` picks among stations that serve the target, otherwise ranked as today. A crew member that finishes a job picks its next one only among targets its own station serves (`HealPerson.NearestPatient`, `CatchCriminal.NearestCriminal`, `FireFightAction.GetNewTarget`). A chase that leaves the range goes on. A patient is still carried to the medic's own hospital.

## Core upgrade

- 6 points, once per station: range 3 to 5, +100 current and maximum health, a building picture two floors taller on the same plot. Instant for now. Unavailable during a fire, a repair or construction, or with too few points.
- `StationCore` (new, plain): upgraded or not, and the range. `EmergencyStation` owns one and exposes `ServiceRange`, `Serves(target)`, `CanUpgradeCore`, `TryUpgradeCore(payer)`.
- Taller pictures: `Resources/StationFronts/{Hospital,FireStation,Police}Large.png`, 300 pixels higher. `FacadeMap` gets their windows and `WorkplaceLayout.Opening` their room area. `ResetFacadeEffects`, and the collider are redone as `ResortFront` does. `BuildingLife` replaces its own roof flag.

## Showing the range

- `ServiceArea.Around(land, arc, range)` (new, Planet assembly): the stretch of rim a station covers, clipped at the shore.
- `RangeBand` (new): draws a stretch as a soft band behind the buildings with a bright line along the ground, plus the added stretches in a second colour.
- `RangeDial` (new): the whole planet as a small ring with the station on top, because up close the range is wider than the screen. `RangeView` shows band and ring together.
- `RangePreview` (new): sits on the object that follows the finger while a station is placed, and draws the band at the real landing place each frame.
- While the upgrade question is open, the band shows the current range and the growth.

## Confirmation

- `ContextAction.AskFirst(text, preview)`: pressing the action shows the text in the info panel and replaces the choices by Cancel and Confirm. Cancel returns to the choices, or closes when the action was in the first ring. Confirm runs the action. `preview(true)` when the question opens, `preview(false)` whenever it closes for any reason: answer, another button, deselecting, the menu hiding or being rebuilt.
- Used for the station, house and silo upgrades. Other threads add it to shops, resorts and rooms.

## Tests to write

Edit Mode: area clipped at the shore, across arc zero, in the sea. Play Mode: a station ignores a target outside its range and answers it after the upgrade; the upgrade is charged once and refused with too few points; confirmation runs only on Confirm, and the preview always ends.

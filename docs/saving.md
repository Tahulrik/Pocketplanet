# Saving

There is one save file, `city.json` in `Application.persistentDataPath`. The game writes it by itself and continues it at the next start. The code is in `Pocketplanet/Assets/Scripts/Saving`, the rules and reasons are in the [design](superpowers/specs/2026-12-31-save-system-design.md).

`CityStart` reads the file before `PlanetHost` generates the landscape. A new city's `Landscape` section holds the climate seed for its biomes and mountains. Cities without that section keep their original terrain and mountain placement, including on later saves. `CitySaver` uses the same loaded data to restore the town after district setup.

The [crime system](daily-events.md#crime-and-police) stores hideout rooms on buildings and roles and recruiting sites on residents. The `Criminals` section holds independent offenders, wanted suspects and remaining time in police cells. A chase or escort resumes as a wanted suspect on the street. Older cities start without hideouts.

Special actions save the number used and, once depleted, a UTC deadline in Unix seconds. Residents retain this history even while they have no special role. The device clock determines elapsed real time.

## Adding something

- **A new building type** saves itself through its prefab. Only what makes it more than its prefab needs code: override `SaveUpgrades` and `LoadUpgrades` in a partial class in `Saving/Buildings`, and `ResumeWork` for work that was under way. Levels of rooms, health, wealth, repair, fire and abandonment are already covered.
- **A new value on something that is saved**: one `Set` where it is saved and one read with a default where it is loaded. Older saves then get the default.
- **A new system**: a class that implements `ISavedPart` and one line in `CityArchive`. `Place` puts things into the world, `Restore` gives them their state one frame later. Order matters: what others refer to comes first.

## Rules

- Never rename a saved name, an enum value that is saved, a building prefab, or a shop type. Old saves look for them.
- Enums that are saved as numbers (`StationModule`, `SiloPart`, `StationPart`, `BudgetEvent`) only get new values at the end.
- Apply upgrades through the code that applies them in play, without the payment, so a benefit is defined in one place.
- What can be derived from the rest is not saved.
- Debug cheats must not reach the file. Save the real value, or call `CitySaver.Stop`.
- Code that changes the city by itself waits while `CitySaver.IsLoading`.

## In the editor

The city is saved only when the editor window has the focus as Play starts, so Play Mode started from the command line starts a new game. [Test levels](test-levels.md) are never saved. The menu `Pocket Planet` has a switch and an item that deletes the saved city. Tests and scripts that need a save set `SaveLocation.Trial` to a file of their own.

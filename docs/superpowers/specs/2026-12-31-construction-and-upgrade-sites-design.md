# Construction sites and upgrades

**Why:** construction sites were flat old artwork, home upgrades looked like new construction, and shop upgrades happened
at once and could be switched around.

## Rules

- **New building:** blue tarps, red and white barrier, crane.
- **Work on a building that is already there** (home upgrade or downsizing, shop upgrade, repair): green, no crane.
  It goes up like the blue sites: poles first, then tarp bay by bay, two thirds of a second per step. It stands until the
  work is done and comes down in about a third of the time. No arrow, and the building holds still behind it.
  This also holds for rooms, repairs and bridges.
- **Shop upgrades take time:** see [construction times](2027-01-01-construction-times-design.md), which holds for every time in this document. The points are paid when it starts.
  The shop stays open and keeps selling its old goods behind the scaffolding. The new trade opens when it is done.
- A fire pauses the work. Losing the shop (destroyed or abandoned) ends it and the points are lost.
- No repair, second upgrade or budget demotion while it runs.
- Free upgrades from budget events also take the time. An event looking for missing goods counts what is being built.
- **Shop upgrades are permanent:** a shop never changes to another branch. A bad budget week can still take a level, and
  the shop can then only be built back to what it was. Once it is back, it can go on to further levels.

- **Room upgrades take time:** Only that room is covered; it keeps its old level and
  bonus until it is done, and people use another room if there is one. When a shop upgrade replaces the rooms, it finishes running room work first.
- **Every upgrade asks first:** the tooltip names the result and the time, with Cancel and Confirm. In a room, the Upgrade
  button turns into Confirm; closing the popup cancels.
- A finished shop upgrade waits while the player is inside that shop, because the open view shows the old rooms.

## Build

- Artwork: the five `Building_Constructionsite_*` sheets redrawn as pixel art, same ids and width, one
  texel per art pixel.
  Green copies in `Resources/UpgradeSites`. `UpgradeSiteLook` swaps each blue sprite for the green one of the same name
  after the animator has run.
- `Building_ConstructionSite.IsUpgrade`: green look instead of the crane. Only older saves still have one; a house is now upgraded in place.
- `CoverStages` is the clock of every cover, `ScaffoldPlan` says which bays hang at each stage.
- The covers are tarp: tied at eyelets, sagging, creased, with a loose hem. `TarpPattern` draws it for `WorkScaffold` and
  `RoomSite`; the site sheets follow the same rules.
- `UpgradeWork.Begin(building, seconds, ended)` (component, like `BuildingRepair`): time, pause, finish, for any building.
  Raises the building's `IWorkCover` and reports whether the work was completed.
- `Building.IsUnderWork`: repair, or for a shop also an upgrade. The guards for repairs, shop upgrades, demotion and
  budget events use it.
- `Building_Normal_Service_Store.Upcoming`: the branch being built. `Commitment`: the furthest branch chosen.
  `Offers(next)`: a child of the current branch, on the way to `commitment` when that lies ahead.
- `BuildingActionProvider`, `SelectionNameplate`: "Upgrading". Shop choices use the shared `ContextAction.AskFirst`;
  `RoomInspector` asks on its own button.
- `RoomWorks` (on the game handler) carries on every room upgrade. `InteriorRoom.IsUnderConstruction` and `Progress`;
  `RoomSite` draws the cover, and its barrier fills up with the progress.

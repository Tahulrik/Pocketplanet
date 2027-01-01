# Building interiors

Select a building in city view and choose **Inside**, or double-tap its façade. At the bank choose **Rooms** for the cutaway. **Inside** and double-tapping the bank open the finance dialog.

The cutaway opens with no room selected. Tap a room to light it up and see its level, next upgrade, benefits and price in a pop-up. Tapping a person moves the pointer to them and adds a glow at their feet. Their pop-up offers the same actions as the round menu in the city (`CitizenActionProvider.For`, with an `IPersonScreen` for where the player is): **Follow**, **Edit**, **Job**, **Home** and **Info**. Add a new action there and both get it. **Job** and **Home** go out to the city (`PlacePicker`): every building that fits lights up in all layers, a tap on one asks for the exact place in it, and then the camera returns, also back inside. Whoever is replaced never swaps: they are free for any job by the usual priority (`JobPost.TryAssign`), or look for another home (`HomeChange`, `Rehousing`). Another thing to pick a building for is a new `IPlaceChoice`. Special guests carry a **Guest** tag inside and in the city, and only have Follow and Info. Tap the count in the top corner for the roster. Busy workplaces show four people per page.

Tap another room to change the selection. Close the pop-up with **×**, a tap on the background or Escape. Drag with one finger to move the view. It stays where you let go, and the whole building can also be moved a little. Spread two fingers to zoom in, up to three times. A drag never selects the room under the finger.

Go back to the city with the same gesture that changes layer: two fingers up or down. **City** and pinching the whole building smaller also leave. A short pinch previews the zoom and springs back when released. The city view and the active layer are as they were.

On a PC, drag with the mouse and zoom with the wheel. Leave with Tab, Shift + wheel, or by scrolling out once the whole building is in view. Alt + drag simulates the two-finger gesture in the editor.

[Townhouse](superpowers/previews/house-townhouse.png) · [Kitchen pop-up](superpowers/previews/house-kitchen.png) · [Phone view](superpowers/previews/house-phone.png) · [Resident details](superpowers/previews/house-resident.png) · [Visitor](superpowers/previews/house-visitor.png) · [Upgraded living room](superpowers/previews/house-upgraded.png)

## Camera and cutaway

The city camera turns to face the selected building and adjusts its orthographic size to fit the whole cutaway between the controls. If the view is already closer than that, the camera pulls back enough to show the roof and entrance. Neighbours and the planet fade together. The original building stays on its plot at its usual scale. Entering ends any active citizen follow so leaving restores the previous city view.

Wide fronts have two rooms per floor and narrow ones stack their rooms. `HouseCutaway.WindowArea` defines the opening in sprite coordinates for the two townhouse shapes, apartments and high-rises. When changing a façade, check its cornice and side trim against those bounds and its door against `FrameEntrance`.

## Damage

![A damaged house with one wrecked room](superpowers/previews/interior-damage-light.png) ![A wrecked house](superpowers/previews/interior-damage-heavy.png)

Each hit lands in a random room and spills into the next one when that room has nothing left. A room looks damaged below 70% of its share of the building's health and wrecked below 35%. The outside uses the same limits for the whole building, so one room can be wrecked while the building still looks whole. Repairing the building restores every room.

Select a building in the city to see **Damaged** or **Wrecked** after its name. Residents lose 5 happiness in a damaged home and 10 in a wrecked one. A visitor gets the penalty of the building they are in if it is worse than their home's.

`RoomDamage` divides the damage between the rooms and `ScarPattern` draws it over the room pictures. Run `InteriorDamageCheck.Run` for captures and `InteriorDamageCheck.Visitors` for the visitor penalty.

## Wealth

![Abysmal, poor, modest, comfortable, wealthy, and a wrecked comfortable home](superpowers/previews/wealth-levels.png)

Buildings are abysmal, poor, modest, comfortable or wealthy, and start modest. Wealth changes the look of the rooms, and decides how far rooms in homes can be upgraded. Choose **Info** on a building to see its level and what it needs to grow.

A home grows slowly while somebody who lives there has a job in a building that does business, and its residents are happy enough. Where the work is doesn't matter, and breaks and the way to work count too. Shops and stations never make the homes around them wealthier ([why](superpowers/specs/2027-01-01-worker-wealth-design.md)). Any other building grows while enough homes stand nearby and their residents are happy enough. Nearby means about four small houses to each side. Without a job or neighbours growth only stops, and nobody gets poorer. Growth pauses in a week over budget. A good budget event raises one building regardless. Bad ones lower a quarter or half of the city.

The numbers are in `WealthRules` and the look in `WealthPattern`. See the [design](superpowers/specs/2026-12-31-building-wealth-design.md). Run `WealthCheck.Run` for captures of a home and a shop at every level.

## Workplace rooms

[Bakery](superpowers/previews/interior-bakery.png) · [Power plant](superpowers/previews/interior-power.png) · [Missile silo](superpowers/previews/interior-silo.png) · [Launch bay](superpowers/previews/interior-launch.png) · [Launch bay on phone](superpowers/previews/interior-launch-phone.png)

Shops, the restaurant, the bank, both utility plants, emergency services and the missile silo share the room interactions and one-point upgrade price. Room levels last for the lifetime of the building within the current session. Workplaces show the people currently inside and use their actions to distinguish customers, staff and emergency responders. The simulation tracks workplace visits at building level, so visitors appear in the main room.

| Upgrade effect | Level 2 | Level 3 |
| --- | --- | --- |
| Shop and restaurant sale value, paid by the customer | +10% | +20% |
| Bank reserve recovery rate | +50% | +100% |
| Damage reduction in protected buildings | 10% | 20% |
| Reinforcement added to current and maximum health | +25 | +50 total |
| Missiles in stock | +1 | +2 total |

The launch bay stays locked and empty until the silo has a missile launcher. See [the spaceport](districts.md#spaceport) for its slots. The silo uses its surface structure and missile sprite. Its opening extends below the building’s origin. The camera fits the combined bounds of the surface and underground sections. Underground space is local to this cutaway. It has no separate construction row or bunker placement rules yet.

`RoomPlans` and `HomePlan` map the rooms to the [storeys of each front](building-scale.md#storeys-and-rooms). `WorkplaceLayout` does it for the silo and the hangar. `WorkRooms.png` contains four columns and four rows of rooms per level in `WorkplaceArt` order, with the three levels stacked vertically.

## Residence balance

A home has four, six or eight rooms, depending on its [plot](plots.md). The first four are one of each kind. A bigger plot adds a guest room, a den, a hobby room and a dining room with the bonuses of a bedroom, living room, study and kitchen. Each room starts at level 1. Spending one game point buys the next level. The bonus at the new level replaces the previous bonus.

Level 2 needs a Comfortable home (20 wealth) and level 3 a Wealthy one (60). When the wealth of a home falls below that, its rooms drop to the level it can still afford, and an upgrade that was under way is stopped and paid back. Rooms only drop while wealth is falling, so homes from before this rule keep theirs until then. Other buildings have no such limit.

| Room | Level 2 | Level 3 | Effect |
| --- | --- | --- | --- |
| Bedroom | Cotton quilt +2 | Canopy bed +4 | Comfort while resting |
| Study | Reading chair +1 | Home library +3 | Happiness after reading |
| Living room | Plush sofa +3 | Fireside lounge +6 | Comfort while relaxing |
| Kitchen | Breakfast nook +1 | Family table +3 | Happiness after eating |

Comfort ends when the citizen leaves. Visits lift happiness to 60 at most, on a scale from -100 to 100 that starts at 10. An interrupted visit earns no happiness. House expansion transfers furniture through the construction site. Demolition removes it. The game keeps room levels in memory for the current session.

## Simulation

Civilians start at home, leave to run errands and usually return home after two other task choices. On a quarter of those returns they look for the nearest occupied neighbour with room for a visitor. A stay lasts 14 to 26 seconds. A visitor needs a host at arrival. Each home accepts one visitor at a time. Residents and visitors use the least occupied rooms, and visits continue while the interior is closed.

The cutaway reuses the house façade and each present citizen's existing sprite layers. The furniture atlas in `Assets/Resources/HomeRooms.png` has one column per `RoomKind` in enum order and one row per level from top to bottom. To change balance or item names, edit `HomeRooms.cs`.

## Verification

Run `WorkplaceCheck.Run` from `AgentScripts/WorkplaceCheck.cs` in a fresh Main scene to open each special and utility prefab, stage customer visits, inspect rooms and test paid upgrades. The scenario spends points and demolishes its test buildings.

Run `WorkplaceCheck.CheckHospitalReturn` separately in a fresh Main scene. It has someone faint beside a hospital and checks that they are admitted, leave healthy, and that the returning paramedic appears exactly once in the hospital roster.

Run `InteriorViewCheck.Run` from `AgentScripts/InteriorViewCheck.cs` in Play Mode to replay dragging, zooming and leaving with fingers.

Run `HouseCheck.Run` from `AgentScripts/HouseCheck.cs` in a fresh Play Mode session of the Main scene. This scenario spends points, stages visits and replaces or demolishes test houses. It checks camera zoom and return, placement relative to a neighbour, room alignment for all three house sizes, the on-screen buttons, gesture entry, occupancy, mood changes, interruption, recovery, affordability and furniture transfer. It simulates two touches to check pinch cancellation, return to the city and suppression of accidental taps during release. It writes Game view captures to the project's Temp directory.

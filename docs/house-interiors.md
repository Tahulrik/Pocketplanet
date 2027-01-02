# Building interiors

Select a building in city view and choose **Inside**, or double-tap its façade. At the bank choose **Rooms** for the cutaway. **Inside** and double-tapping the bank open the finance dialog.

The cutaway opens with no room selected. Tap a room to light it up and see its level, next upgrade, benefits and price in a pop-up. Tapping a person moves the pointer to them and adds a glow at their feet. Their pop-up offers the same actions as the round menu in the city (`CitizenActionProvider.For`, with an `IPersonScreen` for where the player is): **Follow**, **Edit**, **Job**, **Home** and **Info**. Add a new action there and both get it. **Job** and **Home** go out to the city (`PlacePicker`): every building that fits lights up in all layers, a tap on one asks for the exact place in it, and then the camera returns, also back inside. Whoever is replaced never swaps: they are free for any job by the usual priority (`JobPost.TryAssign`), or look for another home (`HomeChange`, `Rehousing`). Another thing to pick a building for is a new `IPlaceChoice`. Special guests carry a **Guest** tag inside and in the city, and only have Follow and Info. Tap the count in the top corner for the roster. Busy workplaces show four people per page.

Tap another room to change the selection. Close the pop-up with **×**, a tap on the background or Escape. Drag with one finger to move the view. It stays where you let go, and the whole building can also be moved a little. Spread two fingers to zoom in, up to three times. A drag never selects the room under the finger.

Go back to the city with the same gesture that changes layer: two fingers up or down. **City** and pinching the whole building smaller also leave. A short pinch previews the zoom and springs back when released. The city view and the active layer are as they were.

On a PC, drag with the mouse and zoom with the wheel. Leave with Tab, Shift + wheel, or by scrolling out once the whole building is in view. Alt + drag simulates the two-finger gesture in the editor.

[Townhouse](superpowers/previews/house-townhouse.png) · [Kitchen pop-up](superpowers/previews/house-kitchen.png) · [Phone view](superpowers/previews/house-phone.png) · [Resident details](superpowers/previews/house-resident.png) · [Visitor](superpowers/previews/house-visitor.png) · [Upgraded living room](superpowers/previews/house-upgraded.png)

## Camera and cutaway

The city camera turns to face the selected building and adjusts its orthographic size to fit the whole cutaway between the controls. If the view is already closer than that, the camera pulls back enough to show the roof and entrance. Neighbours and the planet fade together. The original building stays on its plot at its usual scale. Entering ends any active citizen follow so leaving restores the previous city view.

New homes have an upstairs bedroom and a study beside the entrance. The first expansion opens four, six or eight rooms according to plot width. Downsizing and reopening a saved city preserve furnished rooms. `HomePlan` divides the two occupied storeys at window gaps.

`RoomPlans` measures workplace openings in source pixels from the bottom left. The robot's control room and spare parts occupy the two floors beside its parking bay. Transit halls keep their waiting seats. The missile silo has a separate underground layout for its launch bay, control room and supply bunker.

## Damage

![A damaged house with one wrecked room](superpowers/previews/interior-damage-light.png) ![A wrecked house](superpowers/previews/interior-damage-heavy.png)

Each hit lands in a random room and spills into the next one when that room has nothing left. A room looks damaged below 70% of its share of the building's health and wrecked below 35%. The outside uses the same limits for the whole building, so one room can be wrecked while the building still looks whole. Repairing the building restores every room.

Select a building in the city to see **Damaged** or **Wrecked** after its name. Residents lose 5 happiness in a damaged home and 10 in a wrecked one. It costs that once, when the damage is done.

`RoomDamage` divides the damage between the rooms and `ScarPattern` draws it over the room pictures. Run `InteriorDamageCheck.Run` for captures and `InteriorDamageCheck.Visitors` for the visitor penalty.

## Wealth

![Abysmal, poor, modest, comfortable, wealthy, and a wrecked comfortable home](superpowers/previews/wealth-levels.png)

Buildings look abysmal, poor, modest, comfortable or wealthy, and start modest. That is only their look. People and workplaces have wealth levels from 0 to 3. Choose **Info** on a building or a person to see theirs.

- **A person** always has the level of the place where they work, 1 to 3, or 0 without a job (`PersonWealth`). It is no number of its own. Workplaces without levels count as 1. The end of a shift doesn't end the job: somebody keeps it until they start elsewhere, can't get there any more, or the place is gone. Nobody has money, and nobody is paid.
- **A home** stands for its wealthiest resident, a workplace for its own level. In points that is -10, 10, 55 and 100 for the levels 0 to 3 (`WealthStanding`). Any other building looks like the average of the city.
- **A building** moves towards its points by 40 in 30 seconds (`BuildingWealth`). The budget, the mafia or a royal present push it up or down by 40 on top. That wears off in 6 minutes, and a loss only within the budget. It changes looks and the city's reading, never somebody's level.

The look is in `WealthPattern`. See the [design](superpowers/specs/2027-01-01-wealth-levels-design.md). Run `WealthLevelsCheck.Run` to follow the levels of a city and to pick room upgrades in a home.

## Workplace rooms

[Bakery](superpowers/previews/interior-bakery.png) · [Power plant](superpowers/previews/interior-power.png) · [Missile silo](superpowers/previews/interior-silo.png) · [Launch bay](superpowers/previews/interior-launch.png) · [Launch bay on phone](superpowers/previews/interior-launch-phone.png)

Shops, the restaurant, the bank, both utility plants, emergency services and the missile silo share the room interactions and one-point upgrade price. Room levels last for the lifetime of the building within the current session. Workplaces show the people currently inside and use their actions to distinguish customers, staff and emergency responders. The simulation tracks workplace visits at building level, so visitors appear in the main room.

| Upgrade effect | Level 2 | Level 3 |
| --- | --- | --- |
| Bank: happiness for each customer, once | +1 | +2 |
| Damage reduction in protected buildings | 10% | 20% |
| Reinforcement added to current and maximum health | +25 | +50 total |
| Missiles in stock | +1 | +2 total |

The launch bay stays locked and empty until the silo has a missile launcher. See [the spaceport](districts.md#spaceport) for its slots. The silo uses its surface structure and missile sprite. Its opening extends below the building’s origin. The camera fits the combined bounds of the surface and underground sections. Underground space is local to this cutaway. It has no separate construction row or bunker placement rules yet.

`WorkplaceLayout` maps the openings and room positions. `WorkRooms.png` contains four columns and four rows of rooms per level in `WorkplaceArt` order, with the three levels stacked vertically.

## Shop rooms

A new shop has two rooms. When it reaches a higher trade level, a medium plot gains an extra counter and a wide plot also gains a security desk. Changing trade keeps the unlocked rooms and their upgrades.

Every upgrade of a room in a shop or restaurant adds what the player picks (`ShopRoom`), on top of what the room gives already:

- **More stock:** 5 more items.
- **More workers:** a job for 1 more worker. Each one at work [restocks](shops.md#stock), so the shop fills faster.
- **More happiness:** 1 more for every customer, once.

In cities from before the picks, sales rooms and counters got more happiness, stockrooms and pantries more stock, and security desks a worker. The extra building health and the damage reduction that stockrooms and security desks gave are gone.

## Residence balance

A home has four, six or eight rooms, depending on its [plot](plots.md). The first four are one of each kind. A bigger plot adds a guest room, a den, a hobby room and a dining room. Each room starts at level 1, and one game point buys the next level.

Every time the player picks what the new level adds, and it adds to what the room gives already (`HomeRoom`):

- **More people:** room for 1 more resident. It can't be picked while the city is full.
- **More happiness:** 2 more for everybody who visits the room, once.

Level 2 needs a resident with a level 2 job, level 3 one with a level 3 job. The same goes for turning a house into flats or a tower. A home never loses a level or a resident because somebody's job got worse. Whoever's job level is then too low for the home is [very unhappy](city-vitals.md) until their job is fixed. Whoever loses their job gets another one of the level of their home, if there is one they can reach. Otherwise they take lower work. Nobody who has a job is sent to work below the level of their home, except to a power or water plant without anybody else.

When a home is destroyed or abandoned, its residents move to the nearest free place they can get to (`Rehousing`), and to one they would be content in first. Without a free place they leave the city for good and their jobs are open. The same goes for somebody whose place the player gives to another person, and the pop-up says so. Nobody is ever without a home. A new home brings new people.

Rooms in cities from before the picks got more people for bedrooms and guest rooms, and more happiness for the others.

Everybody gets the happiness of a room once and keeps it. Happiness goes from -100 to 100 and starts at 10. An interrupted visit earns no happiness. House expansion transfers furniture through the construction site. Demolition removes it. The game keeps room levels in memory for the current session.

## Simulation

Civilians start at home, leave to run errands and usually return home after two other task choices. On a quarter of those returns they look for the nearest occupied neighbour with room for a visitor. A stay lasts 14 to 26 seconds. A visitor needs a host at arrival. Each home accepts one visitor at a time. Residents and visitors use the least occupied rooms, and visits continue while the interior is closed.

The cutaway reuses the house façade and each present citizen's existing sprite layers. The furniture atlas in `Assets/Resources/HomeRooms.png` has one column per `RoomKind` in enum order and one row per level from top to bottom. To change balance or item names, edit `HomeRooms.cs`.

## Verification

Run `WorkplaceCheck.Run` from `AgentScripts/WorkplaceCheck.cs` in a fresh Main scene to open each special and utility prefab, stage customer visits, inspect rooms and test paid upgrades. The scenario spends points and demolishes its test buildings.

Run `WorkplaceCheck.CheckHospitalReturn` separately in a fresh Main scene. It has someone faint beside a hospital and checks that they are admitted, leave healthy, and that the returning paramedic appears exactly once in the hospital roster.

Run `InteriorViewCheck.Run` from `AgentScripts/InteriorViewCheck.cs` in Play Mode to replay dragging, zooming and leaving with fingers.

Run `HouseCheck.Run` from `AgentScripts/HouseCheck.cs` in a fresh Play Mode session of the Main scene. This scenario spends points, stages visits and replaces or demolishes test houses. It checks camera zoom and return, placement relative to a neighbour, room alignment for all three house sizes, the on-screen buttons, gesture entry, occupancy, mood changes, interruption, recovery, affordability and furniture transfer. It simulates two touches to check pinch cancellation, return to the city and suppression of accidental taps during release. It writes Game view captures to the project's Temp directory.

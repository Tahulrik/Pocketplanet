# Building ranges

A building that only helps what stands close enough shows its range while its card is held, while it is moved and while it is selected.

The view is kept simple, as Ulrik asked on 2027-01-01 after a first version with a line, end posts, a small planet and label panels: a slight light on the ground for the reach, a bright edge around each building affected, and the effect as an icon with a short text above it. Add nothing else to it. While the player is asked about an upgrade, the ground it would add is yellow.

| Building | Range |
| --- | --- |
| Hospital, police, fire station, military base | 3 on foot, 5 at level 2 and 7 at level 3. With a garage 8 by road (tank 12), with a helipad the whole planet |
| Factory | 8, 10 or 12 by road, by level, for its deliveries |
| Shops and restaurants | 4, 6 or 8 on foot, by plot |
| Backup generator | 6, 8 or 10 each way, by level |
| Bunker entrance | 3.5, from where people run to it in danger |
| Power and water plants | 4 on foot, where they lower happiness. Their supply reaches the whole planet |

A range on foot ends at the shore, one by road crosses bridges. Crews also take trains, ships and planes to other continents, which the range leaves out.

The missile silo shows none, as it serves the whole planet. Homes show none either, but they do have effects, see below.

A new building with a range implements `IHasRange`. `SelectedRange` shows it for the selected building, `EffectPreview` while a building looks for a place.

## Effects while placing and moving

The camera zooms out until the widest range of the building fits, measured to its farthest end as it is lopsided near a shore, with some spare ground while a card is held away from the middle of the screen, lights up every building it would change and shows what happens above each. Once it is placed, moved or cancelled the camera goes back to the view from before. `CameraController.OpenOverview` and `CloseOverview` do that. A building without a range, or with the whole planet as its range, gets the distance at which neighbours raise each other's wealth.

| Icon | Text | Meaning | Rule |
| --- | --- | --- | --- |
| Gold | +, ++ | One plus for each level the building could now rise, if its people are happy enough. Only homes do this, for the other buildings near them, as homes get wealthier from the jobs of their residents | `WealthEffect`, within 2.5 |
| Gold | 1/2 | The next level needs more homes nearby. In red: growth stops, as a neighbour moves away | `WealthEffect` |
| Face | −10 | A factory (10), power plant (8) or water plant (5) within 4 on foot. Only the worst one counts | `HappinessEffect` |
| Face | +5 | A kind of shop that the home or workplace did not have in range yet. On a new home everything that changes the mood there is one number | `ShopEffect`, `HappinessEffect` |
| Pizza | +, None | A home gets its first food shop in range, or has none and goes hungry | `ShopEffect` |
| Crate | +20% | More income: one of the four nearest shops that sell what the factory makes, within 8 by road. Any further ones only get their goods, a plain + | `GoodsEffect` |
| Crate | None | The shop would close, as some factory makes its goods but none supplies it. The factory also tells how many, as they may be far away | `GoodsEffect` |
| The building's own icon | +, ++ | Help from a station, entrance or generator. ++ for a building nobody of the kind covers yet, + where there is one already | `CoverEffect`, the range of the building |

A bunker entrance covers nobody where it leads to no bunker. It says "No bunker yet" in red there instead.

Green is good, red is bad. The icons below the street are for the building itself, as the finger covers what is above it. Labels that would overlap are lifted, the short ones last. While moving, what the old neighbours lose shows too. Wealth already reached is never lost this way.

A card held near the side of the screen turns the planet. Only the direction from the planet's centre decides the spot, so the finger can stay in the sky and leave the ground in view.

A new building that bothers the homes around it implements `IBadNeighbour` and registers with `NeighbourNuisance`. One that doesn't implement it bothers nobody.

A new kind of effect is an `IEffectRule` in `EffectSurvey` and a picture in `EffectIcons`. A building that looks after others in its range implements `ICoversBuildings`.

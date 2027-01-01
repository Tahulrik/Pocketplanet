# Building ranges

A building that only helps what stands close enough shows its range while its card is held, while it is moved and while it is selected.

- A light stands above the ground it reaches, a line follows the curve below the street and a post marks each end. They keep their size on the screen at any zoom.
- The small planet at the top left shows the same range, as its ends often lie outside the screen.
- Yellow is what an upgrade would add, while the player is asked about it.

| Building | Range |
| --- | --- |
| Hospital, police, fire station, military base | 3 on foot, 5 at level 2 and 7 at level 3. With a garage 8 by road (tank 12), with a helipad the whole planet |
| Factory | 8, 10 or 12 by road, by level, for its deliveries |
| Shops and restaurants | 4, 6 or 8 on foot, by plot |
| Backup generator | 6, 8 or 10 each way, by level |
| Bunker entrance | 3.5, from where people run to it in danger |

A range on foot ends at the shore, one by road crosses bridges. Crews also take trains, ships and planes to other continents, which the range leaves out.

Power and water plants and the missile silo show none, as they serve the whole planet. Homes show none either, but they do have effects, see below.

A new building with a range implements `IHasRange`. `SelectedRange` shows it for the selected building, `EffectPreview` while a building looks for a place.

## Effects while placing and moving

The camera zooms out until the widest range of the building fits, lights up every building it would change and labels what happens. Once it is placed, moved or cancelled the camera goes back to the view from before. `CameraController.OpenOverview` and `CloseOverview` do that. A building without a range, or with the whole planet as its range, gets the distance at which neighbours raise each other's wealth.

| Label | Meaning | Rule |
| --- | --- | --- |
| Wealth +, ++ | One plus for each level the building could now rise, if its people are happy enough | `WealthEffect`, within 2.5 |
| Wealth 1/2 | The next level needs more neighbours. In red: growth stops, as a neighbour moves away | `WealthEffect` |
| Happiness −10 | Smoke of a factory within 4 on foot. Only the worst one counts | `HappinessEffect` |
| Happiness +5 | A kind of shop that the home or workplace did not have in range yet. On a new home everything that changes the mood there is one number | `ShopEffect`, `HappinessEffect` |
| Food, No food shop | A home gets its first food shop in range, or has none and goes hungry | `ShopEffect` |
| Income +20% | One of the four nearest shops that sell what the factory makes, within 8 by road. Any further ones only get their goods | `GoodsEffect` |
| No goods | The shop would close, as some factory makes its goods but none supplies it. The factory also tells how many, as they may be far away | `GoodsEffect` |
| Fire safety, Police, Medical care, Defense, Shelter, Backup power | ++ for a building nobody of the kind covers yet, + where there is one already | `CoverEffect`, the range of the building |

A bunker entrance covers nobody where it leads to no bunker. It says "No bunker yet" in red there instead.

Green is good, red is bad. The label below the street is for the building itself. While moving, what the old neighbours lose shows too. Wealth already reached is never lost this way.

A card held near the side of the screen turns the planet. Only the direction from the planet's centre decides the spot, so the finger can stay in the sky and leave the ground in view.

A new kind of effect is an `IEffectRule` in `EffectSurvey`. A building that looks after others in its range implements `ICoversBuildings`.

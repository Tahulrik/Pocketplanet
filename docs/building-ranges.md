# Building ranges

A building that only helps what stands close enough shows its range while its card is held, while it is moved and while it is selected.

- A light stands above the ground it reaches, a line follows the curve below the street and a post marks each end. They keep their size on the screen at any zoom.
- The small planet at the top left shows the same range, as its ends often lie outside the screen.
- Yellow is what an upgrade would add, while the player is asked about it.

| Building | Range |
| --- | --- |
| Hospital, police, fire station, military base | 3 on foot, 5 after the upgrade. With a garage 8 by road (tank 12), with a helipad the whole planet |
| Factory | 8 by road, for its deliveries |
| Backup generator | 6 each way |
| Bunker entrance | 3.5, from where people run to it in danger |

A range on foot ends at the shore, one by road crosses bridges. Crews also take trains, ships and planes to other continents, which the range leaves out.

Power and water plants, the missile silo, shops and homes show none. Plants and silos serve the whole planet.

A new building with a range implements `IHasRange`. `SelectedRange`, `RangePreview` and `MoveSpotPicker` show it with a `RangeView`.

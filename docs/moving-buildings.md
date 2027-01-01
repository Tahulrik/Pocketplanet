# Moving buildings

Every building above ground can be moved, the bank included: tap it, press Move, drag the planet until its shadow stands on a free plot and press "Move here".

The selector at the left edge lights the layer it lands in. Hovering over another layer there, with the mouse or a finger, switches to it at once (`LayerPicker`). The swipe with two fingers works too. A new building held from the Build menu has the same selector.

- It costs 2 points and takes as long as building it new (20 seconds to 2.5 minutes). Both are in `Buildings/Moving/MoveRules.cs`.
- Green scaffolding stands around the building and on the new plot. The building keeps working at the old place until the time is up, then it stands at the new one with everything it had.
- Both plots stay taken until then. The old one is free afterwards.
- A move can't start during a fire or other work. A fire, somebody looking inside or a spaceplane in the air makes it wait.
- The usual placement rules apply. A resort keeps its kind: ski needs a mountain with snow, a garden resort needs grassland. A bunker entrance may stand anywhere, but leads nowhere without a bunker in reach.
- A building that is destroyed during its move frees the new plot. The points are gone.
- Bunkers, vaults and generators don't move, as tunnels are tied to them.

## A building that remembers its place

Most code reads the transform each time and needs nothing. A building that keeps something fitted to its plot (an arc, a collider, a picture, children on the ground) renews it in `OnRelocated`. `ObjectionTo` refuses places that are free but wrong, People who are out of sight in it without being in `PeopleInside` belong in `Hidden`. `CanLeaveNow` holds the building back for something on its way. `Ready` must not turn false during a move.

The [design](superpowers/specs/2027-01-01-moving-buildings-design.md) has the reasons.

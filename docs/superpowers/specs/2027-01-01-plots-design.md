# Plots for shops and homes, and icons in the menus

Status: asked for by Ulrik on 2027-01-01. His words: shops can be "upgraded to different shop types as long as their prerequisite is met, and it can be done infinitely"; in the menu "you select different sizes", "different footprints for each type, that has different room allowances, so larger shops take more space but can bring better benefits"; "this should also be the case for houses. You build the footprint plot that you want, you can always upgrade the visual exterior ... but the footprint stays the same even after upgrades"; "we need some iconography to visualize what the upgrade or building is". The numbers and prerequisites are my proposal.

This replaces two older rules: shop upgrades being permanent, and homes growing from .59 to .78 wide at the last level. Work still takes time behind scaffolding and still asks first.

## Plots

| Plot | Width | Shop: price, rooms | Home: price, rooms, residents at level 1 / 2 / 3 |
| --- | --- | --- | --- |
| Small | .64 | 5, 2 rooms | 5, 4 rooms, 1 / 3 / 5 |
| Medium | .80 | 8, 3 rooms | 8, 6 rooms, 2 / 4 / 7 |
| Wide | .99 | 12, 4 rooms | 12, 8 rooms, 3 / 6 / 10 |

- `PlotSize { Small, Medium, Wide }`. `PlotRules` holds width, price and rooms. A `BuildingPlot` component on the new prefabs says which plot it is and whether it has a card. Older prefabs have none: `PlotRules.Of(building)` gives homes Small, except towers Medium; Barber and Hardware Small, Donut and Electric Wide.
- The menu offers three shops and three homes, nothing else of those kinds. The Italian restaurant keeps its own card and never changes type, because the mafia lives in that class.
- The plot is the range reserved on the planet. No upgrade, change of type or change of look reserves again. Art that is wider than the reserved range is scaled down to it, as shop fronts are today. That covers older shops of .60 and .94, and older towers.

## Shop types

`ShopType` replaces the tree in `ShopUpgrade`. A shop has one type and remembers which types it has had.

| Type | Level | Sells | Needs |
| --- | --- | --- | --- |
| General store | 1 | general goods | every new shop starts as this |
| Doughnuts, Tool shop, Barber, Electronics | 1 | as today | nothing |
| Market | 2 | food for 3 | nothing |
| Dealership | 2 | cars for 50 | Medium plot |
| Supermarket | 3 | food for 2 | Wide plot, has been a Market |
| Auto mall | 3 | cars for 30 | Wide plot, has been a Dealership |
| Car plaza | 3 | food for 3, cars for 50 | Wide plot, has been a Market or Dealership |

- Price: 1 point for level 1 and for any type this shop has had before, 25 for level 2, 35 for level 3. So a shop can go back and forth for ever. Work time depends on the level of the new type. Needs only count the first time: a type the shop has had is always open to it, whatever its plot.
- A bad budget week takes away the highest type a shop has had above level 1, also while the shop is something else at the moment, so switching to doughnuts doesn't protect it. The shop forgets that type. If it was the current one, the shop becomes the best type it has left.
- Free upgrades from budget events pick an offered type the shop hasn't had that is of a higher level or brings missing goods. They never pick one that takes food or cars away. A barber can still become a market, as before.
- All types the shop could become are listed. One whose needs aren't met is greyed out and says what it needs.

### Rooms

Every shop has the same rooms, as many as its plot allows: the sales room of its type, a stockroom (health), an extra counter (sales, +10/+20 more), a security desk (damage −10/−20%). A change of type changes names and pictures and keeps the levels. The tool shop gets its second room, so the hidden reinforcement level goes away. The bonuses of the sales room and the counter are added up.

## Homes

- Level (`buildingSize`) and plot are separate. `HomeCatalog` gives the prefab for a plot and level, and the looks (sprites) for it: 4 at level 1, 5 above.
- **Upgrade** makes the home a level higher on the same plot. It no longer asks for a style; the new home takes the look with the same number, counted round when there are fewer looks.
- **Look** (1 point, short work) changes the sprite. Residents, rooms, wealth, health and the save name of the prefab stay. Saved as `look`. The collider and everything drawn on the front are fitted again, because two of the four looks at level 1 are lower.
- A bad budget week takes a home one level down on the same plot, through `HomeCatalog`. Homes given by the budget are on a Small plot.
- The extra rooms repeat kinds: 5 second bedroom, 6 second living room, 7 second study, 8 second kitchen. The first four keep their places, so saved levels fit. Visitors are counted per room, pictures are chosen per kind.
- Older homes of level 2 are on a Small plot and can now become a narrow tower. Older towers are Medium.
- Level changes run through whatever "Update construction site visuals" is landing (residents stay while the work goes on). This design only chooses the prefab.

## Saves

- New keys: `shopType`, `shopTypes` (had before), `foodCounter`, `look`. Written by every shop and home. Names of types are saved as text and never renamed.
- A record without `shopType` is an old one. `branch` is a path such as `/Market/Supermarket`: the last name is the type, and the original trade plus every name in `branch` count as had before. `commitment` is ignored: what it names beyond `branch` was lost in a bad week. `upcoming` is a path as well. `reinforcement` becomes the level of room 2 of a tool shop.
- Every old type above level 1 built from a doughnut shop also sold food. It keeps selling it at the price it has today until its type is changed. `foodCounter` is written in every later save as well.
- Work on a type that was under way continues without asking for its needs again.
- No type is ever taken from a loaded shop because the plot is too small for it.
- Old records have fewer rooms than the plot now allows; missing ones start at level 1.
- Prefab names of existing buildings stay. New prefabs: `Shop_Small`, `Shop_Medium`, `Shop_Wide`, `Home_Small_1`, `Home_Small_3`, `Home_Medium_1`, `Home_Medium_2`, `Home_Wide_1` to `_3`.

## Daily award

`BuildingWorth` counts a shop by the level of its type and a home by its level, so the numbers for today's buildings stay the same. The plot doesn't count: a wide plot is not a level.

## Art

Generated by `AgentScripts/make-plot-art.py` from the existing fronts, by repeating or leaving out whole bays and floors and by changing colours, so the block grid and openings stay exact.

- Shops: one front per type and plot. Small is the Barber front, Wide the Bakery front, Medium the Electric front minus one bay. Each type has its own colours and its giant on the roof. Existing Hardware and Electric shops get a new front this way.
- Homes: small towers are apartments with more floors, wide fronts have one more bay, and so on.
- `FacadeMap` gets a layout for every new sprite, and every type has a front for every plot, also those the plot doesn't allow, because older shops can have them. `HouseCutaway` and `WorkplaceLayout` place rooms by plot: shops have two rooms at street level beside the door and the others on the floor above.

Fronts are loaded by name when a building needs one, and compressed like the towers are, so only the fronts in the city take up memory.

## Icons

- `BuildingIcons` loads 16 × 16 pixel symbols from `Resources/Icons`, one per building type and one per home upgrade, and uses the roof signs for shop types.
- A card shows the symbol large, the building small beside it, and its short name below. Plot cards show a shop or house symbol on a base of 1, 2 or 3 tiles.
- In the ring menu each shop type shows its symbol, and the two home actions show an up arrow over a house and a paint brush.

## Changed while building

Each look of a home is a prefab of its own, and the saved prefab name says which look a home has. No separate `look` key is needed, and another look is the same renovation as an upgrade, only shorter and without new health or residents.

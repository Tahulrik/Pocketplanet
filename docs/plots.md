# Plots: how big shops and homes are

The Build menu offers shops and homes by size, not by what they look like. The size is the plot, and a building keeps its plot for good. What stands on it can always change.

| Plot | Width | Price | Shop rooms | Shop range | Home rooms | Residents at level 1 / 2 / 3 |
| --- | --- | --- | --- | --- | --- | --- |
| Small | 0.64 | 5 | 2 | 4 | 4 | 1 / 3 / 5 |
| Medium | 0.80 | 8 | 3 | 6 | 6 | 2 / 4 / 7 |
| Wide | 0.99 | 12 | 4 | 8 | 8 | 3 / 6 / 10 |

Prices, rooms and residents are in `PlotRules`. The price and the residents are also in the prefabs, so run `MakePlots.Run` from `AgentScripts/MakePlots.cs` after changing them there.

## Cards

A card shows a symbol for what it is, a small picture of the building, its name, and one, two or three tiles for its width. `BuildingIcons` picks the symbol and `CardFace` draws the card. A home card shows a random look each time, and that is what gets built. If a neighbor on the same layer already has that look, `StreetLook` picks another one. Free homes from the budget follow the same rule. The look is saved, and **Look** changes it.

## Shops

A new shop is a general store. See [shops](shops.md) for what it can become.

## Homes

- **Upgrade** raises a home one level on the same plot: house, flats, tower. It costs 25 and then 35 points.
- **Look** gives it another front at the same level for 1 point. Health, rooms and residents stay as they are.

`HomeCatalog` finds every home prefab by plot and level. A new look needs a prefab with a `BuildingPlot` somewhere under `Resources/Buildings` and a line in `FacadeMap`. A saved home is found again by the name of its prefab, so don't rename one.

## Buildings from before there were plots

They have no `BuildingPlot`. `PlotRules.SizeOf` gives the old houses and flats the small plot, the old towers the medium one, the old barber and tool shop the small one, and the old doughnut and electronics shop the wide one.

## Pictures

`AgentScripts/make-plot-art.py` draws the fronts and boards, and `AgentScripts/make-building-icons.py` the symbols. `PlotCheck` in `AgentScripts` takes pictures of the cards, menus, construction sites, insides and boarded fronts in Play Mode.

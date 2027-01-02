# Vaults

Vaults set how many build points the player can hold. The counter shows both on a line of their own, such as "12" and "max 100". Tapping a vault or the bank tells its share next to the name, and Info what the next level of a vault adds.

- The bank has its own small vault right below it, for 100 points, 150 at level 2 and 200 at level 3. Only one bank counts, the one with the highest level; when it is lost, the next standing bank takes over. Without a bank there is room for 10, enough for a new one.
- A **Vault** card (5 points, underground) adds room for 50, and for 50 more with each of its two upgrades (5 and 8 points). It is placed like a bunker, on the same depth and by the same ground rules, and needs no entrance. Corridors from entrances pass it, new tunnels between bunkers do not.
- Budget rewards stop at the limit, and the bank says "Vaults full". Points above the limit are never taken away, for example when a vault collapses.
- A vault has 100 health, 100 more per level, and is damaged like a bunker. Repair costs 1 point, rebuilding 5.
- Building or rebuilding a vault takes 3 minutes. It raises the cap when it is finished.
- A full shelf is half of what a vault holds at level 1. A bigger bank has the same shelves, so its bars stand for more. The gold follows the real number by 10 points a second and fills the bank first, then the vaults in the order they were built.

## Upgrades

| | Price | Needs |
|---|---|---|
| Rooms, silo parts, rockets, walkway, bunker improvements, a shop's change of trade | 1 to 6 | the bank |
| Level 2: medium home, market or dealership, hotel, station, harbor, airport, subway station, factory, power or water plant, bank, second silo bay | 25 | the bank |
| Level 3: large home, supermarket, auto mall or car plaza, grand hotel, station, harbor, airport, subway station, factory, power or water plant, bank, third silo bay | 35 | the bank |

The first bank holds enough for any upgrade, so more vaults only let the player save up for longer. Without a bank, an upgrade that costs more than fits says "Needs 1 vault" instead of its price. Upgrades from budget events stay free.

## The sign of the points

A gold coin with a hammer stands for the points everywhere: the counter, the cards, prices, messages and the coin that rises from a building. The lightning bolt is only for electricity. `PointSign` writes an amount with a mark behind it, and every text from `OverlayFactory.CreateText` is a `PointLabel`, which draws the coin over that mark. `AgentScripts/make-point-art.py` draws both pictures.

## Code

`Treasury` holds the limits, `UpgradePrice` the two level prices, `GoldPile` the slowly moving gold. `VaultYard` (a `BuriedYard<T>`) keeps the vaults and `VaultMap` draws them. Buried buildings share `BuriedBuilding` and `BuriedGround`; a new kind needs its own subclass, card, picture and action provider, plus a line in `PlanetDistricts.Dig`. `GameHandler.AddGamePoints` is a grant without a limit, `EarnGamePoints` respects it. `AgentScripts/VaultCheck.cs` plays it through.

# Vaults

**Status:** rules decided by Ulrik on 2026-12-31, built and played through, uncommitted. How it works now: [vaults](../../vaults.md).

Ulrik, 2026-12-31:
- "I think it should store a max of funds (right now energy points) for building etc. The bank should automatically come with a small one, but you can build extra ones, that will increase your cap, so you can build more stuff if need be. Potentially, we should also increase upgrade costs, so you will need extra vaults in the first place to afford upgrades of the maximum value"
- "The vaults should update, so they slowly visualize how much "gold" you actually have"

- "Correction.. with the base vault you only have the initial upgrades like building rooms etc. To upgrade your buildings, you must build an additional vault. For 3rd level, you will need yet another one."

This replaces the first idea, a vault that protects the bank from robbers. Vaults have nothing to do with robbers or the bank's own cash.

## Rules

- **Cap**: the bank's own vault holds 20 points, every extra vault 10 more. Only one bank counts, or a second bank would be a better vault than a vault; when it is lost, the next standing bank takes over. Without a bank the player can still hold 10, or a lost bank (5 points) could never be paid for again. The numbers are constants in one place. *Defaults, to be judged by playing.*
- 20 covers every card: the dearest are Blockman and the meteor shower at 20.
- **Earning stops at the cap.** Points from the budget are added up to the cap, and the rest is lost. The bank message then says "Vaults full".
- **Nothing is ever taken away by the cap.** When a vault or bank is lost, points above the new cap stay and can be spent, but nothing is earned until there is room. *Default.*
- The Main scene starts with 10 points instead of 100: above the cap every budget reward would be lost from the first day.
- Only the budget reward goes through the cap. `AddGamePoints` stays an unlimited grant for the space key, tests and tools. Unlimited funds in the debug menu ignores the cap and shows every vault full.
- The point counter shows "12/20", or "∞".
- **Extra vault**: an underground building for 5 points, placed freely like a bunker, on the same depth and the same ground rules. It needs no entrance and no bank nearby. It has 100 health, takes meteor and Blockzilla damage like a bunker, and counts only while it stands. Repair 1 point, rebuild 5, demolish. Info shows its gold and the total.
- **The bank's vault** is a cellar right below the bank that counts, above bunker depth. It is only a picture: it reserves no ground, so nothing that could be built under a bank before is refused now. It counts while the bank is finished and standing, burning or not.
- **Gold**: the shown amount moves towards the real one by 2 points a second. It fills the bank's vault first, then the extra vaults in the order they were built. One gold bar is one point: 20 in a bank's vault, 10 in an extra one.

## Structure

- `BuriedBuilding : Damageable, IPlanetOccupant, ILandmark, IBuried` (abstract): what `Bunker` has today that isn't about people: place, health, standing, collapse, repair, `Collapsed` and `Restored`. `Bunker` and `Vault` extend it. The backup generator can too.
- `BuriedSite : IBuildSite` replaces `BunkerSite` and works for any width. The rule for free ground moves from `ShelterNetwork.Vacant` to `BuriedGround.Vacant(arc, width)`, which `ShelterNetwork` also uses.
- `Treasury` (plain class on `GameHandler`): the constants, `Capacity`, `Earn(points)` returning what fitted. `VaultYard` (in `PlanetDistricts`): builds, removes and lists vaults and passes on meteor damage.
- `GoldPile`: eases the shown amount and splits it over the vaults. `VaultPicture`: one room with its bars, updated only when its number of bars changes. `UndergroundMap` draws both kinds through it.
- `CardInfo` "Vault", category Services, underground by `IBuried`. `VaultActionProvider` for the menu. `UndergroundView.Pick`, `BuriedPart.Of` and `ObjectSpawner.CreateSite` ask for `BuriedBuilding` instead of `Bunker` where the kind doesn't matter. `UndergroundView.Pick` was just changed by the camera work, so its train look-up stays as it is.

## Tests to write

Cap with one bank, none, two, and with vaults; earning stops at the cap and reports what fitted; losing a vault keeps the points and blocks earning; unlimited funds on and off keeps the balance; a card builds a vault where it is let go and charges once; a bunker and a vault refuse each other's ground; collapse and rebuild change the cap; gold fills banks first and moves gradually.

## Upgrade prices

Ulrik's rule makes the vaults gate building levels: the bank's own 20 pays for new buildings and rooms, level 2 of a building needs one extra vault (30), level 3 needs two (40).

| Upgrade | Now | New |
|---|---|---|
| Rooms, silo parts, rockets, spaceplane, walkway, bunker improvements | 1 to 6 | unchanged |
| Building level 2: small to medium home, first shop step, hotel, station core, silo core | 1, 1, 4, 6, 6 | 25 |
| Building level 3: medium to large home, second shop step, grand hotel | 2, 2, 6 | 35 |

Work time stays what it is and no longer follows the price (`UpgradeWork.SecondsFor`). Other sessions own these files, so each number is agreed with them first.

Ulrik, same day: "Only first level buildings should be able to be built. All others must come from upgrades or events building/upgrading them for you". The Build menu work takes the medium and large homes out, so these prices are the only paid way up. The bank's 20 stays, because Blockman and the meteor shower cost 20.

## Changed after the design review (2026-12-31)

- One bank counts, start at 10 points so the first reward fits, see above.
- Changing a shop's trade (Doughnuts, Tool shop, Barber, Electronics) is sideways and stays 1 point. Market and Dealership are level 2.
- An upgrade that costs more than the cap says "Needs another vault" instead of only being grey.
- **Asked Ulrik:** points come at most 3 a day and neither city nor points are saved, so 25 is out of reach in normal play. Suggested saving first.
- Known effect: a demoted building costs 25 or 35 to bring back, except when a good week promotes a shop for free.
- `EntranceRoutes.IsClear` lets corridors pass any `BuriedBuilding`, so a vault can't cut a bunker off. New tunnels between bunkers still can't cross one.
- The counter compares the cap once a second with `Finances.Sample`, since a finished bank raises no event.
- Gold eases towards `min(points, cap)` and the shown amount never exceeds the cap.
- One filled image per vault instead of an image per bar, changed only while the underground is visible.
- Also to change: `UndergroundView.BelongsBelow`, `PlanetDistricts.Impact`, `SelectionNameplate`, and a hook in `Repair` for the bunker's own rooms. `ShelterNetwork.Vacant(arc)` stays for the scripts that call it.

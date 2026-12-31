# Factory

Status: asked for by Ulrik on 2026-12-31 ("A factory would also be nice"), later "Continue off with the other tasks when this is done, no need for me to confirm, i will test later". Being built. Everything below is my call, for Ulrik to judge by playing.

## What it asks of the player

A factory makes nearby shops better and nearby homes worse. Where you put it is the choice: close enough to shops, far enough from homes.

- **Card:** 6 points, 2 units of ordinary land, any layer. It needs power and water. The city never builds one.
- **Stocks shops.** It makes one kind of goods, chosen in its menu, and supplies shops that sell it within an 8 unit drive, bridges included. One van drives to the four nearest of them, one after the other. A stocked shop gets 20% more for everything it sells, for 90 seconds. The goods run out if the van can't come.
- **Smokes.** Residents whose home is within 4 units on foot lose 10 happiness while the factory runs. Several factories don't add up: the worst one counts.
- **Stops** without power or water and during a fire. No smoke and no deliveries then.
- **Two rooms to upgrade,** 1 point a level like everywhere:

| Room | Level 2 | Level 3 |
| --- | --- | --- |
| Assembly line | 30% more for stocked shops | 40% more |
| Filter house | 40% less smoke | 80% less smoke |

Ulrik wrote in the jobs work on 2026-12-31: "A building cannot be open for business if no factory with the corresponding good is active either. A factory will have a range (it is planned, not built yet) where it will affect shops." The factory therefore has a product and a range, and is an `IGoodsSource`. The jobs session owns the rule that closes shops (`GoodsSupply`: a kind of goods needs supply only while some factory is set to make it; Ulrik still has to say whether every kind should need it from the start), the sign and the wages.

Left out: workers and shifts (another session owns jobs), raw materials, exports by ship or plane, traffic.

## How it gets made

`Factory` (a `Building`), `DeliveryVan` (drives and restocks), `ShopStock` (what a shop has on its shelves, part of its sales bonus). `PersonMood` asks `Factory` for the smoke at home. `SmokeStacks` learns a second building.

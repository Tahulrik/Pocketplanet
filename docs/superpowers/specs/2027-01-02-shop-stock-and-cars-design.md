# Shop stock, shop rooms and cars

Ulrik on 2027-01-01: "Cars are free for everybody yes, but they should be able to get destroyed, and citizens will have to go and actually grab one from a dealership that has a range that affects their building. All shops should also have limited stock that only slowly charges as long as it has workers and goods. I would like room choices, between more stock, more workers or more happiness (more works means restocking goes faster)."

Everything marked *default* is Claude's choice, to be judged by playing. It builds on [shop ranges](2027-01-01-shop-range-design.md), [wealth levels](2027-01-01-wealth-levels-design.md) (room picks), the [factory](2026-12-31-factory-design.md) and [residents' cars](2026-12-31-resident-cars-design.md).

## Stock

1. Every store and restaurant holds up to 10 items (*default*), whatever it sells. A new shop starts full, and so does a shop from an older save. The bank is no shop and has none.
2. A customer who finishes a visit takes one item. If the last one went to somebody else while they were inside, they leave with nothing: no meal, no car, no happiness.
3. Every worker who is at work adds an item in 15 seconds (*default*), two workers twice as fast. Nothing comes in without power, water or a worker, during a fire, or while the shop has no goods by the existing rule (`GoodsSupply`).
4. That rule stays as it is: goods that no factory makes need no factory, so a city without one restocks by itself. Once a factory makes a kind of goods, shops of that kind need one in range, and close without it.
5. An empty shop serves nobody and gives no happiness in its range until the next item is there. A sold out food shop counts as no open food shop, so people there can get hungry. It still counts as running for the daily points (`DoesBusiness`).
6. At a shop that sells nothing but cars only people who fetch a car take an item. Others just look around.
7. Changing what a shop is keeps the number of items.
8. Shown as "Stock 7 / 10" in the shop's Info, and in the Goods need: green, yellow at half or less, red when empty. The general store gets that need too.

## Room picks in shops

1. Every upgrade of a room in a store or restaurant asks what it adds: 5 more items of stock, 1 more worker, or 1 more happiness for each customer, once (*default* amounts). Picks add up. It costs 1 point, as before.
2. This replaces the fixed bonuses of those rooms: happiness, building health and damage reduction. Banks and all other workplaces keep theirs.
3. Home rooms and shop rooms share the picks (`RoomPicks`), the pop-up and the rule that a lost level takes its pick along. Nothing takes levels from shop rooms today, and nothing new does.
4. Rooms upgraded in older saves keep their level: sales rooms get happiness, stockrooms and pantries stock, security desks a worker. The extra building health from a stockroom goes.
5. A worker pick is a real job with its own slot (`Posts`).

## Cars

1. A resident without a car goes to a shop that sells cars and whose range covers their home. Work doesn't count, and nobody gets one without a home.
2. They drive it away: it waits at the dealership, and their next errand is by car however short the way is. Work comes before fetching a car, food before both. Without an errand they drive home.
3. A car that is driving or parked outside is destroyed by every blow that hits buildings there: Blockzilla, meteors and crashing aircraft. In the garage it is safe (*default*), and so is every car while god mode protects the city. A car that is its owner's only way home is spared, so nobody gets stranded.
4. A driver gets out at the roadside and goes on on foot.
5. Without a car they walk or ride until they have fetched another one by rule 1. Cars in saved cities stay.

## How it gets made

- `FactoryGoods`: today's `ShopStock` (happiness from a delivery, for 90 seconds), renamed. `ShopStock`: items and restocking.
- `Building_Normal_Service`: `Trading` and `IsInService` also need an item. `TrySell(product)` is the one place that takes one. `Posts` is 1 plus the worker picks. `Service.Saving.cs` saves items and picks.
- `RoomPicks` holds the picks of one room. `IPickRoom` is what the pop-up knows: the choices and what each gives. `HomeRoom` and the new `ShopRoom : WorkplaceRoom` implement it. `RefitShop` hands the picks to the new rooms.
- `ShoppingNeeds`: for cars only the home counts.
- `PrivateCar`: `IsNew` until it is first driven. `Citizen_Civilian.StrikeCar` is the one place that takes a car and its ownership. `Vehicle.Wreck()` sets the driver down and removes the car. `AreaHit` strikes cars after buildings, at the ground below what comes from the sky.

# Factory

Costs 6 points, takes 2 units of any land and needs power, water and one worker. The city never builds one. It starts [small](building-scale.md#station-sizes) and has three levels, each with a longer range, one more shop and one more van.

[Factory with its van](superpowers/previews/factory-van.png)

- It makes one kind of goods: food, cars, tools, hair care or electronics. Food at first; switch it for free under Product in its menu.
- It supplies shops that sell those goods within an 8 unit drive, bridges included (10 at level 2, 12 at level 3). Its vans drive to the four nearest of them, one after the other (five at level 2, six at level 3). A shop with a fresh delivery makes every customer 1 happier, or up to 3 with the rooms of the factory, for 90 seconds.
- Its smoke costs residents 10 happiness, once, when their home is within 4 units on foot. Power and water plants do the same, with 8 and 5. Only the worst of them all counts. Shops and workplaces don't mind.
- Without power, water or a worker, or on fire, it makes nothing, sends no vans and doesn't smoke. When only the worker is missing, for a meal or the walk to work, it goes on for 90 seconds. A new one starts with its first worker. Free citizens take that job before shops and other ordinary work, but nobody leaves another job for it.

| Room | Level 2 | Level 3 |
| --- | --- | --- |
| Assembly line | 30% more | 40% more |
| Filter house | 6 happiness lost | 2 happiness lost |

A shop or restaurant is closed unless running factories in range make everything it sells. A car plaza sells food and cars, so it needs two. A general store sells nothing in particular and takes the goods of any factory. The bank needs none. The rule is `GoodsSupply`, and **Shops need factories** in the debug menu switches it off. The reasons are in the [design](superpowers/specs/2027-01-02-supplies-and-factory-workers-design.md). A supplied shop still has to [restock](shops.md#stock), which takes workers.

The **clean factory** supplies shops in the same way, needs a worker too and bothers nobody. It can't be built and only [turns up by itself](arrivals.md).

Code: `Scripts/Buildings/Factory/`. Design: [factory](superpowers/specs/2026-12-31-factory-design.md).

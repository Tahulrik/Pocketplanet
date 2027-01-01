# Factory

Costs 6 points, takes 2 units of any land and needs power and water. The city never builds one. It starts [small](building-scale.md#station-sizes) and has three levels, each with a longer range, one more shop and one more van.

[Factory with its van](superpowers/previews/factory-van.png)

- It makes one kind of goods: food, cars, tools, hair care or electronics. Food at first; switch it for free under Product in its menu.
- It supplies shops that sell those goods within an 8 unit drive, bridges included (10 at level 2, 12 at level 3). Its vans drive to the four nearest of them, one after the other (five at level 2, six at level 3). A shop with a fresh delivery makes every customer 1 happier, or up to 3 with the rooms of the factory, for 90 seconds.
- Its smoke costs residents 10 happiness, once, when their home is within 4 units on foot. Power and water plants do the same, with 8 and 5. Only the worst of them all counts. Shops and workplaces don't mind.
- Without power or water, or on fire, it neither delivers nor smokes.

| Room | Level 2 | Level 3 |
| --- | --- | --- |
| Assembly line | 30% more | 40% more |
| Filter house | 6 happiness lost | 2 happiness lost |

While any factory is set to make a kind of goods, shops that sell it are closed unless a running factory supplies them. Shops out of range close, and so do all of them when that factory stops. Goods no factory makes need no supply. The rule is `GoodsSupply`. A supplied shop still has to [restock](shops.md#stock), which takes workers.

The **clean factory** supplies shops in the same way and bothers nobody. It can't be built and only [turns up by itself](arrivals.md).

Code: `Scripts/Buildings/Factory/`. Design: [factory](superpowers/specs/2026-12-31-factory-design.md).

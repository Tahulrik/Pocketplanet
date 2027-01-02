# Shops need factories, factories need workers

Ulrik, 2027-01-02, about the first-time tips "supplies need to be produced in factories to make it work" and "buildings need workers to function": "Yes, thats the intend to be as i suggested. Has it not been made like that?" It was only half so: a shop needed a factory once some factory made its goods, and factories ran without anybody.

## Rules

- **A shop or restaurant only opens while a running factory in range makes every kind of goods it sells.** There is no exception any more for goods that no factory makes. The bank needs none.
- **A general store** sells no particular goods, so any running factory in range supplies it, whatever it makes. *Default.*
- **A factory has one work slot** at every level. *Default:* one worker. Free citizens fill it after the emergency stations and before shops and other work, whatever the level, except that somebody whose home needs better work looks for that first. Its worker doesn't leave for a better job. A shop can't open without it. The clean factory needs one too.
- **Without a worker it goes on for 90 seconds**, like shops and attractions (`JobRules.UnattendedSeconds`), which covers a meal and the walk to work after loading a city. A new factory starts with its first worker. After that it makes nothing, sends no vans and doesn't smoke.
- **Free upgrades from the bank** count food or cars as missing while no shop that sells them has goods, and only turn a shop into something a factory in range supplies, or the reward would close the shop.
- **Nobody is moved there from another job.** Somebody between two shifts can take it, as with any ordinary work. In a city where everybody works, a new factory stays empty until there are more residents or the player moves somebody, as with [emergency stations](2026-12-31-jobs-design.md).
- A demotion can turn a shop into something no factory supplies, and then it closes. It is a penalty, so nothing prevents it.
- Vans serve general stores like any other shop.
- Saved cities follow the rules at once: shops without a factory close, and a factory has 90 seconds to find its worker.

## Structure

- `GoodsSupply.Required` is on by default, and off means no shop needs goods. Tests of other systems and a debug switch turn it off, like `LabourMarket.StaffNeeded`.
- `IGoodsSource.Product` and `SuppliesAt(arc, goods)`: `Goods.None` stands for anything. `Covers(shop)` asks `CoversAt` for the place of the shop.
- `Factory.HasGoodsFor(shop)` decides which shops get vans, effects while placing, and the compliment of the tip.
- `Factory.Posts` is 1, `Running` also asks for attendance, `Workplaces.All` lists the factories.
- The test level Shops gets a factory for every kind of goods and more homes. `LevelBuilding` can name what a factory makes.

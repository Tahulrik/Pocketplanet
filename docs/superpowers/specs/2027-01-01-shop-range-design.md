# Shops give happiness in their range

Status: asked for by Ulrik on 2027-01-01. Numbers and everything marked *default* are Claude's choice, to be judged by playing.

> "I would have it so shops provide happiness while they are functioning to all buildings in range, and thereby all their citizens. Citizens will only use shops in range. Only the workers in the building get a wealth bonus."

This is step 1, the shops. Step 2, wealth from work, is not part of it: shops go on supporting the wealth of homes within 2.5 until Ulrik has answered.

## Rules

1. Stores and restaurants have a range on foot to each side: 4 on a small plot, 6 on a medium one, 8 on a wide one (*default*). It ends at the shore and crosses a bridge only with a walkway, like `LandMap.Walk`. The bank is no shop here: it has no range, gives nothing and everyone who can reach it may use it (*default*).
2. A shop that functions adds 5 happiness to every building in its range for each kind of goods it sells, at most 20 per building (*default*). A kind counts once, however many shops sell it. Kinds are the `Goods`, and a general store is a kind of its own: general, food, cars, tools, haircuts, electronics.
3. Functioning means open, with goods, and staffed. When only the worker is missing it goes on for 90 seconds (*default*, like a power plant), because workers go out for meals. Nobody can buy in that time, as before. A shop from a save starts with those 90 seconds.
4. A resident gets what their home gets or what the place where they work or last worked gets, whichever is more, never both (*default*). The last workplace counts on, because workers come off a shift hungry and someone else takes over every few minutes. Somebody without a home and work gets what the place where they stand gets.
5. Residents only shop, for food, cars or just so, in shops whose range covers their home or that workplace, or the place where they stand if they have neither. They still have to be able to get there, and the shop has to be staffed.
6. Somebody with no food shop in range stays hungry, which costs 15 happiness as before. There is no further penalty.

## Structure

- `PlotRules.ShopRange` holds the ranges, `ShopAppeal` the happiness numbers and which kinds reach a place.
- `Building_Normal_Service.Range.cs`: `IsShop`, `Kinds`, `Serves`, `IsInService`. Stores and restaurants implement `IHasRange`, so the range shows by itself.
- `DailyPlaces`: home and last workplace of a resident. `PersonMood` and `ShoppingNeeds` both ask it.
- `ShopEffect` labels homes and workplaces while a shop looks for a place. `HappinessEffect` adds up everything for a new home.
- Free homes from the budget prefer a spot with a food shop in range.
- A resident's last workplace is saved. Old saves get the rules at once.

## What it does to cities

Average happiness of the residents over four minutes at the same hours, before and after:

| City | Before | After | Hungry |
| --- | --- | --- | --- |
| New game | nobody lives there yet | the same | |
| Starting Town, a tool shop and no food | 55, later 40 | 60, later 45 | all, as before |
| Shops, five kinds | 55, later 41 to 46 | 75, later 58 to 66 | 8 to 12 of 12, before 7 to 12 |
| Ulrik's saved city of 2027-01-01, a tool shop and no food | 42 | 46 | all, as before |

- Happiness gets higher with several kinds of shops, so homes reach the happiness for Comfortable (50) and Wealthy (60) sooner.
- A home far from every food shop now goes hungry although its residents used to walk there: 15 less.
- Somebody who works alone in the only food shop in range eats only once they are relieved, as nobody shops where they are at work. They used to walk to another food shop.
- Trains, ships and planes are no longer used to shop overseas, unless home or work is there.
- A budget event that adds a missing food shop still looks at the whole city, not at homes without one in range.

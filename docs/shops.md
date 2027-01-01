# Shops and abandoned buildings

A shop can become another kind of shop as often as the player likes. Select it and choose **Trade** for what it sells at the first level, or **Upgrade** for a bigger kind of shop. What a shop needs counts only the first time: it can always go back to what it has been, for one point.

| Type | Level | First time | Needs | Service |
| --- | --- | --- | --- | --- |
| General store | 1 | 1 | — | General goods |
| Doughnuts | 1 | 1 | — | Food for 4 |
| Tool shop | 1 | 1 | — | Construction supplies, with no building bonus yet |
| Barber | 1 | 1 | — | Haircuts |
| Electronics | 1 | 1 | — | Electronics |
| Market | 2 | 25 | — | Food for 3 |
| Dealership | 2 | 25 | Medium plot | A car for 50 |
| Supermarket | 3 | 35 | Wide plot, has been a market | Food for 2 |
| Auto mall | 3 | 35 | Wide plot, has been a dealership | A car for 30 |
| Car plaza | 3 | 35 | Wide plot, has been a market or dealership | Food for 3 and a car for 50 |

The table is `ShopType`, and `ShopPast` remembers what a shop has been. See [plots](plots.md) for the sizes.

A change swaps the front, the names and furniture of the rooms, and the goods. The till and the room levels stay. A shop has two, three or four rooms: the sales room, a stockroom, an extra counter on a medium plot and a security desk on a wide one. The Italian restaurant also sells food for 4. Sales upgrades in [workplace rooms](house-interiors.md) raise prices by 10% or 20%. Two sales rooms add up.

Doughnut shops from before this that had become a market or dealership keep their extra food counter until they change again.

## Civilian needs

A civilian gets hungry after 40–60 seconds. Hunger costs 15 happiness until the civilian buys food. Each meal lasts 120 seconds. At the next errand, a hungry civilian looks for affordable food first. A civilian without a car can also shop for one. The shop must still be open and offer the product when the customer leaves. The payment goes from the wallet to the till.

Select a civilian and choose **Info** to see hunger, car ownership and happiness. Ownership lasts for the civilian’s lifetime. Cars have no driving behaviour yet.

## Events

The existing budget replay can grant one free shop upgrade and one decline each week. Home, robbery and meteor events take precedence. In the editor, use the bank’s day simulator to try these examples from the bundled ledger.

| Mock day | Effect | Rule |
| --- | --- | --- |
| 2 | Free random upgrade | First eligible transaction day from Thursday through Sunday, with money left below the weekly allowance |
| 34 | Free upgrade for a missing service | At least the full weekly allowance remains. Fill missing food first, then car sales. If neither can be added, pick a random available upgrade. It never takes food or cars away. |
| 4 | Demotion | Another net spending day while over budget. A shop loses the highest type it has ever been, also while it is something else at the moment, and has to earn it again. Without such a shop, flats or a tower lose a level on the same plot. |
| 25 | Abandonment | On that further spending day, the deficit is at least three weekly allowances. A home or normal shop closes. |

A city with no upgrades to lose skips demotion. Try upgrading a shop before simulating day 4. As with rooms, the city keeps these changes for the current play session. Jumping to a day applies only that day’s outcome.

A grey building with boarded windows and cracked glass still occupies its plot. It cannot serve customers, house residents, burn, reopen or receive upgrades. Each abandoned building lowers happiness by 10 within 2.5 world units, measured from a civilian’s home or from the person if they have no home. Choose **Demolish → Confirm** to free the plot and remove the penalty.

![Abandoned shops and homes with boarded windows and cracked panes](superpowers/previews/abandoned-buildings.png)

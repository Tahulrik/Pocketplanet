# Shops and abandoned buildings

Select any ordinary shop and choose **Upgrade**. For one build point, choose a different trade or open a market or dealership. The current trade is omitted. The market and dealership offer a second upgrade for two points.

| First upgrade | Second upgrade | Service |
| --- | --- | --- |
| Doughnuts | — | Food for 4 |
| Tool shop | — | Construction supplies, with no building bonus yet |
| Barber | — | Haircuts |
| Electronics | — | Electronics |
| Market | — | Food for 3 |
| Market | Supermarket | Food for 2 |
| Dealership | — | A car for 50 |
| Dealership | Auto mall | A car for 30 |
| Market or dealership | Car plaza | Food for 3 and a car for 50 |

Switching trades changes the façade, rooms and goods on the existing plot. Demotion restores the previous shop. The till and paid room levels stay with the building. A tool shop has only one room, so the second room’s reinforcement stays in effect and its level returns with the next two-room layout.

The market and dealership paths keep the original shop’s rooms and any bakery food counter. The Italian restaurant also sells food for 4. Sales upgrades in [workplace rooms](house-interiors.md) raise prices by 10% or 20%. Room upgrades have no shopping prerequisites.

## Civilian needs

A civilian gets hungry after 40–60 seconds. Hunger costs 15 happiness until the civilian buys food. Each meal lasts 120 seconds. At the next errand, a hungry civilian looks for affordable food first. A civilian without a car can also shop for one. The shop must still be open and offer the product when the customer leaves. The payment goes from the wallet to the till.

Select a civilian and choose **Info** to see hunger, car ownership and happiness. Ownership lasts for the civilian’s lifetime. Cars have no driving behaviour yet.

## Events

The existing budget replay can grant one free shop upgrade and one decline each week. Home, robbery and meteor events take precedence. In the editor, use the bank’s day simulator to try these examples from the bundled ledger.

| Mock day | Effect | Rule |
| --- | --- | --- |
| 2 | Free random upgrade | First eligible transaction day from Thursday through Sunday, with money left below the weekly allowance |
| 34 | Free upgrade for a missing service | At least the full weekly allowance remains. Fill missing food first, then car sales. If neither can be added, pick a random available upgrade. |
| 4 | Demotion | Another net spending day while over budget. Remove one shop upgrade, or downsize a medium or large home through the normal construction process. |
| 25 | Abandonment | On that further spending day, the deficit is at least three weekly allowances. A home or normal shop closes. |

A city with no upgrades to lose skips demotion. Try upgrading a shop before simulating day 4. As with rooms, the city keeps these changes for the current play session. Jumping to a day applies only that day’s outcome.

A grey building with boarded windows and cracked glass still occupies its plot. It cannot serve customers, house residents, burn, reopen or receive upgrades. Each abandoned building lowers happiness by 10 within 2.5 world units, measured from a civilian’s home or from the person if they have no home. Choose **Demolish → Confirm** to free the plot and remove the penalty.

![Abandoned shops and homes with boarded windows and cracked panes](superpowers/previews/abandoned-buildings.png)

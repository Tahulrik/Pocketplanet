# Points over time and the new day bonus

**Status:** asked for by Ulrik on 2027-01-02. The amounts are defaults for Ulrik to judge. Replaces the amounts and the daily limit of the [daily award](2027-01-01-daily-award-design.md).

Ulrik, 2027-01-02:

- "overall wealth on the planet should give a boost to how many points you achieve daily, outside of event bonuses, special buildings etc. That might add even more"
- "Please make a small UI element underneath the "current amount" that shows how many you will gain. Even at the poorest level you still need to get a bunch. We should probably calculate this based on time passed so we do gain more points slowly so people can keep playing if so desired. New day bonuses are a factor of your economy state, a flat rate, and wealth bonuses"
- On points while the game is closed: "Yes I've changed my mind on that. Let's also allow points to be given when the game is resumed"

## New day bonus

Paid once for each real day on which the game is open, as before. Three parts and the two bonuses on top:

- **Flat**: 10.
- **Economy**: 0 to 15, the largest part, rising evenly with the budget morale (-50 to 50).
- **Wealth**: 0 to 10, rising evenly with the city's wealth reading (-100 to 100), the number on the main screen.
- **On top**: interest of the bank and the laboratories, unchanged and not raised by wealth.

So 10 for the poorest city, about 24 for a new one (morale 0, wealth 10), 35 for the richest. The part for buildings is gone: buildings now count through the points over time, and through wealth.

The wealth has to be measured when the day is read, because the average of `WealthGrowth` is only known a second after opening.

## Points over time

- 6 an hour, plus 1 for every 5 the standing buildings are worth, at most 18. A new city earns 6, a city worth 20 earns 10, one worth 60 or more 18.
- No limit per day any more, so there is always something to keep playing for. The vaults are the limit: while they are full nothing is earned.
- All standing buildings count, whether they run or not, so the number on screen and the points while away don't depend on who is at work right after opening.
- **Away**: when the game comes back after more than a minute, closed or asleep in the background, it pays the same rate for the time away, at most 1 hour. That is 6 to 18 points, so a well kept budget is worth about as much or more. With the smallest bank (20 points) a good and a bad budget can still both fill the vaults after a day away; more room makes the difference count.
- Order at opening: losses of missed days, the new day bonus, gains of missed days, then the points for the time away. They are paid only after the bank has settled the day, so they can't fill the vaults before the bonus. What doesn't fit is lost, as with all income.
- Setting the clock back gives nothing. Setting it forward gives at most 1 hour, each time.
- A save from before has no time in it and gives nothing the first time.

## On screen

- Below the point counter: "+6/h" with the rate, and "New day +21" with what the bonus would be if the day changed now. "Vaults full" takes the place of the rate while nothing can be earned.
- A note tells what came in while away, in the same style as the bonus.

## Structure

- `PointRates`: every number, and the rate for a worth.
- `DailyAward`: `For(morale, wealth)` with the parts Flat, Economy, Wealth, Interest, Science.
- `BankEventHandler`: one function gives the bonus of a city, for paying and for the display. `OwesPoints` is true from the moment the date changes until the points of that day are paid. Events don't hold anything up.
- `BuildingIncome`: fills the pot, notices time away by comparing the real time (UTC) of each frame with the one before or the one in the save, and pays both. Saves the pot, the time away that is still unpaid and the last time it ran, as text because a float is too coarse. `EarnedToday` and `BeginDay` are gone.
- `WealthGrowth.Measure()` surveys the city at once.
- `PointsForecast` shows the two numbers, in a strip that `CityHudLayout` adds below the counter.
- `AwardToast` shows both notes, one after the other.

## Tests to write

The bonus at the lowest, middle and highest morale and wealth; the rate by worth and its limit; no daily limit; waiting at full vaults; time away paid once, capped, kept in a save, nothing for a clock set back or an old save; the bonus comes before the points for time away; the display.

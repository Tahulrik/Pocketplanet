# New day bonus and points over time

The player earns points in two ways, both stopped by the limit of the [vaults](vaults.md). The reasons are in the [design](superpowers/specs/2027-01-02-points-over-time-design.md).

- **New day bonus**, about 3 seconds after the first opening of a day: 20 for everyone, 0 to 15 for the economy (the budget morale) and 0 to 10 for the wealth of the city (the number on the main screen). On top come interest and laboratories, which wealth doesn't raise. A bank at level 2 adds interest: 1 for every 10 points saved, at most 3. At level 3 it is 2 for every 10, at most 5. Each laboratory on a [space station](districts.md#space-station) with a crew adds 1. The bonus takes the place of today's bank points. Missed days keep their own 3 or -1, and give no bonus.
- **Over time**: 6 points an hour, 1 more for every 5 the standing buildings are worth, at most 18. There is no limit per day. Nothing is earned while the vaults are full.
- **Away**: after more than a minute closed or asleep, the time away pays the same rate, for at most 1 hour. It is paid after the new day bonus.
- **Worth**: 1 for each building and 1 for each level above the first. Bridges, bunker entrances and everything underground: 0.

| City | Morale | Wealth | New day | Worth | Per hour |
|---|---|---|---|---|---|
| Poorest | -50 | -100 | 20 | 1 | 6 |
| Middling | 0 | 10 | 34 | 20 | 10 |
| Richest | 50 | 100 | 45 | 60 | 18 |

The line below the point counter (`PointsForecast`) shows the points per hour, or "Vaults full", and what a new day would bring if nothing changed.

*Next bank day* in the debug menu plays the next day of the bank data on the same date, with its bonus and [daily event scores](daily-events.md). The next real day then brings the day after it. Logging in or out at the bank changes event selection and leaves the award alone.

All numbers are in `Economy/PointRates`, the interest in `LevelRules`, the worth of each kind in `BuildingWorth`. A new kind of building is worth 1 unless it gets a line there. `BankEventHandler` starts the day, `BankNews` keeps the bonus until it is paid, `BuildingIncome` earns over time and notices time away.

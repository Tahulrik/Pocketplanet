# Daily award and income

The player earns points in two ways, both stopped by the limit of the [vaults](vaults.md). The reasons are in the [design](superpowers/specs/2027-01-01-daily-award-design.md).

- **Daily award**, about 3 seconds after the first opening of a day: 1 to 10 for the economy (the budget morale) plus 1 for every 2 the standing buildings are worth, at most 10. A bank at level 2 adds interest: 1 for every 10 points saved, at most 3. At level 3 it is 2 for every 10, at most 5. Each laboratory on a [space station](districts.md#space-station) with a crew adds 1. The award takes the place of today's bank points. Missed days keep their own 3 or -1, and give no award.
- **While playing**: running buildings earn 1 point for every 16 minutes of worth, at most 5 a day. The first power plant, water plant, two homes and the bank are worth 5, so that is a point every 3 minutes. It waits while the vaults are full.
- **Worth**: 1 for each building and 1 for each level above the first. Bridges, bunker entrances and everything underground: 0.

*Next bank day* in the debug menu plays the next day of the bank data on the same date, with its award and events. The next real day then brings the day after it.

All numbers are in `Economy/PointRates`, the interest in `LevelRules`, the worth of each kind in `BuildingWorth`. A new kind of building is worth 1 unless it gets a line there. `BankEventHandler` starts the day, `BankNews` keeps the award until it is paid, `BuildingIncome` earns while playing.

# Daily award and income from buildings

**Status:** asked for by Ulrik on 2027-01-01. The amounts are defaults for Ulrik to judge. The parts of the award, the daily limit and time away were changed on 2027-01-02, see [points over time](2027-01-02-points-over-time-design.md).

Ulrik, 2027-01-01: "We probably need to also make it so power points get alotted daily, based on your economy stability, and the buildings you have in game. The buildings in game should probably also give some form of accumulation while playing. First daily login will award you with a bunch".

Read as one daily award, paid at the first opening of each day, plus a small income while the game is open.

## Daily award

- Paid once for each real day on which the game is open, about 3 seconds after opening, or at midnight when it stays open. The day is the one `PlayedDay` keeps, so opening again the same day pays nothing. Someone who keeps changing the clock of the phone can still cheat, as with the bank days before.
- **Economy**: 1 to 10 points, rising evenly with the budget morale (-50 to 50). Morale moves 5 a day, so this is how well the player kept the budget over the last weeks.
- **Buildings**: 1 point for every 2 that the standing buildings are worth, at most 10.
- It replaces the 3 (or -1) points the bank day gave for today. Missed days still give those points, as before, but no award: visiting often pays more than staying away.
- A loss from missed days is settled before the award and can't eat it. A gain comes after it and can't fill the vaults first. An award that was not paid before closing is added to the next.
- What doesn't fit in the vaults is lost, as with every other income.
- A note on screen shows what was received and its two parts. The bank shows it too.

## What a building is worth

- Every building 1, plus 1 for each building level above the first: homes, shops, resort, station core and silo core. Changing a shop's trade is no level.
- Bridges and bunker entrances are worth nothing, since they are cheap and only connect things.
- Underground buildings are not counted.
- For the award a building counts while it stands and is not abandoned. Power, staff and fire don't matter, because right after opening nobody has reached work yet.

## Income while playing

- Buildings that run (power, water, goods, no fire) fill a shared pot. Every 16 minutes of worth make 1 point: the starting city (8) earns one every 2 minutes, a city worth 32 one every 30 seconds. Harbors, airports and subway stations run without power, so they earn through a power cut too.
- At most 5 points a day. A good budget adds up to 9 to the award, so leaving the game open never beats keeping it.
- While the vaults are full the pot waits, and nothing is lost or counted.
- A coin rises from one of the buildings that earned it.
- The pot and what was earned today are saved. Nothing is earned while the game is closed.

## Structure

- `PointRates`: every number in one place.
- `BuildingWorth`: what one building is worth, and the total of standing or running ones.
- `DailyAward`: a value with the two parts.
- `BankNews` keeps the award next to the missed points until it is paid, and saves it. `BankEventHandler` computes it when a new day is read.
- `BuildingIncome` on the `GameHandler` object fills the pot every 5 seconds, `IncomePart` saves it. `BankEventHandler` starts its new day.
- `AwardToast` and `CoinSymbol` show it.
- Simulated bank days in the debug tools stay as they are: the plain points of that day, no award.

## Tests to write

The award at the lowest, neutral and highest morale; the cap on buildings; worth by level and kind; today's bank points are replaced and missed ones kept; a loss from missed days leaves the award whole; the award is paid once and survives saving; income waits at full vaults, stops at the daily limit and starts again on a new day.

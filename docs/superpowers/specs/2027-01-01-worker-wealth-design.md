# Wealth from work

Replaced by [wealth levels](2027-01-01-wealth-levels-design.md).

Replaces how homes get wealthier in [building wealth](2026-12-31-building-wealth-design.md). Ulrik on 2027-01-01: "Only the workers in the building get a wealth bonus". That shops stop raising the homes around them, and that the homes of the workers get wealthier instead, is Claude's reading of it. Ulrik has not confirmed it yet.

## Rule

- A home gets wealthier while somebody who lives there has a job in a building that does business. Where the home stands no longer matters. Breaks, the way to work and a shift that is taken over count until the job ends, so the shift system shares the wealth between homes.
- Growth is as fast as before, and a second job in the same home makes it no faster.
- Everything else stays: the happiness each level needs, no growth over budget, on fire or without power, and the events that raise or lower a building.
- Losing a job only stops the growth. No home gets poorer by this rule, so no room drops a level.
- Shops, stations and other buildings still grow with the homes within 2.5 units. Ulrik spoke about the people, not about the shop.
- When no staff is needed (debug menu, most tests), everybody counts as having a job.

## What shows it

- The info of a home says "Nobody earns money" instead of counting services.
- While placing or moving, a shop or a station shows no gold on homes, and a home shows none on itself. A home still shows gold on the shops and stations near it. Nobody knows beforehand who will take a job, so a new workplace shows nothing about it.

## Structure

`HomeIncome` counts who in a home earns. `Neighbourhood.OutlookFor` uses it for homes, and the homes nearby for the rest. `WealthRules.NeedsOf` asks for one earner in a home.

## Measured

Game minutes, all buildings starting at 10 wealth except in the saved city. "Happy" holds everybody at 60 happiness, as a city that kept its budget would be.

| City | Homes before | Homes now | Whole city now |
| --- | --- | --- | --- |
| New: bank, power, water, 4 small homes, no shop, after 10 | 10 | 18 | 19 |
| Starting Town, after 10 | 17 | 19 | 20 |
| Every Building, after 10 | 37 | 43 | 36 |
| Every Building, happy, after 10 | 52 | 74 | 60 |
| 25 buildings close together, happy, after 30 | not measured | 100 | 77 |
| A saved city with 11 homes, after 10 | 23 | 23, nobody lost anything | 24 |

- Happiness holds new cities back, as before: three of the four homes of the new city stop at 20, where rooms can get their first upgrade, and the next step needs 20 happiness. The fourth stays at 10 until its resident is happy enough at work.
- Blockman needs an average of 75. Most homes get there, so the other buildings decide it: each needs four homes nearby to become wealthy.
- People take turns at work, but the closest one goes first, so a home far from all work can wait a long time. In Every Building one home of 20 had no job in 10 minutes.

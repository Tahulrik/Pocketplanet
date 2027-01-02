# Wealth levels instead of money

Replaces [wealth from work](2027-01-01-worker-wealth-design.md), the growth rules in [building wealth](2026-12-31-building-wealth-design.md) and the loot in [robbers and the mafia](2027-01-01-crime-and-wealth-design.md).

Ulrik on 2027-01-01: "I never asked for money, i just want wealth levels. If you have a job at a company at level 3, your wealth level will be 3, and you can upgrade your house to that level for additional happiness, capacity or other bonuses. There was never any money payouts. This is a way simpler and more understandable system". And: "change all the bonus texts in apartments to actual bonus texts. There is no stat called comfort".

Everything marked *default* was chosen by Claude or the coordinator and is not confirmed by Ulrik.

## A person

- Their wealth level is always exactly the level of their workplace, 1 to 3. No job is level 0. It is no number of its own, and nothing else changes it. Workplaces without levels count as 1.
- The end of a shift doesn't end a job. Somebody keeps it until they start elsewhere, can't get there any more, the place is destroyed, abandoned or needs nobody, or the player closed its posts or gave them to others.
- Whoever loses their job gets another one of the same level, if there is one. Otherwise they take a lower one, which is too low for their home. People who have a job, also between two shifts, aren't sent to work below the level of their home (*default*). Only a power or water plant takes them when nobody else can come. The player can always do it.
- While no staff is needed (debug menu and most tests), everybody is at level 1.
- `PersonWealth` works this out. `WorkLevel.Of(building)` is the level of a workplace.

## A home

- It can be upgraded up to the level of its wealthiest resident. That holds for the building itself (house, flats, tower) and for each room.
- The level of a home never drops with the work of its residents, and nobody has to move out because of it. Ulrik on 2027-01-02: "It should incur a penalty the same way as if their house is too low level. Their job needs to be fixed. [They] will become extremely unhappy." There is no rent: Ulrik used it as a picture, and nobody in the game pays anything. That is 40 (*default*) for everybody in a home whose best room is above the level of all its residents. Rooms at level 1 are free (*default*), or every jobless person in a new city would have it.
- Whoever lost their home and lives in a worse one gets the same debuff, until they have one as good as the old one. They don't have it while their own level is no higher than the new home.
- A level 1 home and a level 3 job are fine.
- When a home is destroyed and no other one they can get to has a free place, they leave the city. Ulrik: "Thats how you can lose citizens, by losing buildings, which in turn will lead to open jobs, which in turn will lead to missing goods and services, which in turn will lead to more unhappiness. Its the exact spiral i would want."
- A plant at level 3 runs alone, so its worker has to find another job.
- The word comfort goes, with `RoomBenefit.Comfort` and `PersonMood.Comfort`.

## Crime and Tronald Dump

- Robbers only make people unhappier, in a shop everybody inside. The mafia takes the buffs of everybody in the building and pushes its look down. Neither changes a level.
- Ulrik on Tronald Dump: "He buys shops, which makes them drop in wealth, so the shops downgrade. They may also lead to abandonment altogether. Let there be a little period before it happens though." On 2027-01-02: "all businesses". Every business he drops in at is sold: shops, restaurants, offices, factories, hotels and attractions, but not the circus. After 2 minutes (*default*) it loses its level (a shop every type of that level it has been), or is abandoned at level 1 or without levels. This is saved and goes on without him. He does nothing to people.

## The city's wealth, -100 to 100

- Each level stands for points: 0 is -10, 1 is 10, 2 is 55, 3 is 100 (*default*). A home stands for its wealthiest resident, a building with levels for its own. A building without levels looks like the average of the others and doesn't count in it. A new city has level 1 workplaces and homes, so it starts just above 0.
- Blockman's 75 then needs about half of the city at level 3 and the rest at level 2.
- Looks of buildings, roads and clothes and the reading on the main screen keep using points and the five looks (`WealthLevel`). A building's points move to where they belong by 40 in 30 seconds.
- Events (budget, mafia, a royal present) push a building up or down by 40 points on top. That wears off by 40 points in 6 minutes, and a loss only while the city is within its budget. Events change looks and the reading, never anybody's level. The budget also takes a real level from a shop, as before.
- Happiness and neighbours no longer decide wealth. `Neighbourhood`, `WealthRules`, `HomeIncome`, `WorkerWealth` and the gold icons while placing a building go.

## What used money

| Was | Becomes |
| --- | --- |
| Wages, `JobRules.PayFor` | Gone. People prefer work on a higher level, wherever they can get |
| Room upgrades raise pay (`UpgradeSteps`) | Gone |
| Prices of food and cars | Food is free for everybody. So are cars (*default*) |
| Broke people go to the bank | Gone. The bank is one of the shops people drop in at |
| Shop tills, bank reserves | Gone |
| Shop rooms "+10/20% sale value", bank rooms "reserve recovery" | Happiness for each visitor who finished a purchase, 1 then 2 (*default*) |
| Factory goods "+% for stocked shops" | The same happiness, 1 for a delivery and 1 more per room level (*default*) |
| Robber takes up to 50 money | Only makes them unhappier |
| Robber at a shop | Makes everybody inside unhappier |
| Mobster takes a building's wealth and a tenth of the till | Only the building is pushed down |
| Mobster takes money from a person | Only makes them unhappier |
| Tronald Dump takes 25 money each | Buys businesses, see above |
| Bank view "Who holds the money?", "Money in circulation" | How many people are at level 3, 2, 1 and 0, and the city's wealth over the last minute |
| Info "50 money", "Pays 30", "Till 100" | "Wealth level 2", "Workers reach wealth level 2" |

Building points, the vaults, interest and the budget of the real account stay as they are.

## Saved cities

Old keys `money` of people and shops are ignored. `wealthPoints` of a building is where its points start, and they move to where they belong. Rooms: see above.

## Choosing what a home room gives

Ulrik on 2027-01-01: "I would like to also be able to select the upgrade. More people, or more happiness. Each tier will add on to the previous one". It replaces the fixed bonus per kind of room.

- Every upgrade of a home room asks: one more resident, or happiness +2 for everybody who visits it, once (*default* amounts). The pop-up shows both with their numbers, and what was picked so far. A level 3 room holds two picks, in any mix.
- A room saves its picks.
- More people can't be picked while the city is full (100 people). The pop-up says that people keep the happiness after one visit.
- Rooms in saved cities get people for bedrooms and guest rooms, and happiness for all others.

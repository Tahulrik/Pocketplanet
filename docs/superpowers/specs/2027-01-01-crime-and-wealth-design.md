# Robbers and the mafia

Status: asked for by Ulrik on 2027-01-01 ("ensure that robbers work and steal wealth from citizens (they dont add to themselves) and mafias, extort wealth from buildings"). Everything marked *default* was chosen while building.

## What was wrong

- Overspending sent a robber, but only ever to a shop. Nobody robbed citizens in an ordinary game.
- The loot went into the robber's own wallet, so the city's money stayed the same.
- A robber who found everybody indoors gave up at once. A victim who walked on lost next to nothing.
- The mafia never came. Only the M key started it, and that failed without an Italian restaurant, which has no card in the build menu.
- Extortion took a tenth of a shop's till and left the building's wealth alone. A mobster let out of a cell stood still for ever.

## Rules

- **Robbers take money from citizens.** They look for the nearest citizen outside with money, run there and hold them up. They take 3 money per second, 50 at most. With nobody outside they wait up to 60 seconds, and after three people got away they give up (*default*). Only when no citizen has money within reach on foot do they rob a shop instead (*default*).
- **Mobsters take wealth from buildings.** They pick a random home, shop or bank that has any wealth or money left, go inside and demand payment every 10 seconds, the first time after 5. Half the time the building pays: it loses one wealth level, which sinks over 30 seconds like on a bad budget day, and a shop also loses a tenth of its till. Otherwise they smash things and ask again. Only when no building has anything left do they turn to a citizen (*default*).
- **Nobody keeps the loot** (*default* for the mafia). It is lost to the city. If the mafia's own house grew richer, overspending would not make the city poorer.
- Police stop both. Whoever is caught before the payment gets nothing. A victim can go on as soon as the criminal leaves, is caught or disappears.
- The budget event that brought a robber now brings a robber or a mobster, each half the time (*default*). If one is impossible the other comes. A full city is no protection: criminals don't count towards the limit of 100 people.
- A mobster comes from an Italian restaurant if there is a working one, otherwise from the wealthiest home (*default*, after Ulrik's "the mafia is probably the wealthy"). Criminals never count as residents of the building they come from.

## Structure

- `Banking/CrimeEvents` picks the crime and where it starts. `BudgetEffects`, the R and M keys and two debug menu buttons call it.
- `Citizen_Criminal` holds what both kinds share: no money of their own, leaving the building and releasing the victim when they disappear, disappearing with their hideout, and `PlanCrime`, which also follows a release from a cell.
- `HeldVictim` stops exactly the task a victim is doing and lets that same task go on, also when the victim was stunned in between.
- `ExtortBuildingAction` replaces `ExtortStoreAction`. `BuildingWealth.Lower` does the rest.
- Criminals are not saved, as before. What they took is.

# Blockman

Blockman is the greatest reward in the game. The player can't place him: his card is in the events menu in god mode only (`GodModeCards`).

- **How a city earns him:** at least 20 working buildings, an average happiness of 80 and an average wealth of 75, on 7 different days. The days don't have to follow each other, and one check that succeeds is enough for a day. Happiness that high needs a budget that was kept for a while, so he rewards the budget above all. Wealth that high needs about half of the homes and workplaces at level 3 and the rest at level 2.
- **He stays.** A city that has earned him keeps him, whatever happens to it later, and gets him back each time it is opened. One placed in god mode is gone after closing the game.
- **Skipped days count:** *Next bank day* in the debug menu lets the city count once more.
- **Cheats don't count:** no day is counted in god mode, or while the debug menu sets happiness or wealth.

All numbers are in `Assets/Scripts/Hero/HeroRules.cs`. `HeroArrival` checks the city and brings him, `HeroProgress` counts the days, `HeroPart` saves them. Tests switch `HeroArrival` off.

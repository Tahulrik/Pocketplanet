# New games and test levels

**A new game** has only the bank on the planet, nobody lives there, and the player has 30 points, which is what power (3), water (3) and eight small homes (3 each) cost. Each home brings one resident, and each plant needs one worker, so with fewer homes nobody is left for the bank and everyone works without a break. The bank holds at most 20 points, so the first daily award only counts once the player has spent more than 10.

`CityGround` in `Main.unity` keeps the land around the bank free of mountains. Don't move or resize it: the mountains of every saved city depend on it.

**Test levels** add buildings to a new game, so that trying something out needs no building first. They exist only in the editor and are never saved, and they never touch the saved city.

| Level | Has, next to the bank |
| --- | --- |
| Starting Town | The old starting town in three layers: tool shop, six small homes, power, water. Points as in a new game |
| Every Building | The town, more homes and one of every other building, also bunker, vault and generator |
| Shops | The town, more homes, every shop and restaurant, and a factory for each of them. For a car dealership, switch one to cars |
| Emergency Services | The town, more homes, hospital, police, fire station and missile silo |
| Travel | Homes, harbor, airport and subway on two continents, and a bridge |

All but the first start with 100 points. Shops in the other levels stay closed until a [factory](factory.md) makes their goods. **Shops need factories** in the debug menu (F1) switches that off.

## Starting one

- In the editor: menu `Pocket Planet/Test Levels`. `New Game` there starts an empty planet without loading the saved city.
- From the command line, with the game stopped: `unity command menu --path "Pocket Planet/Test Levels/Travel"`. It opens `Main` and enters Play Mode.
- In a PlayMode test: `yield return TestTown.Load();` for the starting town, `TestTown.Load("Travel")` for another, `TestTown.LoadNewGame()` for only the bank.

A level is used for one start. The game after that is an ordinary one again. Scripts in `AgentScripts` that look for a shop, a home or people need Starting Town.

## Changing one

`Scripts/TestLevels/LevelCatalog` lists what stands in each level, with the place along the rim and, if it matters, the layer. A building goes to the nearest free spot where it is allowed. New buildings show up in Every Building by themselves. A new level needs a line there and one in `Editor/TestLevelMenu`.

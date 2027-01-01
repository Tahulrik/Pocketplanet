# Military base

Fights Blockzilla with soldiers, tanks and jets. Design and reasons: [spec](superpowers/specs/2027-01-01-military-base-design.md). All numbers to tune are in `Assets/Scripts/Military/ArmyRules.cs`; the price is on the prefab `Special_Building_MilitaryBase`.

- **`Building_PublicService_MilitaryBase`** is an `EmergencyStation` with the usual core upgrade, two places outside and rooms. It sends one unit a second after every loose monster: machines first, the rest on foot.
- **Stations that answer calls** (fire, police, hospital) extend `CallStation`, which picks one crew for each call. The base doesn't.
- **A station decides what its garage and helipad hold** with `Offer` (name, text and picture in the menu) and `Equip` (the vehicle).
- **`WarMachine`** (`Tank`, `FighterJet`) takes one soldier aboard, runs by itself until its ammunition is gone or no monster is left, and then rearms at home. `MachineDuty` is what the soldier does meanwhile: nothing, until they report back.
- **`SoldierDuty`** keeps a soldier on foot at shooting distance. They stop at the shore.
- **Drawing order:** tank and soldiers are in front of Blockzilla. The jet is in front on its low pass and behind him on its high pass, and its missiles and explosions keep the order it had when it fired.
- **Another monster** only has to be found by `Threats`.
- **Pictures** come from `AgentScripts/make-military-art.py`. `AgentScripts/MilitaryBaseCheck.cs` plays a whole fight in Play Mode and takes pictures.

# Giant robot

A hangar with a sleeping robot turns up by itself, and the robot wakes up to fight Blockzilla. Design and reasons: [spec](superpowers/specs/2027-01-01-giant-robot-design.md). All numbers to tune are in `Assets/Scripts/Military/GiantRobot/RobotRules.cs`.

- **[`BuildingArrival`](arrivals.md)** places one hangar when [high happiness](blockman.md) draws the robot. Blockzilla and the robot have the same odds of landing a hit or counter. In god mode the hangar is also in the build menu, and a card in the events menu calls one at once.
- **`RobotHangar`** mends the robot and sends it out. **`RobotCondition`** is the robot's health, shared with the robot, because the robot can outlive its hangar.
- **`GiantRobot`** flies to the monster, fights it and goes home. `RobotFlight` moves it, `RobotRig` and `RobotPose` hold its limbs, `RobotBlow` lists its blows, `RobotEffects` draws flames, sword trail and beam.
- **`IMonsterRival`** is how Blockzilla knows whom he fights: `Intercept` on landing, `Release` on leaving. The robot stands to his left and Blockman to his right.
- **A monster has one robot at a time.** Two would stand on the same spot, so `Lookout.NearestFree` skips a monster that has one.
- **Pictures** come from `AgentScripts/make-robot-art.py`. The joints in `RobotRig` are the ones at the top of that script, divided by a hundred. Keep the robot blocky: plain rectangles on a grid of five, no outline.
- **`AgentScripts/GiantRobotCheck.cs`** plays an arrival, a fight and a knock-out in Play Mode and takes pictures.

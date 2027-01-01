# Backup generator

A **Backup generator** card (2 points, underground) keeps one neighbourhood working when the city has lost its power plant. A damaged or burning plant still gives power, so only losing it matters.

- Level 2 (5 points) has fuel for 180 seconds and reaches 8 units each way, level 3 (8 points) 300 seconds and 10 units. At level 1 it is 90 seconds and 6 units. It keeps giving power during the work. A collapse takes it back to level 1.
- It is placed like a bunker or a vault, has the same health and damage, and costs 1 point to repair and 2 to rebuild. Building or rebuilding takes 2 minutes, and it gives power when it is finished.
- It starts by itself and powers every building within 6 units along the street, on any layer. That is a quarter of the planet.
- A full tank lasts 90 seconds. It empties only while there is no power plant but still water, because power alone runs nothing. While a plant works it refills at half speed. A new or rebuilt one is full.
- The panel says "Backup power" while one runs. Its fan spins, the engine shakes and the gauge shows the fuel. The lamp is green when ready, yellow when running and red below a quarter.
- People whose home is dark still shop and work where there is power.

`GeneratorYard` decides who gets power and hands it to `PlanetUtilities` as `IBackupPower`. `Building.IsOperational` asks `PlanetUtilities.Supplies`. Supply is worked out live, so nobody walks out in the moment the plant is lost. Play it through with `VaultCheck.RunGenerator` and `VaultCheck.RunCommute` in `AgentScripts/VaultCheck.cs`.

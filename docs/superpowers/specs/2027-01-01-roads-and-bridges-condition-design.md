# Roads and bridges that follow their neighbourhood

Ulrik on 2027-01-01: "Roads should most definitely also change with wealth and happiness. Let it change based on the nearby buildings so one area can be run down and another in good quality. The same with bridges. Bridges can also break"

## Decided by Ulrik

- Roads and bridges take their look from the wealth and the happiness of the buildings near them.
- One area can be run down while another is well kept.
- Bridges can break.
- From earlier: values run from -100 to 100, a new city starts at 10, nothing looks bad before -20. Nothing bobs or bounces.

## My calls

- **Two kinds of signs, so both can be read.** Wealth is the material: potholes, missing slabs and rust, or polished slabs, lane lines and gold. Happiness is what people do with it: graffiti, cracks and dead weeds, or flower beds along the road and flower boxes on the railings.
- **Whose happiness:** homes count with the average of their residents. Everything else feels like the city does (as its windows already do) and counts a quarter, so an unhappy block isn't hidden by the shops in it. An abandoned building counts as the very worst of both.
- **A bridge has no neighbours in the sea**, so it goes from the look of the street on one shore to that on the other. A bridge itself says nothing about the street.
- **A broken bridge stays and can be repaired.** At no health left the middle of the deck falls into the sea. Nobody crosses, on foot or by car, until the repair is done. Look and walkway are kept. It costs what a wrecked building costs (2 points, 10 seconds). A new bridge would cost 3 plus 2 for the walkway.
- **A broken bridge can't be hit any further.** Only the player removes one.
- **Neglect never breaks a bridge.** It looks bad, but only meteors, Blockzilla and other attacks break it. Losing a route without an event to blame it on would feel random, and a poor city could least afford the repair.
- **A notice** tells that a bridge broke, because it may happen off screen.

## How it gets made

- **`StreetCondition`** (was `StreetWealth`, once a second): collects place, wealth, happiness and weight of every building. `StreetBlend` (was `WealthAlongStreet`, pure) spreads each over 2.5 units and then fills bridged seas from shore to shore. Nothing is uploaded until some place changed by more than 6 of 255, so a chat doesn't make flowers come and go.
- **`PlanetView.ShowStreet(wealth, mood)`**: one texture with two channels, a texel per sample of the rim, which was one channel.
- **`Street.hlsl`**: the street functions move out of `PlanetSurface.shader`, with the signs of happiness added, so the road on a bridge is the same as on land.
- **`BridgeSurface.shader`** on the bridge's own sprite, so there is no extra draw and no repainting: the painted picture stays as it is and the shader adds wear or care per place, from the same texture. `BridgeSurface.cs` hands it the picture's area, the radius and the place on the rim.
- **Breaking:** `Building.TakeDamage` calls a virtual `GiveWay()` at no health, which is `Kill()` for everything but a bridge. `Bridge.GiveWay` sets health to 1 and `IsBroken`, closes both crossings, brings people ashore (stunned, as for a bridge that falls), and repaints. `Update` ends `IsBroken` as soon as the health is full, by a repair or by a guest who mends buildings, and opens the crossings again. A break during a light repair is mended by that repair, as for any building. A broken bridge cannot be moved.
- **`IsOperational`** is false while broken. `CanUpgrade` too. An upgrade that was under way goes on, as it is paid for; the repair waits for it.
- **Cars:** `Vehicle` and `Tank` already stop at the shore when the road under them is gone. `DeliveryVan` drove over the water and now gets ashore at once.
- **`BridgeSurface.shader`** draws the break from the whole picture, so nothing is painted at the moment of the hit: both halves of the middle swing down into the water, and what stood over the gap drops. `WaterSplash` follows once.
- **Parked cars** on the bridge are brought ashore (`Vehicle`, `DeliveryVan`).
- **Saving:** `broken` in `SaveUpgrades`, read in `LoadUpgrades` together with the health. In `Prepare` it would be too early: the health is still full then, which would end the break. Missing in older saves, which means not broken.

## Checks

- Edit Mode: the blend, weights, arc zero, a bridged sea between a rich and a poor shore.
- Play Mode: a bridge at no health stays and blocks; repair opens it with its walkway; saved and loaded broken; a broken one takes no more damage.
- Watch: run-down, normal and well-kept side by side, a mixed street, the three bridges, breaking with people and a car on it.

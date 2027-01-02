---
name: building-art
description: Use when drawing, adding or changing Pocket Planet buildings, upgrade levels, signs, moving parts, surface facades or underground rooms. Covers block art, wealth and happiness feedback and real occupants.
---

# Pocket Planet building art

Read [building scale](../../../docs/building-scale.md) and [city vitals](../../../docs/city-vitals.md) before changing an exterior. Work from the Unity project in `Pocketplanet/`.

- Draw to the existing block grid with the town's outlines, doors, windows and palette. Make the function recognizable from the silhouette and equipment. Keep the entrance, work areas and installed upgrades visible. Use actual citizens for occupants, performers and riders. Never bake people into the building or its decoration.
- Leave homes, apartments and residential towers unsigned. For other buildings use a pictogram in place of lettering. Fit it beside or above the door, inside an existing panel, or on a billboard with visible supports fixed to the roof. Reuse `BuildingIcons.Category`, `BuildingPlaque`, `SignMount` and `AgentScripts/make-building-signs.py`. Use a star for attractions, a cart for shopping, a briefcase for workplaces, a flame for fire stations, a red cross for hospitals and a single lightning bolt for power. Check the mount after growth or a facade swap. Keep moving parts, boarding points and doors clear.
- Give each service a recognizable outline using stepped roofs, projecting wings or towers on the block grid. Check the bell, clock, medical emblem and lookout posts at city scale. Fit helipads to their individual roof heights, clear of the bell tower and check garage clearances.
- Show both wealth and happiness at every level. Wealth changes materials and upkeep through `WealthFacade` and `RoomWealth`. Happiness changes how people tend the place through `WindowMood` or decorations on a windowless front. Map real openings in `FacadeMap`. Use residents' mood at homes and city mood elsewhere. Keep the two signals visually distinct.
- Check every view of the same building. Give underground stations, shelters and other buried rooms a sign and condition details. Reuse the connected surface building's wealth or the city average for independent rooms. Preserve warning signs, passengers, stored goods, gauges and collapsed art. A visual change must leave travel, prices, capacity and saved progress intact.
- Keep source generators, prefabs, sprite pivots, room plans and animation paths aligned. Check city scale, close-up and underground views at low, ordinary and high values, with mixed wealth and mood. Check fresh construction, growth and restored levels. Follow [project verification](../../../docs/claude/verifying-and-tests.md).

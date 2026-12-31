# Interior damage and repair

Status: agreed with Ulrik on 2026-12-31. This is step 1 of "interiors show condition and wealth".

## Decisions

- Building health stays the only source of truth. Every hit lands in one random room and spills into the next room once that room has nothing left. The rooms' losses always add up to the building's missing health.
- Three stages, shared with the exterior cracks (`BuildingDamage`): intact from 70%, light below 70%, heavy below 35%. A room uses its own share of the building's health, so one room can be wrecked while the building still counts as intact.
- Repair restores every room along with the building. It is built separately, see [building repair](2026-12-31-building-repair-design.md). Open: Ulrik chose a flat 1 point here, while the timed repair costs 1 or 2.
- Selecting a damaged building shows its condition after the name and in Info.
- Residents of a damaged or wrecked home lose 5 or 10 happiness until it is repaired. A civilian visiting another damaged building gets that building's penalty while there. The worse of the two counts, never both.
- Interior damage is drawn on top of the existing room pictures: cracks, soot and debris. No new room pictures.

## Structure

- `Buildings/Interiors/RoomDamage.cs` (new, plain class, one per `Building`, created on first damage): holds the loss per room, never more than the room's share. `Settle()` compares the sum with `MaxHealth - Health`, puts any surplus loss in a random room with spill-over, and scales down after healing. If the room count changes because a shop changes trade, losses of removed rooms land again. `StageOf(int room)` settles, then uses `BuildingDamage.StageFor(capacity - loss, capacity)` with `capacity = MaxHealth / roomCount`.
- `Building`: `InteriorRooms` returns the home's rooms or creates `Workplace` lazily (moved from `HouseCutaway`). `TakeDamage` settles the ledger before and after each hit. The first call records any repair since the last hit, so the new loss lands in one room.
- `UI/Interiors/RoomScars.cs` (new, `MaskableGraphic`): draws the blocks of `ScarPattern` for a stage. `ScarPattern.cs` (new, pure): seeded layout, light is a subset of heavy. The scars sit above the furniture and below the occupants.
- `RoomTile.ShowDamage(stage)`; `HouseInterior` calls `HouseCutaway.RefreshState()` in its existing 0.2 s refresh.
- `BuildingActionProvider`: the condition in Info. `SelectionNameplate`: condition after the name.
- `PersonMood`: the penalty above, calculated when happiness is read.

## Known limits

- Fire takes 1 health at a time from random rooms, so after a fire the rooms look evenly damaged. Large hits leave the clearest differences.
- Cracks are drawn over furniture as well as walls.
- The ski resort has no interior test yet.
- Individual happiness is only displayed today. Nothing reacts to it yet.
- Health and room levels are not saved between sessions.
- The Main scene starts with 100 points, so the price cannot be judged there yet.

## Parked steps

2. **What wealth means:** where it comes from (till, wallets, room levels or budget) and one rule for homes, shops and public buildings. Room levels 1–3 already look like wealth, so a wealth level must be clearly different.
3. **Wealth art** for every building and room type, layered rather than one picture per combination.
4. **City mood from residents' happiness.** Settled and started in [city mood](2026-12-31-city-mood-design.md).

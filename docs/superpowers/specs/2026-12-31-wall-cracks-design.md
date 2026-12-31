# Wall cracks

**Why:** a building's condition should be readable from the street, so a bad day leaves visible scars on the town.

## Behaviour

- Below 70% health: a few short cracks. Below 35%: the same cracks grow and branch, and chunks of wall are missing.
- Each building keeps its own pattern. Losing health only adds to it.
- Cracks stay on the wall: never over windows, doors, signs or roofs.
- Damaged buildings keep their colour and get no boards; grey and boarded means abandoned.
- If health rises again, for example through reinforcement, the cracks step back.

## Not in this step

1. Windows following health, once the window mapping is finished. They should read the same `BuildingDamage` stage.
   Open: windows broken by fire currently stay broken after the fire is out.
2. Repairing buildings. Until then cracks are permanent, which is an accepted, known risk.

Also open: damage only starts a fire below 0.5% health, possibly meant to be 50%. Changing it would make most badly
cracked buildings burn as well.

## Approaches

- **Drawn in code from the window map (chosen):** one generator covers every building and matches the broken glass.
- Painted overlays: richer, but each building shape needs its own art.
- Shader: hard to keep off windows and signs.

## Build

- `BuildingDamage`: turns health into `Intact`, `Light` or `Heavy`.
- `CrackPattern`: picks the wall cells for a facade and seed. No scene access.
- `FacadeCracks`: draws the pattern, and redraws when the stage or the shop front changes.
- `Building.TakeDamage` attaches `FacadeCracks` on the first hit. That is the only hook.
- Tests: every building sprite gets light and heavy cracks clear of openings; a hit house gains, grows and loses cracks.

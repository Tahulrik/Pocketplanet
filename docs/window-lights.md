# Window lights

Windows switch on one by one around sunset and go out one by one around sunrise, following the sun over the place where the building stands. The sun takes 3 minutes around the planet.

- Every window has its own hours (`LightHours`), in degrees of the sun's turn since noon: on between 82 and 115 (sunset is 90), off between 252 and 302 (sunrise is 270).
- In buildings with more than five windows about a quarter stay dark all night. The way in is always lit.
- Without power every window is dark. A backup generator keeps the ones in its reach on. Abandoned buildings have no lights.
- `GlassMesh` redraws only the glass, from the facade's own picture, and `WindowGlass.shader` swaps the painted colours for lit or dark ones. It is one mesh per building, repainted only when a window switches.

A new facade needs its windows in `FacadeMap` and the usual glass colours in its picture. Other colours go in the shader's list. See it with `WindowLightCheck.Run` in `AgentScripts/WindowLightCheck.cs`.

## People looking out

Every 8 to 30 seconds somebody who is at home opens a window of their home, looks out for 4 to 9 seconds and closes it again (`WindowWatch`, `OpenWindow`). Only residences do this. At night only lit windows open, and broken or shuttered ones never do. `WindowPlants.shader` keeps the plants that are painted on a sill in front of the person; it knows them by their colours.

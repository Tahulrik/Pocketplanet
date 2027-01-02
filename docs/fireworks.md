# Fireworks

An event that happens by itself: 30 rockets in about 20 seconds over one place, where it is night. The last nine go up almost together.

- **Good:** every resident within 4 units of the show gets the **Fireworks** buff of 5 with the first burst, also indoors, but not who lies fainted. It works like [every other buff](city-vitals.md#what-changes-happiness): a second show adds nothing, but makes up for bad events.
- **Bad,** 1 time in 3: the same, and two rockets come down on two buildings in the same area and set them on fire. Buildings that can't burn, are abandoned or burn already are left out. With nothing left to hit, the rocket bursts in the sky.
- **How often:** every 30 seconds of play there is a 5% chance, so about every 10 minutes. It then waits until it is night over some building. One show at a time. It stands still while a building is open from the inside, and it is not saved.
- **Events menu:** **Fireworks** and **Bad fireworks** start a show where the camera looks, at any hour. **Protect city** prevents the fires.

## Code

`Scripts/Fireworks`. `FireworkNights` decides when and where, `FireworkShow` runs one show with what it does to people and buildings, `Firework` is the flight of one rocket and `Burst` its sparks. `BurstStyle` lists the kinds: a ball with a core, long streaks, a gold willow, a palm, a ringed planet and white glitter. A new kind is one line there. Rockets climb behind the houses in one mesh, and all bursts share another in front, at most about 4,000 squares in the finale. Tests switch the event off with `FireworkNights.IsOn`.

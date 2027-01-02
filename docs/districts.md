# Shelters and orbit

In the Main scene, zoom into the street. One finger drags the planet sideways and pans up or down. A quick sideways swipe keeps the planet turning until it slows down or is touched. The view stays where it is let go, at every height: subway, bunkers, street, sky, space and orbit. The surface resists: pulling down from the street, or up from underground, gives a little and springs back unless the pull goes on for a quarter of the screen. Only then does the ground open or close. A drag up from underground stops at the street. The next drag goes on through the sky to orbit in one movement. Coming down stops at the street too.

The same Build menu, tap menu, pinch and layer swipe work everywhere. On a PC, a right click or Escape cancels what is going on: it lets go of a held card, closes a menu or leaves a room.

[Dragging a bunker](superpowers/previews/bunker-drag.png) · [No room](superpowers/previews/bunker-drag-refused.png) · [Placing an entrance](superpowers/previews/bunker-entrance-held.png) · [Bunkers with an entrance](superpowers/previews/bunker-entrance.png) · [Without one](superpowers/previews/bunker-no-entrance.png) · [Connected bunkers](superpowers/previews/district-network.png) · [Sheltered citizen on a phone](superpowers/previews/district-resident.png) · [Collapsed bunker](superpowers/previews/district-ruins.png) · [Orbit](superpowers/previews/district-orbit.png) · [Orbit on a phone](superpowers/previews/district-orbit-phone.png) · [Collision](superpowers/previews/district-collision.png)

## Building underground

Pan down below the street. The Build menu then shows what can be built there. Drag the **Bunker** card into the ground, as with any building. There are no fixed sites: a bunker fits wherever its own width of ground is free below land. The preview follows the finger along the bunker depth, tinted green where it fits and dark where it does not. Letting go on free ground builds and charges; anywhere else costs nothing. A civilian bunker costs 2 points and starts with four beds, food stores and 100 health. It owns its own stretch of the planet's first underground band. Surface construction, demolition and home expansion leave it in place. A silo needs both surface land and its launch shaft, including while under construction. The [subway](subway.md) runs below the bunkers.

A bunker shelters nobody until it has a **Bunker entrance**, a small surface building for 1 point. It stands on any layer, like other buildings, whether or not there is a bunker yet. One entrance leads to every bunker within 3.2 units on the same continent (4.2 at level 2 and 5.2 at level 3), and through open tunnels to the bunkers joined to them. A launch shaft or subway stairwell in between blocks the way. Without power or water it still works, but nobody runs into a burning one. An entrance that leads to no bunker does nothing: nobody runs to it, a crossed out arrow hangs on its door (`DeadEndSigns`), and tapping it shows a red bunker icon. It starts to work by itself once a bunker in reach is finished, and stops again when the last one is gone. A bunker without a usable entrance shows "No entrance" and can't call people to shelter. `EntranceRoutes` works all this out again whenever the ground, a bunker or an entrance changes.

Tap a bunker for its menu. **Link** joins it to the nearest bunker on the left or right. Links span up to 3.2 units along the rim and cannot cross occupied ground. Tap a tunnel to seal or reopen it. Sealing a passage stops new arrivals from using it. People already inside leave by any entrance that still reaches them.

**Upgrade** adds two beds, twice, or 12 seconds of food. Each costs one point. **Level 2** and **Level 3** (5 and 8 points) dig another floor with four beds below the room and add 100 health. The bunker stays open during the work. See [underground levels](superpowers/specs/2027-01-01-three-levels-design.md). **Info** shows health, beds, food and tunnels. Tap a person inside to see their happiness and the penalty for being sheltered.

## Emergencies

Fire, incoming meteors and Blockzilla trigger evacuation. Nearby civilians run to an entrance and use the shortest available route through open tunnels to a reserved bed. A reservation becomes protection when the person reaches the entrance. **Shelter** calls everyone on that land to the selected bunker and the ones joined to it. **All clear** releases people at the entrance they used, or the nearest one that works.

When every entrance is destroyed, the people inside are trapped. They stay safe, also after the alarm. As soon as the player can't see the bunker they are home, by the same rule as residents who can't walk to a new home (`Sight`). A new entrance lets them walk out. Someone without a home appears on the street above the bunker instead. A continuing fire can renew the alert.

A stay costs 4 happiness once, and 11 more when the food runs out. There is food for 12 seconds, and each food reserve adds 12. The city status strip shows the average happiness of all civilians, which also sets the planet's mood.

Surface meteors transfer 42% of their damage to nearby bunkers. Blockzilla's footsteps also shake them. A standing bunker can be repaired for one point. At zero health, the bunker releases its occupants and loses its tunnels. Rebuilding costs 2 points, takes as long as a new bunker and resets room upgrades. The collapse itself takes the bunker back to level 1. A new bunker takes 2 minutes. Nobody can shelter in it, and nothing can damage it, until it is finished. Removal frees the entire footprint.

## Spaceport

A missile silo costs 12 points and starts as an empty base that neither fires nor launches. It is a command bunker with a bay on each side. The right bay is open from the start. The left one is closed off by a barbed-wire fence until the **Core upgrade** for 25 points. A second core upgrade for 35 points builds a taller bunker with a third bay on its roof. Tap the silo and choose **Upgrade** for the core, or to fill an open bay for 3 points:

- **Missiles** stand underground, below two doors. The doors open just before a launch and shut again after it. Each bay holds [four missiles](#missiles) and comes loaded. Missile bays take turns. The first one unlocks the underground launch bay, which makes room for up to two more.
- **Rocket pad** lets the silo build one rocket at a time and keep it until launch. Every further pad holds another rocket.

All bays may hold the same part. The right bay fills first, then the left one and the roof. Parts stay until the silo is demolished or destroyed. **Info** lists what is installed.

Inside the silo, **Bays** shows the installed modules and the next open or locked bay. The player can confirm an installation, core expansion or spaceplane conversion here using the same prices and rules as the street menu. An upgrade that reaches 100% while the player is inside finishes when they return to the city.

Upgrades take time behind a green scaffold, one at a time, like those of any other building: 90 seconds for the second bay, 150 for the third, 45 for a part and 60 for a spaceplane pad. The question before it names the time, a tap on the silo shows the progress, a fire pauses it, and god mode keeps it under 10 seconds. The scaffold stands around the bay that changes, or around the bunker for the third one. Missiles that are there already keep firing, and the stock stays as it is until a new launcher adds its own four.

[New silo](superpowers/previews/silo-bays-new.png) · [Launch](superpowers/previews/silo-bays-launch.png) · [Missiles and a rocket](superpowers/previews/silo-bays-full.png) · [Upgrade menu](superpowers/previews/silo-bays-menu.png) · [Inside](superpowers/previews/silo-bays-inside.png)

#### Missiles

Every meteor gets one missile, from the nearest silo that can still hit it in time. The missile climbs out of its shaft, flies around the planet to where the meteor will be and bursts it high in the air, without harm below. One silo covers the whole planet.

The stock only goes down. The panel under the doors shows a small missile for each one left and a dark shape for each one fired, and gets a red rim when it is empty. The missile icon over a selected silo turns yellow at half the stock and red at none. **Refill** in the silo's menu fills everything for 1 point per two missing missiles. It is not possible during a fire or a repair. A city saved before silos had a stock starts with a full one.

`MissileStock` holds the numbers and `MissileCourse` the flight. Missiles find their meteor by distance, so physics layers have no part in it.

A silo with a free pad shows **Rocket** in its menu. A rocket costs 3 points and takes 20 seconds. The crane lowers a booster, a tank and a nose, and the finished rocket waits on its pad. A fire or a repair pauses construction, a power or water outage does not. The rocket is lost only when the silo is destroyed or demolished. **Info** shows how far each rocket is.

[Under construction](superpowers/previews/rocket-assembly.png) · [One on each pad](superpowers/previews/rocket-both.png) · [Silo menu](superpowers/previews/rocket-menu.png) · [Liftoff](superpowers/previews/rocket-liftoff.png) · [Orbit view](superpowers/previews/rocket-orbit.png)

**Launch** is free. It is in the silo's menu, and asks what the rocket carries: a satellite, or a part of the space station. It needs power and water, no fire, no repair and room for the load. A satellite's rocket climbs for four seconds, releases a satellite and shrinks away. The satellite makes everybody 3 happier at that moment, and everybody who moves in later. Losing it costs them the same. Four satellites fit in orbit, counting rockets on their way up. At the limit the Launch menu greys the satellite out and says "Full · 4 / 4". A saved city with more keeps them. A fifth rocket can wait as a spare. A meteor that collides with a satellite or a climbing rocket destroys both. Its surface blast is skipped and the satellite bonus ends.

The silo's **Info** shows how many satellites and station wings are up and what was lost in the last strike.

### Orbital hazards

Every 30 seconds of play with a satellite or station in orbit there is a 3% chance of one event. With a station up, both events are equally likely. With only satellites up, it is always debris. The status line names the threat and then the outcome. A pulsing marker shows the expected point of impact four seconds ahead.

- **Solar flare** sends a wave of plasma at one station. Lasers cannot stop it. A working shield takes the hit, otherwise the station loses its newest wing or its bare core.
- **Space debris** crosses launch traffic on its way to where a satellite will be. Without satellites it heads for a station. A staffed station can shoot it down with a charged laser in sight and free of meteor duty. Like a meteor it hits at most one target, which can also be a climbing rocket or a flying spaceplane. Ground missiles still track only meteors.

The **Events** menu in God mode can start either event. Each needs a target already in orbit. Warnings and incoming strikes pause inside buildings. Loading a city clears active events.

**Falling wreckage.** Pieces fly out of the destroyed hardware, including after meteor hits. Small fragments burn up. A satellite, climbing rocket or station module also sheds one heavy piece unless a working shield took the hit. It can be shot down, hit other hardware or reach the surface. It cannot hit the same station it came from. A secondary hit scatters small fragments only. A heavy piece hitting the ground does 3 damage and starts fires within 0.5 units. A stricken spaceplane itself falls instead. Once released, wreckage keeps falling even if you open a building.

### Space station

The first station rocket builds the core. Its solar arrays and water tanks serve the station alone and leave all four docks free. In older saves, any solar wing is removed and its dock becomes available. It makes nobody happier by itself, only people who visit it. Each later one adds a wing, up to four in any mix:

- **Habitation:** room for the four visitors of one spaceplane.
- **Garden:** visitors come home 15 happier for each dome.
- **Shield:** a bubble that takes one hit from a meteor, debris or a solar flare and is then used up. It protects only the station.
- **Laboratory:** 1 point more in every daily award.
- **Defense laser:** burns one meteor or piece of space debris on its side of the planet, then recharges for 120 seconds. A new one arrives empty. It fires before the silos do, so it saves missiles.
- **Medical bay:** two beds. A visitor without a job who had bad events stays until they are forgotten, one point every 10 seconds.

**Crew.** The core has two work slots, and nothing on the station works until somebody is there. One of the two is enough, however many wings there are. The slots belong to the nearest silo with a spaceplane pad that people can reach, and are in its **Mission control** room. The crew is hired, relieved and replaced like all other staff. They wait in the hall and fly with the spaceplane like visitors, but stay when it leaves, and come down with a later one when their shift is over. They get no extra happiness for the trip. A station without a habitation wing takes one plane below its core. Without a crew, shields are down, gardens don't count and visitors can't come. Spaceplanes need power and water at the silo to take off.

When the core is destroyed, a capsule brings everybody aboard back to their silo. A lost medical bay does the same for its patients.

The rocket flies to its dock in four to eight seconds, also from the far side of the planet. Satellites and station parts have separate limits.

At most two stations fit in orbit, counting a core on its way. At the limit the Launch menu greys the core out and says "Full · 2 / 2". A lost station can be replaced. Each stays above the pad its core was launched from, below the satellites; when the other one hangs there, the new one goes right beside it. Wings go to the nearest station that has room for them. Spaceplanes visit in turn the stations their silo has a crew for. The camera turns to it when a part is launched. Tap it for **Follow** and **Info**.

A hit takes a shield that is up first, then the newest wing, or the core when there are no wings. Without a core, wings still on their way are lost too.

[Core](superpowers/previews/station-core.png) · [Full station](superpowers/previews/station-full.png) · [Choosing a load](superpowers/previews/station-menu.png) · [Info](superpowers/previews/station-info.png) · [Garden and shield](superpowers/previews/station-shield-garden.png) · [Shield hit](superpowers/previews/station-shield-hit.png) · [Wings in the menu](superpowers/previews/station-wings-menu.png)

### Spaceplane

**Upgrade** turns an empty rocket pad into a spaceplane pad for 6 points, plane included. That pad builds no more rockets, also while the work goes on.

- **Timer.** The plane leaves 40 seconds after it lands, empty or full, and stays 40 seconds at the station. The time starts again after a fire, a power or water outage or a lost wing. A repair pauses it.
- **Passengers.** An idle resident who can walk to the silo may choose the trip, or a resort when there is one, so the silo needs homes on its own continent. People board as soon as the plane is home and has a station to fly to. When it is full or away they wait in the silo. Visitors leave a seat free for everyone in space who needs a way home. In an alarm residents stay off, and the plane leaves without them.
- **Waiting room.** The first spaceplane pad adds a hall with eight places to the silo's Inside view, two full loads. A second plane shares it. A place is taken at the door, so whoever finds it full does something else.
- **Windows.** One for each of the four seats, with the passenger's face in a helmet.
- **Happiness.** Back home, a traveller is 30 happier, even past 100, and 15 more for each garden dome that was there when they left the station. It lasts until they faint or are extorted. Later trips add only what is more than before. A star floats beside their head for two minutes.
- **Wings.** A flying plane keeps one habitation wing. Two planes with one wing take turns.
- **Crashes.** Meteors, debris and Blockzilla can hit a climbing or landing spaceplane. It frees its berth and falls trailing fire and smoke, even if its silo is destroyed. At impact it does 6 damage and starts fires within 0.8 units. Everyone aboard lands near the crash or on the nearest shore, fainted and without the extra happiness. The silo gets a new plane 20 seconds after impact.
- **Escape.** When the wing they visit or the silo is destroyed, a capsule brings everyone down unharmed. The plane goes with its silo.

[Plane on its pad](superpowers/previews/spaceplane-pad.png) · [Windows](superpowers/previews/spaceplane-windows.png) · [Waiting room](superpowers/previews/spaceplane-waiting-room.png) · [Liftoff](superpowers/previews/spaceplane-liftoff.png) · [At the station](superpowers/previews/spaceplane-docked.png) · [Crash](superpowers/previews/spaceplane-crash.png)

`StationPlan` holds the rules, `SpaceStation` the picture and hits of one station, `SpaceStations` the two of them, and `OrbitFleet` the flights. `Spaceport` flies one plane, `SpaceLounge` is the waiting room its passengers come from, `BoardPlane` and `SpaceTrip` are its passengers' actions, and `Berth` is the wing it keeps. `StationShield` draws the bubble, and `CrashLanding` puts people on the ground. `CrewBases` gives a station the silo its crew flies from, `StationCabin` holds who stays aboard, `StationSystems` the beds and lasers and `LaserDefence` picks the meteors. The designs are the [space station](superpowers/specs/2026-12-31-space-station-design.md) and the [crew and modules](superpowers/specs/2027-01-02-station-crew-and-modules-design.md).

All structures, occupancy and upgrades use the live city session.

## Checks

The Edit Mode placement test covers stacking a normal building over a shelter and rejecting deep foundations on every surface row. `BunkerEntranceTests` covers entrances, drills and trapped people. To watch it, run `AgentScripts/EntranceCheck.cs` in Play Mode with the entry `EntranceCheck.Run`. `BunkerCardTests` covers building, refusing and cancelling a bunker card. `SubwayViewTests` covers the drags. To see it, run `AgentScripts/ControlsCheck.cs` in Play Mode with the entry `ControlsCheck.Run` (all heights, cards and the bunker menu) or `ControlsCheck.Underground` (tunnels, held cards and frame cost). Results go to `Temp/controls-check.txt`, pictures to `Temp/controls-*.png`.

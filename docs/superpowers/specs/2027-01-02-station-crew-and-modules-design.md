# Space station crew and four new modules

Ulrik, 2027-01-01: "Just let the laser recharge. Laboratory is also nice to get some extra income. Solar panels is also nice, but the core looks like it already has those? They should probably be removed. I would expect the core would need a couple of workers that will keep the entire station alive no matter what modules it gets. A medical bay would also be nice. It has to take a while for bad events to be removed or it will be too powerful. So probably also limited space in it. The laser shouldnt work without workers in the station."

## Rules

| Thing | Rule | Chosen by |
|---|---|---|
| Crew | Two work slots per station, in the core. One worker aboard keeps every module going. Nobody aboard: no module works | Ulrik; two slots and one being enough is our reading |
| Laboratory | +1 point in the daily award, for each one | Ulrik picked it |
| Defense laser | Burns one meteor on its side of the planet, then recharges for 120 s. New ones start empty. Needs crew to fire and to recharge | Ulrik, number ours |
| Solar panels | Power for the whole city while no power plant works | Ulrik picked it |
| Medical bay | Two beds. Takes back one point of bad events every 10 s. A patient stays until all are gone | Ulrik, numbers ours |
| Docks | Still four wings in any mix | unchanged |

## Crew

The posts belong to a `Building`, like all posts, so jobs, shifts, slots, saving and the slot panel stay as they are. That building is the **base**: the nearest silo with a spaceplane pad that some resident can reach. A station keeps its base until the silo or the station is gone, and the silo saves which stations it crews. It has two posts for each of them. When one goes, exactly its two posts go. Without a pad a station has no posts and no crew.

- `Building` gets two hooks with today's behaviour as default: `CommuteFor(Job)` (a `WorkVisit`) and `ResumeDuty(Job)` (the same visit, used after loading). The silo overrides both.
- A crew member walks to the silo and waits in the hall like every traveller, as a `BoardPlane` that carries its `Job`. They take a place and get no priority (waiting room rule).
- The plane takes them up as a `SpaceTrip` that carries the `Job`. `Job.AtWork` is also true for a trip of this job that is aboard the station of its post.
- The relief arrives, `LabourMarket` hands over as usual, the former worker has no job any more and flies down with the next plane to the same silo. `Job.StepOut` also ends a `BoardPlane` of the job; it never ends a trip.
- A trip is over when its job has ended or belongs to another station, or when its treatment is done or nobody runs the station. Whoever is over goes with a plane of the silo they came from. Visitors of that flight have their seats first; then those who waited, up to four. Visitors can't take a pad seat that someone up there needs.
- `KeptWorkers.LetGo`, `WorkerStatus` and `LabourMarket.BeginExtraShift` treat a trip of the own job as work. Nobody is moved to a better job while they are in space.
- Silos with posts are added to `Workplaces.All()`. `BuildingLife.IsOccupied` keeps ignoring the posts of a silo.

## Planes

- A plane flies when a station can receive it: a habitation wing, or a station with posts and no habitation wing. Then it berths below the core, one plane at a time.
- A silo's planes visit its own stations in turn, then any other that welcomes visitors or still holds people of this silo.
- Visitors board only when the plane goes to a staffed station with a habitation wing. In the hall they are sent away when no station is staffed, so that the crew can get in.

## Loss

- Core hit: everybody aboard comes down in a capsule, each to their own silo. Medical bay hit: its patients do.
- Silo gone: a capsule brings down all its people, also those aboard the station.
- Plane wrecked: as today. Crew faint, recover, and walk to the silo again.
- A hit takes a working shield first. Without crew the shield doesn't count and the newest wing goes.

## Modules

`StationPart` gets `Laboratory, Laser, MedicalBay, SolarPanels` at the end (saved as numbers).

- `SpaceStation.IsStaffed`: staff not needed, or a trip aboard whose job is at work.
- **Laboratory**: `DailyAward.OfScience(labs)`, added in `BankEventHandler.CatchUp`, shown as "Laboratory n", saved as `awardScience`. Counts labs on stations that have a crew hired or aboard, because right after opening nobody has to be at work yet.
- **Laser**: `MissileDefence.Answer` asks `LaserDefence` first. A charged laser of a staffed station claims a meteor that it will see within 14 units before it lands, and burns it once it does. When the laser is lost or its crew leaves before that, the silos may answer. Charges are saved per dock.
- **Solar**: `PlanetUtilities` gets a second `IBackupPower`, `Sun`. `HasPower` asks it before the generators, still only while there is water. Generators save fuel while the sun gives power. The needs list says "Runs on solar panels in orbit".
- **Medical bay**: `MedicalBay` holds the patients of one dock. A visitor without a job who has `PersonMood.Setbacks` stays if there is a free bed. `PersonMood.Treat(1)` every 10 s while staffed.

## Saving

Saved: part, laser charge, and that a worker was on duty (`onDuty`, as today). After loading, a crew member who was on duty is aboard their station at once. Patients and passengers are home, as today. The silo saves the numbers of its stations, so it knows its posts when `Staff.Load` runs, before the stations themselves are restored.

## Drawings

The core loses its truss and panels and becomes the picture of `CoreIcon` (320 x 240). The bubble shrinks to fit. New 320 x 160 pictures for the four modules, in the same colours. `SpaceStation.Width` becomes 4.8, and the meteor test no longer follows the truss.

## Tests

`StationPlanTests` (berth below the core, shield that is off), `StationCrewTests` (crew flies up, modules stop without them, relief brings the former one down, core lost brings them down, saved crew is aboard), `StationModuleTests` (laser fires once, needs crew, recharges; award; power without a plant; treatment takes time and has two beds).

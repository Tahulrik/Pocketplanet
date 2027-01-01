# Choosing who works where

Ulrik, 2027-01-01: "I think buildings with workers also need an option to force workers into a slot, or lock them onto it. So if i click a room.that has work slots i can show all workers both on and off shift, decide if i want to lock them out to another job, lock the spot so it can't be filled or if there is a worker already will be prioritized to be filled. If i click a citizen i should be able to shift where they work as well"

Extends the [job system](2026-12-31-jobs-design.md). Everything marked *Default* is not confirmed by Ulrik.

## What the player can do

- **Inside view:** the pop-up of the room where people work (a station's dispatch, otherwise the first room) gets a "Workers" button. It opens a window with every slot of the building and everybody who belongs to it: on shift, on their way, and off shift.
- Each slot has a rule: **Auto** (as before), **First** (filled before other slots), **Closed** (nobody works there).
- Each worker can be **kept** in the slot or **moved** to another workplace. "Add a worker" puts any citizen into the slot and keeps them there.
- **Tapping a citizen**, in the city or inside a building, offers "Job": a list of all workplaces with pay, staff and distance, and "Automatic".

## Rules

- A kept citizen belongs to one slot and never takes, or is given, other work. *Default:* a slot keeps at most two people, so they can take turns.
- A kept citizen replaces a worker who is only there automatically as soon as they arrive. After a full day they rest like everybody else. Others fill in meanwhile, so the slot stays staffed, and the kept citizen comes back after the rest. Two kept citizens take turns by the day.
- With nobody to relieve them, a kept worker, or one in a First slot, stays and becomes unhappier, as before, but never leaves for a better paid job.
- Somebody kept who has fainted leaves the post at once, unlike other workers, but stays kept. The same goes for whoever is in hospital, in space or has no way to get there. Others fill in until they can come. The list says why they are away.
- People never die or leave the planet. Should a kept citizen disappear all the same, the slot forgets them.
- A workplace that is destroyed or abandoned forgets all its choices. Its people look for work by themselves again. Moving, upgrading or changing the trade of a building keeps them.
- Closing a slot sends its workers away and frees the kept ones. Somebody out on a call leaves when their crew member is back. A shop whose only slot is closed is closed, with the usual sign on its door.
- *Default:* **First** also takes workers from ordinary jobs when nobody is free, never somebody kept, in another First slot, in a vital plant or out on a call.
- The player's choices come before the rule that a plant gets a worker at any cost. A vital plant may take somebody from a First slot, but never a kept citizen, and never fills a closed slot.
- **Warning:** the window asks first when a choice would leave the city without power or water: closing the last open slot of that kind of plant, or keeping somebody elsewhere so that nobody is left who could get to a plant. One person who could go to either plant is not enough for both. It doesn't ask when the city lacks that service already.
- Someone out on a call moves when their crew member is back.

## Structure

- `JobPost.Choices` (partial): `Rule`, `Team` (kept people), `Keep`, `Release`, `SetRule`. `Citizen_Civilian.KeptAt` points back. `IsOpen` becomes "empty and not closed"; `Staff.AnyoneHired` asks for a worker instead.
- `KeptWorkers.Arrange(posts)`, called by `LabourMarket.Advance` before `VitalPosts.Fill`: for each kept person without a job at their post: leave another job if that place can release them; if up, rested and connected, injured or not (for a vital plant also able to get there now), become worker of an empty post, or relief of one whose worker isn't kept or has finished the day. An automatic relief gives way to them.
- `FirstPosts.Fill(posts)` after `VitalPosts.Fill`. `TryHire` prefers First posts over score. Seekers leave out everybody who is kept. `BeginExtraShift` never moves a kept worker.
- On a call it is a crew member with the resident's face who is in the street. `JobActions.ResidentBehind` finds the resident, so tapping a police officer offers their job too.
- A plant whose slots are closed doesn't count as one that only lacks workers, so no new residents move into a city darkened that way.
- Switching staff off in the debug menu forgets all choices.
- `SupplyRisk`: pure question, which service a choice would end.
- Saving: a building saves the rules of its slots ("slots"), a resident the building and number of their slot ("kept", "keptPost"). Saves without them load as Auto with nobody kept. Kept people are restored before jobs.
- `UI/Jobs`: `JobWindow` (canvas, open/close, back), `SlotPage`, `CitizenPage`, `WorkplacePage`, `JobRows` (widgets). `CityInterior.IsOpen` includes it. `HouseInterior` doesn't move, zoom or react to cancel while it is open.
- The list rebuilds only when people or rules change, and texts update in place, so a tap is never lost to a rebuild. Portraits are drawn when their row scrolls into view.
- Shared small edits: `CitizenActionProvider` (one action), `ActionIcons` (one icon), `RoomInspector`/`HousePopup` (one more button row), `BuildingNeeds` ("Work slot closed").

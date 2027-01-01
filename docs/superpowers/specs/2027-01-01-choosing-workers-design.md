# Choosing who works where

Ulrik, 2027-01-01: "I think buildings with workers also need an option to force workers into a slot, or lock them onto it. So if i click a room.that has work slots i can show all workers both on and off shift, decide if i want to lock them out to another job, lock the spot so it can't be filled or if there is a worker already will be prioritized to be filled. If i click a citizen i should be able to shift where they work as well"

Extends the [job system](2026-12-31-jobs-design.md). Everything marked *Default* is not confirmed by Ulrik.

## What the player can do

Ulrik, 2027-01-01, about the first version with one large window: "I would want a much smaller menu appearing next to the room. Utilize the room system and dialogs we already have. Instead of showing a full elemnt like this, i would have the slots on the building clickable and visible, both for current shift and the alternate shift"

Ulrik, after seeing the slots drawn on the wall of the room: "Each slot should be a greyed 'hole' where there is a worker slot, where a citizen portrait can go directly into if it is occupied. Their names should still be visible though if possible", and then: "I would want the slots even tighter, but in the pop up menu. And then have options for each, with a resulting cross if the job is closed for instance, an arrow if its prioritized up or down. The watch is a nice detail to show which shift is in play and which is not. You have to click a citizen to assign to a building, to switch them around. Its not done through this menu, and i wont want to have it possible to select a worker here to switch them around"

- **Inside view:** the pop-up of the room where people work (a station's dispatch, otherwise the first room) shows every slot below the room's upgrade. A slot is a column of two grey holes: on top whoever works now, below, with a clock, whoever has the next shift. A portrait fills the hole, with the first name under it. Faint means on the way or out on a call, a padlock means the player has assigned them here.
- Tapping a slot chooses it. Nobody can be picked or moved here. The three options beside the slots belong to the chosen one: **First** (green arrow up), **Last** (blue arrow down) and **Closed** (red cross in both holes). Pressing the one that is on turns it off, which leaves the slot automatic.
- **Tapping a citizen**, in the city or inside a building, offers "Job": the same small menu beside them, with the workplaces they can get to, four at a time, and "Any job" for somebody who is kept.

## Rules

- A kept citizen belongs to one slot and never takes, or is given, other work. *Default:* a slot keeps at most two people, so they can take turns.
- A kept citizen replaces a worker who is only there automatically as soon as they arrive. After a full day they rest like everybody else. Others fill in meanwhile, so the slot stays staffed, and the kept citizen comes back after the rest. Two kept citizens take turns by the day.
- With nobody to relieve them, a kept worker, or one in a First slot, stays and becomes unhappier, as before, but never leaves for a better paid job.
- Somebody kept who has fainted leaves the post at once, unlike other workers, but stays kept. The same goes for whoever is in hospital, in space or has no way to get there. Others fill in until they can come. The menu says why they are away.
- People never die or leave the planet. Should a kept citizen disappear all the same, the slot forgets them.
- A workplace that is destroyed or abandoned forgets all its choices. Its people look for work by themselves again. Moving, upgrading or changing the trade of a building keeps them.
- Closing a slot sends its workers away and frees the kept ones. Somebody out on a call leaves when their crew member is back. A shop whose only slot is closed is closed, with the usual sign on its door.
- *Default:* when nobody is free, a slot takes a worker from one of a lower priority: First from automatic and Last ones, automatic from Last ones. Never somebody kept, in a vital plant or out on a call. Nobody leaves for a better paid job in a slot of a lower priority.
- The player's choices come before the rule that a plant gets a worker at any cost. A vital plant may take somebody from a First slot, but never a kept citizen, and never fills a closed slot.
- **Warning:** the menu asks first when a choice would leave the city without power or water: closing the last open slot of that kind of plant, or keeping somebody elsewhere so that nobody is left who could get to a plant. One person who could go to either plant is not enough for both. It doesn't ask when the city lacks that service already.
- Someone out on a call moves when their crew member is back.

## Structure

- `JobPost.Choices` (partial): `Rule`, `Team` (kept people), `Keep`, `Release`, `SetRule`. `Citizen_Civilian.KeptAt` points back. `IsOpen` becomes "empty and not closed"; `Staff.AnyoneHired` asks for a worker instead.
- `KeptWorkers.Arrange(posts)`, called by `LabourMarket.Advance` before `VitalPosts.Fill`: for each kept person without a job at their post: leave another job if that place can release them; if up, rested and connected, injured or not (for a vital plant also able to get there now), become worker of an empty post, or relief of one whose worker isn't kept or has finished the day. An automatic relief gives way to them.
- `PriorityPosts.Fill(posts)` after `VitalPosts.Fill`. `TryHire` prefers a higher `JobPost.Priority` over score. Seekers leave out everybody who is kept. `BeginExtraShift` never moves a kept worker.
- On a call it is a crew member with the resident's face who is in the street. `JobActions.ResidentBehind` finds the resident, so tapping a police officer offers their job too.
- A plant whose slots are closed doesn't count as one that only lacks workers, so no new residents move into a city darkened that way.
- Switching staff off in the debug menu forgets all choices.
- `SupplyRisk`: pure question, which service a choice would end.
- Saving: a building saves the rules of its slots ("slots"), a resident the building and number of their slot ("kept", "keptPost"). Saves without them load as Auto with nobody kept. Kept people are restored before jobs.
- `UI/Jobs`: `SlotPanel` (the slots and options inside `RoomInspector`'s pop-up), `SlotView` (one hole), `SlotPlace` (who belongs in it). `JobMenu` shows `WorkplaceCard` and `WarningCard` in a `HousePopup` beside a person, inside a building or, through `CityJobMenu`, in the city.
- A hole is drawn again only when its person, lock, presence or rule changes.
- Shared small edits: `CitizenActionProvider` (one action), `ActionIcons` (one icon), `RoomInspector`/`HousePopup` (one more button row), `BuildingNeeds` ("Work slot closed").

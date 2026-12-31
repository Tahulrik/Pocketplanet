# City mood from residents' happiness

Status: step 1 agreed with Ulrik on 2026-12-31, except where marked *default*. This is parked step 4 of [interior damage](2026-12-31-interior-damage-design.md).

## Intent

The city's mood is how its residents feel. The budget is the largest thing they feel, so overspending makes a city sink gradually and careful weeks lift it again.

[Happy city](../previews/city-mood-bright.png) · [Gloomy city](../previews/city-mood-doom.png) · [Flowers](../previews/city-mood-flowers.png) · [Rainbow clouds](../previews/city-mood-rainbow.png)

## Decisions

- **The budget acts through the residents.** It no longer sets the planet's mood itself. The planet's mood is the average happiness of the residents.
- **Every budget day moves happiness by a flat 5.** A day that ends over the weekly budget takes 5 from every resident. A day within it gives 5. "Within" means the week's remaining money is not below zero, the same line the bank events use. Days without transactions count too.
- The changes add up from day to day in one city-wide modifier. It is capped, but high: *default* 50 either way, enough to reach 0 or 100 from the starting happiness of 50 by itself.
- Bad events come on top: hunger, damaged homes, abandoned neighbours and shelter stress still take happiness of their own.
- *Default:* only civilians count, not criminals or emergency crews. The budget modifier alone decides the mood until somebody lives there. If the last civilians are lost, the last average stays, so losing the last of them never brightens the planet.
- Happiness 50 is a neutral planet, 0 full doom, 100 full bright.
- Shelter stress and satellites count once, through happiness. The separate `CityAdjustment` on the planet's mood is gone.

This replaces the budget setting the mood directly, where the mood jumped to the top every Monday and spending exactly the budget faded it to neutral by Sunday.

## Structure

- `BankReplay.Morale` replaces `BankReplay.Mood`: the running modifier, updated for each replayed day and reset when the replay starts over. It follows from the bank history, so it needs no saving.
- `Citizens/CityMood.cs` (new, component added by `GameHandler`): holds the budget modifier, averages the civilians twice a second and writes the result to the planet's existing `ManualMoodSource`.
- `BudgetEffects.Apply` hands `Morale` to `CityMood`. `PersonMood.Happiness` adds it before clamping to 0–100.
- The district status strip shows the city's average happiness. It used to show only the change from shelters and satellites.

## Known limits

- Normal play advances one budget day per real day. The day simulator shows a longer decline at once.
- When the bundled bank data runs out it starts again at day 1, and the modifier with it.
- Other happiness is not saved, so each session starts from 50 plus the modifier.
- [Building wealth](2026-12-31-building-wealth-design.md) reads the same happiness, so the budget now also decides whether residents are happy enough for a building to grow.
- Hunger takes 15 and the starting city sells no food. After about a minute its planet turns slightly gloomy, even within budget, until a food shop opens or the modifier reaches 15.
- At a modifier of -50 a resident may already be at 0, so further bad events no longer show in happiness.
- Upgraded kitchens and studies raise a resident's own happiness for the rest of the session, which can outweigh a bad budget in a long session.
- The mood is a plain average. If the unhappiest residents are lost while happier ones remain, the city's mood rises.

## Find out by playing

- Whether 5 a day and a cap of 50 feel right. In the bundled data 161 of 411 days are over budget.

## Step 2: how the mood looks

Status: agreed with Ulrik on 2026-12-31, except where marked *default*.

- **The sky has one state for the whole world:** gloomy, normal or happy. Every new cloud gets the look of the state it forms in and keeps it. The sky therefore turns over within about a minute, as old clouds fade.
- Happy clouds are warm white. Rainbows are occasional (Ulrik): 1 in 20 new happy clouds carries one, about one every minute or two. Gloomy clouds are dark, come faster and in larger numbers, and rain more often.
- *Default:* the state starts at a mood of 0.3 either way, which is an average happiness of 65 or 35, and ends at 0.2, so one hungry resident can't flip the sky. Up to 26 clouds of its own when gloomy, 16 otherwise. The game opens with the sky of the city's current state.
- *Default:* flowers start around the buildings at a mood of 0.1 and spread over the grass and forest floor as it rises, until they circle the planet at full bright. They retreat when it falls. They are decoration: they never block building and give way to anything built.
- *Default:* below neutral, the blue air dims and the trees wither, gradually with the mood.

Structure: `Weather/SkyState.cs` (the state and its threshold), `Weather/CloudLook.cs` (what each state looks like), `Weather/Rainbow.cs` (drawn behind its cloud, grows and fades with it), `Flora/FlowerMeadow.cs` (one mesh, rebuilt only when mood or buildings change), `TreeGrove` (withering), `Citizens/SkyGloom.cs` (the scene's air sprite).

- Colours get richer with the mood and duller with gloom (Ulrik). The grading existed but never showed: the city camera had post-processing off and the renderer had no post-processing data. `GlobalColorMoodEffect` now switches it on.
- Happy people show it (Ulrik). *Default:* from happiness 65 they hop now and then, more often the happier they are (`CitizenCheer`).

Find out by playing: whether the start points and the number of rainbows feel right. The rain at full gloom and the full-screen colour pass have not been measured on a phone.

## Parked steps

3. **Scorched earth:** disasters slowly scorch the ground. Full doom already turns the land to ash and the sea to lava everywhere, so scorching by disasters needs a look of its own or has to replace that. It needs its own record of where, and a rule for how it heals.

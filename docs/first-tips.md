# First-time tips

The first time something happens, the game pauses, the camera moves in on it, and a short text says what the player can do about it. Who already has the answer gets an explanation with a compliment instead. Every tip comes once per city. The moments and the reasons are in the [design](superpowers/specs/2027-01-02-first-tips-design.md), the code is in `Pocketplanet/Assets/Scripts/Tips` and `UI/Tips`.

## Changing something

- **Words**: `TipTexts`. No two tips may share three words in a row, compliments included. `FirstTipTests.NoTwoTips_ShareAPhrase` checks it.
- **What counts as already handled**: `TipAnswers`. A building under construction counts.
- **When a tip comes**: `TipWatch`, with the delays and the 2 minutes without power or water at the top.
- **A new tip**: a value in `TipKind` (its name is saved, so never rename one), both texts, an answer and a moment in `TipWatch`.

## In the editor

Tips only come when Play is started by hand with the editor in focus. Play Mode started from the command line and tests have none, until they set `enabled` on the `FirstTips` component of the `GameHandler`.

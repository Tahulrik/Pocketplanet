# Verifying and tests

The same system as Pocket Evolution's. Read before compiling, running or writing tests.

## Tests during development

- **Unit and integration tests are not run during development.** There is no build server, so the EditMode and PlayMode tests run only occasionally, in the background, through `tools/test-status`. Sessions and subagents still write the tests a rule needs, but don't run them. This overrides skills that say to run tests while working or before calling work done (`test-driven-development`, `verification-before-completion`, `executing-plans`).
- **Before committing to `Development`, check only that everything compiles:** `tools/run-tests edit NoTestMatchesThis` compiles every assembly and runs no test. It starts with `node tools/check-unity-messages.js`, which finds Unity messages with parameters Unity refuses (`Update(card)`); the compiler accepts those. While working, `unity command recompile` in the open editor is the quick check.
- **A test is run by hand only** to fix a failure the background run found, or when Ulrik asks: `tools/run-tests edit|play|draw <filter>`, with the exact test class in the filter. Never through the open editor (`unity command run_tests`, the Test Runner window), and never ask Ulrik to run tests.
- **Trying the game is development, not testing.** Play Mode, `AgentScripts/` checks and screenshots: as often as the work needs.
- **The full suite is never waited for.** After pushing to `Development`, run `tools/test-status --start` once and go on. It starts a detached run of the latest pushed commit only when one is due (new commits, and 8 times the last run's duration since it started) and prints one line. Results land in `Pocketplanet/Logs/test-status.txt` (counts) and `test-failures.md` (what failed). A failure is reported to Ulrik and fixed in its own piece of work.
- **Before merging to `master`**, the last run must be of that commit and all green (skill `full-tests`).

## What the runs cover

- `tools/run-tests` tests a private copy of the main folder as it stands, with every session's unfinished work in it. A compile error in a file you did not touch belongs to another session: report it, don't fix it.
- `tools/test-status` tests only what is pushed to `Development`. A file missing from a commit shows up there and nowhere else.
- Both work with the editor open. Each takes a place in the shared Unity queue by itself, so run them in the background.
- Never read logs or results XML whole: grep for `error CS`, `result="Failed"` or `Exception`. `graphics device lost, no result` says nothing about the tests: run them again.

## The shared Unity queue

Pocket Planet and Pocket Evolution share one queue on this PC, as Ulrik works on both at the same time. Its rules are in `W:/Projects/PocketEvolution/.superpowers/unity-slots/README.md`: four slots, first come first served, nothing new starts while Ulrik plays Pocket Evolution or when memory is short.

- **Every batch-mode Unity takes a turn**, your own scripts and test copies too: `tools/unity-turn <command>` waits, runs the command and gives the slot back. `tools/run-tests` and `tools/test-status` already do; the open editor needs none.
- Never remove a ticket or slot of another session, and never stop a Unity you did not start. `tools/test-status` clears what a killed Pocket Planet run left behind.

## Writing tests

- **A test that draws** (a camera that renders, a picture read back) gets `[Category("NeedsGraphics")]`. Ordinary runs have no graphics and leave it out; `tools/run-tests draw` runs it, also as the last part of the full suite.
- **A test that measures time** gets `[Category("Speed")]`. A busy PC slows it down, so no ordinary or background run includes it. Run `tools/run-tests speed` after changing the code it measures, ideally while nothing else runs.
- **Tests are deterministic.** Assert rules (given this state, this happens), with fixed seeds where there is randomness. Never write a pass/fail test for an emergent outcome such as balance: measure it and report the numbers.

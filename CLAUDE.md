# Pocket Planet

Unity project in `Pocketplanet/`. Unity **6000.6.5f1**, legacy Input Manager, Lean Touch for gestures.

## Adversarial review

The lead must start a fresh read-only subagent for [adversarial review](.claude/skills/adversarial-review/SKILL.md) at each high-risk stage, even when doing the work locally.

- Before implementation, review plans that cross game systems, change shared contracts or architecture, or introduce interactions between simulation and balance rules.
- Before merge or handoff, reassess the actual diff for cross-system regressions, state corruption, significant performance costs and complex fixes with hard-to-reproduce failures.

Judge each stage independently by consequences, regardless of file count. Skip brainstorming, routine refactors, mechanical edits and minor visual tweaks unless requested. Allow at most three passes per change across both stages. Reviewers never delegate.

## Tests

Write the tests a rule needs, but don't run them during development. Before committing, only check that everything compiles: `tools/run-tests edit NoTestMatchesThis`. After pushing to `Development`, run `tools/test-status --start` once and go on; it runs the full suite in the background when one is due. Start any other batch-mode Unity through `tools/unity-turn <command>`: Pocket Evolution and Pocket Planet share one queue. Read [verifying and tests](docs/claude/verifying-and-tests.md) before compiling, running or writing tests. This overrides skills that say to run tests while working.

## Test levels

A new game has only a bank. To try something in a city, start a [test level](docs/test-levels.md) instead of building one: `unity command menu --path "Pocket Planet/Test Levels/Every Building"`.

## Builds and versions

`tools/build` makes the Android build; `tools/release` numbers a version, merges it into `master` and tags it there. Use the [build skill](.claude/skills/build/SKILL.md). Never merge into `master` or change `bundleVersion` by hand.

**Changelog**: whatever merges into `master` gets a section in `CHANGELOG.md`, written from what changed in the code since the last `v…` tag, as the [build skill](.claude/skills/build/SKILL.md) describes. Only then: work pushed to `Development` never touches that file.

## Driving the open editor from the command line

The editor runs the Unity Pipeline package (`com.unity.pipeline`), so the open editor can be controlled with the `unity` CLI (`C:\Users\Ulrik\AppData\Local\Unity\bin`, add it to `PATH` in bash). Do not use the Unity window itself. Batch mode can't open the project while the editor has it open.

- `unity pipeline list` shows whether the editor's server is reachable. After installing or updating the package, Unity only imports it once its window has been focused.
- `unity command set_autotick --enable true` keeps the editor ticking while unfocused.
- `unity command recompile` then poll `unity command recompile_status` until `completed`.
- `unity command editor_play` / `editor_stop` / `editor_status`.
- `unity command run_script --file AgentScripts/<File>.cs --entry <Class.Method>` runs C# from `Pocketplanet/AgentScripts/` (outside `Assets`, so no reimport). Only touch scene objects there while `Application.isPlaying`; changes made in edit mode stick to the open scene.
- `unity command capture_game_view --save_path Temp/<name>.png` (the path must be inside the project).
- In `run_script`, `Screen` is not the Game view size; use `PlayModeWindow.GetRenderingResolution`.

`AgentScripts/Gestures.cs` replays a pinch and two-finger swipes through Lean Touch in Play Mode (`--entry SwipeCheck.Run`) and reports the camera zoom, focus height and active layer.

## Input in the editor

Ctrl + drag simulates a pinch and Alt + drag a two-finger drag (layer swipe), in both the Game view and the Device Simulator. Alt also moves the pinch pivot to the cursor.

# Pocket Planet

The Unity project is in `Pocketplanet/`. See [CLAUDE.md](CLAUDE.md) for editor commands and gesture checks.

## Completing a task

Merge completed work into `Development` and push it before reporting the task done. Verify that `origin/Development` contains the commit and all required files. Keep unrelated work separate. Remove clean temporary worktrees created for the task once the merge is verified. If a merge or push is blocked, report the blocker and where the work is saved.

## Building art

Use the [building-art skill](.agents/skills/building-art/SKILL.md) when adding or changing buildings and their upgrades. Use mounted pictograms for reusable service categories only. Leave homes, bridges, banks, vaults and visiting buildings unsigned. Visitor and event pictures belong on menu buttons only. Show both wealth and happiness, including on windowless buildings and in underground rooms. Only show people who are actually there.

## Adversarial review

The lead must start a fresh read-only subagent for [adversarial review](.claude/skills/adversarial-review/SKILL.md) at each high-risk stage, even when doing the work locally.

- Before implementation, review plans that cross game systems, change shared contracts or architecture, or introduce interactions between simulation and balance rules.
- Before merge or handoff, reassess the actual diff for cross-system regressions, state corruption, significant performance costs and complex fixes with hard-to-reproduce failures.

Judge each stage independently by consequences, regardless of file count. Skip brainstorming, routine refactors, mechanical edits and minor visual tweaks unless requested. Allow at most three passes per change across both stages. Reviewers never delegate.

## Tests

Write the tests a rule needs, but don't run them during development. Before committing, only check that everything compiles: `tools/run-tests edit NoTestMatchesThis`. After pushing to `Development`, run `tools/test-status --start` once and go on; it runs the full suite in the background when one is due. Start any other batch-mode Unity through `tools/unity-turn <command>`: Pocket Evolution and Pocket Planet share one queue. Read [verifying and tests](docs/claude/verifying-and-tests.md) before compiling, running or writing tests. This overrides skills that say to run tests while working.

## Builds and versions

Builds and versions go through `tools/build` and `tools/release`, as the [build skill](.claude/skills/build/SKILL.md) describes. Never merge into `master` or change `bundleVersion` by hand.

**Changelog**: whatever merges into `master` gets a section in `CHANGELOG.md`, written from what changed in the code since the last `v…` tag, as the [build skill](.claude/skills/build/SKILL.md) describes. Only then: work pushed to `Development` never touches that file.

---
name: full-tests
description: Use when Ulrik asks to run the full test suite, all the tests, a test check of Development, or types /full-tests; also before merging Development into master. Starts or reads the background run of every EditMode and PlayMode test (tools/test-status) and reports only the summary and the failures.
---

# Full tests

The whole suite runs in the background on the latest pushed `Development` commit, through `tools/test-status`, and no session waits for it. Pieces of work run no tests, only a compile check (see `docs/claude/verifying-and-tests.md`).

## 1. Check the last run

```bash
tools/test-status; git rev-parse --short origin/Development
```

If the last run is of the latest commit, report it (step 3). If a run is going, say so and when it started. Otherwise go on.

## 2. Start a run

```bash
tools/test-status --force
```

It returns at once. Uncommitted and unpushed work is not tested. Tell Ulrik it is running; its results show in the next `tools/test-status`. Wait for it only when Ulrik asks to, or before merging to `master`: then use Monitor with an until-loop on `Pocketplanet/Logs/test-run.running` disappearing.

## 3. Report

Read `Pocketplanet/Logs/test-failures.md`. Never read `test-run.log` or the results XML whole; grep them for one test's name.

- One line per platform: passed or failed, the counts, how long it took.
- Each failure: the test, its message in plain words, the system it belongs to.
- `OUT OF TIME`: killed at its time limit while its log was still growing. No test hung: run the platform in groups with a filter.
- `HUNG`: the log had been silent for 10 minutes. Find the test by running halves of the suite with a filter.
- `graphics device lost, no result`: no test failed; run that platform again.
- `no results`: Unity failed before the tests ran. Grep `.superpowers/sdd/bg-tests/Pocketplanet/Logs/` for `error CS` and `Exception`.
- No new result and no run going: the run gave up waiting for its turn; `Pocketplanet/Logs/test-run.log` says why.

Do not fix failures in this session. Group them by system and offer each group as its own piece of work, with the failing test names and messages in the brief.

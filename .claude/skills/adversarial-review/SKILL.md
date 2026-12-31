---
name: adversarial-review
description: Independently challenge a high-risk Pocket Planet plan before implementation or a high-risk diff before merge. Use automatically at either risky stage or on request. Skip routine edits and early brainstorming by default.
---

# Adversarial review

Only the lead starts reviews. If assigned a pass, return findings directly without delegating.

## Select the pass

Apply the [project risk criteria](../../../AGENTS.md#adversarial-review) separately to the ready plan and the actual diff. Reassess when scope changes. For example, a placement change can affect occupancy across layers, and a camera gesture fix can change which world action a tap triggers.

Count every pass across both stages and all files toward **three per change**. If implementation is planned, reserve a pass until the diff has been assessed. When both stages need review, only one can get a follow-up. Stop after a clean pass, rejected findings or straightforward fixes the lead can verify. Use a follow-up only for a serious risk still in doubt after revision. Changing reviewers or revising the diff never resets the count.

## Brief a fresh reviewer

Use a fresh read-only subagent on the lead's model in the same worktree for each pass. In Codex set `fork_turns="none"` and inherit the model. In Claude start a new subagent on the same model. Supply only the worktree path, stage, original request with corrections, agreed constraints, relevant references from `docs/superpowers/specs/` or `docs/superpowers/plans/` when available, and the material below. Leave out conversation history, author rationale, earlier verdicts and suspected answers.

- **Design** — Give the plan, interfaces and intended behaviour. Ask for a sequence that breaks the design, conflicting contracts and simpler ways to meet the requirements.
- **Implementation** — Give the base revision and exact scope, including staged, unstaged and new files. Exclude unrelated work. Ask the reviewer to compare the diff to the request and written intent, trace failures through callers, state changes and tests, and check relevant Unity scene and prefab wiring.
- **Follow-up** — Give the revised material and narrow the same stage to the affected contract. Request an independent check of that behaviour.

Include these instructions in every brief.

> Try to disprove correctness. Work read-only and inspect only relevant material. No edits, tests, Unity runs, commits or delegation.
>
> At both stages check recurring and worst-case costs at realistic scale, including unnecessary work and allocations. Identify cheaper equivalent options and how to measure them. Distinguish estimates from measurements.
>
> Report only substantiated findings, most serious first. Cite the plan step or file and line, trigger, expected and actual outcome, impact and smallest verification step. Separate missing evidence from demonstrated defects. Skip style preferences and speculation. If nothing holds up, say so and identify material limits of the review.

If fresh delegation is unavailable, disclose the limitation. A self-check does not count as independent review.

## Resolve findings

The lead checks each finding against the request, design and code, then accepts or rejects it with a short reason. Resolve genuine design conflicts with Ulrik. Revise the plan or have the implementer fix confirmed defects. The lead makes the final decision and still performs normal review and verification.

At the cap, stop requesting reviews, verify fixes directly and report unresolved risks. The cap never excuses a known defect or overrides a merge requirement.

For the first five substantial changes reviewed, append one line per completed change to `.superpowers/adversarial-review.md` in the main checkout. Record the task or commit, stages and pass count, confirmed defects caught, rejected findings with reasons, and review time or reported token cost. Mark unavailable measurements as unknown. After five changes, summarise value and cost for Ulrik before proposing changes to the review criteria.

---
name: plan-feature
description: Plan one DASHBLADE feature or fix before any code is written. Checks scope, creates the feature branch first, settles the spec with the developer one question at a time, and writes a task plan for approval. Use when the developer runs /plan-feature with a backlog ID (for example F09) or a short fix name.
argument-hint: <backlog ID or fix name, e.g. F09>
disable-model-invocation: true
---

# /plan-feature $ARGUMENTS

## Responsibility

Turn one backlog item or fix into an approved spec and plan, on its own branch. Planning only: no game code, tests, scenes or assets.

## Inputs

- `$ARGUMENTS`: a backlog ID from `Docs/Backlog.md` (for example `F09`), or a short fix or chore name.
- Read first: `CLAUDE.md`, `Docs/HLD.md`, `Docs/Backlog.md`, the item's spec in `Docs/Specs/` if it exists, `Docs/Specs/SPEC-template.md`, `Docs/Plans/PLAN-template.md`, and the code the item touches.

## Procedure

1. **Read** the inputs and find the backlog row. No row matches: stop and ask whether this is a new item. Adding it to the backlog is the developer's decision.
2. **Check scope.** The item must be in the HLD or Backlog and in no "Out of scope" list. If anything conflicts, stop and quote the conflicting lines.
3. **Create the branch first**, so no planning file is ever written on `main`:
   1. `git status --porcelain` shows nothing except `Docs/DevLog.md`. Otherwise stop and list the files.
   2. `git switch main`, then `git pull --ff-only`.
   3. `git switch -c feature/<ID>-<kebab-name>`. Fixes use `fix/<kebab-name>`; workflow or docs work uses `chore/<kebab-name>`.
   4. The branch already exists: switch to it and continue from where its plan stands. Never recreate or reset it.
4. **Settle the spec.**
   - No spec yet: interview the developer one question at a time. Give 2–3 concrete options per question and say which you recommend. Ask at most 5 questions in total. Stop when every criterion can be checked in Play Mode with a number.
   - Spec exists: list the decisions it leaves to guesswork (at most 5) and ask them one at a time.
5. **Write the spec** to `Docs/Specs/<ID>-<kebab-name>.md` from the spec template (skip if it exists and nothing changed). Use only the developer's numbers. Write `[?]` where something is undecided.
6. **Split the work into tasks** of about one sitting each. Fill in the template's task block for each: criteria covered, tests first (names, what each asserts, why each is red before the code), files, Unity CLI steps for scene, prefab and asset changes, the check that proves the task, and what is not in the task.
7. **Write the plan** to `Docs/Plans/<ID>-<kebab-name>.md` from the plan template with `Status: Draft`. Fixes use `Docs/Plans/fix-<kebab-name>.md`; chores use `Docs/Plans/chore-<kebab-name>.md`. The hooks find the plan through this name.
8. **Update the Dev Log** entry for this session (/devlog).
9. ⏸ **Present** the branch, the spec and plan paths, the criteria, the task list and every `[?]`. Ask for approval. Do not start implementing.
10. **Approval.** Only the developer's explicit words in chat count (for example "approved"). Then set `Status: Approved` with the date and their words quoted. If they ask for changes, edit and present again.

## Outputs

- The branch, checked out.
- The spec and plan files, uncommitted; the plan stays `Status: Draft` until approved.
- A short message: branch, file paths, number of criteria, open `[?]` items, and the approval question.

## Don't

- Write or change game code, tests, scenes, prefabs, assets or settings.
- Make design decisions. Offer options; the developer picks.
- Ask more than 5 questions, or several at once.
- Invent numbers, or reuse numbers from elsewhere without saying where they came from.
- Write planning files on `main`, or create the branch on top of unrelated uncommitted changes.
- Commit, push or open a pull request.

## Human checkpoints

- ⏸ Every interview question and open decision.
- ⏸ Plan approval. /implement-feature refuses to start until the plan says `Status: Approved`.

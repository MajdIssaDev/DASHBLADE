---
name: devlog
description: Write or update the current session's entry in Docs/DevLog.md (exact prompts, real models, what the AI produced, what the developer accepted, changed or rejected, and the current status), leaving the developer's own verification and time fields for them. Use at the start of every substantive session (audit, planning, implementation, debugging, review), at each milestone, and before the session ends.
argument-hint: [optional milestone note]
---

# /devlog $ARGUMENTS

## Responsibility

Keep a truthful record of the current session in `Docs/DevLog.md`, updated often enough that nothing is lost if the session ends suddenly.

## Inputs

- This conversation: the developer's prompts, what was produced, what they decided.
- `Docs/DevLog.md`: its template and the last entries, for format and line endings.
- `$ARGUMENTS`: an optional note about the milestone just reached.

## Procedure

1. Read the template at the top of `Docs/DevLog.md` and the last two entries. Keep their format and line endings (the file uses CRLF).
2. Find this session's entry: a heading with today's date and this session's number. If there is none, add one at the end: `## <YYYY-MM-DD> · Session <N> · <short title>`, where N is the last session number plus one.
3. Fill in or update the template fields:
   - **Goal.**
   - **Model:** the exact model and Claude Code version in use, plus any subagents and their models. Unsure: `[?]`.
   - **Key prompts:** the developer's prompts quoted exactly, in order. Never paraphrase inside quotation marks.
   - **What the AI produced:** files, findings and measurements. Label every check the AI ran as the AI's ("AI check: ...").
   - **Accepted / Changed (and why) / Rejected (and why):** what the developer decided. Give a reason only where the developer stated one, and quote it.
   - **Status** (updated by the AI): the latest milestone, the branch, the verification result (PASSED, FAILED or NOT RUN, with the reason), and what was committed with the developer's approval.
4. Leave `How I verified it:` and `Time spent:` as `TODO (mine to write)` unless the developer has written them. Never fill them in, and never present the AI's checks as the developer's.
5. Change only `Docs/DevLog.md`. Summarize what changed in the entry in one or two lines.

## Outputs

- An updated entry for the current session in `Docs/DevLog.md`, uncommitted.

## Don't

- Invent prompts, reasons, results or verification. Write `[?]` instead of guessing.
- Fill in or reword the developer's own fields.
- Edit earlier entries, unless the developer asks for a correction.
- Commit the Dev Log on your own. It goes into a commit only with the developer's approval of that commit.

## Human checkpoints

- The developer writes "How I verified it" and "Time spent", and corrects anything that is wrong.

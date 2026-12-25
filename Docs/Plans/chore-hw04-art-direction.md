# Plan: HW04 Phase 0 · Art direction

- **Status:** Reviewed and human-verified (2026-12-25)
- **Approved:** 2026-12-25, "I approve proceeding with Phase 0 only."
- **Branch:** `chore/hw04-art-direction` (from `main` at `b4cdaa8`)
- **Spec:** none. Documentation work for Home Assignment 04; the style guide `Docs/ArtStyle.md` is its result.

## Scope check

- Source: Backlog F08 and the F08 line in `Docs/HLD.md`.
- New scope: the Credits screen, asked for in my Home Assignment 04 message; added to the HLD and Backlog.
- Out-of-scope lists: nothing touched. No gameplay, collision, balance or architecture change.
- The official assignment file was not attached, so the requirements come from my message and the asset kit: [?]

## Decisions

All on 2026-12-25; the exact answers are in `Docs/DevLog.md`, Session 8.

- Art direction, palette, style v1, tone calculations, and the exceptions for the white kill flash and black overlays: approved.
- The arena background is one generated image. The pillars are made by code.
- No music is generated before the tool's publication rights are checked.
- The old sprite sheets are removed after checking that nothing refers to them.
- The final Windows build is an optional check.
- `asset-kit/` stays untracked, through the local `.git/info/exclude`.
- The kit's `CLAUDE-assets.md` row for 3D models is left out, because the game is 2D.

## Phases after this one

| Phase | Branch | Content (numbers from the asset list) |
|---|---|---|
| 1 | `feature/F08a-actors` | Anchor first, then 2, 3, 6, 7, 14 |
| 2 | `feature/F08b-arena` | 4, 8-11, 15 |
| 3 | `feature/F08c-ui-credits` | 5, 12, 13, 16 and the Credits view |
| 4 | `feature/F08d-audio` | 17-19 |
| 5 | `chore/hw04-finalization` | Placeholder sweep, import check, documents, optional Windows build check |

## Tasks

### Task 1: Style guide, asset log and originals folder

- **Files:** `Docs/ArtStyle.md`, `Docs/AssetLog.md`, `ArtSource/README.md`
- **Check:** every section of both templates is present; the anchor prompt contains the style and tech blocks word for word.
- [x] Done

### Task 2: Rules and scope documents

- **Files:** `CLAUDE.md` (Assets section only), `Docs/Backlog.md`, `Docs/HLD.md`
- **Check:** the `CLAUDE.md` diff only adds lines.
- [x] Done

### Task 3: Remove the old sprite sheets

- **Files:** `Assets/_Game/Art/SpriteSheets/` (the four sheets and their import files), `Docs/SpriteSheets.md` (removal note)
- **Unity CLI steps:** delete the sheets with `unity command asset delete`
- **Check:** before the removal, no scene, prefab, asset, script or project setting refers to the sheets by ID or name; afterwards the tests pass and the console shows no new errors.
- [x] Done

### Task 4: Dev Log

- **Files:** `Docs/DevLog.md`, this plan
- [x] Done

## Intentional red tests

## Verification log

- 2026-12-25, AI check before the removal: no file under `Assets/`, `ProjectSettings/`, `Packages/` or `.claude/` refers to the sheets by ID, file name or sprite name (only documents do).
- 2026-12-25, AI check after the removal: Unity console shows 0 errors and 0 warnings; only the 9 sheet files are deleted under `Assets/`.
- 2026-12-25: `run-tests.ps1 -Manual` -> "Verification PASSED: compile clean, 528/528 Edit Mode tests passed (13.2 s)."
- 2026-12-25, AI check: `Docs/ArtStyle.md` has every template section; the anchor prompt is the subject, style block and sprite tech block word for word; the `CLAUDE.md` diff is 32 added lines and no removed ones (35 added after the review fixes, still none removed).
- Play Mode: NOT RUN. Nothing in a scene, prefab or script changed.

## Files outside the plan

None.

## Review

**2026-12-25 · one focused independent review** (fresh Opus subagent, read-only, given the plan, `CLAUDE.md`, the kit templates and the checklist, and no implementer report). The main session checked every finding against the files; all 12 are confirmed and none was dropped.

**Verification:** PASSED, 528/528 Edit Mode tests (run above, 19:58). Not repeated: no file under `Assets/`, `ProjectSettings/` or `Packages/` changed after that run.

**Coverage**

| Area | Result |
|---|---|
| Documentation | Every template section filled; all 14 tones match the mixing rule; anchor prompt word for word. Gaps: S1, N1-N4 |
| Asset inventory | 19 rows; claims about facing, colliders and sizes match the code. Gaps: S2, S3, S4, N5 |
| Generation budget | No findings: 4 + 4 x 2 = 12, plus 8 = 20 images; 2 + 2 = 4 tracks |
| `CLAUDE.md` asset rules | Faithful to the kit, 32 lines added, none removed, no conflict with existing rules. Gaps: N6, N7 |
| Sprite sheet removal | Clean: exactly 9 files deleted, no ID or file name left in the project, never used in Git history |

**Findings** (0 blockers, 4 should-fix, 8 nits)

| # | Severity | Where | Finding | Suggested fix |
|---|---|---|---|---|
| S1 | should-fix | `CLAUDE.md:54`, `Docs/ArtStyle.md:88-92` | No step turns a 1024 px original into the listed size; a straight copy would be 8 units wide. The full-frame block gives no aspect ratio | State that the agent makes a resized or converted copy, never touching the original, and logs it. Add "wide 16:9 landscape" to the full-frame block |
| S2 | should-fix | `Docs/ArtStyle.md:98` | No row for the kill shockwave ring ("Placeholder kill shockwave"), the 0.78-unit strips outside the side walls, or the enemy arrival fade-in | Add a short "kept or recoloured" list |
| S3 | should-fix | `Docs/ArtStyle.md:107-116` | Rows 8, 12, 15 and 17 have name patterns instead of exact names and sizes | State that each phase's plan lists them before production |
| S4 | should-fix | `Docs/ArtStyle.md:117-118, 157` | The jingles wait for the music, and the music waits for a rights check with no fallback written down | Make the jingles need only style v1, and write down the approved fallback: Suno's paid plan, or a CC0 or CC-BY track |
| N1 | nit | `Docs/ArtStyle.md:50` | Trim of 32 px reaches the canvas edge, but the tech block says nothing touches it | Use 28 px |
| N2 | nit | `Docs/Specs/F05-arena-and-three-waves.md:102`, `Docs/Specs/F01-movement-and-aim.md:80` | Old specs still name the deleted sheets | Keep as history; `Docs/SpriteSheets.md` explains the removal |
| N3 | nit | this plan, Dev Log | "No independent review" became outdated | Updated with this review |
| N4 | nit | `Docs/Backlog.md:29` | F10 is still a separate row although F08d covers it | Add "covered by F08d" |
| N5 | nit | `Docs/ArtStyle.md:105-109` | The nose (0.25), the pillar (2) and the lane are scaled objects, so new sprites would show at the wrong size | Note it for the F08a and F08b plans |
| N6 | nit | `CLAUDE.md:58` | No import settings for fonts and shaders | Say they keep Unity's defaults |
| N7 | nit | `CLAUDE.md:60` | Tiled sprites need Mesh Type Full Rect (reviewer's general knowledge, not tested) | Add it for tiled sprites and test it in F08b |
| N8 | nit | `ArtSource/README.md:6` | Git does not store the empty `candidates/` folder | No action; it appears with the first candidate |

**Not checked:** the official assignment wording (file not provided), the terms pages again, current ChatGPT and Gemini output sizes, and the Game view.

**Verdict:** Ready for human verification. There are no blockers.

**Fixes:** on 2026-12-25 I said "Apply all five fixes". Fixed in the documents: S1, S2, S3, S4, N1, N4, N5, N6, N7 (N3 was already updated). Left as they are: N2 and N8.

- The full-frame tech block now starts with "A wide 16:9 landscape image." No prompt had used it yet, so the style stays v1.
- AI check: the anchor prompt is unchanged (compared before and after), and no file under `Assets/`, `ProjectSettings/` or `Packages/` changed after the passing test run, so the tests were not repeated.
- No second review: there were no blockers.

## Human verification

2026-12-25, my words: "I manually reviewed the art style guide, asset inventory, generation budget, updated project documentation and pull request. I also tested the game in Unity to check for errors or unintended behaviour."

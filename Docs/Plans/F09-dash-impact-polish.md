# Plan: F09 Dash impact polish

- **Status:** Human-verified, completed (2026-12-13)
- **Approved:** 2026-12-13, "Approved" (Tasks 1–4). Revision 2: 2026-12-13, "Approved"
- **Branch:** `feature/F09-dash-impact-polish` (from `main` at `70a161f`)
- **Spec:** `Docs/Specs/F09-dash-impact-polish.md`

## Scope check

- Backlog: "F09 Dash impact polish | Should | A brief hit flash or small impact effect can reinforce successful slashes. Core hit feedback must already be understandable without these effects. | S".
- HLD: "extra polish stays optional" (Look and sound). Earlier specs hand this to F09: F02 Out of scope ("impact effect, sounds, screen shake, hit pause (F08, F09, F10)"), F07 Out of scope ("Hit flash and impact polish (F09)").
- Out of scope lists: none touched (no new enemies, weapons, waves or systems).
- Conflicts found: none. One knock-on effect, decided below: an enemy is now gone 0.5 s after the hit instead of 0.3 s (0.4 s in revision 1; revision 2 doubles the flash to 0.2 s). The F02 and F04 criteria ("fades out over 0.3 seconds") still hold, because the 0.3 s fade now starts after the flash.

## Decisions

All from my answers on 2026-12-13 during /plan-feature (I picked from the options offered):

- Effect: "Hit flash only (Recommended)". No impact burst, hit pause or shake.
- Timing: "0.1 s, then full fade". White for 0.1 s from the hit, then the existing 0.3 s fade; gone 0.4 s after the hit.
- Colour: "White (Recommended)". Pure white.
- Targets: "Enemies only (Recommended)". Targets with Counts As Kill on (Charger, Turret, F02 dummies) flash; shots don't.
- Technique: "Colour tint now (Recommended)". Set the sprite colour; F08 will need a flash material for coloured sprites (noted in the spec's Out of scope).
- Proposed by the AI, for my approval with this plan: Flash Time and Flash Colour go into the existing `DeathFadeConfig` asset (shared by every dash target), so no new config asset is created and no prefab changes.

No `[?]` items left.

Revision 2, 2026-12-13, after my first Play Mode check. My words: "the white flicker seems to be too quick. make its duration 2x. also add a mini-shockwave effect when it dies with the flicker." Then my answers to the AI's four shockwave questions:

- Flash Time: 2× the old 0.1 s, so 0.2 s; an enemy is gone 0.5 s after the hit.
- Look: "Thin ring outline (Recommended)".
- Size and time: "1 → 3 units in 0.25 s (Recommended)": the outline starts 1 unit across (the enemy's edge), grows to 3 units across and fades to transparent over 0.25 s.
- Colour: "White (Recommended)".
- Start: "At the hit, with the flash (Recommended)".
- Taken from my words "when it dies with the flicker", not asked separately: enemies only (no ring for shots), like the flash.
- Proposed by the AI, for my approval with this revision: the ring reuses the Turret warning ring's look (LineRenderer outline, line width 0.1, sorting order −1 so it draws under enemies and the player, the same material); it is a small `KillShockwave` prefab that `DashTarget` spawns at the kill position, independent of the enemy's lifetime; its numbers and the prefab reference go into `DeathFadeConfig` next to the flash values.

## Tasks

### Task 1: Flash timing rules (plain C#)

- **Criteria covered:** 1, 2, 4, 5, 8 (the timing and colour logic behind them)
- **Tests first:** `Assets/_Game/Tests/EditMode/KillFlashTimelineTests.cs`, class `Dashblade.Tests.EditMode.KillFlashTimelineTests`, with flash 0.1 s and fade 0.3 s unless named:
  - `IsFlashing_FromHitUntilFlashTime`: true at 0 and 0.099 s, false at 0.1 s.
  - `FadeAlpha_IsOneDuringFlash`: 1 at 0.05 s.
  - `FadeAlpha_FallsOverFadeTimeAfterFlash`: 1 at 0.1 s, 0.5 at 0.25 s, 0 at 0.4 s.
  - `IsFinished_AtFlashPlusFade`: false at 0.39 s, true at 0.4 s.
  - `TwentyFourFramesOfOneSixtieth_FinishFlashAndFade`: summed 1/60 s steps: not finished after 23, finished after 24.
  - `ForTarget_NonKill_HasNoFlash`: `KillFlashTimeline.ForTarget(countsAsKill: false, 0.1f, 0.3f)` never flashes, alpha 0.5 at 0.15 s, finished at 0.3 s (shots, as before F09).
  - `ForTarget_Kill_UsesFlashTime`: `ForTarget(true, 0.1f, 0.3f)` flashes at 0.05 s.
  - `ZeroFlashTime_SameAsPlainFade`: never flashes; alpha 0.5 at 0.15 s; finished at 0.3 s.
  - `SpriteColour_IsFlashColourDuringFlash`: alive (0.8, 0.15, 0.15, 1), flash white → white at 0.05 s.
  - `SpriteColour_IsAliveColourFadingAfterFlash`: same colours → (0.8, 0.15, 0.15, 0.5) at 0.25 s.
  - Why red: the stub's members return default values (false, 0, `default(Color)`), so every assertion fails.
  - Compiling stub (`Assets/_Game/Scripts/Combat/KillFlashTimeline.cs`, namespace `Dashblade.Combat`): `public sealed class KillFlashTimeline` with `public KillFlashTimeline(float flashTime, float fadeTime)`, `public static KillFlashTimeline ForTarget(bool countsAsKill, float flashTime, float fadeTime)`, `public float FlashTime { get; }`, `public float FadeTime { get; }`, `public bool IsFlashing(float elapsed)`, `public float FadeAlpha(float elapsed)`, `public bool IsFinished(float elapsed)`, `public Color SpriteColour(float elapsed, Color alive, Color flash)`.
- **Files:** `Assets/_Game/Scripts/Combat/KillFlashTimeline.cs` (new), `Assets/_Game/Tests/EditMode/KillFlashTimelineTests.cs` (new)
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual`: red run with the 10 new tests failing, then "Verification PASSED" with all tests (444 + 10).
- **Not in this task:** config fields, `DashTarget`.
- [x] Done

### Task 2: Flash numbers in the config asset

- **Criteria covered:** 8
- **Tests first:** `Assets/_Game/Tests/EditMode/DeathFadeConfigAssetTests.cs`, class `Dashblade.Tests.EditMode.DeathFadeConfigAssetTests` (same pattern as `DashConfigAssetTests`):
  - `DeathFadeConfig_HasTheSpecValues`: the asset at `Assets/_Game/Config/DeathFadeConfig.asset` has FadeTime 0.3, FlashTime 0.1, FlashColour (1, 1, 1, 1).
  - `FlashValues_AreSavedInTheAsset_NotOnlyTheScriptDefault`: serialized properties `flashTime` and `flashColour` exist with display names "Flash Time" and "Flash Colour", and the asset file contains `flashTime: 0.1` and `flashColour: {r: 1, g: 1, b: 1, a: 1}`.
  - Why red: the stub properties return 0 and `default(Color)`, and the asset does not contain the fields yet.
  - Compiling stub: in `DeathFadeConfig`, `public float FlashTime => 0f;` and `public Color FlashColour => default;`.
- **Files:** `Assets/_Game/Scripts/Combat/DeathFadeConfig.cs`, `Assets/_Game/Tests/EditMode/DeathFadeConfigAssetTests.cs` (new)
- **Unity CLI steps:** after the serialized fields exist (`flashTime` = 0.1 with `[Min(0f)]`, `flashColour` = white, with tooltips):
  - `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field flashTime --value 0.1`
  - `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field flashColour --value '{"r":1,"g":1,"b":1,"a":1}'`
  - Check the saved values with the asset test (no text edits of the asset).
- **Check:** `run-tests.ps1 -Manual`: red run with the 2 new tests failing, then "Verification PASSED".
- **Not in this task:** using the values in `DashTarget`.
- [x] Done

### Task 3: Flash on the dash target

- **Criteria covered:** 1–7 (scene behaviour)
- **Tests first:** none new. `DashTarget` stays a thin wrapper: Task 1's tests cover the timing, colour and the kill/non-kill choice. The existing F02/F04/F05 tests must stay green.
- **Files:** `Assets/_Game/Scripts/Combat/DashTarget.cs`: on `Kill()`, build `KillFlashTimeline.ForTarget(countsAsKill, FlashTime, FadeTime)`; keep `DeathFadeTimer` for start-once and elapsed time; set `sprite.color` from `SpriteColour(...)` each frame; destroy the GameObject when `IsFinished`. Collision off, `Killed` raised and `IsDead` at the hit, as now. Update the class summary.
- **Unity CLI steps:** none (no prefab or scene changes: Counts As Kill is already on for enemies and off for the Projectile).
- **Check:** `run-tests.ps1 -Manual` "Verification PASSED"; compile hook silent. Play Mode criteria 1–8 are for the developer. If the Editor allows it, an AI check of criterion 1 in `Test_DashAndHearts`, labelled as mine.
- **Not in this task:** flash material for F08 sprites, any other effect.
- [x] Done

### Task 4: Review fix N7 (flash end pinned to whole frames)

- **Criteria covered:** 1, 8 (the 0.1 s flash at real frame times)
- **Tests first:** in `KillFlashTimelineTests`: `FiveFramesOfOneFiftieth_FlashEndsAfterFive` (summed 1/50 steps: still flashing after 4, not after 5; the float sum after 5 is 0.09999999, so this fails if `IsFlashing` loses its rounding allowance) and `SixFramesOfOneSixtieth_FlashForSixFrames` (flashing after 5 steps of 1/60, not after 6; the float sum is exactly 0.1f, so it documents the 60 fps case but cannot guard the allowance on its own). The allowance already exists, so the red run is against `IsFlashing` without the `- Allowance` term, restored straight after.
- **Files:** `Assets/_Game/Tests/EditMode/KillFlashTimelineTests.cs` (no code change kept)
- **Unity CLI steps:** none
- **Check:** red run with the allowance removed (the 1/50 test fails), green run with it restored.
- **Not in this task:** N1–N5 (left as they are, my decision).
- [x] Done

### Task 5: Flash Time 0.2 s (revision 2)

- **Criteria covered:** 1, 2, 3, 5, 8
- **Tests first:** in `DeathFadeConfigAssetTests`, change the expected Flash Time from 0.1 to 0.2 in `DeathFadeConfig_HasTheSpecValues` and the expected asset text from `flashTime: 0.1` to `flashTime: 0.2` in `FlashValues_AreSavedInTheAsset_NotOnlyTheScriptDefault`. **This changes a test's expected value because I changed the spec number; it is not done to make a failing test pass:** both tests go red first (the asset still holds 0.1), then green once the asset is set. `KillFlashTimelineTests` stay as they are: they test the timeline with their own 0.1 s parameter, which is still valid logic.
- **Files:** `Assets/_Game/Tests/EditMode/DeathFadeConfigAssetTests.cs`; `Assets/_Game/Scripts/Combat/DeathFadeConfig.cs` (script default 0.1 → 0.2)
- **Unity CLI steps:** `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field flashTime --value 0.2`, then `unity command editor invoke_menu --path "File/Save Project"` (as in Task 2); check that only that line of the asset changed.
- **Check:** red run (the 2 asset tests fail), green run (all pass).
- **Not in this task:** the shockwave.
- [x] Done

### Task 6: Shockwave timing rules (plain C#)

- **Criteria covered:** 4, 5, 9, 10, 12 (the timing, size, colour and kill/non-kill logic behind them)
- **Tests first:** `Assets/_Game/Tests/EditMode/ShockwaveTimelineTests.cs`, class `Dashblade.Tests.EditMode.ShockwaveTimelineTests`, with time 0.25 s, start width 1, end width 3 unless named:
  - `Width_StartsAtStartWidth`: 1 at 0 s.
  - `Width_GrowsLinearly`: 2 at 0.125 s.
  - `Width_StopsAtEndWidth`: 3 at 0.25 s and at 0.5 s.
  - `Alpha_FadesFromOneToZero`: 1 at 0 s, 0.5 at 0.125 s, 0 at 0.25 s.
  - `IsFinished_AtShockwaveTime`: false at 0.24 s, true at 0.25 s.
  - `FifteenFramesOfOneSixtieth_FinishTheRing`: summed 1/60 s steps: not finished after 14, finished after 15.
  - `Colour_KeepsRgb_ScalesAlpha`: white at 0.125 s → (1, 1, 1, 0.5).
  - `ForTarget_Kill_HasRing`: `ShockwaveTimeline.ForTarget(true, 0.25f, 1f, 3f).HasRing` is true.
  - `ForTarget_NonKill_HasNoRing`: `ForTarget(false, ...)`: `HasRing` false (shots).
  - `ZeroTime_HasNoRing`: `new ShockwaveTimeline(0f, 1f, 3f)`: `HasRing` false, `IsFinished(0)` true.
  - Why red: the stub's members return default values (0, false, `default(Color)`), so every assertion fails.
  - Compiling stub (`Assets/_Game/Scripts/Combat/ShockwaveTimeline.cs`, namespace `Dashblade.Combat`): `public sealed class ShockwaveTimeline` with `public ShockwaveTimeline(float time, float startWidth, float endWidth)`, `public static ShockwaveTimeline ForTarget(bool countsAsKill, float time, float startWidth, float endWidth)`, `public float Time { get; }`, `public bool HasRing { get; }`, `public float Width(float elapsed)`, `public float Alpha(float elapsed)`, `public bool IsFinished(float elapsed)`, `public Color Colour(float elapsed, Color colour)`.
- **Files:** `Assets/_Game/Scripts/Combat/ShockwaveTimeline.cs` (new), `Assets/_Game/Tests/EditMode/ShockwaveTimelineTests.cs` (new)
- **Unity CLI steps:** none
- **Check:** red run with the 10 new tests failing, then "Verification PASSED".
- **Not in this task:** config, prefab, spawning.
- [x] Done

### Task 7: Shockwave numbers in the config asset

- **Criteria covered:** 12
- **Tests first:** in `DeathFadeConfigAssetTests`:
  - `Shockwave_HasTheSpecValues`: ShockwaveTime 0.25, ShockwaveStartWidth 1, ShockwaveEndWidth 3, ShockwaveColour (1, 1, 1, 1).
  - `ShockwaveValues_AreSavedInTheAsset_NotOnlyTheScriptDefault`: serialized properties `shockwaveTime`, `shockwaveStartWidth`, `shockwaveEndWidth`, `shockwaveColour` exist with display names "Shockwave Time", "Shockwave Start Width", "Shockwave End Width", "Shockwave Colour", and the asset text contains `shockwaveTime: 0.25`, `shockwaveStartWidth: 1`, `shockwaveEndWidth: 3`, `shockwaveColour: {r: 1, g: 1, b: 1, a: 1}`.
  - Why red: stub properties return 0 and `default(Color)`; the asset has no such fields yet.
  - Compiling stub: in `DeathFadeConfig`, `ShockwaveTime`, `ShockwaveStartWidth`, `ShockwaveEndWidth` returning `0f`, `ShockwaveColour` returning `default`.
- **Files:** `Assets/_Game/Scripts/Combat/DeathFadeConfig.cs`, `Assets/_Game/Tests/EditMode/DeathFadeConfigAssetTests.cs`
- **Unity CLI steps:** after the serialized fields exist (`[Min(0f)]` on the three numbers, tooltips): `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field <name> --value <value>` for each of the four, then `File/Save Project`; check that only those lines changed.
- **Check:** red run (2 new tests fail), green run.
- **Not in this task:** the prefab and its reference (Task 8).
- [x] Done

### Task 8: Shockwave ring prefab, spawned on a kill

- **Criteria covered:** 9, 10, 11 (and 4, 5: no ring for shots)
- **Tests first:**
  - In `DeathFadeConfigAssetTests`: `ShockwavePrefab_IsAssigned`: `DeathFadeConfig.ShockwavePrefab` is not null and is the `KillShockwaveView` on `Assets/_Game/Prefabs/KillShockwave.prefab`.
  - New `Assets/_Game/Tests/EditMode/KillShockwavePrefabTests.cs`: `Prefab_HasRingLikeTheTurretWarning`: the prefab has a `LineRenderer` with width multiplier 0.1, sorting order −1 and the same shared material as the Turret prefab's `Ring` LineRenderer, and no `Collider2D` (criterion 11: only a picture).
  - Why red: the stub property returns null and the prefab does not exist yet.
  - Compiling stubs: `public KillShockwaveView ShockwavePrefab => null;` in `DeathFadeConfig`; `public sealed class KillShockwaveView : MonoBehaviour` (namespace `Dashblade.Combat`) with `public void Play(ShockwaveTimeline timeline, Color colour)` doing nothing.
- **Files:** `Assets/_Game/Scripts/Combat/KillShockwaveView.cs` (new; requires a LineRenderer; draws a 64-segment closed outline whose outer edge is `Width(elapsed)` units across, like `TurretRingView`; colour from `Colour(elapsed, colour)`; counts game time from the frame after the kill like the flash; destroys its own GameObject when `IsFinished`), `DeathFadeConfig.cs` (`shockwavePrefab` field), `DashTarget.cs` (on `Kill()`, when Counts As Kill is on, the config has a prefab and `HasRing` is true: `Instantiate` the prefab at the target's position and call `Play`), `DeathFadeConfigAssetTests.cs`, `KillShockwavePrefabTests.cs` (new).
- **Unity CLI steps** (no text edits of scenes, prefabs or assets):
  1. `unity command gameobject create` an empty `KillShockwave` in the open scene; `unity command component add` a `LineRenderer` and `Dashblade.Combat.KillShockwaveView`.
  2. `unity command component set_field` on its LineRenderer: width multiplier 0.1, sorting order −1, material = the Turret `Ring` LineRenderer's material (read it with the CLI first).
  3. `unity command prefab create` at `Assets/_Game/Prefabs/KillShockwave.prefab`, then `unity command gameobject delete` the scene instance. The open scene must show no change in `git status` afterwards; if it would, stop and report instead of saving it.
  4. `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field shockwavePrefab` to the new prefab, then `File/Save Project`.
  5. If any step has no CLI command, stop and list the manual steps for me.
- **Check:** red run (2 new tests fail), green run; compile hook silent; AI check: a short Play Mode run with 0 console errors. Criteria 1–12 in Play Mode are for me.
- **Not in this task:** any other effect; a flash material for F08.
- [x] Done

### Task 9: Review fixes M5, M6, M10, M11 (my decision "M5, M6, M10, M11")

- **Criteria covered:** 4, 5, 12 (M5); none changed in behaviour.
- **Tests first:** none new, and no red run: M5 and M6 are refactors with no change in behaviour. M5's rule ("no ring for non-kills") is already tested by `ShockwaveTimelineTests.ForTarget_NonKill_HasNoRing`; after M5 that tested rule is the one that decides in play. M6 renames a property no test uses. No test file changes.
- **Files:** `Assets/_Game/Scripts/Combat/ShockwaveTimeline.cs` (M6: property `Time` → `Duration`, parameter names `time` → `duration`, comments); `Assets/_Game/Scripts/Combat/DashTarget.cs` (M5: drop `!countsAsKill` from the `SpawnShockwave` guard; `ShockwaveTimeline.ForTarget(countsAsKill, ...)` and `HasRing` decide); this plan (M10: Scope check 0.4 s → 0.5 s); `Docs/DevLog.md` (M11: Session 5 Changed and Rejected cover revision 2).
- **Unity CLI steps:** none
- **Check:** compile hook silent; `run-tests.ps1 -Manual` "Verification PASSED" with 472/472; re-review of the changed lines.
- **Not in this task:** M1–M4, M7–M9 (left by my choice).
- [x] Done

## Intentional red tests


## Verification log

Base check, 2026-12-13, before any change (`run-tests.ps1 -Manual -Force`): "Verification PASSED: compile clean, 444/444 Edit Mode tests passed (12.3 s)."
- Task 1 red run (stub `KillFlashTimeline` with default-returning members): "Verification FAILED: 10 of 454 Edit Mode tests fail." Failing, all on assertions: `KillFlashTimelineTests.FadeAlpha_FallsOverFadeTimeAfterFlash`, `FadeAlpha_IsOneDuringFlash`, `ForTarget_Kill_UsesFlashTime`, `ForTarget_NonKill_HasNoFlash`, `IsFinished_AtFlashPlusFade`, `IsFlashing_FromHitUntilFlashTime`, `SpriteColour_IsAliveColourFadingAfterFlash`, `SpriteColour_IsFlashColourDuringFlash`, `TwentyFourFramesOfOneSixtieth_FinishFlashAndFade`, `ZeroFlashTime_SameAsPlainFade`.
- Task 1 green run (`KillFlashTimeline` implemented, red list cleared): "Verification PASSED: compile clean, 454/454 Edit Mode tests passed (13 s)."
- Task 2 red run (stub properties `FlashTime => 0f`, `FlashColour => default`, no serialized fields): "Verification FAILED: 2 of 456 Edit Mode tests fail." Failing, on assertions: `DeathFadeConfigAssetTests.DeathFadeConfig_HasTheSpecValues` (FlashTime expected 0.1, was 0), `DeathFadeConfigAssetTests.FlashValues_AreSavedInTheAsset_NotOnlyTheScriptDefault` (property `flashTime` expected not null, was null).
- Task 2 asset values: `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field flashTime --value 0.1` and `... --field flashColour --value '{"r":1,"g":1,"b":1,"a":1}'` both succeeded but left the file unchanged on disk (in-memory only), so `unity command editor invoke_menu --path "File/Save Project"` saved it. Resulting diff: only `flashTime: 0.1` and `flashColour: {r: 1, g: 1, b: 1, a: 1}` added to `DeathFadeConfig.asset`; no other file changed.
- Task 2 green run (serialized fields added, asset saved, red list cleared): "Verification PASSED: compile clean, 456/456 Edit Mode tests passed (14.2 s)."
- Task 3 green run (`DashTarget` uses `KillFlashTimeline`; no new tests, no red tests): "Verification PASSED: compile clean, 456/456 Edit Mode tests passed (13.3 s)."
- Main session (orchestrator), after the build subagent returned: read the whole diff (code, tests, asset); `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 456/456 Edit Mode tests passed (13.3 s). (Recorded 2026-12-13T21:55:58 for exactly these files.)"
- AI check (main session): `unity command editor.playmode start` in the open scene, about 6 s (frame 2279), then `unity command console get --level warn`: 0 errors, 0 warnings; Play Mode stopped; `git status` unchanged afterwards. The CLI cannot click a dash, so this does not check any criterion; criteria 1–8 are for the developer.
- Noted: once, right after `KillFlashTimeline.cs` was created, the compile hook reported its check as not run (15 s time-out); the next verification compiled clean.
- For the developer (Play Mode): criteria 1–8 of the spec.
- Task 4 (review fix N7, my decision "Fix N7, N6, N8"): two tests added to `KillFlashTimelineTests`. Red run, with `IsFlashing` temporarily reduced to `elapsed < FlashTime` (no allowance): "Verification FAILED: 1 of 458 Edit Mode tests fail." Failing: `KillFlashTimelineTests.FiveFramesOfOneFiftieth_FlashEndsAfterFive` (Expected: False, But was: True). The line was then restored exactly (`return elapsed < FlashTime - Allowance;`) and the red list cleared. Green run: "Verification PASSED: compile clean, 458/458 Edit Mode tests passed (14.9 s)." Found while writing it: six float steps of 1/60 sum to exactly 0.1f (0.1000000015), so the reviewer's suggested 60 fps test alone could not guard the allowance; five steps of 1/50 (0.09999999) can.

Revision 2 base check, 2026-12-13, before Tasks 5–8 (`run-tests.ps1 -Manual -Force`): "Verification PASSED: compile clean, 458/458 Edit Mode tests passed (12.2 s)."
- Task 5 red run (expected Flash Time 0.1 → 0.2 in the two asset tests, script default 0.2, asset still 0.1): "Verification FAILED: 2 of 458 Edit Mode tests fail." Failing, on assertions: `DeathFadeConfigAssetTests.DeathFadeConfig_HasTheSpecValues` (Expected 0.2, was 0.1), `DeathFadeConfigAssetTests.FlashValues_AreSavedInTheAsset_NotOnlyTheScriptDefault` (asset text does not contain `flashTime: 0.2`).
- Task 5 asset value: `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field flashTime --value 0.2`, then (open scene `Arena` not dirty) `unity command editor invoke_menu --path "File/Save Project"`. Only the `flashTime` line of the asset changed (0.1 → 0.2); no other file changed.
- Task 5 green run (asset saved, red list cleared): "Verification PASSED: compile clean, 458/458 Edit Mode tests passed (12.2 s)."
- Task 6 red run (stub `ShockwaveTimeline` with default-returning members; the stub `ForTarget` only constructs, so no null reference): "Verification FAILED: 10 of 468 Edit Mode tests fail." Failing, all on assertions: `ShockwaveTimelineTests.Alpha_FadesFromOneToZero`, `Colour_KeepsRgb_ScalesAlpha`, `FifteenFramesOfOneSixtieth_FinishTheRing`, `ForTarget_Kill_HasRing`, `ForTarget_NonKill_HasNoRing`, `IsFinished_AtShockwaveTime`, `Width_GrowsLinearly`, `Width_StartsAtStartWidth`, `Width_StopsAtEndWidth`, `ZeroTime_HasNoRing`. Note: `ForTarget_NonKill_HasNoRing` also asserts `IsFinished(0)` is true (no ring = finished at once, as `ZeroTime_HasNoRing`); with `HasRing` false alone it would have passed against the stub.
- Task 6 green run (`ShockwaveTimeline` implemented, red list cleared): "Verification PASSED: compile clean, 468/468 Edit Mode tests passed (14 s)."
- Task 7 red run (stub properties `ShockwaveTime`, `ShockwaveStartWidth`, `ShockwaveEndWidth` => `0f`, `ShockwaveColour` => `default`, no serialized fields): "Verification FAILED: 2 of 470 Edit Mode tests fail." Failing, on assertions: `DeathFadeConfigAssetTests.Shockwave_HasTheSpecValues` (Expected 0.25, was 0), `DeathFadeConfigAssetTests.ShockwaveValues_AreSavedInTheAsset_NotOnlyTheScriptDefault` (property `shockwaveTime` expected not null, was null). (The compile hook once reported its check as not run after a test edit, 15 s time-out; this run compiled clean.)
- Task 7 asset values: `unity command component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field shockwaveTime --value 0.25`, `... --field shockwaveStartWidth --value 1`, `... --field shockwaveEndWidth --value 3`, `... --field shockwaveColour --value '{"r":1,"g":1,"b":1,"a":1}'`, then (open scene `Arena` not dirty) `unity command editor invoke_menu --path "File/Save Project"`. Only the four lines `shockwaveTime: 0.25`, `shockwaveStartWidth: 1`, `shockwaveEndWidth: 3`, `shockwaveColour: {r: 1, g: 1, b: 1, a: 1}` were added to the asset; no other file changed.
- Task 7 green run (serialized fields added, asset saved, red list cleared): "Verification PASSED: compile clean, 470/470 Edit Mode tests passed (13.5 s)."
- Task 8 red run (stubs `ShockwavePrefab => null` and an empty `KillShockwaveView.Play`; no prefab yet): "Verification FAILED: 2 of 472 Edit Mode tests fail." Failing, on assertions: `DeathFadeConfigAssetTests.ShockwavePrefab_IsAssigned` and `KillShockwavePrefabTests.Prefab_HasRingLikeTheTurretWarning` (both "No prefab at Assets/_Game/Prefabs/KillShockwave.prefab. Expected: not null, But was: null").
- Task 8 Unity CLI steps: read the Turret `Ring` LineRenderer's material with `unity command component get_fields --target GlobalObjectId_V1-3-9ee1fca08d163f54abed249524c1c9c0-4832402564368227819-0 --field m_Materials` (URP `Sprite-Unlit-Default.mat`, guid `9dfc825aed78fcd4ba02077103263b40`); `unity command gameobject create --name KillShockwave` in the open `Arena` scene; `component add` `LineRenderer` and `Dashblade.Combat.KillShockwaveView`; `component set_field` on the LineRenderer: `m_Parameters.widthMultiplier` 0.1, `m_SortingOrder` -1, `m_Materials.Array.data[0]` = that material (by globalId); `unity command prefab create --source <instance> --path Assets/_Game/Prefabs/KillShockwave.prefab`; `unity command gameobject delete` the scene instance; `component set_field --target Assets/_Game/Config/DeathFadeConfig.asset --field shockwavePrefab` = the prefab (resolved to its `KillShockwaveView`); `editor invoke_menu --path "File/Save Project"`. Afterwards: the asset gained only the `shockwavePrefab` line; `git status` shows no change to any `.unity` file (the `Arena` scene is marked dirty in the Editor by the create/delete, net no change; it was not saved).
- Task 8 green run (prefab built, reference set, red list cleared): "Verification PASSED: compile clean, 472/472 Edit Mode tests passed (95.7 s)."
- Task 8 AI Play Mode check: not run by the build subagent (told not to enter Play Mode); left to the main session.

- Main session (orchestrator), after the revision 2 build subagent returned: read the whole diff (`ShockwaveTimeline`, `KillShockwaveView`, `DashTarget`, `DeathFadeConfig`, the asset, all new and changed tests). Found one thing the subagent's report missed: `Assets/_Game/Scenes/Arena.unity` was modified on disk (10 legacy UI Text `m_MaxSize` values 40 → 44/48, Unity re-serialization; `m_BestFit: 0`, so no visible effect). Cause: the scene was left dirty by the temporary `KillShockwave` scene object (created, made a prefab, deleted), and the `File/Save Project` after Task 8 saved it. Not F09 work, so reverted with `git restore -- Assets/_Game/Scenes/Arena.unity` and reloaded with `unity command scene open --path Assets/_Game/Scenes/Arena.unity` (not dirty afterwards). Then `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 472/472 Edit Mode tests passed (95.7 s). (Recorded 2026-12-13T22:59:59 for exactly these files.)"
- Checked in the subagent's report: the extra assertion `IsFinished(0f)` in `ShockwaveTimelineTests.ForTarget_NonKill_HasNoRing` makes that new test stricter (without it the test would have passed against the stub); the only change to an existing test is the sanctioned Flash Time 0.1 → 0.2 (Task 5).
- AI check (main session): about 6 s in Play Mode (frame 2649) with `unity command console get --level warn`: 0 errors, 0 warnings; Play Mode stopped; no scene or prefab changed afterwards. The CLI cannot click a dash, so no criterion is claimed; criteria 1–12 are for the developer.

- Task 9 (review fixes M5, M6, M10, M11; refactors, so no red run): compile hook silent after both C# edits; `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 472/472 Edit Mode tests passed (15.2 s)."

## Files outside the plan

- `Docs/DevLog.md` also carries the Session 4 post-merge record (my thirteenth prompt, the PR #1 merge result and the checks after it). It is not F09 work: it was written on `main`'s tip before this branch existed and moved here uncommitted, as `/plan-feature` allows for the Dev Log (review finding N6).
- Revision 2: `Assets/_Game/Scenes/Arena.unity` was changed by a `File/Save Project` (see the verification log) and reverted; it is not part of the change. Steps outside the plan's CLI list: none beyond the `File/Save Project` calls the plan names.
- Otherwise none. Unity created the `.meta` files of the three new scripts. One step outside the plan's list: `unity command editor invoke_menu --path "File/Save Project"` after `set_field`, because `set_field` changed the asset only in memory (see the Task 2 log line; only the two planned lines changed on disk).

## Review

2026-12-13, `/review-feature F09`. Reviewer: a fresh Opus subagent given only the spec, plan, CLAUDE.md, checklist and how to read the change (working tree vs `main`; the branch has no commits yet). Every finding below was checked against the code by the main session.

**Verification (main session, before the review):** `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 456/456 Edit Mode tests passed (13.3 s). (Recorded 2026-12-13T21:55:58 for exactly these files.)" `## Intentional red tests` is empty.

**Coverage**

| # | Criterion | Covered by | Result |
|---|-----------|------------|--------|
| 1 | Kill flashes white 0.1 s, fades 0.3 s, gone at 0.4 s | `KillFlashTimelineTests` (IsFlashing, FadeAlpha, IsFinished, 24 frames, SpriteColour ×2); Play Mode | Tests pass; for the developer |
| 2 | Every enemy killed in one dash flashes | Per-target timeline (`DashTarget.cs:85`); Play Mode | For the developer |
| 3 | Chargers and Turrets flash | `ForTarget_Kill_UsesFlashTime`; prefabs have Counts As Kill on; Play Mode | Test passes; for the developer |
| 4 | A destroyed shot does not flash | `ForTarget_NonKill_HasNoFlash`; Projectile has Counts As Kill off; Play Mode | Test passes; for the developer |
| 5 | Shot and Turret in one dash | Same as 3 and 4; Play Mode | For the developer |
| 6 | A flashing enemy is already dead | Unchanged kill path (colliders off, `IsDead`, `Killed` at the hit); existing F02/F04 tests; Play Mode | 456/456 pass; for the developer |
| 7 | Flash does not delay the wave | `ArenaRun.OnEnemyKilled` counts on `Killed`, raised at the hit; existing wave tests; Play Mode | 456/456 pass; for the developer |
| 8 | Tuning in the config asset | `DeathFadeConfigAssetTests` (values and saved fields); `ZeroFlashTime_SameAsPlainFade`; Play Mode with Flash Time 2 and 0 | Tests pass; for the developer |

AI check (from the verification log): about 6 s in Play Mode with 0 console errors and 0 warnings; it checks no criterion.

**Findings** (all confirmed; no blockers, no should-fix)

| # | Severity | Where | Finding | Evidence | Suggested fix |
|---|----------|-------|---------|----------|---------------|
| N1 | nit | `Assets/_Game/Scripts/Combat/DashTarget.cs:53`, `:118` | Flash Time is captured at the kill, Flash Colour is read every frame | `private Color FlashColour => fadeConfig != null ? fadeConfig.FlashColour : Color.white;` used in `ApplyFade` | Capture the colour at the kill too, or leave it |
| N2 | nit | `DashTarget.cs:60-70` | A missing `sprite` reference fails silently (no flash, no fade, no log); pre-existing, but F09 now depends on it | `Awake` logs only a missing `fadeConfig`; `if (sprite != null)` | `Debug.LogError` in `Awake` when `sprite == null` |
| N3 | nit | `KillFlashTimeline.cs:13`, `:45-57` vs `DeathFadeTimer.cs:37-51` | The linear fade formula and the 1e-5 allowance exist in two classes; `DeathFadeTimer.IsFinished` is no longer used by game code (`Alpha` still is, `PlayerHealth.cs:120`) | grep: `IsFinished(` only in `DashTarget.cs:121` (the timeline's) and tests | Optional later: one shared helper. Removing `IsFinished` would delete existing tests, so not now |
| N4 | nit | `DashTarget.cs:30` vs `:53` | Mixed spelling in one class: `aliveColor` next to `FlashColour` | the two declarations | Keep one spelling for new code |
| N5 | nit | `DashTarget.cs:113` | `ApplyFade` and the field `fade` now also drive the flash | method summary explains it | Optional rename, e.g. `ApplyDeathLook` |
| N6 | nit | `Docs/DevLog.md` (Session 4 lines) | The diff carries the Session 4 post-merge record, unrelated to F09; "Files outside the plan" doesn't mention it | `git diff main -- Docs/DevLog.md` | Mention it under Files outside the plan or in the PR body |
| N7 | nit | `KillFlashTimeline.cs:39` | The allowance in `IsFlashing` is untested: removing it fails no test; "white for 6 frames at 60 fps, not 7" is not pinned | `IsFlashing_FromHitUntilFlashTime` checks 0.1f, false either way; the summed-frames test covers only `IsFinished` | Add a test summing `1f/60f` 5 times (flashing) and 6 times (not flashing) |
| N8 | nit | `Docs/DevLog.md:475`, `:479` | Session 5 heading and Goal still say planning only | "F09 Dash impact polish: planning"; "Planning only: no code, tests, scenes or assets." | Update the heading and Goal |

Dropped findings: none. Main-session addition: none (one correction to the implementation report: `DeathFadeTimer.Alpha` is still used by `PlayerHealth.cs:120`; only `IsFinished` became test-only).

**Verdict: Ready for human verification.** Verification PASSED for the current files; no blockers. Which nits get fixed is the developer's choice; any fix follows `/implement-feature` steps (tests first) and gets a re-review of the changed parts.

**Re-review of the review fixes (N6, N7, N8)**, 2026-12-13, a new fresh Opus subagent given only the changed parts: N6, N7 and N8 resolved. It recomputed the float32 sums (5 × 1/50 = 0.09999999404, under 0.1f − 1e-5; 6 × 1/60 = 0.10000000149) and confirmed the red run. One nit, N7-a: six steps of 1/60 equal `0.1f` exactly, not "just over 0.1" as the test comment and plan said. Fixed in wording only (test comment, plan, Dev Log), then verification re-run (below). It also noted that the Dev Log's "What the AI produced" bullets for Session 5 describe only planning; implementation and review are in its Status bullets (not a finding).

After the wording fix: "Verification PASSED: compile clean, 458/458 Edit Mode tests passed (14.4 s)."

**Verdict after the fixes: Ready for human verification.** (For Tasks 1–4. Revision 2 needs its own review after it is implemented.)

### Review of revision 2 (Tasks 5–8, whole change)

2026-12-13, `/review-feature F09`. Reviewer: a fresh Opus subagent given only the spec, plan, CLAUDE.md, checklist and how to read the working-tree change against `main`. Every finding was checked against the code by the main session.

**Verification:** `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 472/472 Edit Mode tests passed (95.7 s). (Recorded 2026-12-13T22:59:59 for exactly these files.)" The reviewer recomputed the hook's fingerprint read-only and got the same value as the record. `## Intentional red tests` is empty.

**Coverage**

| # | Criterion | Covered by | Result |
|---|-----------|------------|--------|
| 1 | Kill: white 0.2 s, fade 0.3 s, gone at 0.5 s | `KillFlashTimelineTests` (logic); `DeathFadeConfigAssetTests` (0.2 in the asset); Play Mode | Tests pass; for the developer |
| 2 | Every enemy killed in one dash flashes | Per-target timeline; Play Mode | For the developer |
| 3 | Chargers and Turrets flash | `ForTarget_Kill_UsesFlashTime`; Counts As Kill on in both prefabs; Play Mode | Test passes; for the developer |
| 4 | Shot: no flash, no ring | `ForTarget_NonKill_HasNoFlash`, `ForTarget_NonKill_HasNoRing`; `DashTarget` guard; Play Mode | Tests pass; for the developer |
| 5 | Shot + Turret in one dash | As 3 and 4; Play Mode | For the developer |
| 6 | Flashing enemy already dead | Unchanged kill path; existing F02/F04 tests; Play Mode | 472/472; for the developer |
| 7 | Flash does not delay the wave | `Killed` still at the hit; existing wave tests; Play Mode | 472/472; for the developer |
| 8 | Flash tuning in the asset | `DeathFadeConfig_HasTheSpecValues`, `FlashValues_AreSaved...`, `ZeroFlashTime_SameAsPlainFade`; Play Mode | Tests pass; for the developer |
| 9 | Ring 1 → 3 units, fades over 0.25 s, from the hit | `ShockwaveTimelineTests` (width, alpha, finish, frames, colour); radius formula in `KillShockwaveView` only in Play Mode | Tests pass; for the developer |
| 10 | One ring per kill | One spawn per `Kill()`; Play Mode | For the developer |
| 11 | Ring is only a picture, drawn under enemies | `KillShockwavePrefabTests` (no Collider2D, sorting order −1, Turret material, width 0.1); Play Mode | Test passes; for the developer |
| 12 | Shockwave tuning in the asset; Time 0 = no ring | `Shockwave_HasTheSpecValues`, `ShockwaveValues_AreSaved...`, `ShockwavePrefab_IsAssigned`, `ZeroTime_HasNoRing`; Play Mode | Tests pass; for the developer |

AI check (verification log): about 6 s in Play Mode with 0 console errors and 0 warnings; it checks no criterion.

**Findings** (all confirmed; no blockers, no should-fix)

| # | Severity | Where | Finding | Suggested fix |
|---|----------|-------|---------|---------------|
| M1 | nit | `Assets/_Game/Scripts/Combat/DashTarget.cs:121` | A missing `shockwavePrefab` silently means no ring (tooltip says "Empty = no ring"); the spec's off switch is Shockwave Time 0. The asset test pins the shipped asset | Log an error in `Awake` when the config has no prefab, or drop "Empty = no ring" |
| M2 | nit | `KillShockwaveView.cs:70-76` | 64 sin/cos and `SetPositions` every frame, also while paused; no allocation, 0.25 s life | Optional: skip when the width is unchanged, like `TurretRingView.cs:40` |
| M3 | nit | `KillShockwaveView.cs:68-76` vs `TurretRingView.cs:44-52` | Ring geometry copied line for line | Optional shared helper, or accept until F08 |
| M4 | nit | `ShockwaveTimeline.cs:13`, `KillFlashTimeline.cs:13`, `DeathFadeTimer.cs:50` | The 1e-5 allowance and linear fade now in three classes (extends N3) | Optional shared constant or helper later |
| M5 | nit | `DashTarget.cs:121`, `:126-127` | `countsAsKill` checked twice: after the early return, `ForTarget` always gets true, so the tested "no ring for non-kills" branch is not what keeps rings off shots in play | Drop `!countsAsKill` from the guard so the tested rule decides |
| M6 | nit | `ShockwaveTimeline.cs:26` | Property `Time` hides `UnityEngine.Time` inside the class | Rename to `Duration` |
| M7 | nit | `DashTarget.cs:119-135`, `KillShockwaveView.cs:69` | Spawn decisions and the outer-edge radius formula are only checked in Play Mode (thin wrappers, as planned) | Optional: move the radius into `ShockwaveTimeline` and test 0.45 at 0 s, 1.45 at 0.25 s |
| M8 | nit | `DeathFadeConfigAssetTests.cs:44`, `:71-72` | Asset-text checks are substring matches (`flashTime: 0.2` also matches 0.25); the value tests still pin the numbers | Match the whole line |
| M9 | nit | `Assets/_Game/Prefabs/KillShockwave.prefab:45-46`, `:136` vs `Turret.prefab:189-190`, `:278` | Ring LineRenderer has cast/receive shadows 1 and 0 corner vertices; the Turret ring has 0, 0 and 2. No visible effect with the 2D renderer and unlit material | Optional: set the three fields through `unity command component set_field` |
| M10 | nit | `Docs/Plans/F09-dash-impact-polish.md:13` | Scope check still says gone 0.4 s after the hit; revision 2 makes it 0.5 s | Update the line |
| M11 | nit | `Docs/DevLog.md:496`, `:501-502` | Session 5 "What the AI produced", "Changed" and "Rejected" describe revision 1 only (8 criteria, 0.1 s, "impact burst rejected"); the Status bullets are correct | Add revision 2 to Changed; narrow Rejected |

Carried over and left by my earlier choice: N1, N2, N4.

Dropped findings: none. Main-session addition: none.

**Verdict: Ready for human verification.** Verification PASSED for the current files; no blockers. Which nits get fixed is the developer's choice.

### Re-review of Task 9 (M5, M6, M10, M11)

2026-12-13. A fresh Opus subagent reviewed only the Task 9 changes. It recomputed the hook fingerprint read-only and matched the 472/472 PASSED record (2026-12-13T23:20:24, after the last C# edit).

- M5: resolved. `DashTarget.cs:122` guards only config and prefab; `ShockwaveTimeline.ForTarget` and `HasRing` decide, as tested. Behaviour unchanged.
- M6: resolved. `Duration` everywhere; no remaining use of the old property; callers use positional arguments. (The test file's own `Time` constant is not the property and stays, since Task 9 changes no test.)
- M10: resolved. Plan line 13 matches the spec (gone 0.5 s after the hit).
- M11: resolved after three wording corrections the re-review found in the new Dev Log text (the prefab reference is a plan decision, not a spec value; Task 5 was missing from the task list; N1–N5 were missing from "left as they are"; my "M5, M6, M10, M11" prompt and a Task 9 status line added). Fixed by the main session; docs only, so no new test run.
- No test file changed (no tracked test diff; the untracked test files predate the Task 9 edits).

**Verdict: Ready for human verification.**

## Human verification

- 2026-12-13, my words in chat: "I have completed the Play Mode verification and am satisfied with F09. I accept the remaining documented nits."

- 2026-12-14, my notes, given in chat during the Homework 03 finalization: I reviewed the newly implemented code and scripts and tested the game myself in Unity Play Mode, looking for errors, unintended behaviour and visual issues. After testing the first implementation, I asked for changes to the enemy death effect: a longer flash and a shockwave effect (revision 2). I tested the revised implementation and approved the final result.

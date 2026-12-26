# Plan: F12 Combat impact feedback

- **Status:** Reviewed
- **Approved:** 2026-12-26, "Approved" (my answer to: "Do you approve the plan in `Docs/Plans/F12-combat-impact.md`, including these six proposals?")
- **Branch:** `feature/F12-combat-impact` (from `main` at `7439882`, the merge of pull request #12)
- **Spec:** `Docs/Specs/F12-combat-impact.md`

## Scope check

- Backlog: "F12 Combat impact feedback | Should (future, added 2026-12-26) | When I dash through an enemy, the attack should feel like it makes contact instead of passing through without resistance."
- HLD: "Feel fast, precise and powerful while chaining kills."
- "Out of scope" lists: F09 and F08b leave out screen shake and slow motion for their own work only; F12 is the later item for it.
- **Conflict, decided by me:** F02 says "Click during a dash: ignored and not remembered, even if the dash gets a kill" and lists "Remembering early clicks" as out of scope. My answer 5 changes that on purpose. F02's constant speed and F07's 0.15 s also change. The spec lists all of it under "Changes to earlier specs".

## Decisions

**Mine, 2026-12-26 (interview):**

1. Kind of impact, my own words: "simple shakescreen and "sluggish" walk/dash over the body". No hitstop.
2. Dash over a body: "A third of the speed".
3. Walking over a body: "Two thirds of the speed".
4. Screen shake: "Medium: 0.2 units, 0.15 s".
5. Early clicks: "Remember the last 0.1 s", only after a kill.

**Proposed by the AI, approved with this plan on 2026-12-26:**

6. **Only enemies count.** Destroying a shot gives no drag and no shake, like F09's flash and ring.
7. **The drag lasts exactly as long as the two bodies overlap**, measured along the path. Several bodies together are never slower than one.
8. **Bodies from an earlier dash do not slow the next dash,** so chains stay quick. Walking is slowed by any body that is still visible.
9. **The shake swings along the dash direction,** twice, and dies away evenly. A new kill starts it again; shakes never add up.
10. **A pause forgets a remembered click,** so nothing happens by surprise after Resume.
11. **Shake only in the `Arena` scene.** The two test scenes have no HUD to compare with. The drag works in all scenes, because it sits on the Player prefab.

No open `[?]`.

## How it works

- **Dash drag:** `DashRules` keeps the stretches of the path that lie inside bodies killed by this dash, and moves on at a third of the speed there. It splits a frame exactly at the edges, so the result is the same at every frame rate. A frame can carry the hero slightly into a body before the kill is found; that frame is then worked out again with the drag, before it is drawn.
- **A strike from outside** (a Charger that runs into the dash) happens after the hero has moved. Its drag counts from where the hero is, so the hero never jumps back.
- **Walking drag:** a small component on the player remembers the enemies the dash killed until their bodies are gone, and gives `PlayerMovement` a speed factor.
- **Shake:** a component on the Main Camera moves it in LateUpdate and puts it back before any other script's Update, so aiming always sees the camera at its normal place. The HUD is attached to the camera and stays still.

## Tasks

Tasks 1 to 4 may go to one Opus subagent at high effort, my standing preference. The main session reads its diff and runs the verification itself.

### Task 1: Drag during the dash

- **Criteria covered:** 1, 2, 3, 4, 5, 13, part of 12
- **Tests first:** `DashDragTests`:
  - `OneBody_TakesThreeTimesAsLongOverIt`: 5 units with a body from 2 to 4 take 0.27 s. Red: the stub ignores bodies, so 0.15 s.
  - `TwoOverlappingBodies_AreNotSlowerThanOne`: bodies from 1.5 to 3.5 and 3 to 5 take 0.36 s. Red: 0.15 s.
  - `SameTimeAndEnd_AtEveryFrameRate`: 30, 60 and 144 frames per second end within one frame of 0.27 s, exactly at 5 units. Red: 0.15 s.
  - `FrameThatFindsTheKill_IsWorkedOutAgain`: a body found after the step pulls that step back. Red: the distance does not change.
  - `StrikeFromOutside_NeverMovesTheHeroBack`: the distance does not drop when a body is added from outside, and the rest of the body is slow. Red: the rest is fast.
  - `EdgeHit_HasAShorterStretch_OrNone`: centres 0 / 0.8 / 1.1 units beside the path give stretches of 2 / 1.2 / 0 units. Red: the stub returns 0.
  - `DashConfig_SpeedOverBody_IsAThird` (in the new `ImpactConfigAssetTests`): the asset holds 0.333. Red: the stub's default is 1.
  - Guards that are green from the start: `NoBody_ChangesNothing`, `FactorOne_ChangesNothing`, and all existing `DashRulesTests`, unchanged.
  - Stubs: `DashRules.AddBody(float from, float to, bool foundByThisStep)`, a `speedOverBody` parameter with default 1 on `TryStartDash`, `BodyOverlap.TryGetStretch(...)`, `DashConfig.SpeedOverBody`.
- **Files:** `Combat/DashRules.cs`, `Combat/BodyOverlap.cs` (new), `Combat/PlayerDash.cs`, `Combat/DashTarget.cs` (its body radius), `Combat/DashConfig.cs`, `Config/DashConfig.asset`, `Tests/EditMode/DashDragTests.cs` and `ImpactConfigAssetTests.cs` (new)
- **Unity CLI steps:** `unity command component set_field --target Assets/_Game/Config/DashConfig.asset --field speedOverBody --value 0.333`
- **Check:** `run-tests.ps1 -Manual` prints `Verification PASSED`. AI check in `Test_DashAndHearts`: time and end point of criteria 1 to 3.
- **Not in this task:** walking, shake, early clicks.
- [x] Done

### Task 2: Early clicks

- **Criteria covered:** 10, 11, part of 12
- **Tests first:** `EarlyClickTests`:
  - `ClickInTheLastTenth_CountsAfterAKill`: a click 0.09 s before the end is taken. Red: the stub never remembers.
  - `ClickCountsOnlyOnce`: taken once, then gone. Red: never taken the first time.
  - `DashConfig_EarlyClickTime_IsATenth` (in `ImpactConfigAssetTests`): 0.1. Red: the stub's default is 0.
  - Guards that are green from the start: `ClickEarlierThanThat_IsForgotten` (0.11 s), `WithoutAKill_NothingIsRemembered`, `Forget_DropsTheClick`, `TimeZero_NeverRemembers`, and the existing `ClicksDuringDash_Ignored`, unchanged.
  - Stubs: `EarlyClick` with `Press()`, `Tick(float)`, `Forget()`, `TryTake(bool killed, float window)`.
- **Files:** `Combat/EarlyClick.cs` (new), `Combat/PlayerDash.cs`, `Combat/DashConfig.cs`, `Config/DashConfig.asset`, `Tests/EditMode/EarlyClickTests.cs` (new), `ImpactConfigAssetTests.cs`
- **Unity CLI steps:** `unity command component set_field --target Assets/_Game/Config/DashConfig.asset --field earlyClickTime --value 0.1`
- **Check:** tests pass. AI check with simulated clicks: 0.05 s before the end starts a dash on the frame the first one ends; 0.15 s before the end, a miss, a pause and the Start Lockout do not.
- **Not in this task:** clicks during the miss cooldown stay ignored.
- [x] Done

### Task 3: Walking over a body

- **Criteria covered:** 6, part of 12
- **Tests first:** `BodyDragTests`:
  - `Overlapping_GivesTheFactor`: centres 0.9 units apart give 0.667. Red: the stub returns 1.
  - `TwoBodies_GiveTheFactorOnce`: 0.667, not 0.445. Red: 1.
  - `PlayerConfig_SpeedOverBody_IsTwoThirds` (in `ImpactConfigAssetTests`). Red: the stub's default is 1.
  - `PlayerPrefab_HasBodyDrag`: the component is on the prefab. Red: not added yet.
  - Guard that is green from the start: `Apart_GivesFullSpeed` (1.0 and 1.1 units).
  - Stubs: `BodyDragRules.Factor(...)`, `BodyDrag`, `PlayerMovement.SpeedFactor`, `PlayerConfig.SpeedOverBody`.
- **Files:** `Combat/BodyDragRules.cs` and `Combat/BodyDrag.cs` (new), `Combat/PlayerDash.cs` (event `EnemyKilled` with the target), `Player/PlayerMovement.cs`, `Player/PlayerConfig.cs`, `Config/PlayerConfig.asset`, `Prefabs/Player.prefab`, `Tests/EditMode/BodyDragTests.cs` (new), `ImpactConfigAssetTests.cs`
- **Unity CLI steps:** `component set_field` for `PlayerConfig.asset`; add `BodyDrag` to `Player.prefab` through the Editor (a `unity command`, or the Editor's own functions with `script eval` where no command fits).
- **Check:** tests pass. AI check: criterion 6's velocities in `Test_DashAndHearts`.
- **Not in this task:** enemies walking over bodies.
- [x] Done

### Task 4: Screen shake

- **Criteria covered:** 7, 8, 9, part of 12
- **Tests first:** `ShakeTests`:
  - `StartsAtFullDistance_AlongTheDash`: 0.2 units at time 0. Red: the stub returns zero.
  - `SwingsBothWays`: the offset changes its side. Red: always zero.
  - `ANewKill_StartsAgain_ButNeverAdds`: 0.2 again, not more. Red: zero.
  - `ShakeConfig_HasTheSpecValues` (in `ImpactConfigAssetTests`): 0.2, 0.15 and 2. Red: the asset does not exist.
  - `Arena_CameraShakes`: the Main Camera has the component with its config and player. Red: not added yet.
  - Guards that are green from the start: `NeverLeavesTheDistance`, `IsStillAfterItsTime`, `DistanceZero_NeverMoves`.
  - Stubs: `ShakeMotion` with `Start(Vector2 direction)`, `Tick(float)`, `Offset`; `CameraShake`; `ShakeConfig`.
- **Files:** `Display/ShakeMotion.cs`, `Display/CameraShake.cs`, `Display/ShakeConfig.cs`, `Config/ShakeConfig.asset`, `Tests/EditMode/ShakeTests.cs` (all new), `ImpactConfigAssetTests.cs`, `Scenes/Arena.unity`
- **Unity CLI steps:** create `ShakeConfig.asset`; add `CameraShake` to `Main Camera` in `Arena.unity`, connect its config and the Player; `unity command scene save`.
- **Check:** tests pass. AI check: largest offset, 0.15 s, HUD position on screen, and the aim direction during a shake.
- **Not in this task:** shake for anything except a killed enemy.
- [x] Done

### Task 5: Full run and documents

- **Criteria covered:** 14, and all others once more in one run
- **Tests first:** none (no new code)
- **Files:** `Docs/Specs/F02-dash-attack-and-kill-recharge.md` and `Docs/Specs/F07-basic-hud-and-windows-build.md` (one note each that points to F12), `Docs/HLD.md` (F02's line, only if it is no longer true), `Docs/Backlog.md`, `Docs/DevLog.md`
- **Unity CLI steps:** none
- **Check:** AI check in `Arena`: one run each to victory and defeat, with chained kills, pause, Retry and Menu; no Console errors. For the developer: the feel of the drag, the shake and fast chains, and whether warnings stay readable.
- **Not in this task:** changing the values. I tune them after playing.
- [x] Done

## Intentional red tests

None.

## Verification log

- Base check (`-Force`, before any change): "Verification PASSED: compile clean, 773/773 Edit Mode tests passed (29.1 s)."
- Task 1 red run, stubs only (`run-tests.ps1 -Manual`): "Verification FAILED: 9 of 784 Edit Mode tests fail." Red: `DashDragTests` `EdgeHit_HasAShorterStretch_OrNone`, `FrameThatFindsTheKill_IsWorkedOutAgain`, `OneBody_TakesThreeTimesAsLongOverIt`, `SameTimeAndEnd_AtEveryFrameRate` (30, 60 and 144), `StrikeFromOutside_NeverMovesTheHeroBack`, `TwoOverlappingBodies_AreNotSlowerThanOne`, and `ImpactConfigAssetTests.DashConfig_SpeedOverBody_IsAThird`, each for the reason in Task 1. The guards `NoBody_ChangesNothing` and `FactorOne_ChangesNothing` were green.
- Task 1 green run (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 784/784 Edit Mode tests passed (34.1 s)." No existing test file changed. `speedOverBody` was set with `component set_field` and saved with `File/Save Project`; the asset diff is that one line.
- Task 2 red run, stubs only (`run-tests.ps1 -Manual`): "Verification FAILED: 3 of 791 Edit Mode tests fail." Red: `EarlyClickTests` `ClickCountsOnlyOnce` and `ClickInTheLastTenth_CountsAfterAKill`, and `ImpactConfigAssetTests.DashConfig_EarlyClickTime_IsATenth`, each for the reason in Task 2. The four guards were green.
- Task 2 green run (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 791/791 Edit Mode tests passed (32.8 s)." `earlyClickTime` was set and saved the same way; the asset gained only that line.
- Task 3 red run, stubs only (`run-tests.ps1 -Manual`): "Verification FAILED: 4 of 797 Edit Mode tests fail." Red: `BodyDragTests` `Overlapping_GivesTheFactor`, `PlayerPrefab_HasBodyDrag` and `TwoBodies_GiveTheFactorOnce`, and `ImpactConfigAssetTests.PlayerConfig_SpeedOverBody_IsTwoThirds`, each for the reason in Task 3. The guard `Apart_GivesFullSpeed` (1.0 and 1.1) was green.
- Task 3 green run (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 797/797 Edit Mode tests passed (32.9 s)." `PlayerConfig.asset` gained only `speedOverBody: 0.667` (`component set_field`, saved with `File/Save Project`); `Player.prefab` gained only `BodyDrag` with its config (`script eval`, the Editor's own prefab functions).
- Task 4 red run, stubs only (`run-tests.ps1 -Manual`): "Verification FAILED: 5 of 805 Edit Mode tests fail." Red: `ShakeTests` `ANewKill_StartsAgain_ButNeverAdds`, `Arena_CameraShakes`, `StartsAtFullDistance_AlongTheDash` and `SwingsBothWays`, and `ImpactConfigAssetTests.ShakeConfig_HasTheSpecValues`, each for the reason in Task 4. The three guards were green.
- Task 4 green run (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 805/805 Edit Mode tests passed (31.3 s)." `ShakeConfig.asset` was made with `asset create`; `CameraShake` was added and connected with `component add` and `component set_field`, then `scene save`. `Arena.unity` gained only that component.
- After Task 4, only a comment in `PlayerDash.cs` was wrapped again. Run for the final files (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 805/805 Edit Mode tests passed (31.7 s)."
- I (the main session) read the subagent's whole diff and ran the verification command myself: "Verification PASSED: compile clean, 805/805 Edit Mode tests passed (31.7 s). (Recorded 2026-12-26T18:53:05 for exactly these files.)" It reused the recorded result, because no file had changed since.
- AI check in `Test_DashAndHearts` (virtual mouse and keyboard, fixed frame rates, nothing saved):
  - Criterion 1: (-10.5, 0) to (-5.500, 0.000) in 17 frames at 60 fps, 39 at 144 fps and 9 at 30 fps. That is 0.27 s rounded up to the next frame. Speed 33.3, over the dummy 11.1, then 33.3 units per second.
  - Criterion 3: (-0.5, 0) to (4.500, 0.000) in 22, 52 and 11 frames (0.36 s). The speed over both dummies never fell below 11.1.
  - Criterion 4: a miss took 9 frames at 60 fps (0.15 s) at 33.3 units per second.
  - Criterion 6: Velocity x -6, then -4.00 from x -6.58, then -6 from x -7.06, with the normal Fade Time (the body was gone by then). With Fade Time = 2: not measured.
  - Criteria 10 and 11, at 60 fps: a click 0.10 s or less before the end started the next dash on the frame the first one ended, towards the cursor at that moment. Clicks 0.117 s and 0.217 s before the end, and a click near the end of a miss, did nothing. It also works at 30 fps and towards a wall. No afterimage was missing.
  - Criterion 2 (Duration = 2): not run in Play Mode; only the rule's tests cover it.
- AI check in `Arena` at 60 fps, one run to victory, then Retry, defeat and Menu (61 dashes, 20 enemies killed by a dash, 7 dashes chained by an early click). The script removed enemies that were left after 14 s of a wave and refilled the hearts, so it says nothing about the difficulty:
  - Criteria 4 and 7 to 9: largest shake 0.2000 units, nothing sideways, last seen 0.133 s after a kill, never without a kill. The HUD moved 0.00 px. The aim turned 0.0000 degrees during a shake.
  - Criterion 5: no heart was lost during a dash.
  - Pause: a remembered click was forgotten (no dash after Esc, Esc). Paused in the middle of a shake, the picture stands still, 0.2 units off; the Resume button worked, and the shake ended after it. A click in the Start Lockout and one right after Resume did nothing.
  - Console: 0 errors, 0 warnings.
- My first two versions of the `Arena` script failed because of the script itself (the hero stood in front of a pillar and dashed into it again and again; the aim check ran before the first dash). The numbers above are from the corrected one.
- Fixes after the review, red run (`run-tests.ps1 -Manual`): "Verification FAILED: 1 of 807 Edit Mode tests fail." Red: `ShakeTests.CameraGoesTheOtherWay_SoThePictureFollowsTheDash` (R1; the stub gave the old direction). `DashDragTests.DashEndingInsideABody_StopsAtTheSamePoint` (R2) was green from the start: the rule already worked, only its test was missing. AI check in `Arena` before the fix: the picture moved against the dash, and Shake Distance = 0.1 set while playing changed nothing (R8).
- Fixes after the review, green run (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 807/807 Edit Mode tests passed (45.1 s)."
- AI check in `Arena` after the fixes: on the frame of each of 17 killing dashes the picture was 0.200 units along the dash; Shake Distance = 0.1 set while playing halved the shake from the next kill on. One more run to victory, Retry, defeat and Menu (73 dashes, 6 chained): largest shake 0.2000, HUD 0.00 px, no heart lost during a dash, a dash without a kill 0.150 s, 0 Console errors, 0 warnings.

## Files outside the plan

- `Assets/_Game/Scripts/Combat/PlayerDash.cs` is in the plan for Tasks 1 to 3; Task 4 also needed one read-only property there (`DashDirection`, the direction of the shake).
- `Docs/DevLog.md`: the session entry (standing rule).

## Review

- **Date:** 2026-12-26
- **Verification:** "Verification PASSED: compile clean, 805/805 Edit Mode tests passed (31.7 s). (Recorded 2026-12-26T18:53:05 for exactly these files.)" No intentional red tests.
- **Reviewer:** a fresh Opus subagent that got only the spec, this plan, `CLAUDE.md` and the checklist. It read the code and ran nothing. I (the main session) checked every finding against the code.
- **Verdict:** Ready for human verification. No blockers. One should-fix finding needs my (the developer's) decision (R1), one is a missing test (R2).

### AI checks added during the review

The reviewer found parts of the criteria that no check covered. I ran them in Play Mode (virtual devices, 60 fps; config values changed in memory only and put back; no project file changed; no Console errors):

- Criterion 2 (Duration = 2): 2.5, then 0.8, then 2.5 units per second; (-10.5, 0) to (-5.500, 0.000) in 217 frames (3.6 s).
- Criterion 6 (Fade Time = 2): Velocity x -6, then -4.00 from x -6.58, then -6 from x -8.50, with the body still there.
- Criterion 12 (values 1, 1, 0, 0): the dash with a kill took 0.150 s at 33.3, the early click did nothing, walking over the body stayed at -6. Shake Distance 0 was set, but the scene has no camera shake; `DistanceZero_NeverMoves` covers it.
- Criterion 4, a shot only (`Arena`, one real `Projectile` placed in the way, three times): 1 strike, 0 kills, 0.150 s, shake 0.000.
- Criterion 5: `TryHit`, the call every enemy and shot makes, on 24 frames of the slow part: 0 hearts lost.
- The dash ends inside a body: (-5.500, 0.000) after 13 frames (0.21 s); the next dash ran at full speed (0.150 s).
- Black bars: the camera's picture area did not change. The Game view was 790 x 793, so the bars were visible.
- The first two runs of these scripts proved nothing: Unity was not the active window and the game ignored the input. The numbers are from the later runs.

### Findings

| # | Severity | Where | Finding and evidence | Suggested fix |
|---|---|---|---|---|
| R1 | should-fix, my decision | `CameraShake.cs:64`, `ShakeMotion.cs:30` | The **camera** jumps 0.2 units along the dash first, so the **picture** jumps against it. Criterion 7: "the picture jolts along the dash direction". The axis is right; the first swing may be the wrong way round. The comment on `Offset` speaks of the picture, but it is the camera. | Turn the sign around in `CameraShake`, or keep it and correct the comment and the criterion. |
| R2 | should-fix | `DashDragTests.cs`, `DashRules.cs:190` | No Edit Mode test has a body that reaches past the end of the path (an edge case in the spec). It works in Play Mode, see above. | Add one test: a body from 4 to 6 units, the dash ends at 5 after 0.21 s. |
| R3 | nit | `PlayerDash.cs:234` | The frame that finds a kill still sweeps its whole full-speed step before the hero is pulled back. A second enemy up to 0.29 units (60 fps) or 0.66 (30 fps) further on dies up to 0.03 or 0.06 s early. End point and time stay right. | Accept it and say so in a comment. |
| R4 | nit | `Arena.unity` (`Wall Top Art`, `Wall Bottom Art`) | The wall art ends exactly at the picture's edge, so a kill on a vertical dash shows a dark strip up to 0.2 units high there. Confirmed in a capture: a thin line in the colour of the side strips. | Look at it while playing. |
| R5 | nit | `PlayerDash.cs:297` | "before anyone hears of the hit" is not true for `DashTarget.Killed`, which is raised before. No listener reads the hero's position. | Name the two events in the comment. |
| R6 | nit | `DashConfig.cs:15` | The Duration tooltip "Seconds an unblocked dash takes" now holds only without a kill. | Add "without a kill". |
| R7 | nit | `PlayerDash.cs:90` | The hero's body radius is now worked out here and in `PlayerLink.cs`. `BodyOverlap` is close to `SweptCircle.TryFirstContact`, but needs both ends. | Let `PlayerLink` use the new property, or leave it. |
| R8 | nit | `CameraShake.cs:38` | The shake values are read once in `Awake`. Changing `ShakeConfig.asset` while playing does nothing until the scene loads again; the other F12 values work at once. This gets in the way of tuning. | Read the config when a shake starts. |
| R9 | nit | `ImpactConfigAssetTests.cs` | The code defaults equal the expected values, so the tests would stay green if a line were missing in an asset. The lines are there today (diff checked). | None needed. |
| R10 | nit | `Docs/Specs/F12-combat-impact.md:57` | "Changes to earlier specs" leaves out F08b (no screen shake; "a 5 unit dash takes 0.15 seconds"). | Add one line. |
| R11 | nit, found by the main session | `PlayerDash.cs:249` | A chained dash starts before `DashEffectsView` draws the last stretch of the one before. If one frame covers more than a unit there (about 30 fps or less), one afterimage can be missing. Not seen at 30 or 60 fps. | Leave it. |

**My decision (2026-12-26, "Fix all five"):** R1 (the picture jolts with the dash), R2, R5, R6 and R8 are fixed; the other nits stay as they are.

- R1: `ShakeMotion.CameraOffset` is the other way round, and `CameraShake` uses it.
- R2: `DashDragTests.DashEndingInsideABody_StopsAtTheSamePoint`.
- R5, R6: the comment and the tooltip say what happens now.
- R8: `CameraShake` reads the config at every kill.

**Review of the fixes (same reviewer, 2026-12-26):** all five are fixed; no blockers, no should-fix findings; no existing test changed. Three nits: no Edit Mode test covers the line in `CameraShake` that applies the direction (the Play Mode check in the log measured it on 17 kills); `ANewKill_StartsAgain_ButNeverAdds` restarts one shake while the game now makes a new one per kill (same result; the largest shake in the full run was 0.2000); one comment wrapped badly (tidied). Final run after that: "Verification PASSED: compile clean, 807/807 Edit Mode tests passed (46.2 s)." The verdict stays: Ready for human verification.

**Closed by the added checks:** the reviewer's should-fix findings about criteria 2, 6 and 12, the shot-only dash, touches during the slow part and the black bars.

**Dropped as false:** none.

### Coverage

| Criterion | Edit Mode tests | Play Mode (AI check) |
|---|---|---|
| 1 Resistance | `OneBody_TakesThreeTimesAsLongOverIt`, `FrameThatFindsTheKill_IsWorkedOutAgain`, `EdgeHit_HasAShorterStretch_OrNone` | Passed at 30, 60 and 144 fps |
| 2 Slow motion | the same rules | Passed |
| 3 Two bodies | `TwoOverlappingBodies_AreNotSlowerThanOne` | Passed at 30, 60 and 144 fps |
| 4 No kill, no drag | `NoBody_ChangesNothing` | Passed (miss, shot only) |
| 5 Safe to the end | none new | Passed |
| 6 Walking | `BodyDragTests` | Passed |
| 7 Shake | `ShakeTests` | Size and time passed; the direction is R1 |
| 8 HUD and aim steady | none | Passed (0.00 px, 0.0000 degrees) |
| 9 Shakes never add | `ANewKill_StartsAgain_ButNeverAdds`, `NeverLeavesTheDistance` | Passed |
| 10 Early click counts | `ClickInTheLastTenth_CountsAfterAKill`, `ClickCountsOnlyOnce` | Passed |
| 11 Other clicks do not | `ClickEarlierThanThat_IsForgotten`, `WithoutAKill_NothingIsRemembered` | Passed |
| 12 Config assets | `ImpactConfigAssetTests`, `FactorOne_ChangesNothing`, `TimeZero_NeverRemembers`, `DistanceZero_NeverMoves` | Passed |
| 13 Every frame rate | `SameTimeAndEnd_AtEveryFrameRate` | Passed at 30, 60 and 144 fps |
| 14 Nothing else changed | all 805 | A run to victory, Retry, defeat, Menu, pause; no Console errors. How flash, ring, sparks and sounds feel: for the developer |

## Human verification

2026-12-26, my words: "I tested it in Play Mode, keep the current values".

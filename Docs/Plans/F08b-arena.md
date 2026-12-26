# Plan: F08b Arena and effects

- **Status:** Reviewed
- **Approved:** 2026-12-25, "Approved" (my answer to: "Do you approve the F08b plan in `Docs/Plans/F08b-arena.md`, including these choices?")
- **Branch:** `feature/F08b-arena` (from `main` at `e320771`, the merge of pull request #7)
- **Spec:** `Docs/Specs/F08b-arena.md`

## Scope check

- Backlog: "F08b Arena and effects | Must | Arena background, pillars, walls, door, lanterns, warnings, dash trail and hit effects. Colliders and warning timing unchanged."
- HLD: "Dark stone, warm lanterns, masked hero with red scarf, red machines and cyan dash trails. Orange marks danger with clear shapes and motion."
- `Docs/ArtStyle.md`: assets 4, 8, 9, 10, 11 and 15, and the ink camera colour.
- "Out of scope" lists: one arena and the same three layouts stay as they are. No conflicts found.
- Official assignment: the background is generated and the props are code. Pillar crack patterns and dash afterimages are two kinds of code-made variants (two are required; F08d plans a third, random pitch).

## Decisions

**Mine, 2026-12-25 (interview):**

1. Floor: "Worn slabs".
2. Warnings: "Arrows in the lane", with an ink edge on the ring.
3. Dash: "Afterimages and slash": 5 copies, one per unit, 0.25 seconds each; an arc of 0.15 seconds on a hit.
4. Sparks: "Enemies 8, shots 4": up to 1.5 units, 0.3 seconds.
5. Lanterns: "8, evenly spread".

**Proposed by the AI, approved with this plan on 2026-12-25:**

6. **Details of the effects that my answers left open.** Afterimages start fully cyan (#2DE2E6). The arc is 1.5 units wide, appears once per dash and stays where the first hit happened. A shard is 0.25 units long for an enemy and 0.125 for a shot; the burst starts at a random angle.
7. **Lane and ring details.** The strip's fill keeps today's 30% opacity; arrows use the style's darker orange (#B6651C), edges and bar the full orange (#FF8A1F). The ring's orange part keeps its exact size; its ink edge is a second line behind it, 0.055 units wider on each side (the style's 7 px outline).
8. **Draw order.** New layers: floor -10, lantern glow -5, dash and hit effects -3. Everything that exists keeps its number, so warnings are always above the effects.
9. **Art on separate objects.** Walls, door and pillars keep their objects, scales and colliders and stop drawing. New objects without colliders show the art.
10. **`wall_tile.png` is 512 x 128 px, not 128 x 128:** four blocks with different cracks, so the wall does not repeat every unit.
11. **Mip maps on for every sprite in `Art/Sprites/`,** because all of them are drawn about 2.4 times smaller than their image and thin lines would look uneven. The table in `CLAUDE.md` changes to say so.
12. **The floor image is enlarged.** ChatGPT's images are smaller than 4096 x 2304 px. The AI crops the original to 16:9 and enlarges it. At 1080p the floor covers 1728 x 972 px, so a source at least 1500 px wide still looks sharp enough; I judge it in the preview.
13. **Two new events on `PlayerDash`** (dash started, target struck). The effects listen to them, and F08d can use them for sound. The dash itself does not change.

**Mine, during implementation (2026-12-25):**

14. **The lane fades and looks like danger, not a carpet.** My words: "adjustments while you continue to work on the feature, make the path indicator for the enemy not to be rectangle, as seen in the image. make it has a fade at the start so it doesnt appear as if it is out of a sudden which makes it look weird and buggy." Then: "by lane fade, i mean the start of it and the end of it. so infront of the enemy, it does not look like smoth transition , it looks like a carpet than a danger indicator. but also yes add the fade in/out for the danger indicator." This replaces the lane part of decision 7 (borders, darker arrows, solid bar): bold chevrons over the full width, soft at both ends, and the whole lane fades in and out. The AI chose the numbers: 2 units at the Charger, 0.75 at the wall, 0.15 seconds in and out. I still have to judge them in Play Mode.

Open `[?]`: none.

Not in this plan: my second request, "second is make the enemies know how to get to player if they are stuck at a pillar/obstacles, to be able to fix them selves with dashes so their next dashes can get to player." It changes how Chargers play, so it becomes its own item with its own spec.

## File list

12 images, all in `Assets/_Game/Art/Sprites/`:

| File | Size | How |
|---|---|---|
| `arena_background.png` | 4096 x 2304 px | generate (ChatGPT) |
| `wall_tile.png` | 512 x 128 px | code |
| `door.png` | 128 x 256 px | code |
| `pillar_1.png`, `pillar_2.png`, `pillar_3.png` | 256 x 256 px | code |
| `lantern.png` | 96 x 96 px | code |
| `lantern_glow.png` | 384 x 384 px | code |
| `warning_lane.png`, `warning_bar.png` | 128 x 128 px | code |
| `fx_slash.png` | 192 x 192 px | code |
| `fx_spark.png` | 32 x 16 px | code |

The afterimages need no file: they reuse `player_idle.png` with the flash material from F08a.

## Generation budget

2 images for the floor. 12 of 20 are used, so this makes 14. Corrections come from the shared reserve; 2 more are planned for the menu background in F08c.

## Tasks

Task 1 needs me at the image tool. Tasks 2 to 5 can be built meanwhile. Tasks 3 to 5 may go to one Opus subagent at high effort, my standing preference; the main session reads its diff and runs the verification itself.

### Task 1: The floor image

- **Criteria covered:** 1, 14 (part)
- **Tests first:** none (choosing an image)
- **Files:** `Docs/ArtStyle.md` (the prompt, and Prompt notes if it changes), `ArtSource/candidates/arena_background_c1.png` and `_c2.png`, `ArtSource/arena_background.png` (all saved by me)
- **Steps:**
  1. The AI saves the full prompt in `Docs/ArtStyle.md` and gives it to me ready to copy.
  2. I make two images in new chats with the anchor attached and save them unedited.
  3. The AI checks size, shape and colours, and shows both at game size with the hero, enemies, a shot, a lane and a ring on top.
  4. I choose one, or ask for one correction to the prompt.
  5. The AI makes the 4096 x 2304 px copy and says where it is.
- **Unity CLI steps:** none
- **Check:** the script reports 4096 x 2304 px, no transparent pixel, and no pixel closer to orange, crimson, cyan or amber than to slate, stone or ink. I confirm the choice.
- **Not in this task:** anything in Unity
- [x] Done (2026-12-25, my words: "Candidate 2")

### Task 2: The code-made images

- **Criteria covered:** 2-7, 9, 10 (the images)
- **Tests first:** none (images); their import settings are tested in Task 6
- **Files:** `Tools/AssetGen/arena.py` (reuses the palette and helpers of `actors.py`); 11 images in `Tools/AssetGen/output/`, which Git ignores
- **How:** flat colours from the palette, ink outlines of about 7 px, light from straight above. Only the lantern glow has a gradient. The wall and lane images join up when repeated.
- **Unity CLI steps:** none
- **Check:** the script reports sizes, colours and matching left and right edges on the repeated images. I see one arena preview at game size and accept it or ask for changes.
- **Not in this task:** anything in Unity
- [x] Done (2026-12-25, my words: "Accept all 11")

### Task 3: Warnings

- **Criteria covered:** 6, 7
- **Tests first:** new class `WarningViewTests`:
  - `Lane_RepeatsItsPattern_AndKeepsItsSize` (after `Show` with length 6.4, width 1 and fill 0.5: strip 6.4 x 1 and bar 3.2 x 1 through the renderer's tiled size, both at scale 1). Red because the view stretches the sprites by their scale.
  - `ChargerLane_IsTiled` (strip and bar on the Charger prefab use the Tiled draw mode, orders -2 and -1). Red because they use Simple.
  - `TurretRing_HasAnInkEdgeBehindIt` (a second line in ink, 0.055 units wider on each side, one order below; the orange line is #FF8A1F and still 0.1 wide). Red because there is no second line. Stub: a serialized `edge` field on `TurretRingView`.
  - `KillShockwavePrefabTests` stays as it is and must stay green.
- **Files:** `ChargerLaneView.cs`, `TurretRingView.cs` (also their "Placeholder (until F08)" comments), `WarningViewTests.cs`, `Charger.prefab`, `Turret.prefab`
- **Unity CLI steps:** `component set_field` for the draw mode, colours and references; `prefab save_contents` for the ring's edge object
- **Check:** `run-tests.ps1 -Manual` passes. AI check in Play Mode, with the lane image loaded in memory: the first arrow starts at the Charger and does not slide while the lane turns or changes length. This comes before I set import settings, because the image's pivot depends on it.
- **Not in this task:** `Charger.cs`, `Turret.cs`, any time or size
- [x] Done

### Task 4: Afterimages and slash

- **Criteria covered:** 8, 9, 11 (part)
- **Tests first:**
  - `AfterimageTrailTests` for the plain class `AfterimageTrail`: `FullDash_LeavesFive` (5 units: at 0, 1, 2, 3, 4), `ShortDash_LeavesOnePerStartedUnit` (2.4 units: 3), `BlockedDash_LeavesNone` (0 units), `BigFrameStep_SkipsNone` (0.4 to 3.2 units in one frame gives the three at 1, 2 and 3). Red because the stub always returns 0; `BlockedDash_LeavesNone` is green from the start and guards the zero case.
  - `DashEffectsConfigAssetTests`: `Asset_HasTheSpecValues` (spacing 1, afterimage 0.25 seconds in #2DE2E6, slash 0.15 seconds, all references set). Red because the asset does not exist.
- **Files:** in `Scripts/Combat/`: `AfterimageTrail.cs`, `DashEffectsConfig.cs`, `DashEffectsView.cs`, `FadingSpriteView.cs` (new; fades with the existing `DeathFadeTimer`), `PlayerDash.cs` (two events only); `Config/DashEffectsConfig.asset`; `Prefabs/Afterimage.prefab` and `SlashArc.prefab`; `Player.prefab` (one component); the two test classes
- **How:** `DashEffectsView` sits on the hero and listens to `PlayerDash`. Each frame of a dash it asks `AfterimageTrail` which copies are due and places them on the exact path points with the hero's rotation.
- **Unity CLI steps:** `asset create` for the config; `gameobject create`, `component add` and `prefab create` for the two prefabs, then the temporary objects are deleted; `component set_field` for the references
- **Check:** `run-tests.ps1 -Manual` passes. AI check in Play Mode: a dash started by script leaves 5 copies at the right places, gone after 0.25 seconds; one arc on a hit and none on a miss.
- **Not in this task:** dash speed, distance, hits or cooldown
- [x] Done

### Task 5: Hit sparks

- **Criteria covered:** 10, 11 (part)
- **Tests first:**
  - `SparkBurstTests` for the plain class `SparkBurst`: `Enemy_GetsEight_ShotGetsFour`, `Shards_FlyApartEvenly`, `Shards_ReachTheFullDistanceWhenTheTimeEnds` (1.5 units at 0.3 seconds), `Shards_FadeToNothing_ThenFinish`, `ZeroTimeOrCount_HasNoShards`. Red because the stub returns no shards; the last one is green from the start.
  - In `DeathFadeConfigAssetTests`: `Sparks_HaveTheSpecValues` (0.3 seconds, 1.5 units, 8 and 4, sizes 0.25 and 0.125, prefab set). Red because the fields are empty.
- **Files:** `SparkBurst.cs`, `HitSparksView.cs` (new, in `Scripts/Combat/`), `DeathFadeConfig.cs`, `DashTarget.cs` (creates the sparks where it already creates the ring), `DeathFadeConfig.asset`, `Prefabs/HitSparks.prefab`, the tests
- **Unity CLI steps:** as in Task 4
- **Check:** `run-tests.ps1 -Manual` passes. AI check in Play Mode: kill an enemy and a shot by script and count the shards; clear a wave with shots in the air and see none.
- **Not in this task:** flash, fade or ring values
- [x] Done

### Task 6: Into the game

- **Criteria covered:** 1-5, 11-15, and the images in 6, 9 and 10
- **Tests first:** new class `ArenaArtAssetTests`:
  - `Sprite_HasTheStyleGuideImportSettings` (one case per file: size, Sprite Single, 128 pixels per unit, Bilinear, uncompressed, alpha is transparency, mip maps, max size, Full Rect where it is repeated). Red because the files are not in `Assets` yet.
  - `Prefabs_ShowTheirSprites` (lane, bar, slash, spark: the right sprite, white tint). Red because they still use stand-ins.
  - `Pillar_HasThreePatterns_AtTheRightSize` (three different sprites, shown 2 x 2 units). Red because the pillar is one grey square.
  - `Arena_ShowsItsArt` (read from the scene file in a preview scene: floor 32 x 18 at order -10; four walls and the door at their collider's size; 8 lanterns at the listed places; no art object has a collider; camera colour ink). Red because none of it exists.
  - `Arena_KeepsItsColliders` (four walls, door and pillar: same place, scale and collider size). Green from the start: it guards criterion 15.
- **Files:** the 12 images (I copy them in and set their import settings by hand); `Scripts/Display/PillarLook.cs` (picks one of three sprites at random); `Pillar.prefab`, `Charger.prefab`, `SlashArc.prefab`, `HitSparks.prefab`, `Arena.unity`; `ArenaArtAssetTests.cs`; `Docs/AssetLog.md`; `Docs/ArtStyle.md` (exact names and sizes in rows 8, 10 and 15); one line in `CLAUDE.md` (decision 11)
- **Unity CLI steps:** I copy the files and set the import settings; the AI reports differences. Then `gameobject create`, `component add` and `component set_field` for an "Arena Art" object with the floor, four walls, door and 8 lanterns; the old renderers on walls, door and pillar are switched off; the camera colour is set; `scene save`. Then a Game view capture.
- **Check:** `run-tests.ps1 -Manual` passes with no names left under Intentional red tests. AI check in Play Mode: all art shows in layouts A, B and C, the hero stops at the walls and pillars where he did before, and the Console has no errors. The diffs show only the listed changes.
- **Not in this task:** HUD, menus, main menu scene, sound
- [x] Done

## Changes to the plan's files and steps

- Task 3 also has `Art/Shaders/LaneFade.shader` and `LaneFade.mat`, `Scripts/Enemies/WarningFade.cs`, `ChargerConfig.cs` and its asset (`Lane Fade Time`), and `WarningFadeTests.cs` (decision 14).
- `prefab save_contents` can't add an object, so the ring's edge, the three effect prefabs, `DashEffectsConfig.asset` and the references were made with `unity command script eval`: the Editor's own prefab functions wrote the files.
- `lantern_glow.png` is a half circle that each lantern turns towards the floor, so no light falls outside the arena.
- `Arena.unity` was saved again by the Editor during Task 3 (File > Save Project). The difference is unused text limits (`m_MaxSize`) and two display-only fields at 0. Task 6 saves this scene anyway.
- `SlashArc.prefab` and `HitSparks.prefab` had no picture until Task 6.

- Task 6: the floor has its own test, `Arena_ShowsItsFloor`, split from `Arena_ShowsItsArt`, so that only the floor waits for my image. The scene and prefab changes were made with `unity command script eval`, then `scene save`.
- Review fixes: new `MissingReferenceTests.cs`, three new test cases in `WarningViewTests.cs`, and changes to `ChargerLaneView.cs`, `ChargerConfig.cs`, `DashTarget.cs`, `DashEffectsView.cs`, `HitSparksView.cs`, `FadingSpriteView.cs`, `PillarLook.cs`, `DeathFadeConfig.cs`, `LaneFade.shader` and `Docs/ArtStyle.md`.

## Intentional red tests

None.

## Verification log

- Base check (2026-12-25, before any change), `run-tests.ps1 -Manual -Force`: "Verification PASSED: compile clean, 543/543 Edit Mode tests passed (26.7 s)."

- Task 3 red: "Verification FAILED: 4 of 547 Edit Mode tests fail." (`WarningViewTests`: `ChargerLane_IsTiled` for strip and bar, `Lane_RepeatsItsPattern_AndKeepsItsSize`, `TurretRing_HasAnInkEdgeBehindIt`)
- Task 3 red, first fade: "Verification FAILED: 6 of 550 Edit Mode tests fail." (`ChargerLane_FadesInAtTheCharger` for strip and bar, `ChargerLane_IsTiled` for strip and bar, `Lane_TellsTheFadeWhereItStarts`, `TurretRing_HasAnInkEdgeBehindIt`)
- Task 3 green, first fade: "Verification PASSED: compile clean, 550/550 Edit Mode tests passed (13.1 s)."
- Tasks 3 to 5 red, with my second lane request: "Verification FAILED: 20 of 570 Edit Mode tests fail." (`AfterimageTrailTests`: `BigFrameStep_SkipsNone`, `FullDash_LeavesFive`, `ShortDash_LeavesOnePerStartedUnit`; all 4 `DashEffectsConfigAssetTests`; `DeathFadeConfigAssetTests.Sparks_HaveTheSpecValues`; `SparkBurstTests`: `Enemy_GetsEight_ShotGetsFour`, `Shards_FadeToNothing_ThenFinish`, `Shards_FlyApartEvenly`, `Shards_ReachTheFullDistanceWhenTheTimeEnds`; all 4 `WarningFadeTests`; `WarningViewTests`: `ChargerLane_AppearsAndDisappearsIn015Seconds`, `ChargerLane_FadesAtBothEnds` for strip and bar, `Lane_TellsTheFadeWhereItStarts`). For the new request, the AI renamed its own uncommitted test `ChargerLane_FadesInAtTheCharger` to `ChargerLane_FadesAtBothEnds` and gave it the new numbers.
- Tasks 3 to 5, rules written, assets still missing: "Verification FAILED: 8 of 570 Edit Mode tests fail." (the 4 `DashEffectsConfigAssetTests`, `Sparks_HaveTheSpecValues`, `ChargerLane_AppearsAndDisappearsIn015Seconds`, `ChargerLane_FadesAtBothEnds` for strip and bar)
- Tasks 3 to 5 green: "Verification PASSED: compile clean, 570/570 Edit Mode tests passed (17.8 s)."
- AI check, Play Mode, with the new images loaded only in memory: lanes start softly at the Charger and end softly at walls and pillars; after the warning one was caught at 0.60 opacity where it had been. The pattern starts at the Charger's end at lengths 2, 2.4 and 3.7, so the images keep a centre pivot. A full dash moved 5.000 units and left 5 afterimages. A dash into a resting Charger showed 1 arc, 8 sparks, and 4 afterimages after 3.39 units, with the flash and ring still there. No Console errors or warnings.
- Shots cleared at the end of a wave are removed without `Kill()`, so by the code they give no sparks.

- Import settings of the 11 code-made sprites, read by the AI: all as in the spec, and every file is identical to the accepted one.
- Task 6 red: "Verification FAILED: 5 of 587 Edit Mode tests fail." (`ArenaArtAssetTests`: `Arena_ShowsItsArt`, `Arena_ShowsItsFloor`, `Pillar_HasThreePatterns_AtTheRightSize`, `Prefabs_ShowTheirSprites`, `Sprite_HasTheStyleGuideImportSettings` for the floor)
- Task 6 without the floor: "Verification FAILED: 3 of 587 Edit Mode tests fail." (`Arena_ShowsItsArt` and the two floor tests)
- Test changed with my approval ("Allow 0.0001"): the wall scale check in `Arena_ShowsItsArt` allows a difference of up to 0.0001, because Unity reports 1.00000024 for a wall turned by 90 degrees. After it: "Verification FAILED: 2 of 587 Edit Mode tests fail." (the two floor tests under Intentional red tests)
- AI check of what `Arena_ShowsItsArt` covers, by a read-only script: 4 walls, door, 8 lanterns and 8 glows have the listed places, sizes, orders and white tint, no collider; the 5 old blocks are off; the camera is #0D0F16.
- AI check of `Arena.unity` against the committed file, object by object: nothing removed; besides the new art only the 5 old renderers, the camera colour, the unused `m_MaxSize` values and two display-only fields differ.
- AI check, Play Mode: layouts A, B and C show the art with mixed crack patterns. From the start place the dash would stop after 8.495 units up and down and 0.995 to the left, which is at the walls' colliders. The Turret's ring shows with its ink edge on. A destroyed shot gives 4 sparks, and they stand still while game time is stopped. No Console errors or warnings.
- Floor: the AI measured both candidates (1672 x 941 px, no transparent pixel, no loud colour). I chose candidate 2. The import settings I set are all as in the spec, max size 4096.
- Task 6 green, with the floor: "Verification PASSED: compile clean, 587/587 Edit Mode tests passed (13.9 s)."
- AI check, Play Mode, finished arena: lanes in wave 1; a dash through a Charger with 5 afterimages, 1 arc and 8 sparks; wave 3 with two rings and two lanes; a run to Victory and one to Defeat, both ending panels shown. To get there quickly a script destroyed the enemies and took the hearts, so this was not a normal playthrough. No Console errors or warnings.
- Review fixes red: "Verification FAILED: 14 of 603 Edit Mode tests fail." (`MissingReferenceTests`: 12 of its 13 cases; `WarningViewTests.Lane_StartsAtTheChargersEdge_WhateverItsSize`: both cases). Two new cases were green from the start, because they guard behaviour that was already right: `DashEffects_NameTheMissingConfig` and `Lane_StaysInPlaceWhenTheWarningEnds_SoItCanFadeOut`.
- Review fixes green: "Verification PASSED: compile clean, 603/603 Edit Mode tests passed (15.4 s)." Again after two stricter checks in `MissingReferenceTests`: "Verification PASSED: compile clean, 603/603 Edit Mode tests passed (14.8 s)."
- AI check, Play Mode, review fixes (references removed in memory only): a normal lane still starts 0.5 units from the Charger's centre; without its config a lane is fully shown 3 frames after the warning starts; without the afterimage prefab a dash still destroys the Charger and shows 1 arc. No Console errors or warnings.

## Files outside the plan

- `Docs/DevLog.md`: the session entry (standing rule).

## Review

2026-12-25, one independent reviewer (Claude Opus subagent, given only the spec, plan, `CLAUDE.md`, checklist and the change). The main session checked every finding against the code. Nothing was committed yet, so the working tree was reviewed.

**Verification:** "Verification PASSED: compile clean, 587/587 Edit Mode tests passed (13.9 s). (Recorded 2026-12-25T22:50:05 for exactly these files.)" No intentional red tests are left.

**Verdict: Ready for human verification**, after the fixes below. The first verdict was "Changes needed": 1 blocker (finding 1), 0 should-fix, 7 nits. The blocker could not show in the game as it was set up, because every reference is assigned.

**Extra AI checks in Play Mode during the review** (memory only, no project file changed, no Console errors or warnings). They cover edge cases from the spec that had no recorded check:

- A Charger destroyed during its warning: 0.07 seconds later the lane was still drawn in the same place, at 0.53 opacity. The same when the hero was defeated during a warning.
- One dash through two Chargers: both destroyed, 1 arc.
- Time stopped for 0.6 seconds (`Time.timeScale = 0`, not through the pause menu): the opacities of 5 afterimages and the arc did not change.
- Arena scene loaded again right after that (not through the Retry button): 0 effects left.

**Findings**

| # | Severity | Where | Finding and evidence | Suggested fix |
|---|---|---|---|---|
| 1 | blocker | `ChargerLaneView.cs:40-46,73`, `DashTarget.cs` (`SpawnSparks`, `Awake`), `DashEffectsView.cs:24-28`, `HitSparksView.cs:36`, `PillarLook.cs:18` | The spec says that with a missing sprite, prefab or config "the dash, kill or warning still works; the Console shows an error naming the missing field". (a) Without its config the lane switches itself off, so a Charger would attack with no warning. (b) A missing Sparks Prefab gives no error. (c) One missing dash effect prefab also turns off the other effect, and the error does not say which one is missing. (d) Missing sprites and empty pillar slots give no error | Lane: report the config and keep drawing, without the fade. Report each missing field by name and skip only that effect. Tests first |
| 2 | nit | `WarningViewTests.cs:96` | `ChargerLane_AppearsAndDisappearsIn015Seconds` only checks that the config says 0.15. It would still pass if `Hide()` switched the lane off at once | Add a test that the lane is still drawn right after `Hide()` |
| 3 | nit | `LaneFade.mat:34` | `_FadeStart: 0.5` repeats the Charger's radius, which the code already has (`Charger.cs:313` passes `enemy.Radius * 2f`). With another radius the lane would no longer start at the Charger's edge | Set it from the lane's width in code |
| 4 | nit | `LaneFade.mat:32-33` | The 2 and 0.75 unit fades are in the material, while the 0.15 second fade is in `ChargerConfig` | Say in the config's tooltip where the other two are |
| 5 | nit | `ChargerLaneView.cs:57,84` | During a warning the lane is placed twice per frame: in `Show` and again in `Update` | Draw in `Update` only while the lane fades in or out |
| 6 | nit | `HitSparksView.cs:38-44` | Each destroyed enemy creates 7 extra objects at once, with no reason written down and no measurement | Write down why that is fine, or measure it |
| 7 | nit | `Docs/ArtStyle.md:51` | Says "Wall tiles: 128 x 128 px"; the file is 512 x 128 px | Correct the line |
| 8 | nit | `ChargerLaneView.cs:10`, `DeathFadeConfig.cs:6` | Two comment lines are far longer than the lines around them | Wrap them |

**Changed after checking**

- Finding 1 was a should-fix. Raised, because the checklist calls behaviour against the spec a blocker.
- Finding 2 was a should-fix about spec edge cases without a test or a recorded check. Lowered, because the AI checks above now cover them, except for missing references (finding 1). "One arc per dash" still has no automated test.
- Nothing was dropped: every finding was confirmed in the code.

**Fixes** (2026-12-25, my choice: "Fix the six"): findings 1, 2, 3, 4, 7 and 8 are fixed, tests first. Findings 5 and 6 stay as they are, by my choice.

**Second review, changed parts only** (a fresh Claude Opus subagent): all six are resolved, no change in behaviour while every reference is assigned, 2 nits about tests.

- `MissingReferenceTests.cs`: the lane tests did not check that the lane keeps running. Fixed: they check it now.
- `WarningViewTests.cs:49`: checks the material's `_FadeStart`, which the code now sets itself, so the check is no longer needed. Open: removing a check from an existing test needs my approval, and leaving it does no harm.

"Verification PASSED: compile clean, 603/603 Edit Mode tests passed (14.8 s)."

**Coverage**

| Criterion | Covered by | For me in Play Mode |
|---|---|---|
| 1 Floor | `Arena_ShowsItsFloor`; AI check: near the palette everywhere, no loud colour | Look |
| 2 Walls | `Arena_ShowsItsArt`, `Arena_KeepsItsColliders`; AI check of the stops at the walls | Look and feel |
| 3 Door | The same two tests | Look |
| 4 Pillars | `Pillar_HasThreePatterns_AtTheRightSize`; AI check in all three layouts | The hero stops at the visible edge |
| 5 Lanterns | `Arena_ShowsItsArt`; AI captures | Never mistaken for a warning |
| 6 Lane | `WarningViewTests`, `WarningFadeTests`; AI checks | Whether the fades feel right |
| 7 Ring | `TurretRing_HasAnInkEdgeBehindIt`; AI captures | Closes as before |
| 8 Afterimages | `AfterimageTrailTests`; AI check: 5 over 5 units | Look, and a dash into a wall |
| 9 Slash | `DashEffectsConfigAssetTests`; AI checks: 1 arc, also with two hits | Look |
| 10 Sparks | `SparkBurstTests`, `Sparks_HaveTheSpecValues`; AI checks: 8 and 4 | Look |
| 11 Warnings on top | `Effects_AreUnderTheWarnings_AndHitNothing` | Readable in wave 3 |
| 12 Ink outside the walls | AI captures | Look |
| 13 Import settings | 12 test cases; AI check | A look in the Inspector |
| 14 Origins | AI check: every art file has a log line; the floor's original is identical to candidate 2 | That the prompt is what I pasted |
| 15 Nothing else changed | `Arena_KeepsItsColliders`, config tests, 603/603; AI run to both endings by script | A full run to victory and to defeat |

## Human verification

2026-12-25, in my words, after the AI gave me a Play Mode checklist (lane, ring, dash, pause and Retry, pillars and walls, wave 3, and a run to victory and to defeat): "works great. except when they are stuck at a pillar/wall, they dont know how to get unstuck"

2026-12-26, my own words, given in chat later: "I manually tested the arena visuals, attack warnings, combat effects and gameplay, checking for errors and unintended behaviour."

The stuck Chargers are the behaviour from F04, which F08b does not change. They become their own item (see "Not in this plan" above).

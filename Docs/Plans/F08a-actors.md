# Plan: F08a Actors

- **Status:** Reviewed
- **Approved:** 2026-12-25, "Approved" (my answer to: "Do you approve the F08a plan in `Docs/Plans/F08a-actors.md`, including these four choices?")
- **Branch:** `feature/F08a-actors` (from `main` at `3466c2e`, the merge of pull request #6)
- **Spec:** `Docs/Specs/F08a-actors.md`

## Scope check

- Backlog: "F08a Actors | Must | Player (the anchor), Charger, Turret, projectile, dash-ready gem and a white kill flash that works on coloured sprites."
- HLD: F08 "Integrate a minimal set by Lesson 12", and "Dark stone, warm lanterns, masked hero with red scarf, red machines and cyan dash trails."
- `Docs/ArtStyle.md`: assets 1, 2, 3, 6, 7 and 14.
- "Out of scope" lists: F09 left the flash material to F08, so it belongs here. No conflicts found.

**Official assignment** (`Home Assignment 04 - Generative Assets.docx`, provided on 2026-12-25). The AI compared it with the approved art direction:

| Assignment | Our plan |
|---|---|
| Generate "the player, the enemies, key items and the backgrounds of each scene" | Matches: hero, Charger, Turret, and one background for each of the two scenes. The game has no key items |
| Props and simple assets by code | Matches: pillars, walls, gem and shot are made by code |
| One gameplay track with a licence to publish, or a CC0 pack; menu track optional | Matches (F08d, after the rights check) |
| A sound for every player action and key event; jingles as code; at least two kinds of variants; Credits from the asset log | Matches (F08b-F08d) |
| "The agent checks the result against your style guide and the anchor" | Task 1 and Task 4 |
| "Turn off training on your prompts and uploads where the tool allows it" | **New:** step 1 of Task 1 |
| "on free plans" | **To note:** I use ChatGPT Plus. The planned 12 images (cap 20) stay within the "few dozen" the assignment describes |

## Decisions

**Mine, 2026-12-25 (interview):**

1. Charger: "Armoured ram machine".
2. Turret: "Octagon with core".
3. Dash gem: "On the mask", with today's size. Changed on 2026-12-25 after seeing it on the chosen hero ("Use the forehead"): it moves from 0.375 to 0.19 units from the centre, because the old place covered the mask's eyes.
4. Shot: "Outlined orb".

**Proposed by the AI, approved with this plan on 2026-12-25:**

5. The flash swaps the sprite's material while the flash runs. The material's shader draws the sprite's shape in the renderer's colour, so the existing timing and Flash Colour keep working. The material is a new field in `DeathFadeConfig`; no existing value changes.
6. Mip maps are on for all five sprites, not only the characters: the shot is drawn about 6 times smaller than its image, and the gem more than 2 times, so they would shimmer without them. The line in `CLAUDE.md` changes to say so.
7. One helper script, `Tools/AssetGen/actors.py` (Python, outside `Assets`), draws the gem and the shot, makes the 192 px copies and the 54 px comparison, and measures them. Its results go to `Tools/AssetGen/output/`, which Git ignores. It is not an import pipeline.
8. The solid body in a 192 px copy measures 128 px across, plus or minus 4 px, and is centred within 2 px. The AI scales and shifts the copy to meet this; it does not repaint anything.
9. Off-palette colours in a generated image are measured and shown to me. I decide whether to accept the image or correct the prompt.

## Generation budget

8 images: 4 candidates for the anchor, 2 for the Charger, 2 for the Turret. Corrections come from the shared reserve of 8 (cap 20 for the whole game). Before each batch the AI says how many are used.

## Tasks

Tasks 1 and 4 need me at the image tool. Tasks 2 and 3 can be built while I generate. Code and integration (Tasks 2, 3 and 5) may go to one Opus subagent at high effort, my standing preference; the main session reviews its diff and runs the verification itself.

### Task 1: The anchor

- **Criteria covered:** 1, 11, 13 (part)
- **Tests first:** none (choosing an image)
- **Files:** `ArtSource/candidates/player_idle_c1.png` to `_c4.png` and `ArtSource/player_idle.png` (all saved by me), `Tools/AssetGen/actors.py`, `.gitignore` (one line for the output folder), `Docs/ArtStyle.md` (Prompt notes, and the Charger and Turret prompts for Task 4)
- **Steps:**
  1. I turn off training on my chats in ChatGPT (Settings, Data controls), and tell the AI, which records it in `Docs/AssetLog.md`.
  2. I paste the saved anchor prompt into four new chats, with nothing attached, and save the four files unedited.
  3. The AI checks each file: size, real transparency, body and trim limits, share of colours near the palette, direction. It shows all four at full size and at 54 px on slate.
  4. I choose one, or ask for one correction to the prompt.
  5. The AI makes the 192 x 192 px copy and says where it is.
- **Unity CLI steps:** none
- **Check:** the script reports 192 x 192 px, a transparent border of at least 4 px, body 128 px plus or minus 4 px, facing right; I confirm the choice.
- **Not in this task:** anything in Unity
- [x] Done

### Task 2: White flash for coloured sprites

- **Criteria covered:** 7, 8
- **Tests first:** in `DeathFadeConfigAssetTests`: `FlashMaterial_IsSet_AndUsesTheSpriteFlashShader` (the config's Flash Material is not null, its shader is `Dashblade/Sprite Flash`, and the shader has no compile errors). Red because the stub returns null. Stub: `DeathFadeConfig.FlashMaterial` (`Material`), returning null. The timing is already covered by `KillFlashTimelineTests`, which do not change.
- **Files:** `Assets/_Game/Art/Shaders/SpriteFlash.shader` and `SpriteFlash.mat` (new), `DeathFadeConfig.cs`, `DashTarget.cs`, `DeathFadeConfigAssetTests.cs`, `DeathFadeConfig.asset`
- **How:** the shader follows URP's own `Sprite-Unlit-Default` from the installed package: same inputs, blending and sprite colour, but the output is the sprite colour's RGB with the texture's alpha. `DashTarget` remembers the sprite's material in `Awake`, uses the flash material only while `KillFlashTimeline.IsFlashing` is true and then puts the original back. A missing material logs an error and the enemy still fades.
- **Unity CLI steps:** `asset create_folder` for `Assets/_Game/Art/Shaders`; `asset create` for the material; `material set_properties` for its shader; `component set_field` for `flashMaterial` on `DeathFadeConfig.asset`
- **Check:** `run-tests.ps1 -Manual` passes. AI check in Play Mode: kill an enemy, capture during the flash; every visible pixel of it is white.
- **Not in this task:** the shockwave ring, any timing or colour value
- [x] Done

### Task 3: Gem and shot images

- **Criteria covered:** 2, 6 (the images)
- **Tests first:** none (images); their import settings are tested in Task 5
- **Files:** `Tools/AssetGen/actors.py`; results `player_gem.png` (32 x 32 px) and `projectile.png` (128 x 128 px)
- **How:** the gem is a white square-cut gem with an ink outline of 4 px, so the tint gives exact cyan or stone. The shot is a circle that fills the whole image: orange #FF8A1F, lighter centre #FC9D43, ink outline of 12 px (about 2 px on screen).
- **Unity CLI steps:** none
- **Check:** the script reports the sizes and that only the listed colours are used (apart from smoothed edges); I see both at game size on slate.
- **Not in this task:** the warnings and effects of F08b
- [x] Done. I accepted both images on 2026-12-25 ("Accept both"); they go into the game in Task 5

### Task 4: Charger and Turret

- **Criteria covered:** 4, 5, 11, 13 (part)
- **Tests first:** none (choosing images)
- **Files:** `ArtSource/candidates/enemy_charger_c1.png` to `_c4.png`, `enemy_turret_c1.png` to `_c4.png`, `ArtSource/enemy_charger.png`, `ArtSource/enemy_turret.png` (all saved by me), `Docs/ArtStyle.md` (Prompt notes)
- **Steps:** as Task 1, with 2 candidates each and the chosen anchor attached. The AI saves both prompts in `Docs/ArtStyle.md` before I use them, and compares each result with the anchor side by side.
- **Unity CLI steps:** none
- **Check:** the same measurements; the Charger points up; the Turret looks the same when turned by 45 degrees; both told apart at 54 px. I confirm the choices.
- **Not in this task:** anything in Unity
- [x] Done

### Task 5: Into the game

- **Criteria covered:** 1-6, 8, 9, 12, 13, 14
- **Tests first:** new class `ActorArtAssetTests`:
  - `Sprite_HasTheStyleGuideImportSettings` (one case per file: size, Sprite Single, 128 pixels per unit, Bilinear, uncompressed, alpha is transparency, mip maps, max size 2048). Red because the files are not in `Assets` yet.
  - `Prefab_ShowsItsSprite_WithoutTint` (Player, Charger, Turret, Projectile: the right sprite, colour white). Red because the prefabs use Unity's shapes and tints.
  - `DashGem_IsCyanWhenReady_AndStoneWhenNot` (gem sprite, both colours, scale 1, position (0.19, 0)). Red because the colours are red and grey, the scale is 0.25 and the position is (0.375, 0).
  - `Prefab_KeepsItsColliderAndScale` (radius 0.5; root scale 1, and 0.4 for the shot). Green from the start: it guards criterion 14 while the prefabs change.
- **Files:** `Assets/_Game/Art/Sprites/` with `player_idle.png`, `enemy_charger.png`, `enemy_turret.png`, `player_gem.png`, `projectile.png` (I copy them in and set their import settings); `Player.prefab`, `Charger.prefab`, `Turret.prefab`, `Projectile.prefab`; `ActorArtAssetTests.cs`; comments, tooltips and default colours in `DashReadyIndicator.cs` and `PlayerHealth.cs`; `Docs/AssetLog.md`; one line in `CLAUDE.md` (decision 6)
- **Unity CLI steps:** I copy the files and set the import settings by hand; the AI reports differences. Then `prefab save_contents` or `component set_field` for: each body's sprite and a white colour; the nose's sprite, scale 1 and position (0.19, 0); the indicator's two colours. Then a Game view capture.
- **Check:** `run-tests.ps1 -Manual` passes with no names left under Intentional red tests. AI check in Play Mode: all sprites show, the gem changes colour, the Console has no errors. The prefab diffs show only the listed fields.
- **Not in this task:** arena objects, scenes, HUD
- [x] Done

## Intentional red tests

None.

## Verification log

- Base check (2026-12-25, before any change), `run-tests.ps1 -Manual -Force`: "Verification PASSED: compile clean, 528/528 Edit Mode tests passed (12.7 s)."
- Task 2, red: "Verification FAILED: 1 of 529 Edit Mode tests fail." The failing test was `DeathFadeConfigAssetTests.FlashMaterial_IsSet_AndUsesTheSpriteFlashShader` ("Flash Material is empty"), declared as intentionally red.
- Task 2, green: "Verification PASSED: compile clean, 529/529 Edit Mode tests passed (12.5 s)." Again after a formatting fix: "Verification PASSED: compile clean, 529/529 Edit Mode tests passed (13 s)."
- Task 2, AI check in Play Mode (Arena): a Charger was given a six-colour test picture in memory and killed. During the flash all 1,789 pixels measured inside its body were pure white (#FFFFFF). In slow motion the flash material stayed on for the flash, then the enemy's own material came back, it faded out, and it was removed. No Console errors or warnings. Play Mode was stopped and no scene changed. Checked only on a Charger; the Turret uses the same component and config.
- Task 3, AI check: `player_gem.png` is 32 x 32 px and `projectile.png` 128 x 128 px, with only the listed colours apart from smoothed edges. The first gem, a diamond, showed too little colour at 14 px, so it became a square-cut gem with the same size and outline (464 instead of 180 fully coloured pixels).
- Task 1, AI check of the four anchor candidates (1254 x 1254 px each, real transparency, all facing right, no orange found). 4 of 20 images used. "Reach" is the distance from the body's centre with the body at 128 px; the limit is 92 px. "Colours" is the share within 25 RGB steps of the palette or its tones.

  | Candidate | Scarf reach | Mask reach | Colours | Notes |
  |---|---|---|---|---|
  | c1 | 91 | 99, over | 85% | Mask tilted, one horn only |
  | c2 | 96, over | 85 | 93% | Most even shading and mask; fits with the body at 124 px (inside the tolerance of 4 px) |
  | c3 | 91 | 89 | 98% | Fits as it is; the mask's horns are uneven |
  | c4 | 89 | 93, over | 82% | Half of the mask is shaded, so the light looks like it comes from one side; ragged cloak edge |

  On all four, the dash gem at its planned place covers the mask's cyan eyes.
- Task 1: I chose candidate 2 as the anchor on 2026-12-25 ("Candidate 2"). The AI made the copy `Tools/AssetGen/output/player_idle.png` with `actors.py fit ... 124 2`: 192 x 192 px, body 124 px, 2 px right of the centre, reach left 92, right 82, up 70, down 70 px, colours 89% near the palette (the smaller size mixes neighbouring colours at the edges). Nothing repainted.
- Task 4, AI check of the four enemy candidates (1254 x 1254 px each, real transparency, no orange found, line and shading match the anchor by eye). 8 of 20 images used.

  | Candidate | Colours | Cyan | Fit | Notes |
  |---|---|---|---|---|
  | Charger c1 | 84% | 0.5% | 134 x 184 px | Points up; clean crimson wedge; cyan eyes the prompt did not ask for |
  | Charger c2 | 83% | 0.6% | 127 x 184 px | Points up; busier, with ivory side plates; the same cyan eyes |
  | Turret c1 | 94% | 1.8% | 128 px across | Eight equal parts, no barrel; the vents are lit cyan, but the prompt says dark |
  | Turret c2 | 96% | 1.8% | 128 px across | As c1, with a more uneven rim |

  - Cyan is reserved for the dash and selected buttons (`Docs/ArtStyle.md`, palette). I chose to correct both prompts on 2026-12-25 ("Correct both prompts"): two new images of each, 12 of 20 in all. The changed words are in Prompt notes.
  - The size rule for round bodies does not suit the Charger's wedge. At the largest size that fits the canvas (184 px long, centred), it reaches 28 px (0.22 units) past the collision circle at the point and at the tail, and covers 66% (c1) or 67% (c2) of the circle. To settle when its copy is made.
  - Turned by 45 degrees the Turret shows the same parts in the same places, but not pixel for pixel (about a quarter of its pixels change clearly). It never turns in the game.
- Task 4, AI check of the four corrected images (1254 x 1254 px each, real transparency, no cyan and no orange found). 12 of 20 images used.

  | Candidate | Colours | Notes |
  |---|---|---|
  | Charger c3 | 85% | Clean crimson wedge, the same design as c1 without the eyes |
  | Charger c4 | 87% | Ivory side plates, a little busier |
  | Turret c3 | 96% | Dark vents, eight equal parts; the slimmer rim shows more crimson |
  | Turret c4 | 96% | Almost the same as c3, with a heavier rim |

  Charger c3 at three lengths, centred on the collider. "Fins" is how far their corners reach past the collision circle:

  | Length | Width | Point past the circle | Fins past the circle | Circle covered |
  |---|---|---|---|---|
  | 184 px | 130 px | 0.22 units | 0.35 units | 64% |
  | 160 px | 113 px | 0.13 units | 0.24 units | 56% |
  | 144 px | 102 px | 0.06 units | 0.17 units | 50% |
- Task 4: I accepted Charger c3 at 160 px and Turret c3 on 2026-12-25 ("Accept both"). Copies made with `actors.py fit-outer` in `Tools/AssetGen/output/`: `enemy_charger.png` 192 x 192 px, shape 114 x 160 px; `enemy_turret.png` 192 x 192 px, shape 128 x 128 px. Scaled and shifted only. The Charger is measured by its length, not by the 128 px body of decision 8.
- Task 5, red: "Verification FAILED: 10 of 543 Edit Mode tests fail." The ten are listed under Intentional red tests: the sprites are not in `Assets`, and the prefabs still have the old colours. The four `Prefab_KeepsItsColliderAndScale` cases pass from the start, as planned.
- Task 5, files: I saved my picks in `ArtSource/`, copied the five sprites into `Assets/_Game/Art/Sprites/` and set their import settings. AI check: all eight files are identical to their sources, and all five import settings match the table in `CLAUDE.md`.
- Task 5, green: "Verification PASSED: compile clean, 543/543 Edit Mode tests passed (12.7 s)."
- Task 5, AI check in Play Mode (Arena, wave 1, with a Turret added in memory, true size 54 px per unit): the hero, Chargers, Turret and shot show their sprites; each Charger points along its lane; the shot is 0.4 units wide. A killed Charger and Turret turned fully white, outline included, with no coloured pixel left; a destroyed shot kept its own colours; all three were gone afterwards. The gem went from #2DE2E6 to #5A6480 when a dash started. No Console errors or warnings in two runs. The dash and the kills were started by a script, not by mouse. Play Mode stopped, no scene changed.
- Prefab diffs: only the sprites, tints, gem position and scale, indicator colours, and the sprite size that Unity stores by itself.

Criteria that need my eyes in Play Mode: 1-11 and 14; criterion 12 in the Inspector.

## Files outside the plan

- `Docs/DevLog.md`: the record of this session, including the last push and the merge of pull request #6.
- `Assets/_Game/Scripts/Enemies/Charger.cs`: one tooltip said "The triangle"; it now says "The body picture". No behaviour changed.
- From the review (finding 5), words only in comments, tooltips and one error text: `HealthConfig.cs`, `HeartsRules.cs`, `ProtectionBlink.cs`, `ChargerLaneAim.cs`, `PlayerAim.cs`, `KillShockwaveView.cs`.

## Review

2026-12-25, one independent reviewer (Claude Opus subagent, given only the spec, plan, `CLAUDE.md`, checklist and the change). The main session checked every finding against the code. Nothing was committed yet, so the working tree was reviewed.

**Verification:** "Verification PASSED: compile clean, 543/543 Edit Mode tests passed (12.7 s). (Recorded 2026-12-25T21:14:14 for exactly these files.)" No intentional red tests are left.

**Verdict: Ready for human verification.** 0 blockers, 1 should-fix (my decision, see 1), 8 nits.

**Extra AI checks in Play Mode during the review** (memory only, no file or scene changed):

- Missing flash material: a Charger with a copy of the config without the material was still killed and removed, and the Console showed "The DeathFadeConfig of DashTarget on 'ReviewCharger' has no Flash Material assigned."
- Blink and defeat: after a hit the body switched between 0.5 and 1.0 opacity about every 0.1 seconds for 0.75 seconds, while the gem stayed solid. On the last heart, body and gem faded together over 0.3 seconds. No Console errors.

**Findings**

| # | Severity | Where | Finding and evidence | Suggested fix |
|---|---|---|---|---|
| 1 | should-fix | `Docs/DevLog.md:744` | My quoted prompt contains a full personal path (`C:\Users\...`), and the checklist forbids those in docs. But `CLAUDE.md` says to quote my prompts exactly, so I decide | Shorten the path to `[...]` and mark it as shortened |
| 2 | nit | `Docs/Specs/F08a-actors.md`, edge cases | The Charger's round collider is wider than its wedge: at the centre about 0.26 units on each side. Not new: the old triangle covered 54% of the collider (0.17 units on each side at the centre), the new art covers 56%. The spec does not mention it | Add it to the edge cases; test a Charger passing close by |
| 3 | nit | `projectile.png` | The ink outline hardly shows on today's dark floor: 18 px look orange, the collider is 21.6 px wide | Judge by eye; the lighter floor in F08b should help |
| 4 | nit | `player_idle.png` | The hero's eyes stay cyan when the dash is not ready, while cyan means "dash" | Judge by eye with criterion 10; if fine, note the exception in `ArtStyle.md` |
| 5 | nit | `HealthConfig.cs:16,20`, `HeartsRules.cs:154`, `ProtectionBlink.cs:6`, `PlayerHealth.cs:94`, `ChargerLaneAim.cs:6`, `PlayerAim.cs:8,62`, `KillShockwaveView.cs:6` | Comments, tooltips and one error text still say circle, nose, triangle, or "Placeholder ... until F08" for the ring we keep | Change the words only |
| 6 | nit | `SpriteFlash.shader:2-3` | The comment says "the same inputs, blending and vertex code", but the material tint, ZWrite option and debug variant were left out | Correct the comment |
| 7 | nit | `Tools/AssetGen/actors.py:1` | The script also needs SciPy (line 101), but the header names only Pillow and NumPy | Name SciPy |
| 8 | nit | This plan, Task 4 | The file list misses the `_c3` and `_c4` images | Add them |
| 9 | nit | `DashTarget.cs:154` | No automated test covers the material swap itself; only the AI's Play Mode checks do | Optional: a small pure method with a test |

**Changed or dropped after checking**

- Finding 2 was a should-fix. Lowered, because the gap existed before, colliders must not change (criterion 14), and I accepted the 160 px size.
- Finding 9 was a should-fix because the missing-material edge case had no recorded check. It has one now.
- Dropped: "No subagents" in the Dev Log being out of date. It was true until this review and is updated with it.

**Fixes** (2026-12-25, my choice: "Fix those six"): findings 1, 2, 5, 6, 7 and 8 are fixed. The main session read the changed lines: only comments, tooltips, one error text and documents changed, no logic, so no second independent review was run. "Verification PASSED: compile clean, 543/543 Edit Mode tests passed (25 s)." Findings 3 and 4 wait for my Play Mode check; 9 stays open as optional.

**Coverage**

| Criterion | Covered by | For me in Play Mode |
|---|---|---|
| 1 Hero | Sprite and collider tests; AI check | Mask follows the cursor |
| 2 Gem | `DashGem_IsCyanWhenReady_AndStoneWhenNot`, `DashRulesTests`; AI check at dash start | Cyan again after 1 second or after a kill |
| 3 Blink | `ProtectionBlinkTests`; AI check | Look and feel |
| 4 Charger | Sprite test; AI check: points along its lane | Runs the way it points |
| 5 Turret | Sprite test; AI check: sprite shows | Never turns; ring closes onto its body |
| 6 Shot | Sprite, collider and scale tests; AI check of its width | The moment it hits |
| 7 White flash | Material test, `KillFlashTimelineTests`; AI check on both enemies | In a real dash |
| 8 Shot does not flash | `KillFlashTimelineTests`; AI check | By eye |
| 9 Fades | `DeathFadeTimerTests`; AI check of the defeat fade | Enemies fading in with the new art |
| 10 Readable | Nothing automatic can | Whole criterion, in wave 3 |
| 11 One look | My choices from the side-by-side sheets | Final judgement |
| 12 Import settings | 5 test cases; AI check | A look in the Inspector |
| 13 Origins | AI check: log lines, identical originals | That the prompts are what I pasted |
| 14 Nothing else changed | Collider and scale tests, config tests, 543/543 | A full run to victory and to defeat |

## Human verification

2026-12-25, in my words, after the AI gave me a Play Mode checklist (hero, gem, hits, Charger, Turret, shots, kills, wave 3, and a run to victory and to defeat): "Done, tested, everything is as intended."

Review findings 3 (the shot's outline) and 4 (the hero's cyan eyes) were on that checklist, so they stay as they are.

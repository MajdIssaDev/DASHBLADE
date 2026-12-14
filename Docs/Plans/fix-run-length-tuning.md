# Plan: fix run-length tuning (under F05)

- **Status:** Human-verified, completed (2026-12-14)
- **Approved:** 2026-12-13, "Approved" (the two [?] stay open for Task 4, now Task 7)
- **Amendment approved:** 2026-12-14, "Approved"
- **Branch:** `fix/run-length-tuning` (from `main` at `f1ad871`)
- **Spec:** `Docs/Specs/fix-run-length-tuning.md`

## Scope check

- Source: Backlog F05 "Target approximately 3–5 minutes, to be tested rather than promised" (`Docs/Backlog.md:20`); `Docs/Backlog.md:49` "The 3–5-minute run length remains an untested target"; HLD F05 "Target 3–5 minutes, to be tested" (`Docs/HLD.md:30`); F05 spec edge case "Run length: the 3–5 minute target is not promised by this spec; it is measured and tuned through the config assets afterwards". The Session 3 order I approved: "F09 Dash Impact Polish first, followed by run-length tuning toward 3–5 minutes."
- Out-of-scope lists checked: no extra waves (Backlog Won't: "extra … enemy types or waves"; F05 out of scope "More waves"), no new or random enemy positions, no scaling enemy counts, no on-screen timer. Groups reuse each wave's fixed F05 enemies and positions, so the three waves and their contents stay as F05 fixes them.
- Conflicts found: none with a scope list. One knock-on effect, decided below: F05 criteria 7, 9, 10 and 11 ("clearing a wave starts the next", hearts and shots at a wave clear, wave 3, victory) now happen when a wave's last group is cleared. Task 4 adds a pointer note to the F05 spec (now Task 7).
- Amendment, 2026-12-14: random group sizes and positions conflict with lines I wrote earlier, so the AI quoted them and I decided. HLD F05 "Arena and three fixed waves" (`Docs/HLD.md:30`) and the HLD's excluded "procedural levels" (`Docs/HLD.md:42`): I chose "Go ahead, reword HLD (Recommended)" (the waves and their kinds stay set, the arena and pillar layouts stay hand-made; Task 7 rewords the F05 line). This spec's own out-of-scope line "random positions, enemy counts that scale": brought into scope by my request.

## Decisions

All 2026-12-13, my answers to the AI's questions:

- Item type: "Fix under F05 (Recommended)": branch `fix/run-length-tuning`, no new Backlog row.
- Baseline: "Add a Run Time readout (Recommended)": Run shows Run Time in seconds from the existing `RunClock`, frozen at Victory or Defeat; Inspector only.
- Target: "A clean win: ~4 min": a win in one try reads about 240 s at Victory, accepted 220–260 s.
- Lever: "Groups within each wave (Recommended)": each wave arrives as several groups of its own enemies at its F05 positions; the next group fades in after the current one is cleared; hearts restore only between waves.
- Start values: "3 each, 2 s; tune after (Recommended)": Group Count 3 for every wave, Group Pause 2 s, then tuned in `WaveConfig.asset` after I time real runs.
- Group clear: "Shots vanish (Recommended)": at every group clear the shots vanish at once, as at a wave clear.
- AI proposals inside those choices, for my review: a Current Group readout on Run (Inspector only) so the criteria can be checked; Enemies Left counts the current group; Group Pause is its own field next to Wave Pause; Group Count 1 gives exactly F05's behaviour, so every existing `WaveRunTests` test stays valid unchanged; Run Time rule in a small plain C# class.
Amendment, 2026-12-14, after the timed fixed groups. My request: "timing is good. however i'd like an adjustment where each group have different number of enemies, increasing by 1  - 2 each group at random. also randomize locations. Other than that, it is perfect." My answers to the AI's questions:

- Scope: "Go ahead, reword HLD (Recommended)".
- Group sizes: "Start at 3, 3, 4": group 1 keeps F05's size per wave; each later group of the same wave gets 1 or 2 more at random. 39–48 enemies per run instead of 30, so the run is timed again (Task 7). The AI had recommended starting at 2 each to keep about 30 enemies.
- Kinds: "Alternate, half and half (Recommended)": waves 1 and 2 keep one kind; wave 3 groups go Charger, Turret, Charger…
- Positions: "Whole floor, safe gaps (Recommended)": new positions for every group, anywhere on the floor with the centre at least 6 units from the player, 2 units of floor clear of walls and pillars, 3 units from the other enemies of the group.
- AI proposals inside those choices, for my review: sizes rolled once per run when the run starts, positions rolled when each group starts fading in; positions picked at random from a 0.5-unit grid of points that pass every rule (the AI simulated 9,000 eight-enemy groups over the three layouts with no failure, at least 677 free points each time); a fallback if no point passes (the free floor point farthest from the player, dropping only the enemy gap); the random source passed in as `Func<int, int>` exactly like `LayoutPicker`, so tests are deterministic; every number is a `WaveConfig` field; the F05 enemy entries in `WaveConfig` keep their kinds as group 1, and their positions stay in the asset unused for spawning, so the F05 layout-safety and asset tests stay valid unchanged (removing them would mean editing F05 tests).

- Criterion 11, 2026-12-14: "Each run": each of the three one-try wins must read 220–260 s at Victory.
- Review fixes, 2026-12-14: "Fix both should-fix": (1) Spawn Grid Step gets a floor of 0.1, the review's suggested value, in `SpawnRules` and as `[Min(0.1f)]` on the field (Task 8); (2) Task 7's Check is reworded to what was recorded, since I gave no individual times.
- Final values, 2026-12-14: "All in 220–260 s": my three one-try wins with random groups each read 220–260 s at Victory, so the start values stay (Group Counts 3, 3, 3; Group Pause 2; Extra Per Group 1 to 2). No asset or test change in Task 7.

## Tasks

### Task 1: Run Time readout

- **Criteria covered:** 1, 2, 3
- **Tests first:** `RunTimerTests` (new), against a stub `Dashblade.Waves.RunTimer` (`public float Elapsed { get; }`, `public bool IsRunning { get; }`, `public void Step(float deltaTime)`, `public void Stop()`; stub bodies return 0 / true and do nothing):
  - `StartsAtZero_AndRunning`: Elapsed 0, IsRunning true.
  - `Step_AddsGameTime`: steps 0.5 and 0.25 give 0.75.
  - `Step_IgnoresZeroAndNegative`: steps 0 and −1 leave 0.
  - `Stop_FreezesElapsed`: step 2, Stop, step 3 → 2, IsRunning false.
  - `Stop_Twice_KeepsTheFirstValue`: step 1, Stop, step 1, Stop → 1.
  - `SixHundredStepsOfOneSixtieth_ReadTen`: 600 × (1/60) within 0.001 of 10.
  Red because the stub never adds time and never stops (5 of 6 fail; `StartsAtZero_AndRunning` may pass against the stub, so its IsRunning-after-Stop half lives in `Stop_FreezesElapsed`).
- **Files:** `Assets/_Game/Scripts/Waves/RunTimer.cs` (new); `Assets/_Game/Scripts/Waves/ArenaRun.cs` (read-only `runTime` field "Run Time", stepped every frame with the step `RunClock` already returns, stopped in the Victory and Defeat handlers, public `RunTime` property); `Assets/_Game/Tests/EditMode/RunTimerTests.cs` (new).
- **Unity CLI steps:** none (a new read-only field on an existing component; the scene is not saved).
- **Check:** `run-tests.ps1 -Manual` PASSED. AI check: in Play Mode, read Run's Run Time twice about 5 s apart with `unity command component get_fields`; it rises by about 5.
- **Not in this task:** groups.
- [x] Done

### Task 2: Group rules in `WaveRun`

- **Criteria covered:** 4–9 (the rules), edge cases
- **Tests first:** `WaveRunGroupsTests` (new). Stubs with final signatures: `WavePhase.GroupPause`; `WaveDefinition(IEnumerable<WaveEnemy> enemies, int groupCount)` and `int GroupCount { get; }` (the existing constructor gives 1); `WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<int> enemiesPerWave, IReadOnlyList<int> groupsPerWave)` and `WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<WaveDefinition> waves)`; `int CurrentGroup { get; }`, `int GroupsInCurrentWave { get; }`, `event Action<int, int> GroupCleared` (wave, group). Stubs ignore the groups (one group per wave). The existing constructors keep one group per wave. Tests (run 2 s / 2 s / 0.5 s, enemies 3, 3, 4, groups 3, 3, 3):
  - `FirstGroup_StartsAfterWavePause`: after 2 s, WaveSpawning(1), CurrentGroup 1, EnemiesLeft 3.
  - `ClearingAGroup_StartsGroupPause_SameWave`: kill 3 → Phase GroupPause, CurrentWave 1, CurrentGroup 2, EnemiesLeft 0.
  - `GroupClear_ClearsShots_NotHearts`: ClearProjectilesRequested once, RestoreHeartsRequested never.
  - `GroupClear_IsNotAWaveClear`: no WaveCleared, no CurrentWaveChanged; GroupCleared(1, 1) once.
  - `GroupPause_ThenSameWaveSpawnsAgain`: 2 s after the clear, WaveSpawning(1) again, FadingIn, EnemiesLeft 3.
  - `GroupPause_UsesItsOwnLength`: with Group Pause 5 and Wave Pause 2, no spawn at 4.9 s, spawn at 5 s.
  - `LastGroup_ClearsTheWave_AsBefore`: after group 3, CurrentWave 2, CurrentGroup 1, Phase Pause, hearts restored once, WaveCleared(1).
  - `FullRun_ThirtyKills_Victory`: 9 + 9 + 12 kills → Victory; 29 kills → Playing.
  - `KillDuringGroupPause_IsIgnored`: returns false, EnemiesLeft stays 0.
  - `DefeatDuringGroupPause_NothingMoreSpawns`: Defeat, no further WaveSpawning after 10 s.
  - `FadeInProgress_IsZeroDuringGroupPause`.
  - `OneGroupPerWave_BehavesAsF05`: groups 1, 1, 1 → clearing wave 1 starts wave 2's pause at once.
  - `Constructor_RejectsBadGroups`: group count 0, negative Group Pause, or a groups list of the wrong length throw.
  Red because the stubs keep one group per wave.
- **Files:** `Assets/_Game/Scripts/Waves/WaveRun.cs`, `WavePhase.cs`, `WaveDefinition.cs`; `Assets/_Game/Tests/EditMode/WaveRunGroupsTests.cs` (new). Existing tests are not edited.
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual` PASSED, including every existing `WaveRunTests` and `WaveDefinitionTests` test unchanged.
- **Not in this task:** config fields and the scene wrapper.
- [x] Done

### Task 3: Group config and the scene wrapper

- **Criteria covered:** 4, 5, 6, 7, 10 (and 8, 9 in the scene)
- **Tests first:** `WaveConfigGroupsAssetTests` (new), stubs `public float GroupPause => 0f;` on `WaveConfig` and `int GroupCount => 1` on `WaveConfig.Wave`:
  - `WaveConfig_HasTheSpecGroupValues`: Group Pause 2, and `BuildWaves()` gives GroupCount 3 for each of the three waves.
  - `GroupValues_AreSavedInTheAsset_NotOnlyTheScriptDefault`: the asset text contains `groupPause: 2` and exactly three lines `groupCount: 3`; display names "Group Pause" and "Group Count".
  Red because the stubs return 0 and 1 and the asset has no such lines.
- **Files:** `Assets/_Game/Scripts/Waves/WaveConfig.cs` (`groupPause` = 2 [Min(0)] with tooltip; `Wave.groupCount` = 3 [Min(1)] with tooltip; `BuildWaves` passes it); `Assets/_Game/Scripts/Waves/ArenaRun.cs` (uses the Group Pause constructor; read-only `currentGroup` field "Current Group"; tooltips); `Assets/_Game/Config/WaveConfig.asset` (CLI only); `Assets/_Game/Tests/EditMode/WaveConfigGroupsAssetTests.cs` (new).
- **Unity CLI steps:** check `unity command scene list_open` shows Arena not dirty; `unity command component set_field --target Assets/_Game/Config/WaveConfig.asset --field groupPause --value 2`; the same for `waves.Array.data[0].groupCount`, `[1]` and `[2]` with value 3; `unity command editor invoke_menu --path "File/Save Project"`; `git diff` of the asset shows only the four new lines; `git status` shows no `.unity` change. If set_field cannot reach the nested field, stop and list the manual steps.
- **Check:** `run-tests.ps1 -Manual` PASSED. AI check: in Play Mode, Run shows Current Wave 1, Current Group 1 and, after about 2.5 s, Enemies Left 3; 0 console errors.
- **Not in this task:** final tuning.
- [x] Done

### Task 4: Rising group sizes and wave 3's kinds (plain C#)

- **Criteria covered:** 5, 6, 7, 9, 12 (the rules), edge cases on sizes and kinds
- **Tests first:** stubs with final signatures, bodies returning defaults: `static class GroupSizes { int[] Roll(int firstSize, int groupCount, int extraMin, int extraMax, Func<int, int> pick) }` (stub: `firstSize` repeated); `static class GroupKinds { EnemyKind[] For(IReadOnlyList<WaveEnemy> firstGroup, int size) }` (stub: all `Charger`); `WaveRun(float wavePause, float groupPause, float spawnFadeTime, IReadOnlyList<IReadOnlyList<int>> groupSizesPerWave)` (stub: uses each wave's first size for every group); `int CurrentGroupSize { get; }`.
  - `GroupSizesTests`: `FirstGroup_IsTheFirstSize`; `EachLaterGroup_AddsMinPlusPick` (pick returns 0 then 1 → 3, 4, 6); `Pick_IsAskedForTheRangeWidth` (extra 1–2 → pick called with 2); `EqualMinAndMax_GiveAFixedStep`; `ZeroAndZero_RepeatTheFirstSize`; `OneGroup_IsJustTheFirstSize`; `Roll_RejectsBadArguments` (first size < 1, group count < 1, min < 0, max < min, null pick, pick result out of range).
  - `GroupKindsTests`: `AllChargerWave_GivesAllChargers` (size 5); `AllTurretWave_GivesAllTurrets`; `MixedWave_Alternates_ChargerFirst` (size 5 → C, T, C, T, C); `MixedWave_EvenSize_SplitsEvenly` (size 6 → 3 and 3); `For_RejectsEmptyFirstGroupOrSizeBelowOne`.
  - `WaveRunGroupSizesTests` (sizes 3/4/6, 3/5/6, 4/5/7): `EnemiesLeft_IsEachGroupsSize`; `CurrentGroupSize_FollowsTheGroup`; `FullRun_43Kills_Victory_42Playing`; `GroupClear_NeedsTheWholeGroup` (3 kills in a group of 4 do not clear it); `Constructor_RejectsBadSizes` (null, empty wave, a size < 1, wrong wave count); `SameSizeEveryGroup_MatchesTheCountsConstructor`.
  Red because the stubs repeat the first size and give only Chargers.
- **Files:** `Assets/_Game/Scripts/Waves/GroupSizes.cs`, `GroupKinds.cs` (new); `WaveRun.cs` (new constructor; the counts constructors build constant sizes and keep their behaviour); tests `GroupSizesTests.cs`, `GroupKindsTests.cs`, `WaveRunGroupSizesTests.cs` (new). Existing tests are not edited.
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual` PASSED, every existing `WaveRunTests` and `WaveRunGroupsTests` test unchanged.
- **Not in this task:** positions, config, the scene.
- [x] Done

### Task 5: Random safe spawn positions (plain C#)

- **Criteria covered:** 4–7, 13 (the rules), edge cases on positions
- **Tests first:** stubs: `sealed class SpawnRules` (constructor `(float minX, float maxX, float minY, float maxY, float minDistanceFromPlayer, float minOffsetFromPillars, float minGapBetweenEnemies, float gridStep)`, properties, no validation yet); `static class SpawnPositions { ArenaPoint[] Pick(int count, ArenaPoint player, IReadOnlyList<ArenaPoint> pillars, SpawnRules rules, Func<int, int> pick) }` (stub: `count` copies of (0, 0)).
  - `SpawnPositionsTests` (spec rules; the spec layouts A, B, C): `EveryPoint_IsInsideTheSpawnArea`; `EveryPoint_IsOnTheGrid`; `EveryPoint_IsFarEnoughFromThePlayer`; `EveryPoint_ClearsEveryPillarOnOneAxis`; `PointsOfAGroup_AreFarEnoughApart`; `SamePicks_SamePoints` (deterministic); `DifferentPicks_DifferentPoints`; `EightEnemies_FitOnEveryLayout_FromManyPlayerPositions` (player on a 1-unit grid over the floor, a seeded `System.Random` pick, every rule holds for every point); `Pick_IsAskedForTheFreePointCount` (every pick bound > 0); `Fallback_NoPointPassesTheGap_TakesTheFarthestClearPoint` (tiny spawn area); `NoPointClearOfPillars_Throws`; `SpawnRules_RejectsBadValues` (min > max, grid step ≤ 0, negative distances); `Pick_RejectsBadArguments` (count < 0, null pillars, null rules, null pick).
  Red because the stub returns (0, 0) for every enemy and validates nothing.
- **Files:** `Assets/_Game/Scripts/Waves/SpawnRules.cs`, `SpawnPositions.cs` (new); `Assets/_Game/Tests/EditMode/SpawnPositionsTests.cs` (new).
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual` PASSED.
- **Not in this task:** config, the scene.
- [x] Done

### Task 6: Spawn config and the scene wrapper

- **Criteria covered:** 4–10, 12, 13 in the scene
- **Tests first:** `WaveConfigSpawnAssetTests` (new), stubs on `WaveConfig` returning 0 and a zero `SpawnRules`: `ExtraPerGroupMin`, `ExtraPerGroupMax`, `BuildSpawnRules()`:
  - `WaveConfig_HasTheSpecSpawnValues`: Extra Per Group 1 and 2; rules −14, 14, −7, 7, 6, 3, 3, 0.5.
  - `SpawnValues_AreSavedInTheAsset_NotOnlyTheScriptDefault`: the asset text contains each field line with its value; display names as in criterion 10.
  Red because the stubs return 0 and the asset has no such lines.
- **Files:** `WaveConfig.cs` (fields `extraPerGroupMin` = 1, `extraPerGroupMax` = 2 [Min(0)]; `spawnMinX` = −14, `spawnMaxX` = 14, `spawnMinY` = −7, `spawnMaxY` = 7, `spawnMinDistanceFromPlayer` = 6, `spawnMinOffsetFromPillars` = 3, `spawnMinGapBetweenEnemies` = 3, `spawnGridStep` = 0.5, each with a tooltip; `BuildSpawnRules()`; the enemy-entry tooltip says the entries set group 1's kinds and their positions are no longer used for spawning); `ArenaRun.cs` (in Awake: roll each wave's sizes with `GroupSizes.Roll(..., n => UnityEngine.Random.Range(0, n))`, build `WaveRun` with them, build the spawn rules, keep the layout's pillar points; in `OnWaveSpawning`: the group's size from `CurrentGroupSize`, kinds from `GroupKinds.For`, positions from `SpawnPositions.Pick` with the player's current position; an invalid config logs an error and disables the run as today); the WaveConfig asset (CLI only); `WaveConfigSpawnAssetTests.cs` (new).
- **Unity CLI steps:** `scene list_open` shows Arena not dirty; `component set_field` on the WaveConfig asset for each of the ten fields with the spec values; `editor invoke_menu --path "File/Save Project"`; the asset diff shows only the ten new lines; no `.unity` change. If set_field cannot set a field, stop and list the manual steps.
- **Check:** `run-tests.ps1 -Manual` PASSED. AI check: in Play Mode, read Run after group 1 spawns (Enemies Left 3), read the enemies' positions with a CLI query if one exists and check them against the spawn rules; 0 console errors. Feel and visual criteria are for me.
- **Not in this task:** timing.
- [x] Done

### Task 7: Tuning from my timed runs, and docs (was Task 4)

- **Criteria covered:** 11; docs
- **Steps:** ⏸ I play three one-try wins with random groups and tell the AI the Run Time at each Victory. If they miss 220–260 s, I pick new Group Counts, Group Pause or Extra Per Group; the AI sets them through `unity command component set_field` and Save Project, changes the expected values in `WaveConfigGroupsAssetTests` (a spec change I make; red run first, then green) and writes the final values into the spec, replacing the two [?]. Then the docs: a pointer note in `Docs/Specs/F05-arena-and-three-waves.md` (criteria 7, 9, 10, 11 apply to a wave's last group; waves arrive in groups of rising, random size at random safe positions; see this spec); the HLD F05 line (`Docs/HLD.md:30`) reworded as I chose; and `Docs/Backlog.md:49` records the measured run length.
- **Tests first:** only if values change: the asset test's expected numbers, red before the CLI change.
- **Files:** `Assets/_Game/Config/WaveConfig.asset` (CLI only, if values change); `Assets/_Game/Tests/EditMode/WaveConfigGroupsAssetTests.cs` (expected values, if they change); `Docs/Specs/fix-run-length-tuning.md`; `Docs/Specs/F05-arena-and-three-waves.md`; `Docs/HLD.md`; `Docs/Backlog.md`.
- **Unity CLI steps:** as Task 3, with my values.
- **Check:** my result for the three runs recorded in the spec (I reported "All in 220–260 s", no individual times; Check reworded after the review, 2026-12-14); `run-tests.ps1 -Manual` PASSED.
- **Not in this task:** any change to Charger, Turret, hearts or dash tuning.
- [x] Done

### Task 8: Review fix, Spawn Grid Step floor

- **Criteria covered:** 10 and 13 (edge case "Spawn Grid Step is at least 0.1"); review finding 1.
- **Tests first** (new file `Assets/_Game/Tests/EditMode/SpawnGridStepFloorTests.cs`; no existing test changes):
  - `SpawnRules_RejectsGridStepBelowATenth`: `new SpawnRules(...)` with step 0.09, 0.01 and 0.001 throws `ArgumentOutOfRangeException`; step 0.1 does not. Red: today any step above 0 is accepted.
  - `WaveConfig_SpawnGridStep_HasInspectorMinimumOfATenth`: the private field `spawnGridStep` carries `[Min]` with a minimum of 0.1. Red: the field has no `[Min]`.
- **Files:** `Assets/_Game/Scripts/Waves/SpawnRules.cs`, `Assets/_Game/Scripts/Waves/WaveConfig.cs`, the new test file (its `.meta` made by Unity).
- **Unity CLI steps:** none (the asset keeps 0.5).
- **Check:** red run with the two tests failing on their assertions, then `run-tests.ps1 -Manual` PASSED.
- **Not in this task:** any other review nit.
- [x] Done

## Intentional red tests

## Verification log

- Base check, 2026-12-13, before any change (`run-tests.ps1 -Manual -Force`): "Verification PASSED: compile clean, 472/472 Edit Mode tests passed (29.8 s)."
- Task 1 red run, 2026-12-13, stub `RunTimer` (`run-tests.ps1 -Manual`): "Verification FAILED: 5 of 478 Edit Mode tests fail." Failing, all on assertions (Elapsed stays 0): `RunTimerTests.Step_AddsGameTime`, `Step_IgnoresZeroAndNegative`, `Stop_FreezesElapsed`, `Stop_Twice_KeepsTheFirstValue`, `SixHundredStepsOfOneSixtieth_ReadTen`. `StartsAtZero_AndRunning` passes against the stub, as the plan expects.
- Task 1 green run, 2026-12-13, `RunTimer` and the `ArenaRun` Run Time readout (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 478/478 Edit Mode tests passed (14.8 s)."
- Task 2 red run, 2026-12-13, stubs that keep one group per wave (`run-tests.ps1 -Manual`): "Verification FAILED: 12 of 491 Edit Mode tests fail." Failing, all on assertions (no Group Pause, groups ignored, no group validation): `WaveRunGroupsTests.FirstGroup_StartsAfterWavePause`, `ClearingAGroup_StartsGroupPause_SameWave`, `GroupClear_ClearsShots_NotHearts`, `GroupClear_IsNotAWaveClear`, `GroupPause_ThenSameWaveSpawnsAgain`, `GroupPause_UsesItsOwnLength`, `LastGroup_ClearsTheWave_AsBefore`, `FullRun_ThirtyKills_Victory`, `KillDuringGroupPause_IsIgnored`, `DefeatDuringGroupPause_NothingMoreSpawns`, `FadeInProgress_IsZeroDuringGroupPause`, `Constructor_RejectsBadGroups`. `OneGroupPerWave_BehavesAsF05` passes against the stub: it checks one group per wave, which is exactly what the stub does.
- Task 2 green run, 2026-12-14, group rules in `WaveRun`, `WavePhase.GroupPause`, `WaveDefinition.GroupCount` (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 491/491 Edit Mode tests passed (14.7 s)." Every existing `WaveRunTests` and `WaveDefinitionTests` test passes unchanged.
- Task 3 red run, 2026-12-14, stubs `WaveConfig.GroupPause => 0f` and `Wave.GroupCount => 1`, asset untouched (`run-tests.ps1 -Manual`): "Verification FAILED: 2 of 493 Edit Mode tests fail." Failing, both on assertions: `WaveConfigGroupsAssetTests.WaveConfig_HasTheSpecGroupValues` (Group Pause 0, not 2), `GroupValues_AreSavedInTheAsset_NotOnlyTheScriptDefault` (no serialized `groupPause`).
- Task 3 green run, 2026-12-14, `WaveConfig` group fields, `ArenaRun` Group Pause constructor and Current Group readout, asset values set through `unity command component set_field` and saved with `File/Save Project` (Arena not dirty before the save; asset diff shows only `groupPause: 2` and three `groupCount: 3` lines; no `.unity` change) (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 493/493 Edit Mode tests passed (15.4 s)."

- Main session (orchestrator), after the build subagent returned: read the whole diff (`WaveRun`, `WavePhase`, `WaveDefinition`, `WaveConfig`, `ArenaRun`, `RunTimer`, the asset and the three new test files). No tracked test file changed (`git diff --stat -- Assets/_Game/Tests` empty); the asset gained only `groupPause: 2` and three `groupCount: 3` lines; no `.unity` change. `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 493/493 Edit Mode tests passed (15.4 s). (Recorded 2026-12-14T00:10:08 for exactly these files.)"
- Noted for review: the older constructor `WaveRun(wavePause, spawnFadeTime, IReadOnlyList<WaveDefinition>)` keeps one group per wave and ignores each definition's Group Count (documented; the plan says the existing constructors keep one group). `ArenaRun` uses the Group Pause constructor.
- Amendment base check, 2026-12-14, before Tasks 4–6 (`run-tests.ps1 -Manual`, reusing the record for the unchanged Unity files): "Verification PASSED: compile clean, 493/493 Edit Mode tests passed (15.4 s). (Recorded 2026-12-14T00:10:08 for exactly these files.)"
- AI check (main session), 2026-12-14: Play Mode in `Arena.unity`, Run read with `unity command component get_fields` twice: first Current Wave 1, Current Group 1, Enemies Left 3, Run State Playing, Run Time 2.73; about 4 s of sleep later (plus the CLI's own delay) Run Time 10.33 and the rest unchanged. Console: 0 errors, 0 warnings. Play Mode stopped; Arena not dirty. This shows Run Time rising and wave 1 group 1 spawning; it does not measure the rate exactly (criterion 1) or check any other criterion. Criteria 1–11 are for the developer.
- Task 4 red run, 2026-12-14, stubs `GroupSizes.Roll` (repeats the first size), `GroupKinds.For` (all Chargers), the group-sizes `WaveRun` constructor (each wave's first size for every group) and `CurrentGroupSize => 0` (`run-tests.ps1 -Manual`): "Verification FAILED: 13 of 511 Edit Mode tests fail." Failing, all on assertions: `GroupSizesTests.EachLaterGroup_AddsMinPlusPick`, `Pick_IsAskedForTheRangeWidth`, `EqualMinAndMax_GiveAFixedStep` (sizes never grow, pick never asked), `Roll_RejectsBadArguments` (no validation); `GroupKindsTests.AllTurretWave_GivesAllTurrets`, `MixedWave_Alternates_ChargerFirst`, `MixedWave_EvenSize_SplitsEvenly` (only Chargers), `For_RejectsEmptyFirstGroupOrSizeBelowOne` (no validation); `WaveRunGroupSizesTests.EnemiesLeft_IsEachGroupsSize`, `CurrentGroupSize_FollowsTheGroup`, `FullRun_43Kills_Victory_42Playing` (30 kills, not 43), `GroupClear_NeedsTheWholeGroup`, `Constructor_RejectsBadSizes` (a size 0 after the first is accepted). Five new tests pass against the stubs, as their checks match what the stubs do: `GroupSizesTests.FirstGroup_IsTheFirstSize`, `ZeroAndZero_RepeatTheFirstSize`, `OneGroup_IsJustTheFirstSize` (the stub repeats the first size and never asks pick), `GroupKindsTests.AllChargerWave_GivesAllChargers` (the stub gives Chargers), `WaveRunGroupSizesTests.SameSizeEveryGroup_MatchesTheCountsConstructor` (the stub uses the first size of each wave, and here every group of a wave has that size).
- Task 4 green run, 2026-12-14, `GroupSizes`, `GroupKinds`, the group-sizes `WaveRun` constructor and `CurrentGroupSize` (the counts constructors now build constant sizes) (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 511/511 Edit Mode tests passed (23.5 s)." Every existing `WaveRunTests`, `WaveRunGroupsTests` and `WaveDefinitionTests` test passes unchanged (`git diff --stat -- Assets/_Game/Tests` empty).
- Task 5 red run, 2026-12-14, stubs `SpawnRules` (no validation) and `SpawnPositions.Pick` ((0, 0) for every enemy) (`run-tests.ps1 -Manual`): "Verification FAILED: 10 of 524 Edit Mode tests fail." Failing, all on assertions: `SpawnPositionsTests.DifferentPicks_DifferentPoints` (always (0, 0)), `EightEnemies_FitOnEveryLayout_FromManyPlayerPositions`, `EveryPoint_ClearsEveryPillarOnOneAxis` ((0, 0) is 1 unit from layout A's pillar (−1, 0)), `EveryPoint_IsFarEnoughFromThePlayer` (player at (0, 0)), `PointsOfAGroup_AreFarEnoughApart` (all eight on one point), `Fallback_NoPointPassesTheGap_TakesTheFarthestClearPoint`, `Pick_IsAskedForTheFreePointCount` (pick never asked), `NoPointClearOfPillars_Throws`, `Pick_RejectsBadArguments`, `SpawnRules_RejectsBadValues` (no validation). Three pass against the stubs, as their checks match what the stubs do: `EveryPoint_IsInsideTheSpawnArea` and `EveryPoint_IsOnTheGrid` ((0, 0) is inside the area and on the 0.5 grid from −14, −7), `SamePicks_SamePoints` (the stub always gives the same points).
- Task 5 green run, 2026-12-14, `SpawnRules` (validation) and `SpawnPositions.Pick` (0.5-unit grid, x then y ascending, fallback to the farthest point clear of the pillars, first in grid order on a tie) (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 524/524 Edit Mode tests passed (16.1 s)." `EightEnemies_FitOnEveryLayout_FromManyPlayerPositions` placed 1,581 eight-enemy groups (3 layouts × 31 × 17 player positions) with every rule holding.
- Task 6 red run, 2026-12-14, stubs `WaveConfig.ExtraPerGroupMin => 0`, `ExtraPerGroupMax => 0` and `BuildSpawnRules() => null`, asset untouched (`run-tests.ps1 -Manual`): "Verification FAILED: 2 of 526 Edit Mode tests fail." Failing, both on assertions: `WaveConfigSpawnAssetTests.WaveConfig_HasTheSpecSpawnValues` (Extra Per Group Min 0, not 1), `SpawnValues_AreSavedInTheAsset_NotOnlyTheScriptDefault` (no serialized `extraPerGroupMin`). The stub returns null instead of the plan's "zero `SpawnRules`", because the Task 5 validation rejects a grid step of 0; the test asserts the rules are not null.
- Task 6 green run, 2026-12-14, `WaveConfig` Extra Per Group and spawn fields with tooltips and `BuildSpawnRules()`, `ArenaRun` rolling group sizes in Awake (and checking that some grid point is clear of the layout's pillars, `SpawnPositions.Pick` with 0 enemies) and placing each group with `GroupKinds` and `SpawnPositions` from the player's position; asset values set through `unity command component set_field` (negative values accepted) and saved with `File/Save Project` (Arena not dirty before and after; the asset gained only the ten new field lines; no `.unity` change) (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 526/526 Edit Mode tests passed (14.9 s)." No tracked test file changed (`git diff --stat -- Assets/_Game/Tests` empty). The Task 6 AI Play Mode check is left to the main session.
- Main session (orchestrator), after the Tasks 4–6 build subagent returned: read the diff of `GroupSizes`, `GroupKinds`, `SpawnRules`, `SpawnPositions`, `WaveRun`, `WaveConfig`, `ArenaRun` and the asset. No tracked test file changed (`git diff --stat -- Assets/_Game/Tests` empty); the asset gained only the ten spawn lines on top of Task 3's four; no `.unity` change. `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 526/526 Edit Mode tests passed (14.9 s). (Recorded 2026-12-14T02:01:16 for exactly these files.)"
- Noted for review (the subagent's choices where the plan was silent): `Constructor_RejectsBadSizes` reads "wrong wave count" as an empty list of waves (the sizes constructor has no other count to compare with); `ArenaRun` now picks the layout before the config check, so an invalid config still shows a picked Layout (no pillars placed); `spawnGridStep` has no Inspector minimum (0 is caught by `SpawnRules` and logged; a tiny value such as 0.001 would build a very large grid); exceptions follow `LayoutPicker` (a pick result out of range throws `InvalidOperationException`).
- AI check (main session), 2026-12-14: Play Mode in `Arena.unity`, three fresh runs. Run read with `unity command component get_fields`: Current Wave 1, Current Group 1, Enemies Left 3, Run State Playing (layouts C, B and A came up). Console: 0 errors, 0 warnings. Spawn positions NOT checked in Play Mode: the CLI needs about a second per call, so the Chargers were read at Run Time ≈ 8 s, after they had already charged (one sat next to the player), and the readings say nothing about where they appeared. The position rules are covered by `SpawnPositionsTests`; criteria 12 and 13 (and 1–11) are for the developer. Play Mode stopped; Arena not dirty.
- Task 7, 2026-12-14 (AI check): docs only, no Unity file changed (my runs: "All in 220–260 s", start values kept). `run-tests.ps1 -Manual`: "Verification PASSED: compile clean, 526/526 Edit Mode tests passed (14.9 s). (Recorded 2026-12-14T02:01:16 for exactly these files.)"
- Task 8 red run, 2026-12-14, review fix (`run-tests.ps1 -Manual`): "Verification FAILED: 2 of 528 Edit Mode tests fail." Failing, both on assertions: `SpawnGridStepFloorTests.SpawnRules_RejectsGridStepBelowATenth` ("Expected: <System.ArgumentOutOfRangeException> But was: null") and `WaveConfig_SpawnGridStep_HasInspectorMinimumOfATenth` ("spawnGridStep has no [Min] attribute").
- Task 8 green run, 2026-12-14, `SpawnRules.MinGridStep = 0.1` and `[Min(SpawnRules.MinGridStep)]` on `spawnGridStep` (`run-tests.ps1 -Manual`): "Verification PASSED: compile clean, 528/528 Edit Mode tests passed (16.1 s)." `WaveConfig.asset` unchanged by Task 8 (still 0.5).

## Files outside the plan

## Review

- **Date:** 2026-12-14. `/review-feature run-length-tuning`; reviewer: one fresh general-purpose subagent (Claude Opus), given only the spec, this plan, `CLAUDE.md` and the checklist, read-only. Findings checked against the code by the main session (Claude Opus 5.5).
- **Change reviewed:** branch `fix/run-length-tuning`, nothing committed (`git log main..HEAD` empty); 10 modified tracked files, 13 new scripts and tests with their `.meta` files, and this spec and plan (`git diff main --stat`: 558 insertions, 105 deletions in tracked files).
- **Verification (AI check):** `run-tests.ps1 -Manual`, exit 0: "Verification PASSED: compile clean, 526/526 Edit Mode tests passed (14.9 s). (Recorded 2026-12-14T02:01:16 for exactly these files.)" Intentional red tests: none.

### Coverage

| # | Criterion | Covered by | Result |
|---|---|---|---|
| 1 | Run Time counts the run | `RunTimerTests` (6); AI check in Play Mode: Run Time rose from 2.73 to 10.33 | Tests PASS; the 10 s rate is for the developer |
| 2 | Run Time stops when paused | `RunTimerTests.Step_IgnoresZeroAndNegative` (the paused clock steps 0) | Test PASS; Esc and Resume for the developer |
| 3 | Run Time freezes at the end | `RunTimerTests.Stop_FreezesElapsed`, `Stop_Twice_KeepsTheFirstValue` | Tests PASS; the stop at Victory/Defeat in `ArenaRun` for the developer |
| 4 | Wave 1 starts with group 1 | `WaveRunGroupsTests.FirstGroup_StartsAfterWavePause`, `WaveRunGroupSizesTests.EnemiesLeft_IsEachGroupsSize`; AI check: Wave 1, Group 1, Enemies Left 3 | Tests PASS; positions for the developer |
| 5 | Clearing a group brings the next group | `WaveRunGroupsTests.ClearingAGroup_StartsGroupPause_SameWave`, `GroupPause_ThenSameWaveSpawnsAgain`, `GroupClear_IsNotAWaveClear`; `WaveRunGroupSizesTests.CurrentGroupSize_FollowsTheGroup`, `GroupClear_NeedsTheWholeGroup` | Tests PASS; for the developer in Play Mode |
| 6 | Clearing a group removes the shots | `WaveRunGroupsTests.GroupClear_ClearsShots_NotHearts` | Test PASS; for the developer |
| 7 | A wave ends with its last group | `WaveRunGroupsTests.LastGroup_ClearsTheWave_AsBefore` | Test PASS; for the developer |
| 8 | Hearts restored only between waves | `WaveRunGroupsTests.GroupClear_ClearsShots_NotHearts`, `GroupClear_IsNotAWaveClear` | Tests PASS; for the developer |
| 9 | Victory after wave 3's last group | `WaveRunGroupsTests.FullRun_ThirtyKills_Victory`, `KillDuringGroupPause_IsIgnored`; `WaveRunGroupSizesTests.FullRun_43Kills_Victory_42Playing`; `GroupSizesTests` (39–48 range) | Tests PASS; for the developer |
| 10 | Group tuning lives in the config asset | `WaveConfigGroupsAssetTests` (2), `WaveConfigSpawnAssetTests` (2); `WaveRunGroupsTests.GroupPause_UsesItsOwnLength`, `OneGroupPerWave_BehavesAsF05`; `GroupSizesTests.ZeroAndZero_RepeatTheFirstSize` | Tests PASS; the Inspector changes for the developer |
| 11 | A clean win takes about 4 minutes | The developer's timed runs: "All in 220–260 s" | Developer's result (no times recorded) |
| 12 | Groups grow at random | `GroupSizesTests` (7), `GroupKindsTests` (5) | Tests PASS; for the developer in Play Mode |
| 13 | Positions are random and safe | `SpawnPositionsTests` (13: area, grid, player distance, pillars, gap, 8 enemies on every layout, fallback, config error) | Tests PASS; AI check could NOT read positions in Play Mode; for the developer |

Edge cases with their own tests: Defeat during a Group Pause (`DefeatDuringGroupPause_NothingMoreSpawns`), no grid point passes (`Fallback_NoPointPassesTheGap_TakesTheFarthestClearPoint`), no point clear of the pillars (`NoPointClearOfPillars_Throws`). No criterion is uncovered. The `ArenaRun` wiring (sizes rolled once per run, positions from the live player position, the timer stop) has no Edit Mode test by design (thin wrapper), so criteria 1–3, 12 and 13 rest on the developer's Play Mode check.

### Findings

Should-fix:

1. **should-fix**, `Assets/_Game/Scripts/Waves/WaveConfig.cs:58`, `Assets/_Game/Scripts/Waves/SpawnRules.cs:48`, `Assets/_Game/Scripts/Waves/SpawnPositions.cs:103-105`. Spawn Grid Step has no practical lower limit. Evidence: the field has no `[Min]`; `SpawnRules` only rejects `!(gridStep > 0f)`; `PointsClearOfPillars` allocates `columns * rows` points for every group (`SpawnPositions.cs:61`), and every enemy scans them all. At 0.01 that is 2,801 × 1,401 ≈ 3.9 million points per group, a visible stall at each spawn; at 0.001 it is about 392 million points (≈ 3 GB), and the allocation fails with an exception that is not an `ArgumentException`, so the `catch` in `ArenaRun.cs:154` does not log it as a config error. (The reviewer said `columns * rows` overflows `int` at 0.001; checked: 392,042,001 fits, so the failure is the allocation, not an overflow. The finding stands.) Only an Inspector mistake triggers it. Suggested fix, tests first: a floor in `SpawnRules` (for example reject a step below 0.1, or a grid above a point cap) with `[Min]` on the field to match.
2. **should-fix**, `Docs/Plans/fix-run-length-tuning.md:140` (Task 7 Check). Task 7 is ticked, but its Check says "my three Run Times recorded in the spec"; the spec (`Docs/Specs/fix-run-length-tuning.md:23`) records only "All in 220–260 s" (no times recorded). Suggested fix: the developer gives the three times for the spec, or the Check is reworded to what was recorded. The AI must not invent times.

Nits:

3. **nit**, `Assets/_Game/Scripts/Waves/SpawnPositions.cs:82-85`. When the fallback fires for several enemies of one group, `FarthestFrom(player, clear)` ignores enemies already placed, so they share one point. The spec allows it ("even if it is closer than 3 units"); never seen with the spec values. Fix if revisited: the farthest clear point not already taken.
4. **nit**, `Assets/_Game/Scripts/Waves/ArenaRun.cs:141-142`. The layout is picked before the config check, so with a bad config the Inspector shows a Layout but no pillars are placed. Noted earlier in this plan; harmless.
5. **nit**, `Assets/_Game/Scripts/Waves/SpawnPositions.cs:61`, `ArenaRun.cs:243`. The pillar-clear grid (1,653 points) is rebuilt for every group although pillars and rules are fixed for the run. Nine times per run, never per frame; optional cache in Awake.
6. **nit**, `Assets/_Game/Scripts/Waves/WaveRun.cs:66-69`. The `WaveDefinition` constructor silently ignores each definition's Group Count (its comment says so). Fix if wanted: throw when any Group Count is not 1.
7. **nit**, `Assets/_Game/Scripts/Waves/WaveConfig.cs:60` (tooltip) and the wave enemy entries. Entry positions are now unused for spawning but still constrain layouts through `LayoutSafety`. An approved decision of this plan, so the F05 tests stay unchanged; future cleanup only.
8. **nit**, `Assets/_Game/Scripts/Waves/WaveRun.cs:8`, `ArenaRun.cs:15`. Doc-comment formatting: one overlong line, one ragged break.
9. **nit**, `Docs/Plans/fix-run-length-tuning.md:171`. `Docs/DevLog.md` changed (Session 6 entry and a Session 5 post-merge line) but is not listed under Files outside the plan. Fix: list it with its reason.
10. **nit**, `Assets/_Game/Tests/EditMode/SpawnPositionsTests.cs:338-356` (used at :192). `CountPointsClearOfPillarsAndPlayer` repeats the production grid and pillar formula to compute an expected value. Low risk, since the other property tests check the rules independently. Fix: a hard-coded expected count for the player start and one layout.
11. **nit**, stale doc lines: `Docs/Plans/fix-run-length-tuning.md:12` (Scope check still says "no new or random enemy positions, no scaling enemy counts"; superseded by the amendment line below it); `Docs/Specs/fix-run-length-tuning.md:61` (the "about 330 s" estimate stands next to the measured 220–260 s); `Docs/Backlog.md:20` ("to be tested rather than promised") and `:48` ("enemy counts and spawn positions" still to decide). The plan only required `Backlog.md:49`.

Reviewer's design note, not a finding: up to 8 enemies can be on screen at once (wave 3, group 3), and the Backlog risk row says to "reduce enemy counts" if mixed combat feels unfair. The developer chose these sizes and timed the runs.

No findings: security and safety, project rules (`CLAUDE.md`), serialized files (the `WaveConfig.asset` diff is exactly the 14 expected lines; no `.unity` or `.prefab` change; `.meta` files in Unity 6 format). No existing test was edited (`git diff main --stat -- Assets/_Game/Tests` is empty); red before green is logged for every task.

### Dropped findings

- None dropped. One piece of evidence corrected (finding 1: no `int` overflow at step 0.001; the allocation fails instead).

### Verdict

**Ready for human verification**: verification PASSED for the current files and no blockers. Two should-fix items (1 and 2) and nine nits wait for the developer's choice; if the developer wants any fixed first, the verdict becomes Changes needed and the fixed parts are reviewed again.

### Re-review of the fixes (2026-12-14)

- **My choice:** "Fix both should-fix". Finding 1 fixed in Task 8 (tests first: red "2 of 528", green 528/528); finding 2 fixed by rewording Task 7's Check to what was recorded.
- **Verification (AI check):** `run-tests.ps1 -Manual`, exit 0: "Verification PASSED: compile clean, 528/528 Edit Mode tests passed (16.1 s)." Intentional red tests: none.
- **Reviewer:** one fresh general-purpose subagent (Claude Opus), read-only, scoped to `SpawnRules.cs`, `WaveConfig.cs`, `SpawnGridStepFloorTests.cs` and the changed plan and spec lines. Findings checked against the code by the main session.
- **Result:** findings 1 and 2 resolved as recorded. `ArgumentOutOfRangeException` derives from `ArgumentException`, so a step below 0.1 is caught at `ArenaRun.cs:154`, logged, and the run disabled; nothing else builds `SpawnRules` below 0.1; no existing test edited; red before green confirmed. No blockers, no should-fix.
- **New nits (optional, for my choice):**
  - `Assets/_Game/Scripts/Waves/WaveConfig.cs:34-43`, `SpawnPositions.cs:103-105`: the spawn area fields (Spawn Min/Max X/Y) have no bounds, so a typo such as Spawn Max X = 14000 still makes a grid of about 0.8 million points per group. Confirmed: the four fields have no `[Min]`/range. Fix only if wanted: a point cap in `SpawnRules`, tests first.
  - `Assets/_Game/Tests/EditMode/SpawnGridStepFloorTests.cs:21-23`: the throws do not check `ParamName == "gridStep"`; optional hardening.
  - `Docs/Plans/fix-run-length-tuning.md:36`: the Decisions line says `[Min(0.1f)]`; the code is `[Min(SpawnRules.MinGridStep)]` (same value).
  - `Docs/DevLog.md`: no Task 8 entry yet (added with this re-review).
- **Dropped:** none.
- **Verdict:** **Ready for human verification**: verification PASSED for the current files, no blockers, no should-fix. Plan set to `Status: Reviewed`.
- **Remaining nits:** accepted by me on 2026-12-14, "I accept the remaining documented nits. No further improvements are required for Homework 03." None of the first review's nits 3–11 or the re-review's nits were fixed.

## Human verification

- 2026-12-14, my words in chat: "Human verification is complete, and I am satisfied with the gameplay." "I accept the remaining documented nits. No further improvements are required for Homework 03."

- 2026-12-14, my notes, given in chat during the Homework 03 finalization: I reviewed the new code and scripts and tested the game, looking for errors, unintended behaviour and gameplay issues. I completed three successful runs, all within 220–260 seconds. I accepted the resulting gameplay balance and the final configuration. I reviewed the findings from the independent reviewers, approved the necessary corrections and accepted the remaining non-blocking limitations.

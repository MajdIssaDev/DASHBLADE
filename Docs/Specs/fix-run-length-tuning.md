# Spec: Run length tuning (fix under F05)

## Goal

F05 set a run-length target of "approximately 3–5 minutes, to be tested rather than promised", and nobody has measured it yet. The F05 spec's own estimate of a mistake-free run is about 70 seconds, far short of the target. This fix makes the run length something I can read and then tunes it: a clean win should take about 4 minutes. The arena keeps exactly three waves (extra waves are a Backlog Won't). Instead, each wave arrives in several groups of its existing enemies, so the waves keep teaching what F05 says (lanes, then shots, then both) for longer.

**Amendment (2026-12-14).** After timing the fixed groups ("timing is good"), I asked for variety: each later group of a wave has 1 or 2 more enemies than the group before, at random, and every group appears at random safe positions. Group 1 of each wave keeps F05's size (3, 3, 4) and each wave keeps its enemy kinds. This replaces the fixed positions and the fixed group size; the run gets longer, so criterion 11 is timed again.

## Acceptance criteria

Everything from F01–F11 still holds, except the F05 changes below. "Run" is the run component in `Arena.unity`. It already shows Current Wave, Enemies Left, Run State and Layout in the Inspector, and now also shows **Current Group** and **Run Time** (seconds). A "group" is one appearance of some of a wave's enemies. Group 1 has F05's size (wave 1: 3 Chargers; wave 2: 3 Turrets; wave 3: 2 Chargers and 2 Turrets); each later group of the same wave has 1 or 2 more enemies than the group before, rolled at random once per run. Wave 1 is all Chargers, wave 2 all Turrets, and wave 3 alternates Charger, Turret, Charger… (an even split, one extra Charger when odd). Every group appears at **random positions** that follow the spawn rules: each enemy's centre is at least 2 units of floor from every wall (x between −14 and 14, y between −7 and 7), at least 3 units in x or in y from every pillar centre (2 units of floor beyond the pillar's edge), at least 6 units from the player's centre at the moment the group starts fading in, and at least 3 units from every other enemy of the group. New positions are rolled for every group.

1. **Run Time counts the run.** Starting state: `Arena.unity`, not in Play Mode. Action: enter Play Mode and wait 10 seconds. I see: Run Time starts at 0 and reads about 10 (between 9.5 and 10.5) after 10 seconds.
2. **Run Time stops when the game is paused.** Starting state: a run in progress. Action: press Esc, wait 5 seconds, then Resume. I see: Run Time does not change while paused, and carries on from the same value after Resume.
3. **Run Time freezes at the end.** Starting state: a run in progress. Action: reach Defeat (lose the last heart), note Run Time, wait 10 seconds. I see: Run Time stopped at the moment Run State became Defeat and still shows the same value. The same happens at Victory (criterion 9). Retry starts again at 0.
4. **Wave 1 starts with group 1.** Starting state: Play Mode just started. Action: none. I see: after 2 seconds, three triangles fade in over 0.5 seconds at random positions that follow the spawn rules; Current Wave = 1; Current Group = 1; Enemies Left = 3 (as F05 criterion 5, except the positions).
5. **Clearing a group brings the next group of the same wave.** Starting state: wave 1, group 1, one Charger left, Hearts = 2. Action: destroy it with a dash. I see: Enemies Left = 0; Current Group = 2; Current Wave stays 1 (the HUD still shows wave 1); Hearts stays 2; 2 seconds later 4 or 5 triangles fade in over 0.5 seconds at new random positions; Enemies Left = 4 or 5.
6. **Clearing a group removes the shots.** Starting state: wave 2, group 1 or 2, at least one shot in the air, one Turret left. Action: destroy the last Turret of the group. I see: every shot vanishes at once; Hearts is unchanged; 2 seconds later the next group of hexagons, 1 or 2 more than the group just cleared, fades in at new random positions.
7. **A wave ends with its last group.** Starting state: wave 1, group 3 (the last), one Charger left, Hearts = 1. Action: destroy it. I see: Hearts = 3; Current Wave = 2; Current Group = 1; 2 seconds later wave 2's group 1 fades in (three hexagons at random positions, as F05 criterion 7 except the positions). F05 criteria 7, 9 and 10 now happen when a wave's last group is cleared.
8. **Hearts are restored only between waves.** Starting state: wave 2, group 1, Hearts = 1. Action: clear groups 1 and 2 without being hit. I see: Hearts stays 1 after each of those two group clears; it goes to 3 only when group 3 (wave 2's last group) is cleared.
9. **Victory after the last group of wave 3.** Starting state: wave 3, group 3, one enemy left. Action: destroy it, then wait 10 seconds. I see: Run State = Victory; every shot vanishes; no new enemy appears; Run Time stopped at the moment of the last kill (as F05 criterion 11). In a full run I destroy 39 to 48 enemies: 12 to 15 Chargers in wave 1, 12 to 15 Turrets in wave 2, and 15 to 18 in wave 3 (8 or 9 Chargers and 7 to 9 Turrets).
10. **Group tuning lives in the config asset.** Starting state: not in Play Mode. `Assets/_Game/Config/WaveConfig.asset` shows Wave Pause = 2, Group Pause = 2, Spawn Fade Time = 0.5, Group Count = 3 for each of the three waves, Extra Per Group Min = 1, Extra Per Group Max = 2, Spawn Min X = −14, Spawn Max X = 14, Spawn Min Y = −7, Spawn Max Y = 7, Spawn Min Distance From Player = 6, Spawn Min Offset From Pillars = 3, Spawn Min Gap Between Enemies = 3 and Spawn Grid Step = 0.5. Action: set Group Pause to 6, enter Play Mode and clear wave 1's group 1. I see: the arena stays empty for 6 seconds before group 2 fades in. Then set wave 1's Group Count to 1: clearing wave 1's only group (3 Chargers) starts wave 2, as F05 except the positions. Then set Extra Per Group Min and Max to 0: every group of a wave has group 1's size. (Set them back.)
11. **A clean win takes about 4 minutes.** Starting state: `Arena.unity`, Force Layout = None. Action: play three runs, each won in one try (no Defeat), at my normal pace. I see: Run Time at Victory between 220 and 260 seconds in each of the three runs (not just on average). If not, I pick new values in `WaveConfig.asset` (Group Counts, Group Pause, or Extra Per Group Min/Max) until it holds, and the final values are written into this spec: final Group Counts 3, 3, 3, final Group Pause 2, final Extra Per Group 1 to 2 (the start values, kept). Timing at the fixed groups (before the amendment): "timing is good" (no times recorded). Timing with random groups, 2026-12-14: "All in 220–260 s" (three one-try wins; no times recorded).
12. **Groups grow at random.** Starting state: Play Mode, Force Layout = None. Action: play wave 1 and note Enemies Left the moment each group finishes fading in; then Retry and do it again. I see: group 1 = 3; group 2 = group 1 + 1 or 2; group 3 = group 2 + 1 or 2; the two runs need not match. In wave 3 the Chargers and Turrets of each group differ by at most one, with the extra one a Charger.
13. **Positions are random and safe.** Starting state: Play Mode, any layout. Action: watch at least six groups appear, standing in different places. I see: no enemy appears on or touching a pillar or a wall, none closer than 6 units to me, no two of a group closer than 3 units, and the positions change from group to group.

## Edge cases

- **Pauses:** Wave Pause (2 s) comes before every wave's first group, wave 1 included. Group Pause (2 s) comes before every later group. Nothing else waits.
- **Enemies Left** counts the current group only: the group's size when it appears (group 1: 3, 3 or 4; later groups 1 or 2 more each); 0 during either pause.
- **Group sizes** are rolled once per run, when the run starts; Retry and Menu → Play roll new ones. Extra Per Group Min and Max (1 and 2) are inclusive; equal values give a fixed step, and 0 and 0 give every group group 1's size.
- **Wave 3's kinds** follow the order Charger, Turret, Charger, Turret… for each group. Waves 1 and 2 have only one kind, so every enemy is that kind.
- **Positions** are rolled when a group starts fading in, on a grid of 0.5 units, each enemy picked at random from the grid points that pass every spawn rule and are not too close to the enemies already placed in that group.
- **Spawn Grid Step** is at least 0.1 (review fix, 2026-12-14, my choice "Fix both should-fix"): a smaller value is a config error (logged; the run is disabled), and the Inspector does not go below 0.1. At 0.1 the spawn area has 281 × 141 grid points; a much smaller step would stall every group spawn or fail to allocate the grid.
- **No grid point passes every rule** (never seen with the spec's numbers and layouts; every one of 9,000 simulated eight-enemy groups fitted): that enemy takes the grid point inside the spawn area, clear of every pillar, that is farthest from the player, even if it is closer than 3 units to another enemy. No point clear of the pillars at all is a config error (logged; the run is disabled).
- **Current Group** is 1 to the wave's Group Count; it goes up the moment a group is cleared, and back to 1 when a wave is cleared. It reads 1 during the first pause.
- **A group is cleared** the moment its last enemy starts its death fade, once, even when one dash destroys the last two.
- **At a group clear** (not the wave's last): shots vanish, hearts stay. **At a wave clear** (the wave's last group): everything F05 says about a wave clear, unchanged.
- **Fading-in groups** are harmless, not solid and not destroyable, exactly like a fading-in wave (F05), and their first-attack delay starts when the fade-in ends.
- **Enemies of the previous group still fading out** during the Group Pause count nothing more; they were counted at the hit.
- **Player standing where an enemy would appear** cannot happen: the spawn rules keep every new enemy at least 6 units from the player.
- **Group Count 1** for a wave gives F05's behaviour for that wave (one appearance of 3, 3 or 4 enemies), except that the positions are random. Group Count is at least 1.
- **Run Time** counts game time from the first frame the run is shown (like the Wave Pause, F06): loading is not counted, Esc pause is not counted, and it stops for good at Victory or Defeat. Retry and Menu → Play reload the scene, so it starts again at 0.
- **Defeat during a Group Pause** cannot happen in normal play: every enemy of the cleared group is dead and the shots vanish. If it were reported anyway, the run ends as a Defeat and no further group appears (covered by an Edit Mode test).
- **The HUD** (F07) still shows the wave number only; Current Group and Run Time are Inspector readouts for checking and tuning.

## Examples

Estimate for a clean win at the start values, using F05's own guess of fighting time per appearance (wave 1 ≈ 17.5 s, wave 2 ≈ 18 s, wave 3 ≈ 28 s, fade-in included):

| Part | Seconds |
|---|---|
| 3 Wave Pauses × 2 s | 6 |
| Wave 1: 3 groups × 17.5 s | 52.5 |
| Wave 2: 3 groups × 18 s | 54 |
| Wave 3: 3 groups × 28 s | 84 |
| 6 Group Pauses × 2 s | 12 |
| **Total** | **≈ 208.5** |

That is below 220–260 s, which is why criterion 11 tunes the Group Counts after real runs are timed.

After the amendment: the average run has about 43.5 enemies instead of 30 (wave 1 and 2 groups average 3, 4.5 and 6; wave 3 averages 4, 5.5 and 7), so the fighting time grows by about 45%. With the same per-enemy pace, a clean win that took about 240 s would take about 330 s: likely above 260 s, which is why criterion 11 is timed again.

- Before: wave 2, group 2, Hearts = 1, one Turret left, one shot in the air. I do: destroy the Turret. After: the shot vanishes, Hearts = 1, Current Group = 3, group 3 fades in 2 seconds later.
- Before: wave 3, group 3, one Charger left, Run Time = 231.4. I do: destroy it. After: Run State = Victory, Run Time stays 231.4.

## Out of scope

- A run timer or group counter on the HUD, the pause screen or the ending screens.
- More waves and new enemy types (F05 out of scope; Backlog Won't). Random positions and growing group sizes were out of scope until my 2026-12-14 amendment brought them in.
- Random pillar layouts or arena shapes (the layouts stay hand-made), and group sizes that carry on from one wave to the next.
- Changing Charger or Turret timings (ChargerConfig, TurretConfig), hearts, the dash, or the arena and pillar layouts.
- Saving run times or best times.

## Context for the agent (optional)

Read first: `CLAUDE.md`, the F05 spec, `WaveRun`, `WaveDefinition`, `WaveConfig`, `ArenaRun`, `RunClock`, and `WaveRunTests`.

- The group rules belong in the plain C# `WaveRun` (CLAUDE.md: wave state is a plain class with Edit Mode tests). With one group per wave it must behave exactly as today, so every existing `WaveRunTests` test keeps passing unchanged.
- The Run Time rule (count while playing, freeze at the end) is a small plain C# class; `ArenaRun` steps it with the `RunClock` step it already computes.
- Asset values change only through `unity command component set_field`, then `File/Save Project`.

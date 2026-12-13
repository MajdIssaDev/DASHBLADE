# Spec: F09 Dash impact polish

## Goal

A successful slash should feel like it landed. When the dash kills an enemy, the enemy flashes solid white and a small white shockwave ring bursts out from it, before the enemy fades out, so a kill reads as a hit at a glance and the player feels fast, precise and powerful while chaining kills (HLD target experience). The game is already understandable without these effects (F02 fade, F07 dash-ready nose); F09 only reinforces it.

Revised 2026-12-13 after my first Play Mode check: the flash was too quick (now 0.2 s instead of 0.1 s), and a mini-shockwave was added.

## Acceptance criteria

1. **A kill flashes, then fades.** Starting state: `Test_DashAndHearts` scene, Play Mode just started, player at (−10.5, 0) facing right, nose red (as F02 criterion 1). Action: left-click once. I see: the dummy at (−7.5, 0) turns solid white the moment the dash reaches it, stays white for 0.2 seconds, then fades from its normal red to transparent over 0.3 seconds, and is gone 0.5 seconds after the hit. The player still stops at (−5.5, 0) and the nose is red again the moment the dash ends.
2. **Every enemy killed in one dash flashes.** Starting state: player at (−0.5, 0) facing right, nose red (as F02 criterion 3). Action: left-click once. I see: both dummies at (2, 0) and (3.5, 0) flash white for 0.2 seconds each from the moment the dash reaches each one, then fade out over 0.3 seconds; the nose is red at once.
3. **Chargers and Turrets flash.** Starting state: `Arena` scene, a wave in progress. Action: dash through a resting Charger, then (in wave 2 or 3) through a Turret. I see: each turns solid white for 0.2 seconds, then fades out over 0.3 seconds; the nose is red at once after each.
4. **A destroyed shot does not flash.** Starting state: a Turret shot is flying at the player; player facing it, nose red. Action: left-click to dash through the shot and nothing else. I see: the shot fades out over 0.3 seconds with no white flash and no shockwave ring; Hearts unchanged; the nose stays grey for 1 second (a miss, as F04 criterion 14).
5. **Shot and Turret in one dash.** Starting state: a shot has just been fired; player facing the Turret within 4 units, with the shot between them, nose red. Action: left-click once. I see: the Turret flashes white for 0.2 seconds, a shockwave ring bursts from it, and it fades; the shot fades without flashing and without a ring; the nose is red at once.
6. **A flashing enemy is already dead.** Starting state: 3 hearts; a Charger charging at the player along its locked lane. Action: dash through the Charger. I see: it flashes white and fades; while it is white it does not block walking, the dash or other dashes, cannot be hit again and does not cost a heart; Hearts stays 3.
7. **The last enemy's flash does not delay the wave.** Starting state: `Arena` scene, one enemy left in a wave. Action: kill it with a dash. I see: the next wave (or victory after wave 3) starts at the same moment as before F09; the wave counts the kill at the hit, not when the flash, ring and fade end.
8. **Flash tuning lives in the config asset.** Starting state: not in Play Mode. `Assets/_Game/Config/DeathFadeConfig.asset` shows Fade Time = 0.3, Flash Time = 0.2 and Flash Colour = white (R 255, G 255, B 255, A 255). Action: set Flash Time to 2, enter Play Mode and kill a dummy. I see: it stays white for 2 seconds, then fades over 0.3 seconds. Then set Flash Time to 0 and kill a dummy: it fades over 0.3 seconds with no flash, exactly as before F09. (Set it back to 0.2.)
9. **A kill sends out a mini-shockwave.** Starting state: as criterion 1. Action: left-click once. I see: at the moment the dash reaches the dummy (together with the white flash), a thin white ring outline appears at the dummy's edge (1 unit across), grows to 3 units across while fading to transparent over 0.25 seconds, and is then gone. Its line is as thin as the Turret's orange warning ring. It stays centred where the dummy died, even though the player moves on.
10. **Every kill in one dash has its own ring.** Starting state: as criterion 2. Action: left-click once. I see: one ring bursts from each dummy, each starting the moment the dash reaches that dummy.
11. **The ring is only a picture.** Starting state: 3 hearts; a Charger and a Turret close together in `Arena`. Action: kill one so that its ring sweeps over the other enemy, a shot or the player. I see: nothing else is hit, destroyed, pushed or damaged by the ring; the ring draws under enemies and the player, like the Turret warning ring.
12. **Shockwave tuning lives in the config asset.** Starting state: not in Play Mode. `DeathFadeConfig.asset` shows Shockwave Time = 0.25, Shockwave Start Width = 1, Shockwave End Width = 3 and Shockwave Colour = white (R 255, G 255, B 255, A 255). Action: set Shockwave Time to 2, enter Play Mode and kill a dummy. I see: the ring takes 2 seconds to grow from 1 to 3 units across and fade out. Then set Shockwave Time to 0 and kill a dummy: no ring appears. (Set it back to 0.25.)

## Edge cases

- **Paused during the flash or ring:** the flash, the ring and the fade follow game time (F02 rule for timers). With Esc pressed during the white phase, the enemy stays white and the ring stops growing while paused; after Resume they carry on. Easiest to see with Flash Time = 2 and Shockwave Time = 2 (criteria 8 and 12).
- **Two enemies hit in the same frame:** each runs its own flash, ring and fade.
- **Killed while fading in (not started):** not destroyable, as today: no kill, no flash, no ring.
- **Shots:** never flash and never send out a ring, whether destroyed alone or with an enemy (criteria 4 and 5). Walls still remove shots at once with no fade (F04).
- **Run ends during a flash or ring** (last enemy of wave 3, or the player loses the last heart): they run as normal on game time; nothing waits for them.
- **Flash Time = 0:** no flash. **Shockwave Time = 0:** no ring. Both 0: identical to the pre-F09 behaviour.
- **Ring and enemy lifetimes:** the ring (0.25 s) is independent of the enemy: it is not removed with the enemy and is not tied to its fade.
- **Total time on screen:** an enemy is gone 0.5 seconds after the hit (0.2 flash + 0.3 fade), instead of 0.3 seconds. F02 and F04 still hold: their "fades out over 0.3 seconds" now starts after the 0.2-second flash.

## Examples

- Before F09: dash through a dummy → it fades from red to transparent over 0.3 s and is gone at 0.3 s.
- After F09: dash through a dummy → it is white from 0 to 0.2 s, fades from red to transparent from 0.2 to 0.5 s, and is gone at 0.5 s; a white ring grows from 1 to 3 units across and fades out from 0 to 0.25 s.
- After F09: dash through a shot only → it fades over 0.3 s with no white and no ring; nose grey for 1 s.

## Out of scope

- Hit pause, screen shake, spark sprites, slash arc, cyan dash trail, sounds (F08, F10; not chosen for F09).
- A flash or ring on the player when hit (F03 protection blink stays as it is).
- A flash material or shader that turns coloured sprites white. F09 sets the sprite's colour, which turns the current white placeholder shapes white. **F08 note:** coloured AI-made sprites will need a flash material for the flash to stay white.
- Changes to kill rules, timings of the dash, waves or HUD.

## Context for the agent (optional)

- `Assets/_Game/Scripts/Combat/DashTarget.cs` (kill, collision off, `Killed`, fade), `KillFlashTimeline.cs`, `DeathFadeTimer.cs`, `DeathFadeConfig.cs`.
- `Assets/_Game/Scripts/Enemies/TurretRingView.cs` and the Turret prefab's `Ring` (LineRenderer ring outline: line width 0.1, sorting order −1, its material).
- `Assets/_Game/Scripts/Waves/ArenaRun.cs` counts deaths on `DashTarget.Killed` (criterion 7).
- Enemy prefabs: Charger and Turret have Counts As Kill on; Projectile has it off.
- Decisions: `Docs/Plans/F09-dash-impact-polish.md`.

# Spec: F12 Combat impact feedback

## Goal

A dash that kills should feel like the blade meets a body, not like passing through air. While the hero overlaps an enemy it just killed, the dash gets sluggish, and the screen shakes briefly at the hit. Walking over the body of a killed enemy is a little sluggish too. This supports the HLD's target experience: "fast, precise and powerful while chaining kills". It adds to F09's flash and ring. Where the dash ends, what it kills and how enemies behave stay the same.

## Acceptance criteria

**The dash over a body**

1. **A kill has resistance.** Starting state: `Test_DashAndHearts`, Play Mode just started, player at (−10.5, 0) facing right. Action: left-click once. I see: the hero pushes through the dummy at (−7.5, 0) at a third of the dash speed while the two bodies overlap (2 units, 0.18 s instead of 0.06 s), then goes on at full speed. It stops at (−5.5, 0) as before. The whole dash takes 0.27 s instead of 0.15 s.
2. **Visible in slow motion.** Starting state: as criterion 1, with Duration = 2 in `DashConfig.asset`. Action: left-click once. I see: the hero moves at 2.5 units per second, at about 0.83 while it overlaps the dummy, then at 2.5 again. The dash takes 3.6 s. (Set Duration back to 0.15.)
3. **Two bodies are not slower than one.** Starting state: player at (−0.5, 0) facing right, dummies at (2, 0) and (3.5, 0). Action: left-click once. I see: both die, the speed is a third over both, never less, and the hero stops at (4.5, 0) after 0.36 s.
4. **No kill, no drag.** Action: dash and miss, or dash through a shot only. I see: the dash takes 0.15 s as before, and the screen does not shake.
5. **Safe to the end.** Starting state: `Arena`, 3 hearts. Action: dash through an enemy while a Charger or a shot reaches me. I see: no heart lost until the dash ends, also during the slow part.

**Walking over a body**

6. **Walking is a little sluggish.** Starting state: `Test_DashAndHearts` with Fade Time = 2 in `DeathFadeConfig.asset`; kill the dummy at (−7.5, 0) as in criterion 1. Action: hold A to walk back over it. I see: Velocity (−6, 0), about (−4, 0) while the hero overlaps the fading body, and (−6, 0) again once they are apart or the body is gone. (Set Fade Time back to 0.3.)

**Screen shake**

7. **A kill shakes the screen.** Starting state: `Arena`. Action: dash through an enemy. I see: at the hit the picture jolts along the dash direction by at most 0.2 units (11 pixels at 1920 x 1080), and is still again after 0.15 s.
8. **HUD and aim stay steady.** Action: kill enemies while the cursor rests in one place. I see: hearts, wave and dash bar do not shake, and the hero's facing and the next dash go exactly to the cursor.
9. **Shakes do not add up.** Action: kill two enemies in one dash, or chain kills quickly. I see: each kill starts the shake again, but the picture never moves more than 0.2 units.

**Early clicks**

10. **An early click counts after a kill.** Starting state: `Arena`. Action: dash through an enemy and click again in the last 0.1 s of that dash. I see: the next dash starts on the frame the first one ends, towards the cursor at that moment.
11. **Other early clicks do not.** Action: click earlier than that, or during a dash that kills nothing. I see: no second dash, as before.

**Everywhere**

12. **Tuning lives in config assets.** `DashConfig.asset` shows Speed Over Body = 0.333 and Early Click Time = 0.1. `PlayerConfig.asset` shows Speed Over Body = 0.667. `ShakeConfig.asset` shows Shake Distance = 0.2, Shake Time = 0.15 and Shake Swings = 2. Action: set both Speeds to 1, Early Click Time to 0 and Shake Distance to 0. I see: the game plays exactly as before F12. (Set them back.)
13. **The same at every frame rate.** The dash from criterion 1 takes 0.27 s and ends on the same point at 30, 60 and 144 frames per second.
14. **Nothing else changed.** Kill rules, enemies, waves, the flash, the ring, sparks, sounds, pause and endings work as before. All Edit Mode tests pass. No Console errors.

## Edge cases

- **Hitting only the edge:** the hit circle is wider than the body. If the bodies overlap for a shorter stretch, the drag is shorter. If they never overlap, there is no drag; the kill and the shake stay.
- **The dash ends inside a body** (enemy near the end of the path, or a wall behind it): it stops at the same point as before. The next dash starts at full speed, because only enemies killed by the current dash slow it.
- **Walking over two bodies at once:** the same speed as over one.
- **Paused:** the dash, the drag and the shake freeze and carry on after Resume. A remembered early click is forgotten.
- **Early click during the Start Lockout** (first 0.5 s, and after the Resume button): dropped, as every click then.
- **Several early clicks:** at most one more dash.
- **The last enemy of the run:** the shake ends normally. The ending panel appears 1 s after the kill, as before.
- **Player defeated:** no shake. A remembered click is forgotten.
- **Shots:** no drag and no shake, whether destroyed alone or together with an enemy.
- **Window with another shape:** the black bars do not shake.

## Examples

- Before: dash through one dummy, 5 units in 0.15 s at a constant 33.3 units per second.
- After: 3 units at 33.3 units per second (0.09 s) and 2 units at 11.1 (0.18 s), together 0.27 s. The hero stops at the same point.
- Before: click 0.2 s after starting a dash with a kill; that click came after the dash and started the next one. After: the dash still runs (0.27 s), the click is remembered, and the next dash starts at 0.27 s.

## Changes to earlier specs

I decided these on 2026-12-26. The old specs get a note that points here.

- **F02:** "Speed is constant" and the 0.15 s of criterion 1 now hold only without a kill. "Click during a dash: ignored and not remembered, even if the dash gets a kill" and "Remembering early clicks" (out of scope there) are replaced by criteria 10 and 11.
- **F07:** the dash bar is empty for the whole dash, so after a kill for 0.27 s instead of 0.15 s.

## Out of scope

- Hitstop, slow motion of the whole game, enemies pushed back, blood or debris, new sounds or images.
- Shake or drag when the hero is hit, when a shot is destroyed, or when a Charger hits a wall.
- An options menu for the shake.
- Changes to enemies, waves, dash distance, hit width or cooldown.

## Context for the agent (optional)

- `PlayerDash.cs`, `DashRules.cs`, `DashConfig.cs`, `DashTarget.cs`, `PlayerMovement.cs`, `PlayerAim.cs`, `CameraLetterbox.cs`.
- The hero and all enemies are circles 1 unit wide (the dummies in `Test_DashAndHearts` are 1-unit squares and count as such circles), so two bodies overlap while their centres are less than 1 unit apart. The hit circle is 1.25 units wide, so the kill happens at 1.125 units.

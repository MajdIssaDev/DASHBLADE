# Spec: F08a Actors

## Goal

The hero, the Charger, the Turret and its shot stop being plain shapes and look like one game in the approved style (`Docs/ArtStyle.md`, style v1). The player should recognise at a glance who is who, where the hero is aiming, whether the dash is ready, and what is dangerous. Nothing about how the game plays changes.

## Acceptance criteria

All in the `Arena` scene at 1920 x 1080 unless a criterion says otherwise. 1 unit is 54 px on screen.

1. **The hero.** Starting state: Play Mode just started. Action: move the mouse around the hero. I see: the masked swordsman instead of the white circle; the point of his mask always points at the cursor; his body is 1 unit wide; only the scarf and other thin trim reach further.
2. **The dash gem.** Starting state: dash ready. Action: dash and hit nothing. I see: a small gem (0.25 units) on the mask's forehead, 0.19 units in front of the hero's centre; the mask's eyes and point stay visible. It is cyan (#2DE2E6) while the dash is ready, and stone (#5A6480) from the dash until 1 second after a miss. After a kill it is cyan again when the dash ends.
3. **Protection still blinks.** Starting state: 3 hearts. Action: get hit once. I see: the hero blinks between half-transparent and solid every 0.1 seconds for 0.75 seconds; the gem does not blink.
4. **The Charger.** Starting state: wave 1. Action: let a Charger warn and charge. I see: a crimson armoured ram with an ivory point. The point turns with the orange lane, and the Charger runs in the direction it points.
5. **The Turret.** Starting state: wave 2. Action: walk around a Turret. I see: a crimson octagon with an ivory core that never turns and looks the same from every side. The orange ring closes onto its body, 1 unit wide.
6. **The shot.** Starting state: a Turret has fired. Action: watch the shot, then let one hit me. I see: a round orange orb with a lighter centre and an ink outline, 0.4 units wide. It costs a heart when its visible edge reaches the hero's body, not before.
7. **The kill flash turns the whole enemy white.** Starting state: a wave in progress. Action: dash through a Charger, then a Turret. I see: every visible part of the enemy, including its ink outline and ivory parts, is pure white for 0.2 seconds; then it shows its own colours and fades out over 0.3 seconds; it is gone 0.5 seconds after the hit. The white ring is the same as before.
8. **A destroyed shot does not flash.** Action: dash through a shot. I see: the shot fades out over 0.3 seconds in its own colours, with no white.
9. **Arrivals and defeat still fade.** Action: watch a group arrive; later lose the last heart. I see: new enemies fade in over 0.5 seconds with their new art; on defeat the hero and the gem fade out together over 0.3 seconds.
10. **Readable at game size.** Starting state: wave 3, enemies and shots on screen. I can tell the hero, a Charger, a Turret and a shot apart at once, see where each Charger points, and see whether my dash is ready.
11. **One look.** The three character sprites, shown side by side with the anchor (`player_idle.png`), look like one game: the same line thickness, colours and shading.
12. **Import settings.** Starting state: not in Play Mode. In the Inspector the five sprites in `Assets/_Game/Art/Sprites/` show: Sprite (Single), 128 pixels per unit, Bilinear, no compression, alpha is transparency, mip maps on, max size 2048.
13. **Origins are recorded.** Every new file in `Assets/_Game/Art/` has a line in `Docs/AssetLog.md`. The untouched originals of the three generated sprites are in `ArtSource/`, and their prompts are in `Docs/ArtStyle.md`, word for word as pasted.
14. **Nothing else changed.** Colliders (radius 0.5 on the hero, the Charger and the Turret; 0.4 units wide on the shot), every existing config value and all rules are as before. All Edit Mode tests pass, and a run from start to victory or defeat gives no Console errors.

## Edge cases

- **Killed while fading in:** still not possible, as today; no flash.
- **Paused during the flash:** the enemy stays white until the game resumes (F09 rule).
- **Two enemies killed in one dash:** each flashes on its own; other enemies keep their colours.
- **Flash Time = 0:** no white at all, only the fade (F09 rule).
- **The flash material is missing from the config:** the enemy still fades and is removed; the Console shows an error naming the missing field.
- **Hero hit while the dash is not ready:** the hero blinks and the gem stays stone.
- **Trim outside the collider** (scarf, fins): only a picture. It never blocks, hits or gets hit.
- **Collider outside the picture** (Charger): the round collider is wider than the wedge, by about 0.26 units on each side at the centre, so a hit there can land just beside the art. The old triangle had the same kind of gap. Colliders do not change; if it feels unfair, the picture's size changes.
- **The image tool returns a wrong result** (solid background, wrong direction, off-palette colours): one thing changes in the saved prompt and a line goes into Prompt notes. Nobody rewords the prompt inside the tool.

## Examples

- Before: a kill turns a red triangle white by tinting it. The same tint on the new art would change nothing, because white is the tint that shows a sprite's own colours. After: the flash replaces every visible pixel with white for 0.2 seconds.
- Before: nose square, scale 0.25, 0.375 units from the centre, red or grey. After: gem image 32 x 32 px at 128 pixels per unit, scale 1, still 0.25 units wide, 0.19 units from the centre, cyan or stone.
- A shot is 128 x 128 px, drawn at scale 0.4: 0.4 units, about 22 px on screen, with an outline of about 2 px.

## Image subjects

I chose these designs on 2026-12-25. Each prompt is the subject, then the style block and the sprite tech block of style v1, word for word. The Charger and Turret subjects below are the first versions; their corrected prompts (no cyan) are in `Docs/ArtStyle.md`, with the reason in Prompt notes.

- **`player_idle.png`** (the anchor, nothing attached): already saved in `Docs/ArtStyle.md`.
- **`enemy_charger.png`** (attach the anchor): *An ancient armoured ram machine seen from straight overhead, pointing straight up. Its body is a sharp wedge of heavy crimson plates, narrow at the front and widest at the back. One ivory ram point forms the tip at the top. Two short stone-grey fins stick out at the back, one on each side. It has the same line thickness, colours and shading as the attached image, but it is a machine, not a person.*
- **`enemy_turret.png`** (attach the anchor): *An ancient octagonal war machine seen from straight overhead. Heavy crimson armour plates form a regular octagon on a stone-grey rim, with eight short, equal, dark vents, one in the middle of each side. One round ivory core sits exactly in the centre. It looks the same from every side and has no barrel. It has the same line thickness, colours and shading as the attached image, but it is a machine, not a person.*

## Out of scope

- Arena background, walls, pillars, door, lanterns, the Charger lane and Turret ring, dash trail and hit effects (F08b). Until then the new sprites stand on today's plain arena.
- Menus, HUD, font, app icon, Credits screen (F08c). All sound (F08d).
- Animation frames, squash and stretch, footsteps, extra enemy or hero designs.
- New art for the red test dummies in `Test_DashAndHearts` (a test scene that is not in the build).
- Changes to colliders, tuning, timings, rules or the shockwave ring.

## Context for the agent (optional)

- `DashTarget.cs`, `KillFlashTimeline.cs`, `DeathFadeConfig.cs`: the flash and fade. `PlayerHealth.cs`: blink and defeat fade. `DashReadyIndicator.cs`: gem colours. `Charger.cs:321`: the art must point up. `Projectile.cs`: sprite and collider are 1 unit at scale 1. `ArenaRun.cs`: arrival fade.
- `Docs/ArtStyle.md` (palette, sizes, blocks, budget) and the Assets section of `CLAUDE.md`.
- F09's spec asked for this: "coloured AI-made sprites will need a flash material for the flash to stay white."

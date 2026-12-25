# Spec: F08b Arena and effects

## Goal

The arena stops being an empty dark screen with grey blocks and becomes an old stone ruin lit by lanterns, in the approved style (`Docs/ArtStyle.md`, style v1). A dash should feel fast and a hit should feel strong, while warnings stay the clearest thing on the floor. Nothing about how the game plays changes.

## Acceptance criteria

All in the `Arena` scene at 1920 x 1080 unless a criterion says otherwise. 1 unit is 54 px on screen.

1. **The floor.** Starting state: Play Mode just started. I see: worn square stone slabs in dark slate covering the whole 32 x 18 unit floor, with thin dark joints and a few cracks. Nothing on it looks like a wall, a hole or a warning. It contains no orange, crimson, cyan or amber.
2. **The walls.** I see: square stone blocks, 1 unit each, along all four walls, not stretched, some with cracks. The hero, Chargers and shots stop at the walls exactly where they did before.
3. **The door.** I see: a heavy closed door, 1 x 2 units, in the middle of the left wall. It is still solid.
4. **The pillars.** Action: start several runs. I see: square stone pillars that fill exactly 2 x 2 units and look clearly solid, in three crack patterns picked at random for each pillar. The hero stops at their visible edge.
5. **The lanterns.** I see: 8 lanterns, two on each wall: top and bottom at 8 units left and right of the middle, sides at 5 units above and below the middle. Each has a soft amber glow 3 units wide that reaches 1 unit onto the floor. None is behind the hearts, the wave text or the dash bar, and I never mistake one for a warning.
6. **The Charger's lane.** Starting state: wave 1. Action: let a Charger warn. I see: see-through orange chevrons, 1 unit wide and one per unit, from the Charger to the wall or pillar it will hit, pointing the way it will run. They light up from the Charger to the wall in 1 second. The lane has no border lines and no hard ends: it starts at the Charger's edge and grows to full strength over 2 units, and fades over the last 0.75 units before the wall. The whole lane appears over 0.15 seconds when the warning starts, and fades out where it was over 0.15 seconds when the warning ends. The chevrons keep their shape at every lane length. Width, length and warning time are as before. (Changed on 2026-12-25 at my request; see decision 14 in the plan.)
7. **The Turret's ring.** Starting state: wave 2. I see: an orange ring with a thin ink edge that closes from 3 units to 1 unit in 0.8 seconds, as before; then the shot is fired.
8. **Afterimages.** Action: dash 5 units through empty floor. I see: 5 cyan shapes of the hero, one per unit, starting where the dash began. Each fades out over 0.25 seconds. A shorter dash leaves fewer; a dash straight into a wall I already touch leaves none.
9. **The slash.** Action: dash through an enemy or a shot. I see: one ivory and cyan arc in front of the hero at the first hit, which fades out over 0.15 seconds. A dash that hits nothing shows no arc.
10. **Hit sparks.** Action: dash through an enemy, then through a shot. I see: 8 ivory shards fly out evenly from the enemy, and 4 smaller ones from the shot. They fly up to 1.5 units and are gone after 0.3 seconds. The white flash, fade and white ring are the same as before.
11. **Warnings stay on top.** Starting state: wave 3. I see: afterimages, the slash and sparks are always under the warnings, enemies, shots and hero, and never hide one. I can tell the hero, a Charger, a Turret, a shot, a lane and a ring apart at once on the new floor.
12. **Outside the walls** the narrow strips at the left and right of the picture are ink (#0D0F16).
13. **Import settings.** Starting state: not in Play Mode. In the Inspector the 12 new sprites in `Assets/_Game/Art/Sprites/` show: Sprite (Single), 128 pixels per unit, Bilinear, no compression, alpha is transparency, mip maps on, Mesh Type Full Rect on the wall and the two lane sprites, max size 2048 (4096 for the floor).
14. **Origins are recorded.** Every new file in `Assets/_Game/Art/` has a line in `Docs/AssetLog.md`. The untouched original of the floor is in `ArtSource/`, and its prompt is in `Docs/ArtStyle.md`, word for word as pasted.
15. **Nothing else changed.** Wall, door and pillar colliders have the same place and size, and every existing config value, warning time and rule is as before. All Edit Mode tests pass, and a run from start to victory or defeat gives no Console errors.

## Edge cases

- **Dash cut short by a wall:** one afterimage for every whole unit started. A 2.4 unit dash leaves 3 (at 0, 1 and 2 units).
- **Two or more hits in one dash:** one slash arc, at the first hit; every destroyed target gets its own sparks.
- **Paused:** afterimages, arc and sparks freeze and carry on after Resume, like the flash and the ring.
- **Shots removed because a group or wave was cleared:** no sparks and no arc, because the dash did not hit them.
- **A shot that hits the hero or a wall:** no sparks.
- **Defeat, or Retry, while effects are showing:** they finish fading; Retry starts with none.
- **Lane shorter than 1 unit:** the last arrow is cut off at the wall; nothing is squeezed.
- **Short lane:** the two fades get shorter (at most half and a quarter of the lane), so its middle is always fully shown.
- **A Charger is destroyed, or the hero is defeated, during a warning:** the lane fades out where it was.
- **Lane still turning with the player:** the arrows turn with it and do not slide along the strip.
- **An effect's sprite, prefab or config is missing:** the dash, kill or warning still works; the Console shows an error naming the missing field.
- **The image tool returns a wrong result** (3:2 instead of 16:9, bright slabs, a symbol, rubble): a wider or taller image is cropped; for anything else one thing changes in the saved prompt and a line goes into Prompt notes.

## Examples

- Before: a 5 unit dash takes 0.15 seconds and leaves nothing. After: shapes at 0, 1, 2, 3 and 4 units; the hero stands at 5; the last shape is gone about 0.25 seconds after it appeared.
- Before: `ChargerLaneView` stretches a 1 x 1 square to 6.4 x 1, which would stretch an arrow 6.4 times. After: the strip repeats a 1 x 1 tile, so a 6.4 unit lane shows 6 whole arrows and part of a seventh.
- Before: a pillar is a 1 x 1 square at scale 2. A 256 px pillar image is already 2 units wide, so at that scale it would be 4. After: the image sits on a child at scale 0.5, and the pillar object and its collider stay as they are.

## Image subject

I chose this design on 2026-12-25. The prompt is the subject, then the style block and the **Full frame** tech block of style v1, word for word.

- **`arena_background.png`** (attach the anchor, `player_idle.png`): *The floor of an ancient stone courtyard seen from straight overhead. Large, equal square slabs of dark slate lie in straight rows, about sixteen across and nine down, with thin ink joints. A few slabs have one short crack or a chipped corner, and the slabs near the middle are slightly lighter than those at the edges. The whole floor is calm, flat and low in contrast, in slate and ink tones only. There is no symbol, ring, hole, rubble, step, wall, pillar, lantern or light. It has the same line style as the attached image, but shows no character.*

## Out of scope

- Main menu background, menus, HUD, font, app icon, Credits screen (F08c). All sound (F08d).
- Changes to colliders, tuning, timings, rules, pillar layouts, the kill flash or the shockwave ring.
- A door that opens, moving or flickering lanterns, real 2D lights, screen shake, slow motion.
- Destructible or new props, extra arenas, and different floors per wave.
- New art for the test scenes that are not in the build.

## Context for the agent (optional)

- `ChargerLaneView.cs`, `TurretRingView.cs`: the warnings. `PlayerDash.cs`, `DashPath.cs`: the dash. `DashTarget.cs`, `DeathFadeConfig.cs`, `KillShockwaveView.cs`: what a kill shows. `ArenaRun.cs`: places the pillars. `WallQuery.cs`: anything solid counts as a wall, so art objects must have no collider.
- `KillShockwavePrefabTests`: the kill ring must keep the same material as the Turret's ring.
- Draw order today: strip -2; bar, Turret ring and kill ring -1; walls and pillars 0; door and enemies 1; hero and shots 2; gem 3.
- `Docs/ArtStyle.md` (assets 4, 8-11 and 15, "Scaled objects", budget) and the Assets section of `CLAUDE.md`.

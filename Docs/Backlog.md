# Feature backlog and scope plan

## Backlog (MoSCoW)

Planned work for one student and one semester. No implementation or playtest is claimed here, except where a row says it is completed and verified by me.

- **Must:** needed for the complete game or an explicit course deliverable.
- **Should:** useful polish, planned only after the Musts are secure.
- **Could:** optional, only if time remains.
- **Won't (this semester):** excluded from the plan.

Effort is relative, not a time promise: S = small isolated task; M = several connected tasks; L = highest uncertainty or integration effort. Estimates include checking the result. The Won't estimate describes work being avoided.

| Feature | MoSCoW | Why | Effort (S/M/L) |
|---|---|---|---|
| F01 Movement and aim | Must | WASD movement and mouse aim let the player position for a dash. | S |
| F02 Dash attack and kill recharge | Must | Central mechanic: a dash kills ordinary enemies in one hit. A kill readies the next dash only after the current dash ends. A miss starts a short cooldown while movement remains available. Dash invulnerability and wall stopping are required. | L |
| F03 Hearts and damage protection | Must | Three hearts allow mistakes. Restore them between waves; brief protection after damage prevents overlapping hits from draining all hearts immediately. | M |
| F04 Charger and Turret | Must | Charger warns with a straight lane, then charges. Stationary Turret warns, then fires slow, visible projectiles. Orange warnings appear before damage, supported by shapes and motion. Stuck-Charger fix (built 2026-12-26): a Charger with no room towards the player charges around the pillar. Spec: `Docs/Specs/fix-stuck-chargers.md`; plan: `Docs/Plans/fix-stuck-chargers.md`. | L |
| F05 Arena and three fixed waves | Must | One arena runs chargers, then turrets, then both. Clear all enemies to advance or win. Target approximately 3–5 minutes, to be tested rather than promised. Run-length fix (completed 2026-12-14): each wave now arrives in 3 groups that grow by 1 or 2 enemies at random and appear at random safe positions, with a Run Time readout; three one-try wins each took 220–260 s; human-verified by me in Play Mode on 2026-12-14. Spec: `Docs/Specs/fix-run-length-tuning.md`; plan: `Docs/Plans/fix-run-length-tuning.md`. | M |
| F06 Menus and endings | Must | Main menu provides Play, control instructions and Quit. Victory and defeat each provide Retry from wave 1, Menu and Quit, completing the game flow. | M |
| F07 Basic HUD and Windows build | Must | Hearts, wave and dash readiness make the rules visible. A Windows build makes the complete game playable outside the editor. | M |
| F08 AI-made visuals, music, SFX and UI | Must | Lesson 12 requires integration. Keep one small visual set, slash/impact sounds, one combat music loop and readable menu/HUD graphics. Follow the HLD's visual direction and preserve warning clarity. Split on 2026-12-25 into F08a–F08d for Home Assignment 04; style guide and asset list: `Docs/ArtStyle.md`. | M |
| F08a Actors | Must (completed 2026-12-25) | Player (the anchor), Charger, Turret, projectile, dash-ready gem and a white kill flash that works on coloured sprites. Merged with pull request #7; human-verified by me. | M |
| F08b Arena and effects | Must (completed 2026-12-25) | Arena background, pillars, walls, door, lanterns, warnings, dash trail and hit effects. Colliders and warning timing unchanged. Merged with pull request #8; human-verified by me. | M |
| F08c UI and credits | Must (completed 2026-12-26) | Menus, HUD, endings, font, app icon, menu background, and a Credits screen in the main menu (new scope for Home Assignment 04, added on 2026-12-25). Merged with pull request #10; human-verified by me. | M |
| F08d Audio | Must (completed 2026-12-26) | About 15 sound effects with random pitch (covers F10), victory and defeat jingles, one combat music loop. Merged with pull request #11; human-verified by me. | M |
| F09 Dash impact polish | Should (completed 2026-12-13) | A brief hit flash or small impact effect can reinforce successful slashes. Core hit feedback must already be understandable without these effects. Built: a killed enemy flashes white for 0.2 s, then fades over 0.3 s, with a thin white shockwave ring at the kill; human-verified by me in Play Mode on 2026-12-13. Spec: `Docs/Specs/F09-dash-impact-polish.md`; plan: `Docs/Plans/F09-dash-impact-polish.md`. | S |
| F10 Extra sound variation | Could | Additional slash or impact variations reduce repetition; one sound for each action already works. Covered by F08d (random pitch). | S |
| F11 Pause menu | Must (added after the prototype, 2026-11-24) | Esc pauses a run in progress; the pause panel offers Resume, Controls, Menu and Quit, so a run can be left without finishing it or closing the window. Spec: `Docs/Specs/F11-pause-menu.md`. | Not recorded |
| F12 Combat impact feedback | Should (completed 2026-12-26) | When I dash through an enemy, the attack should feel like it makes contact instead of passing through without resistance. Options to consider: a very brief hitstop, a momentary slowdown or a subtle impact recoil. Hits and kills should feel satisfying without disrupting the dash mechanics, responsiveness or balance. Adds to F09 (flash and ring), which left hit pause out. Chosen: a sluggish dash and walk over the killed enemy, a short screen shake, and early clicks. Merged with pull request #13; human-verified by me. Spec: `Docs/Specs/F12-combat-impact.md`; plan: `Docs/Plans/F12-combat-impact.md`. | M |
| Excluded expansions | Won't | Multiplayer, open world, procedural levels, bosses, extra weapons, upgrades, branching story, saved progression, extra arenas, enemy types or waves exceed the fixed semester scope. | L |

F01–F07 form the complete playable game using placeholders. F08 is the minimum course-required presentation pass, not a reason to add systems or elaborate animation. F09, F10 and F12 are optional polish.

## Scope plan

These are future checkpoints. Calendar dates and weekly availability were not supplied; use the course schedule to confirm them.

| Deadline | What must be playable | Backlog items |
|---|---|---|
| Home Assignment 02 · Prototype · Lesson 7 | Complete loop from main menu through all three fixed waves to victory or defeat, with retry, menu and quit. Both enemies, dash recharge/miss cooldown, wall stopping, damage protection and HUD work with placeholder shapes. Produce and check a Windows build. | F01–F07 |
| Home Assignment 03 · Agentic Workflow · Lesson 10 | Stable gameplay: check dash hits, misses and wall stops; overlapping damage; wave transitions; both endings; retry resets. Review actual AI-assisted changes and the student's verification against the real Dev Log. Adjust existing enemy counts and timings toward 3–5 minutes. | F01–F07; ongoing Dev Log |
| Home Assignment 04 · Generative Assets · Lesson 12 | Integrate AI-made visuals, music, SFX and UI into the working game. Check that enemies, warnings, hearts and dash readiness remain clear during mixed combat. Keep the asset set small. | F08 plus F01–F07 regression checks |
| Final Project · 3 days before Lesson 14 | Every Must complete. Check the Windows build from main menu through victory and defeat, then retry, return to menu and quit. Resolve blocking bugs and complete the honest Dev Log. Add polish only if the Musts remain stable. | F01–F08; F09, F10 and F12 only if time remains |

**Riskiest Must, and my plan B:** F02 Dash attack and kill recharge. Fast movement can skip enemies or walls, breaking both precision and the chain. First build a small placeholder test with an enemy and a wall. Check a hit, a miss, a wall stop, damage during a dash and consecutive kills. If unreliable, use a straight fixed-length dash, check for enemies and walls along its whole path, and stop at the first wall. Use an open rectangular arena without internal obstacles. Preserve one-hit kills, invulnerability, recharge after the current dash finishes, and the miss cooldown with movement. Keep both enemy types and all three waves.

### Requirements and planning assumptions

- **Requirements:** The assignment requires every HLD section, a complete set of Musts, milestones, a riskiest Must with plan B, and real session logs. The student fixes the game at one arena, two enemy types and three waves, with the combat and menu rules in the HLD. Lesson 12 requires AI-made visuals, music, SFX and UI.
- **Suggested starting assumptions:** Fixed top-down camera; straight dash with direction chosen at click; each unprotected enemy hit removes one heart; retry starts a fresh run at wave 1. Confirm these before implementation.
- **Values still to decide:** Dash distance/duration, miss cooldown, damage-protection duration, warning timing, projectile speed, enemy counts and spawn positions. Tune these in the prototype; do not add systems to fill time.
- **Setup still to confirm:** Lesson 2 lists Unity 6.3.28f1 LTS. Confirm the installed course version, available work time, repository location and actual lesson dates. The run length was measured on 2026-12-14 (`fix/run-length-tuning`): three one-try wins each took 220–260 s, inside the 3–5-minute target.

### Three biggest risks and scope cuts

| Risk | Response and cut |
|---|---|
| F02 collision and recharge fail at dash speed | Test this first and use the plan B above before expanding combat. Avoid custom physics and complex arena geometry. |
| F03–F05 mixed combat feels unreadable or unfair | Limit simultaneous attacks, lengthen warnings and reduce enemy counts before adding effects. Clear lingering attacks between waves before restoring hearts. Keep three waves and both enemy types. |
| Solo workload and F08 asset integration crowd out gameplay | Keep placeholders through Lesson 10, then use a small consistent AI-made set for Lesson 12. Cut F10 first, then F09. Keep the required asset categories and complete menu-to-ending flow. |

These responses are mentor suggestions. They do not change the student's required game rules or claim that testing has happened. After each real work session, the student must record what actually happened and personally write “How I verified it.”

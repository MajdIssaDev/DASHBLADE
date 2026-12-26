# Spec: Stuck Chargers find a way around (fix under F04)

## Goal

The HLD wants "readable attacks" that "make mistakes understandable". Today a Charger that has run into a pillar keeps aiming straight at the hero through it: the charge has no room, ends at once, and it tries the same again until the hero moves. It looks broken, and standing still behind a pillar is safe forever. With this fix a stuck Charger charges around the pillar, with the usual warning, so its next charge can reach the hero.

**My words (2026-12-25):** "make the enemies know how to get to player if they are stuck at a pillar/obstacles, to be able to fix them selves with dashes so their next dashes can get to player."

**Three F04 rules change, only for a stuck Charger:**

- F04 edge case "Charge that cannot move": the charge no longer ends at once; the Charger charges around instead.
- F04 criterion 2: the lane of a charge around an obstacle does not follow the hero for its first 0.6 seconds.
- F04 edge case "Player on top of the Charger when a warning starts": if the Charger is also stuck, its lane is a way out and does not follow the hero who steps off.

## Words used here

- **Stuck:** a warning is about to start, and the Charger touches a wall or pillar and its lane has less than 0.1 units of room, so it cannot move, or not visibly. (If even that little charge would reach the hero, it is not stuck.)
- **Clear path:** from there, a charge straight at the hero, where the hero stands now, would touch the hero before any wall or pillar.
- **Way out:** the charge a stuck Charger makes instead of the one at the hero.

## Acceptance criteria

In `Arena.unity`. Everything from F01–F08b still holds, except the three rules above. To see it easily: wave 1, leave one Charger alive, and stand still with a pillar between us.

1. **It still runs into the pillar first.** Starting state: a pillar is between me and a Charger that is not stuck. Action: stand still. I see: the usual lane and charge up to the pillar, then the 1.5-second rest, as in F05 criterion 13.
2. **Then it charges around.** Starting state: that Charger rests against the pillar. Action: keep standing still. I see: when the rest ends, a lane appears that does not point into the pillar; after 1 second the Charger runs along it until it stops at a wall or pillar, at least 1 unit away.
3. **Its next charge comes at me.** Starting state: the way out has just ended. Action: keep standing still. I see: after the 1.5-second rest a normal lane points at me and reaches me. (In a few spots no single charge gives a clear path; then it needs more than one way out, see criterion 5.)
4. **The way-out lane stays still.** Starting state: the way-out lane has just appeared. Action: walk around for the whole second. I see: the lane does not turn at any moment, and the Charger runs exactly along it.
5. **Standing still behind a pillar does not keep me safe.** Starting state: 3 hearts, one Charger alive. Action: stand still behind a pillar, in at least 3 different places. I see: each time the Charger reaches me, usually within 8 charges, at most 15, and never makes a charge that doesn't move. (Changed after review 1, 2026-12-26; before: "within 8 charges".)
6. **A way out is a normal attack.** Starting state: a Charger on its way out. Action: once stand in its lane, once dash through it. I see: the same orange lane and speed (15 units/second); it costs 1 heart; the dash destroys it.
7. **Other Chargers are unchanged.** Starting state: a Charger that is not stuck. Action: walk during its warning. I see: the lane follows me for 0.6 seconds and then locks for 0.4 seconds, as before.
8. **Tuning lives in the config asset.** Starting state: not in Play Mode. `Assets/_Game/Config/ChargerConfig.asset` shows Way Out Min Length = 1. Its other values are as before: 1, 1, 0.4, 15, 1.5 and 0.15.
9. **The game is still fair.** Action: play one run to victory in one try, and one to defeat. I see: wave 3 is harder to hide from but still fair; Run Time at Victory is 220–260 seconds, the range I set in `fix-run-length-tuning`; no Console errors.

## Edge cases

- **Which way out:** of 36 directions, one every 10 degrees, it takes the shortest charge of at least 1 unit that ends with a clear path. Same situation, same choice; if two are equally short, it takes the first one counted counter-clockwise from the right.
- **No direction ends with a clear path:** it takes the charge of at least 1 unit that ends closest to the hero, but not within Way Out Min Length (1 unit) of a spot where one of its ways out already started or ended, so it does not go back and forth. It forgets these spots when a later way out ends with a clear path, or when every end is near one of them; a normal charge does not change them.
- **No direction has 1 unit of room** (cannot happen in this arena): the charge ends at once and the rest begins, as before.
- **The hero steps into view during a way-out warning:** the Charger finishes this charge first.
- **The hero steps behind a pillar during a normal warning:** nothing special; the Charger charges as far as it can and decides at its next warning.
- **The normal lane has a little room** (0.1 units or more, even less than 1): it is not stuck, so it charges at the hero as before. With less it would warn for a second and not visibly move, so it is stuck.
- **The hero stands on top of a stuck Charger:** the same rule; the way-out lane starts under the hero, who has the usual 1 second to leave.
- **Two Chargers stuck at the same pillar:** each decides for itself; they may choose the same way.
- **Other enemies are not obstacles** (F04): they never block a lane, a way out or a clear path.
- **Outer walls and the door** follow the same rule as pillars. It happens there only when a charge ends at the wall with the hero on top of the Charger: the lane still points into the wall.
- **Killed, or the hero is defeated, during a way-out warning:** as in F04 and F08b.
- **Paused:** nothing is decided or moved.

## Examples

All in game units, calculated by the AI with these rules; the hero stands still.

- **Layout A**, hero at (6, 0), Charger at (12, 0). It runs 1.5 units and stops at the pillar centred at (9, 0), at (10.5, 0). It is stuck: 8 of the 36 directions end with a clear path. It takes the shortest: straight up, 8.5 units, to the top wall at (10.5, 8.5). Its next charge reaches the hero.
- **Layout B**, hero at (6, −3), Charger at (13, −2). It stops at (11.5, −2.2). Way out: down and right (320 degrees), 5.2 units, to (15.5, −5.6). Its next charge reaches the hero.
- **Layout C**, hero at (−9, 0), Charger at (0, 0). It stops at (−4.5, 0). Way out: straight up, 3.9 units, to the next pillar at (−4.5, 3.9). Its next charge reaches the hero.
- **How often** (measured by the AI on 2026-12-26 with the real pillars and rule; hero standing still, 4,500 random starts each). Hero anywhere: 36% reached by the first charge, 97% within 3, all within 7. Hero against a pillar: 23% by the first charge, 83% within 3, 99% within 8, and the slowest needed 15. The 15 is the most that was measured, not a proven limit.

## Out of scope

- Going around a pillar before running into it, short hops, turning during a charge, walking or path planning over several charges.
- Changing the Charger's speed, warning, lock and rest times, damage, wave sizes or pillar layouts. If criterion 9 shows the game got too hard, I decide what to change in a separate step.
- Turrets: they still shoot at pillars (F05).
- A different colour or shape for the way-out lane.

## Context for the agent (optional)

Read first: `Charger.cs`, `ChargerLaneAim.cs`, `ChargerAttackCycle.cs`, `WallQuery.cs`, and the F04 and F05 specs. Whether a Charger is stuck is decided by `ChargerWayOut.IsStuck`, from the room `WallQuery.StopDistance` finds.

# Plan: Stuck Chargers find a way around (fix under F04)

- **Status:** Reviewed
- **Approved:** 2026-12-25, "Approved" (my answer to: "Do you approve the plan in `Docs/Plans/fix-stuck-chargers.md`, including these four proposals?")
- **Branch:** `fix/stuck-chargers` (from `main` at `10603b0`, the merge of pull request #8)
- **Spec:** `Docs/Specs/fix-stuck-chargers.md`

## Scope check

- Source: my request during F08b, and my Play Mode result: "works great. except when they are stuck at a pillar/wall, they dont know how to get unstuck". I made it the next item: "Yes, as the next item / The fix gets its own short spec after the merge; F08b stays art only".
- Backlog: "F04 Charger and Turret | Must | Charger warns with a straight lane, then charges."
- HLD: "Charger warns along a straight lane, then charges." Still true. Nothing in the HLD's "Out of scope this semester" touches this.
- F04 "Out of scope" lists "A Charger that walks, chases or turns during its charge; fixed-length charges". This fix does none of these: a way out is a full, straight charge to a wall or pillar.
- Conflicts found: two F04 rules, which this spec changes for a stuck Charger only:
  - F04 edge case: "Charge that cannot move (the Charger is already against the wall it points at): the charge ends at once and the 1.5-second rest begins."
  - F04 criterion 2: "for the first 0.6 seconds the strip and the triangle's tip turn to keep pointing at the player".

## The cause

Found by reading the code and by measuring (2026-12-25; nothing in the project changed):

- `Charger.TrackPlayer` always points the lane straight at the hero. Against a pillar, `WallQuery.StopDistance` returns 0, `BeginCharge` calls `ReportChargeEnded` at once, and the rest begins. Nothing changes until the hero moves.
- F08b did not cause this: it did not change `Charger.cs`, `ChargerLaneAim.cs`, `ChargerAttackCycle.cs` or any collider.
- Outer walls: about 1,400 charges along the real top wall never got stuck. Only pillars cause it, because the hero can stand behind them.

## Decisions

My answers to the AI's questions, 2026-12-25:

1. When: "Only when stuck (Recommended)".
2. How: "Full charge to a wall (Recommended)".
3. Direction: "The shortest charge (Recommended)".
4. Warning: "Stay still the whole second (Recommended)".

AI proposals inside those choices, approved with this plan:

5. **No clear path in any direction** (about 7% of stuck spots): take the charge that ends closest to the hero. Compared with the longest charge and a random one, it did best in a test of 2,100 random starts. (That test was too small: review 1, finding 1. See decision 9.)
6. **36 directions**, one every 10 degrees. 72 gave the same result. It is a constant in the code, like the physics tolerances, because it is not something to tune.
7. **Way Out Min Length = 1 unit**, the Charger's own width, in `ChargerConfig`. It keeps the lane long enough to read.
8. **The Backlog gets no new row**: a fix under F04, noted in that row when it is done, like the run-length fix under F05.

After review 1, 2026-12-26, my words: "Fix all seven / Tests first; criterion 5 becomes "usually within 8 charges, at most 15"":

9. **The Charger remembers where its ways out started and ended** and does not pick an end within 1 unit (Way Out Min Length) of these spots, while no way has a clear path.
10. **Less than 0.1 units of room counts as stuck.** A constant in the code, like the other physics tolerances.

Open: none.

## Tasks

### Task 1: The rule that picks a way out

- **Criteria covered:** 2, 3, 5 (the rule); edge cases "which way out", "no direction ends with a clear path", "no direction has 1 unit of room"
- **Tests first:** `ChargerWayOutTests` (new), against a stub `Dashblade.Enemies.ChargerWayOut`: `static bool TryPick(Vector2 from, Vector2 hero, float reach, float minLength, Func<Vector2, Vector2, float> laneLength, out Vector2 direction)`, which returns false. `laneLength` gives the room from a point in a direction. The tests use a small arena made of the F05 walls and the pillars in `SpecArena`.
  - `StuckAtAPillar_TakesTheShortestChargeWithAClearPath`: the three spec examples: 90 degrees from (10.51, 0); 320 degrees from (11.51, −2.21); 90 degrees from (−4.49, 0).
  - `NeverPicksAChargeShorterThanTheMinimum`: a pocket where the only clear path starts with a 0.5-unit charge; that one is not taken.
  - `NoClearPath_TakesTheChargeThatEndsClosestToTheHero`: a room where every end is blocked.
  - `NoRoomAnywhere_PicksNothing`: false; the caller keeps the old behaviour. May be green against the stub.
  - `SameSituation_SameChoice`: two calls give the same direction, and the first of two equally short ones.
  - `HeroStandingStill_IsReachedWithinEightCharges`: fixed starts on a grid over layouts A, B and C, played charge by charge; none stays stuck. If a start fails, I decide; the test is not loosened.
  Red because the stub never picks a direction.
- **Files:** `Assets/_Game/Scripts/Enemies/ChargerWayOut.cs` (new, plain C#), `Assets/_Game/Tests/EditMode/ChargerWayOutTests.cs` (new).
- **Unity CLI steps:** none.
- **Check:** `run-tests.ps1 -Manual` PASSED.
- **Not in this task:** the Charger itself.
- [x] Done

### Task 2: The Charger uses it

- **Criteria covered:** 1–8
- **Tests first:**
  - `ChargerLaneAimTests` (add, existing tests unchanged), against stubs `Hold(float directionX, float directionY)` and `Release()` that do nothing: `Held_KeepsItsDirection_WhileTheHeroWalks`; `Released_FollowsTheHeroAgain`.
  - `ChargerConfigAssetTests` (new): `Asset_HasTheSpecValues`: Way Out Min Length 1, and the six existing values. Red against a stub property that returns 0.
- **Files:** `ChargerLaneAim.cs` (hold a direction until released); `ChargerConfig.cs` (`Way Out Min Length`, 1); `Charger.cs` (when a warning starts: release, aim at the hero; if the lane has no room, ask `ChargerWayOut` and hold its answer; the wall query is passed in as one stored delegate, so nothing is allocated per frame); the two test files.
- **Unity CLI steps:** `unity command component set_field` for Way Out Min Length on `Assets/_Game/Config/ChargerConfig.asset`, so the value is saved in the asset.
- **Check:** `run-tests.ps1 -Manual` PASSED. AI check in Play Mode, with the hero and one Charger placed by a script as in the three spec examples: positions after each charge within 0.1 units of the spec; the way-out lane keeps its direction while the hero is moved; it costs a heart; a dash destroys it; no Console errors. Also the longest frame while several Chargers pick a way out, measured the same way with and without the fix.
- **Not in this task:** any change to speed, times, waves or layouts.
- [x] Done

### Task 3: Documents

- **Criteria covered:** none (keeps the documents true)
- **Tests first:** none, documents only.
- **Files:** `Docs/Specs/F04-charger-and-turret.md` and `Docs/Specs/F05-arena-and-three-waves.md` (one "Later change" note each that points to this spec; their rules stay as written); `Docs/Backlog.md` (note in the F04 row).
- **Unity CLI steps:** none.
- **Check:** I read the three notes.
- **Not in this task:** the HLD, which stays true as it is.
- [x] Done

### Task 4: The seven findings of review 1

- **Criteria covered:** 5 (changed), 1–7 again
- **Tests first**, in `ChargerWayOutTests`, against stubs that keep the reviewed behaviour (`IsStuck` is true only with no room at all; `TryPick` ignores its new optional list of visited spots):
  - `HeroAgainstAPillar_IsAlwaysReached`: heroes touching every pillar face in A, B and C; reached within 15 charges, at least 95% within 8, no charge under 0.1 units.
  - `HeroAgainstAPillar_LayoutB_DoesNotGoBackAndForth`: the case from finding 1.
  - `NoClearPath_DoesNotReturnToAVisitedSpot`, `ClearPath_ForgetsTheVisitedSpots`.
  - `IsStuck_WithLessRoomThanATenthOfAUnit`, unless that little charge reaches the hero.
  - `HeroStandingStill_IsReachedWithinEightCharges` keeps its assertions; it now plays the charges with the same helper.
- **Files:** `ChargerWayOut.cs`, `Charger.cs`, `ChargerWayOutTests.cs`; the specs of this fix, F04 and F05 (findings 3 and 6).
- **Unity CLI steps:** none.
- **Check:** `run-tests.ps1 -Manual` PASSED; the review's random starts again with the real pillars; AI check in Play Mode; the longest frame with and without the fix (finding 4).
- **Not in this task:** any change to speed, times, waves or layouts.
- [x] Done

## Intentional red tests

None.

## Verification log

- Base check, 2026-12-26: first "Verification NOT RUN: compilation did not finish within 90 s", because Unity waited in a dialog about the scene file (rewritten by the branch switch). I restarted Unity; then with `-Force`: "Verification PASSED: compile clean, 603/603 Edit Mode tests passed (18.2 s)."
- Task 1 red: "Verification FAILED: 9 of 613 Edit Mode tests fail." (`ChargerWayOutTests`: every case except `NoRoomAnywhere_PicksNothing`, which guards the old behaviour)
- Test changed with my approval ("Change 10.49 to 10.51 (Recommended)"): the start position of the layout A example in `StuckAtAPillar_TakesTheShortestChargeWithAClearPath` was 0.01 units inside the pillar, the AI's mistake in this plan. In the game a Charger stops there at x = 10.505. The expected direction did not change.
- Task 1 green: "Verification PASSED: compile clean, 613/613 Edit Mode tests passed (25.2 s)."
- Task 2 red: "Verification FAILED: 3 of 616 Edit Mode tests fail." (`ChargerConfigAssetTests.Asset_HasTheSpecValues`, `ChargerLaneAimTests.Held_KeepsItsDirection_WhileTheHeroWalks`, `ChargerLaneAimTests.Released_FollowsTheHeroAgain`)
- Task 2 green: "Verification PASSED: compile clean, 616/616 Edit Mode tests passed (19.4 s)."
- AI check, Play Mode (a script placed the pillars, the hero and one Charger; twice normal speed): the three spec examples. Layout A: stopped at (10.51, 0.00), way out 90 degrees to (10.51, 8.50), next charge hit the hero. Layout B: (11.50, −2.21), 320 degrees to (15.50, −5.56), hit. Layout C: (−4.50, 0.00), 90 degrees to (−4.50, 3.97), hit. No Console errors or warnings.
- AI check, Play Mode: with the hero moved up and down during the way-out warning, the lane turned 0.0 degrees. A way-out charge cost 1 heart. A dash destroyed a Charger on its way out and cost no heart; a first try missed, because the script started the dash away from the Charger.
- AI check, time: picking a way out takes 0.6 ms on average and 3.9 ms at most (200 tries in the Editor), once per warning and only when stuck. This replaces the frame comparison planned in Task 2, because it measures the new work directly.
- `Way Out Min Length` was set with `unity command component set_field`; the Editor then had to be told to write the asset (`unity command script eval`, saving only this asset). The diff is one line.
- Task 4 red: "Verification FAILED: 8 of 629 Edit Mode tests fail." (`ChargerWayOutTests`: `HeroAgainstAPillar_IsAlwaysReached` in A, B and C, `HeroAgainstAPillar_LayoutB_DoesNotGoBackAndForth`, `NoClearPath_DoesNotReturnToAVisitedSpot`, `ClearPath_ForgetsTheVisitedSpots`, and `IsStuck_WithLessRoomThanATenthOfAUnit` with 0.048 and 0.099. Its other five cases guard behaviour that was already right.)
- Task 4 green: "Verification PASSED: compile clean, 629/629 Edit Mode tests passed (29.4 s)."
- AI check, random starts with the real pillars, walls, wall query and rule (Editor, nothing saved), up to 40 charges each. Hero against a pillar, 4,500 starts: never reached 0, 9 or more charges 41, most 15. Hero anywhere, 4,500 starts: never reached 0, most 7. No charge that missed the hero was shorter than 0.1 units.
- AI check, Play Mode, no Console errors or warnings: the three spec examples as before; the layout B case of finding 1 now hits the hero with charge 7; the way-out lane turned 0.0 degrees while the hero moved, and its charge cost 1 heart; a dash destroyed a Charger on its way out and cost no heart.
- AI check, frame time (finding 4), Play Mode in the Editor: six Chargers, stuck at one pillar, start their warning on the same frame. "Without" means the same Chargers with the choice switched off by the script. Slowest of the frames around that moment, whole main thread: median 6.0 ms with the fix (24 rounds) and 4.9 ms without (23 rounds); longest 12.5 ms with and 17.3 ms without. So about 1 ms more on that one frame, and the longest frames do not come from the fix. The script stopped at its time limit, before the planned 30 rounds each.

For me in Play Mode: criteria 1–7 by eye, and criterion 9 (still fair, and the run time).

## Files outside the plan

- `Docs/DevLog.md`: the session entry (standing rule).

## Review

### Review 1, 2026-12-26

- **Reviewer:** a fresh Claude Opus subagent that saw only the spec, the plan, `CLAUDE.md`, the checklist and the change. The main session then checked every finding against the code and, in the Editor without saving anything, with the real pillar prefab, walls, wall query and rule ("Unity check" below).
- **Verification:** "Verification PASSED: compile clean, 616/616 Edit Mode tests passed (19.4 s). (Recorded 2026-12-26T01:16:43 for exactly these files.)"
- **Verdict: Changes needed** (1 blocker).

| Criterion | Covered by | Result |
|---|---|---|
| 1 Runs into the pillar first | AI check in Play Mode, one example per layout | Pass; by eye for the developer |
| 2 Then charges around | `StuckAtAPillar_...`, `NeverPicksAChargeShorterThanTheMinimum`; AI check | Pass; by eye for the developer |
| 3 Next charge comes at me | AI check, three examples | Pass in the examples |
| 4 Way-out lane stays still | `Held_KeepsItsDirection_WhileTheHeroWalks`; AI check: turned 0.0 degrees | Pass |
| 5 Reached within 8 charges, no charge that doesn't move | `HeroStandingStill_IsReachedWithinEightCharges` passes, but never places the hero against a pillar | **Fails** in some spots (findings 1 and 2) |
| 6 A normal attack | AI check: 1 heart; a dash destroys it | Pass |
| 7 Other Chargers unchanged | Existing `ChargerLaneAimTests` and attack cycle tests; `Released_FollowsTheHeroAgain` | Pass; by eye for the developer |
| 8 Config | `ChargerConfigAssetTests` | Pass |
| 9 Still fair | nothing automatic | For the developer |

**Findings**

1. **Blocker.** `Assets/_Game/Scripts/Enemies/ChargerWayOut.cs:59`: a hero who stands still against a pillar is sometimes never reached, or only after more than 8 charges. When no charge ends with a clear path, the rule takes the end closest to the hero and remembers nothing, so the Charger can go back and forth between the same spots. Evidence, Unity check: in layout B, Charger (0, 1), hero (−6.51, 1.75), it moves between about (−3.50, 2.9) and (−1.4, 3.7) and has not arrived after 40 charges. With the hero touching a pillar, over 4,500 random starts: 34 never arrive in 40 charges, 31 need 9 or more. The code follows the approved edge case exactly; that rule and criterion 5 contradict each other. Suggested fix: when no way is clear, skip ends within 1 unit of a spot this Charger has already used, until it finds a clear path. Unity check, 3,600 starts: never reached goes from 33 to 0, but 38 still need 9 or more (15 at most), so criterion 5's "within 8" must change too. My decision.
2. **Should-fix.** `Assets/_Game/Scripts/Enemies/Charger.cs:246`: a Charger that touches a pillar can count as "not stuck" and make a full warning and a charge of a few hundredths of a unit. The cause: a lane almost parallel to the pillar's face has 0.01 to 0.1 units of room, not 0. Evidence, Unity check: 0.048 units at 10 degrees and 0.019 at 20 degrees; 60 of the 4,500 starts had such a charge. Criterion 5 forbids it; the edge case "a little room" allows it. Suggested fix: less than 0.1 units of room counts as stuck (0 of 3,600 starts left), and correct the edge case.
3. **Should-fix.** `Docs/Specs/fix-stuck-chargers.md:9` and `:45`, `Docs/Specs/F04-charger-and-turret.md:7`: a third F04 rule changes without being listed. If a charge ends at an outer wall with the hero on top of the Charger, the lane still points into the wall, so the next warning is a way out and does not follow the hero who steps off (F04: "until the player is no longer on top of it"). Evidence: `ChargerLaneAim.cs:51` and `:56`; Unity check at the top wall: room 0.000, way out picked. The new spec's edge case "The hero stands on top of a stuck Charger" covers the behaviour, but the list of changed rules, the F04 note and the outer-wall sentence do not. Suggested fix: correct the three texts.
4. **Should-fix.** `Docs/Plans/fix-stuck-chargers.md:71` and `:99`: the frame time with and without the fix, promised in Task 2, was replaced by the time of one decision without my approval, and several Chargers can decide on the same frame. Suggested fix: make the planned measurement.
5. **Should-fix.** `Assets/_Game/Tests/EditMode/ChargerWayOutTests.cs:85`: the "within 8 charges" test never puts the hero against a pillar; the nearest hero point is 0.30 units away. That is why it passes despite finding 1. Suggested fix: add hero points touching the pillars, and the layout B case above.
6. **Should-fix, follows from 1.** `Docs/Specs/fix-stuck-chargers.md:56`, `Docs/Plans/fix-stuck-chargers.md:37`, `Docs/Specs/F05-arena-and-three-waves.md:11`: "all within 8" and "no longer safe" are stated as facts. They came from a sample too small to show finding 1. Correct them with it.
7. **Nit.** `Assets/_Game/Scripts/Enemies/Charger.cs:243`: whether a Charger counts as stuck has no automated test. Moving that decision into `ChargerWayOut` with finding 2 makes it testable.

No findings in: security and safety, maintainability, scope, project rules, serialized files.

**Corrected or dropped:** no finding was dropped. Two of the reviewer's four spots for finding 1 (layouts A and C) loop only in its own calculation; with the real physics they arrive on charge 5. Layout B's loop and the ninth charge in layout A are confirmed.

**My choice:** "Fix all seven / Tests first; criterion 5 becomes "usually within 8 charges, at most 15"". Done in Task 4.

### Review 2, 2026-12-26 (only the changes of Task 4)

- **Reviewer:** another fresh Claude Opus subagent. The main session checked its findings.
- **Verification:** "Verification PASSED: compile clean, 629/629 Edit Mode tests passed (29.4 s)."
- **Verdict: Ready for human verification.** No blocker. All seven findings of review 1 are resolved; two sentences left over from finding 3 were corrected during this review (finding B).

| Criterion | Now covered by | Result |
|---|---|---|
| 5 Usually within 8 charges, at most 15, no charge that doesn't move | `HeroAgainstAPillar_IsAlwaysReached` (A, B, C), `HeroAgainstAPillar_LayoutB_DoesNotGoBackAndForth`, `HeroStandingStill_IsReachedWithinEightCharges`, `IsStuck_WithLessRoomThanATenthOfAUnit`; AI check with the real pillars | Pass; by eye for the developer |
| 1–4, 6–8 | as in review 1, and the Play Mode check repeated after Task 4 | Pass |
| 9 Still fair | nothing automatic | For the developer |

A. **Not confirmed.** `Docs/Specs/fix-stuck-chargers.md:29`: the reviewer's own calculation found rare starts that need 16 to 20 charges. With the real pillars and physics its four starts need 5, 5, 13 and 13, and 16,432 starts close to them need at most 15; none is never reached. Criterion 5 stays as I worded it. The 15 is measured, not proven, as the spec says.
B. **Should-fix, corrected.** `Docs/Specs/fix-stuck-chargers.md:23` and `:68` still said "two rules" and "returns 0".
C. **Should-fix, corrected.** `Docs/DevLog.md`: Session 11 did not have this work yet.
D. **Nit, fixed.** `Assets/_Game/Scripts/Enemies/ChargerWayOut.cs:48` and the spec's edge case "No direction ends with a clear path": the remembered spots are forgotten when a way out has a clear path, not when a normal lane has one. The texts do not say which. No measurable effect in the reviewer's calculation.
E. **Nit, fixed.** `Assets/_Game/Scripts/Enemies/ChargerWayOut.cs:105`: no test notices if the spot where a way out started is not remembered.
F. **Nit, fixed.** `Docs/Specs/F04-charger-and-turret.md:7`: "This replaces the edge case "Charge that cannot move"" says too much. The old rule still applies when I step behind a pillar during a normal warning, or when there is no way out.

**My choice:** "Fix the three nits / I correct two wordings, add one test and rerun all tests; no commit". The wordings of D (spec and code comment) and F are corrected. For E, `NoClearPath_DoesNotReturnToWhereAWayOutStarted` is new; it was green at once, because the code already did this, and its last check shows that a memory without the start gives a different answer. No game code changed, only a comment. "Verification PASSED: compile clean, 630/630 Edit Mode tests passed (29.7 s)."

## Human verification

2026-12-26, my own words, given in chat:

> I manually tested Chargers around pillars, their movement and attack warnings, dash interactions, and normal gameplay through victory and defeat. The stuck Charger issue is resolved, and I observed no new errors or unintended behaviour.

# Plan: F08d Audio

- **Status:** Reviewed
- **Approved:** 2026-12-26, "Approved" (my answer to: "Do you approve the plan in `Docs/Plans/F08d-audio.md`, including these eight proposals?")
- **Branch:** `feature/F08d-audio` (from `main` at `6e52b17`, the merge of pull request #10)
- **Spec:** `Docs/Specs/F08d-audio.md`

## Scope check

- Backlog: "F08d Audio | Must | About 15 sound effects with random pitch (covers F10), victory and defeat jingles, one combat music loop."
- HLD: "AI-made slash/impact sounds, one combat music loop".
- `Docs/ArtStyle.md`: assets 17 to 19. Its list of sound effects and "The main menu stays silent" are used as they are.
- "Out of scope" lists: F06 and F11 exclude volume options; this plan adds none. F08c left "the music credit" to F08d. Conflicts found: none.

## Decisions

**Mine, 2026-12-26 (interview):**

1. Music: "Suno Pro". Gemini is out, because Google's pages neither allow nor forbid publishing a track in a game (the rule in `Docs/ArtStyle.md`).
2. Music flow: "Softer, then fades out" (30% while paused; gone 0.5 s after victory or defeat; the jingle plays alone).
3. Mix: "Warnings and getting hurt" are the loudest, then dash and destroyed enemies, then the rest.
4. Random pitch: "8% on actions only".
5. Stereo: "Slightly left and right" (up to 50%).

**Proposed by the AI, approved with this plan on 2026-12-26:**

6. **Volumes:** warnings and hurt 1.0; dash, destroyed enemies and jingles 0.7; the rest 0.5; buttons 0.35. The music starts at 0.35, and I set its final volume by ear.
7. **Several identical sounds on the same frame** share the volume of one, each from its own side. Otherwise five warnings at once would be five times as loud and crackle.
8. **Player defeated** belongs to the loudest group and has a fixed pitch. It replaces "player hurt" on the last heart. The interview did not cover it.
9. **Dash ready** also plays after a dash that destroyed something, not only after the 1-second wait. It is quiet.
10. **Lengths and times:** warnings at most 0.6 s; the music changes to 30% and back within 0.2 s.
11. **The click is heard to its end** when it loads another scene. It gets its own short-lived object that survives the change.
12. **Credits:** "Code and drawn art" becomes "Code, drawn art and sounds: Claude Code (Claude Opus)", and a new line says "Music: made with AI (Suno)". For this, the test `Credits_NameEveryoneInTheAssetLog` must expect the new lines. It is an existing test, so changing it needed my yes, which I gave with this plan. It stays just as strict.
13. **The sounds only listen.** The game's scripts announce a few more moments through events and know nothing about audio, like the HUD today.

No open `[?]`.

## File list

| File | Length | How |
|---|---|---|
| `sfx_dash.wav`, `sfx_enemy_destroyed.wav`, `sfx_shot_destroyed.wav`, `sfx_player_hurt.wav`, `sfx_player_defeated.wav`, `sfx_dash_ready.wav`, `sfx_charger_warning.wav`, `sfx_charger_launch.wav`, `sfx_charger_wall_stop.wav`, `sfx_turret_charge.wav`, `sfx_turret_shot.wav`, `sfx_group_arrives.wav`, `sfx_wave_cleared.wav`, `sfx_ui_hover.wav`, `sfx_ui_click.wav` | 0.05 to 1 s | code |
| `jingle_victory.wav`, `jingle_defeat.wav` | 2 to 4 s | code |
| `music_combat.ogg` | 2 to 3 min | generate (Suno Pro) |

The first 17 go into `Assets/_Game/Audio/SFX/` (44,100 Hz, 16 bit, mono), the track into `Assets/_Game/Audio/Music/`.

## Generation budget

Music: 2 songs planned, 2 in reserve, at most 4 (`Docs/ArtStyle.md`). As far as I know, one Suno run makes 2 songs, so that is one run and one correction. Suno Pro allows 20 downloads a month.

## Music rights

Read by the AI on 2026-12-26: Suno's Terms of Service, effective 2026-09-03 (https://suno.com/legal/terms). It read about the first half word for word and the rest as a summary.

- Paid plans get commercial rights to songs downloaded through Suno within the monthly number. They stay after cancelling. Free songs and remixes do not get them.
- The terms do not mention games or public repositories. The AI found no rule against either. Suno does not promise that copyright exists in the track.
- Before I pay, I look at the terms myself. The song is made while the paid plan is active, without Remix, and downloaded with Suno's own button.

## Tasks

Task 1 needs me at Suno, Tasks 2 and 4 need my ears and hands. Tasks 2 and 3 can be done while I make the music. Tasks 3 and 5 may go to one Opus subagent at high effort, my standing preference; the main session reads its diff and runs the verification itself.

### Task 1: The music track

- **Criteria covered:** 8, 15 (part)
- **Tests first:** none (choosing a track)
- **Files:** `Docs/ArtStyle.md` (prompt; row 19 names Suno; Gemini's open plan question is closed), `ArtSource/candidates/music_combat_c1.*` and `_c2.*`, `ArtSource/music_combat.*` (saved by me), `Tools/AssetGen/audio.py`
- **Steps:**
  1. The AI saves the prompt in `Docs/ArtStyle.md` (hand drums, low strings, plucked notes; swift, fierce, ancient; instrumental; steady from the first bar) and gives it to me ready to copy.
  2. I subscribe to Suno Pro, make one run (2 songs), download both and save them unedited.
  3. The AI measures length, tempo, loudness and possible loop points. It can't judge how they sound.
  4. I listen and choose one, or ask for one correction to the prompt.
  5. The AI makes the game's copy: cut on a bar line to 2 to 3 minutes, the end blended into the start, saved as Ogg Vorbis. It gives me a short file with only the seam, so I can hear the loop point.
- **Unity CLI steps:** none
- **Check:** the script reports the length, no silence at either end and no jump at the seam. I confirm the seam by ear.
- **Not in this task:** anything in Unity
- [x] Done

### Task 2: The sound effects and jingles

- **Criteria covered:** 1 (that they differ), 2, 3 (equal loudness)
- **Tests first:** none (sounds); length and import settings are tested in Task 4
- **Files:** `Tools/AssetGen/audio.py`; 17 files in `Tools/AssetGen/output/`, which Git ignores
- **How:** made from noise, tones and plucked strings with NumPy, SciPy and soundfile, always the same result. Crisp swishes for the blade, stone and metal for hits, hand drums and a gong for the jingles. Every file gets the same measured loudness.
- **Unity CLI steps:** none
- **Check:** the script reports length, loudness and highest level of every file, no silence at the start and no click at the end. I listen to one file with all 17 in order and to one short simulated fight with music, and accept them or say which ones to change.
- **Not in this task:** anything in Unity
- [x] Done (2026-12-26, my words: "Accept all 17")

### Task 3: The code

- **Criteria covered:** 1, 4 to 7, 9 to 12, and the edge cases
- **Tests first** (compiling stubs first; each is red because the stub returns a default, unless noted):
  - `SoundRulesTests`: `Pitch_StaysWithinEightPercent`, `Pitch_IsFixed_WhenItMustNotVary`, `Pan_IsHalfAtTheSideWalls_AndZeroInTheMiddle`, `Pan_NeverExceedsTheLimit_OutsideTheArena`, `SameFrame_SharesTheVolumeOfOne` (1, 3 and 5 sounds), `FullPool_GivesUpTheOldest`.
  - `MusicLevelTests`: `Starts_AtFullVolume` (green from the start if the stub returns 1), `Pause_GoesToThirtyPercent_InPointTwoSeconds`, `Resume_ComesBack`, `RunOver_IsSilentAfterHalfASecond`, `RunOver_CannotBeUndone` (pausing or resuming afterwards changes nothing).
  - `HeartSoundTests`: `LosingAHeart_IsHurt`, `LosingTheLast_IsOnlyDefeated`, `Refill_IsSilent`.
- **Files:** new in `Scripts/Audio/` (namespace `Dashblade.Audio`): `SoundId.cs`, `SoundConfig.cs`, `MusicConfig.cs`, `SoundRules.cs`, `MusicLevel.cs`, `HeartSound.cs`, `SoundPlayer.cs`, `ArenaSounds.cs`, `CombatMusic.cs`; new `Scripts/UI/ButtonSound.cs`; events only in `Waves/ArenaRun.cs`, `Enemies/Charger.cs`, `Enemies/Turret.cs`, `Enemies/Projectile.cs`; the test classes
- **How:**
  - `SoundPlayer` has 16 audio sources, collects what is asked for during a frame and plays it at the end of that frame. The click is the only sound that outlives a scene.
  - `ArenaSounds` listens to the player, the run, the endings and every enemy and shot the run creates. It plays the kill sounds itself, so they don't stop when the enemy's object is removed after 0.5 s.
  - `ArenaRun` announces: group arrives, wave cleared, Charger created, Turret created, shot fired. `Charger` announces: warning started, charge started, stopped at a wall. `Turret` announces: warning started. `Projectile` shows its dash target, like the enemies do.
  - `CombatMusic` uses real time, because game time stands still in pause and endings.
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual` passes.
- **Not in this task:** scenes; any rule or timing in the scripts that get events
- [x] Done

### Task 4: Files into the project

- **Criteria covered:** 2, 14, 15
- **Tests first:** new class `AudioAssetTests`: `Sound_HasTheRightLengthAndImportSettings` (17 cases: mono, Decompress On Load, ADPCM, length) and `Music_IsStreamingVorbis_TwoToThreeMinutes`. Red because the files are not in `Assets` yet.
- **Files:** the 18 audio files (I copy them in and set the import settings by hand); `AudioAssetTests.cs`; `Docs/AssetLog.md`
- **Steps:** the AI gives me a short list, one folder at a time, reads the result and reports differences.
- **Unity CLI steps:** none that change anything
- **Check:** `run-tests.ps1 -Manual` passes. Every file has a log line.
- **Not in this task:** scenes
- [x] Done

### Task 5: Into the game

- **Criteria covered:** 1, 3 to 13 and 16
- **Tests first:**
  - `SoundConfigAssetTests`: `EverySound_HasItsClip`, `Volumes_FollowTheGroups`, `OnlyActions_VaryTheirPitch`, `MusicConfig_HasTheSpecValues`. Red: no config assets.
  - `AudioSceneTests`: `EveryButton_HasItsSounds` (12 buttons), `Arena_HasSoundsAndMusic`, `Menu_HasNoMusic`, `EachScene_HasOneListener` (green from the start). Red: nothing in the scenes.
  - `Credits_NameEveryoneInTheAssetLog` in `UiSceneTests` expects the two new lines (decision 12). Red: the old text.
- **Files:** `MainMenu.unity`, `Arena.unity`, `Config/SoundConfig.asset`, `Config/MusicConfig.asset`, the two test classes, `UiSceneTests.cs` (only the expected Credits lines and their number)
- **Unity CLI steps:** `asset create` for the two configs; `gameobject create`, `component add` and `component set_field` in both scenes, or `script eval` with the Editor's own functions where no command fits (as in F08c); `scene save`
- **Check:** `run-tests.ps1 -Manual` passes with no names left under Intentional red tests. AI check in Play Mode: a log of every sound with its time, side, pitch and volume through one full run, pause, both endings, Retry and Menu; the level of the music over time; the highest output level in wave 3 stays below 1 (no crackling). No Console errors. The scene diffs show only the listed changes. How it sounds is for me.
- **Not in this task:** a Windows build
- [x] Done

### Task 6: Documents

- **Criteria covered:** 15
- **Tests first:** none
- **Files:** `Docs/AssetLog.md` (18 lines, Credits, Suno's terms and the result for Gemini), `Docs/ArtStyle.md` (rows 17 to 19), `Docs/HLD.md` and `Docs/Backlog.md` only if a line is no longer true, `Docs/DevLog.md`
- **Unity CLI steps:** none
- **Check:** the Credits page, the asset log and the spec name the same tools.
- **Not in this task:** the final check of all assets (`chore/hw04-finalization`)
- [x] Done

## Changes to the plan's files and steps

- **Task 1, music tool (2026-12-26, my words: "i will be using gemini to make music"):** the track comes from the Gemini app, not Suno Pro. This replaces decision 1, the Suno lines in "Music rights", "Generation budget" and Task 1, and the Suno part of criterion 15. Google's pages neither allow nor forbid publishing a track in a game; I use it knowing that. Everything else about the track stays (2 to 3 minutes, steady, loops). Still 2 tracks planned and at most 4.
- **Task 4, music import (exception, 2026-12-26, my words: "Automate the remaining music import instead of asking me to do it manually."):** the AI copied `music_combat.ogg` into `Assets/_Game/Audio/Music/` and set its import settings with the Editor's `AudioImporter`. `CLAUDE.md` says I do this by hand; the exception covers this one file and the rule stays. The official assignment does not require it ("by hand in the Inspector is fine"). I imported the 17 sound files myself.
- Task 1: the AI, not I, saved the two copies of the original in `ArtSource/` (identical to my download).
- Credits: the line is now "Music: made with AI (Gemini)" in the scene, the asset log and the expected text of `Credits_NameEveryoneInTheAssetLog` (still an exact comparison).
- Task 3: three test methods more than planned: `Voice_IsAFreeOne`, `TimesOfZero_ChangeAtOnce` and, in `AudioAssetTests`, `MissingSounds_AreNamed`.
- Tasks 4 and 5: the tests of the two config assets are in `AudioAssetTests` instead of a class of their own, because they need the same files. `EverySound_HasItsClipVolumeAndPitch` (17 cases) covers `EverySound_HasItsClip`, `Volumes_FollowTheGroups` and `OnlyActions_VaryTheirPitch`.
- Task 5: the configs and both scenes were made before the audio files arrived, so that only the clips are left to set.
- Task 2: the first version of the low hits had almost no sound above 200 Hz, which small speakers would not play. The script now also checks that.

## Intentional red tests

None.

## Verification log

- Planning only. Tests NOT RUN: no Unity file changed.
- 2026-12-26, base check before any change (`run-tests.ps1 -Manual -Force`): "Verification PASSED: compile clean, 694/694 Edit Mode tests passed (27.3 s)."
- Task 2: `audio.py check` reports "all good" for all 17 files (length, equal loudness of -14 dB, highest level at most 0.50, no late start, no click at the end). I listened to them and accepted all 17.
- Task 3, red: "Verification FAILED: 31 of 725 Edit Mode tests fail." All 31 cases of the new classes `SoundRulesTests` (19), `MusicLevelTests` (6) and `HeartSoundTests` (6), because the stubs return wrong values. All 694 older tests passed.
- Task 3, green: "Verification PASSED: compile clean, 725/725 Edit Mode tests passed (39.8 s)."
- Tasks 4 and 5, red: "Verification FAILED: 44 of 772 Edit Mode tests fail." (`AudioAssetTests`, `AudioSceneTests` and `Credits_NameEveryoneInTheAssetLog`: no files, no configs, nothing in the scenes, the old Credits).
- Task 5, configs and scenes made: "Verification FAILED: 36 of 772 Edit Mode tests fail." Only the 36 tests listed above. In the scene files nothing was removed; the old Credits text and two line positions were replaced.
- Task 4, sounds: I imported the 17 files. AI check: each is identical to the file I accepted; all are mono, Decompress On Load, ADPCM. Preload Audio Data is off (not in the `CLAUDE.md` table); the slowest clip then loads in about 2 ms at its first use, so nothing needs to change.
- Tasks 4 and 5, the 17 clips connected: "Verification FAILED: 2 of 772 Edit Mode tests fail." Only the two music tests listed above.
- Task 5, AI check in Play Mode (virtual mouse and keyboard; full run, pause, victory, Retry, defeat, Menu; a second short run for destroyed shots):
  - All 17 sounds played, each on the frame of its moment. Wherever the script counted the moments itself (dash, enemy and shot destroyed, warnings, launches, wall stops, Turret shots, groups, waves), the numbers match, for example 29 dashes and 46 enemies.
  - Volumes as in the spec; pitch 0.921 to 1.080 on the actions and exactly 1 on the rest; sides at most 0.48 with enemies near the walls; own sounds and buttons in the centre.
  - Moving the cursor across a button and its label gives one hover sound; an unusable button is silent; the click on Play, Retry and Menu goes on past the scene change; no game sound started while paused; the last heart gives only the defeated sound.
  - Most sounds at once: 9 of 16. Highest output without music: 0.60.
  - Console: only "MusicConfig 'MusicConfig' has no track.", once per arena, until the track is there.
  - NOT RUN: everything about the music (criteria 7 to 11) and the highest output with music.
- Task 1, tool only: `audio.py track` and `loop` tried on a made-up track; they found its tempo (140) and its exact repeat (96 bars, 164.571 s). Not yet tried on a real song.
- Task 1, first track: I downloaded `Steel_Against_Granite.mp3` from Gemini; an identical copy is `ArtSource/candidates/music_combat_c1.mp3`. AI measurements: 161.8 s, a steady 150 beats a minute (the prompt asked for 140), a softer start (6 s) and a softer part at about 116 to 126 s (3 to 5 dB). Loop made from it: 121.6 s (76 bars) from 27.66 s, blended over one beat, `audio.py loop` reports "good". `fight.wav` with this music: highest level 0.62. My words: "Accept the track". The original is also saved as `ArtSource/music_combat.mp3`.
- Task 4, music, automated by the AI: file identical to the accepted loop. Settings before: Decompress On Load, Vorbis, stereo; after, read back from Unity: Streaming, Vorbis, Force To Mono off, 121.600 s, 2 channels. The track is set in `MusicConfig`.
- Tasks 4 and 5, green: "Verification PASSED: compile clean, 772/772 Edit Mode tests passed (30.6 s)."
- Task 5, AI check of the music in Play Mode (one full run with a virtual mouse and keyboard):
  - The main menu is silent. After Play the track runs from its beginning as soon as the arena is there, at volume 0.35.
  - Repeat: 121.593 s to 0.015 s without a gap (never quieter than half the usual level around the seam). 12 s of ordinary play had no dropout either.
  - Pause: down to 30% after 0.20 s, playing on; back to full after 0.20 to 0.21 s. Tried twice.
  - Victory and defeat: silent after 0.50 and 0.49 s; the panel and its jingle come 1.0 s after the end, with the music off.
  - Retry starts the track from 0, only once. After Menu nothing plays.
  - Highest output in wave 3 with music and all sounds: 0.64 of 1. Console: no errors and no warnings.
  - Not checked by the AI: how the music and the seam sound, and whether the warnings stand out over it. That is for me.
- Open: the assignment says "Use only AI tools whose licence lets you publish your game". For Gemini's music Google's pages do not say it. My decision on 2026-12-26: "We will retain the original Gemini-generated music for Homework 04." Origin and terms: `Docs/AssetLog.md`.

## Files outside the plan

- `Docs/DevLog.md`: the session entry (standing rule).
- `Docs/Backlog.md`: F12 Combat impact feedback, a future task from my test (my request).
- `ProjectSettings/AudioManager.asset`: DSP Buffer Size "Good latency" (review finding 1, with my yes), set through the Editor's own functions.

## Review

**2026-12-26 · Verdict: Changes needed** (no blocker; finding 1 should be fixed first)

Verification: "Verification PASSED: compile clean, 772/772 Edit Mode tests passed (30.6 s). (Recorded 2026-12-26T17:09:30 for exactly these files.)" No intentional red tests.

Reviewer: a fresh Claude Opus subagent that got only the spec, the plan, `CLAUDE.md` and the checklist. The main session checked every finding. Finding 10 is the main session's own.

| # | Severity | Where | Finding and evidence | Suggested fix |
|---|---|---|---|---|
| 1 | should-fix | `Docs/Specs/F08d-audio.md:35`, `ProjectSettings/AudioManager.asset` | Criterion 1 asks for each sound within 0.05 s. Read in Play Mode: the audio buffer is 4 x 1024 samples at 48000 Hz, 85 ms in total. With the usual estimate (1.5 blocks less than all) that is about 53 ms on average, before Windows and the speakers add theirs. The Play Mode log only shows the frame on which a sound was requested | Project Settings > Audio > DSP Buffer Size: "Good latency" (512 samples, about 27 ms). It is a project setting, so it needs my yes |
| 2 | should-fix | `Docs/Specs/F08d-audio.md:37` | Criterion 3 asks for at least 3 dB between the groups. Its own volumes give 3.10 dB (A to B) but 2.92 dB (B to C, 0.7 to 0.5) | Reword to "about 3 dB"; 0.08 dB cannot be heard |
| 3 | should-fix, my decision | `Docs/AssetLog.md`, Gemini row | The assignment says "Use only AI tools whose licence lets you publish your game". For Gemini's music that is not confirmed | Ask the lecturer before the push, or use a track with clear terms |
| 4 | nit (reviewer: should-fix) | `Assets/_Game/Scripts/Enemies/Charger.cs:281-289`; spec lines 67 and 71 | Two edge cases had no recorded check. Lowered, because both are now checked (below); there is still no Edit Mode test for them | Keep the recorded checks |
| 5 | nit | `Assets/_Game/Scripts/Audio/SoundPlayer.cs:43-60` | `PlayPastTheScene` ignores "Varies Pitch", so ticking it for the click would do nothing. It is off today | Use `SoundRules.PitchFor` there too |
| 6 | nit | `Assets/_Game/Scripts/Audio/ArenaSounds.cs:119` | The comment says enemies are destroyed before this object. Unity does not promise that order; what holds is that they belong to the same scene | Correct the comment |
| 7 | nit | `Docs/Specs/F08d-audio.md:75` | "The Console names it once": it is once per scene load, as my Play Mode log showed for the missing track. The message itself has no Edit Mode test | Reword to "once per scene" |
| 8 | nit | `Docs/Plans/F08d-audio.md:85` | Names only NumPy; `audio.py` also needs SciPy and soundfile | Add both |
| 9 | nit | `Docs/DevLog.md`, Session 13 | My import prompt is shortened with "[...]", but prompts are quoted exactly | Insert the full text |
| 10 | nit | `Assets/_Game/Scripts/Audio/SoundRules.cs`, `VolumeFor` | Sharing the volume by the number of sounds is right for identical ones (warnings). Actions vary in pitch and do not add up fully, so three Chargers launching together are about 5 dB quieter than one | Leave it unless I notice it while playing |

**Dropped findings:** none. Finding 4 was lowered to a nit, for the reason given there.

**AI checks during the review** (Play Mode, nothing changed):

- A Charger moved against the wall it aims at: 1 warning, 0 launches, 0 wall stops, then it rests.
- A panel opening under the cursor: one hover sound with the defeat panel (46.30 s in the log of the music check).

**Coverage**

| Criterion | Covered by | Result |
|---|---|---|
| 1 Every moment has its sound | AI check (all 17, counts match) | Delay: finding 1. Telling them apart: for the developer |
| 2 Short | `Sound_HasTheRightLengthAndImportSettings` | Passed |
| 3 Warnings stand out | `EverySound_HasItsClipVolumeAndPitch`, `audio.py check` | Passed, except finding 2. By ear: for the developer |
| 4 Random pitch | `Pitch_StaysWithinEightPercent`, `Pitch_IsFixed_WhenItMustNotVary`, AI check | Passed |
| 5 Direction | `Pan_IsHalfAtTheSideWalls_AndZeroInTheMiddle`, `Pan_NeverExceedsTheLimit_OutsideTheArena`, AI check | Passed |
| 6 Busy moments | `SameFrame_SharesTheVolumeOfOne`, AI check (highest output 0.64) | Passed. Crackling by ear: for the developer |
| 7 The run has music | `Arena_HasSoundsAndMusic`, `Menu_HasNoMusic`, `MusicConfig_HasItsTrack`, AI check | Passed |
| 8 It loops | `Music_IsStreamingVorbis_TwoToThreeMinutes`, AI check | Passed. The seam by ear: for the developer |
| 9 Pause | `Pause_GoesToThirtyPercent_InPointTwoSeconds`, `Resume_ComesBack`, AI check | Passed |
| 10 The end of a run | `RunOver_IsSilentAfterHalfASecond`, `RunOver_CannotBeUndone`, AI check | Passed. Different jingles by ear: for the developer |
| 11 Retry and Menu | AI check | Passed |
| 12 Buttons | `EveryButton_HasItsSounds`, AI check | Passed |
| 13 Tuning in config assets | `SoundConfig_HasTheSpecValues`, `MusicConfig_HasTheSpecValues`, `SoundPlayer_UsesTheSharedConfig` | Passed. Hearing a changed volume: for the developer |
| 14 Import settings | the two import tests | Passed |
| 15 Origins are recorded | `Credits_NameEveryoneInTheAssetLog`, the reviewer's reading (18 lines) | Passed; rights: finding 3 |
| 16 Nothing else changed | 772/772 tests, AI check (no Console errors), the diff | Passed |

### Second review, changed parts only

**2026-12-26 · Verdict: Ready for human verification**

My words: "Fix all seven" (findings 1, 2 and 5 to 9, including the DSP Buffer Size setting). Finding 3 (music rights) was mine to decide: I keep the Gemini track (2026-12-26), with its origin and terms in `Docs/AssetLog.md`. Findings 4 and 10 stay as they are.

- Finding 1, red: "Verification FAILED: 1 of 773 Edit Mode tests fail." (`AudioBuffer_LeavesSoundsWithinFiftyMilliseconds`: 85 ms). After the change: 4 x 512 samples, at most 43 ms, about 27 ms on average. What Windows and the speakers add is not measured.
- All fixes, green: "Verification PASSED: compile clean, 773/773 Edit Mode tests passed (30.1 s)."
- AI check in Play Mode with the new buffer: a full run as before (music start, repeat, pause, both endings, Retry, Menu; highest output 0.59), no dropout in 12 s of music, no Console errors. In the first try the virtual click on Play did not register; the repeated run and 20 of 20 test clicks did. Cause not known (perhaps my real mouse).
- The same reviewer read the changed parts: findings 1, 2 and 5 to 9 fixed, one new nit: when saving the audio settings, Unity also added four fields (`m_EnableOutputSuspension: 1`, `m_AudioFoundation: 0`, `m_OutputChannelLayout: 2`, `m_OutputSamplingRate: 48000`). All old values except the buffer size are unchanged. Recorded here; no change needed.

## Human verification

2026-12-26, my own words, given in chat after the AI gave me a Play Mode checklist:

> I manually tested the entire game. Overall, it feels good, the sound effects are catchy, and gameplay is enjoyable.
>
> One improvement I would like in the future is stronger combat impact feedback. When the player dashes through an enemy, the attack should feel like it actually makes contact rather than passing through without resistance.
>
> Consider a very brief hitstop, momentary slowdown or subtle impact recoil. It should make hits and kills feel satisfying without disrupting the dash mechanics, responsiveness or gameplay balance.

The impact feedback is a future task, F12 in `Docs/Backlog.md`, and not part of F08d. I named no problem with the audio.

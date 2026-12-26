# Spec: F08d Audio

## Goal

The game stops being silent. Every important moment gets its own sound, so I notice an attack I am not looking at, and a dash or a hit feels strong. One combat track with hand drums and strings carries the run: swift, fierce, ancient (`Docs/ArtStyle.md`, Mood). How the game plays does not change.

## The sounds

| # | Sound | Plays when | Loudness group | Random pitch | Direction |
|---|---|---|---|---|---|
| 1 | Dash | A dash starts | B | yes | centre |
| 2 | Enemy destroyed | A dash destroys a Charger or Turret | B | yes | yes |
| 3 | Shot destroyed | A dash destroys a shot | C | yes | yes |
| 4 | Player hurt | I lose a heart, but not the last one | A | yes | centre |
| 5 | Player defeated | I lose the last heart (instead of sound 4) | A | no | centre |
| 6 | Dash ready | The dash becomes ready again | C | no | centre |
| 7 | Charger warning | A Charger's lane appears | A | no | yes |
| 8 | Charger launch | A Charger starts to run | C | yes | yes |
| 9 | Charger wall stop | A running Charger reaches a wall or pillar | C | yes | yes |
| 10 | Turret charge | A Turret's ring appears | A | no | yes |
| 11 | Turret shot | A Turret fires | C | yes | yes |
| 12 | Group arrives | A group starts to fade in | C | no | centre |
| 13 | Wave cleared | The last enemy of a wave is destroyed | C | no | centre |
| 14 | Button hover | The cursor moves onto a button | Buttons | no | centre |
| 15 | Button click | A button is clicked | Buttons | no | centre |
| 16 | Victory jingle | The victory panel appears | B | no | centre |
| 17 | Defeat jingle | The defeat panel appears | B | no | centre |

Volume of each group: A 1.0, B 0.7, C 0.5, buttons 0.35.

## Acceptance criteria

**Sound effects**

1. **Every moment has its sound.** Starting state: a run from the main menu. Action: cause each moment in the table once. I hear: its sound within 0.05 s, once per moment. With my eyes closed I can tell the 15 sound effects apart.
2. **Short.** Sounds 1 to 15 last 0.05 to 1 s, the two warnings (7 and 10) at most 0.6 s, the jingles 2 to 4 s.
3. **Warnings stand out.** Starting state: wave 3 with music. I hear: warnings and getting hurt are the loudest, then dash and destroyed enemies, then the rest. All files have the same measured loudness, so the group volumes above decide the order: about 3 dB between the groups A, B and C.
4. **Random pitch.** Action: dash ten times. I hear: slightly different swishes, never more than 8% higher or lower. The Charger warning always sounds exactly the same.
5. **Direction.** Starting state: stereo speakers or headphones. A sound at the left wall is 50% to the left, at the right wall 50% to the right, in the middle of the arena centred, and in between in proportion. My own dash, getting hurt and all buttons stay in the centre.
6. **Busy moments stay clean.** Starting state: a group in which several enemies start their warning on the same frame. I hear: each warning from its own side, together about as loud as a single warning, with no crackling.

**Music**

7. **The run has music.** Action: click Play. I hear: the combat track from its beginning, as soon as the arena appears. The main menu and the Credits are silent, except for the buttons.
8. **It loops.** The track is 2 to 3 minutes long. A run that lasts longer goes on without a click, gap or jump that I notice.
9. **Pause.** Action: press Esc, then Resume (or Esc). I hear: the music goes down to 30% of its volume within 0.2 s and plays on; after Resume it is back at full volume within 0.2 s.
10. **The end of a run.** Action: win, or lose the last heart. I hear: the music fades out in 0.5 s. When the panel appears, 1 second after the end as before, the jingle plays alone. Victory and defeat have clearly different jingles.
11. **Retry and Menu.** Action: click Retry. I hear: the jingle stops and the track starts from its beginning, once, never twice at the same time. After Menu it is silent.

**Everywhere**

12. **Buttons.** Hover and click sound the same on all 12 buttons. The click is heard to its end even when it loads another scene (Play, Retry, Menu).
13. **Tuning lives in config assets.** `Assets/_Game/Config/SoundConfig.asset` holds every clip, its volume and whether its pitch varies, plus 8% and 50%. `MusicConfig.asset` holds the track, its volume, 30%, 0.2 s and 0.5 s. Action: change a volume there and play. I hear the change.
14. **Import settings.** The 17 files in `Assets/_Game/Audio/SFX/` show: mono, Decompress On Load, ADPCM. The track in `Assets/_Game/Audio/Music/` shows: Streaming, Vorbis.
15. **Origins are recorded.** Every file has a line in `Docs/AssetLog.md`. The untouched original of the track is in `ArtSource/`, its prompt is in `Docs/ArtStyle.md`, word for word as pasted, and the log names the music tool, my plan there and the date of the download. The Credits page names the sounds and the music.
16. **Nothing else changed.** All rules, times and existing config values are as before. All Edit Mode tests pass. Menu, run, pause, both endings, Retry and Menu give no Console errors.

## Edge cases

- **Last heart lost:** sound 5 only, never 4 and 5 together.
- **Hit while protected or dashing:** no heart is lost, so no sound.
- **Hearts refilled after a wave:** no extra sound; "wave cleared" covers it.
- **Dash ready:** also plays after a dash that destroyed an enemy, when the dash is ready again at once. Not at the start of a run.
- **A dash that destroys several enemies:** one sound for each, at its own moment.
- **The last enemy of wave 3:** "enemy destroyed" and "wave cleared", then the music fades and the victory jingle follows with the panel.
- **Shots that hit a wall, hit me or are removed when a group is cleared:** no own sound.
- **A Charger with no room to run:** no launch and no wall stop sound.
- **An enemy destroyed during its warning:** the warning sound ends by itself (at most 0.6 s).
- **A sound still playing when I pause:** it ends by itself; no new game sound starts while paused.
- **More than 16 sounds at once:** the oldest one is cut off for the new one.
- **A panel that opens under the cursor:** the button there makes its hover sound once.
- **A disabled button:** no hover and no click sound. No button is disabled today.
- **Quit:** the click may be cut off, because the game closes.
- **Another window in front:** the game goes on running as before, so the music does too.
- **A missing clip or reference:** the Console names it once per scene, that sound stays silent, and the game goes on.
- **The music tool returns a wrong result** (vocals, modern synths, a slow start, an ending that can't loop): one thing changes in the saved prompt and a line goes into Prompt notes.

## Examples

- Before: a Charger's lane appears behind me at x = 8, in silence. After: at the same moment I hear the Charger warning at volume 1.0, 25% to the right.
- Before: three Chargers start their warning on the same frame. After: I hear three warnings, each at a third of its volume, from three directions. Identical sounds that start together add up, so this is as loud as one.
- Before: I pause in wave 2 and the picture freezes in silence. After: the music goes on at 30%.
- Before: I lose my last heart, and after 1 second the panel appears. After: the defeat hit sounds at once, the music is gone after 0.5 s, and the defeat jingle starts with the panel.

## Out of scope

- Volume sliders, a mute key, any options menu.
- Music in the main menu, a second track, music that changes with the wave.
- Footsteps, voices, background noise of the arena, echo and other sound filters.
- Several recordings per sound; the random pitch covers F10.
- Any change to rules, timing, visuals or layout, except the Credits lines.
- A Windows build (`chore/hw04-finalization`).

## Context for the agent (optional)

- `Docs/ArtStyle.md`: Mood, assets 17 to 19 and their "Accepted when" checks, generation budget.
- `CLAUDE.md`: the import settings for `Audio/SFX` and `Audio/Music`.
- `Assets/_Game/Scripts/Waves/ArenaRun.cs`, `Enemies/Charger.cs`, `Enemies/Turret.cs`, `Enemies/Projectile.cs`, `Combat/PlayerDash.cs`, `Combat/PlayerHealth.cs`, `Flow/RunEnding.cs`, `Flow/RunPause.cs`, `UI/ButtonLook.cs`.
- Numbers from my interview: 30%, 0.5 s, 8%, 50%. From the style guide: 0.05 to 1 s, 2 to 4 s, 2 to 3 minutes. All other numbers are the AI's proposals, listed in the plan for my approval.

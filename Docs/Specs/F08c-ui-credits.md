# Spec: F08c UI and credits

## Goal

The menus and the HUD stop being grey boxes with Unity's default font and get the approved style (`Docs/ArtStyle.md`, style v1). The first thing I see is the world of the game: a ruined courtyard with destroyed machines. Hearts, wave and dash stay readable at a glance during a fight. A Credits screen says honestly who and what made the game. How the game plays does not change.

## Acceptance criteria

At 1920 x 1080 unless a criterion says otherwise.

**Main menu**

1. **The menu.** Starting state: `MainMenu.unity` in Play Mode. I see: a picture of a ruined courtyard from straight above, filling the whole 16:9 picture. The title "DASHBLADE" stands on it near the top, with a blade-shaped mark under it. Below is one centred panel that covers at most 30% of the picture (today 47%). It holds the same three control lines and the goal line as before, and exactly three buttons: "Play", "Credits", "Quit".
2. **The picture stays in the background.** I see: broken walls, pillars, amber lanterns and two wrecked crimson machines only near the edges; the middle is calm and dark. Every word is easy to read. Nothing in the picture is orange.
3. **Credits.** Action: click Credits. I see: the panel shows the title "CREDITS", the lines below, and exactly one button, "Back". The picture and the game's title stay.
   - Design and direction: MajdIssaDev
   - Code and drawn art: Claude Code (Claude Opus)
   - Hero, enemies and backgrounds: images made with AI (ChatGPT)
   - Font: Chakra Petch, OFL-1.1, (c) 2018 The Chakra Petch Project Authors
   - Made with Unity
4. **Back.** Action: click Back, then Play. I see: the panel of criterion 1 again; then a fresh run starts as before.

**Buttons (all 12 in the game)**

5. **One look, clear reactions.** Normal: a stone block with cut corners, an ink outline and ivory text. Cursor on it: the whole button is cyan with ink text. Mouse button held on it: darker cyan, and the block and its text sit 4 px lower. Cursor away: normal again.

**HUD, on the top wall**

6. **Hearts.** Starting state: a run with 3 hearts. Action: take one hit. I see: three crimson hearts; on the hit the right-most one becomes a dark, empty heart. Clearing a wave fills them all again, as before.
7. **Wave.** I see: "Wave 1 / 3" and three small amber diamonds beside it, the first one filled. In wave 2 two are filled, in wave 3 all three. They change on the same frame as the text.
8. **Dash bar.** I see: a bar with an ink frame and a cyan fill. It empties and refills exactly as before.
9. **Readable in a fight.** Starting state: wave 3. I see: hearts, wave and dash bar clear on the stone wall. No part of the HUD covers the 32 x 18 floor or a lantern.

**Panels**

10. **Pause, Controls, Victory, Defeat.** I see: the same slate panel with cut corners as in the main menu; the texts, buttons and behaviour of F06 and F11 are unchanged, except that Back on the Controls view moves to the panel's bottom right corner. "VICTORY" is amber, "DEFEAT" is crimson, every other title is ivory.

**Everywhere**

11. **Font.** Every text in the main menu and the arena uses Chakra Petch: Bold for titles and buttons, Medium for the rest. No text is cut off.
12. **Smaller window.** Starting state: Game view at 1024 x 768. I see: menu, HUD and panels inside the 16:9 picture, laid out the same but smaller; buttons respond where they are drawn; every text can still be read.
13. **App icon.** Starting state: not in Play Mode. Player Settings shows the hero on slate as the default icon. I recognise the hero at 32 px.
14. **Import settings.** The 15 images in `Assets/_Game/Art/UI/` show: Sprite (Single), 128 pixels per unit, Bilinear, no compression, alpha is transparency, no mip maps, and the borders listed in the plan.
15. **Origins are recorded.** Every new file has a line in `Docs/AssetLog.md`, the font's licence file is next to the font, the untouched original of the background is in `ArtSource/`, and its prompt is in `Docs/ArtStyle.md`, word for word as pasted. The Credits screen and the asset log say the same.
16. **Nothing else changed.** All config values, rules and times are as before. All Edit Mode tests pass. Menu, run, pause, both endings, Retry and Menu give no Console errors.

## Edge cases

- **Mouse button held, then cursor moved off the button:** it looks normal again; releasing there does nothing, as before.
- **Pause panel closed with Esc while the cursor is on a button:** the next time it opens, no button is stuck in cyan or pressed.
- **Play or Quit clicked, then Credits before the scene has changed:** the first click counts; Credits does nothing.
- **Clicking Credits or Back twice quickly:** the second click never presses a button that appears in the same place, because Back sits in the bottom right corner, where no other button is. The same holds for Back on the pause panel, which today is exactly where Quit is.
- **Esc on the main menu or on the Credits screen:** nothing, as in F06.
- **Keyboard:** still selects and presses nothing.
- **Leaving Credits:** the menu always opens on criterion 1's panel, also when I come back from a run.
- **A disabled button:** dark slate with stone text and no reaction. No button in the game is disabled today; the look exists so the style is complete.
- **After victory:** the text stays "Wave 3 / 3" and all three diamonds stay filled.
- **HUD switched off:** the game still works, as in F07.
- **A missing reference or button image:** the Console names the object and what it needs. Any other missing image and any wrong font in the two scenes makes an Edit Mode test fail, which names it.
- **The image tool returns a wrong result** (busy middle, orange or cyan, a living machine, a side view): one thing changes in the saved prompt and a line goes into Prompt notes.

## Examples

- Before: hover and pressed are the same light grey. After: stone, cyan, and darker cyan 4 px lower.
- 3 hearts, one hit: full, full, empty. Wave cleared: full, full, full.
- Wave 2 of 3: "Wave 2 / 3", then filled, filled, empty.

## Image subject

I chose this design on 2026-12-26 ("Courtyard with broken machines"). The prompt is the subject, then the style block and the **Full frame** tech block of style v1, word for word.

- **`menu_background.png`** (attach `player_idle.png`, `enemy_charger.png` and `enemy_turret.png` from `ArtSource/`): *The ruins of an ancient stone courtyard seen from straight overhead. The whole middle of the picture is a calm, empty floor of large dark slate slabs with thin ink joints, low in contrast. Only along the outer edges stand broken stone-grey walls and square pillars, a few small amber lanterns, and two wrecked crimson war machines: a sharp wedge split in two near the upper left corner, and a cracked octagon near the lower right corner. The machines are dead, with no light, no eyes and no cyan. It has the same line style as the attached images, but shows no person.*

## Out of scope

- All sound, including hover and click sounds, and the music credit (F08d).
- Options, volume, key rebinding, keyboard or gamepad control of menus, confirmation dialogs.
- Animated menus, transitions, moving backgrounds, an animated logo.
- New texts, new screens except Credits, new HUD information except the three diamonds.
- A new Windows build, a splash screen, changes to the test scenes that are not in the build.

## Context for the agent (optional)

- `MainMenuView.cs`, `MainMenuFlow.cs`, `PauseMenuView.cs`, `EndingPanelView.cs`, `HudView.cs`, `HudRules.cs`, and the F06, F07 and F11 specs.
- This changes F06 criterion 1 (two buttons become three) and criterion 2 (lighter grey), F06's "credits" under Out of scope, and the look in F07 criteria 1 to 4. Their rules stay.
- The canvases count 100 pixels per unit and the images 128, so borders would come out 22% too thin unless the canvases use 128 too.

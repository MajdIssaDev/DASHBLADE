# Plan: F08c UI and credits

- **Status:** Reviewed and human-verified (2026-12-26)
- **Approved:** 2026-12-26, "Approved" (my answer to: "Do you approve the plan in `Docs/Plans/F08c-ui-credits.md`, including these five proposals?")
- **Branch:** `feature/F08c-ui-credits` (from `main` at `3638d43`, the merge of pull request #9)
- **Spec:** `Docs/Specs/F08c-ui-credits.md`

## Scope check

- Backlog: "F08c UI and credits | Must | Menus, HUD, endings, font, app icon, menu background, and a Credits screen in the main menu (new scope for Home Assignment 04, added on 2026-12-25)."
- HLD: "readable UI"; F08 "Includes a Credits screen in the main menu."
- `Docs/ArtStyle.md`: assets 5, 12, 13 and 16.
- "Out of scope" lists: F06 lists "credits", but the newer Backlog and HLD lines above add them. No other conflicts found.

## Decisions

**Mine, 2026-12-26 (interview):**

1. Main menu: "Title above, small panel".
2. Waves on the HUD: "Text plus three pips".
3. Buttons: "Cyan fill on hover".
4. Credits: ""Design and direction" + my name". The exact name: "Use MajdIssaDev" (2026-12-26).
5. Background: "Courtyard with broken machines".

**Proposed by the AI, approved with this plan on 2026-12-26:**

6. **Back moves to the bottom right corner of its panel,** in Credits and also on the pause panel's Controls view. On the pause panel, Back is today in exactly the same place as Quit (both 400 x 90 at (0, -280)), so a double-click on Back can press Quit too. In its own corner it covers no other button. This is the only change to F11's layout.
7. **Titles of the endings:** "VICTORY" in amber (#F6C667), "DEFEAT" in crimson (#E23B4A).
8. **HUD plates.** A small slate plate sits behind the hearts, the wave display and the dash bar, because the wall's blocks and joints would run through the text.
9. **Sizes on the 1920 x 1080 layout.** Menu panel 860 x 620 (26% of the picture; today 1100 x 880). Hearts 40 px (today 34), diamonds 24 px, dash bar 240 x 24 (today 240 x 20). Pause and ending panels keep their sizes. Text at least 28 px high, which is 15 px at 1024 x 768.
10. **One shared button style** in a config asset (`ButtonStyle.asset`): four images, the text colours and the 4 px. A small component, `ButtonLook`, applies it. Unity's own button only changes the image, not the text. The clickable area does not move when the block sinks.
11. **Unity's normal text component stays;** only the font changes. No TextMesh Pro, so no script reference has to change.
12. **The canvases count 128 pixels per unit,** like the images. Otherwise borders would be 22% too thin.
13. **The background prompt gets three attached images** (hero, Charger, Turret), so that the wrecks look like my enemies.

No open `[?]`.

## File list

15 images in `Assets/_Game/Art/UI/`. Borders are left, right, top and bottom alike.

| File | Size | Border | How |
|---|---|---|---|
| `menu_background.png` | 1920 x 1080 px | 0 | generate (ChatGPT) |
| `ui_panel.png` | 96 x 96 px | 32 | code |
| `ui_button_normal.png`, `ui_button_hover.png`, `ui_button_pressed.png`, `ui_button_disabled.png` | 64 x 64 px | 24 | code |
| `ui_plate.png` | 48 x 48 px | 16 | code |
| `ui_heart_full.png`, `ui_heart_empty.png` | 80 x 80 px | 0 | code |
| `ui_pip_full.png`, `ui_pip_empty.png` | 48 x 48 px | 0 | code |
| `ui_bar_frame.png` | 48 x 24 px | 8 | code |
| `ui_bar_fill.png` | 16 x 16 px | 0 | code |
| `ui_title_mark.png` | 900 x 40 px | 0 | code |
| `app_icon.png` | 256 x 256 px | 0 | code, from the original of the hero |

3 files in `Assets/_Game/Art/Fonts/`: `ChakraPetch-Bold.ttf`, `ChakraPetch-Medium.ttf` and the licence, `OFL.txt`.

## Generation budget

2 images for the background. 14 of 20 are used, so this makes 16. It is the last generated image; 4 stay for corrections.

## Tasks

Task 1 needs me at the image tool, Task 4 needs me for the files. Tasks 2 and 3 can be built meanwhile. Tasks 3 and 5 may go to one Opus subagent at high effort, my standing preference; the main session reads its diff and runs the verification itself.

### Task 1: The menu background

- **Criteria covered:** 2, 15 (part)
- **Tests first:** none (choosing an image)
- **Files:** `Docs/ArtStyle.md` (the prompt, and Prompt notes if it changes), `ArtSource/candidates/menu_background_c1.png` and `_c2.png`, `ArtSource/menu_background.png` (all saved by me)
- **Steps:**
  1. The AI saves the full prompt in `Docs/ArtStyle.md` and gives it to me ready to copy.
  2. I make two images in new chats with the three images attached and save them unedited.
  3. The AI checks size, shape and colours, and shows both with the title, the panel and the buttons on top.
  4. I choose one, or ask for one correction to the prompt.
  5. The AI makes the 1920 x 1080 px copy (cropped and resized only) and says where it is.
- **Unity CLI steps:** none
- **Check:** the script reports 1920 x 1080 px, no transparent pixel and no orange. I confirm the choice.
- **Not in this task:** anything in Unity
- [x] Done

### Task 2: The code-made images

- **Criteria covered:** 5 to 8, 10, 13 (the images)
- **Tests first:** none (images); their import settings are tested in Task 4
- **Files:** `Tools/AssetGen/ui.py` (reuses the palette and helpers of `actors.py`); 14 images in `Tools/AssetGen/output/`, which Git ignores
- **How:** flat colours from the palette, ink outlines, cut corners, no gradients. The normal button has a 4 px dark lower edge; the pressed one is drawn 4 px lower without it. The icon is the hero from `ArtSource/player_idle.png` (only read) on slate.
- **Unity CLI steps:** none
- **Check:** the script reports sizes and colours, and that ivory on stone and ink on cyan have a contrast of at least 4.5. I see one preview (menu, HUD on the real wall, all button states, both endings, icon at 256, 48 and 32 px) and accept it or ask for changes.
- **Not in this task:** anything in Unity
- [x] Done (2026-12-26, my words: "Accept all 14")

### Task 3: The code

- **Criteria covered:** 3, 4, 5, 7, 10 (title colours), and the edge cases for clicks
- **Tests first** (compiling stubs first; each is red because the stub returns a default, unless noted):
  - `MainMenuPagesTests` for the plain class `MainMenuPages` (which page shows, Play and Quit): `New_ShowsTheMenu` (green from the start), `Credits_OpensTheCredits`, `Back_ReturnsToTheMenu`, `Credits_TwiceQuickly_OnlyTheFirstCounts`, `PlayOrQuit_OnTheCredits_IsRefused`, `AfterPlayOrQuit_NothingElseCounts`.
  - `ButtonLookTests`: `Look_FollowsTheCursor` (away: normal; on it: hover; held on it: pressed; held but moved off: normal; disabled: disabled), `Look_SetsImageTextColourAndDepth` (the text is 4 px lower only when pressed), `SwitchedOff_ForgetsTheCursor`, `MissingStyle_IsNamed`.
  - In `HudRulesTests`, two new methods: `WavePips_FillUpToTheCurrentWave` (waves 1, 2, 3), `OutOfRangeWaves_NeverChangeThePipCount`. Existing ones stay as they are.
  - `EndingTitleTests`: `Victory_IsAmber_DefeatIsCrimson`.
- **Files:** `Scripts/Flow/MainMenuPages.cs` (new), `Scripts/Flow/MainMenuFlow.cs`, `Scripts/UI/`: `ButtonStyle.cs`, `ButtonLook.cs`, `UiPalette.cs` (new), `MainMenuView.cs`, `HudView.cs`, `HudRules.cs`, `EndingPanelView.cs`; the test classes
- **How:** `MainMenuFlow` asks `MainMenuPages` and raises an event when the page changes; `MainMenuView` shows the page, like the pause panel does. The new references of `HudView` and `MainMenuView` are set in Task 5. Until then both scenes report them as missing, so the game is not played between Tasks 3 and 5.
- **Unity CLI steps:** none
- **Check:** `run-tests.ps1 -Manual` passes.
- **Not in this task:** scenes; `PauseMenuView.cs`, `RunPause.cs`, `RunEnding.cs`, `SceneFlow.cs` and every rule of the game
- [x] Done

### Task 4: Files into the project

- **Criteria covered:** 11 (the font), 14, 15
- **Tests first:** new class `UiArtAssetTests`: `Image_HasTheStyleGuideImportSettings` (one case per file: size, Sprite Single, 128 pixels per unit, Bilinear, uncompressed, alpha is transparency, no mip maps, borders) and `Font_IsThere_WithItsLicence`. Red because the files are not in `Assets` yet.
- **Files:** the 15 images and 3 font files (I copy them in and set the import settings by hand); `UiArtAssetTests.cs`; `Docs/AssetLog.md`; `Docs/ArtStyle.md` (exact names and sizes in rows 12 and 16)
- **Steps:**
  1. I download the Chakra Petch family from Google Fonts and copy the Bold file, the Medium file and `OFL.txt` into `Art/Fonts/`. If the licence file is missing from the download, I say so and we decide where it comes from.
  2. I copy the images and set their import settings. The AI gives me a short list, reads the result and reports differences.
  3. The AI reads `OFL.txt` and writes into the asset log what it asks for when a font is shipped inside a game.
- **Unity CLI steps:** none that change anything
- **Check:** `run-tests.ps1 -Manual` passes. Every file has a log line.
- **Not in this task:** scenes
- [x] Done

### Task 5: Into the game

- **Criteria covered:** 1 to 13 and 16
- **Tests first:** new class `UiSceneTests`, which reads both scene files in preview scenes:
  - `EveryText_UsesChakraPetch_AndFitsItsBox`. Red: Unity's font.
  - `EveryButton_UsesTheSharedStyle` (12 buttons). Red: no style, and only 10 buttons.
  - `Menu_ShowsPictureTitleAndSmallPanel` (picture fills the canvas, panel at most 30%, the texts of F06, exactly Play, Credits and Quit). Red.
  - `Credits_NameEveryoneInTheAssetLog` (the five entries; one button, Back). Red.
  - `Back_CoversNoOtherButton` (main menu and pause). Red: on the pause panel it covers Quit.
  - `Hud_ShowsHeartsPipsAndBar_InsideTheTopWall` (images, sizes, inside the 54 px row, takes no clicks). Red.
  - `Panels_ShareOneLook` (menu, pause, ending; 128 pixels per unit on all four canvases). Red.
  - `Icon_IsTheHero` (the default icon is `app_icon.png`). Red.
  - `PauseAndEnding_KeepTheirTexts` (the texts of F06 and F11). Green from the start: it guards criterion 10.
- **Files:** `MainMenu.unity`, `Arena.unity`, `Config/ButtonStyle.asset`, the project's default icon in `ProjectSettings`, `UiSceneTests.cs`
- **Unity CLI steps:** `asset create` for the button style; `gameobject create`, `component add` and `component set_field` for the two scenes, or `script eval` with the Editor's own functions where no command fits (as in F08b); the icon through `PlayerSettings.SetIcons`; `scene save`. Then Game view captures of the menu, Credits, the HUD, pause and both endings.
- **Check:** `run-tests.ps1 -Manual` passes with no names left under Intentional red tests. AI check in Play Mode, with simulated mouse input: menu, Credits, Back, Play; hover and pressed; losing a heart and clearing a wave; dash bar on a miss; pause, Controls, Back; both endings; 1024 x 768. No Console errors. The scene diffs show only the listed changes.
- **Not in this task:** sound, a Windows build
- [x] Done

### Task 6: Documents

- **Criteria covered:** 15
- **Tests first:** none
- **Files:** `Docs/HLD.md` (F06: Credits in the main menu), `Docs/Backlog.md` (the F08c row), notes in `Docs/Specs/F06-menus-and-endings.md`, `F07-basic-hud-and-windows-build.md` and `F11-pause-menu.md` about what changed, "Credits the game must show" in `Docs/AssetLog.md`, `Docs/DevLog.md`
- **Unity CLI steps:** none
- **Check:** the Credits screen, the asset log and the spec name the same tools and authors.
- **Not in this task:** the music credit (F08d)
- [x] Done

## Changes to the plan's files and steps

- Task 3: `Dashblade.Tests.EditMode.asmdef` now refers to `UnityEngine.UI`, because the new tests look at buttons, images and texts. `ButtonLookTests` has three tests more than planned: `OtherMouseButtons_DoNotPress`, `Disabled_HasItsOwnLook` and `MissingImage_IsNamed`.
- Task 4's tests were written while the files were still missing, so that they are red first.
- Task 5: `Menu_ShowsPictureTitleAndSmallPanel` became two tests, `Menu_ShowsPicture` and `Menu_ShowsTitleAndSmallPanel`, because the picture arrives later than the rest. Three tests more than planned: `EndingPanel_HasRoomForBothResults`, `NoImage_IsAPlainBox` (no flat rectangle is left) and `Credits_HaveNoOpenEntry` (stays red until my name is in).
- Task 5: the title stands a little lower than in the preview, so that it does not touch the lantern in the background (my words, 2026-12-26: "move the title down a little"). Title 150 px at y 364 (preview: 390), title mark at y 266 (285), panel at y -100 (-90).
- Task 5: Back is 180 x 84 px in Credits and on the pause panel, 32 px from the right edge. At 220 px, as in the preview, it covered 30 px of the main menu's Quit. `Back_CoversNoOtherButton` found it.
- Task 5: no text wraps any more (`EveryText_UsesChakraPetch_AndFitsItsBox` checks it). In a small window the letters are slightly wider, and the Credits line about the images lost its last word, "(ChatGPT)". The AI saw it in a capture.

## Intentional red tests

None.

## Verification log

- Base check (2026-12-26, before any change), `run-tests.ps1 -Manual -Force`: "Verification PASSED: compile clean, 630/630 Edit Mode tests passed (33.7 s)."
- Task 2, AI check by script: all 14 images have the planned size, and at least 89% of each one's pixels are near a palette colour (the rest are smooth edges). Contrast: button text 4.8 (normal), 12.0 (hover), 6.3 (pressed); ivory on slate 11.6; "VICTORY" 8.9; "DEFEAT" 3.3, enough for a title this large. Disabled buttons have 2.4 on purpose; none is in use.
- Task 3 red: "Verification FAILED: 23 of 656 Edit Mode tests fail." (`ButtonLookTests`: 10 of its 12 cases; both `EndingTitleTests`; the 4 new cases in `HudRulesTests`; `MainMenuPagesTests`: 7 of its 8 cases.) Green from the start, because the stub's answer is right there: `New_ShowsTheMenu` and the two `Look_FollowsTheCursor` cases with the cursor off the button.
- Task 3 green: "Verification PASSED: compile clean, 656/656 Edit Mode tests passed (31.3 s)."
- Task 4 red: "Verification FAILED: 17 of 673 Edit Mode tests fail." (all cases of `UiArtAssetTests`)
- Task 4 without the background: "Verification FAILED: 1 of 673 Edit Mode tests fail." (`Image_HasTheStyleGuideImportSettings` for `menu_background`). The import settings I set for the 14 images are all as planned, each file is identical to the accepted one, and both fonts are there with `OFL.txt`.
- Task 1, AI check of both candidates: 1672 x 941 px, no transparency, no cyan; under 0.06% of the pixels are nearest to orange (edges of the lanterns and metal bands). The middle is dark and even (brightness 41 and 48 of 255, spread 7 and 8). I chose candidate 1.
- Task 5 red: "Verification FAILED: 13 of 687 Edit Mode tests fail." (12 of the 14 cases of `UiSceneTests`, and the background file of Task 4). Green from the start: `PauseAndEnding_KeepTheirTexts`, as planned, and `EndingPanel_HasRoomForBothResults`; both guard what must stay true.
- Task 5 after building both scenes: 6 of 687 failed, two of them for real: Back over Quit (see above), and an empty style on the menu's buttons, because opening the scene unloaded the new asset. Both fixed.
- Task 5, the rule against wrapping: red "5 of 687" (`EveryText_UsesChakraPetch_AndFitsItsBox` for the main menu: "never drops a word"), then "Verification FAILED: 4 of 687 Edit Mode tests fail.", the three that wait for the background and `Credits_HaveNoOpenEntry`. With my name in the Credits: "Verification FAILED: 3 of 687 Edit Mode tests fail.", only the three listed above.
- Unity crashed once at 13:07 (2026-12-26): an AI script measured every text at 160 window sizes, the letter textures became too large and the graphics device failed. Nothing was unsaved and no project file changed. The AI reopened the project and dropped that script.
- AI check in Play Mode with a simulated mouse and keyboard, no Console errors or warnings: hover (cyan, dark text) and pressed (4 px lower); Credits opens and Back returns; a double-click on Back presses nothing else, in Credits and on the pause panel; Play starts the arena; HUD full at the start, 0.30 of the bar after a missed dash, 2 hearts and 1 empty one after a hit, 2 diamonds in wave 2; Esc, Controls, Back, Resume; victory and defeat with their colours; Retry and Menu. The background was shown at runtime only, because its file is not in Unity yet.
- Not checked by the AI: Quit (it would end Play Mode) and a real 1024 x 768 window (only captures of that width).
- Tasks 1, 4 and 5 complete: my copy of the background in `ArtSource/` is identical to candidate 1, the file in `Assets` is identical to the prepared copy, and its import settings are as planned. "Verification PASSED: compile clean, 694/694 Edit Mode tests passed (27.5 s)."
- AI check in Play Mode with the real background: the whole walk again (menu, Credits, Back, Play, HUD, missed dash, wave 2, pause, Controls, Back, Resume, victory, Retry, defeat, Menu, and one hit), no Console errors or warnings. The captures show the title clear of the lantern.

## Files outside the plan

- `Docs/DevLog.md`: the session entry (standing rule).

## Review

**2026-12-26, first review.** Run by me with `/review-feature F08c` before the menu background was in Unity, so the plan is not `Implemented` yet. Reviewer: a fresh Claude Opus subagent with only the spec, the plan, `CLAUDE.md` and the checklist. The AI of this session checked every finding against the code.

- **Verification:** "Verification FAILED: 3 of 687 Edit Mode tests fail." All three wait for the background file.
- **Verdict: Not verifiable.** After the background is connected and the chosen fixes are made, only those parts need a second look.

| # | Severity | Where | Finding and evidence | Suggested fix |
|---|---|---|---|---|
| B1 | blocker | `Assets/_Game/Scenes/MainMenu.unity:1442` | The menu background is not in the project: the "Picture" object has no sprite and is plain white, `ArtSource/menu_background.png` and the asset log line are missing, three tests are red. Criteria 1, 2, 14, 15 | I copy both files; the AI connects the image, adds the line and reruns the tests and the menu check |
| S1 | should-fix | `Docs/Specs/F08c-ui-credits.md:59` | "A missing sprite, font or reference: the Console names it" is built for references and button images only. No script checks the other images or the fonts | Narrow the line to what is true: the tests `NoImage_IsAPlainBox` and `EveryText_UsesChakraPetch_AndFitsItsBox` name a missing image or font. Or build the Console messages |
| S2 | should-fix | `Assets/_Game/Scenes/Arena.unity:5834` | The wave text can disappear at some window sizes: it cuts off lines that are too tall, and its box has only 1.2 px to spare. Calculated, not seen in Unity: too tight at 260 of 1521 window widths from 800 to 3840, 1366 among them; 1024, 1280 and 1920 fit | Let all texts overflow vertically too, and check it in `AssertFits` (red first) |
| S3 | should-fix | `Assets/_Game/Tests/EditMode/UiSceneTests.cs` | No test notices swapped references for Play, Credits and Quit. They are right today | Compare each referenced button with its label |
| S4 | should-fix | `Assets/_Game/Tests/EditMode/UiSceneTests.cs:147` | Any name would pass: the test only checks the start of the line | Check the whole line, "Design and direction: MajdIssaDev" |
| S5 | should-fix | `Docs/Backlog.md:26`, `Docs/AssetLog.md:42` | Task 6 lists the Backlog, but it is unchanged; the source of the font still has a `[?]`; Tasks 1, 4, 5 and 6 are not ticked | Say in the plan that the Backlog row needs no change; I confirm the source; tick the tasks when they are done |
| N1 | nit | `Assets/_Game/Scripts/UI/ButtonLook.cs:118` | The comment is wrong: Unity sends no cursor events to a component that is switched off (`ExecuteEvents.cs:312`) | Remove the comment and the check |
| N2 | nit | `Assets/_Game/Tests/EditMode/ButtonLookTests.cs:139` | The test looks for "style", but the message always lists all four references | Name only the missing reference, or accept it |
| N3 | nit | `Tools/AssetGen/ui.py:234` | The preview still draws the old positions, the wide Back button and "[?]" | Use the final numbers |

**Dropped findings:** none.

**Fixes, 2026-12-26** (my words: "Fix all of them / Fixes S1 to S5 and N1 to N3; narrows the spec sentence for S1"):

- S1: the edge case in the spec now says what is true.
- S2: no text in the two scenes cuts off lines any more; `EveryText_UsesChakraPetch_AndFitsItsBox` checks it. AI check in Play Mode with the picture 1366 px wide: "Wave 1 / 3" and every Credits line show in full.
- S3: new test `MenuButtons_DoWhatTheirLabelSays` (4 cases). S4: the Credits test checks "Design and direction: MajdIssaDev". Both passed at once, because the scene was already right.
- S5: the Backlog row already names everything in F08c, so it stays as it is. I confirmed the source of the font ("Yes, Google Fonts"). Tasks 1, 4, 5 and 6 were ticked when the background was in.
- N1: comment and check removed. N2: the message names only what is missing; `MissingStyle_IsNamed` became `MissingReference_IsNamed` (4 cases). N3: the preview draws the final layout.
- Red: "Verification FAILED: 9 of 694 Edit Mode tests fail." (4 cases of `MissingReference_IsNamed`, 2 of `EveryText_UsesChakraPetch_AndFitsItsBox`, and the 3 that wait for the background). After the fixes: "Verification FAILED: 3 of 694 Edit Mode tests fail.", only those 3.
- Play Mode after the fixes: hover, pressed, Credits, Back, Play and one hit work, no Console errors or warnings.
- B1: I imported the background; the AI connected it, wrote its asset log line and repeated the Play Mode check.

**2026-12-26, second review,** only of what changed since the first. Reviewer: another fresh Claude Opus subagent.

- **Verification:** "Verification PASSED: compile clean, 694/694 Edit Mode tests passed (27.5 s)." No Unity file changed after it.
- **Result:** B1, S1 to S5 and N1 to N3 are fixed. Removing the check in `ButtonLook.Show()` is safe on every path. One new nit, N4 (`Docs/Specs/F08c-ui-credits.md:59`): the views name the object and everything it needs, not the one missing item. Fixed by wording the narrowed sentence that way.
- **Verdict: Ready for human verification.**

**No findings:** performance; security and safety; scope; project rules; serialized files (apart from B1).

**Coverage** ("AI check": Play Mode check in the log above):

| Criterion | Covered by | Left for me |
|---|---|---|
| 1 | `Menu_ShowsTitleAndSmallPanel`, `Menu_ShowsPicture`; AI check | The look |
| 2 | no test; pixel check of the image, AI captures | Calm, easy to read, nothing orange |
| 3 | `Credits_NameEveryoneInTheAssetLog`, `Credits_HaveNoOpenEntry`, `Credits_OpensTheCredits`, `MenuButtons_DoWhatTheirLabelSays`; AI check | |
| 4 | `Back_ReturnsToTheMenu`; AI check | |
| 5 | `EveryButton_UsesTheSharedStyle`, `Look_FollowsTheCursor`, `Look_SetsImageTextColourAndDepth`; AI check | The feel |
| 6 | `Hud_ShowsHeartsPipsAndBar_InsideTheTopWall`; AI check (one hit) | Refill after a wave |
| 7 | `WavePips_FillUpToTheCurrentWave`; AI check | |
| 8 | The same HUD test, the `DashBarFill` tests; AI check | |
| 9 | The same HUD test (inside the wall) | Readability in wave 3 |
| 10 | `Panels_ShareOneLook`, `PauseAndEnding_KeepTheirTexts`, `EndingPanel_HasRoomForBothResults`, `Back_CoversNoOtherButton`, `Victory_IsAmber_DefeatIsCrimson`; AI check | |
| 11 | `EveryText_UsesChakraPetch_AndFitsItsBox`; AI check | |
| 12 | no test; only captures at other sizes | All of it, at 1024 x 768 |
| 13 | `Icon_IsTheHero` | Recognisable at 32 px |
| 14 | `Image_HasTheStyleGuideImportSettings` (15 of 15) | |
| 15 | `Font_IsThere_WithItsLicence`; documents read by the reviewers | |
| 16 | All Edit Mode tests; AI check | Quit |

## Human verification

2026-12-26, my own words, given in chat after the AI gave me a Play Mode checklist:

> I manually verified the main menu, buttons, Credits, HUD, pause menu, victory and defeat screens, navigation, resolution scaling and application icon.

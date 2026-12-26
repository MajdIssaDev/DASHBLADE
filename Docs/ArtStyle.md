# Art style: DASHBLADE

> From the Lesson 10 template (`ART-STYLE-template.md`). I chose the art direction by interview on 2026-12-25 and approved it the same day; the AI wrote it down. Approval quoted in `Docs/DevLog.md`, Session 8.

Style version: v1 (2026-12-25)

Raise it (v2, v3...) when the palette, the lines, the view or the mood change, and paste the new style block into the image tool again. The asset log records the version that made each asset.

## 1. Palette

| Hex | Name | Job |
|---|---|---|
| #0D0F16 | Ink | Outlines, darkest shapes |
| #252B3B | Slate | Floor, UI panels |
| #5A6480 | Stone | Walls, pillars, the hero's cloak, disabled UI |
| #F2E8D5 | Ivory | The hero's mask, text, highlights |
| #E23B4A | Crimson | The hero's scarf, hearts, enemy machines |
| #FF8A1F | Orange | Danger only: warnings and projectiles |
| #2DE2E6 | Cyan | The dash, dash ready, selected buttons |
| #F6C667 | Amber | Lanterns (on walls only), victory, small UI accents |

The hero is mostly ivory and stone, with crimson only on the scarf. Enemies are mostly crimson.

**Tones.** Each colour may also appear one step darker (mixed 30% with ink) or one step lighter (mixed 20% with ivory):

| Name | Darker | Lighter |
|---|---|---|
| Ink | n/a | #3B3A3C |
| Slate | #1E2330 | #4E515A |
| Stone | #434A60 | #787E91 |
| Ivory | #ADA79C | n/a |
| Crimson | #A22E3A | #E55E66 |
| Orange | #B6651C | #FC9D43 |
| Cyan | #23A3A8 | #54E3E3 |
| Amber | #B08F4F | #F5CD7D |

**Exceptions.** Pure white (#FFFFFF) for the F09 kill flash and shockwave ring, and black for the letterbox bars and the dimming behind the pause and ending panels.

## 2. Shapes and lines

- Bold ink and cel: a thick, even ink outline around every object, about 7 px on a 128 px body (about 3 px on screen at 1080p).
- Flat colour in two or three tones per colour. Big simple shapes, no small ornament.
- The hero is round: a cloak shape with one pointed mask and a flowing scarf.
- The Charger is a sharp wedge. The Turret is a heavy octagon with no single barrel, because it shoots in every direction without turning.
- The arena is made of square blocks.

## 3. Size and scale

- Pixels per unit: 128 (one number for the whole game).
- Characters: 192 x 192 px canvas. The solid body fills the 1-unit collision circle (128 px); trim such as the scarf, prongs or feet reaches at most 28 px past it, so it stays 4 px clear of the image edge. The Charger is a wedge, so it is measured by its length: 160 px (my choice, 2026-12-25). Colliders do not change.
- Pillars: 256 x 256 px (2 x 2 units). Wall tiles: 512 x 128 px (four blocks of 1 unit). Arena background: 4096 x 2304 px (32 x 18 units).
- The player is 1 unit tall, which is 54 px on screen at 1080p. Every sprite must read at that size.
- UI is made at 1920 x 1080 and scales with the screen.

## 4. View and light

- Camera: top-down, from straight overhead. No side, angled or isometric views.
- Light comes from directly above, because the hero and the Charger rotate: lighter centres, darker rims, no cast shadows.
- Wall lanterns have a soft painted amber glow on the floor beside the wall. This is the only gradient.
- The hero faces right (+X). The Charger points up (+Y). The Turret and the projectile look the same from every side.

## 5. Mood

- Swift, fierce, ancient. They apply to the sound too.
- Sound: driving hand drums with low strings or plucked notes; crisp blade swishes; heavy stone and metal hits; a short drum-and-gong style victory.

## 6. Never

- Colours outside the palette and its tones (exceptions above).
- Orange for anything except danger.
- Gradients or painterly texture (lantern glow excepted).
- Text inside images.
- Cast shadows.
- Side or angled views.
- Fine ornament.
- Modern technology: guns, screens, wires, neon signs.

---

## Style block (the same in every prompt, word for word)

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

## Tech block (the same in every prompt of its kind)

**Sprite** (characters):

One single subject, centred on a square 1024 x 1024 image with a fully transparent background. The solid body fits a circle two thirds of the image width; only thin trim extends past it, and nothing touches the image edge. The outline is about 4% of the image width. No ground, frame, text, particles or other objects.

**Full frame** (backgrounds):

A wide 16:9 landscape image. The artwork fills the whole image, edge to edge, with straight flush borders. No transparent areas, frame, text, characters or loose objects crossing the edge.

## Asset list: whole game

Folders are inside `Assets/_Game/`. "Generate" is only for what needs detail; "code" is made by the agent; "pack" is a free licensed pack.

| # | Asset (the subject) | Replaces | File name | Size | Folder | How | Tool | Needs |
|---|---|---|---|---|---|---|---|---|
| 1 | **Anchor:** the player, idle | White circle | `player_idle.png` | 192 x 192 px | `Art/Sprites/` | generate | ChatGPT | Style v1 |
| 2 | Charger | Red triangle | `enemy_charger.png` | 192 x 192 px | `Art/Sprites/` | generate | ChatGPT | 1 |
| 3 | Turret | Red hexagon | `enemy_turret.png` | 192 x 192 px | `Art/Sprites/` | generate | ChatGPT | 1 |
| 4 | Arena background | Nothing (camera colour only) | `arena_background.png` | 4096 x 2304 px | `Art/Sprites/` | generate | ChatGPT | 1 |
| 5 | Main menu background | Flat camera colour | `menu_background.png` | 1920 x 1080 px | `Art/UI/` | generate | ChatGPT | 1 |
| 6 | Dash-ready gem on the player | Red/grey nose square | `player_gem.png` | 32 x 32 px | `Art/Sprites/` | code | Python | 1 |
| 7 | Turret projectile | Orange circle | `projectile.png` | 128 x 128 px | `Art/Sprites/` | code | Python | Style v1 |
| 8 | Charger lane and Turret ring warnings | Flat strip and bar, plain ring | `warning_lane.png`, `warning_bar.png`, `LaneFade.shader`, ring line | 128 x 128 px, tileable | `Art/Sprites/` | code | Python, Unity | Style v1 |
| 9 | Pillars, three crack patterns | Dark grey square | `pillar_1.png` to `pillar_3.png` | 256 x 256 px | `Art/Sprites/` | code | Python | 4 |
| 10 | Wall tile and entrance door | Grey and brown blocks | `wall_tile.png`, `door.png` | 512 x 128, 128 x 256 px | `Art/Sprites/` | code | Python | 9 |
| 11 | Wall lantern and its glow | Nothing | `lantern.png`, `lantern_glow.png` | 96 x 96, 384 x 384 px | `Art/Sprites/` | code | Python | 10 |
| 12 | Panel, buttons, hearts, dash bar, wave pips, title mark | Flat rectangles and squares | `ui_panel` (96 x 96, border 32), `ui_button_normal`, `_hover`, `_pressed`, `_disabled` (64 x 64, border 24), `ui_plate` (48 x 48, border 16), `ui_bar_frame` (48 x 24, border 8), `ui_bar_fill` (16 x 16), `ui_heart_full`, `_empty` (80 x 80), `ui_pip_full`, `_empty` (48 x 48), `ui_title_mark` (900 x 40), all `.png` | see left, in px | `Art/UI/` | code | Python | Style v1 |
| 13 | Font: Chakra Petch, Bold and Medium | Unity's built-in font | `ChakraPetch-Bold.ttf`, `ChakraPetch-Medium.ttf` | n/a | `Art/Fonts/` | pack | Cadson Demak, OFL-1.1 | n/a |
| 14 | White kill flash for coloured sprites | White tint | `SpriteFlash.shader` | n/a | `Art/Shaders/` | code | Unity shader | 2, 3 |
| 15 | Dash trail, slash arc, impact sparks | Nothing | `fx_slash.png`, `fx_spark.png` and scripts | 192 x 192, 32 x 16 px; under 0.5 s | `Art/Sprites/` | code | Unity, Python | 1 |
| 16 | App icon | Nothing | `app_icon.png` | 256 x 256 px | `Art/UI/` | code (from 1) | Python | 1 |
| 17 | 15 sound effects (listed below) | Silence | `sfx_*.wav` | 0.05-1 s | `Audio/SFX/` | code | Python | Style v1 |
| 18 | Victory and defeat jingles | Silence | `jingle_victory.wav`, `jingle_defeat.wav` | 2-4 s | `Audio/SFX/` | code | Python | Style v1 |
| 19 | Combat music loop | Silence | `music_combat.ogg` | 2-3 min | `Audio/Music/` | generate | Gemini app (my decision on 2026-12-26, instead of Suno Pro) | Style v1 |

**Sound effects:** dash, enemy destroyed, projectile destroyed, player hurt, player defeated, dash ready, Charger warning, Charger launch, Charger wall stop, Turret charge, Turret shot, group arrives, wave cleared, UI hover, UI click. No footsteps, because walking is constant. The main menu stays silent.

**Kinds of code-made variants (two required, four planned):** crack patterns on pillars and walls, dash afterimages, the shader hit flash, random sound pitch.

**File names.** Rows 8, 12, 15 and 17 give name patterns. The plan of the phase that makes them lists every exact file name and size before production starts.

**From original to game size.** Image tools do not deliver the sizes above. The agent makes a resized, cropped or converted copy of the chosen original and never changes the original. The change is written under "Your changes" in `Docs/AssetLog.md`.

**Existing visuals without a row:**

| Visual | Decision | Phase |
|---|---|---|
| Kill shockwave ring (F09) | Kept as it is: a thin white ring made by code | n/a |
| Enemy arrival fade-in, 0.5 s | Kept as it is; it fades in the new sprites too | n/a |
| Strips of camera colour outside the side walls, about 0.78 units each | Camera background colour set to ink #0D0F16 | F08b |

**Scaled objects.** A new sprite at 128 pixels per unit would show at the wrong size on these, so the phase's plan must handle the scale and keep the collider's size in the world the same:

| Object | Today | Phase |
|---|---|---|
| The player's nose (becomes the gem) | Scale 0.25 | F08a |
| Pillar | Scale 2, with a 1 x 1 collider | F08b |
| Charger lane | `ChargerLaneView` stretches a 1 x 1 sprite, so a tiled texture would stretch | F08b |
| Walls and door | Scaled squares with colliders on the same object | F08b |

### Accepted when

| # | Check |
|---|---|
| 1 | Faces right; reads at 54 px on the slate floor; the solid body matches the collider |
| 2 | Points up; its direction is clear at 54 px |
| 3 | Looks the same from every side; not confused with the Charger |
| 4 | Low contrast; nothing in it looks solid or like a warning; hero, enemies and shots stay clear on it |
| 5 | Overhead ruin with a calm centre, so the menu text stays readable |
| 6 | Cyan when the dash is ready, stone when it is not |
| 7 | Round, and its edge matches the collider |
| 8 | Same size and timing as before; the clearest thing on the floor |
| 9 | Fills exactly 2 x 2 units and is clearly solid; collider unchanged |
| 10 | Tiled, not stretched; colliders unchanged |
| 11 | On walls only; never mistaken for a warning |
| 12 | Same functions as before; clear hover, pressed and disabled states |
| 13 | Every text uses it; the licence file is included |
| 14 | A killed enemy turns fully white for the same 0.2 s |
| 15 | Cyan or ivory; never hides a warning |
| 16 | Recognisable as the hero at 32 px |
| 17 | Each event has its own recognisable sound |
| 18 | Heard over the ending panel; fits the mood, and the music once it is chosen |
| 19 | Loops without a click; the sound effects stay audible over it |

### Generation budget

| | Planned | Reserve for corrections | Cap |
|---|---|---|---|
| Images: 4 for the anchor, 2 each for assets 2-5 | 12 | 8 | 20 |
| Music | 2 | 2 | 4 |

ChatGPT plan: Plus. OpenAI publishes no exact image limit for it that the AI could find, so images are made in small batches. Music: Gemini app, Google AI Pro (student) (Suno is not used).

Google's terms were checked twice (2026-12-25 and 2026-12-26) and do not say whether a Gemini track may be published in a game, so I first chose Suno's paid plan. Later that day I decided to use Gemini after all, knowing that this stays open (`Docs/Plans/F08d-audio.md`). The result of both checks is in `Docs/AssetLog.md`.

## Prompts

### player_idle.png · style v1 · attach: nothing (this is the anchor)

A masked swordsman seen from straight overhead, facing right. His round body is a stone-grey cloak with broad ivory shoulder guards. A large ivory mask comes to one sharp point on the right side. One crimson scarf trails from his neck to the left, past the body. A short sheathed blade lies close along his lower side.

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

One single subject, centred on a square 1024 x 1024 image with a fully transparent background. The solid body fits a circle two thirds of the image width; only thin trim extends past it, and nothing touches the image edge. The outline is about 4% of the image width. No ground, frame, text, particles or other objects.

### enemy_charger.png · style v1 · attach: player_idle.png (the anchor)

An ancient armoured ram machine seen from straight overhead, pointing straight up. Its body is a sharp wedge of heavy crimson plates, narrow at the front and widest at the back. One ivory ram point forms the tip at the top. Two short stone-grey fins stick out at the back, one on each side. It has the same line thickness, colours and shading as the attached image, but it is a machine, not a person, with no eyes and no cyan.

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

One single subject, centred on a square 1024 x 1024 image with a fully transparent background. The solid body fits a circle two thirds of the image width; only thin trim extends past it, and nothing touches the image edge. The outline is about 4% of the image width. No ground, frame, text, particles or other objects.

### enemy_turret.png · style v1 · attach: player_idle.png (the anchor)

An ancient octagonal war machine seen from straight overhead. Heavy crimson armour plates form a regular octagon on a stone-grey rim, with eight short, equal vents of solid dark ink with no cyan or light in them, one in the middle of each side. One round ivory core sits exactly in the centre. It looks the same from every side and has no barrel. It has the same line thickness, colours and shading as the attached image, but it is a machine, not a person.

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

One single subject, centred on a square 1024 x 1024 image with a fully transparent background. The solid body fits a circle two thirds of the image width; only thin trim extends past it, and nothing touches the image edge. The outline is about 4% of the image width. No ground, frame, text, particles or other objects.

### arena_background.png · style v1 · attach: player_idle.png (the anchor)

The floor of an ancient stone courtyard seen from straight overhead. Large, equal square slabs of dark slate lie in straight rows, about sixteen across and nine down, with thin ink joints. A few slabs have one short crack or a chipped corner, and the slabs near the middle are slightly lighter than those at the edges. The whole floor is calm, flat and low in contrast, in slate and ink tones only. There is no symbol, ring, hole, rubble, step, wall, pillar, lantern or light. It has the same line style as the attached image, but shows no character.

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

A wide 16:9 landscape image. The artwork fills the whole image, edge to edge, with straight flush borders. No transparent areas, frame, text, characters or loose objects crossing the edge.

### menu_background.png · style v1 · attach: player_idle.png (the anchor), enemy_charger.png, enemy_turret.png

The ruins of an ancient stone courtyard seen from straight overhead. The whole middle of the picture is a calm, empty floor of large dark slate slabs with thin ink joints, low in contrast. Only along the outer edges stand broken stone-grey walls and square pillars, a few small amber lanterns, and two wrecked crimson war machines: a sharp wedge split in two near the upper left corner, and a cracked octagon near the lower right corner. The machines are dead, with no light, no eyes and no cyan. It has the same line style as the attached images, but shows no person.

Bold ink-and-cel game art for a dark ancient ruin. Thick, even ink outline in #0D0F16, big simple silhouettes, flat colour in two or three tones, no gradients, no texture, no fine ornament. Use only slate #252B3B, stone #5A6480, ivory #F2E8D5, crimson #E23B4A, cyan #2DE2E6 and amber #F6C667, with darker or lighter tones of them; never orange. Seen from straight overhead and lit evenly from directly above, with lighter centres, darker rims and no cast shadows. Mood: swift, fierce, ancient. No modern technology.

A wide 16:9 landscape image. The artwork fills the whole image, edge to edge, with straight flush borders. No transparent areas, frame, text, characters or loose objects crossing the edge.

### music_combat.ogg · style v1 · attach: nothing · Gemini app, Create music: Pro, full length, instrumental

Create an instrumental combat track for a dark ancient ruin, about 2 minutes 45 seconds long. Mood: swift, fierce, ancient. 140 BPM, D minor, steady 4/4. Driving hand drums and deep frame drums from the very first beat, a low cello and double bass ostinato, and fast plucked lute strings playing short repeating phrases. The same high energy all the way through: no intro, no quiet part, no big finale, no fade-out. Dry, close sound with room in the high range for sword swishes and impacts. No vocals, no choir, no synths, no electronic drums, no electric guitar, no brass fanfare, no piano.

## Prompt notes

When a result drifts, one thing changes in the saved prompt, and what fixed it is written here, per tool.

- **ChatGPT, `enemy_charger.png`, 2026-12-25:** candidates c1 and c2 had cyan eyes that nobody asked for; cyan is kept for the dash. Changed: "not a person." became "not a person, with no eyes and no cyan." Result: no cyan at all in c3 and c4.
- **ChatGPT, `enemy_turret.png`, 2026-12-25:** candidates c1 and c2 had glowing cyan vents instead of dark ones. Changed: "eight short, equal, dark vents" became "eight short, equal vents of solid dark ink with no cyan or light in them". Result: no cyan at all in c3 and c4.

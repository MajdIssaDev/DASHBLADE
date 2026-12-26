"""F08c interface images (style v1, Docs/ArtStyle.md). Python 3 with Pillow and NumPy.

  python Tools/AssetGen/ui.py draw
      Draws the 14 code-made images: panel, plate, buttons, hearts, pips, dash bar, title mark and app icon.
  python Tools/AssetGen/ui.py check
      Measures them: size, colours, and the contrast between text and what is behind it.
  python Tools/AssetGen/ui.py background <original>
      Crops an original to 16:9 and resizes it to 1920 x 1080 px; nothing is repainted. Also measures it.
  python Tools/AssetGen/ui.py preview <name.png> <bold font> <medium font> [<menu background>]
      Shows menu, Credits, HUD, button states, endings and icon at game size (1920 x 1080 layout).

Everything is written to Tools/AssetGen/output/ (ignored by Git). Originals in ArtSource/ are only read.
"""
import math
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

from actors import OUT, PALETTE, load, rgb, save
from arena import (AMBER, AMBER_DARK, AMBER_LIGHT, CYAN, INK, IVORY, SLATE, SLATE_DARK, STONE, STONE_DARK, Canvas,
                   near_share)

CRIMSON, CRIMSON_DARK, CRIMSON_LIGHT = rgb(PALETTE["crimson"]), rgb("A22E3A"), rgb("E55E66")
CYAN_DARK, CYAN_LIGHT = rgb("23A3A8"), rgb("54E3E3")
ROOT = OUT.parents[2]
BACKGROUND_SIZE = (1920, 1080)

SIZES = {
    "ui_panel": (96, 96), "ui_plate": (48, 48),
    "ui_button_normal": (64, 64), "ui_button_hover": (64, 64), "ui_button_pressed": (64, 64), "ui_button_disabled": (64, 64),
    "ui_heart_full": (80, 80), "ui_heart_empty": (80, 80), "ui_pip_full": (48, 48), "ui_pip_empty": (48, 48),
    "ui_bar_frame": (48, 24), "ui_bar_fill": (16, 16), "ui_title_mark": (900, 40), "app_icon": (256, 256),
}
BORDERS = {"ui_panel": 32, "ui_plate": 16, "ui_button_normal": 24, "ui_button_hover": 24, "ui_button_pressed": 24,
           "ui_button_disabled": 24, "ui_bar_frame": 8}
SINK = 4                                      # a pressed button sits this much lower


def draw_boxes():
    c = Canvas(96, 96)
    c.cut_box(0, 0, 96, 96, 22, INK)
    c.cut_box(5, 5, 91, 91, 20, STONE)
    c.cut_box(9, 9, 87, 87, 18.5, SLATE_DARK)
    c.cut_box(16, 16, 80, 80, 15.5, SLATE)
    save(c.image(), "ui_panel.png")

    c = Canvas(48, 48)
    c.cut_box(0, 0, 48, 48, 11, INK)
    c.cut_box(3, 3, 45, 45, 10, SLATE)
    save(c.image(), "ui_plate.png")


def draw_buttons():
    # The block stands 4 px above its ink edge; pressed, it sits on it.
    looks = {"normal": (STONE_DARK, STONE), "hover": (CYAN_DARK, CYAN), "disabled": (SLATE_DARK, SLATE)}
    for name, (rim, middle) in looks.items():
        c = Canvas(64, 64)
        c.cut_box(0, 0, 64, 64, 15, INK)
        c.cut_box(4, 4, 60, 60 - SINK, 13, rim)
        c.cut_box(8, 8, 56, 56 - SINK, 11.5, middle)
        save(c.image(), f"ui_button_{name}.png")
    c = Canvas(64, 64)
    c.cut_box(0, SINK, 64, 64, 15, INK)
    c.cut_box(4, 4 + SINK, 60, 60, 13, CYAN_DARK)
    save(c.image(), "ui_button_pressed.png")


def heart(c, inset, colour):
    """A heart that fills the 80 px image, made smaller by `inset` px on every side."""
    points = []
    for i in range(180):
        a = 2 * math.pi * i / 180
        x = 16 * math.sin(a) ** 3
        y = -(13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a))
        points.append((x, y))
    top, bottom = min(y for _, y in points), max(y for _, y in points)
    scale = (76 - 2 * inset) / 32
    middle = (top + bottom) / 2
    c.polygon([(40 + x * scale, 40 + (y - middle) * scale) for x, y in points], colour)


def draw_hearts_and_pips():
    c = Canvas(80, 80)
    heart(c, 0, INK)
    heart(c, 7, CRIMSON_DARK)
    heart(c, 12, CRIMSON)
    c.polygon([(22, 30), (28, 23), (35, 26), (28, 35)], CRIMSON_LIGHT)
    save(c.image(), "ui_heart_full.png")
    c = Canvas(80, 80)
    heart(c, 0, INK)
    heart(c, 7, STONE_DARK)
    heart(c, 13, INK)
    save(c.image(), "ui_heart_empty.png")

    def diamond(inset, colour):
        r = 24 - inset * math.sqrt(2)
        c.polygon([(24, 24 - r), (24 + r, 24), (24, 24 + r), (24 - r, 24)], colour)

    c = Canvas(48, 48)
    for inset, colour in ((0, INK), (4, AMBER_DARK), (7, AMBER), (11, AMBER_LIGHT)):
        diamond(inset, colour)
    save(c.image(), "ui_pip_full.png")
    c = Canvas(48, 48)
    for inset, colour in ((0, INK), (4, STONE_DARK), (7, INK)):
        diamond(inset, colour)
    save(c.image(), "ui_pip_empty.png")


def draw_bar():
    c = Canvas(48, 24)
    c.cut_box(0, 0, 48, 24, 4, INK)
    c.cut_box(3, 3, 45, 21, 2, SLATE_DARK)
    save(c.image(), "ui_bar_frame.png")
    c = Canvas(16, 16, CYAN)
    c.box(0, 0, 16, 4, CYAN_LIGHT)
    c.box(0, 12, 16, 16, CYAN_DARK)
    save(c.image(), "ui_bar_fill.png")


def draw_title_mark():
    # A blade that points right, like the hero: ivory steel, a cyan edge and a crimson grip.
    c = Canvas(900, 40)
    c.polygon([(0, 20), (14, 8), (112, 8), (112, 0), (132, 0), (132, 6), (820, 6), (899, 20), (899, 24), (820, 34),
               (132, 34), (132, 40), (112, 40), (112, 32), (14, 32)], INK)
    c.polygon([(8, 20), (17, 13), (112, 13), (112, 27), (17, 27)], CRIMSON)
    c.box(117, 5, 127, 35, STONE)
    c.polygon([(132, 11), (819, 11), (888, 22), (819, 22), (132, 22)], IVORY)
    c.polygon([(132, 22), (888, 22), (819, 29), (132, 29)], CYAN)
    save(c.image(), "ui_title_mark.png")


def draw_icon():
    c = Canvas(256, 256)
    c.cut_box(0, 0, 256, 256, 36, INK)
    c.cut_box(12, 12, 244, 244, 31, STONE)
    c.cut_box(20, 20, 236, 236, 28, SLATE)
    icon = c.image()
    hero = load(ROOT / "ArtSource/player_idle.png")
    hero = hero.crop(hero.getchannel("A").point(lambda v: 255 if v > 8 else 0).getbbox())
    scale = 204 / max(hero.size)
    # Resized with the alpha multiplied in, so no colour from see-through pixels reaches the edge.
    hero = hero.convert("RGBa").resize((round(hero.width * scale), round(hero.height * scale)), Image.LANCZOS).convert("RGBA")
    icon.alpha_composite(hero, ((256 - hero.width) // 2, (256 - hero.height) // 2))
    save(icon, "app_icon.png")


def draw():
    for part in (draw_boxes, draw_buttons, draw_hearts_and_pips, draw_bar, draw_title_mark, draw_icon):
        part()


def contrast(first, second):
    def light(colour):
        c = np.array(colour) / 255
        return float(np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4) @ (0.2126, 0.7152, 0.0722))
    a, b = sorted((light(first), light(second)), reverse=True)
    return (a + 0.05) / (b + 0.05)


def check():
    for name, size in SIZES.items():
        pixels = np.asarray(load(OUT / f"{name}.png")).astype(float)
        visible = pixels[pixels[..., 3] > 0][:, :3]
        fits = "ok" if pixels.shape[:2] == size[::-1] else "WRONG SIZE"
        print(f"{name}: {pixels.shape[1]} x {pixels.shape[0]} px {fits}, near the palette {near_share(visible):.1%}")
    for what, text, behind in (("button, normal", IVORY, STONE), ("button, hover", INK, CYAN), ("button, pressed", INK, CYAN_DARK),
                               ("button, disabled", STONE, SLATE), ("panel and plate", IVORY, SLATE), ("VICTORY", AMBER, SLATE), ("DEFEAT", CRIMSON, SLATE)):
        print(f"contrast, {what}: {contrast(text, behind):.1f}")


def background(original):
    image = Image.open(original)
    print(f"original: {image.width} x {image.height} px, {image.mode}")
    if image.mode != "RGB":
        lowest = image.convert("RGBA").getchannel("A").getextrema()[0]
        print(f"lowest opacity: {lowest}")
        image = image.convert("RGB")
    width, height = min(image.width, image.height * 16 / 9), min(image.height, image.width * 9 / 16)
    left, top = (image.width - width) / 2, (image.height - height) / 2
    copy = image.resize(BACKGROUND_SIZE, Image.LANCZOS, box=(left, top, left + width, top + height))
    save(copy, "menu_background.png")

    pixels = np.asarray(copy).reshape(-1, 3).astype(float)
    names = list(PALETTE)
    nearest = np.linalg.norm(pixels[::5, None] - np.array([rgb(PALETTE[n]) for n in names], float)[None], axis=2).argmin(axis=1)
    print("nearest palette colour:", ", ".join(f"{n} {np.mean(nearest == i):.2%}" for i, n in enumerate(names)))
    middle = np.asarray(copy)[120:960, 480:1440].astype(float) @ (0.2126, 0.7152, 0.0722)
    print(f"middle (where title and panel stand): brightness {middle.mean():.0f} of 255, spread {middle.std():.0f}")


def preview(name, bold_path, medium_path, menu_background=None):
    art = {key: load(OUT / f"{key}.png") for key in SIZES}
    sprites = ROOT / "Assets/_Game/Art/Sprites"

    def bold(size):
        return ImageFont.truetype(bold_path, size)

    def medium(size):
        return ImageFont.truetype(medium_path, size)

    def sliced(key, width, height):
        """Stretches an image the way Unity's Sliced mode does: corners stay, edges and middle stretch."""
        source, b = art[key], BORDERS[key]
        result = Image.new("RGBA", (width, height))
        xs, ys = ((0, b), (b, source.width - b), (source.width - b, source.width)), ((0, b), (b, source.height - b), (source.height - b, source.height))
        xd, yd = ((0, b), (b, width - b), (width - b, width)), ((0, b), (b, height - b), (height - b, height))
        for (sl, sr), (dl, dr) in zip(xs, xd):
            for (st, sb), (dt, db) in zip(ys, yd):
                if dr > dl and db > dt:
                    result.paste(source.crop((sl, st, sr, sb)).resize((dr - dl, db - dt), Image.BILINEAR), (dl, dt))
        return result

    def put(screen, image, x, y):
        """Centre at (x, y), measured from the middle of the screen, y up, like the RectTransforms."""
        screen.alpha_composite(image, (round(screen.width / 2 + x - image.width / 2), round(screen.height / 2 - y - image.height / 2)))

    def write(screen, text, x, y, font, colour, outline=0, anchor="mm"):
        ImageDraw.Draw(screen).text((screen.width / 2 + x, screen.height / 2 - y), text, font=font, fill=colour + (255,),
                                    anchor=anchor, stroke_width=outline, stroke_fill=INK + (255,))

    def button(screen, text, x, y, width=400, height=84, state="normal"):
        put(screen, sliced(f"ui_button_{state}", width, height), x, y)
        colour = {"normal": IVORY, "disabled": STONE}.get(state, INK)
        write(screen, text, x, y + 2 - (SINK if state == "pressed" else 0), bold(44), colour)

    def menu(credits):
        screen = Image.new("RGBA", BACKGROUND_SIZE, SLATE_DARK + (255,))
        if menu_background:
            screen.paste(Image.open(menu_background).convert("RGB").resize(BACKGROUND_SIZE))
        else:
            floor = Image.open(sprites / "arena_background.png").convert("RGB").resize(BACKGROUND_SIZE)
            screen.paste(floor)
        write(screen, "DASHBLADE", 0, 364, bold(150), IVORY, 8)
        put(screen, art["ui_title_mark"], 0, 266)
        put(screen, sliced("ui_panel", 860, 620), 0, -100)
        if credits:
            write(screen, "CREDITS", 0, 135, bold(72), IVORY)
            lines = ["Design and direction: MajdIssaDev", "Code and drawn art: Claude Code (Claude Opus)", "Hero, enemies and backgrounds: images made with AI (ChatGPT)",
                     "Font: Chakra Petch, OFL-1.1,", "(c) 2018 The Chakra Petch Project Authors", "Made with Unity"]
            for i, line in enumerate(lines):
                write(screen, line, 0, 60 - 46 * i, medium(28), IVORY)
            button(screen, "Back", 308, -334, 180)
        else:
            for i, line in enumerate(["WASD or arrow keys: move", "Mouse: aim", "Left-click: dash and slash"]):
                write(screen, line, 0, 155 - 46 * i, medium(34), IVORY)
            write(screen, "Clear all three waves. You have three hearts.", 0, 5, medium(34), IVORY)
            for text, y, state in (("Play", -105, "hover"), ("Credits", -205, "normal"), ("Quit", -305, "normal")):
                button(screen, text, 0, y, state=state)
        return screen

    def hud(hearts, wave, dash):
        row = Image.new("RGBA", (1920, 162), INK + (255,))
        floor = Image.open(sprites / "arena_background.png").convert("RGB").resize((1728, 972))
        row.paste(floor.crop((0, 0, 1728, 108)), (96, 54))
        wall = load(sprites / "wall_tile.png").resize((216, 54), Image.LANCZOS)
        for x in range(42, 1878, 216):
            row.paste(wall.crop((0, 0, min(216, 1878 - x), 54)), (x, 0))
        y = 54
        put(row, sliced("ui_plate", 156, 48), -828, y)
        for i in range(3):
            put(row, art["ui_heart_full" if i < hearts else "ui_heart_empty"].resize((40, 40), Image.LANCZOS), -874 + 46 * i, y)
        put(row, sliced("ui_plate", 336, 48), 0, y)
        write(row, f"Wave {wave} / 3", -52, y + 1, medium(36), IVORY)
        for i in range(3):
            put(row, art["ui_pip_full" if i < wave else "ui_pip_empty"].resize((24, 24), Image.LANCZOS), 76 + 30 * i, y)
        put(row, sliced("ui_plate", 264, 48), 774, y)
        put(row, sliced("ui_bar_frame", 240, 24), 774, y)
        if dash > 0:
            fill = art["ui_bar_fill"].resize((round(232 * dash), 16))
            put(row, fill, 774 - 116 + fill.width / 2, y)
        return row

    def ending(title, message, colour):
        view = Image.new("RGBA", (1100, 660), (8, 9, 12, 255))
        put(view, sliced("ui_panel", 1000, 600), 0, 0)
        write(view, title, 0, 170, bold(120), colour)
        write(view, message, 0, 40, medium(44), IVORY)
        for text, x in (("Retry", -300), ("Menu", 0), ("Quit", 300)):
            button(view, text, x, -160, 260, 90)
        return view

    sheet = Image.new("RGBA", (3880, 2380), (70, 74, 86, 255))
    sheet.paste(menu(False), (20, 20))
    sheet.paste(menu(True), (1940, 20))
    sheet.paste(hud(3, 1, 1.0), (20, 1130))
    sheet.paste(hud(2, 2, 0.45), (1940, 1130))
    states = Image.new("RGBA", (1920, 160), SLATE + (255,))
    for i, state in enumerate(("normal", "hover", "pressed", "disabled")):
        button(states, state.capitalize(), -690 + 460 * i, 0, state=state)
    sheet.paste(states, (20, 1330))
    icons = Image.new("RGBA", (1920, 300), (225, 225, 228, 255))
    x = 40
    for size in (256, 128, 64, 48, 32):
        icons.alpha_composite(art["app_icon"].resize((size, size), Image.LANCZOS), (x, 22))
        x += size + 50
    sheet.paste(icons, (1940, 1330))
    sheet.paste(ending("VICTORY", "All three waves cleared.", AMBER), (20, 1700))
    sheet.paste(ending("DEFEAT", "You lost all three hearts.", CRIMSON), (1160, 1700))
    save(sheet.convert("RGB"), name)


if __name__ == "__main__":
    commands = {"draw": draw, "check": check, "background": background, "preview": preview}
    if len(sys.argv) < 2 or sys.argv[1] not in commands:
        sys.exit(__doc__)
    commands[sys.argv[1]](*sys.argv[2:])

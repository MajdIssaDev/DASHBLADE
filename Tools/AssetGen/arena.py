"""F08b arena images (style v1, Docs/ArtStyle.md). Python 3 with Pillow and NumPy.

  python Tools/AssetGen/arena.py draw
      Draws the 11 code-made images: wall, door, pillars, lantern, glow, lane, bar, slash and spark.
  python Tools/AssetGen/arena.py check
      Measures them: size, colours, and matching left and right edges on the images that repeat.
  python Tools/AssetGen/arena.py floor <original>
      Crops an original to 16:9 and enlarges it to 4096 x 2304 px; nothing is repainted. Also measures it.
  python Tools/AssetGen/arena.py preview <name.png> [<floor image>]
      Puts everything together at game size (1920 x 1080). Without a floor image it uses plain slate slabs.

Everything is written to Tools/AssetGen/output/ (ignored by Git). Originals in ArtSource/ are only read.
"""
import math
import sys

import numpy as np
from PIL import Image, ImageDraw

from actors import NEAR, OUT, PALETTE, SMOOTH, TONES, load, rgb, save

UNIT, GAME_UNIT = 128, 54
LINE = 7                                      # the style's outline on a 1-unit body
FLOOR_SIZE = (4096, 2304)
INK, SLATE, STONE, IVORY = (rgb(PALETTE[c]) for c in ("ink", "slate", "stone", "ivory"))
ORANGE, CYAN, AMBER = (rgb(PALETTE[c]) for c in ("orange", "cyan", "amber"))
STONE_DARK, STONE_LIGHT, SLATE_DARK, SLATE_LIGHT = rgb("434A60"), rgb("787E91"), rgb("1E2330"), rgb("4E515A")
AMBER_DARK, AMBER_LIGHT = rgb("B08F4F"), rgb("F5CD7D")

SIZES = {
    "wall_tile": (512, 128), "door": (128, 256), "pillar_1": (256, 256), "pillar_2": (256, 256), "pillar_3": (256, 256),
    "lantern": (96, 96), "lantern_glow": (384, 384), "warning_lane": (128, 128), "warning_bar": (128, 128),
    "fx_slash": (192, 192), "fx_spark": (32, 16),
}
REPEATED = ("wall_tile", "warning_lane", "warning_bar")


class Canvas:
    """Draws in final pixels on a larger image, so edges come out smooth. Later shapes cover earlier ones."""

    def __init__(self, width, height, background=None):
        self.size = (width, height)
        self.colour = Image.new("RGB", self.size, background or INK)
        self.alpha = Image.new("L", self.size, 0 if background is None else 255)

    def shape(self, draw_on, colour, alpha=1.0):
        big = Image.new("L", (self.size[0] * SMOOTH, self.size[1] * SMOOTH), 0)
        draw_on(ImageDraw.Draw(big))
        mask = big.resize(self.size, Image.BOX)
        self.colour.paste(Image.new("RGB", self.size, colour), (0, 0), mask)
        level = Image.new("L", self.size, round(alpha * 255))
        self.alpha.paste(level, (0, 0), mask)

    def polygon(self, points, colour, alpha=1.0):
        scaled = [(x * SMOOTH, y * SMOOTH) for x, y in points]
        self.shape(lambda d: d.polygon(scaled, fill=255), colour, alpha)

    def box(self, left, top, right, bottom, colour, alpha=1.0):
        s = SMOOTH
        self.shape(lambda d: d.rectangle([left * s, top * s, right * s - 1, bottom * s - 1], fill=255), colour, alpha)

    def cut_box(self, left, top, right, bottom, cut, colour):
        self.polygon([(left + cut, top), (right - cut, top), (right, top + cut), (right, bottom - cut),
                      (right - cut, bottom), (left + cut, bottom), (left, bottom - cut), (left, top + cut)], colour)

    def crack(self, points, width):
        """An ink line that starts at full width and ends in a point."""
        left, right = [], []
        for i, (x, y) in enumerate(points):
            ax, ay = points[max(0, i - 1)]
            bx, by = points[min(len(points) - 1, i + 1)]
            length = math.hypot(bx - ax, by - ay)
            half = width / 2 * (1 - i / (len(points) - 1))
            left.append((x - (by - ay) / length * half, y + (bx - ax) / length * half))
            right.append((x + (by - ay) / length * half, y - (bx - ax) / length * half))
        self.polygon(left + right[::-1], INK)

    def image(self):
        result = self.colour.copy()
        result.putalpha(self.alpha)
        return result


def draw_wall():
    # Four blocks of 1 unit, each with its own crack or chip. Half an outline on every side: neighbours complete it.
    c = Canvas(512, 128, INK)
    half = LINE / 2
    for i in range(4):
        x = i * UNIT
        c.cut_box(x + half, LINE, x + UNIT - half, UNIT - LINE, 8, STONE_DARK)
        c.cut_box(x + half + 11, LINE + 11, x + UNIT - half - 11, UNIT - LINE - 11, 5, STONE)
    c.crack([(150, 7), (166, 30), (160, 48), (178, 66)], 7)
    c.polygon([(380, 128), (380, 100), (362, 108), (352, 128)], INK)
    c.crack([(508, 84), (482, 78), (470, 60), (448, 56)], 7)
    save(c.image(), "wall_tile.png")


def draw_door():
    # A closed double gate, seen from above like the wall it sits in; its two leaves meet in the middle.
    c = Canvas(128, 256, INK)
    c.cut_box(LINE, LINE, 128 - LINE, 256 - LINE, 8, STONE_DARK)
    c.box(20, 20, 108, 236, INK)
    for top, bottom in ((27, 124.5), (131.5, 229)):
        c.box(27, top, 101, bottom, SLATE_DARK)
        c.box(35, top + 8, 93, bottom - 8, SLATE)
        middle = (top + bottom) / 2
        c.box(27, middle - 13, 101, middle + 13, INK)
        c.box(27, middle - 7, 101, middle + 7, STONE)
    for y in (108, 148):
        c.shape(lambda d, y=y: d.ellipse([v * SMOOTH for v in (52, y - 12, 76, y + 12)], fill=255), INK)
        c.shape(lambda d, y=y: d.ellipse([v * SMOOTH for v in (58, y - 6, 70, y + 6)], fill=255), AMBER_DARK)
    save(c.image(), "door.png")


def draw_pillars():
    cracks = {
        1: lambda c: (c.crack([(250, 74), (212, 84), (196, 112), (158, 118)], 11),
                      c.crack([(196, 112), (190, 140), (172, 154)], 8)),
        2: lambda c: (c.crack([(70, 250), (82, 208), (112, 190), (116, 150)], 11),
                      c.polygon([(7, 7), (52, 7), (38, 26), (26, 30), (7, 50)], INK)),
        3: lambda c: (c.crack([(7, 96), (44, 104), (60, 134), (100, 140), (118, 168)], 11),
                      c.crack([(180, 7), (172, 44), (186, 70)], 9),
                      c.polygon([(249, 249), (210, 249), (222, 230), (249, 214)], INK)),
    }
    for number, add_cracks in cracks.items():
        c = Canvas(256, 256, INK)
        c.box(LINE, LINE, 256 - LINE, 256 - LINE, STONE_DARK)
        c.box(30, 30, 226, 226, INK)
        c.box(37, 37, 219, 219, STONE)
        c.cut_box(62, 62, 194, 194, 14, STONE_LIGHT)
        add_cracks(c)
        save(c.image(), f"pillar_{number}.png")


def draw_lantern():
    c = Canvas(96, 96)
    c.cut_box(8, 8, 88, 88, 20, INK)
    c.cut_box(15, 15, 81, 81, 17, STONE_DARK)
    c.cut_box(23, 23, 73, 73, 14, INK)
    c.cut_box(29, 29, 67, 67, 11, AMBER)
    c.cut_box(39, 39, 57, 57, 5, AMBER_LIGHT)
    save(c.image(), "lantern.png")

    # The glow is the style's only gradient: amber, strongest at the lantern, gone at the edge. Only the right half is
    # drawn, and each lantern turns it towards the floor, so nothing shines outside the arena.
    size = 384
    y, x = np.mgrid[:size, :size] + 0.5
    distance = np.clip(np.hypot(x - size / 2, y - size / 2) / (size / 2), 0, 1)
    alpha = np.where(x >= size / 2, 0.55 * (1 - distance) ** 1.5, 0)
    pixels = np.empty((size, size, 4), np.uint8)
    pixels[..., :3] = AMBER
    pixels[..., 3] = np.round(alpha * 255)
    save(Image.fromarray(pixels, "RGBA"), "lantern_glow.png")


def draw_warnings():
    # The lane runs to the right (+X). One tile is 1 x 1 unit: one bold chevron over the lane's full width, so its two
    # ends mark the edges, on a faint tint. No border lines: with them it looked like a carpet.
    chevron = [(6, 0), (56, 0), (112, 64), (56, 128), (6, 128), (62, 64)]
    c = Canvas(128, 128)
    c.box(0, 0, 128, 128, ORANGE, 0.1)
    c.polygon(chevron, ORANGE, 0.45)
    save(c.image(), "warning_lane.png")

    # The bar lights the same chevrons up as it passes them.
    c = Canvas(128, 128)
    c.box(0, 0, 128, 128, ORANGE, 0.3)
    c.polygon(chevron, ORANGE)
    save(c.image(), "warning_bar.png")


def draw_effects():
    # The slash: a crescent in front of the hero, who is in the middle of the image and faces right.
    # Each crescent is a circle minus a larger circle that lies further back, so it ends in two points.
    def crescent(colour, outer, inner, back):
        middle, steps = 96, 96
        end = math.acos((inner ** 2 - outer ** 2 - back ** 2) / (2 * outer * back))
        inner_end = math.atan2(outer * math.sin(end), outer * math.cos(end) + back)
        front = [(-end + 2 * end * i / steps) for i in range(steps + 1)]
        rear = [(inner_end - 2 * inner_end * i / steps) for i in range(steps + 1)]
        c.polygon([(middle + outer * math.cos(a), middle + outer * math.sin(a)) for a in front]
                  + [(middle - back + inner * math.cos(a), middle + inner * math.sin(a)) for a in rear], colour)

    c = Canvas(192, 192)
    crescent(CYAN, 94, 96, 20)
    crescent(IVORY, 88, 98, 20)
    save(c.image(), "fx_slash.png")

    c = Canvas(32, 16)
    c.polygon([(0, 8), (20, 0), (32, 8), (20, 16)], IVORY)
    save(c.image(), "fx_spark.png")


def draw():
    for part in (draw_wall, draw_door, draw_pillars, draw_lantern, draw_warnings, draw_effects):
        part()


def near_share(pixels):
    colours = np.array([rgb(c) for c in list(PALETTE.values()) + TONES], dtype=float)
    return np.mean(np.linalg.norm(pixels[:, None, :] - colours[None], axis=2).min(axis=1) < NEAR)


def check():
    for name, size in SIZES.items():
        pixels = np.asarray(load(OUT / f"{name}.png")).astype(float)
        right_size = pixels.shape[:2] == size[::-1]
        visible = pixels[pixels[..., 3] > 0][:, :3]
        line = f"{name}: {pixels.shape[1]} x {pixels.shape[0]} px {'ok' if right_size else 'WRONG SIZE'}, near the palette {near_share(visible[::7]):.1%}"
        if name in REPEATED:
            line += f", left and right edges differ by at most {np.abs(pixels[:, 0] - pixels[:, -1]).max():.0f}"
        print(line)


def floor(original):
    image = Image.open(original)
    solid = np.asarray(image.convert("RGBA"))[..., 3].min() == 255
    print(f"original {image.width} x {image.height} px, no transparent pixel: {solid}")
    width = min(image.width, round(image.height * 16 / 9))
    height = min(image.height, round(image.width * 9 / 16))
    left, top = (image.width - width) // 2, (image.height - height) // 2
    print(f"  cropped to {width} x {height} px, enlarged {FLOOR_SIZE[0] / width:.2f} times")
    crop = image.convert("RGB").crop((left, top, left + width, top + height))
    save(crop.resize(FLOOR_SIZE, Image.LANCZOS), "arena_background.png")

    pixels = np.asarray(crop.resize((480, 270), Image.BOX)).astype(float).reshape(-1, 3)
    calm = [INK, SLATE, STONE] + [rgb(c) for c in ("3B3A3C", "1E2330", "4E515A", "434A60", "787E91")]
    loud = [rgb(PALETTE[c]) for c in ("orange", "crimson", "cyan", "amber")] + [
        rgb(c) for c in ("B6651C", "FC9D43", "A22E3A", "E55E66", "23A3A8", "54E3E3", "B08F4F", "F5CD7D")]
    distance = [np.linalg.norm(pixels[:, None, :] - np.array(group, float)[None], axis=2).min(axis=1) for group in (calm, loud)]
    light = pixels @ np.array([0.2126, 0.7152, 0.0722])
    print(f"  near the palette {near_share(pixels):.0%}; closer to a loud colour than to slate, stone or ink: "
          f"{np.count_nonzero(distance[1] < distance[0])} of {len(pixels)} sampled points")
    print(f"  brightness 0-255: middle half {np.percentile(light, 25):.0f}-{np.percentile(light, 75):.0f}, "
          f"darkest 1% {np.percentile(light, 1):.0f}, lightest 1% {np.percentile(light, 99):.0f}")


def preview(name, floor_path=None):
    # The game mixes see-through colours in linear light, so the preview does too.
    screen = np.empty((1080, 1920, 3))
    screen[:] = (np.array(INK) / 255) ** 2.2

    def put(image, x, y, width, height, angle=0.0, alpha=1.0):
        """Places an image with its centre at (x, y), in units, turned counter-clockwise."""
        image = image.convert("RGBA").resize((max(1, round(width * GAME_UNIT)), max(1, round(height * GAME_UNIT))), Image.LANCZOS)
        if alpha < 1:
            image.putalpha(image.getchannel("A").point(lambda v: round(v * alpha)))
        if angle:
            image = image.rotate(angle, Image.BICUBIC, expand=True)
        layer = Image.new("RGBA", (1920, 1080), 0)
        layer.paste(image, (round(960 + GAME_UNIT * x - image.width / 2), round(540 - GAME_UNIT * y - image.height / 2)))
        left, top, right, bottom = layer.getbbox() or (0, 0, 1, 1)
        pixels = np.asarray(layer.crop((left, top, right, bottom))) / 255
        opacity = pixels[..., 3:]
        area = screen[top:bottom, left:right]
        area[:] = area * (1 - opacity) + pixels[..., :3] ** 2.2 * opacity

    def tiled(image, length):
        result = Image.new("RGBA", (round(length * UNIT), image.height))
        for x in range(0, result.width, image.width):
            result.paste(image, (x, 0))
        return result

    art = {key: load(OUT / f"{key}.png") for key in SIZES}
    sprites = OUT.parents[2] / "Assets/_Game/Art/Sprites"
    hero, charger, turret, shot, gem = (load(sprites / f"{f}.png") for f in
                                        ("player_idle", "enemy_charger", "enemy_turret", "projectile", "player_gem"))
    if floor_path:
        put(Image.open(floor_path), 0, 0, 32, 18)
    else:
        slabs = Canvas(1728, 972, INK)
        ImageDraw.Draw(slabs.colour).rectangle([0, 0, 1728, 972], fill=SLATE)
        for i in range(17):
            ImageDraw.Draw(slabs.colour).line([(i * 108, 0), (i * 108, 972)], fill=INK, width=2)
        for i in range(10):
            ImageDraw.Draw(slabs.colour).line([(0, i * 108), (1728, i * 108)], fill=INK, width=2)
        put(slabs.image(), 0, 0, 32, 18)

    lanterns = [(-8, 9.5, -90), (8, 9.5, -90), (-8, -9.5, 90), (8, -9.5, 90),
                (-16.5, 5, 0), (-16.5, -5, 0), (16.5, 5, 180), (16.5, -5, 180)]
    for x, y, towards_floor in lanterns:
        put(art["lantern_glow"], x, y, 3, 3, towards_floor)

    # A dash to the right that has just hit a Charger, drawn in the game's order.
    silhouette = Image.new("RGBA", hero.size, CYAN + (0,))
    silhouette.putalpha(hero.getchannel("A"))
    for i in range(5):
        put(silhouette, -5 + i, -3, 1.5, 1.5, alpha=0.2 + 0.18 * i)
    put(art["fx_slash"], 0, -3, 1.5, 1.5)
    for i in range(8):
        a = math.radians(20 + 45 * i)
        put(art["fx_spark"], 1 + 0.9 * math.cos(a), -3 + 0.9 * math.sin(a), 0.25, 0.125, math.degrees(a), 0.8)
    for i in range(4):
        a = math.radians(30 + 90 * i)
        put(art["fx_spark"], 12 + 0.7 * math.cos(a), 6 + 0.7 * math.sin(a), 0.125, 0.0625, math.degrees(a), 0.8)

    def faded(image, length):
        """The Lane Fade shader: soft in front of the Charger and at the wall."""
        def smooth(value):
            value = np.clip(value, 0, 1)
            return value * value * (3 - 2 * value)
        x, room = (np.arange(image.width) + 0.5) / UNIT, length - 0.5
        ramp = smooth((x - 0.5) / min(2, room / 2)) * smooth((length - x) / min(0.75, room / 4))
        pixels = np.asarray(image).copy()
        pixels[..., 3] = np.round(pixels[..., 3] * ramp[None, :])
        return Image.fromarray(pixels, "RGBA")

    def lane(x, y, angle, length, fill):
        dx, dy = math.cos(math.radians(angle)), math.sin(math.radians(angle))
        put(faded(tiled(art["warning_lane"], length), length), x + dx * length / 2, y + dy * length / 2, length, 1, angle)
        if fill > 0:
            put(faded(tiled(art["warning_bar"], length * fill), length), x + dx * length * fill / 2, y + dy * length * fill / 2, length * fill, 1, angle)

    lane(13, 4, 180, 8, 0.35)
    lane(-13, -7.5, 35, 4.9, 0.0)

    ring = Image.new("RGBA", (GAME_UNIT * 4 * SMOOTH,) * 2, 0)
    for width, line, colour in ((2.2 + 0.11, 0.21, INK), (2.2, 0.1, ORANGE)):
        outer, scale = width / 2, GAME_UNIT * SMOOTH
        middle = 2 * scale
        ImageDraw.Draw(ring).ellipse([middle - outer * scale, middle - outer * scale, middle + outer * scale, middle + outer * scale],
                                     outline=colour + (255,), width=round(line * scale))
    put(ring, 6.5, -5.5, 4, 4)

    for y in (9.5, -9.5):
        put(tiled(art["wall_tile"], 34), 0, y, 34, 1)
    for x in (-16.5, 16.5):
        put(tiled(art["wall_tile"], 18), x, 0, 18, 1, 90)
    for i, (x, y) in enumerate([(-8, 4), (-8, -4), (-1, 0), (4, 4), (4, -4), (9, 0)]):
        put(art[f"pillar_{i % 3 + 1}"], x, y, 2, 2)
    put(art["door"], -16.5, 0, 1, 2)
    for x, y, _ in lanterns:
        put(art["lantern"], x, y, 0.75, 0.75)
    put(charger, 13, 4, 1.5, 1.5, 90)
    put(charger, -13, -7.5, 1.5, 1.5, -55)
    put(turret, 6.5, -5.5, 1.5, 1.5)
    put(shot, 2.6, -7, 0.4, 0.4)
    put(shot, 9.5, 6.5, 0.4, 0.4)
    put(hero, 0, -3, 1.5, 1.5)
    tint = Image.new("RGBA", gem.size, CYAN + (255,))
    tint.putalpha(gem.getchannel("A"))
    put(tint, 0.19, -3, 0.25, 0.25)
    save(Image.fromarray(np.round(np.clip(screen, 0, 1) ** (1 / 2.2) * 255).astype(np.uint8)), name)


if __name__ == "__main__":
    commands = {"draw": (draw, 0), "check": (check, 0), "floor": (floor, 1), "preview": (preview, 1)}
    if len(sys.argv) < 2 or sys.argv[1] not in commands or len(sys.argv) - 2 < commands[sys.argv[1]][1]:
        sys.exit(__doc__)
    commands[sys.argv[1]][0](*sys.argv[2:])

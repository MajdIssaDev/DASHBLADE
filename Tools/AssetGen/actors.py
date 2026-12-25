"""F08a actor images (style v1, Docs/ArtStyle.md). Python 3 with Pillow, NumPy and SciPy.

  python Tools/AssetGen/actors.py draw
      Draws player_gem.png and projectile.png.
  python Tools/AssetGen/actors.py check <image> [<image> ...]
      Measures originals: size, transparency, body, trim, share of colours near the palette.
  python Tools/AssetGen/actors.py sheet <name> <image> [<image> ...]
      Shows images side by side on slate, large and at game size (54 px per unit).
  python Tools/AssetGen/actors.py fit <original> <name.png> [body px] [shift right px]
      Makes the 192 x 192 px copy: scaled and shifted only, never repainted. The body is 128 px unless given.
  python Tools/AssetGen/actors.py fit-outer <original> <name.png> <longest side px>
      The same for shapes measured by their outer size (Charger, Turret): the whole shape is centred.

Everything is written to Tools/AssetGen/output/ (ignored by Git). Originals in ArtSource/ are only read.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent / "output"

PALETTE = {
    "ink": "0D0F16", "slate": "252B3B", "stone": "5A6480", "ivory": "F2E8D5",
    "crimson": "E23B4A", "orange": "FF8A1F", "cyan": "2DE2E6", "amber": "F6C667",
}
TONES = [
    "3B3A3C", "1E2330", "4E515A", "434A60", "787E91", "ADA79C", "A22E3A", "E55E66",
    "B6651C", "FC9D43", "23A3A8", "54E3E3", "B08F4F", "F5CD7D",
]
NEAR = 25            # RGB distance that still counts as a palette colour
SOLID = 240          # image tools often save the solid parts at 253 or 254 instead of 255
CANVAS, BODY = 192, 128
PIXELS_PER_UNIT, GAME_PIXELS_PER_UNIT = 128, 54
SMOOTH = 8           # supersampling for smooth edges


def rgb(hex_code):
    return tuple(int(hex_code[i:i + 2], 16) for i in (0, 2, 4))


def save(image, name):
    OUT.mkdir(parents=True, exist_ok=True)
    path = OUT / name
    image.save(path)
    print(f"wrote {path} ({image.width} x {image.height} px)")
    return path


def shrink(coverage, size):
    return coverage.resize((size, size), Image.BOX)


def layered(size, layers):
    """Stacks (coverage mask, colour) layers. Edge pixels keep the outer colour, so nothing bleeds into the outline."""
    outer = shrink(layers[0][0], size)
    image = Image.new("RGB", (size, size), layers[0][1])
    for mask, colour in layers[1:]:
        image.paste(Image.new("RGB", (size, size), colour), (0, 0), shrink(mask, size))
    image.putalpha(outer)
    return image


def draw():
    # Dash gem: a square-cut white gem (the game tints it cyan or stone) with a 4 px ink outline.
    size, big, corner = 32, 32 * SMOOTH, 9

    def cut_square(inset):
        # The cut corners move in by the same distance as the sides, so the outline is even all round.
        low, high = inset * SMOOTH, big - 1 - inset * SMOOTH
        cut = (corner - inset * (2 - 2 ** 0.5)) * SMOOTH
        mask = Image.new("L", (big, big), 0)
        ImageDraw.Draw(mask).polygon(
            [(low + cut, low), (high - cut, low), (high, low + cut), (high, high - cut),
             (high - cut, high), (low + cut, high), (low, high - cut), (low, low + cut)], fill=255)
        return mask

    save(layered(size, [(cut_square(0), rgb(PALETTE["ink"])), (cut_square(4), (255, 255, 255))]), "player_gem.png")

    # Turret shot: a circle that fills the image (its edge is the collider's edge), 12 px ink outline, lighter centre.
    size, big = 128, 128 * SMOOTH
    centre = big / 2

    def disc(radius):
        mask = Image.new("L", (big, big), 0)
        r = radius * SMOOTH
        ImageDraw.Draw(mask).ellipse([centre - r, centre - r, centre + r - 1, centre + r - 1], fill=255)
        return mask

    save(layered(size, [(disc(64), rgb(PALETTE["ink"])), (disc(52), rgb(PALETTE["orange"])), (disc(28), rgb("FC9D43"))]),
         "projectile.png")


def load(path):
    return Image.open(path).convert("RGBA")


def body_circle(alpha):
    """Centre and radius of the largest circle that fits inside the solid shape: the body without its thin trim."""
    from scipy.ndimage import binary_fill_holes, distance_transform_edt
    solid = np.pad(binary_fill_holes(alpha > 127), 1)
    distance = distance_transform_edt(solid)
    row, column = np.unravel_index(np.argmax(distance), distance.shape)
    return column - 0.5, row - 0.5, float(distance[row, column])


def check(paths):
    colours = np.array([rgb(c) for c in list(PALETTE.values()) + TONES], dtype=float)
    orange = np.array([rgb(c) for c in ("FF8A1F", "B6651C", "FC9D43")], dtype=float)
    for path in paths:
        image = load(path)
        pixels = np.asarray(image).astype(float)
        alpha = pixels[..., 3]
        print(f"\n{Path(path).name}: {image.width} x {image.height} px, file mode {Image.open(path).mode}")
        corners = [alpha[0, 0], alpha[0, -1], alpha[-1, 0], alpha[-1, -1]]
        print(f"  transparent corners: {all(c == 0 for c in corners)}; fully transparent {np.mean(alpha == 0):.0%}, "
              f"partly transparent {np.mean((alpha > 0) & (alpha < SOLID)):.1%}")
        rows, columns = np.where(alpha > 127)
        if rows.size == 0 or np.mean(alpha > 127) > 0.98:
            print("  no usable shape: the background is not transparent")
            continue
        left, right, top, bottom = columns.min(), columns.max() + 1, rows.min(), rows.max() + 1
        print(f"  shape {right - left} x {bottom - top} px; free border: left {left}, right {image.width - right}, "
              f"top {top}, bottom {image.height - bottom} px")
        x, y, radius = body_circle(alpha)
        print(f"  largest circle inside the shape: {2 * radius / image.width:.1%} of the width, centre ({x:.0f}, {y:.0f})")
        game_scale = 1 if image.width == CANVAS else BODY / 2 / radius
        reach = {side: game_scale * length for side, length in
                 (("left", x - left), ("right", right - x), ("up", y - top), ("down", bottom - y))}
        limit = CANVAS / 2 - 4
        print("  reach from the body's centre at game size (limit " + f"{limit:.0f} px): "
              + ", ".join(f"{side} {r:.0f}{' OVER' if r > limit + 0.5 else ''}" for side, r in reach.items()))
        opaque = pixels[alpha >= SOLID][:, :3]
        sample = opaque[:: max(1, len(opaque) // 60000)]
        distance = np.linalg.norm(sample[:, None, :] - colours[None], axis=2)
        nearest_orange = np.linalg.norm(sample[:, None, :] - orange[None], axis=2).min(axis=1)
        is_orange = (nearest_orange < NEAR) & (nearest_orange <= distance.min(axis=1))
        print(f"  colours near the palette or its tones: {np.mean(distance.min(axis=1) < NEAR):.0%}; orange: {np.mean(is_orange):.1%}")


def on_slate(image, size):
    tile = Image.new("RGBA", (size, size), rgb(PALETTE["slate"]) + (255,))
    tile.alpha_composite(image.resize((size, size), Image.LANCZOS))
    return tile


def sheet(name, paths):
    large, game, gap = 420, round(CANVAS / PIXELS_PER_UNIT * GAME_PIXELS_PER_UNIT), 20
    result = Image.new("RGBA", (gap + len(paths) * (large + gap), large + game + 3 * gap), rgb(PALETTE["slate"]) + (255,))
    for i, path in enumerate(paths):
        image, x = load(path), gap + i * (large + gap)
        result.alpha_composite(on_slate(image, large), (x, gap))
        result.alpha_composite(on_slate(image, game), (x + (large - game) // 2, large + 2 * gap))
    save(result.convert("RGB"), name)


def fit(original, name, body=BODY, shift=0.0):
    image = load(original)
    x, y, radius = body_circle(np.asarray(image)[..., 3])
    scale = float(body) / (2 * radius)
    make_copy(image, name, x - float(shift) / scale, y, scale)


def fit_outer(original, name, longest):
    image = load(original)
    rows, columns = np.where(np.asarray(image)[..., 3] > 127)
    left, right, top, bottom = columns.min(), columns.max() + 1, rows.min(), rows.max() + 1
    make_copy(image, name, (left + right) / 2, (top + bottom) / 2, float(longest) / max(right - left, bottom - top))


def make_copy(image, name, x, y, scale):
    """Writes the 192 x 192 px copy with the original's point (x, y) in its centre."""
    # Premultiplied, so the colour of transparent pixels cannot bleed into the edges.
    pixels = np.asarray(image).astype(np.float32) / 255
    pixels[..., :3] *= pixels[..., 3:]
    half = CANVAS / 2 / scale
    box = (x - half, y - half, x + half, y + half)
    channels = []
    for i in range(4):
        channel = Image.fromarray(pixels[..., i], "F")
        pad = int(np.ceil(max(0, -min(box), box[2] - image.width, box[3] - image.height))) + 1
        padded = Image.new("F", (image.width + 2 * pad, image.height + 2 * pad), 0)
        padded.paste(channel, (pad, pad))
        channels.append(np.asarray(padded.resize((CANVAS, CANVAS), Image.LANCZOS, box=tuple(v + pad for v in box))))
    result = np.clip(np.stack(channels, axis=-1), 0, 1)
    alpha = result[..., 3:]
    result[..., :3] = np.where(alpha > 0, result[..., :3] / np.maximum(alpha, 1e-6), 0)
    path = save(Image.fromarray((np.clip(result, 0, 1) * 255 + 0.5).astype(np.uint8), "RGBA"), name)
    print(f"  scaled to {scale:.1%} of the original")
    check([path])


if __name__ == "__main__":
    commands = {"draw": (draw, 0), "check": (check, 1), "sheet": (sheet, 2), "fit": (fit, 2), "fit-outer": (fit_outer, 3)}
    if len(sys.argv) < 2 or sys.argv[1] not in commands or len(sys.argv) - 2 < commands[sys.argv[1]][1]:
        sys.exit(__doc__)
    command, rest = sys.argv[1], sys.argv[2:]
    if command == "draw":
        draw()
    elif command == "check":
        check(rest)
    elif command == "sheet":
        sheet(rest[0], rest[1:])
    elif command == "fit":
        fit(*rest[:4])
    else:
        fit_outer(*rest[:3])

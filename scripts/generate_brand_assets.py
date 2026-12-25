#!/usr/bin/env python3
"""Generate every FindX brand asset from assets/brand/logo-original.png.

The source artwork is a 1024x1024 render on a textured grey background.  This
script lifts the navy/blue mark and the "FindX" wordmark off that background
(using the two brand colours as flat ink), redraws the small tagline with the
Segoe UI font family so it stays crisp on any background, and builds:

  assets/brand/logo-mark.png   transparent mark only (512x512)
  assets/brand/logo-full.png   transparent stacked lockup (1024x1024)
  assets/brand/icon.png        rounded app icon tile (512x512)
  assets/brand/icon.ico        multi-size Windows icon (16..256)
  assets/brand/banner.png      dark 1280x440 GitHub README banner

Requires: Pillow, numpy, and the Windows Segoe UI fonts.
Run from anywhere:  python scripts/generate_brand_assets.py
"""
from __future__ import annotations

from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[1]
BRAND = ROOT / "assets" / "brand"
SOURCE = BRAND / "logo-original.png"

# Brand colours sampled from the artwork.
NAVY = (11, 25, 41)  # #0B1929
BLUE = (0, 100, 251)  # #0064FB

# Palette used for UI-adjacent assets (matches native Palette dark theme).
APP_BG = (21, 26, 34)  # #151A22
SURFACE = (34, 43, 56)  # #222B38
BORDER = (53, 65, 81)  # #354151
ACCENT = (52, 120, 246)  # #3478F6
ACCENT_LIGHT = (91, 155, 255)  # #5B9BFF
TEXT_PRIMARY = (241, 245, 249)  # #F1F5F9
TEXT_SECONDARY = (203, 213, 225)  # #CBD5E1
TEXT_MUTED = (148, 163, 184)  # #94A3B8
TAGLINE_COLOR = (79, 107, 143)  # #4F6B8F

FONT_DIR = Path(r"C:\Windows\Fonts")
SEGOE_BLACK = FONT_DIR / "seguibl.ttf"
SEGOE_BOLD = FONT_DIR / "segoeuib.ttf"
SEGOE_SEMIBOLD = FONT_DIR / "seguisb.ttf"
SEGOE_REGULAR = FONT_DIR / "segoeui.ttf"


# ---------------------------------------------------------------------------
# 1. Extract transparent artwork from the textured source image
# ---------------------------------------------------------------------------

def extract_artwork(src_path: Path) -> Image.Image:
    """Return the mark + wordmark as flat two-colour RGBA on transparency."""
    rgb = np.asarray(Image.open(src_path).convert("RGB"), dtype=np.float32) / 255.0
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    lum = 0.2126 * r + 0.7152 * g + 0.0722 * b
    chroma = b - r
    blue_excess = b - g

    # Confident interior pixels become seeds for spatial label propagation, so
    # JPEG noise along edges can never be mis-classified as the other ink.
    seed_blue = (chroma > 0.45) & (lum > 0.25)
    seed_navy = (lum < 0.20) & (chroma > 0.055) & (chroma < 0.22)
    labels = np.zeros(lum.shape, dtype=np.uint8)
    labels[seed_navy] = 1
    labels[seed_blue] = 2
    for _ in range(24):
        if not (labels == 0).any():
            break
        updated = labels.copy()
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                if dx == 0 and dy == 0:
                    continue
                shifted = np.zeros_like(labels)
                ys = slice(max(dy, 0), labels.shape[0] + min(dy, 0))
                xs = slice(max(dx, 0), labels.shape[1] + min(dx, 0))
                yd = slice(max(-dy, 0), labels.shape[0] + min(-dy, 0))
                xd = slice(max(-dx, 0), labels.shape[1] + min(-dx, 0))
                shifted[ys, xs] = labels[yd, xd]
                fill = (updated == 0) & (shifted > 0)
                updated[fill] = shifted[fill]
        if np.array_equal(updated, labels):
            break
        labels = updated

    # Blue ink: alpha from blue-red chroma and blue-green excess.
    a_blue = 0.5 * np.clip((chroma - 0.03) / 0.93, 0, 1)
    a_blue += 0.5 * np.clip((blue_excess - 0.01) / 0.58, 0, 1)
    a_blue = np.clip((a_blue - 0.06) / 0.90, 0, 1)

    # Navy ink: alpha from darkness + blue-red chroma, gated against neutral
    # grey shadows (which have no chroma).
    a_navy = 0.5 * np.clip((chroma - 0.015) / 0.103, 0, 1)
    a_navy += 0.5 * np.clip((0.53 - lum) / 0.40, 0, 1)
    a_navy *= np.clip((chroma - 0.02) / 0.04, 0, 1)

    alpha = np.where(labels == 2, a_blue, np.where(labels == 1, a_navy, 0.0))
    alpha = np.clip(alpha, 0, 1)
    alpha[840:, :] = 0.0  # wordmark is redrawn from type; tagline is redrawn too

    # Smooth JPEG stair-steps out of the alpha channel, then steepen the curve
    # a little so edges stay crisp while faint ringing disappears.
    alpha_img = Image.fromarray(np.round(alpha * 255).astype(np.uint8), "L")
    smoothed = np.asarray(alpha_img.filter(ImageFilter.GaussianBlur(0.75)), dtype=np.float32) / 255.0
    alpha = np.clip((smoothed - 0.14) / 0.72, 0, 1)

    out = np.zeros((*lum.shape, 4), dtype=np.uint8)
    ink = np.where((labels == 2)[..., None], np.array(BLUE), np.array(NAVY))
    out[..., :3] = ink.astype(np.uint8)
    out[..., 3] = np.round(alpha * 255).astype(np.uint8)
    return Image.fromarray(out, "RGBA")


def trim_alpha(img: Image.Image, box: tuple[int, int, int, int] | None = None,
               threshold: int = 6) -> Image.Image:
    """Crop to the bounding box of non-transparent pixels."""
    if box is not None:
        img = img.crop(box)
    alpha = np.asarray(img)[..., 3]
    ys, xs = np.where(alpha > threshold)
    if len(xs) == 0:
        return img
    return img.crop((int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1))


# ---------------------------------------------------------------------------
# 2. Small drawing helpers
# ---------------------------------------------------------------------------

def load_font(path: Path, size: int) -> ImageFont.FreeTypeFont:
    return ImageFont.truetype(str(path), size)


def text_layer(text: str, font: ImageFont.FreeTypeFont, fill: tuple[int, int, int],
               tracking: float = 0.0) -> Image.Image:
    """Render tracked text on a tight transparent layer."""
    probe = Image.new("RGBA", (8, 8), (0, 0, 0, 0))
    pdraw = ImageDraw.Draw(probe)
    widths = [pdraw.textlength(ch, font=font) for ch in text]
    total = sum(widths) + tracking * max(len(text) - 1, 0)
    ascent, descent = font.getmetrics()
    height = ascent + descent + 8
    layer = Image.new("RGBA", (int(total + 16), height), (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    x = 4.0
    for ch, w in zip(text, widths):
        draw.text((x, 4), ch, font=font, fill=fill + (255,))
        x += w + tracking
    return trim_alpha(layer, threshold=0)


def rounded_mask(width: int, height: int | None = None, radius: int = 0) -> Image.Image:
    if height is None:
        height = width
    mask = Image.new("L", (width, height), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, width - 1, height - 1), radius=radius, fill=255)
    return mask


# ---------------------------------------------------------------------------
# 3. Brand assets
# ---------------------------------------------------------------------------

def make_logo_mark(mark: Image.Image) -> Image.Image:
    """512x512 transparent mark with comfortable padding."""
    canvas_size = 512
    target = 436
    ratio = target / mark.width
    resized = mark.resize((round(mark.width * ratio), round(mark.height * ratio)),
                          Image.Resampling.LANCZOS)
    canvas = Image.new("RGBA", (canvas_size, canvas_size), (0, 0, 0, 0))
    canvas.alpha_composite(resized, ((canvas_size - resized.width) // 2,
                                     (canvas_size - resized.height) // 2))
    return canvas


def make_wordmark(target_width: int = 476, target_height: int = 143) -> Image.Image:
    """Crisp two-tone 'Find' + 'X' wordmark in Segoe UI Black.

    The source render's lettering is slightly compressed; matching that keeps
    the lockup as compact as the original artwork.
    """
    ss = 2
    font = load_font(SEGOE_BLACK, 190 * ss)
    probe = ImageDraw.Draw(Image.new("RGBA", (8, 8)))
    find_w = probe.textlength("Find", font=font)
    x_w = probe.textlength("X", font=font)
    ascent, descent = font.getmetrics()
    pad = 24 * ss
    layer = Image.new("RGBA", (int(find_w + x_w) + 2 * pad, ascent + descent + 2 * pad),
                      (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.text((pad, pad), "Find", font=font, fill=NAVY + (255,))
    draw.text((pad + find_w, pad), "X", font=font, fill=BLUE + (255,))
    layer = trim_alpha(layer, threshold=0)
    layer = layer.resize((round(layer.width / ss), round(layer.height / ss)),
                         Image.Resampling.LANCZOS)
    return layer.resize((target_width, target_height), Image.Resampling.LANCZOS)


def make_logo_full(mark: Image.Image, wordmark: Image.Image) -> Image.Image:
    """1024x1024 transparent stacked lockup: mark, wordmark, redrawn tagline."""
    size = 1024
    gap_mark_word = 58
    gap_word_tag = 26
    tag = text_layer("FAST FILE SEARCH", load_font(SEGOE_SEMIBOLD, 35),
                     TAGLINE_COLOR, tracking=9.0)
    total_h = mark.height + gap_mark_word + wordmark.height + gap_word_tag + tag.height
    top = (size - total_h) // 2

    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    y = top
    canvas.alpha_composite(mark, ((size - mark.width) // 2, y))
    y += mark.height + gap_mark_word
    canvas.alpha_composite(wordmark, ((size - wordmark.width) // 2, y))
    y += wordmark.height + gap_word_tag
    canvas.alpha_composite(tag, ((size - tag.width) // 2, y))
    return canvas


def make_icon_tile(mark: Image.Image, size: int, fill_ratio: float = 0.74,
                   radius_ratio: float = 0.225, supersample: int = 4) -> Image.Image:
    """Rounded light tile with the mark centred inside (transparent corners)."""
    s = size * supersample
    radius = round(s * radius_ratio)

    # Vertical white -> pale slate gradient.
    t = np.linspace(0.0, 1.0, s, dtype=np.float32)[:, None]
    top = np.array([255, 255, 255], dtype=np.float32)
    bottom = np.array([228, 236, 247], dtype=np.float32)
    grad = np.empty((s, s, 4), dtype=np.uint8)
    grad[..., :3] = np.round(top + (bottom - top) * t)[:, None, :].astype(np.uint8)
    grad[..., 3] = 255
    tile = Image.fromarray(grad, "RGBA")

    # Soft light-blue bloom behind the mark bottom (very subtle depth).
    bloom = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    bdraw = ImageDraw.Draw(bloom)
    bloom_r = int(s * 0.42)
    bdraw.ellipse((s // 2 - bloom_r, int(s * 0.55), s // 2 + bloom_r, int(s * 0.55) + bloom_r * 2),
                  fill=(52, 120, 246, 30))
    bloom = bloom.filter(ImageFilter.GaussianBlur(s * 0.10))
    tile = Image.alpha_composite(tile, bloom)

    # Fine inner border so the tile stays visible on white backgrounds.
    border = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    bw = max(2, round(s * 0.010))
    ImageDraw.Draw(border).rounded_rectangle(
        (bw // 2, bw // 2, s - 1 - bw // 2, s - 1 - bw // 2),
        radius=radius - bw // 2, outline=(203, 213, 225, 255), width=bw)
    tile = Image.alpha_composite(tile, border)

    target_w = round(s * fill_ratio)
    ratio = target_w / mark.width
    mw, mh = round(mark.width * ratio), round(mark.height * ratio)
    resized = mark.resize((mw, mh), Image.Resampling.LANCZOS)
    tile.alpha_composite(resized, ((s - mw) // 2, (s - mh) // 2))

    # Apply the rounded-rectangle mask to the composite.
    tile.putalpha(rounded_mask(s, radius=radius))
    return tile.resize((size, size), Image.Resampling.LANCZOS)


def save_ico(frames: dict[int, Image.Image], path: Path, sizes: list[int]) -> None:
    base = frames[max(sizes)]
    base.save(path, format="ICO", sizes=[(sz, sz) for sz in sizes],
              append_images=[frames[sz] for sz in sorted(sizes) if sz != max(sizes)])


def make_banner(icon_512: Image.Image, mark: Image.Image) -> Image.Image:
    """1280x440 rounded dark banner for GitHub READMEs."""
    w, h = 1280, 440
    ss = 2
    W, H = w * ss, h * ss
    radius = 32 * ss

    # Base diagonal gradient.
    yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
    tx = xx / (W - 1)
    ty = yy / (H - 1)
    t = np.clip(0.65 * tx + 0.35 * ty, 0, 1)
    c0 = np.array([14, 19, 27], dtype=np.float32)  # #0E131B
    c1 = np.array([27, 37, 52], dtype=np.float32)  # #1B2534
    bg = c0 + (c1 - c0) * t[..., None]

    # Blue glow on the right + faint lower-left glow.
    def add_glow(cx: float, cy: float, radius_px: float, color: tuple[int, int, int],
                 strength: float) -> None:
        nonlocal bg
        d = np.sqrt((xx - cx * W) ** 2 + (yy - cy * H) ** 2) / (radius_px * W)
        falloff = np.clip(1 - d, 0, 1) ** 2.2 * strength
        bg += falloff[..., None] * np.array(color, dtype=np.float32)

    add_glow(0.86, 0.05, 0.62, ACCENT, 0.34)
    add_glow(0.55, 1.05, 0.50, (91, 155, 255), 0.10)
    add_glow(0.02, 0.15, 0.35, (52, 120, 246), 0.07)
    bg = np.clip(bg, 0, 255).astype(np.uint8)

    banner = Image.fromarray(bg, "RGB").convert("RGBA")

    # Apply rounded corners at the very end, so compose on a full-size canvas.
    layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))

    # Watermark: oversized mark silhouette on the right, tinted light blue and
    # kept very faint so it only adds depth behind the copy.
    wm = mark.copy()
    wm_arr = np.asarray(wm).astype(np.float32)
    wm_arr[..., 0], wm_arr[..., 1], wm_arr[..., 2] = 130, 172, 255
    wm_arr[..., 3] *= 0.075
    wm = Image.fromarray(np.round(wm_arr).astype(np.uint8), "RGBA")
    wm_h = 430 * ss
    wm_w = round(wm.width * wm_h / wm.height)
    wm = wm.resize((wm_w, wm_h), Image.Resampling.LANCZOS)
    layer.alpha_composite(wm, (W - wm_w + 36 * ss, (H - wm_h) // 2))

    # App icon tile with soft shadow.
    icon_size = 176 * ss
    icon = icon_512.resize((icon_size, icon_size), Image.Resampling.LANCZOS)
    icon_x, icon_y = 84 * ss, (H - icon_size) // 2
    shadow = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sdraw = ImageDraw.Draw(shadow)
    sdraw.rounded_rectangle((icon_x + 6 * ss, icon_y + 14 * ss,
                             icon_x + icon_size - 6 * ss, icon_y + icon_size + 22 * ss),
                            radius=int(icon_size * 0.225), fill=(0, 0, 0, 150))
    shadow = shadow.filter(ImageFilter.GaussianBlur(18 * ss))
    layer = Image.alpha_composite(layer, shadow)
    layer.alpha_composite(icon, (icon_x, icon_y))

    # Overline + wordmark.
    text_x = 308 * ss

    overline = text_layer("WINDOWS FILE SEARCH", load_font(SEGOE_SEMIBOLD, 17 * ss),
                          ACCENT_LIGHT, tracking=4.6 * ss)
    layer.alpha_composite(overline, (text_x, 74 * ss))

    title_font = load_font(SEGOE_BOLD, 112 * ss)
    find_layer = text_layer("Find", title_font, TEXT_PRIMARY)
    x_layer = text_layer("X", title_font, ACCENT_LIGHT)
    title_y = 108 * ss
    layer.alpha_composite(find_layer, (text_x - 4 * ss, title_y))
    layer.alpha_composite(x_layer, (text_x - 4 * ss + find_layer.width - 2 * ss, title_y))

    tagline = text_layer("Fast. Simple. Find Everything.", load_font(SEGOE_SEMIBOLD, 30 * ss),
                         TEXT_SECONDARY)
    layer.alpha_composite(tagline, (text_x, title_y + find_layer.height + 18 * ss))

    # Feature pills.
    chip_font = load_font(SEGOE_SEMIBOLD, 17 * ss)
    chips = ["Instant search", "SQLite FTS5 index", "NTFS change tracking", "Dark by default"]
    chip_y = 320 * ss
    chip_h = 42 * ss
    chip_x = text_x
    for label in chips:
        probe = ImageDraw.Draw(Image.new("RGBA", (4, 4)))
        text_w = probe.textlength(label, font=chip_font)
        dot = 8 * ss
        chip_w = int(34 * ss + dot + 10 * ss + text_w)
        pill = Image.new("RGBA", (chip_w, chip_h), (0, 0, 0, 0))
        pdraw = ImageDraw.Draw(pill)
        pdraw.rounded_rectangle((0, 0, chip_w - 1, chip_h - 1), radius=chip_h // 2,
                                fill=SURFACE + (235,), outline=BORDER + (255,), width=1 * ss)
        dot_y = (chip_h - dot) // 2
        pdraw.ellipse((17 * ss, dot_y, 17 * ss + dot, dot_y + dot), fill=ACCENT)
        ascent, descent = chip_font.getmetrics()
        text_y = (chip_h - (ascent + descent)) // 2
        pdraw.text((17 * ss + dot + 10 * ss, text_y), label, font=chip_font,
                   fill=TEXT_SECONDARY + (255,))
        layer.alpha_composite(pill, (chip_x, chip_y))
        chip_x += chip_w + 12 * ss

    # Composite onto gradient, then round the outer corners + subtle border.
    banner = Image.alpha_composite(banner, layer)
    banner.putalpha(rounded_mask(W, H, radius))
    border = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    ImageDraw.Draw(border).rounded_rectangle((1 * ss, 1 * ss, W - 1 - 1 * ss, H - 1 - 1 * ss),
                                             radius=radius - 1 * ss,
                                             outline=(53, 65, 81, 230), width=1 * ss)
    banner = Image.alpha_composite(banner, border)
    banner.putalpha(rounded_mask(W, H, radius))
    return banner.resize((w, h), Image.Resampling.LANCZOS)


# ---------------------------------------------------------------------------
# 4. Build + export
# ---------------------------------------------------------------------------

def main() -> None:
    if not SOURCE.exists():
        raise SystemExit(f"Source artwork not found: {SOURCE}")

    artwork = extract_artwork(SOURCE)
    mark = trim_alpha(artwork, box=(240, 130, 790, 660))
    wordmark = make_wordmark()
    print(f"mark: {mark.width}x{mark.height}  wordmark: {wordmark.width}x{wordmark.height}")

    logo_mark = make_logo_mark(mark)
    logo_full = make_logo_full(mark, wordmark)
    icon_512 = make_icon_tile(mark, 512)
    ico_frames = {sz: make_icon_tile(mark, sz, supersample=4 if sz <= 64 else 2)
                  for sz in (16, 24, 32, 48, 64, 128, 256)}
    banner = make_banner(icon_512, mark)

    BRAND.mkdir(parents=True, exist_ok=True)

    # Canonical brand assets consumed by the native build and the README.
    logo_mark.save(BRAND / "logo-mark.png", optimize=True)
    logo_full.save(BRAND / "logo-full.png", optimize=True)
    icon_512.save(BRAND / "icon.png", optimize=True)
    save_ico(ico_frames, BRAND / "icon.ico", [16, 24, 32, 48, 64, 128, 256])
    banner.save(BRAND / "banner.png", optimize=True)

    print("Generated:")
    for p in ("logo-mark.png", "logo-full.png", "icon.png", "icon.ico", "banner.png"):
        fp = BRAND / p
        print(f"  assets/brand/{p:<16} {fp.stat().st_size:>8} bytes")


if __name__ == "__main__":
    main()

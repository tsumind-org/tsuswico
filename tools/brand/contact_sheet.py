#!/usr/bin/env python3
"""Bảng soát mắt bộ icon đã sinh (BRAND_ASSETS 15.2 điểm 5) -> docs/brand/anh-chup/bo-icon.png.

    ~/.cache/tsumind-brand/venv/bin/python -I tools/brand/contact_sheet.py

Hàng 1: favicon 16/32/96 + icon app 16-256 ở cỡ THẬT trên nền Sáng và Tối (xem đủ hình ở cỡ nhỏ nhất).
Hàng 2: maskable 512 qua mặt nạ tròn (bán kính 50%) và giọt nước, apple-touch 180 qua góc bo iOS (~22%), og-image.
"""
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent.parent
PUB = ROOT / 'website/public'
APP = ROOT / 'assets/brand/app'
OUT = ROOT / 'docs/brand/anh-chup/bo-icon.png'


def row_sizes(bg):
    files = [PUB / f'favicon-{s}x{s}.png' for s in (16, 32, 96)] + [APP / f'icon-{s}.png' for s in (16, 24, 32, 48, 64, 128, 256)]
    ims = [Image.open(f).convert('RGBA') for f in files]
    w = sum(i.width for i in ims) + 16 * (len(ims) + 1)
    h = max(i.height for i in ims) + 32
    c = Image.new('RGBA', (w, h), bg)
    x = 16
    for i in ims:
        c.alpha_composite(i, (x, (h - i.height) // 2))
        x += i.width + 16
    return c


def masked(path, shape, size=256):
    im = Image.open(path).convert('RGBA').resize((size, size), Image.LANCZOS)
    m = Image.new('L', (size, size), 0)
    d = ImageDraw.Draw(m)
    if shape == 'tron':
        d.ellipse((0, 0, size - 1, size - 1), fill=255)
    elif shape == 'giot':
        d.rounded_rectangle((0, 0, size - 1, size - 1), radius=size // 2, fill=255)
        d.rectangle((size // 2, size // 2, size - 1, size - 1), fill=255)
    else:
        d.rounded_rectangle((0, 0, size - 1, size - 1), radius=int(size * 0.2237), fill=255)
    out = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    out.paste(im, (0, 0), m)
    return out


def main():
    r1 = row_sizes((255, 255, 255, 255))
    r2 = row_sizes((10, 10, 10, 255))
    mk = PUB / 'android-chrome-maskable-512x512.png'
    tiles = [masked(mk, 'tron'), masked(mk, 'giot'), masked(PUB / 'apple-touch-icon.png', 'ios')]
    og = Image.open(PUB / 'og-image.png').convert('RGBA')
    og = og.resize((488, 256), Image.LANCZOS)
    w3 = sum(t.width for t in tiles) + og.width + 16 * 5
    r3 = Image.new('RGBA', (w3, 288), (128, 128, 128, 255))
    x = 16
    for t in tiles + [og]:
        r3.alpha_composite(t, (x, 16))
        x += t.width + 16
    W = max(r1.width, r3.width)
    sheet = Image.new('RGBA', (W, r1.height + r2.height + r3.height), (128, 128, 128, 255))
    sheet.alpha_composite(r1, (0, 0))
    sheet.alpha_composite(r2, (0, r1.height))
    sheet.alpha_composite(r3, (0, r1.height + r2.height))
    OUT.parent.mkdir(parents=True, exist_ok=True)
    sheet.convert('RGB').save(OUT, optimize=True)
    print(OUT.relative_to(ROOT))


if __name__ == '__main__':
    main()

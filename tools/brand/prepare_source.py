#!/usr/bin/env python3
"""Dựng ẢNH GỐC CHUẨN (master) của logo TsuSwico từ ảnh logo thô chủ dự án giao.

Ảnh thô (`assets/brand/source/raw/logo-tsuswico-raw.png`, 1408x768): ô icon bo góc trên nền xám sáng, viền xanh,
lòng trắng chuyển xanh, chú cú xanh ở giữa, sóng trắng ở đáy ô, dấu ✦ của công cụ tạo ảnh ở góc phải dưới.

Kết quả (`assets/brand/source/logo-tsuswico.png`): CHỈ chú cú (giữ mắt trắng, đồng tử), nền trong suốt, vuông 1024 px,
lề trong suốt `PAD` mỗi bên - đúng `BRAND_ASSETS.md` mục 15.1 (không ô nền, không khung, không chữ) và 15.2 điểm 1
(không chạm mép). Ô nền/khung/sóng/✦ bị bỏ. Đây là nguồn DUY NHẤT của `website/scripts/brand-assets.mjs`.

Cách làm:
  1. Tìm chú cú ở độ phân giải gốc: điểm ảnh xanh (B - R lớn) -> thành phần liên thông; khung ô = thành phần có hộp bao
     lớn nhất, chú cú = thành phần lớn nhất còn lại (cú tách khỏi khung bằng lòng trắng + vạch sóng trắng).
  2. Cắt vùng quanh cú (còn nền) rồi siêu phân giải x4 bằng Real-ESRGAN (`anime6b` - như bộ nhận diện TsuMIND ở bộ quy
     ước, mục 16.1): cú ~344 px ở ảnh thô, nguồn cần >= 512 px mà KHÔNG được phóng to nội suy (mục 15.1 điểm 3).
  3. Ở độ phân giải mới: tách lại thành phần cú, lấp lỗ (mắt trắng + đồng tử thuộc hình), alpha = 1 trong thân; dải biên
     ngoài nhận alpha theo độ lệch màu so với nền trắng cục bộ rồi khử pha trộn F = (C - (1-a)·nền)/a - biên không còn
     quầng trắng trên nền Tối.
  4. Đặt giữa khung vuông, lề `PAD`, thu về 1024 px bằng LANCZOS trên ảnh đã nhân alpha (không viền tối khi thu).

Môi trường (ngoài repo, 0 đồng; phụ thuộc ghim ở `tools/brand/requirements.txt`, giống bộ quy ước):
    python3 -m venv ~/.cache/tsumind-brand/venv
    ~/.cache/tsumind-brand/venv/bin/pip install -r tools/brand/requirements.txt \
        --extra-index-url https://download.pytorch.org/whl/cpu
    ~/.cache/tsumind-brand/venv/bin/python -I tools/brand/prepare_source.py

Trọng số Real-ESRGAN (BSD-3) tải từ bản phát hành chính thức `github.com/xinntao/Real-ESRGAN`, kiểm SHA-256 TRƯỚC khi nạp,
nạp bằng `torch.load(weights_only=True)` (không thực thi mã trong tệp trọng số). Kết quả tất định trên cùng bản thư viện +
CPU; khác máy có thể lệch vài mức xám nên master được COMMIT, CI không chạy lại AI.
"""
from __future__ import annotations

import argparse
import hashlib
import os
import sys
import urllib.request
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parent.parent.parent
RAW = ROOT / 'assets/brand/source/raw/logo-tsuswico-raw.png'
RAW_SHA256 = '4f853755743c8230ffd44be484e2df3877334799964bb03f2d85f24bedf98c58'
OUT = ROOT / 'assets/brand/source/logo-tsuswico.png'
CACHE = Path(os.environ.get('TSUMIND_BRAND_CACHE', Path.home() / '.cache' / 'tsumind-brand' / 'models'))
MODEL = (
    'https://github.com/xinntao/Real-ESRGAN/releases/download/v0.2.2.4/RealESRGAN_x4plus_anime_6B.pth',
    'f872d837d3c90ed2e05227bed711af5671a6fd1c9f7d7e91c911a61f155e99da',
    6,
)
SIZE = 1024
PAD = 0.06          # lề trong suốt mỗi bên (tỉ lệ cạnh): cổng đòi >= 2 px ở cỡ nhỏ nhất (36 px ⇒ 2,2 px)
MARGIN = 24         # px ảnh thô quanh hộp bao cú khi cắt để siêu phân giải
BLUE = 70 / 255     # ngưỡng B - R của điểm ảnh "xanh"


def sha256(p: Path) -> str:
    h = hashlib.sha256()
    with open(p, 'rb') as f:
        for chunk in iter(lambda: f.read(1 << 20), b''):
            h.update(chunk)
    return h.hexdigest()


# ---------------------------------------------------------------- Real-ESRGAN (RRDBNet, kiến trúc gốc)
def build_net(num_block: int):
    import torch
    from torch import nn
    import torch.nn.functional as F

    class RDB(nn.Module):
        def __init__(self, nf=64, gc=32):
            super().__init__()
            self.conv1 = nn.Conv2d(nf, gc, 3, 1, 1)
            self.conv2 = nn.Conv2d(nf + gc, gc, 3, 1, 1)
            self.conv3 = nn.Conv2d(nf + 2 * gc, gc, 3, 1, 1)
            self.conv4 = nn.Conv2d(nf + 3 * gc, gc, 3, 1, 1)
            self.conv5 = nn.Conv2d(nf + 4 * gc, nf, 3, 1, 1)
            self.lrelu = nn.LeakyReLU(0.2, inplace=True)

        def forward(self, x):
            x1 = self.lrelu(self.conv1(x))
            x2 = self.lrelu(self.conv2(torch.cat((x, x1), 1)))
            x3 = self.lrelu(self.conv3(torch.cat((x, x1, x2), 1)))
            x4 = self.lrelu(self.conv4(torch.cat((x, x1, x2, x3), 1)))
            x5 = self.conv5(torch.cat((x, x1, x2, x3, x4), 1))
            return x5 * 0.2 + x

    class RRDB(nn.Module):
        def __init__(self, nf=64, gc=32):
            super().__init__()
            self.rdb1, self.rdb2, self.rdb3 = RDB(nf, gc), RDB(nf, gc), RDB(nf, gc)

        def forward(self, x):
            return self.rdb3(self.rdb2(self.rdb1(x))) * 0.2 + x

    class RRDBNet(nn.Module):
        def __init__(self, nb, nf=64, gc=32):
            super().__init__()
            self.conv_first = nn.Conv2d(3, nf, 3, 1, 1)
            self.body = nn.Sequential(*[RRDB(nf, gc) for _ in range(nb)])
            self.conv_body = nn.Conv2d(nf, nf, 3, 1, 1)
            self.conv_up1 = nn.Conv2d(nf, nf, 3, 1, 1)
            self.conv_up2 = nn.Conv2d(nf, nf, 3, 1, 1)
            self.conv_hr = nn.Conv2d(nf, nf, 3, 1, 1)
            self.conv_last = nn.Conv2d(nf, 3, 3, 1, 1)
            self.lrelu = nn.LeakyReLU(0.2, inplace=True)

        def forward(self, x):
            feat = self.conv_first(x)
            feat = feat + self.conv_body(self.body(feat))
            feat = self.lrelu(self.conv_up1(F.interpolate(feat, scale_factor=2, mode='nearest')))
            feat = self.lrelu(self.conv_up2(F.interpolate(feat, scale_factor=2, mode='nearest')))
            return self.conv_last(self.lrelu(self.conv_hr(feat)))

    return RRDBNet(num_block)


def upscale4(rgb: np.ndarray) -> np.ndarray:
    """rgb float32 HxWx3 0..1 -> 4H x 4W x 3. Đệm phản chiếu 8 px để mép không méo."""
    import torch

    url, want, nb = MODEL
    CACHE.mkdir(parents=True, exist_ok=True)
    path = CACHE / url.rsplit('/', 1)[1]
    if not path.exists():
        print(f'tải trọng số {path.name} ...')
        urllib.request.urlretrieve(url, path)
    got = sha256(path)
    if got != want:
        sys.exit(f'LỖI: SHA-256 {path.name} = {got}, cần {want} - từ chối nạp')
    state = torch.load(path, map_location='cpu', weights_only=True)
    state = state.get('params_ema', state.get('params', state))
    net = build_net(nb)
    net.load_state_dict(state, strict=True)
    net.eval()
    torch.set_num_threads(max(1, os.cpu_count() or 1))
    pad = 8
    x = np.pad(rgb, ((pad, pad), (pad, pad), (0, 0)), mode='reflect')
    t = torch.from_numpy(x.transpose(2, 0, 1).copy()).unsqueeze(0)
    with torch.inference_mode():
        y = net(t).squeeze(0).clamp_(0, 1).numpy().transpose(1, 2, 0)
    return y[pad * 4 : -pad * 4, pad * 4 : -pad * 4]


# ---------------------------------------------------------------- tách chú cú
def blue_mask(rgb: np.ndarray) -> np.ndarray:
    return (rgb[..., 2] - rgb[..., 0]) > BLUE


def find_owl(rgb: np.ndarray) -> tuple[np.ndarray, np.ndarray]:
    """Trả (mặt nạ cú, mặt nạ các vùng xanh KHÁC cú) ở ảnh thô."""
    blue = blue_mask(rgb)
    lab, n = ndimage.label(blue)
    if n < 2:
        sys.exit('LỖI: không tách được khung ô và chú cú trong ảnh thô.')
    objs = ndimage.find_objects(lab)
    areas = ndimage.sum(blue, lab, range(1, n + 1))
    bbox = [(s[0].stop - s[0].start) * (s[1].stop - s[1].start) for s in objs]
    frame = int(np.argmax(bbox))
    rest = [i for i in range(n) if i != frame]
    owl = max(rest, key=lambda i: areas[i])
    fs = objs[frame]
    os_ = objs[owl]
    inside = fs[0].start < os_[0].start and os_[0].stop < fs[0].stop and fs[1].start < os_[1].start and os_[1].stop < fs[1].stop
    if not inside or areas[owl] < 0.2 * areas[frame]:
        sys.exit('LỖI: thành phần "cú" không nằm trong khung ô hoặc quá nhỏ - kiểm lại ảnh thô.')
    return lab == owl + 1, blue & (lab != owl + 1)


def cut_out(rgb: np.ndarray) -> np.ndarray:
    """rgb (đã siêu phân giải, còn nền) -> RGBA float, chỉ chú cú."""
    blue = blue_mask(rgb)
    lab, n = ndimage.label(blue)
    areas = ndimage.sum(blue, lab, range(1, n + 1))
    # Cú = thành phần lớn nhất chạm vùng trung tâm khung cắt (khung/sóng chỉ lọt ở mép).
    h, w = blue.shape
    centre = np.zeros_like(blue)
    centre[h // 4 : 3 * h // 4, w // 4 : 3 * w // 4] = True
    cand = [i for i in range(n) if (lab[centre] == i + 1).any()]
    owl = max(cand, key=lambda i: areas[i])
    core = lab == owl + 1
    body = ndimage.binary_fill_holes(core)
    others = ndimage.binary_dilation(blue & ~core, iterations=3)
    band = ndimage.binary_dilation(body, iterations=10) & ~body & ~others
    ring = ndimage.binary_dilation(body, iterations=24) & ~ndimage.binary_dilation(body, iterations=14) & ~others
    bg = np.median(rgb[ring], axis=0)
    d = np.abs(rgb - bg).max(axis=2)
    ref = np.percentile(d[ndimage.binary_erosion(core, iterations=4) & ~ndimage.binary_erosion(core, iterations=10)], 50)
    a = np.zeros(d.shape, np.float32)
    a[body] = 1
    a[band] = np.clip((d[band] - 0.02) / max(ref - 0.02, 1e-3), 0, 1)
    # Bỏ mảnh rời trong dải biên (nhiễu không nối với thân).
    lab2, n2 = ndimage.label(a > 0)
    keep = lab2 == lab2[body][0]
    a[~keep] = 0
    safe = np.maximum(a, 1e-4)[..., None]
    fg = np.clip((rgb - (1 - a[..., None]) * bg) / safe, 0, 1)
    fg[a == 0] = 0
    print(f'  nền cục bộ ~ {np.round(bg * 255).astype(int).tolist()}, độ lệch tham chiếu {ref:.3f}')
    return np.dstack([fg, a]).astype(np.float32)


def to_square(rgba: np.ndarray) -> Image.Image:
    ys, xs = np.where(rgba[..., 3] > 0)
    rgba = rgba[ys.min() : ys.max() + 1, xs.min() : xs.max() + 1]
    h, w = rgba.shape[:2]
    side = int(round(max(h, w) / (1 - 2 * PAD)))
    canvas = np.zeros((side, side, 4), np.float32)
    top, left = (side - h) // 2, (side - w) // 2
    canvas[top : top + h, left : left + w] = rgba
    # Thu nhỏ trên ảnh đã nhân alpha rồi chia lại (không viền tối).
    pm = canvas.copy()
    pm[..., :3] *= pm[..., 3:4]
    chans = [
        np.asarray(Image.fromarray(pm[..., c]).resize((SIZE, SIZE), Image.LANCZOS), np.float32) for c in range(4)
    ]
    out = np.clip(np.dstack(chans), 0, 1)
    a = out[..., 3:4]
    out[..., :3] = np.where(a > 1e-4, np.clip(out[..., :3] / np.maximum(a, 1e-4), 0, 1), 0)
    return Image.fromarray(np.round(out * 255).astype(np.uint8), 'RGBA')


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__.split('\n', 1)[0])
    ap.add_argument('--raw', type=Path, default=RAW)
    ap.add_argument('--out', type=Path, default=OUT)
    args = ap.parse_args()
    got = sha256(args.raw)
    if args.raw == RAW and got != RAW_SHA256:
        sys.exit(f'LỖI: SHA-256 ảnh thô = {got}, cần {RAW_SHA256} (đổi ảnh thô ⇒ cập nhật RAW_SHA256 có chủ đích).')
    rgb = np.asarray(Image.open(args.raw).convert('RGB'), np.float32) / 255
    owl, _ = find_owl(rgb)
    ys, xs = np.where(owl)
    y0, y1 = max(0, ys.min() - MARGIN), min(rgb.shape[0], ys.max() + 1 + MARGIN)
    x0, x1 = max(0, xs.min() - MARGIN), min(rgb.shape[1], xs.max() + 1 + MARGIN)
    print(f'  cú ở ảnh thô: {xs.max() - xs.min() + 1}x{ys.max() - ys.min() + 1} px, cắt [{x0}:{x1}, {y0}:{y1}]')
    big = upscale4(rgb[y0:y1, x0:x1])
    print(f'  siêu phân giải x4: {big.shape[1]}x{big.shape[0]} px')
    img = to_square(cut_out(big))
    args.out.parent.mkdir(parents=True, exist_ok=True)
    img.save(args.out, optimize=True)
    print(f'  -> {args.out.relative_to(ROOT) if args.out.is_relative_to(ROOT) else args.out} ({SIZE}x{SIZE}, '
          f'SHA-256 {sha256(args.out)})')


if __name__ == '__main__':
    main()

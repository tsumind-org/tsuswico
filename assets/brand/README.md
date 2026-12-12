# Tài sản thương hiệu - TsuSwico

Chuẩn: `.standards/docs/BRAND_ASSETS.md` mục 12, 14, 15, **15.1** (logo không nền, không chữ), **15.2** (trọn hình, sắc nét
mọi cỡ). **Không sửa tay, không cắt tay** tệp nào dưới đây - mọi tệp sinh bằng lệnh.

## Ba tầng nguồn

| Tầng | Tệp | Ghi chú |
| --- | --- | --- |
| Ảnh thô (bất biến) | `source/raw/logo-tsuswico-raw.png` | 1408x768, chủ dự án giao 12/12/2026: ô icon bo góc + nền xám + dấu ✦ của công cụ tạo ảnh. SHA-256 `4f853755743c8230ffd44be484e2df3877334799964bb03f2d85f24bedf98c58`. Giữ để truy nguồn và làm lại - KHÔNG dùng trực tiếp |
| Ảnh gốc chuẩn (master) | `source/logo-tsuswico.png` | 1024x1024 RGBA, **chỉ chú cú, nền trong suốt**, lề trong suốt 6% mỗi bên. Sinh bằng `tools/brand/prepare_source.py` (Real-ESRGAN x4 + tách nền + khử pha trộn), COMMIT - CI không chạy lại AI |
| Đầu ra | `app/`, `report/`, `website/public/` | Sinh bằng `website/scripts/brand-assets.mjs`, chỉ THU NHỎ từ master |

Vì sao không SVG: chưa có tệp vector gốc; vector hoá tự động (vtracer) làm mất chuyển sắc, viền và mắt (đã thử 12/12/2026 -
cùng kết luận với bộ nhận diện TsuMIND, `BRAND_ASSETS.md` mục 16.1). Master raster 1024 px đủ cho cỡ lớn nhất đang dùng (512).
Có tệp vector gốc từ nhà thiết kế ⇒ đặt vào `source/` và chuyển dây chuyền sang SVG.

Vì sao chỉ chú cú: ô nền bo góc, khung xanh, sóng trắng ở đáy ô là phần của **icon ứng dụng** chứ không phải dấu hiệu
(mục 15.1 điểm 1 cấm ô nền/khung trong logo giao diện). Một bản dùng cho cả nền Sáng lẫn Tối, không cần bản `-light`: đo
12/12/2026, ~73% diện tích hình đạt >= 3:1 trên `#0A0A0A` (thân, cánh, mắt trắng) và ~72% trên `#FFFFFF` (viền xanh đậm, thân) -
trên nền Tối viền ngoài xanh đậm chỉ ~2:1 nhưng đường bao vẫn rõ nhờ thân sáng hơn (xem ảnh chụp `docs/brand/anh-chup/`).

## Đổi logo sau này

```bash
# 1. Môi trường một lần (ngoài repo, 0 đồng; bản ghim ở tools/brand/requirements.txt)
python3 -m venv ~/.cache/tsumind-brand/venv
~/.cache/tsumind-brand/venv/bin/pip install -r tools/brand/requirements.txt --extra-index-url https://download.pytorch.org/whl/cpu
# 2. Đặt ảnh thô mới vào assets/brand/source/raw/, sửa RAW/RAW_SHA256 trong tools/brand/prepare_source.py
~/.cache/tsumind-brand/venv/bin/python -I tools/brand/prepare_source.py      # -> source/logo-tsuswico.png (~1,5 phút CPU)
# 3. Sinh mọi đầu ra + kiểm
node website/scripts/brand-assets.mjs
node website/scripts/brand-assets.mjs --check                                # CI (job website)
# 4. Soát mắt + ảnh chụp nghiệm thu (mục 15.2 điểm 5)
~/.cache/tsumind-brand/venv/bin/python -I tools/brand/contact_sheet.py       # -> docs/brand/anh-chup/bo-icon.png
python3 -I .standards/scripts/check-logo-nen.py --min-px 36 website/public/brand website/public/android-chrome-maskable-*.png --css website/src
python3 -I .standards/scripts/check-logo-nen.py assets/brand/source --bo-qua 'assets/brand/source/raw/*'
```

`prepare_source.py` nhận dạng chú cú theo màu xanh (B - R lớn) và thành phần liên thông nằm trong khung ô; logo mới khác hẳn bố
cục (không phải hình xanh trong ô) thì cần sửa bước tìm hình trong script.

**Ngoại lệ cổng kiểm** (`--bo-qua`): `source/raw/*` - ảnh thô bất biến chủ dự án giao, cố ý còn nền; không phải logo giao diện.
Cổng `check-logo-nen.py` chạy trong CI (workflow `standards.yml`, bước "Cổng logo") từ Phase SQ1 (bộ quy ước 13.87.0); cần
Pillow để đọc AVIF/WebP - CI cài bản ghim hash `tools/brand/requirements-ci.txt`. Chạy tay: tạo venv, cài tệp đó, rồi hai lệnh trên.

## Đầu ra và nơi dùng

| Tệp | Dùng ở |
| --- | --- |
| `app/app.ico` (7 lớp 16-256, trong suốt) | Icon `swico.exe` (`ApplicationIcon` trong `TsuMind.Audit.Cli.csproj`) **và** icon bộ cài (`SetupIconFile`) - cùng một tệp nên không thể lệch |
| `app/icon-{16..512}.png` (trong suốt) | Nguồn cho tài liệu, danh bạ tsumind.com/apps |
| `app/wizard-large-WxH.bmp` (5 cỡ) | `WizardImageFile` - trang chào/kết thúc của bộ cài |
| `app/wizard-small-NxN.bmp` (4 cỡ) | `WizardSmallImageFile` - góc trên các trang bộ cài |
| `website/public/brand/logo-swico-{36,72,108,256,512}.{avif,webp,png}` | Logo trong suốt: `<picture>` đầu trang (36 px, 1x/2x/3x), thẻ app ở tsumind.com (256/512) |
| `website/public/favicon.ico`, `favicon-{16,32,96}x*.png`, `android-chrome-{192,512}` | Favicon + PWA (trong suốt) |
| `website/public/android-chrome-maskable-*`, `apple-touch-icon.png` | Nền đặc trắng (`solidBg`), hình thu vừa vùng an toàn đo bằng máy (maskable: bán kính 38% < 40%; apple-touch: 42%) |
| `website/public/og-image.png` | Ảnh chia sẻ 1200x630, nền tối |
| `report/favicon-32.png` (trùng byte `website/public/favicon-32x32.png`), `report/logo-swico-72.png`, `report/logo-tsumind-56.png` | Nhúng vào assembly (`TsuMind.Audit.Core.csproj`) ⇒ data URI trong báo cáo HTML: favicon tab, logo đầu trang (ô 36px), biểu tượng TsuMIND ở khối hệ sinh thái chân trang (ô 28px) |

Ảnh trình thuật sĩ là BMP 24-bit trộn sẵn nền trắng (mọi bản Inno 6.x đọc được); dãy cỡ phủ bảng cỡ của Inno trước
6.6.0 lẫn từ 6.6.0. CI (job Smoke test Windows) biên dịch thử bộ cài ở mỗi PR.

Ảnh chụp nghiệm thu (mục 15.2 điểm 5): `docs/brand/anh-chup/` - đầu trang 390/1280 px Sáng/Tối, bảng icon mọi cỡ trên nền
Sáng/Tối, maskable qua mặt nạ tròn/giọt nước, apple-touch qua góc bo iOS, og-image.

## Không thuộc dây chuyền này

`website/public/brand/tsumind-logo-horizontal{,-light}-240w.*` (khối "Thuộc hệ sinh thái TsuMIND" ở chân trang website,
`ECOSYSTEM_IDENTITY.md` mục 4.4) và `tsumind-symbol-128.png` là bản đã sinh của bộ nhận diện TsuMIND ở repo bộ quy ước
(`assets/brand/tsumind/dist/`, mục 16), chép nguyên. Dây chuyền ở đây chỉ THU NHỎ `tsumind-symbol-128.png` thành
`report/logo-tsumind-56.png` cho báo cáo.

## Mục 12.1 cho sản phẩm desktop này

| Tài sản | Trạng thái |
| --- | --- |
| Icon ứng dụng theo nền tảng | `.ico` trong suốt - chỉ phát hành Windows (ADR-0009) |
| Dấu hiệu thu gọn trong giao diện | Ứng dụng dòng lệnh; báo cáo HTML mang logo sản phẩm (đầu trang) + logo nhà làm (chân trang), favicon sản phẩm |
| Bản cho nền tối | Một bản trong suốt đạt tương phản cả hai nền; nền đặc chỉ ở icon có mặt nạ |
| Icon khay hệ thống | Không có khay - không áp dụng |
| Ảnh mở đầu bản cài | `app/wizard-*.bmp` |
| Ảnh đại diện repo GitHub | Ảnh đại diện tổ chức `tsumind-org` |

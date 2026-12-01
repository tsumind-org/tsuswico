# Phiếu MH1 - Mã hoá dữ liệu bí mật lúc lưu trữ (tsuswico)

- **Từ**: phiên điều phối tsumind-standards, 01/12/2026 (chủ dự án ủy quyền phát phiếu)
- **Phiếu gốc**: `~/projects/tsudev-standards/tsudev-standards/logs/handover/20261201-MH1_ma-hoa-du-lieu-bi-mat-luc-luu-tru-toan-he.md` (nhóm A-D, quy trình 6 bước, điều cấm). Mẫu đã làm: tsufiles PR #165 / XK1.
- **Nhóm áp dụng**: B

## 1. Tài sản phát hiện (khảo sát CHỈ siêu dữ liệu 01/12/2026)

- Tệp token Cloudflare/nền tảng dạng `.env`: kiểm đúng KEY=VALUE, quyền 600, thư mục 700, không nằm trên ổ Windows/đám mây, sao lưu (nếu có) chỉ `.age`.
- Ký qua SignPath (khoá ở HSM) - không có khoá cục bộ, chỉ xác nhận.

## 2. Việc cần làm

1. Kiểm kê lại bằng `python3 ~/.claude/hooks/noleak-inspect.py <tệp>` (bản đã sửa #135) - KHÔNG đọc nội dung tệp bí mật.
2. Khoá ký phát hành (nhóm A): mã hoá lại bằng `age` với CÙNG khoá - **KHÔNG BAO GIỜ xoay khoá ký/updater**. Ký thử một tệp mẫu
   và kiểm chữ ký bằng khoá công khai TRƯỚC khi `shred -u` bản rõ. Mật khẩu không nằm cùng thư mục với khoá.
3. Tệp `.env`/token (nhóm B): đúng `KEY=VALUE`, quyền 600, thư mục 700, chỉ trên ổ Linux.
4. Sao lưu (nhóm C): chỉ `.age`; bản rõ đã có `.age` tương ứng (kiểm giải mã được) thì `shred -u`.
5. Dữ liệu người dùng (nhóm D): quyền 600, không bản rõ ngoài máy.
6. Cần `age`/`minisign`: máy chưa cài - chủ dự án chạy `sudo apt install age minisign` (đã ghi STATE điều phối).

## 3. Tiêu chí xong

- Không còn khoá/bí mật bản rõ ngoài chuẩn 12.2; mọi tệp RAW_TOKEN đã KEY=VALUE; ký thử đạt; ghi kết quả + ngày giờ vào mục 4.
- Phát hiện nguy cơ lộ mới: phiếu XK theo `.standards/docs/templates/XOAY_KHOA.md`, báo chủ dự án.

## 4. Kết quả (agent repo điền)

Phiên tsuswico-e1, 01/12/2026 ~15:30 (giờ máy). Chỉ đọc siêu dữ liệu (`stat`, `noleak-inspect.py`), KHÔNG đọc nội dung.

- **Nhóm B - token `.env`** ✅: repo dùng đúng một tệp, `~/.config/tsumind/cloudflare.env` (tệp dự phòng của
  `scripts/deploy-website.sh`): `noleak-inspect` mã thoát 0, định dạng `KEY=VALUE` (2 khoá `CLOUDFLARE_API_TOKEN`,
  `CLOUDFLARE_ACCOUNT_ID`), quyền 600; thư mục `~/.config/tsumind` 700; ổ ext4 Linux (không `/mnt/*`). Tệp riêng
  `tsuswico-cloudflare.env` CHƯA có (👤 đã ghi ở STATE phiên 39: nên tạo token riêng quyền tối thiểu). Trong repo không có
  `.env`/`.dev.vars`/`.pfx`/`.pem`/`.p12`/`.snk` (kể cả tệp bị gitignore).
- **Nhóm A - khoá ký** ✅ không có khoá cục bộ: `release.yml` ký Sigstore keyless (OIDC, `id-token: write`) +
  `attest-build-provenance`; bước SignPath (khoá ở HSM của SignPath) chỉ chạy khi có secret `SIGNPATH_API_TOKEN` -
  **hiện CHƯA cấu hình** (Phase 7, chờ SignPath duyệt), nên exe chưa ký Authenticode, nhưng cũng không có khoá nào để mã
  hoá. Không xoay/không chạm khoá nào.
- **Nhóm C - sao lưu** ✅: `/mnt/e/tsudev-sao-luu` không có bản rõ thuộc repo này (chỉ `agent-kb/` - không chứa bí mật -
  và các `.age` của dự án khác).
- **Nhóm D - dữ liệu người dùng**: không áp dụng trên máy dev (app ghi báo cáo trên máy người dùng; token đăng nhập Pro
  lưu DPAPI theo người dùng Windows - `docs/THREAT_MODEL.md`).
- Không phát hiện nguy cơ lộ mới ⇒ không cần phiếu XK. **Phiếu ĐÓNG.**

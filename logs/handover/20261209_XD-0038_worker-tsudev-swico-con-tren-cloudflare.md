# PHIẾU XD-0038 - Worker `tsudev-swico` còn trên Cloudflare

- **Mã phiếu**: XD-0038
- **Trạng thái**: ĐÓNG (09/12/2026)
- **Gửi từ**: phiên repo `tsumind` (`~/projects/tsudev`)
- **Ngày**: 09/12/2026
- **Loại**: XD - xung đột/tài nguyên mồ côi, theo ADR-0029 (bộ quy ước `v13.65.0`)

## 1. Bối cảnh

Đối chiếu danh sách Worker của tài khoản Cloudflare TsuMIND (09/12/2026, Phase TM-REN repo `tsumind`) thấy Worker **`tsudev-swico`** song
song với Worker `tsuswico`. Kiểm kê ADR-0029 mục 5.1 chưa ghi Worker này. Repo `tsumind` không deploy nó (không có cấu hình trong repo).

## 2. Yêu cầu

1. Xác định `tsudev-swico` còn dùng không: route/custom domain, cron, ai gọi (`git grep -n "tsudev-swico"` + updater các bản đã cài).
2. Còn dùng ⇒ đổi tên theo ADR-0029 mục 2.2 (Worker giữ chỗ + secret qua stdin + chuyển tên miền), Worker cũ giữ làm đường lùi tới TM11.
3. Không dùng ⇒ ghi lý do; tắt `workers.dev`/preview; xoá chỉ khi chắc chắn không URL `*.workers.dev` nào của bản đã cài trỏ vào.

## 3. Kết quả

- **Kiểm 09/12/2026** (phiên điều phối tsumind-standards, chủ dự án ủy quyền; API Cloudflare chỉ đọc qua bó `cloudflare-tsumind-workers`):
  `tsudev-swico` không cron, không custom domain, không route ở zone `tsumind.com`/`tsudev.com`, `workers.dev` + preview đã TẮT, sửa lần cuối
  12/11/2026. Tên miền `swico.tsudev.com` + `swico.tsumind.com` đều gắn Worker `tsuswico`. Repo chỉ nhắc tên cũ trong ADR-0001 (bảng đổi tên).
- **Kết luận**: không còn dùng; không URL `*.workers.dev` nào phục vụ được (đã tắt). Theo ADR-0029 mục 2.2 bước 7: GIỮ không route làm đường lùi
  tới TM11 rồi mới xoá (xoá Worker là việc của TM11, không làm ở phiếu này).

## 4. Bài học rút ra

- Kiểm kê tài nguyên bằng `wrangler.*` trong repo bỏ sót Worker không còn cấu hình trong repo nào; phải đối chiếu API danh sách Worker.

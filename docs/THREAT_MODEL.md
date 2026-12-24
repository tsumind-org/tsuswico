# Mô hình đe doạ - TsuSwico (sau khi gỡ TsuMIND Pro)

- **Phạm vi**: lối ra ngoài app và kết nối mạng của `swico.exe` sau Phase GP1 (HD-0099, ADR-0030, PRODUCT_POLICY mục 3.9).
  Mô hình đe doạ cũ về tài khoản, quyền lợi Pro, token và cổng loopback **đã bỏ** cùng mã của chúng (xem lịch sử git trước GP1 và
  `docs/adr/0002-luu-cuc-bo-pro-dong-bo.md` - đã bị thay thế).
- **Cập nhật**: 12/12/2026.
- **Mã liên quan**: `src/TsuMind.Audit.Windows/UpdateAdapters.cs` (kiểm tra bản mới - kết nối mạng duy nhất),
  `src/TsuMind.Audit.Windows/SystemBrowser.cs` (mở báo cáo HTML cục bộ ở quyền thường), `tests/unittests/LoiRaNgoaiAppTests.cs`.

## 1. Tài sản và ranh giới tin cậy

| Tài sản | Ở đâu | Giá trị với kẻ tấn công |
| --- | --- | --- |
| Dữ liệu quét (D1: số sê-ri, danh sách phần mềm, trạng thái bản quyền) | Thư mục báo cáo trên đĩa máy | Cao với máy đó; **không** đi qua mạng |
| Tệp cài đặt bản cập nhật | Người dùng tự tải, hoặc qua winget/Scoop | Chạy mã quyền quản trị nếu bị thay |

Ranh giới: (A) tiến trình `swico.exe` (chạy quyền quản trị) ↔ tiến trình khác cùng máy; (B) máy ↔ `api.github.com` / GitHub
Releases qua TLS.

## 2. Đe doạ và biện pháp

| # | Đe doạ (STRIDE) | Biện pháp | Kiểm chứng |
| --- | --- | --- | --- |
| T1 | **Thay tệp cài đặt cập nhật** (T/E) | App không tự tải, không tự chạy bộ cài (từ 24/12/2026), nên không còn đường chạy tệp ở `%TEMP%` bằng quyền quản trị. winget/Scoop tự kiểm SHA-256; bản tải tay có `SHA256SUMS.txt` ký Sigstore keyless để người dùng kiểm | Test cổng cập nhật + đối chiếu mã băm |
| T2 | **URL ngoài danh sách trắng** (S/E): URL lạ (từ dữ liệu quét, bản phát hành, đường dẫn) bị mở bằng trình duyệt/Shell ở quyền quản trị | `swico.exe` **không có lối mở URL nào** ra ngoài app (mục 3.9 PRODUCT_POLICY: CLI không có nút Ủng hộ ⇒ `na`). Mở tệp cục bộ chỉ nhận đường dẫn tệp tồn tại do chính công cụ vừa ghi, qua explorer của desktop (không nâng quyền) | `LoiRaNgoaiAppTests`: mã nguồn không còn `Process.Start`/ShellExecute với URL `http(s)`/scheme lạ, không có hàm mở `Uri` |
| T3 | **Trình duyệt/ứng dụng chạy quyền quản trị** (E): ShellExecute từ tiến trình đã nâng quyền | Nhờ explorer của desktop (không nâng quyền) gọi `ShellExecute` qua COM `ShellWindows`; không được ⇒ ShellExecute trực tiếp chỉ cho tệp do chính công cụ ghi | Đã đo trên Windows 11 thật (20/11/2026) |
| T4 | **Gọi mạng ngầm** (I, vi phạm hạng C) | Kết nối mạng duy nhất là kiểm tra phiên bản; tắt bằng `--no-update-check`; không có telemetry/báo lỗi qua mạng (ADR-0008) | `check-network-egress.sh`, `PRIVACY.md` |
| T5 | **Rò dữ liệu quét qua nhật ký** (I) | `--log-file` chỉ ghi dòng hiển thị, tên/thời lượng bước, mã thoát; không ghi kết quả quét | Test `RunLog` |

## 3. Rủi ro còn lại (chấp nhận, ghi rõ)

1. Báo cáo HTML cục bộ chứa liên kết tới trang sản phẩm/hệ sinh thái; người dùng bấm trong trình duyệt của mình - nằm ngoài ranh
   giới của app (trình duyệt hỏi/điều hướng theo cơ chế riêng của nó).
3. Thông báo bản mới lấy từ GitHub Releases, chưa có chữ ký riêng: kẻ chiếm quyền phát hành có thể báo bản giả, nhưng app không tải hay chạy tệp nào. Cập nhật một chạm có chữ ký: `docs/PLAN.md` Phase RI2.
2. Mã độc chạy cùng tài khoản quản trị đọc được thư mục báo cáo - giới hạn chung của mọi ứng dụng desktop.

## 4. Phiếu rà soát bảo mật GP1

- [x] Không còn mã/đường dẫn tài khoản, token, DPAPI, loopback, kết nối tới `tsudev.com`
- [x] Không thêm gói NuGet
- [x] `PRIVACY.md` / `PRIVACY.en.md` cập nhật: một kết nối mạng duy nhất
- [x] Test chặn tái xuất hiện lối mở URL ngoài app (`LoiRaNgoaiAppTests`)

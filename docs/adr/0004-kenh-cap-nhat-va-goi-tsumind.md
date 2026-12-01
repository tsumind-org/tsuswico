# ADR-0004: Kênh cập nhật và định danh gói sau khi đổi tên TsuMIND (TM7b B10)

- **Trạng thái**: Đã chấp nhận (01/12/2026, phiên tsuswico-40; agent tự chọn theo ủy quyền chung của chủ dự án)
- **Phiếu**: `logs/handover/20261130-TM7_doi-ten-tsudev-tsumind.md` mục B10; chuẩn `.standards/docs/TSUMIND_MIGRATION.md`
  mục 0.4 (D-16), 0.5, P4-T06, P8-T04.

## 1. Bối cảnh

D-16 yêu cầu đổi định danh gói đã phát hành (`tsudev.SWICO` → `tsumind.TsuSwico`, Scoop theo slug) và một kênh cập nhật
trên `*.tsumind.com`, kèm bản cầu nối khi định danh app đổi. Hiện trạng đo 01/12/2026:

- Updater trong app gọi `https://api.github.com/repos/tsumind-org/tsuswico/releases/latest` (từ #99), tải bộ cài từ
  chính Release đó và đối chiếu `SHA256SUMS.txt` (`src/TsuMind.Audit.Windows/UpdateAdapters.cs`). Bản cũ đã cài gọi tên
  repo cũ (`tsudev-tsudev/swico`, `tsudev-org/tsuswico`) - chạy nhờ chuyển hướng của GitHub, tên cũ bất khả xâm phạm.
- Inno `AppId` `{7C4E9B2A-...}` KHÔNG đổi (B8 chỉ đổi thư mục dữ liệu, có bước chép dữ liệu cũ) ⇒ bộ cài mới cài đè
  đúng bản cũ.
- Scoop: gói `tsuswico` (slug) đã có từ `v26.11.2001`; gói `tsudev-swico` giữ, có `notes` trỏ sang `tsuswico`.
- winget: `tsudev.SWICO` 26.8.18.2 đã có trên kho; #484563 (26.11.2001) và #486462 (26.11.2201) còn chờ moderator.

## 2. Quyết định

1. **Kênh cập nhật của app = GitHub Releases của `tsumind-org/tsuswico`, KHÔNG thêm nguồn trên `*.tsumind.com`.**
   Nguồn cập nhật là chỗ nhạy cảm nhất của công cụ chạy quyền Administrator. `SHA256SUMS.txt` chưa được ký (chờ
   SignPath, Phase 7), nên chuỗi tin cậy hiện chỉ là TLS tới GitHub + quyền ghi Release. Thêm một Worker trên
   `swico.tsumind.com` làm nguồn (hay proxy) sẽ thêm một điểm có thể bị chiếm (tài khoản/token Cloudflare) mà không
   thêm lớp xác minh nào ⇒ làm YẾU bảo mật (CLAUDE.md, Zero Secret Exposure mục 8). Trang `swico.tsumind.com` chỉ là
   trang giới thiệu/tải về, trỏ link tới Release. Xem lại khi có chữ ký (SignPath hoặc khoá ký manifest cập nhật):
   lúc đó một feed trên `*.tsumind.com` có chữ ký mới đáng cân nhắc.
2. **Không phát hành bản cầu nối riêng.** `AppId` giữ nguyên và updater mọi bản đã cài vẫn tới được Release mới qua
   chuyển hướng ⇒ bản thường kế tiếp chính là cầu nối. Điều kiện phải giữ: KHÔNG ai chiếm lại tên repo cũ
   (`tsudev-tsudev/swico`, `tsudev-org/tsuswico`, `tsudev-org/tsudev-swico`) - đã ghi bất khả xâm phạm ở CLAUDE.md;
   đo chuyển hướng sau bản phát hành kế (phiếu `20261201-ACC1R` mục 2.3).
3. **winget: ID mới `tsumind.TsuSwico`** (mẫu `packaging/winget/template/tsumind.TsuSwico.*`, thư mục kho
   `manifests/t/tsumind/TsuSwico/`; Publisher `TsuMIND`; Moniker `tsuswico` để không trùng moniker `swico` của ID cũ).
   Từ bản phát hành kế, `release.yml` chỉ sinh manifest ID mới. ID cũ `tsudev.SWICO` dừng ở bản cuối được gộp (#486462
   nếu gộp, không thì #484563 / 26.8.18.2) - đó là "bản cầu nối" của ID cũ theo mục 0.5; sau TM11 mở PR gỡ ID cũ.
   Lệnh hướng dẫn công khai (README, website, ghi chú Release) giữ `tsudev.SWICO` cho tới khi `tsumind.TsuSwico` được
   gộp vào `microsoft/winget-pkgs` - không giới thiệu lệnh chưa chạy được (`docs/WINGET.md`).
4. **Scoop: không đổi tên thêm** - slug `tsuswico` đã đúng D-16. Việc còn lại thuộc repo `scoop-bucket`: URL
   `tsudev-org/tsuswico` → `tsumind-org/tsuswico`, `homepage` → `swico.tsumind.com` cho CẢ HAI manifest (P8-T04) -
   phiếu `scoop-bucket/logs/handover/20261201-B10S_tsuswico-url-tsumind.md`.

## 3. Hệ quả

- Không thêm mã chạm mạng, không đổi `PRIVACY.md` (kết nối duy nhất vẫn là GitHub).
- Nộp `tsumind.TsuSwico` lên winget-pkgs là việc công khai ⇒ làm ở bản phát hành kế, sau khi chủ dự án duyệt phát
  hành. Có thể moderator yêu cầu gộp đổi ID trong một PR (chuyển thư mục) thay vì hai ID song song - làm theo moderator.
- Hai ID cùng trỏ một mục Apps & Features (cùng `AppId`) trong giai đoạn chuyển: `winget upgrade` có thể khớp ID nào
  cũng được, cả hai cài cùng bộ cài ⇒ không hỏng.

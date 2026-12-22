# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - Nâng quyền (`runas`) một tệp ở thư mục người dùng ghi được = leo thang quyền

- **Mã phiếu**: LO-0039
- **Từ**: `tsumind-org/tsumind-standards` (phiên điều phối, rà toàn hệ theo XD-0066 điểm 4) - **Đến**: `tsumind-org/tsuswico`
- **Thời điểm**: 15/12/2026
- **Trạng thái**: MỞ
- **Ưu tiên / hạn**: cao - lỗ hổng bảo mật (leo thang quyền cục bộ); sửa ở bản phát hành kế, trước mọi bản mới
- **Liên quan**: XD-0066, XD-0066-BS1 (tsucwico), bộ quy ước `v13.95.0`, `INSTALL_LOCATIONS.md` v1.4.0 mục 1A.5 + 1B, `SECURITY_BASELINE.md` 12.4

## 1. Lỗi

`src/TsuMind.Audit.Windows/UpdateAdapters.cs:136` tải bộ cài cập nhật về `Path.GetTempPath()\swico-update-<v>\` rồi `Launch()` (dòng ~200) chạy bằng `Verb = "runas"`. Đây là đúng TOCTOU mà `INSTALL_LOCATIONS.md` 1A điểm 5 cấm (`MUST NOT` kiểm rồi chạy gói nằm ở `%TEMP%`): mã độc quyền thường (chủ của `%TEMP%`) thay tệp giữa lúc kiểm và lúc UAC, người dùng bấm "Có" cho tệp của kẻ tấn công. Cùng mã có ở bản sao `~/projects/tsuswico-pro3`.

## 2. Việc của repo

- [ ] Làm theo mẫu 1A.5 (v1.4.0): tiến trình đã nâng quyền (TsuSwico chạy `requireAdministrator`) tải/kiểm gói vào thư mục chỉ quản trị ghi
      (`<thư mục cài>\updates\` trong Program Files, lấy bằng `SHGetKnownFolderPath(FOLDERID_ProgramFiles)`, từ chối reparse point), mở
      lại tệp chặn ghi/xoá, băm SHA-256 qua chính handle, chạy bộ cài khi CÒN giữ handle, `TEMP`/`TMP` của bộ cài trỏ vào `updates\tmp`.
- [ ] App đã nâng quyền ⇒ không cần `runas` lần hai (không UAC thứ hai, 1A.5).
- [ ] Test: ca thư mục liên kết bị từ chối, ca tệp bị thay sau khi kiểm (băm qua handle khác ⇒ dừng).
- [ ] Thêm mối đe doạ vào `docs/THREAT_MODEL.md`; nếu đã phát hành bản có lỗi: ghi chú phát hành nói rõ đã sửa (không nêu chi tiết khai thác).

## 3. Bằng chứng

Rà 15/12/2026: `grep -rIlE '"runas"|-Verb +RunAs|Verb *= *"runas"' ~/projects` (bỏ node_modules/target/.standards) rồi đọc từng chỗ gọi;
chỉ các chỗ nâng quyền tệp nằm ở thư mục người dùng ghi được mới thành phiếu này.

## 4. Bài học rút ra

- "Đòi quyền quản trị" có hai dạng (manifest và `runas`); cả hai cùng lỗ hổng khi tệp được nâng quyền nằm ở chỗ người dùng thường ghi được.
  Kiểm chữ ký rồi mới chạy là CHƯA đủ nếu tệp nằm ở chỗ ghi được: phải chạy đúng cái đã kiểm (handle chặn ghi, thư mục chỉ quản trị ghi).

## 5. Kết quả (phiên nhận điền)

- **Đã làm**:
- **Ngày**:
- **Ghi chú cho phiên gửi**:

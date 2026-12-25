# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - XD: công cụ bắt buộc quyền quản trị không thể "cài theo người dùng" (INSTALL_LOCATIONS mục 1)

- **Mã phiếu**: XD-0059
- **Từ**: `tsumind-org/tsuswico` (phiên tsuswico-42, Phase RI1) - **Đến**: `tsumind-org/tsumind-standards`
- **Thời điểm**: 21:10 12/12/2026
- **Trạng thái**: HOÀN THÀNH - 25/12/2026, đối chiếu với mã. Bộ quy ước đã có ngoại lệ mục 1A; `app-integrity.json` khai cài theo máy, cổng đạt.
- **Ưu tiên / hạn**: cao - cổng `check-install-update.sh` TRƯỢT từ 23/12/2026

## 1. Xung đột

`INSTALL_LOCATIONS.md` mục 1 luật 1 (`MUST`): cài theo người dùng, `PrivilegesRequired=lowest`, `DefaultDirName={userpf}\TsuMIND\<Sp>`, và
`app-integrity.json` `install_scope: "per-user"` (cổng `check-install-update.sh` chặn từ 23/12/2026).

`swico.exe` (TsuSwico) có `app.manifest` `requireAdministrator` (đọc trạng thái bản quyền, Defender, DISM/SFC) và nạp bộ luật phát hiện từ
thư mục cạnh tệp chạy. Rà độc lập (opus, 12/12/2026) kết luận: đặt **tệp tự xin quyền quản trị** vào thư mục người dùng ghi được
(`%LOCALAPPDATA%\Programs`) cho mã độc quyền thường thay tệp (hoặc tệp luật), rồi chờ UAC lần sau = **leo thang quyền**. Làm yếu bảo mật so với
Program Files (chỉ quản trị viên ghi) ⇒ vi phạm `SECURITY_BASELINE.md` 12.4 ("không làm yếu - ADR + chủ dự án duyệt").

## 2. Đề nghị

1. Thêm ngoại lệ có điều kiện vào `INSTALL_LOCATIONS.md` mục 3: sản phẩm mà tệp chạy có `requireAdministrator` (hoặc chạy tiến trình nâng quyền
   nạp mã/dữ liệu từ thư mục chương trình) ⇒ KHÔNG bị ép cài theo người dùng; cài theo máy vào Program Files là đúng, ghi lý do
   trong `docs/ARCHITECTURE.md`. Cổng `check-install-update.sh` chấp nhận `install_scope: "per-machine"` khi khai `admin_required` với lý do.
2. Hoặc chỉ ra phương án đạt cả hai: lõi quét nâng quyền đặt ở Program Files (ký, chỉ quản trị ghi), lớp ngoài cập nhật theo người dùng
   (cần ADR phía sản phẩm + chủ dự án duyệt).
3. Các công cụ khác của hệ có `requireAdministrator` (tsutramon? tsuscan?) cần cùng ngoại lệ - kiểm toàn hệ.

## 3. Bằng chứng

- Rà độc lập PR tsumind-org/tsuswico#124 (mục CAO); `src/TsuMind.Audit.Cli/app.manifest:10`; `Program.cs` nạp `DetectionRuleSet` từ `AppContext.BaseDirectory`.
- Phía tsuswico đã làm phần không vướng: `network-egress.json` đạt, mục `## Kế hoạch huy hiệu`; chưa khai `app-integrity.json` (sẽ khai khi có quyết định).

## 4. Bài học rút ra

- Chuẩn "cài theo người dùng" cần điều khoản riêng cho tệp tự đòi quyền quản trị; thiếu nó, tuân chuẩn máy móc tạo lỗ hổng leo thang quyền.

## 5. Kết quả (phiên nhận điền)

- **Đã làm**:
- **Ngày**:

# Phiếu DL1 - Bẫy thư mục dữ liệu khi đổi định danh app (tsuswico)

- **Từ**: phiên điều phối tsumind-standards, 01/12/2026 (phát hiện gốc: qulythuchi PR #100/#111) - **Trạng thái**: ĐÓNG (01/12/2026, phiên tsuswico-e1)
- **Phiếu gốc**: `~/projects/tsudev-standards/tsudev-standards/logs/handover/20261201-DL1_bay-thu-muc-du-lieu-khi-doi-dinh-danh.md`

## 1. Vấn đề

Đổi định danh tưởng chỉ là chữ thương hiệu (Tauri `identifier`, Flutter Windows `CompanyName`/`ProductName` trong `Runner.rc`, Linux `APPLICATION_ID`,
bundle ID macOS, tên thư mục `%AppData%` tự đặt) làm đổi thư mục dữ liệu ⇒ bản kế tiếp mất cấu hình/khoá/CSDL của người dùng. CI không bắt (test chạy thư mục tạm).


## 2. Việc cần làm

- [x] Liệt kê mọi định danh quyết định nơi lưu dữ liệu/khoá của app (theo bảng mục 2 phiếu gốc) và so với bản phát hành cuối.
- [x] Nếu PR TM7 đã/sẽ đổi định danh đó: thêm bước chép lần chạy đầu + test nâng cấp, HOẶC giữ định danh cũ. KHÔNG gộp vào PR "đổi chữ thương hiệu".
- [x] Ghi kết quả mục 3, báo phiên điều phối.

## 3. Kết quả (agent repo điền)

Đối chiếu `main` (`fad12f3`) với bản phát hành cuối `v26.11.2201` bằng `git grep`. App .NET + Inno, không Tauri/Flutter:

| Định danh quyết định chỗ lưu | `v26.11.2201` | `main` | Xử lý |
| --- | --- | --- | --- |
| Thư mục trạng thái `%LOCALAPPDATA%` (token Pro, tệp tiến trình) | `tsudev\tsuswico` | `TsuMIND\TsuSwico` | ĐỔI, có chép lần chạy đầu (`StateDirectoryMigration`, B8 #96) + `tests/unittests/StateDirectoryMigrationTests.cs`; chỗ cũ không xoá tới TM11 |
| Entropy DPAPI refresh token | `tsudev.tsuswico.refresh-token.v1` | giữ nguyên (TMNC-EXCEPTION) | GIỮ - đổi là mất token đã lưu |
| Inno `AppId` | `{7C4E9B2A-...}` | giữ nguyên | GIỮ - nâng cấp cài đè đúng bản cũ |
| Thư mục cài `{autopf}\{#AppName}` | `Tsu Swico` | `TsuSwico` | Không mất dữ liệu: cùng `AppId` ⇒ Inno dùng lại thư mục cũ (`UsePreviousAppDir` mặc định yes); thư mục cài chỉ chứa chương trình |
| Registry HKCU riêng của app, mutex, AUMID | không có | không có | - |

Kết luận: không có định danh nào đổi mà thiếu bước chuyển; không cần PR sửa. Bước chép đã nằm trong PR B8 riêng, không lẫn vào PR
"đổi chữ thương hiệu". Kiểm chứng trên Windows thật khi nâng cấp từ 26.11.2201 lên bản kế: ghép vào mục 3.2 (👤).

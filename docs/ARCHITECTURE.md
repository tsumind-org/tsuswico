# ARCHITECTURE - Quyết định kiến trúc của riêng repo này

> Bắt buộc theo `.standards/docs/PROJECT_STRUCTURE.md`. File này **không chép lại** nội dung
> đã có ở nơi khác - theo `AGENTS.md` mục 1, mỗi tri thức ghi **một lần duy nhất**,
> các phiên sau chỉ tham chiếu đường dẫn.

## 1. Mô hình: Ports & Adapters

| Tầng | Thư mục | Nền tảng | Test trên Linux |
|---|---|---|---|
| Nghiệp vụ thuần | `src/TsuMind.Audit.Core/` | `net10.0` | ✅ |
| Adapter hệ thống | `src/TsuMind.Audit.Windows/` | `net10.0-windows` | ❌ |
| Điểm vào | `src/TsuMind.Audit.Cli/` | `net10.0-windows` | ❌ |

Vì sao tách, và chi tiết từng thư mục con: [`README.md`](../README.md) mục *Kiến trúc*.

## 2. Bốn luật bất di bất dịch

Vi phạm bất kỳ luật nào dưới đây đều đã từng gây lỗi thật trong dự án này.
Lý do đầy đủ + lịch sử vi phạm: [`docs/STATE.md`](STATE.md) mục 4.3.

| Luật | Hệ quả nếu vi phạm |
|---|---|
| **Logic thuần phải nằm trong Core**, không nằm ở adapter | Bộ test chạy trên Linux không với tới được (đã vấp 2 lần ở phiên S001) |
| **Mọi mã chạm mạng nằm gọn trong `src/TsuMind.Audit.Windows/UpdateAdapters.cs`** | `PRIVACY.md` mời người dùng tự kiểm chứng bằng cách đọc đúng file đó |
| **Mọi chỗ đọc/ghi JSON đi qua `Core/Serialization/AuditJson.cs`** | Mã sinh lúc biên dịch; gọi `JsonSerializer` trực tiếp sẽ hỏng khi cắt tỉa |
| **Luật phát hiện là dữ liệu có phiên bản** (`Core/Rules/`), không phải mã | Xem [`docs/DETECTION-RULES.md`](DETECTION-RULES.md) |

## 3. Vì sao `src/` KHÔNG theo cây mẫu của `PROJECT_STRUCTURE.md`

`.standards/docs/PROJECT_STRUCTURE.md` mô tả cây `src/components|features|services|utils` -
cây đó dành cho project Web/Electron của hệ sinh thái. Repo này là **.NET solution**
nên `src/` chia theo **project biên dịch** (`TsuMind.Audit.Core` / `.Windows` / `.Cli`),
đúng chuẩn .NET và đúng ranh giới Ports & Adapters ở mục 1.

Giữ nguyên tinh thần của quy ước: mỗi file một trách nhiệm, hàm dùng ≥ 2 nơi thì
tách ra dùng chung, tên theo chuẩn ngôn ngữ (C# = `PascalCase`).

> Còn tồn đọng đúng theo quy ước "file > 400 dòng phải cân nhắc tách":
> `InventoryCollectors.cs` (4 class), `LicenseCollectors.cs` (5 class).
> Đã nằm trong hàng đợi - `docs/STATE.md` mục 3.5.
>
> `tests/unittests/Program.cs` (1313 dòng) đã được xử lý ở phiên S006: bộ test
> chuyển sang **xUnit** và tách thành 22 file theo chủ đề. `Program.cs` nay chỉ
> còn cổng `--validate-release-name`.

## 4. Ràng buộc bên ngoài chi phối kiến trúc

| Ràng buộc | Hệ quả | Chi tiết |
|---|---|---|
| Ký số qua SignPath Foundation | Repo **bắt buộc** công khai + Apache-2.0 | [`docs/SIGNING.md`](SIGNING.md) |
| Cắt tỉa (`PublishTrimmed`) làm **mất dữ liệu WMI âm thầm** | Cấm bật; NativeAOT gần như chắc chắn hỏng cùng lý do | [`docs/STATE.md`](STATE.md) mục 4.1 |
| Máy dev là **Linux**, không có Windows/Excel/Inno Setup/winget | Mọi thứ cần Windows phải qua CI hoặc nhờ người dùng | [`docs/CONTINUITY.md`](CONTINUITY.md) mục 1 |

## 5. Bản đồ tài liệu đầy đủ

[`docs/STATE.md`](STATE.md) mục 5.

## Vị trí cài đặt và dữ liệu (INSTALL_LOCATIONS.md) - NGOẠI LỆ ĐANG XIN

| Loại | Vị trí thật | Ghi chú |
| --- | --- | --- |
| Chương trình | `%ProgramFiles%\TsuMIND\TsuSwico`; bản nâng cấp từ trước giữ `%ProgramFiles%\TsuSwico` (Inno Setup `PrivilegesRequired=admin`, theo máy) | **Cố ý KHÁC chuẩn** (luật 1 "cài theo người dùng"): `swico.exe` có `app.manifest` `requireAdministrator` (đọc bản quyền/Defender/DISM) và nạp bộ luật từ thư mục cạnh tệp chạy. Đặt tệp tự xin quyền quản trị vào thư mục người dùng ghi được = mã độc quyền thường thay tệp rồi chờ UAC (leo thang quyền). Giữ Program Files (chỉ quản trị viên ghi). Rà độc lập 12/12/2026; ngoại lệ đã có: `INSTALL_LOCATIONS.md` mục 1A (XD-0059), khai ở `app-integrity.json` |
| Dữ liệu người dùng | Không có: báo cáo ghi vào thư mục người dùng tự chọn (`--output`, mặc định cạnh tệp chạy) | Gỡ cài đặt không đụng tới báo cáo |
| Bộ đệm / nhật ký | Không có; nhật ký chỉ khi `--log-file` ở chỗ người dùng chỉ | - |

Công cụ đóng gói: Inno Setup 6. Cổng `check-install-update.sh` chạy trước khi tạo Release.

## 6. Nền tảng theo giai đoạn (`LANGUAGE_SELECTION.md` 5.3, ADR-0009 bộ quy ước)

Loại sản phẩm: **chỉ Windows** (kiểm kê bản quyền và phần cứng qua WMI, registry của Windows). Thứ tự: website, rồi Windows. Nền tảng khác chỉ mở khi chủ dự án ấn định ngày.

Ngoại lệ ARM64: không có. Cách phát triển và chạy test: [`docs/vi/PHAT-TRIEN.md`](vi/PHAT-TRIEN.md).

## 7. Website sản phẩm

- **Host**: `swico.tsumind.com` (Astro tĩnh, Cloudflare Workers).
- **Đầu trang**: tiêu đề, mô tả và bảng tải ngay cạnh.
- **Thứ tự khối**: giới thiệu, tính năng, ba bước, ảnh báo cáo, dữ liệu ở lại trên máy, bắt đầu.

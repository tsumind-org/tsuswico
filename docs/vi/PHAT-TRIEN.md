# Hướng dẫn phát triển - Tsu Swico

> Theo mẫu bộ quy ước `.standards/docs/templates/PHAT-TRIEN.md` (`TESTING_QUALITY.md` mục 9, ADR-0009 mục 2.2.1, phiếu KN5R).

## 1. Target phát hành

- Windows **`x64`** (một target). Máy Windows 11 ARM chạy bản x64 qua lớp giả lập Prism.
- Ngoại lệ ARM64: **không có**.

## 2. Vòng lặp nhanh

| Phần | Lệnh |
| --- | --- |
| .NET | `dotnet build -c Debug` (bản SDK theo `global.json`); đủ bước: `.\build.ps1`, thêm `-Package` để đóng gói bằng Inno Setup 6 |

Test: `dotnet test tests/unittests -c Release`. Cổng quy ước: `./scripts/check-standards.sh`.

## 3. Chạy tay kiến trúc phụ

Không có job ARM64. Không có workflow của nền tảng đã dừng.

## 4. Độ chính xác

Chạy trước khi gộp mọi thay đổi về dựng, đóng gói hay thư viện; kết quả đổi thì không gộp (`TESTING_QUALITY.md` mục 10).

| Đối tượng | Lệnh |
| --- | --- |
| Xuất XLSX | `dotnet test tests/unittests -c Release --filter FullyQualifiedName~XlsxTests` |
| Báo cáo HTML | `dotnet test tests/unittests -c Release --filter FullyQualifiedName~HtmlRenderTests` |

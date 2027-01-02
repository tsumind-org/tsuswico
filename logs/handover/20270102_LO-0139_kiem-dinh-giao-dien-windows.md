# PHIẾU LỖI KIỂM ĐỊNH - tsuswico 26.11.2201: ô "Chạy thử ngay" ở màn cuối bộ cài không mở được gì dùng được

- **Mã phiếu**: LO-0139
- **Từ**: tsumind-org/tsumind-kiem-dinh - **Đến**: tsumind-org/tsuswico
- **Thời điểm**: 13:12 02/01/2027
- **Trạng thái**: MỞ
- **Mức**: vừa
- **Tiêu chí**: I1, I2, I5, I8
- **AKB**: không

## 1. Người dùng gặp gì

1. Ô đánh dấu sẵn ở màn cuối chạy `swico.exe --help` (`packaging/innosetup/swico.iss`, mục `[Run]`, còn trên `main`). Đây là chương trình
   dòng lệnh, in xong là thoát, nên cửa sổ đen loé lên rồi tắt. Trong lần thử không còn cửa sổ hay tiến trình nào sau màn cuối.
2. Lối tắt "Xem hướng dẫn sử dụng" trỏ tới `README.md`. Windows mặc định không có chương trình mở tệp `.md`, người dùng gặp hộp chọn ứng dụng.
3. Bản công khai 26.11.2201 còn bộ cài tiếng Anh, tên cũ "Tsu Swico", nhà phát hành `TsuDEV`. `main` đã sửa (PR #166), bản nháp
   v26.12.3101 chưa phát hành.
4. Nhiều màn: điều khoản, tuỳ chọn, xác nhận, tiến độ, màn cuối.

## 2. Tái hiện

- Tệp thử: `tsuswico_26.11.2201_windows-x64-setup.exe` - SHA-256 `5439B7CBB3CEA3BFE73ABCAD2F597102EBF48F16D0F6CEB131875F927BE346DB` (khớp `SHA256SUMS.txt`)
- Máy: Windows Server 2025 sạch trên GitHub Actions, 1920x1080, tỉ lệ 100%, tiếng Anh
- Các bước: mở tệp, bấm nút mặc định ở từng màn, chụp màn đầu sau khi phần mềm mở 20 giây

## 3. Bằng chứng

- Ảnh từng bước và `bao-cao.json`: repo `tsumind-org/tsumind-kiem-dinh`, workflow "Giao diện Windows", lượt 53256987566, artifact `giao-dien-tsuswico`.

## 4. Gợi ý hướng sửa

Chủ dự án yêu cầu ngày 02/01/2027: bộ cài và phần mềm sau khi cài phải gọn, sạch, tối giản, ưu tiên bố cục kiểu phần mềm diệt virus
Kaspersky, không mang dáng mẫu do AI sinh. Chỉ học nguyên tắc bố cục, không chép logo, màu nhận diện, hình hay câu chữ của hãng khác.

- Màn cuối chạy `swico.exe` như khi bấm lối tắt (quét rồi mở báo cáo), nhãn "Quét máy ngay"; hoặc bỏ hẳn ô này.
- Cài tệp hướng dẫn dạng `.html` hoặc `.txt`, hoặc cho lối tắt mở trang hướng dẫn trên `swico.tsumind.com`.
- `DisableReadyPage=yes`; điều khoản để ở liên kết trong màn đầu nếu giấy phép cho phép.
- Về lâu dài: một cửa sổ nhỏ có câu trạng thái, nút "Quét ngay" và "Mở báo cáo gần nhất" thay cho cửa sổ dòng lệnh.

Gợi ý, không bắt buộc. Chuẩn nút và nền hiện hành (`DESIGN_SYSTEM.md` 5.1) chưa đổi; kiểm định đã gửi đề xuất cho `tsumind-standards`,
nên phần đổi kiểu dáng chờ chuẩn mới, phần lỗi chức năng và câu chữ làm được ngay.

## 5. Tiêu chí xong

- [ ] Bấm ô ở màn cuối thì thấy kết quả dùng được, không loé cửa sổ đen.
- [ ] Mọi lối tắt mở được trên Windows mới cài, không hỏi chọn ứng dụng.
- [ ] Bản công khai mới nhất có bộ cài tiếng Việt.
- [ ] Kiểm định chụp lại trên bản đã phát hành và xác nhận.

## 6. Bài học rút ra

- Thử bộ cài từ tệp người dùng tải về, tới khi thấy cửa sổ phần mềm, không dừng ở "cài xong".

## 7. Kết quả (phiên nhận điền)

- **Đã làm**: #168 bỏ ô chạy thử loé cửa sổ, lối tắt hướng dẫn mở trang web, bỏ màn xác nhận; #169 bỏ màn điều khoản, còn 3 lần bấm.
- **Còn lại**: chưa nhìn trên Windows thật; bản công khai mới nhất vẫn là bản cũ, chờ hãng diệt virus gỡ báo nhầm.
- **Ngày**: 02/01/2027
- **Kiểm định đo lại**: chờ bản phát hành kế.

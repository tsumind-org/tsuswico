# Tuyên bố quyền riêng tư

**Áp dụng cho:** `TsuSwico` (bản CLI `swico.exe`), từ bản phát hành đã gỡ tài khoản và TsuMIND Pro (GP1).
**Cập nhật:** 12/12/2026 · [English](PRIVACY.en.md)

## Tóm tắt

- **Không tài khoản, không đăng nhập:** phần mềm **không gửi dữ liệu nào của máy bạn đi đâu cả**. Nó thực hiện đúng
  **một** kết nối mạng - hỏi GitHub xem đã có phiên bản mới chưa - và kết nối đó tắt được bằng `--no-update-check`.
  Không tạo tệp nào ngoài báo cáo bạn yêu cầu (trừ tệp cập nhật tạm khi bạn bấm "Cập nhật" và nhật ký khi bạn bật `--log-file`).
- **Không mở trang web nào thay bạn:** phần mềm không tự mở trình duyệt tới địa chỉ Internet. Chỉ có báo cáo HTML cục bộ
  vừa ghi ra được mở bằng ứng dụng mặc định (trừ khi bạn dùng `--silent`/`--json-only`).

> **Thay đổi so với các bản trước:** các bản `26.11.2201` đến bản trước GP1 có lệnh `swico login`/`account`/`logout`
> (tài khoản + quyền lợi trả phí cũ). Những lệnh đó **đã gỡ hẳn**: không còn kết nối tới `tsudev.com`, không lưu token,
> không có mã cài đặt. Bản 26.8.18 từng tuyên bố *"không kết nối Internet vì bất kỳ mục đích nào"*; từ khi có tự cập nhật,
> tuyên bố đúng là *"đúng một kết nối"*.

## Vì sao cần tuyên bố này

Công cụ đọc số sê-ri phần cứng, danh sách phần mềm đã cài, trạng thái Defender
và thông tin bản quyền. Đó là dữ liệu nhạy cảm về một máy tính cụ thể. Khi một
chương trình đọc những thứ đó **và** đòi quyền Administrator, người dùng có
quyền yêu cầu biết chính xác dữ liệu đi đâu.

## Dữ liệu được đọc

| Nhóm | Cụ thể | Nguồn |
|---|---|---|
| Bản quyền | Trạng thái kích hoạt Windows/Office, một phần mã sản phẩm, kênh cấp phép | WMI, `slmgr.vbs`, `ospp.vbs`, registry |
| Phần cứng | Máy, bo mạch chủ, CPU, RAM, ổ đĩa, số sê-ri | WMI |
| Phần mềm | Danh sách chương trình đã cài, phiên bản, ngày cài | Registry |
| Bảo mật | Trạng thái Defender, lịch sử phát hiện, tác vụ theo lịch đáng ngờ | WMI |
| Toàn vẹn | Kết quả DISM/SFC (chỉ khi được yêu cầu) | Tiến trình hệ thống |
| Định danh | Tên máy, tên miền, tên người dùng đang đăng nhập | Biến môi trường |

Không dữ liệu nào trong bảng này được dùng làm định danh thiết bị hay gửi đi đâu.

## Kết nối mạng - đúng một

Khi khởi động, công cụ gọi **một** yêu cầu GET tới:

```
https://api.github.com/repos/tsumind-org/tsuswico/releases/latest
```

**Được gửi đi** (không thể tránh với bất kỳ yêu cầu HTTP nào):

- Địa chỉ IP công cộng của máy
- Chuỗi nhận dạng `TsuSwico/<phiên-bản>` - cho GitHub biết phiên bản đang dùng

**KHÔNG được gửi đi:** tên máy, tên người dùng, số sê-ri phần cứng, danh sách
phần mềm, trạng thái bản quyền, kết quả quét - **không một dữ liệu nào** trong
số công cụ thu thập.

Nếu bạn bấm "Cập nhật", công cụ tải thêm file cài đặt và file `SHA256SUMS.txt`
từ cùng bản phát hành đó, rồi **đối chiếu mã băm trước khi chạy**.

### Tắt hoàn toàn

```
swico.exe --no-update-check
```

Khi tắt, công cụ **không thực hiện bất kỳ kết nối mạng nào**.

## Dữ liệu cũ của bản có tài khoản

Nếu bạn từng chạy `swico login` ở bản cũ, thư mục `%LOCALAPPDATA%\TsuMIND\TsuSwico\` (hoặc `%LOCALAPPDATA%\tsudev\tsuswico\` <!-- TMNC-EXCEPTION: đường dẫn cũ -->
của bản trước đợt đổi tên TsuMIND) có thể còn tệp token mã hoá DPAPI và quyền lợi cũ. Bản mới **không đọc, không gửi**
chúng; bạn có thể xoá thư mục đó bằng tay. Phiên trên máy chủ tự hết hạn sau 30 ngày không dùng.

## Dữ liệu quét đi đâu

**Chỉ ghi ra đĩa của chính máy đó**, vào thư mục bạn chỉ định (mặc định là thư
mục chứa file thực thi), dưới dạng HTML, JSON, XLSX và CSV.

Kết quả quét **không bao giờ** rời khỏi máy.

**Tệp nhật ký** chỉ được tạo khi bạn tự thêm `--log-file <tệp>`, ở đúng chỗ bạn chỉ.
Nó chứa những dòng đã in ra màn hình (gồm tên máy và đường dẫn thư mục kết quả),
tên và thời lượng từng bước quét, mã thoát và chi tiết lỗi - **không** chứa kết
quả quét (số sê-ri, khoá sản phẩm, danh sách phần mềm). Công cụ không gửi tệp này
đi đâu; nếu bạn gửi nó cho người hỗ trợ thì đó là lựa chọn của bạn.

## Sau khi ghi ra đĩa

Từ thời điểm đó, dữ liệu nằm dưới quyền kiểm soát của bạn. Nếu bạn copy thư mục
kết quả sang máy khác hoặc gửi cho người khác, **bạn** là người chịu trách nhiệm
với dữ liệu đó. Hãy nhớ rằng báo cáo chứa số sê-ri phần cứng và toàn bộ danh
sách phần mềm của máy.

## Nếu phạm vi thay đổi

Mọi kết nối mới hoặc dữ liệu mới rời khỏi máy **bắt buộc** được ghi vào tài liệu này
**trước** khi phiên bản đó phát hành.

## Tự kiểm chứng

Mã nguồn công khai. Toàn bộ mã chạm tới mạng nằm trong **một file**: `src/TsuMind.Audit.Windows/UpdateAdapters.cs` (kiểm
tra và tải bản cập nhật). Mọi lệnh gọi hệ thống phục vụ quét tập trung tại `src/TsuMind.Audit.Windows/WindowsAdapters.cs`.
Có test canh việc không có lối mở URL ra ngoài app. Bạn cũng có thể chặn công cụ bằng tường lửa và quan sát - nó vẫn quét
bình thường, chỉ ghi một ghi chú rằng chưa đối chiếu được phiên bản.

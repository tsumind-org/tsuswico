# PHIẾU YÊU CẦU PRO3 - Pro là gói TỰ NGUYỆN ủng hộ tác giả; sản phẩm miễn phí, mã nguồn mở

- **Mã phiếu**: 20261125-PRO3 (bản sao cho repo) - **Từ**: điều phối `projects-d6`, 25/11/2026, theo quyết định chủ dự án - **Trạng thái**: MỞ
- **Phiếu gốc (ĐỌC mục 0 TRƯỚC)**: `~/projects/logs/handover/20261125-PRO3_pro-goi-tu-nguyen-ung-ho-tac-gia-toan-he.md`
- **Chuẩn**: tsudev-standards v6.1.0, `docs/PRODUCT_POLICY.md` mục **3.7** (nguyên văn câu định vị + ô xác nhận vi/en ở 3.7.3).

## Việc của repo này

(a) Rà lối vào Pro, gỡ chỗ sai mục 0.3 phiếu gốc; (b) màn mua đúng 3.7.3 (Flutter: `ProPurchaseSheet` của tsudev_ui khi có; desktop/web: mở `tsudev.com/pro?app=<client_id>`); (c) bảo đảm phần miễn phí mãi; (d) Q2 khi gói UI dùng chung có chủ đề Pro; (e) website sản phẩm không tự nhận tiền, không logo BCT, không chữ "phi lợi nhuận/non-profit"; (f) README: "Miễn phí, mã nguồn mở; TsuDEV Pro là tuỳ chọn để ủng hộ tác giả".

## Ràng buộc (tóm tắt phiếu gốc mục 0)

- Quyền lợi Pro chỉ Q1 huy hiệu · Q2 giao diện Pro · Q3 đồng bộ/sao lưu đám mây; tính năng cốt lõi, Sáng/Tối, tiếp cận,
  xuất tệp, bảo mật MIỄN PHÍ mãi; giao diện Pro chỉ thêm lựa chọn.
- Lối vào Pro chỉ ở Tài khoản/Cài đặt, Giới thiệu, tsudev.com/pro, hộp thoại 7.3/7.6; không đếm ngược, giảm giá giả,
  confirmshaming, chọn sẵn.
- Màn mua: câu định vị → quyền lợi đang chạy thật → điều khoản 7.5 + /chinh-sach-thanh-toan → ô xác nhận không chọn sẵn.
- Pháp lý: Pro là "gói dịch vụ"; cấm "phi lợi nhuận / non-profit / từ thiện" công khai; chỉ tsudev.com nhận tiền; không
  logo Bộ Công Thương trên tên miền chưa được duyệt.
- Làm trong PR kế tiếp của repo; commit/PR không ghi đồng tác giả AI; xong ghi một dòng dưới đây + cập nhật hàng của repo
  ở mục 3 phiếu gốc; `akb` theo chuẩn.

## Kết quả xử lý

- 25/11/2026 - projects-d6: mở phiếu.
- 30/11/2026 - tsuswico-10: phần câu chữ 7.3 (gỡ ProNotice)/7.5/7.6 theo PRODUCT_POLICY v2.0.0 đã vào #90. Còn (a)(b)(c)(e)(f) mục 3.7 - chưa làm.
- 30/11/2026 - agent-tsuswico (phiên song song PRO3, worktree `../tsuswico-pro3`): PR #93 nhánh `feat/pro3-tu-nguyen-ung-ho`.
  (b) `swico account` chưa có Pro in màn mua đúng thứ tự 3.7.3: câu định vị NGUYÊN VĂN v1.4.1 → chỉ Q1 huy hiệu (Q2 chưa
  có ở swico, không liệt kê) → điều khoản 7.5 + `/chinh-sach-thanh-toan` + `/terms` → báo trước ô xác nhận nguyên văn (ô
  thật trên `tsudev.com/pro`) → `tsudev.com/pro?app=tsuswico`. (f) README vi/en + chân trang website câu định vị (repo
  Public ⇒ OPEN). (a)(c)(e) rà, không cần sửa: lối vào Pro chỉ `swico account` + hộp thoại 7.6; `IsProAt` không khoá
  chức năng nào; website không QR/chuyển khoản/cổng thanh toán, không logo BCT, không "phi lợi nhuận". Kiểm: build 0
  cảnh báo, 340 PASS, website build + check-dist 0 lỗi. Còn: (d) Q2 chủ đề Pro (desktop .NET chưa có thành phần dùng
  chung; swico là CLI + báo cáo HTML - chưa làm, cần quyết có áp dụng không).

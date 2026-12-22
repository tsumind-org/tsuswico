# PHIẾU TRAO ĐỔI LIÊN DỰ ÁN - main khong co check bat buoc

- **Mã phiếu**: LO-0061
- **Từ**: tsumind-standards (phiên kiểm kê CL4) - **Đến**: tsumind-org/tsuswico
- **Thời điểm**: 21:37 17/12/2026
- **Trạng thái**: MỞ
- **Ưu tiên / hạn**: vừa
- **AKB**: không

## 1. Bối cảnh

Kiểm kê chỉ đọc Phase CL4 (ADR-0034). `main` bắt PR + 1 người duyệt, 0 bypass, nhưng không check bắt buộc nào ở ruleset lẫn branch protection cổ điển: CI đỏ vẫn gộp được.

## 2. Việc / đề xuất cụ thể

- [ ] Thêm `required_status_checks` gồm các job CI luôn chạy trên mọi PR (job có lọc đường dẫn mà đưa vào thì PR sẽ treo).

## 3. Bằng chứng

Đọc `gh api repos/tsumind-org/tsuswico/rulesets/<id>` (và branch protection cổ điển) ngày 17/12/2026.

## 4. Bài học rút ra

- Kiểm từng ruleset và từng Environment, không chỉ kiểm "đã có": một ruleset đạt không bù được luật nằm ở ruleset khác có bypass.

## 6. Tiêu chí xong

- Đọc lại bằng đúng API ở mục 3 cho kết quả đã sửa; CI và lượt phát hành/deploy kế tiếp đạt.

## 7. Kết quả (phiên nhận điền)

- **Đã làm**:
- **Ngày**:
- **Ghi chú cho phiên gửi**:

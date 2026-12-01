# PHIẾU XOAY KHOÁ - Resend API key cũ (2 khoá)

> Theo `SECURITY_BASELINE.md` mục 12.3 (tsudev-standards v8.3.0). Còn `MỞ` thì hook `SessionStart` nhắc mọi phiên của repo
> này; agent `MUST` nhắc chủ dự án ở đầu phiên, trước khi làm task. **KHÔNG ghi giá trị bí mật vào phiếu.**

- **Mã phiếu**: 20261126-XK3
- **Trạng thái**: ĐÓNG (01/12/2026)
- **Người phát hiện**: phiên cấu hình máy (projects-dc), rà soát Zero Secret Exposure - **Thời điểm**: 19:16 26/11/2026
- **Mức độ**: Cao (tới khi xác nhận)

## 1. Bí mật

| Tên biến / loại | Dịch vụ + phạm vi | Nơi lưu | Nơi đang dùng |
| --- | --- | --- | --- |
| `RESEND_API_KEY` (2 khoá cũ, khác khoá hiện tại) | Resend team b4djl1h, gửi thư tsudev.com | không còn trên máy | (đã thay - theo phiếu SEC1) |

## 2. Lộ ở đâu, khi nào

- Phiên `e180a9fe` (23/11/2026): 2 khoá Resend khác nhau xuất hiện nguyên văn ~30 lần (đưa giá trị vào lệnh để so băm
  khi nhận qua clipboard). Không khoá nào trùng `~/.config/tsudev/resend.env` / `resend-wedding.env` hiện tại.
- Phiếu `20261123-SEC1` ghi "Hai khoá Resend từng dán vào chat đã bị thay" -> cần xác nhận khoá cũ đã bị **xoá** (thay
  khoá mới không tự thu hồi khoá cũ trên Resend).

## 3. Việc của chủ dự án

- [x] Resend -> API Keys: chỉ còn các khoá đang dùng; xoá mọi khoá cũ/không rõ nguồn gốc
- [x] Ghi mục 4, đổi Trạng thái -> ĐÓNG

## 4. Kết quả

- 01/12/2026: chủ dự án đăng nhập Resend (team của tài khoản GitHub b4djl1h, giữ `tsudev.com` Verified), xoá mọi API key trừ 2 khoá
  đang dùng (tạo 23/11/2026): khoá backend Sending access (Render `tsudev-backend` + `~/.config/tsudev/resend.env`) và khoá wedding-sumy
  (Vercel + `~/.config/tsudev/resend-wedding.env`). Team A đã trống từ 23/11 (phiếu `tsudev/logs/handover/20261123-EM1_*` mục 2b).
- Kiểm chứng không gửi thư, không in giá trị: `POST /emails` thân rỗng bằng từng khoá giữ lại ⇒ cả hai `422 missing_required_field`
  (khoá còn hiệu lực; khoá bị xoá sẽ trả 401/403). Hai khoá lộ ngày 23/11 khác hai khoá này (mục 2) ⇒ đã bị xoá trên Resend.
- Cả hai khoá giữ lại là khoá hạn chế (`restricted_api_key`: không liệt kê/quản lý khoá được) - đúng tối thiểu quyền.

## Quy trình agent của repo này (chủ dự án ủy quyền 26/11/2026)

1. **Đầu mỗi phiên** (hook SessionStart hiện dòng `PHIEU XOAY KHOA DANG MO`): nhắc chủ dự án đúng một câu nêu mã phiếu +
   việc cần làm, TRƯỚC khi làm task. Chủ dự án trả lời "để sau" thì không nhắc lại trong phiên đó.
2. **Tự xoay khi chủ dự án đồng ý** và việc xoay không gián đoạn dịch vụ/không hạ bảo mật (SECURITY_BASELINE 12.3):
   - Bí mật do dịch vụ ngoài cấp (cần chủ dự án tạo trên dashboard): nhận qua CLIPBOARD, KHÔNG qua chat:
     chạy `tsu-nhan-bi-mat ...` bằng `run_in_background`, nhắn "Bấm Copy khoá mới trên trang <dịch vụ> - KHÔNG dán vào
     chat"; công cụ tự kiểm định dạng, lưu `chmod 600`, xoá clipboard + lịch sử Win+V.
   - Đẩy lên kho bí mật nền tảng không in giá trị: `tsu-nhan-bi-mat ... --stdout | wrangler secret put <TÊN>` hoặc
     `( set -a; . <tệp>; set +a; printf %s "$TÊN" | gh secret set <TÊN> -R <org/repo> )`.
   - Bí mật tự sinh (dev, khoá phiên): `openssl rand -base64 32` ghi thẳng vào tệp/`wrangler secret put`, không in.
   - Kiểm chứng dịch vụ chạy -> nhắc chủ dự án thu hồi khoá cũ trên dashboard -> ghi mục 4, đổi Trạng thái -> ĐÓNG.
3. KHÔNG đọc/in giá trị (`cat`, `grep`, `echo`); chỉ `noleak-inspect.py` (tên khoá). Hook chặn thì không lách.

### Lệnh cụ thể (XK3)

- Việc chính KHÔNG cần token: chủ dự án vào Resend -> API Keys, xoá các khoá cũ. Agent chỉ nhắc.
- Nếu chủ dự án muốn thay luôn khoá đang dùng: `tsu-nhan-bi-mat --bien RESEND_API_KEY --tiento re_ --luu ~/.config/tsudev/resend.env`
  (run_in_background), rồi cập nhật Render `tsudev-backend` (biến `RESEND_API_KEY`, qua API Render với
  `~/.config/tsudev/render.env`, không in) + mọi `wrangler secret` dùng khoá này; gửi thử 1 thư; nhắc xoá khoá cũ.

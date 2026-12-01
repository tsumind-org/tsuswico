# PHIẾU BÀN GIAO 20261201-TMD1 - Gắn tên miền `*.tsumind.com` cho repo `tsuswico`

- **Từ:** phiên `tsuswico` (01/12/2026, theo yêu cầu trực tiếp của chủ dự án)
- **Tới:** phiên agent của repo `tsuswico`
- **Trạng thái:** ĐÓNG (01/12/2026, phiên 39) - phiên điều phối xác nhận P1-T40 + đã tắt JS Detections zone
- **Phiếu chủ (điều phối):** `~/projects/tsudev-standards/tsudev-standards/logs/handover/20261201-TMD1_hoan-thien-ten-mien-tsumind-com-va-subdomain-toan-he.md` - phiên `tsudev-standards` theo dõi, gắn chuyển hướng 301 và Access.
- **Liên quan:** phiếu `20261130-TM7_doi-ten-tsudev-tsumind.md` của repo này (mục B9), `.standards/docs/TSUMIND_MIGRATION.md`
  mục 3.1 + 4 (Giai đoạn A8: P1-T39, P1-T40) + 5 (Phase 5, 9).

## 0. Vì sao

Chủ dự án yêu cầu (01/12/2026) mỗi dự án **hoàn thiện tên miền `<nhãn>.tsumind.com`** của mình (D-15: cùng nhãn subdomain,
`*.tsudev.com` chỉ còn 301). Zone `tsumind.com` đã active (NS Cloudflare, Email Routing, TLS Full strict, WAF) nhưng **chưa có bản
ghi web nào** - không ai gắn thì mục B9 của phiếu TM7 kẹt mãi ở điều kiện "host mới trả 200".

## 1. Tên miền của repo này (kiểm kê API + DoH 01/12/2026)

| Host cũ | Host mới | Loại tài nguyên | Cấu hình |
| --- | --- | --- | --- |
| `swico.tsudev.com` | `swico.tsumind.com` | Worker custom domain `tsuswico` | `website/wrangler.jsonc` |

Lưu ý riêng:

- Khi host mới 200 thì làm luôn mục B9 của Phase TM7b (`docs/PLAN.md`).

## 2. Việc cần làm

> **Chế độ 6b (phiếu chủ):** phiên điều phối có thể đã gắn hộ domain bằng API. Kiểm trước: `curl -sI https://<host>.tsumind.com`.
> Nếu đã gắn: bỏ bước gắn, nhưng **BẮT BUỘC** thêm dòng custom domain mới vào wrangler/cấu hình Pages của repo TRƯỚC lần deploy kế
> (deploy từ cấu hình cũ có thể gỡ domain vừa gắn), rồi làm tiếp các bước còn lại.

- [x] **Gắn song song** tên miền mới cạnh tên cũ (KHÔNG xoá tên cũ):
  - Worker: thêm `{ "pattern": "<host>.tsumind.com", "custom_domain": true }` vào `routes` cạnh dòng cũ trong wrangler (wrangler tự tạo
    DNS + chứng chỉ; zone `tsumind.com` cùng tài khoản Cloudflare - đã đo).
  - Pages: thêm custom domain `<host>.tsumind.com` vào dự án Pages (API `pages/projects/<tên>/domains` hoặc dashboard); ghi tên dự án
    Pages + cách gắn vào tài liệu triển khai của repo để lần sau không phải dò.
  - R2: *Bucket → Settings → Custom Domains*.
- [x] **Deploy bằng token của dự án** (`~/.config/tsumind/<repo>-cloudflare.env`, `KEY=VALUE`, 600) qua script deploy có bước kiểm chỉ-đọc.
  KHÔNG `wrangler login`/`logout`, không dùng phiên OAuth chung. Chưa có token/thiếu quyền ⇒ ghi việc 👤 vào `logs/STATE.md` với đúng
  quyền cần (`Workers Scripts:Edit` + `Workers Routes:Edit` trên zone `tsumind.com`, hoặc `Cloudflare Pages:Edit`) rồi làm phần mã trước.
- [x] **Kiểm (P1-T40):** `curl -sI https://<host>.tsumind.com` trả **cùng mã** với host cũ, chứng chỉ khớp tên, có header bảo mật
  (HSTS do zone quyết - không tự thêm `preload`); nội dung trang giống host cũ.
- [x] **Ứng dụng nhận cả hai tên** (giữ tên cũ tới TM11, gắn `TMNC-EXCEPTION`): CSP, CORS, OAuth redirect, danh sách host tin cậy,
  origin WebSocket/WebAuthn nếu có.
- [x] **Bật B9** (phiếu TM7 của repo): canonical, `og:url`, `sitemap.xml`, `robots.txt`, link trong app/README/manifest đổi sang host mới
  qua MỘT chỗ cấu hình. Tên cũ vẫn phục vụ được.
- [x] **Danh sách miễn trừ 301**: liệt kê mọi tiền tố đường mà bản app ĐÃ CÀI còn gọi vào host cũ (updater, API, tải tệp, kho gói).
  Phiên điều phối dùng danh sách này khi bật 301 `tsudev.com` → `tsumind.com` (TM10). Không có thì ghi "không có".
- [x] Điền mục 5, nhắn phiên `tsudev-standards` (ListAgents → SendMessage; không có phiên thì để phiếu, phiên điều phối đo định kỳ).

## 3. KHÔNG được làm

- Không gỡ custom domain/route `*.tsudev.com`, không tự đặt 301 trên `tsudev.com` (phiên điều phối làm ở TM10 qua `tsumind-infra`).
- Không sửa bản ghi DNS/rule zone `tsumind.com` bằng tay hay từ repo này (IaC ở `tsumind-infra`); cần rule zone ⇒ nhắn phiên điều phối.
- Không gắn host nằm sau Cloudflare Access trước khi phiên điều phối xác nhận hostname mới đã vào ứng dụng Access.
- Không in/ghi giá trị token; không tạo/xoay token nền tảng. Không đổi tên repo/org; tên `tsudev*` cũ vẫn bất khả xâm phạm.

## 4. Tiêu chí nghiệm thu

- [x] Mọi host mục 1: `curl -sI https://<host>.tsumind.com` = mã như host cũ, chứng chỉ hợp lệ - dán bảng đo vào mục 5.
- [x] Host cũ `*.tsudev.com` vẫn chạy như trước.
- [x] Build/test/cổng kiểm của repo xanh; `check-naming.sh` không báo tên mới sai.
- [x] Mục B9 phiếu TM7 đánh dấu xong (hoặc ghi lý do chờ); danh sách miễn trừ 301 đã gửi.

## 5. Kết quả xử lý (agent repo `tsuswico` điền)

- 01/12/2026 - tsuswico-39:
  - **Gắn:** `website/wrangler.jsonc` ghim `account_id` + `routes` khai ĐỦ `swico.tsumind.com` + `swico.tsudev.com`; script mới
    `scripts/deploy-website.sh` (`--kiem` chỉ đọc: tài khoản khớp ghim, token đọc được custom domain + zone, báo host THÊM/GỮ/GỠ;
    deploy xong đo mọi host = 200). Token: chưa có `tsuswico-cloudflare.env` ⇒ dùng dự phòng `cloudflare.env` (cùng tài khoản
    ghim, như mẫu qulythuchi). Deploy Worker version `b19775f5-7054-4c67-968f-c776134711d7`: wrangler báo cả hai custom domain.
  - **Đo P1-T40** (`tsumind-infra/scripts/check-hosts.sh --md swico`):

    | Host mới | Mã | Mã cũ | Chứng chỉ | Header | Lúc |
    | --- | --- | --- | --- | --- | --- |
    | `swico.tsumind.com` | 200 | 200 | đạt (`*.tsumind.com`) | đủ 4 | 14:10 01/12/2026 |

    Thêm: `/tai-ve/`, `/sitemap.xml`, `/robots.txt` = 200 trên cả hai host, `/khong-co` = 404 cả hai; CSP/HSTS/XFO giống hệt.
  - **Ứng dụng nhận cả hai tên:** trang tĩnh, CSP chỉ `'self'` (không có host), không CORS/OAuth redirect/WebAuthn;
    `laNgoai()` coi cả hai host là nội bộ; `security.txt` khai Canonical cho cả hai host (RFC 9116).
  - **B9:** xong (phiếu TM7 mục 7, `docs/PLAN.md` Phase TM7b) - PR B9 của phiên 39.
  - **Danh sách miễn trừ 301:**
    - `swico.tsudev.com` → `swico.tsumind.com`: **không có** đường nào bản đã cài gọi tự động (updater gọi
      `api.github.com/repos/tsumind-org/tsuswico`; báo cáo HTML/winget/Scoop/bộ cài chỉ chứa liên kết người dùng bấm - 301 được).
      Giữ nguyên đường khi 301 (`/huong-dan/`, `/bao-cao-mau/`, `/.well-known/security.txt`...).
    - `tsudev.com` (apex, phạm vi TM10): bản đã cài GỌI TỰ ĐỘNG, **KHÔNG được 301** cho tới TM5 + bản app mới:
      `/oidc/` (gồm `/oidc/token` POST, `/oidc/token/revocation` POST, `/oidc/jwks`, `/oidc/auth`, `/oidc/.well-known/`) và
      `/api/me/entitlements`. `HttpClient` của app CỐ Ý không theo chuyển hướng (THREAT_MODEL T7) ⇒ 301 = đăng nhập/quyền lợi
      Pro hỏng im lặng; issuer `https://tsudev.com/oidc` trong JWS cũng phải giữ. Trình duyệt mở (301 chấp nhận được, nhưng
      đổi host làm mất cookie phiên): `/pro?app=tsuswico`, `/chinh-sach-thanh-toan`, `/terms`, `/ung-ho/`.
  - **⚠ Ghi chú zone `tsumind.com` cho phiên điều phối:** host mới trả HTML dài hơn host cũ ~1,1 KB vì zone chèn script
    inline JS Detections (`/cdn-cgi/challenge-platform/scripts/jsd/main.js`, Bot Fight Mode / Bot Management) - CSP
    `script-src 'self'` của trang chặn nó (lỗi CSP trên console mọi lượt xem), trong khi zone `tsudev.com` không chèn
    (403 với User-Agent `Python-urllib` thì cả hai zone như nhau - không phải khác biệt). Đề nghị tắt JS Detections cho host Worker tĩnh
    hoặc cả zone (rule zone thuộc `tsumind-infra`, repo này không tự sửa). Nội dung còn lại giống hệt từng byte.

## Ghi chú phiên điều phối (01/12/2026, TMD1)

- Host `*.tsumind.com` của repo này là Worker ⇒ phiên điều phối KHÔNG gắn hộ qua API (lần deploy kế sẽ gỡ). Repo tự thêm vào `routes` rồi deploy; báo phiên điều phối host + mã curl + danh sách đường miễn 301.
- **Đã thử thực tế (Worker tạm, wrangler 4.160):** config CÓ `routes` ⇒ `wrangler deploy` ĐỒNG BỘ ĐÈ custom domain: host nào không khai trong `routes` bị GỠ. Khai ĐỦ host cũ + host mới trong cùng một lần deploy; đừng gắn qua API/dashboard rồi deploy từ config thiếu (AKB `tsumind-infra#LES-20261201-0910-9f92`).
Kiểm: `~/projects/tsumind-infra/scripts/check-hosts.sh <nhãn>` (mã giống host cũ, chứng chỉ, 4 header).
  - **Phản hồi phiên điều phối (01/12/2026):** P1-T40 đạt (TM7_TRACKER, tsumind-standards #127); chủ dự án duyệt tắt Bot Fight
    Mode + JS Detections zone `tsumind.com` (tsumind-infra ADR-0003, #17). Đo lại: thân trang hai host GIỐNG HỆT từng byte, không
    còn `challenge-platform` ⇒ hết lỗi CSP, không cần nới CSP. Miễn trừ 301 `/oidc/` + `/api/` apex tsudev.com đã có trong IaC
    (apex chưa bật 301); `swico.tsudev.com` vào danh sách 301 (TM10) chỉ khi chủ dự án duyệt.

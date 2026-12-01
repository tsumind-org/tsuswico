# PHIẾU BÀN GIAO - TM7: đổi tên TsuDEV → TsuMIND trong repo `tsuswico`

- **Mã phiếu**: 20261130-TM7-tsuswico
- **Từ**: phiên điều phối `tsudev-standards` (lane B `TM-B-phieu-repo`, phiếu gốc `20261130-TM7R`) - **Đến**: phiên agent của repo `tsuswico`
- **Thời điểm**: 02:41 30/11/2026
- **Trạng thái**: MỞ
- **Phiên bản phiếu**: 3 (30/11/2026, theo D-14..D-18; thay bản 1-2 cùng ngày)
- **Nhánh git**: tự tạo `chore/tm7-doi-ten-tsumind` từ `main` (một PR riêng, không trộn tính năng)

## 0. Vì sao

Chủ dự án 30/11/2026: đổi tên gọi TsuDEV → **TsuMIND** trên toàn bộ repo của hệ sinh thái, gồm tên hiển thị và tên
thư mục/tệp/hàm/biến/code theo đúng kiến trúc từng ngữ cảnh. Đây là Phase TM7 (`.standards/docs/PLAN.md`), làm ngay
(D-08). Nguồn quy tắc: `.standards/docs/NAMING_CONVENTION.md` (mục 3.4, 5, 8, 9, 13), `.standards/docs/TSUMIND_MIGRATION.md`
(mục 2.2, Phase 4). Ý "tsumind/TsuMIND/TSUMIND" của chủ dự án được hiểu theo bảng mục 2; chỗ quy ước ghi khác thì **quy ước
thắng**, ghi lý do vào PR.

Bản 2 (chủ dự án 30/11/2026, `TSUMIND_MIGRATION.md` mục 0.4-0.5): **đổi cả tên miền** (`*.tsudev.com` → `*.tsumind.com`,
cũ chỉ còn 301), **đổi cả định danh app/gói đã phát hành** (`com.tsudev.<x>` → `com.tsumind.<x>`, winget/Scoop/APT/Homebrew
theo cầu nối), **mọi tên `tsudev` thành `tsumind`** kể cả org `tsudev-org` → `tsumind-org` (D-18, đổi tên org do phiên điều phối
+ [OWNER] làm một lần cho cả hệ). Khoá ký, khoá updater, keystore: KHÔNG đổi. Agent repo
được ủy quyền tự chọn phương án chuyên nghiệp, không dừng hỏi lại (D-14), trừ HARD STOP bảo mật và việc [OWNER].

Phân loại repo: **sản phẩm**.

## 1. Việc cần làm

- [ ] **B0. Đồng bộ quy ước** lên bản có cổng kiểm tên đầy đủ: `./scripts/sync-standards.sh --ref v10.6.0` (chạy hai lượt;
      chưa có nhãn `v10.6.0` thì dùng `--ref main` và ghi lại để nâng nhãn sau). PR riêng nếu repo quen tách đồng bộ.
- [ ] **B1. Kiểm kê** (dán số vào PR):
      `NAMING_LEGACY=full .standards/scripts/check-naming.sh | tail -3` và theo nhóm:
      `git grep -I -i -c -E 'tsu ?dev' -- . ':!.standards/' | awk -F: '{print $1}' | sed -E 's|/.*||' | sort | uniq -c | sort -rn`.
      Số đo lúc phát phiếu ở mục 4.
- [ ] **B2. Lập `allowlist-legacy.txt`** ở gốc repo (mỗi dòng một biểu thức đầu dòng `<tệp>:`), chỉ cho phần giữ nguyên văn:
      `^logs/`, `^CHANGELOG.md:` (mục phát hành cũ), tài liệu lịch sử, và dòng trong danh sách KHÔNG ĐỔI (mục 3) không gắn được
      `TMNC-EXCEPTION`. Ngoại lệ tại chỗ: comment `TMNC-EXCEPTION: <lý do>` trên cùng dòng.
- [ ] **B3. Văn bản hiển thị** (UI, i18n, About, title bar, README, tài liệu, mô tả cửa hàng nháp): `TsuDEV` → `TsuMIND`;
      tên sản phẩm có `Tsu` viết liền (`Tsu Cwico` → `TsuCwico`). Câu tác giả/chủ sở hữu: "Nguyễn Trang Tình Sử (Tsu)" giữ nguyên. TMNC-EXCEPTION: trích dạng cũ để chỉ cách sửa.
- [ ] **B4. Định danh code** theo bảng mục 2 (lớp, hàm, biến, namespace, module, khoá cấu hình, khoá i18n, CSS,
      tên tệp/thư mục `tsudev*` thuộc repo). Đổi tên tệp bằng `git mv`. Khoá lưu trạng thái người dùng (localStorage,
      SharedPreferences, registry, tệp cấu hình): **đọc khoá cũ nếu khoá mới trống, ghi khoá mới** - không làm mất cài đặt.
- [ ] **B5. Tài sản thương hiệu**: thay logo/favicon/icon/OG TsuDEV bằng bộ TsuMIND trong `.standards/assets/brand/tsumind/`
      (sau B0) theo `.standards/docs/BRAND_ASSETS.md` mục 16; giữ màu nhấn riêng của sản phẩm (`tokens/products/<id>.json`).
- [ ] **B6. Đường dẫn máy cũ**: thay `/home/devtsuitstmy` bằng `$HOME`/đường dẫn tương đối khi chạm tới (symlink tương thích còn
      giữ; không sửa log lịch sử).
- [ ] **B7. CI**: thêm bước `NAMING_LEGACY=full NAMING_STRICT=1 .standards/scripts/check-naming.sh` vào workflow PR **sau khi**
      B3-B5 xong (cổng đỏ thường trực thì vô tác dụng).
- [ ] **B8. Định danh app/gói** (D-16, mục 0.5 của `TSUMIND_MIGRATION.md`): đổi `applicationId`/bundle ID/AppUserModelID/
      thư mục dữ liệu/registry/URL scheme/mutex/launchd label sang dạng TsuMIND; viết **bước chuyển dữ liệu lần chạy đầu**
      (đọc chỗ cũ nếu chỗ mới trống, không xoá chỗ cũ tới TM11) kèm test; giữ nguyên keystore/khoá ký/khoá updater.
      Nếu app đã có trên cửa hàng: ghi việc [OWNER] tạo listing mới vào `docs/PLAN.md`, không tự gỡ listing cũ.
- [ ] **B9. Tên miền** (D-15): gom mọi URL `tsudev.com` về **một chỗ cấu hình** (hằng/biến môi trường, P4-T01) rồi đổi sang
      `tsumind.com` (cùng nhãn subdomain; sản phẩm theo cột Website `NAMING_CONVENTION.md` mục 3.4). Bật dùng đích mới khi
      `curl -sI https://<host>.tsumind.com` trả `200`; trước đó để sẵn cấu hình, mặc định vẫn tên cũ. Email `@tsudev.com` →
      `@tsumind.com` khi TM10 báo xong. CSP/CORS/OAuth redirect: thêm tên mới, **giữ tên cũ** tới TM11.
- [ ] **B10. Updater + gói** (TM9): kênh cập nhật mới trên `*.tsumind.com`; **bản cầu nối** cuối của kênh/ID cũ cài bản ID mới;
      manifest gói mới theo mục 0.5 (winget ID mới, Scoop/Homebrew rename, APT/RPM gói chuyển tiếp).
- [ ] **B11. Org/repo GitHub** (D-18, `TSUMIND_MIGRATION.md` mục 0.6): repo này **không tự đổi tên org/repo** - phiên điều
      phối đổi tên org `tsudev-org` → `tsumind-org` (và repo `tsudev*` → `tsumind*`) một lần cho cả hệ rồi nhắn/ghi phiếu. Ngay khi
      có thông báo đó: `git remote set-url origin https://github.com/tsumind-org/<repo>.git`, thay mọi `github.com/tsudev-org`
      trong workflow, manifest, updater, README, badge; kiểm Pages/webhook/OIDC subject (`repo:tsumind-org/...`). Trước thông báo:
      chỉ gom các URL GitHub về một chỗ cấu hình để đổi một dòng. **TUYỆT ĐỐI không tạo lại repo tên cũ.**
- [ ] **B12. Phần chờ**: mục nào trong B8-B11 chưa mở khoá (mục 5) thì ghi vào `docs/PLAN.md` của repo dưới
      `## Phase TM7b - ...` kèm điều kiện mở khoá; làm ngay khi điều kiện đạt, không chờ phiếu mới.
- [x] **B13. Báo về**: ghi mục 7 phiếu này (PR, số dòng trước/sau, ngoại lệ, phần chờ); có phiên `tsudev-standards` đang chạy
      thì `SendMessage` một dòng; không thì phiên điều phối tự đo lại khi cập nhật `logs/TM7_TRACKER.md`.

## 2. Bảng ánh xạ cho repo này

| Ngữ cảnh | Cũ | Mới |
| --- | --- | --- |
| Hiển thị (UI, tài liệu, README, metadata hiển thị) | `TsuDEV`, `Tsu Dev`, `TSUDEV` (hiển thị) | `TsuMIND` |
| Sản phẩm hiển thị | `Tsu Swico` | `TsuSwico` |
| Kiểu/lớp/namespace (PascalCase) | `TsuDev*`, `TsuDEV*`, `Tsudev*` | `TsuMind*` (MIND là một từ thường: `TsuMindClient`) |
| Hàm/biến camelCase (TS/JS, Dart, Kotlin, Swift) | `tsuDev*`, `tsudev*` | `tsuMind*` |
| snake_case (Python, Rust, SQL, khoá cấu hình, sự kiện) | `tsudev_*`, `tsu_dev_*` | `tsu_mind_*` cho định danh code; `tsumind_*` cho khoá cấu hình/bảng/sự kiện (`NAMING_CONVENTION.md` mục 5) |
| Hằng / biến môi trường **không chứa secret** | `TSUDEV_*` | `TSUMIND_*` (hoặc tiền tố sản phẩm `TSUSWICO_`) |
| Tệp, thư mục, CSS, slug, khoá i18n | `tsudev-*`, `.tsudev-*`, `tsudev.*` | `tsumind-*`, `.tsumind-*`, `tsumind.*` |
| Gói Dart / npm | `tsudev_ui`, `@tsudev/*` | `tsumind_ui`, `@tsumind/*` |
| Reverse-DNS (cả đã phát hành, D-16) | `com.tsudev.<x>` | `com.tsumind.<x>` (chỉ thay đoạn `tsudev`) |
| Winget / Scoop / APT-RPM / Homebrew | `tsudev.<X>`, `tsudev-<sp>` | `tsumind.<TênChuẩn>`, slug sản phẩm (`tsucontact`) |
| Tên miền, email | `*.tsudev.com`, `@tsudev.com` | `*.tsumind.com`, `@tsumind.com` |
| Dữ liệu cục bộ, registry, mutex | `TsuDEV\<Sp>`, `tsudev.<khoá>` | `TsuMIND\<Sp>`, `tsumind.<khoá>` (có bước chuyển) |

## 3. KHÔNG ĐƯỢC ĐỔI / giữ song song

- **Khoá** (`MUST NOT`): keystore Android, chứng chỉ ký mã, khoá Ed25519/Velopack updater, khoá GPG kho gói, khoá JWKS. Agent không
  bao giờ tự xoay khoá ký phát hành.
- **Giữ song song tới TM11** (gắn `TMNC-EXCEPTION`): bản cầu nối ở ID/kênh cũ, tên miền cũ trong CORS/CSP/OAuth redirect, tệp
  nguồn gói cũ, đọc khoá dữ liệu cũ.
- **Tên repo bất khả xâm phạm**: không tạo/fork/đổi tên repo nào thành tên cũ (`tsudev-*`, `swico`...) ở `tsudev-org`,
  `tsudev-tsudev`, `tsumind-org`.
- **Hạ tầng đang chạy**: tên Worker/D1/KV/R2/Durable Object, Cloudflare Access team domain, tên DB - giữ (D-07); chỉ thêm custom
  domain/route mới. Biến môi trường production **chứa secret**: chỉ đổi tên khi có cơ chế đọc-cả-hai, ghi tên mới, phối hợp đợt
  xoay `~/xoay-secret`.
- **Biến của bộ quy ước** (`TSUDEV_STANDARDS_REF`, nội dung `.standards/`): đổi ở trung tâm.
- Tên do bên thứ ba quy định; trích dẫn nguyên văn (changelog cũ, log, issue); dòng upstream của repo fork (`.standards-upstream`).
- Không đọc, in hay đổi giá trị secret.

## 4. Riêng repo `tsuswico` (đo 02:41 30/11/2026, không tính `.standards/`)

- Số dòng khớp `tsu ?dev` (không phân biệt hoa/thường): **1443** (ngoài `.standards/`: mã ~530, cấu hình ~71, CI 23, tài liệu 354, tài sản/HTML/XML 76, log/CHANGELOG 389). `/home/devtsuitstmy`: 0.
- Biến/hằng `TSUDEV_*` thấy được: `TSUDEV_STANDARDS_REF`. `TSUDEV_STANDARDS_REF` thuộc bộ quy ước: giữ.
- Winget `tsudev.SWICO` → `tsumind.TsuSwico`; updater đang gọi `tsudev-tsudev/swico` (tên bất khả xâm phạm): kênh mới `swico.tsumind.com`, cầu nối B10.
- Namespace/module `tsudev.audit.core`, `tsudev.audit.windows`, sự kiện `tsudev.tsuswico.refresh`: đổi theo mục 2 (`TsuMind.Audit.Core`...; sự kiện `tsuswico.refresh`) nếu không phải định danh công khai.
- Khoá lưu `tsudev.page`, `tsudev.size`, `tsudev.q`, `tsudev.entitlements`: đọc cũ/ghi mới.

## 5. Phụ thuộc: làm ngay / chờ

| Phần | Trạng thái | Mở khoá khi |
| --- | --- | --- |
| B0-B8 (hiển thị, code, logo, CI, định danh app) | **làm ngay** | logo + token TsuMIND đã có từ `v10.2.0` |
| B9 bật URL `*.tsumind.com` | để sẵn cấu hình ngay; bật khi đích `200` | TM4 (zone, chờ [OWNER] cấp token Cloudflare mới) + TM6 (repo `tsudev`) |
| Đăng nhập `id.tsumind.com`, OAuth, issuer | chờ | TM5 (repo `tsudev`) |
| B10 updater, gói, cầu nối | làm sau B8 + B9 | kênh `*.tsumind.com` phục vụ được |
| B11 đổi URL GitHub sang `tsumind-org` | chờ | phiên điều phối báo đã đổi tên org (D-18 bước 2-3) |
| Email `@tsumind.com` | chờ | TM10 |

## 6. Tiêu chí nghiệm thu

- [ ] Build + test + lint của repo xanh; không đổi hành vi (trừ chuỗi hiển thị), cài đặt người dùng cũ vẫn đọc được.
- [ ] `NAMING_LEGACY=full NAMING_STRICT=1 .standards/scripts/check-naming.sh` thoát 0 (mọi dòng còn lại nằm trong
      `allowlist-legacy.txt` hoặc có `TMNC-EXCEPTION`); `./scripts/check-standards.sh` + `sync-standards.sh --check` đạt.
- [ ] Ảnh chụp UI/OG image/favicon hiện logo và chữ TsuMIND (đính kèm PR nếu repo có giao diện).
- [ ] Một PR riêng `chore(brand): đổi tên TsuDEV → TsuMIND (TM7)`, mô tả: ánh xạ đã áp, số dòng trước/sau, ngoại lệ, phần chờ.
- [ ] Định danh app/gói mới đã áp (B8), bước chuyển dữ liệu có test; khoá ký/updater không đổi (so `git diff` keystore/khoá công khai = rỗng).
- [ ] Không còn URL `tsudev.com` rải rác: chỉ một chỗ cấu hình (B9) + ngoại lệ song song có `TMNC-EXCEPTION`.
- [ ] Mục 7 phiếu này đã điền; `docs/PLAN.md` có Phase TM7b cho phần chờ (B9-B11 nếu chưa mở khoá).

## 7. Kết quả xử lý (agent repo `tsuswico` điền)

- 30/11/2026 - tsuswico-10 (nhận lại từ điều phối projects-40): **B11 XONG** - PR #90 merge `128ad2d`, CI 10/10 xanh.
  - URL `tsudev-org` → `tsumind-org` (workflow release cosign/attest, `uses: tsumind-org/.github/...@8a393eb` giữ SHA, updater
    `api.github.com/repos/tsumind-org/tsuswico`, README, ISSUE_TEMPLATE). Bộ quy ước v5.0.0 → **v10.7.0** (mồi
    `sync-standards.sh` từ v10.7.0).
  - Nhảy quy ước kéo theo PRODUCT_POLICY v2.0.0 (PRO3): gỡ thông báo 7.3 `ProNotice`, câu chữ 7.5/7.6 mới, token
    `text-muted`/`bg-base` mới (báo cáo mẫu sinh lại; `check-theme.mjs` đọc màu từ token). 340 test PASS.
  - Còn `tsudev-org` có chủ đích: ADR lịch sử, `docs/STATE.md` lịch sử, hướng dẫn kiểm bản cũ `v26.11.2001/2201`
    (TMNC-EXCEPTION, regexp neo thẻ + BẮT BUỘC đối chiếu SHA256SUMS từ `tsumind-org` - PR docs kế).
  - Đo: `tsu ?dev` ngoài `.standards/` 1363 dòng; `check-naming` full 1460. B0-B10, B12 còn lại: `docs/PLAN.md` Phase TM7/TM7b.
- 01/12/2026 - tsuswico-35: **B0-B8 (trừ B9/B10) + B7 XONG** - mỗi mốc một PR, CI 10/10 xanh rồi squash merge.
  - #92 B0-B2 `allowlist-legacy.txt` (BRE; lịch sử, tên bất khả xâm phạm, phần chờ TM7b TẠM).
  - #94 B4 `Tsudev.Audit.*` → `TsuMind.Audit.*` (`git mv` sln/csproj), tên tệp kết quả `tsumind-*` (`.gitignore` giữ mẫu cũ),
    CSP hash báo cáo mẫu sinh lại. Giữ có chủ đích (TMNC-EXCEPTION): entropy DPAPI refresh token, scope `tsudev.entitlements` (TM5).
  - #95 B3/B5 hiển thị TsuMIND / TsuSwico (bộ cài `[InstallDelete]` lối tắt tên cũ, trường JSON `tool`), chân trang
    "Thuộc hệ sinh thái TsuMIND (trước đây là TsuDEV)" + logo ngang tối/sáng, biểu tượng báo cáo `logo-tsumind-56.png`.
  - #96 B8 `%LOCALAPPDATA%\TsuMIND\TsuSwico`: lần đầu dùng tài khoản CHÉP từng tệp app từ chỗ cũ (tệp tiến trình cho lần
    dở dang, không ghi đè, không trộn với dữ liệu bản mới), đánh dấu `DA-CHUYEN-SANG-TSUMIND.txt`, giữ chỗ cũ tới TM11;
    `logout` xoá cả hai; không tạo gì khi không có chỗ cũ (hạng C). `app.manifest` → `TsuMind.TsuSwico`. 351 test; CI
    Windows kiểm thật. **Khoá ký/updater/AppId không đổi.**
  - #97 B7 `NAMING_LEGACY=full NAMING_STRICT=1 check-naming.sh` trong workflow quy ước (chặn).
  - Đo `check-naming` full: **1518 → 663 (allowlist) → 236 (B4) → 24 (B3/B5) → 0 (B8)**.
  - Ngoại lệ TẠM chờ `.standards` đổi: `TsuDEV Pro` (PRODUCT_POLICY 7.5/7.6), `tài khoản TsuDEV` (AUTH_AND_ACCOUNT), câu định vị
    3.7.3 "Ứng dụng TsuDEV miễn phí" (PRO3 #93), `tsudev-theme` (ECOSYSTEM_IDENTITY).
  - Phần chờ (Phase TM7b `docs/PLAN.md`): B9 `*.tsumind.com`, B10 updater/winget `tsumind.TsuSwico`/Scoop, email, `id.tsumind.com`.
- 01/12/2026 - tsuswico-39: **B9 XONG + email XONG** (phiếu TMD1 mục 5). `swico.tsumind.com` 200 (Worker custom domain, host cũ
  giữ song song), một chỗ cấu hình: `src/TsuMind.Audit.Core/Domains.cs` + `website/src/lib/ten-mien.mjs`; canonical/og:url/
  sitemap/robots/security.txt, link báo cáo/README/bộ cài/winget template/brand sang host mới. Giữ có chủ đích (TMNC-EXCEPTION):
  tên miền gốc `tsudev.com` cho IdP/Pro (PRODUCT_POLICY 7.4, chờ TM5) và hệ sinh thái (ECOSYSTEM_IDENTITY 4.4, chờ TM10);
  `pkg.tsudev.com` (chưa có `pkg.tsumind.com`). Allowlist siết: chỉ cho qua tên miền gốc. Email: không còn địa chỉ `@tsudev.com`
  trong mã/tài liệu hiện hành. Còn chờ: B10, `id.tsumind.com` (TM5).

---

## 8. THÔNG BÁO B11 - org đã đổi tên (30/11/2026)

Phiên điều phối (`tsudev-standards`, nay `tsumind-standards`) đã làm bước 2-3 mục 0.6: org `tsudev-org` → `tsumind-org`;
repo `tsudev` → `tsumind`, `tsudev-standards` → `tsumind-standards`, `tsudev-ui-flutter` → `tsumind-ui-flutter`,
`TsuGameLabs/tsudev-*` → `tsumind-*`. Bảo mật trước/sau: không lệch. URL cũ còn chuyển hướng tới bước 5. **B11 mở khoá - làm ngay:**

- [x] `git remote` trên máy đã đổi: `https://github.com/tsumind-org/tsuswico.git`
- [x] Sửa 93 dòng còn `tsudev-org/` hoặc `TsuGameLabs/tsudev-` (ngoài `logs/`, `.standards/`, CHANGELOG):
      `git grep -nE 'github\.com/tsudev-org|tsudev-org/|TsuGameLabs/tsudev-' -- . ':!logs/' ':!.standards/'`
- [x] **Ưu tiên - 8 dòng GÃY thật** (chuyển hướng không cứu; bản phát hành kế sẽ đỏ/sai):
      - `.github/workflows/release.yml:300:              --certificate-identity-regexp '^https://github.com/tsudev-org/tsuswico/\.github/workflows/release\.yml@' \`
      - `.github/workflows/release.yml:302:            gh attestation verify tsuswico_${{ steps.ver.outputs.version }}_windows-x64-setup.exe -R tsudev-org/tsuswico`
      - `.github/workflows/release.yml:324:    uses: tsudev-org/.github/.github/workflows/virustotal.yml@8a393ebd89349300637c8c57e89c12492b174e4d`
      - `README.en.md:51:  --certificate-identity-regexp '^https://github.com/tsudev-org/tsuswico/\.github/workflows/release\.yml@' \`
      - `README.en.md:54:gh attestation verify tsuswico_<version>_windows-x64-setup.exe -R tsudev-org/tsuswico`
      - `README.md:84:  --certificate-identity-regexp '^https://github.com/tsudev-org/tsuswico/\.github/workflows/release\.yml@' \`
      - `README.md:87:gh attestation verify tsuswico_<phiên-bản>_windows-x64-setup.exe -R tsudev-org/tsuswico`
      - `docs/store/antivirus.md:24:- **Nguồn:** https://github.com/tsudev-org/tsuswico/releases/tag/v26.11.2201 (commit `c4307d9`); chứng thực: `gh attestation verify <`
      `certificate-identity-regexp`/`--repo`: đổi sang `tsumind-org` cho bản MỚI; tài liệu kiểm bản CŨ giữ tên cũ.
      `uses: tsudev-org/.github/...@<SHA>` → `uses: tsumind-org/.github/...@<SHA>` (giữ nguyên SHA).
- [x] Nâng bộ quy ước: `./scripts/sync-standards.sh --ref v10.7.0` (mặc định mới `tsumind-org/tsumind-standards`).
- [x] Tên repo cũ BẤT KHẢ XÂM PHẠM (`~/.claude/CLAUDE.md`); KHÔNG tạo lại.
- [x] Xong: ghi mục 7, PR xanh. Bước 5 (tạo org trống `tsudev-org`) chỉ làm khi mọi repo về 0 dòng.

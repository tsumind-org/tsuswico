# PLAN - Kế hoạch tái cấu trúc toàn diện

**Trạng thái:** ⬜ chưa làm · 🔄 đang làm · ✅ xong · ⛔ chờ người dùng · ⏭️ đã dời

> **Bản v2** - viết lại ngày 18/08/2026 sau khi đối chiếu với artifact
> "Kế hoạch tái cấu trúc toàn diện - Tsu Swico". Xem `docs/DECISIONS.md`
> để biết vì sao phạm vi và thứ tự đổi so với bản v1.

---

## Nguyên tắc dẫn đường

1. **Khôi phục khả năng build trước, tối ưu sau.** Không có ý nghĩa gì khi bàn
   installer hay chữ ký số cho một solution chưa biên dịch được.
2. **Giữ nguyên kiến trúc Ports & Adapters.** Đây là điểm mạnh thật sự của bản
   thiết kế gốc: nó cho phép unit-test toàn bộ nghiệp vụ trên Linux.
3. **Một nguồn sự thật cho version** - `Directory.Build.props`, chảy xuống exe,
   installer và winget manifest.
4. **Kiểm chứng thực tế trước khi đầu tư vào đóng gói.** Đóng gói và ký số một
   chương trình chưa ai biết chạy đúng hay không là đầu tư có thể phải làm lại.
5. **Tài liệu phải phản ánh sự thật.** README cũ mô tả thứ không tồn tại - đó là
   dạng nợ kỹ thuật nguy hiểm nhất vì nó khiến người đọc tin nhầm.

---

## Phase 0 - Hạ tầng nối tiếp phiên ✅

- ✅ `docs/STATE.md`, `docs/CONTINUITY.md`, `docs/PLAN.md`, `docs/journal/`
- ✅ `docs/DECISIONS.md` - đối chiếu artifact, ghi các quyết định đã chốt

## Phase 1 - Khôi phục khả năng build ✅

- ✅ `git init` + `.gitignore` + commit snapshot làm điểm lùi
- ✅ Tái cấu trúc `src/` + `tests/` đúng như csproj đang trỏ tới
- ✅ `Tsudev.Audit.Core.csproj`, `unittests.csproj`, `.sln`, `Directory.Build.props`
- ✅ Cứu `tests/unittests/Program.cs`, xoá cây `mnt/`
- ⏭️ Tách file gộp nhiều class thành file riêng → **Phase 5** (chỉnh trang, không chặn)

## Phase 2 - Viết mới lớp Rendering ✅

- ✅ `HtmlReportRenderer` - escape tập trung tại `E()` chống HTML injection
- ✅ `XlsxWriter` - tự ghi OOXML, không thêm phụ thuộc NuGet
- ✅ `DashboardBuilder` - quét đệ quy không giới hạn độ sâu
- ✅ **`64 PASS, 0 FAIL`** - khớp đúng con số README tuyên bố
- ✅ `dotnet publish -r win-x64` từ Linux → `swico.exe` **34 MB**

## Phase 3 - Danh tính, pháp lý, đóng gói, CI/CD ✅

- ✅ Chốt tên: **`Tsu Swico`**, assembly `swico.exe`, winget `tsudev.SWICO`
- ✅ `LICENSE` (Apache-2.0), `NOTICE`, `THIRD-PARTY-NOTICES.md`
- ✅ `EULA.txt` - mục 3 nói rõ báo cáo **không phải kết luận pháp lý**
- ✅ `PRIVACY.md` - công cụ không kết nối mạng, không gửi dữ liệu đi đâu
- ✅ `packaging/innosetup/swico.iss` - song ngữ, `/VERYSILENT`, tuỳ chọn PATH
- ✅ `packaging/winget/` - 3 manifest schema 1.6
- ✅ `.github/workflows/ci.yml` + `release.yml`
- ✅ `docs/SIGNING.md`, `README.md` viết lại, `CHANGELOG.md`

## Phase 3b - Kho mã trên GitHub ✅

- ✅ Repo `github.com/tsudev-tsudev/swico` - **private**, 9 commit
- ✅ Trỏ toàn bộ URL điền tạm về kho thật (19 lần, 8 file)
- ✅ **CI xanh cả hai job**, gồm smoke test trên Windows runner
- ✅ Chuyển sang **public** - đo 01/12/2026: `tsumind-org/tsuswico` visibility PUBLIC

## Phase 5a - Tách luật phát hiện ✅

**Đây là điều kiện để chuyển repo sang công khai**, nên làm sớm hơn phần còn
lại của Phase 5.

- ✅ `Core/Rules/detection-rules.json` - luật dạng dữ liệu có phiên bản
- ✅ `Core/Rules/DetectionRuleSet.cs` - nạp, kiểm tra, quay về mặc định an toàn
- ✅ Thứ tự ưu tiên `--rules` → file cạnh exe → bộ luật đóng kèm
- ✅ Trường `DetectionRulesVersion` trong báo cáo để truy ngược
- ✅ 10 test mới → **64 PASS, 0 FAIL**
- ✅ `docs/DETECTION-RULES.md`

## Phase 4 - Kiểm chứng trên Windows thật ✅

**Đã xong một phần:** người dùng chạy `swico.exe` trên Windows thật và **nhận
được báo cáo HTML**. Đây là lần đầu `WindowsAdapters.cs` thực thi - và nó qua
được. CI cũng chạy `--help` thành công trên Windows runner.

**Còn lại - chính là những mục quan trọng nhất:**

**Hạng mục rủi ro cao nhất của cả dự án.** Người dùng đã xác nhận có máy Windows
và tự chạy thử được. Kịch bản đầy đủ: `docs/WINDOWS-VERIFICATION.md`.

- ✅ A4: `--help` chạy được (xác nhận qua CI Windows runner)
- ✅ C1/C2: sinh được báo cáo HTML, mở xem được
- ⛔ A3: hộp thoại UAC có hiện đúng không
- ⛔ B: **xác nhận tên thuộc tính WMI** - `MSFT_MpComputerStatus`,
  `MSFT_MpThreatDetection` (trường `ThreatName`), `MSFT_ScheduledTask`
- ⛔ C: kết quả đầu ra - **C3: mở `.xlsx` bằng Excel thật** là mục quan trọng nhất
- ⛔ D: đối chiếu với bộ PowerShell cũ (bài kiểm tra hồi quy thật sự duy nhất)
- ⛔ E: ma trận ≥3 máy khác cấu hình
- ⛔ F: kiểm tra installer (cài, gỡ, cài đè, `/VERYSILENT`)
- ⛔ G: kiểm tra phần mềm diệt virus + nộp VirusTotal

## Phase 5b - Chuẩn hoá chất lượng mã còn lại ✅

Làm khi đã có kết quả từ Phase 4 - sửa theo dữ liệu thật, không theo phỏng đoán.

- ✅ Dọn sạch 27 cảnh báo CA - trong đó CA1305 ở `FileNaming` là **lỗi thật**
- ✅ `.editorconfig` + bật `TreatWarningsAsErrors`
- ✅ Chuyển bộ test tự chế sang **xUnit** (S006, `docs/STATE.md` mục 3.5-1) - báo lỗi tử tế, chạy song song
      (nay đã 197 ca trong MỘT file top-level statements - quá nhiều)
- ✅ Tách file gộp nhiều class thành file riêng (16/11/2026: 2 tệp gộp → 12 tệp, mỗi tệp một kiểu)
- ✅ Logging có cấu trúc (#45, `--log-file` JSON Lines)
- ✅ Thêm `--version` và `--rules`; sửa `--help` còn sót tên cũ
- ✅ `--json-only` (#37, 20/11/2026)
- ⚠️ **NativeAOT - cân nhắc lại, rủi ro cao.** Cắt tỉa đã được thử và **PHẢI BỎ**
      vì làm mất dữ liệu WMI âm thầm; NativeAOT gần như chắc chắn hỏng cùng lý do
      (WMI qua COM + phản chiếu). Nếu thử, **bắt buộc** dùng cách đối chiếu hai
      bản trên cùng một máy trong `ci.yml` - xem `docs/STATE.md` mục 4.1
- ✅ Tối ưu hiệu năng đã làm: bỏ nén trong single-file + ReadyToRun →
      file setup 29,8 → **24,9 MB** (giảm 16,4%), bỏ giải nén runtime lúc khởi động

## Phase 6a - Kiểm chứng quy trình phát hành ✅

Chạy thật `release.yml` trên runner Windows, ba lần, sửa từng lỗi lộ ra:

- ✅ **Inno Setup biên dịch được** - trước đó kịch bản có 4 lỗi *dừng hẳn*:
  thiếu `swico.ico`; `Vietnamese.isl` không có trong bản cài mặc định;
  `x64compatible` chỉ có từ 6.3; `InfoAfterFile` trỏ tới `.md`
- ✅ SBOM CycloneDX - ban 6 đổi tham số (`-f`→`-fn`, `-j`→`-F Json`), đã ghim `6.2.0`
- ✅ `tag_name` phải chỉ rõ, nếu không `workflow_dispatch` sẽ hỏng
- ✅ Bản nháp `v3.0.0` với đủ 5 tệp: exe, setup, portable zip, SBOM, checksum

## Phase 6b - Phát hành ✅ (chưa ký số)

- ✅ `v26.8.18` phát hành chính thức (18/08/2026)
- ✅ `v26.8.18.2` phát hành chính thức - thêm tự cập nhật, favicon, tối ưu hiệu năng
- ✅ Tự động cập nhật bắt buộc (`docs/UPDATES.md`)
- ✅ Bộ favicon đầy đủ sinh từ logo
- ✅ PR winget đã nộp: **microsoft/winget-pkgs#419878**
- ✅ Đường cài winget dùng được ngay: `packaging/tools/winget-local-install.ps1`

## Phase 6c - Quy ước đặt tên phiên bản ✅

Làm ở phiên S003. Điểm mấu chốt: quy ước **được thực thi bằng mã**, không phải
được nhắc trong tài liệu - vì một quy ước chỉ nằm trong văn bản là một quy ước
sẽ bị quên.

- ✅ `docs/VERSIONING.md` - dạng chuẩn `tsudev-swico-vYY.M.D[.N]`, ba điều bị
      cấm kèm lý do, số hiệu đi tới đâu, quy trình phát hành
- ✅ `Core/Updates/ReleaseName.cs` - `Validate/For/TagFor/OrdinalOfDay/NextSameDay`
- ✅ Sửa lỗi thật trong `VersionNumber.TryParse`: không đọc được tên phát hành
      đầy đủ (dấu `-` bị bước cắt hậu tố cắt nhầm), và hỏng **im lặng**
- ✅ `release.yml` - bước chặn gọi thẳng `ReleaseName.Validate`; kiểm tag khớp
      `Directory.Build.props`; tên bản phát hành dùng tên đầy đủ
- ✅ `ci.yml` - kiểm `VersionPrefix` ở mỗi PR
- ✅ 25 test mới → 197 → **224 PASS, 0 FAIL**
- ✅ Sửa `docs/UPDATES.md` (mô tả sai `.1` là bản thứ hai) và tuyên bố SemVer
      sai trong `CHANGELOG.md`

## Phase 6d - Gỡ vòng lặp cập nhật của bản portable ✅

Làm ở phiên S003, sau khi rà lại chức năng cập nhật đã phát hành.

- ✅ `InstallKind`, `ReleaseInfo.PortableUrl`, `UpdateCheckResult.CanSelfInstall`
- ✅ `UpdateChecker.Check(version, kind)` - bản portable **vẫn chặn**, chỉ không tự cài
- ✅ `GitHubReleaseParser` nhận ra `swico-portable-*.zip`
- ✅ `InstallKindDetector` - nhận biết qua `unins000.exe`; không chắc thì mặc
      định **portable** (chiều đoán sai rẻ hơn)
- ✅ Mọi nhánh "phải cập nhật" đều in mã thoát 30 (trước đó 3/4 nhánh thoát lặng lẽ)
- ✅ 10 test mới → 224 → **234 PASS, 0 FAIL**
- ⛔ Giả định "Inno Setup luôn đặt `unins000.exe` cạnh ứng dụng" **chưa kiểm
      chứng trên Windows thật** - `docs/STATE.md` mục 3.2

## Phase 6e - Áp bộ quy ước hệ sinh thái + đổi quy ước đặt tên ✅

Làm ở phiên S004 (20/08/2026).

- ✅ Áp `tsudev-conventions` v1.0.0: `AGENTS.md`, `docs/DESIGN_SYSTEM.md`,
      `docs/PROJECT_STRUCTURE.md`, `docs/ARCHITECTURE.md`, `tokens/`, `logs/`
- ✅ `.gitignore` **hợp nhất** (giữ `tsudev-bao-cao-ra-quet-*/` - dữ liệu audit thật)
- ✅ **D-S004-1** - đổi quy ước đặt tên sang `YY.M.DDNN`:
      `26.8.19` → `26.8.1901`, `swico-setup-*.exe` → `tsuswico_*_x64-setup.exe`
- ✅ `VersionNumber` đọc **cả hai dạng**, `26.8.18` ≡ `26.8.1801`
- ✅ `GitHubReleaseParser` nhận **cả hai dạng tên tệp** đính kèm
- ✅ Đo thật: MSBuild giữ `26.9.0901` ở `AssemblyInformationalVersion` nhưng
      chuẩn hoá `AssemblyVersion` thành `26.9.901` - bộ đọc chấp nhận cả hai
- ✅ 30 test mới → 234 → **264 PASS, 0 FAIL**, gồm ca quét **cả tháng** 124 số hiệu
- ⛔ **Chưa kiểm được:** Inno Setup có nuốt `VersionInfoVersion=26.9.0901`
      (ngày một chữ số) không - `docs/STATE.md` mục 3.2
- ⛔ **Giới hạn không sửa được bằng mã:** `26.8.18`/`26.8.18.2` đã cài trên máy
      người dùng không đọc được số hiệu dạng mới - `docs/STATE.md` mục 4.7

## Phase TM7 - Đổi tên TsuDEV → TsuMIND (phiếu `logs/handover/20261130-TM7_*`) ✅ 01/12/2026

Tiêu chí nghiệm thu: phiếu TM7 mục 6. Mỗi mốc một PR riêng, CI xanh.

- [x] B11 URL GitHub `tsumind-org` + bộ quy ước v10.7.0 (#90, 30/11/2026; kèm PRO3 phần 7.3/7.5/7.6 + token mới)
- [x] B0-B2 kiểm kê + `allowlist-legacy.txt` (#92; `check-naming` full 1518 → 663)
- [x] B3 văn bản hiển thị TsuDEV → TsuMIND, `Tsu Swico` → `TsuSwico` (#95; "TsuDEV Pro"/"tài khoản TsuDEV" giữ theo quy ước - allowlist TẠM)
- [x] B4 định danh code (`Tsudev.Audit.*` → `TsuMind.Audit.*`, sln/csproj bằng `git mv`) (#94; entropy DPAPI + scope OAuth giữ, TMNC-EXCEPTION)
- [x] B5 tài sản thương hiệu TsuMIND (#95; chân trang "Thuộc hệ sinh thái TsuMIND", logo báo cáo)
- [x] B8 thư mục dữ liệu `%LOCALAPPDATA%\tsudev\tsuswico` → `TsuMIND\TsuSwico` + bước chuyển lần chạy đầu + test (#96; CI Windows kiểm thật)
- [x] B7 CI `NAMING_STRICT=1` (#97; `check-naming` full = 0)

## Phase TM7b - Phần chờ của TM7

- [x] B9 URL `*.tsumind.com` một chỗ cấu hình ✅ 01/12/2026 (phiên 39): Worker nhận `swico.tsumind.com` + `swico.tsudev.com`
      (`scripts/deploy-website.sh`, token dự án, P1-T40 đạt); một chỗ: `Domains.cs` + `website/src/lib/ten-mien.mjs`. Tên
      miền gốc `tsudev.com` còn lại có chủ đích: IdP/Pro (PRODUCT_POLICY 7.4, chờ TM5), hệ sinh thái (ECOSYSTEM_IDENTITY 4.4, chờ TM10)
- [x] B10 updater/kênh mới + winget `tsumind.TsuSwico` + Scoop rename ✅ 01/12/2026 (phiên 40, ADR-0004): kênh cập nhật
      GIỮ GitHub Releases `tsumind-org/tsuswico` (không thêm feed `*.tsumind.com` khi SHA256SUMS chưa ký - thêm điểm tin
      cậy không thêm xác minh), không cần bản cầu nối riêng (AppId giữ, chuyển hướng GitHub); mẫu winget sang
      `tsumind.TsuSwico` (`manifests/t/tsumind/TsuSwico/`); Scoop slug `tsuswico` đã đúng - URL `tsumind-org` trong bucket
      giao phiếu `scoop-bucket/logs/handover/20261201-B10S_*`. Ngoài repo, gắn với bản phát hành kế (👤 duyệt): nộp
      `tsumind.TsuSwico` lên winget-pkgs; gộp xong thì đổi lệnh `tsudev.SWICO` ở README/website/release.yml
- [x] Email `@tsumind.com` ✅ 01/12/2026: mã/tài liệu hiện hành không có địa chỉ `@tsudev.com` (chỉ nhật ký lịch sử); thư
      hệ thống gửi từ `no-reply@tsumind.com` ở backend tsudev (phiên 38)
- [x] ~~Đăng nhập `id.tsumind.com` - khi TM5 xong~~ ❌ BỎ 12/12/2026: lỗi thời - không còn tài khoản/đăng nhập (ADR-0008
      bộ quy ước "dữ liệu tuyệt đối ở thiết bị") và Pro đã gỡ (ADR-0030, phiếu `HD-0099`); gỡ `swico login|logout|account`
      thuộc việc của phiếu HD-0099

## Phase LG5 - Logo chú cú TsuSwico (chủ dự án giao 12/12/2026) ✅

- [x] Ảnh thô `logo-tsuswico.png` → `assets/brand/source/raw/` (bất biến, SHA-256 ghim)
- [x] `tools/brand/prepare_source.py`: Real-ESRGAN x4 (trọng số kiểm SHA-256) + tách chú cú khỏi ô nền/khung/sóng/✦ +
      khử pha trộn ⇒ master `source/logo-tsuswico.png` 1024 trong suốt, lề 6% (BRAND_ASSETS 15.1)
- [x] `website/scripts/brand-assets.mjs`: bỏ 3 chế độ cũ (ô nền/vector/xoá nền trắng), một nguồn trong suốt; logo web
      AVIF/WebP/PNG 36-512; `.ico`/favicon trong suốt; maskable/apple-touch thu vừa vùng an toàn ĐO BẰNG MÁY (15.2 điểm 3)
- [x] Header website `<picture>` 1x/2x/3x; bỏ `favicon.svg` + SVG logo cũ
- [x] Nghiệm thu: `check-logo-nen.py` (bản bộ quy ước 13.88) 0 vi phạm; `brand-assets --check` khớp 47 tệp; 351 test PASS;
      ảnh chụp `docs/brand/anh-chup/` (đầu trang 390/1280 Sáng/Tối, bảng icon 16-256, maskable, apple-touch, og-image)
- [ ] 👤 Ảnh chụp icon `swico.exe` + bộ cài trên Windows thật (cần bản dựng Windows - kèm lần phát hành kế)
- [x] Bước CI `check-logo-nen.py` - làm ở Phase SQ1 (bước "Cổng logo" trong `standards.yml`)

## Phase SQ1 - Đồng bộ bộ quy ước 10.7.0 → 13.87.0 (12/12/2026) ✅ (#121)

- [x] Commit 41 phiếu `logs/handover/` đang nằm ngoài git (nhánh riêng)
- [x] `./scripts/sync-standards.sh --ref v13.87.0`; ghi lại tệp `.standards/` mất/đổi ảnh hưởng repo
- [x] Sửa mọi chỗ nạp tệp đã biến mất khỏi `.standards/` (`tokens/pro-themes.*`, `assets/badges/`, `templates/tsulic/`) -
      phần thuộc Pro để GP1 gỡ hẳn, ở đây chỉ để build/cổng không gãy
- [x] Cổng `scripts/check-standards.sh` + các cổng mới của bộ quy ước chạy cục bộ; sửa hoặc ghi miễn trừ có lý do
- [x] Thêm bước CI `check-logo-nen.py` (mục còn lại của LG5; HD-0120, HD-0156)
- [x] Build + toàn bộ test PASS (350; gỡ 1 test đối chiếu điều khoản 7.5 vì PRODUCT_POLICY v7 đã bỏ mục này); PR, CI xanh, gộp theo ADR-0005
- Ghi chú: `check-standards.sh` đạt (0 vi phạm, 14 lưu ý). Lưu ý có hạn 23/12/2026: `swico.iss` (cài theo người dùng `{userpf}\TsuMIND`, lowest), `app-integrity.json`, `network-egress.json`, `check-install-update.sh` trong release.yml, mục `## Phase RI1 - Khai báo đường mạng + chặn ở ngoại lệ cài đặt (hạn 23/12/2026) - ⏸ chờ ngoại lệ

- [x] `network-egress.json` (cổng `check-network-egress.sh` đạt); mục `## Kế hoạch huy hiệu`; `docs/ARCHITECTURE.md` ghi ngoại lệ cài đặt
- [x] Rà độc lập opus: cài theo người dùng + `requireAdministrator` = leo thang quyền ⇒ KHÔNG làm (12.4); giữ cài theo máy
- [x] Ngoại lệ có ở bộ quy ước (INSTALL_LOCATIONS 1A); đã thêm `app-integrity.json` và cổng trong release.yml 24/12/2026. Việc gốc: phiếu `XD` xin ngoại lệ INSTALL_LOCATIONS cho công cụ bắt buộc quyền quản trị (phiếu `XD-0059`); có ngoại lệ ⇒ thêm `app-integrity.json` (`install_scope` theo ngoại lệ) + bước `check-install-update.sh` trong release.yml
- Phương án dự phòng nếu bị từ chối: tách lõi quét thành tiến trình quản trị riêng ký/đặt ở Program Files, lớp ngoài theo người dùng - cần ADR + chủ dự án duyệt.

## Phase RI2 - Cập nhật một chạm có chữ ký (APP_INTEGRITY 2.7 + 2.7.1) - 👤 chờ khoá updater

- [x] Gỡ lối bỏ qua `--no-update-check` (HD-0261): vẫn nhận tham số để kịch bản triển khai cũ không lỗi, nhưng có bản mới thì vẫn chặn; máy không có mạng vốn đã quét bình thường
- [ ] Cùng lượt phát hành bản kế: sửa câu `--no-update-check` ở website (`index.astro`, `tai-ve.astro`, `huong-dan/trien-khai.astro`), vì bản 26.11.2201 đang tải vẫn tắt được
- [ ] 👤 Chủ dự án tạo khoá updater Ed25519 riêng sản phẩm bằng `tao-khoa-cap-nhat.sh` (Environment `release` đã tạo 24/12/2026; app tạm không tự cập nhật nên việc này không chặn PR), đưa khoá công khai để ghim; agent KHÔNG tạo/xoay khoá ký
- [ ] Mô tả gói `.json` + `.sig` do release.yml sinh/ký; app kiểm theo mục 2.7.1 (fail-closed khi khoá ghim rỗng); cài ngầm `/VERYSILENT` không UAC, tự mở lại
- [ ] Test 6 ca (a-f) `update_gate.silent_test`; đổi `silent_update` thành `true`
- [x] `version_raise`: đã có bí mật riêng (HD-0267), bật `PHAT_HANH_SAN_SANG`, bản kê có mục `tsuswico` kênh github và scoop từ 25/12/2026; release.yml kiểm bản kê trước khi dựng

## Kế hoạch huy hiệu` - phiếu riêng, KHÔNG làm trong SQ1.
- Nghiệm thu: `.standards-version` = 13.87.0; CI xanh; `check-logo-nen.py` 0 vi phạm trong CI.

## Phase GP1 - Gỡ TsuMIND Pro + modal trước khi ra ngoài app (HD-0099, ADR-0030) ✅ (#123)

- [x] Gỡ `src/TsuMind.Audit.Core/Pro/*`, `Program.Pro.cs`, `ProAdapters.cs`, lệnh `login|logout|account`, nhắc gia hạn, test Pro
      (giữ phần dùng chung còn cần: di trú thư mục trạng thái, mã cài đặt nếu updater dùng - kiểm trước khi xoá)
- [x] Lần chạy đầu bản mới xoá dữ liệu Pro cục bộ (DPAPI token) - `MAY`: BỎ (tệp cũ không còn được đọc; PRIVACY hướng dẫn xoá tay)
- [x] Mục 3.9: mọi lối mở trình duyệt/URL qua xác nhận + danh sách trắng ghim trong mã; đủ ca test mẫu; nút Ủng hộ: CLI ⇒ `na` kèm lý do (CLI không có lối mở URL; test `LoiRaNgoaiAppTests`)
- [x] Tài liệu: PRIVACY vi/en, README vi/en, THREAT_MODEL (bỏ giả mạo biên nhận, thêm URL ngoài danh sách trắng), ADR-0002 → thay thế
- [x] Website: bỏ khối Pro; Ủng hộ chỉ liên kết `tsumind.com/ung-ho?app=tsuswico`; phiếu `WEB`
- Nghiệm thu: tiêu chí mục 6 phiếu HD-0099 (`git grep` sạch), test modal/danh sách trắng xanh trong CI.

## Kế hoạch huy hiệu

| Mã | Huy hiệu | Trạng thái | Hồ sơ | Hạn | Người làm |
| --- | --- | --- | --- | --- | --- |
| C1 | OpenSSF Best Practices | đạt passing (id 16837) | `docs/best-practices.json` | - | agent |
| C4 | Microsoft Store | chưa (chỉ đường miễn phí) | - | sau bản 1.0 | 👤 + agent |
| C9 | Search Console + Bing (Domain `tsumind.com`) | website đã lên `swico.tsumind.com`; chưa nộp sitemap | `website/public/robots.txt` | sau khi site ổn định | phiên điều phối + agent |
| C10 | Nhãn hiệu | không áp dụng: có phí (nguyên tắc chi phí 0) | - | - | - |
| C11 | Quyền tác giả | không áp dụng: có phí (nguyên tắc chi phí 0) | - | - | - |

## Phase 7 - Ký số ⛔ **CHỜ NGƯỜI DÙNG**

- ⛔ **Nộp hồ sơ SignPath Foundation** - duyệt mất vài ngày tới vài tuần,
      **nộp càng sớm càng tốt**, làm việc khác trong lúc chờ
- ✅ Đưa repo lên GitHub công khai (điều kiện bắt buộc của SignPath) - đã PUBLIC, đo 01/12/2026
- ⛔ Bật xác thực đa yếu tố cho GitHub và SignPath (điều kiện bắt buộc)
- ⬜ Cấu hình secret `SIGNPATH_API_TOKEN` + variable `SIGNPATH_ORGANIZATION_ID`
- ⬜ Phát hành thử `v3.0.0-rc1`, kiểm tra toàn bộ pipeline
- ⬜ Nộp manifest lên winget-pkgs

---

## Đã loại khỏi phạm vi (quyết định D2)

Ghi rõ để phiên sau không vô tình làm lại:

- ❌ **Agent chạy nền** (Windows Service) - artifact GĐ 06
- ❌ **Server tập trung + dashboard web** - artifact GĐ 07
- ❌ **Hệ thống license key thương mại** - người dùng đã chốt không làm
- ❌ MSI/WiX, MSIX/Microsoft Store
- ❌ Azure Artifact Signing - không dùng được từ Việt Nam

---

## Rủi ro còn lại

| Rủi ro | Ảnh hưởng | Cách giảm thiểu |
|---|---|---|
| Adapter WMI **chưa từng chạy thật** | Cao - tool chạy nhưng có thể ra dữ liệu rỗng | Phase 4; sai sót gần như chắc chắn gói gọn trong `WindowsAdapters.cs` |
| **XLSX chưa từng được Excel mở** | Cao - đã có 1 lỗi loại này lọt lưới ở Phase 2 | Phase 4 mục C3 |
| Diệt virus báo nhầm | Cao - đặc thù của đúng loại công cụ này | Ký số + cân nhắc NativeAOT + nộp mẫu mỗi lần phát hành |
| SignPath duyệt lâu | Trung bình - chặn ngày phát hành | Nộp sớm; pipeline vẫn chạy được khi chưa có chữ ký |
| Luật phát hiện bị né sau khi mở mã | Trung bình | Tách luật ra dữ liệu có phiên bản (Phase 5) |
| SmartScreen vẫn cảnh báo dù đã ký | Trung bình - người dùng hoang mang | Nói rõ trong tài liệu; uy tín tích luỹ dần theo lượt tải |

## Phase NN1 - Phần website và tài liệu còn thiếu (phiếu NN1)

**Nghiệm thu**: các trang trả 200 trên bản thật; `check-standards.sh` đạt.

- [x] Trang chủ có khối câu hỏi thường gặp.

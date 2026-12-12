// MỘT chỗ cấu hình tên miền của website (TM7 B9, P4-T01). astro.config.mjs, src/lib/noi-dung.ts, layout và các script
// build/kiểm đều nhập từ đây - đổi tên miền chỉ sửa tệp này (robots.txt, security.txt do check-dist.mjs đối chiếu).
// Bật swico.tsumind.com 01/12/2026 (curl 200, phiếu TMD1); host cũ vẫn phục vụ song song tới TM11.

/** Trang sản phẩm (canonical, og:url, sitemap). */
export const SITE = 'https://swico.tsumind.com';
/** Host cũ còn phục vụ cùng nội dung tới TM11 - coi là liên kết nội bộ, không dùng để sinh URL. */
export const SITE_CU = 'https://swico.tsudev.com'; // TMNC-EXCEPTION: host cũ giữ song song tới TM11
/**
 * Trang chủ hệ sinh thái (logo + "Thuộc hệ sinh thái TsuMIND", điều khoản, riêng tư, sản phẩm khác): ECOSYSTEM_IDENTITY
 * 4.4 (v10.7.0) giữ https://tsudev.com tới khi TM10 bật chuyển hướng - lúc đó đổi thành https://tsumind.com.
 */
export const HE_SINH_THAI = 'https://tsudev.com'; // TMNC-EXCEPTION: ECOSYSTEM_IDENTITY 4.4, chờ TM10
/** Trang Ủng hộ của hệ sinh thái (PRODUCT_POLICY 3.7, v7): `tsumind.com/ung-ho?app=<slug>`. Không còn Pro/tài khoản (GP1). */
export const UNG_HO = 'https://tsumind.com/ung-ho?app=tsuswico';
/** Kho gói APT/RPM của hệ sinh thái (pkg.tsumind.com chưa có DNS lúc đo 01/12/2026). */
export const KHO_GOI = 'https://pkg.tsudev.com'; // TMNC-EXCEPTION: chờ pkg.tsumind.com

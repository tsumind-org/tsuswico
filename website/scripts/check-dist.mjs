// Kiểm tra bản build (ECOSYSTEM_IDENTITY mục 2.2 và 4): mọi trang có title đúng khuôn, og:site_name = TsuMIND, canonical
// không www, description 120-160 ký tự, không CSS nội tuyến (CSP), script duy nhất là /theme.js nạp chặn trong <head>
// trước stylesheet và được CSP cho phép, liên kết mở tab mới có rel đủ,
// chỉ dùng gạch ngang ngắn trong chữ hiển thị (AGENTS.md mục 7), liên kết nội bộ không gãy.
import { createHash } from 'node:crypto';
import { existsSync, readdirSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { SITE } from '../src/lib/ten-mien.mjs';

const dist = join(dirname(fileURLToPath(import.meta.url)), '../dist');
const loi = [];
const lienKet = [];
function duyet(thuMuc) {
  for (const e of readdirSync(thuMuc, { withFileTypes: true })) {
    const p = join(thuMuc, e.name);
    if (e.isDirectory()) duyet(p);
    // Báo cáo mẫu là tệp chương trình sinh ra (không phải trang của website): có CSS/JS nội tuyến theo thiết kế,
    // được nới CSP riêng trong public/_headers. Chỉ kiểm các trang của website.
    else if (e.isFile() && e.name.endsWith('.html') && !p.includes('/sample-report/xem/')) kiemTra(p, readFileSync(p, 'utf8'));
  }
}
function kiemTra(tep, html) {
  const ten = tep.slice(dist.length);
  const title = html.match(/<title>([^<]*)<\/title>/)?.[1] ?? '';
  if (!/^(.+ - )?TsuSwico \| TsuMIND$/.test(title)) loi.push(`${ten}: title sai khuôn: ${title}`);
  if (!html.includes('<meta property="og:site_name" content="TsuMIND">')) loi.push(`${ten}: thiếu og:site_name TsuMIND`);
  if (!html.includes(`<link rel="canonical" href="${SITE}/`)) loi.push(`${ten}: thiếu canonical ${SITE}`);
  const mota = html.match(/<meta name="description" content="([^"]*)"/)?.[1] ?? '';
  const dai = [...mota.replace(/&[a-z#0-9]+;/g, 'x')].length;
  if (dai < 120 || dai > 160) loi.push(`${ten}: description ${dai} ký tự (cần 120-160)`);
  // Script: đúng một thẻ <script src="/theme.js"></script> (không defer/async/module: phải chặn để không nháy màu),
  // nằm trong <head> và trước stylesheet đầu tiên. Script nội tuyến bị CSP chặn im lặng ở production.
  const theScript = [...html.matchAll(/<script(?![^>]*type="application\/ld\+json")[^>]*>/g)].map((m) => m[0]);
  // Ngoại lệ: /download/ và trang chủ (vùng thao tác `cong-cu`) thêm <script src="/chep.js" defer> cho nút Chép (tệp tĩnh cùng nguồn, không chặn).
  const phu = ['/download/index.html', '/index.html'].includes(ten) ? ['<script src="/chep.js" defer>'] : [];
  const chinh = theScript.filter((t) => !phu.includes(t));
  if (chinh.length !== 1 || chinh[0] !== '<script src="/theme.js">' || theScript.length > 1 + phu.length) loi.push(`${ten}: script phải đúng một <script src="/theme.js">: ${theScript.join(' ')}`);
  const viTriScript = html.indexOf('<script src="/theme.js">');
  const viTriCss = html.search(/<link[^>]*rel="stylesheet"/);
  if (viTriScript < 0 || viTriScript > html.indexOf('</head>') || (viTriCss >= 0 && viTriScript > viTriCss)) loi.push(`${ten}: theme.js phải nằm trong <head>, trước stylesheet`);
  // Bộ chọn giao diện (phiếu 20261110-05): đúng ba lựa chọn, radiogroup, nằm ở chân trang; mặc định Hệ thống (PRODUCT_POLICY 1.2).
  const luaChon = [...html.matchAll(/data-chon-giao-dien="([a-z]+)"/g)].map((m) => m[1]).join(',');
  if (luaChon !== 'light,dark,system') loi.push(`${ten}: bộ chọn giao diện cần đúng light,dark,system: ${luaChon}`);
  // Mỗi id chỉ một lần (neo #... và aria-labelledby phải trỏ đúng một phần tử) - phiếu 20261113-07.
  const ids = [...html.matchAll(/\sid="([^"]+)"/g)].map((m) => m[1]);
  const trung = [...new Set(ids.filter((x, i) => ids.indexOf(x) !== i))];
  if (trung.length) loi.push(`${ten}: trùng id ${trung.join(', ')}`);
  const viTriChon = html.indexOf('id="giao-dien"');
  if (viTriChon < html.indexOf('<footer') || !/id="giao-dien" role="radiogroup" aria-label="Giao diện"/.test(html)) loi.push(`${ten}: bộ chọn giao diện phải là radiogroup trong <footer>`);
  if (!/<html lang="vi" data-product="swico" data-theme="dark">/.test(html)) loi.push(`${ten}: phải có data-product="swico" (bản sắc v5.0.0) và mặc định data-theme="dark"`);
  if (/<style[\s>]/.test(html) || / style="/.test(html)) loi.push(`${ten}: có CSS nội tuyến (CSP chặn)`);
  for (const a of html.matchAll(/<a [^>]*target="_blank"[^>]*>/g)) {
    if (!a[0].includes('rel="noopener noreferrer"')) loi.push(`${ten}: thiếu rel noopener noreferrer: ${a[0]}`);
  }
  // Em-dash/en-dash trong phần chữ do trang này viết. Nhật ký thay đổi và giấy phép bên thứ ba sao nguyên văn
  // từ upstream (ngoại lệ đã ghi trong logs/STATE.md) nên được bỏ qua.
  if (!/^\/(changelog|license)\//.test(ten)) {
    const chu = html.replace(/<pre[\s\S]*?<\/pre>/g, '').replace(/<[^>]+>/g, ' ');
    if (/[\u2013\u2014]/.test(chu)) loi.push(`${ten}: có em-dash/en-dash trong chữ hiển thị`);
  }
  // Địa chỉ dạng chữ cũng tính; trang Quyền riêng tư được khai đúng máy chủ mà chương trình hỏi phiên bản.
  const chuRepo = html.match(/(tsumind-org|tsudev-org|tsudev-tsudev)\/[\w-]+/); // TMNC-EXCEPTION: nhận cả tên cũ
  if (chuRepo && !ten.includes('privacy')) loi.push(`${ten}: còn tên repo ${chuRepo[0]}`);
  // Không dẫn người dùng tới GitHub của hệ, không kêu gọi góp tiền (ADR-0046, ADR-0047, HD-0248).
  for (const m of html.matchAll(/href="([^"]*)"/g)) {
    if (/github(usercontent)?\.com\/(tsumind-org|tsudev-org|tsudev-tsudev|tsumind-dev|tsumind-tsudev)\b/i.test(m[1])) loi.push(`${ten}: liên kết GitHub của hệ: ${m[1]}`); // TMNC-EXCEPTION: nhận cả tên cũ
    if (/ung-ho|donate|sponsor/i.test(m[1])) loi.push(`${ten}: liên kết kêu gọi góp tiền: ${m[1]}`);
  }
  for (const m of html.matchAll(/(?:href|src)="(\/[^"#?]*)/g)) lienKet.push([ten, m[1]]);
}
duyet(dist);
// CSP của production (public/_headers -> dist/_headers): cho phép script cùng nguồn, không 'unsafe-inline'/'unsafe-eval'
const csp = readFileSync(join(dist, '_headers'), 'utf8').match(/Content-Security-Policy:\s*(.+)/)?.[1] ?? '';
const scriptSrc = csp.split(';').map((x) => x.trim()).find((x) => x.startsWith('script-src ')) ?? '';
if (!scriptSrc.split(/\s+/).includes("'self'")) loi.push(`_headers: CSP thiếu script-src 'self' (theme.js sẽ bị chặn): ${csp}`);
if (/'unsafe-(inline|eval)'/.test(csp)) loi.push(`_headers: CSP không được có 'unsafe-inline'/'unsafe-eval'`);
if (!existsSync(join(dist, 'theme.js'))) loi.push('thiếu dist/theme.js');
// Báo cáo mẫu: mọi script nội tuyến và trình xử lý on* phải có băm trong CSP riêng của /sample-report/xem/*, và CSP đó
// không được dùng 'unsafe-inline' cho script (phiếu 20261110-05). Sinh lại báo cáo mà đổi script thì phải cập nhật băm.
{
  const headers = readFileSync(join(dist, '_headers'), 'utf8');
  const khoi = headers.split(/\n(?=\/)/).find((k) => k.startsWith('/sample-report/xem/*')) ?? '';
  const cspBaoCao = khoi.match(/^\s*Content-Security-Policy:\s*(.+)$/m)?.[1] ?? '';
  const ssBaoCao = cspBaoCao.split(';').map((x) => x.trim()).find((x) => x.startsWith('script-src ')) ?? '';
  if (!ssBaoCao || ssBaoCao.includes("'unsafe-inline'")) loi.push(`_headers /sample-report/xem/*: script-src phải theo băm, không 'unsafe-inline': ${ssBaoCao}`);
  const bam = (s) => `'sha256-${createHash('sha256').update(s, 'utf8').digest('base64')}'`;
  const duyetBaoCao = (thuMuc) => {
    for (const e of readdirSync(thuMuc, { withFileTypes: true })) {
      const p = join(thuMuc, e.name);
      if (e.isDirectory()) { duyetBaoCao(p); continue; }
      if (!e.name.endsWith('.html')) continue;
      const html = readFileSync(p, 'utf8');
      const can = [...html.matchAll(/<script(?![^>]*\ssrc=)[^>]*>([\s\S]*?)<\/script>/g)].map((m) => m[1])
        .concat([...html.matchAll(/\son[a-z]+="([^"]*)"/g)].map((m) => m[1].replace(/&quot;/g, '"').replace(/&amp;/g, '&')));
      for (const s of can) if (!ssBaoCao.includes(bam(s))) loi.push(`${p.slice(dist.length)}: script nội tuyến chưa có băm ${bam(s)} trong CSP /sample-report/xem/*`);
    }
  };
  if (existsSync(join(dist, 'sample-report/xem'))) duyetBaoCao(join(dist, 'sample-report/xem'));
}
const DONG_TAI = '/tai/:the/:tep https://github.com/tsumind-org/tsuswico/releases/download/:the/:tep 302'; // GHLINK-MAY: đích của nút tải, lớp máy
if (!readFileSync(join(dist, '_redirects'), 'utf8').split('\n').includes(DONG_TAI)) loi.push(`/_redirects: thiếu dòng ${DONG_TAI}`);
for (const [ten, duong] of lienKet) {
  if (/^\/tai\/v[0-9][^/]*\/[\w.+-]+$/.test(duong)) continue; // nút tải: _redirects chuyển tiếp, không có tệp trong dist
  const dich = join(dist, decodeURI(duong));
  if (!existsSync(dich) && !existsSync(join(dich, 'index.html'))) loi.push(`${ten}: liên kết nội bộ gãy: ${duong}`);
}
// robots.txt + security.txt là tệp tĩnh: phải trỏ đúng tên miền trong src/lib/ten-mien.mjs (một chỗ cấu hình, TM7 B9).
const robots = readFileSync(join(dist, 'robots.txt'), 'utf8');
if (!robots.includes(`Sitemap: ${SITE}/sitemap.xml`)) loi.push(`/robots.txt: Sitemap phải là ${SITE}/sitemap.xml`);
const secTxt = readFileSync(join(dist, '.well-known/security.txt'), 'utf8');
// RFC 9116: được khai nhiều Canonical (host cũ còn phục vụ tới TM11); phải có bản trên SITE, Policy trỏ SITE.
if (!secTxt.includes(`Canonical: ${SITE}/.well-known/security.txt`)) loi.push(`/.well-known/security.txt: thiếu Canonical trên ${SITE}`);
if (!secTxt.includes(`Policy: ${SITE}/`)) loi.push(`/.well-known/security.txt: Policy phải trỏ ${SITE}`);
// Đường dẫn cũ phải chuyển 301 thẳng tới trang có thật (HD-0245).
{
  const cu = {'ban-quyen': 'license', 'bao-cao-mau': 'sample-report', 'dieu-khoan': 'terms', 'huong-dan': 'docs', 'huong-dan/trien-khai': 'docs/deployment', 'luat-phat-hien': 'detection-rules', 'nhat-ky': 'changelog', 'quyen-rieng-tu': 'privacy', 'tai-ve': 'download'};
  const rd = readFileSync(join(dist, '_redirects'), 'utf8').split('\n');
  for (const [a, b] of Object.entries(cu)) {
    for (const d of [`/${a}/ /${b}/ 301`, `/${a} /${b}/ 301`]) if (!rd.includes(d)) loi.push(`_redirects: thiếu dòng "${d}"`);
    if (!existsSync(join(dist, b, 'index.html'))) loi.push(`301 trỏ tới trang không có: /${b}/`);
    if (existsSync(join(dist, a, 'index.html'))) loi.push(`còn trang ở đường dẫn cũ: /${a}/`);
  }
}
for (const l of loi) console.error('[check-dist] LỖI', l);
console.log(`[check-dist] ${loi.length} lỗi`);
process.exit(loi.length ? 1 : 0);

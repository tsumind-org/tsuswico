#!/usr/bin/env node
/**
 * Dây chuyền thương hiệu của sản phẩm - MỘT lệnh sinh mọi bản logo / icon / favicon từ
 * MỘT ảnh gốc. Đổi logo sau này = thay `assets/brand/source/<tệp>` + chạy lại lệnh này.
 *
 *   node website/scripts/brand-assets.mjs           # sinh lại, ghi tệp
 *   node website/scripts/brand-assets.mjs --check   # CI: báo lỗi nếu tệp đã commit lệch nguồn
 *
 * Cấu hình: `assets/brand/brand.json` (đường dẫn ảnh gốc, màu nền đặc, chữ trên ảnh OG). Cần `sharp`
 * (Astro đã kéo sẵn trong website/node_modules).
 *
 * Ảnh gốc (`source`): PNG vuông >= 512 px, NỀN TRONG SUỐT, chỉ dấu hiệu - không ô nền, không chữ (BRAND_ASSETS
 * 15.1). Dựng MỘT lần từ ảnh thô chủ dự án giao bằng `tools/brand/prepare_source.py` (siêu phân giải + tách nền).
 * Mọi đầu ra chỉ THU NHỎ từ ảnh gốc, không cắt vào hình (15.2 điểm 1).
 *
 * Định dạng đầu ra (website/public/ và assets/brand/app/):
 *   - brand/logo-<id>-{36,72,108,256,512}.{avif,webp,png} + brand/logo-<id>.png (512): logo TRONG SUỐT cho
 *     <picture> ở header (1x/2x/3x của ô 36 px) và cho thẻ app ở tsumind.com - AVIF/WebP nhỏ hơn PNG nhiều lần,
 *     PNG là đường lui.
 *   - favicon.ico 7 lớp THẬT (16-256) + favicon-{16,32,96}.png + android-chrome-{192,512}.png: trong suốt.
 *   - Icon có mặt nạ / nền đặc (ngoại lệ 15.1 điểm 1): android-chrome-maskable-{192,512} (vùng an toàn bán kính
 *     40%, đo bằng máy - 15.2 điểm 3), apple-touch-icon 180, og-image 1200x630.
 *   - assets/brand/app/: icon-{16..512}.png + app.ico 7 lớp (trong suốt) cho exe + bộ cài, và
 *     wizard-{large,small}-WxH.bmp cho trình thuật sĩ Inno Setup khi brand.json có `installer`.
 *   - assets/brand/report/: favicon + logo sản phẩm + biểu tượng TsuMIND NHÚNG vào báo cáo HTML.
 */
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { machInPhanTu } from '../src/lib/mach-in.mjs';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const WEB = path.resolve(HERE, '..');
const ROOT = path.resolve(WEB, '..');
const require = createRequire(path.join(WEB, 'package.json'));
const sharp = require('sharp');

const CFG = JSON.parse(fs.readFileSync(path.join(ROOT, 'assets/brand/brand.json'), 'utf8'));
// Bản sắc sản phẩm (tsumind-standards v5.0.0): og-image nền tối ⇒ dùng bảng TỐI của products/<id>.json.
const SP = JSON.parse(fs.readFileSync(path.join(ROOT, '.standards/tokens/products', `${CFG.id}.json`), 'utf8'));
const CHECK = process.argv.includes('--check');
const outputs = new Map(); // đường dẫn tuyệt đối -> Buffer

const emit = (abs, buf) => outputs.set(abs, buf);
const pub = (rel) => path.join(WEB, 'public', rel);
const app = (rel) => path.join(ROOT, 'assets/brand/app', rel);
const rep = (rel) => path.join(ROOT, 'assets/brand/report', rel);
const hex = (h) => ({
  r: parseInt(h.slice(1, 3), 16),
  g: parseInt(h.slice(3, 5), 16),
  b: parseInt(h.slice(5, 7), 16),
  alpha: 1,
});
const CLEAR = { r: 0, g: 0, b: 0, alpha: 0 };

/**
 * Nạp ảnh gốc trong suốt và đo bằng máy (15.2 điểm 3) bán kính xa nhất của điểm có nội dung tính từ tâm, theo tỉ lệ
 * cạnh - dùng để thu hình vừa vùng an toàn của icon có mặt nạ (không ước bằng mắt, không hằng số đoán).
 */
async function loadSource() {
  const buf = fs.readFileSync(path.join(ROOT, 'assets/brand', CFG.source));
  const { data, info } = await sharp(buf).ensureAlpha().raw().toBuffer({ resolveWithObject: true });
  const n = info.width;
  if (n !== info.height || n < 512) throw new Error(`ảnh gốc phải vuông, >= 512 px (đang ${n}x${info.height})`);
  const corners = [0, n - 1, n * (n - 1), n * n - 1].map((p) => data[p * 4 + 3]);
  if (corners.some((a) => a !== 0)) throw new Error('ảnh gốc còn nền ở góc - cần nền trong suốt (BRAND_ASSETS 15.1)');
  const c = (n - 1) / 2;
  let r2 = 0;
  for (let y = 0; y < n; y++) {
    for (let x = 0; x < n; x++) {
      if (data[(y * n + x) * 4 + 3] < 8) continue;
      r2 = Math.max(r2, (x - c) ** 2 + (y - c) ** 2);
    }
  }
  return { buf, reach: (Math.sqrt(r2) + 1) / n };
}

/** ICO thật nhiều lớp (PNG bên trong mỗi lớp). */
function buildIco(entries) {
  const header = Buffer.alloc(6);
  header.writeUInt16LE(0, 0);
  header.writeUInt16LE(1, 2);
  header.writeUInt16LE(entries.length, 4);
  const dir = Buffer.alloc(16 * entries.length);
  let offset = header.length + dir.length;
  entries.forEach((e, i) => {
    const b = i * 16;
    dir.writeUInt8(e.size >= 256 ? 0 : e.size, b);
    dir.writeUInt8(e.size >= 256 ? 0 : e.size, b + 1);
    dir.writeUInt16LE(1, b + 4);
    dir.writeUInt16LE(32, b + 6);
    dir.writeUInt32LE(e.data.length, b + 8);
    dir.writeUInt32LE(offset, b + 12);
    offset += e.data.length;
  });
  return Buffer.concat([header, dir, ...entries.map((e) => e.data)]);
}

/** BMP 24-bit không nén (BITMAPINFOHEADER), lưu từ dưới lên, thứ tự BGR, hàng đệm tới bội 4. */
function encodeBmp24(w, h, rgb) {
  const stride = Math.ceil((w * 3) / 4) * 4;
  const body = Buffer.alloc(stride * h);
  for (let y = 0; y < h; y++) {
    const row = (h - 1 - y) * stride;
    for (let x = 0; x < w; x++) {
      const s = (y * w + x) * 3;
      body[row + x * 3] = rgb[s + 2];
      body[row + x * 3 + 1] = rgb[s + 1];
      body[row + x * 3 + 2] = rgb[s];
    }
  }
  const hd = Buffer.alloc(54);
  hd.write('BM', 0, 'ascii');
  hd.writeUInt32LE(54 + body.length, 2);
  hd.writeUInt32LE(54, 10);
  hd.writeUInt32LE(40, 14);
  hd.writeInt32LE(w, 18);
  hd.writeInt32LE(h, 22);
  hd.writeUInt16LE(1, 26);
  hd.writeUInt16LE(24, 28);
  hd.writeUInt32LE(body.length, 34);
  hd.writeInt32LE(2835, 38);
  hd.writeInt32LE(2835, 42);
  return Buffer.concat([hd, body]);
}

const esc = (s) => String(s).replace(/[<>&'"]/g, (c) => `&#${c.charCodeAt(0)};`);

async function main() {
  const { buf: LOGO, reach } = await loadSource();
  // Tỉ lệ thu để mọi điểm có nội dung nằm trong vòng tròn bán kính `r` (tỉ lệ cạnh) của icon có mặt nạ.
  const fit = (r) => Math.min(1, r / reach);
  const SOLID = hex(CFG.solidBg);
  const at = (size, src = LOGO) =>
    sharp(src).resize(size, size, { fit: 'contain', background: CLEAR, kernel: 'lanczos3' }).png({ compressionLevel: 9 }).toBuffer();
  const png = async (size, src) => sharp(await at(size, src)).png({ palette: true, quality: 92, effort: 10, compressionLevel: 9 }).toBuffer();
  const onSolid = async (size, scale, src = LOGO) => {
    const inner = Math.round(size * scale);
    const pad = Math.round((size - inner) / 2);
    return sharp({ create: { width: size, height: size, channels: 4, background: SOLID } })
      .composite([{ input: await at(inner, src), top: pad, left: pad }])
      .flatten({ background: SOLID })
      .removeAlpha()
      .png({ compressionLevel: 9 })
      .toBuffer();
  };
  const ico = async (src) => {
    const entries = [];
    for (const size of [16, 24, 32, 48, 64, 128, 256]) entries.push({ size, data: await at(size, src) });
    return buildIco(entries);
  };

  // --- Logo cho giao diện website (trong suốt, một bản cho cả nền Sáng và Tối - mỗi màu viền đạt >= 3:1 trên cả hai).
  for (const sz of CFG.logoSizes ?? [36, 72, 108, 256, 512]) {
    const base = sharp(await at(sz));
    emit(pub(`brand/logo-${CFG.id}-${sz}.avif`), await base.clone().avif({ quality: 72, effort: 9 }).toBuffer());
    emit(pub(`brand/logo-${CFG.id}-${sz}.webp`), await base.clone().webp({ quality: 92, alphaQuality: 100, effort: 6 }).toBuffer());
    emit(pub(`brand/logo-${CFG.id}-${sz}.png`), await png(sz));
  }
  emit(pub(`brand/logo-${CFG.id}.png`), await png(512));

  // --- Favicon + PWA.
  emit(pub('favicon.ico'), await ico(LOGO));
  for (const s of [16, 32, 96]) emit(pub(`favicon-${s}x${s}.png`), await png(s));
  for (const s of [192, 512]) {
    emit(pub(`android-chrome-${s}x${s}.png`), await png(s));
    emit(pub(`android-chrome-maskable-${s}x${s}.png`), await onSolid(s, fit(0.38)));
  }
  // iOS tô đen chỗ trong suốt và tự bo góc (~22%): nền đặc, hình trong vòng tròn bán kính 42% để không chạm góc bo.
  emit(pub('apple-touch-icon.png'), await onSolid(180, fit(0.42)));

  // --- Ảnh chia sẻ 1200x630 (nền tối là hằng thương hiệu, không theo chế độ người xem).
  const W = 1200;
  const H = 630;
  const L = 300;
  const back = Buffer.from(`<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}">
    <defs><radialGradient id="g" cx="0.28" cy="0.5" r="0.75"><stop offset="0%" stop-color="${CFG.ogGlow}"/><stop offset="100%" stop-color="#0a0a0a"/></radialGradient></defs>
    <rect width="${W}" height="${H}" fill="url(#g)"/>
    <g opacity="0.3">${machInPhanTu({ w: W, h: H, mau: SP.colors.dark.accent, soDuong: 8, dai: 0.1 })}</g>
    <text x="500" y="270" font-family="DejaVu Sans, Verdana, sans-serif" font-size="68" font-weight="700" fill="#ededed">${esc(CFG.name)}</text>
    ${CFG.ogLines.map((l, i) => `<text x="500" y="${340 + i * 44}" font-family="DejaVu Sans, Verdana, sans-serif" font-size="30" fill="#b4b4b4">${esc(l)}</text>`).join('')}
    <text x="500" y="${360 + CFG.ogLines.length * 44 + 20}" font-family="DejaVu Sans, Verdana, sans-serif" font-size="26" fill="${SP.colors.dark['text-link']}">${esc(CFG.domain)}</text>
  </svg>`);
  emit(
    pub('og-image.png'),
    await sharp(back)
      .composite([{ input: await at(L), left: 140, top: Math.round((H - L) / 2) }])
      .png({ palette: true, quality: 92, effort: 10, compressionLevel: 9 })
      .toBuffer()
  );

  // --- Icon ứng dụng desktop (exe, bộ cài, lối tắt).
  // Cỡ theo `appSizes` (mặc định tới 512; Tauri cần thêm 1024 làm đầu vào `tauri icon`).
  for (const s of CFG.appSizes ?? [16, 24, 32, 48, 64, 128, 256, 512]) emit(app(`icon-${s}.png`), await at(s));
  emit(app('app.ico'), await ico(LOGO));

  // --- Ảnh NHÚNG vào báo cáo HTML của app (data URI, mở file:// không mạng) - cùng ảnh với website:
  //     favicon-32 trùng byte với website/public/favicon-32x32.png; logo sản phẩm 72px = bản 2x cho ô 36px
  //     ở đầu trang (như header website); biểu tượng TsuMIND 56px = bản 2x cho ô 28px ở khối hệ sinh thái chân
  //     trang, lấy từ bộ chuẩn (.standards BRAND_ASSETS mục 16, dist/symbol/tsumind-symbol-128.png chép vào
  //     website/public/brand/) - CHỈ thu nhỏ.
  //     PNG (không WebP) vì báo cáo có thể mở bằng trình duyệt cũ trên máy được quét.
  emit(rep('favicon-32.png'), await png(32));
  emit(rep(`logo-${CFG.id}-72.png`), await png(72));
  emit(
    rep('logo-tsumind-56.png'),
    await sharp(fs.readFileSync(pub('brand/tsumind-symbol-128.png')))
      .resize(56, 56, { fit: 'contain', background: CLEAR, kernel: 'lanczos3' })
      .png({ palette: true, quality: 92, effort: 10, compressionLevel: 9 })
      .toBuffer()
  );

  // --- Ảnh trình thuật sĩ bộ cài Inno Setup (BRAND_ASSETS.md mục 12.1 "Ảnh mở đầu bản cài").
  // BMP 24-bit trộn sẵn trên nền trắng: mọi bản Inno 6.x đều đọc (PNG/alpha chỉ chắc ở bản mới).
  // Nhiều cỡ cho màn hình HiDPI - .iss khai danh sách, Setup tự chọn ảnh khớp vùng ảnh nhất.
  // Dãy cỡ phủ cả bảng trước 6.6.0 (164x314, 202x386...) lẫn từ 6.6.0 (202x386, 269x515...).
  if (CFG.installer) {
    for (const [w, h] of CFG.installer.large) emit(app(`wizard-large-${w}x${h}.bmp`), await wizardBmp(w, h, 0.73, 0.31));
    for (const s of CFG.installer.small) emit(app(`wizard-small-${s}x${s}.bmp`), await wizardBmp(s, s, 0.86, 0.5));
  }

  /** Logo (tỉ lệ `scale` theo cạnh ngắn) đặt giữa ngang, tâm ở `cy` chiều cao; nền trắng; BMP 24-bit. */
  async function wizardBmp(w, h, scale, cy) {
    const side = Math.round(Math.min(w, h) * scale);
    const top = Math.max(0, Math.min(h - side, Math.round(h * cy - side / 2)));
    const { data } = await sharp({ create: { width: w, height: h, channels: 4, background: { r: 255, g: 255, b: 255, alpha: 1 } } })
      .composite([{ input: await at(side), left: Math.round((w - side) / 2), top }])
      .flatten({ background: '#ffffff' })
      .removeAlpha()
      .raw()
      .toBuffer({ resolveWithObject: true });
    return encodeBmp24(w, h, data);
  }

  // --- Ghi hoặc kiểm.
  const bad = [];
  for (const [abs, buf] of outputs) {
    const rel = path.relative(ROOT, abs);
    if (CHECK) {
      if (!fs.existsSync(abs) || !fs.readFileSync(abs).equals(buf)) bad.push(rel);
      continue;
    }
    fs.mkdirSync(path.dirname(abs), { recursive: true });
    fs.writeFileSync(abs, buf);
    console.log(`  ${rel.padEnd(52)} ${(buf.length / 1024).toFixed(1)} kB`);
  }
  if (CHECK) {
    if (bad.length) {
      console.error(`brand-assets: ${bad.length} tệp lệch nguồn - chạy lại không có --check:\n  ${bad.join('\n  ')}`);
      process.exit(1);
    }
    console.log(`brand-assets: khớp nguồn (${outputs.size} tệp).`);
  }
}

main().catch((e) => {
  console.error(e);
  process.exit(1);
});

#!/usr/bin/env bash
# deploy-website.sh - đưa website/ (Worker Static Assets `tsuswico`) lên Cloudflare bằng token trong kho, không dựa
# vào phiên `wrangler login` chung của máy (có thể đang ở tài khoản khác).
#
#   scripts/deploy-website.sh --kiem   chỉ đọc: đúng tài khoản, token đọc được Worker + custom domain; không ghi gì
#   scripts/deploy-website.sh          kiểm như trên, build (npm run build) rồi `wrangler deploy`, rồi đo mọi host
#
# Token: bó `cloudflare-tsumind-workers` trong kho, script tự gọi `tsu-kv` (ADR-0058).
# Quyền tối thiểu: Account > Workers Scripts: Edit; Zone tsumind.com + tsudev.com > Workers Routes: Edit (custom domain
# tự tạo DNS + chứng chỉ). Chủ dự án tạo token; agent không tự tạo/xoay. Script KHÔNG in giá trị token.
#
# CHÚ Ý: `wrangler deploy` đồng bộ ĐÈ custom domain theo `routes` trong website/wrangler.jsonc - host không khai bị GỠ.
set -euo pipefail
SCRIPT=$(realpath "$0")
cd "$(git rev-parse --show-toplevel)"

CHI_KIEM=0
for a in "$@"; do
  case "$a" in
    --kiem) CHI_KIEM=1 ;;
    *) echo "Tham số lạ: $a" >&2; exit 2 ;;
  esac
done

CFG=website/wrangler.jsonc
# Token lấy từ kho Bitwarden, không đọc tệp trên máy (ADR-0058 bộ quy ước): chưa có trong môi trường thì chạy lại chính script qua tsu-kv.
if [[ -z "${CLOUDFLARE_API_TOKEN:-}" ]]; then
  command -v tsu-kv >/dev/null || { echo "Thiếu tsu-kv: cài theo scripts/kv/README.md của bộ quy ước." >&2; exit 1; }
  [[ -z "${TSU_DA_QUA_KHO:-}" ]] || { echo "Bó cloudflare-tsumind-workers trong kho thiếu CLOUDFLARE_API_TOKEN - dừng." >&2; exit 1; }
  exec env TSU_DA_QUA_KHO=1 tsu-kv --tai-khoan may-agent-ghi chay cloudflare-tsumind-workers -- "$SCRIPT" "$@"
fi
[[ -n "${CLOUDFLARE_ACCOUNT_ID:-}" ]] || { echo "Có CLOUDFLARE_API_TOKEN nhưng thiếu CLOUDFLARE_ACCOUNT_ID - dừng." >&2; exit 1; }

GHIM=$(sed -n 's/^[[:space:]]*"account_id":[[:space:]]*"\([0-9a-f]*\)".*/\1/p' "$CFG" | head -1)
[[ -n "$GHIM" && "$CLOUDFLARE_ACCOUNT_ID" == "$GHIM" ]] || { echo "Token thuộc tài khoản khác account_id ghim trong $CFG - dừng." >&2; exit 1; }
echo "Token: từ kho (tài khoản khớp $CFG)."

# Host khai trong routes (custom_domain) - deploy sẽ đồng bộ đúng tập này.
mapfile -t HOSTS < <(sed -n 's/.*"pattern":[[:space:]]*"\([^"]*\)".*"custom_domain":[[:space:]]*true.*/\1/p' "$CFG")
[[ ${#HOSTS[@]} -gt 0 ]] || { echo "Không đọc được host nào trong routes của $CFG." >&2; exit 1; }
echo "Host khai trong routes: ${HOSTS[*]}"

# Kiểm chỉ-đọc: token đọc được custom domain của tài khoản; báo host nào sẽ được THÊM / bị GỠ khi deploy.
API="https://api.cloudflare.com/client/v4/accounts/$CLOUDFLARE_ACCOUNT_ID"
hien=$(curl -fsS -H "Authorization: Bearer $CLOUDFLARE_API_TOKEN" "$API/workers/domains?service=tsuswico" \
  | python3 -c 'import json,sys; d=json.load(sys.stdin); assert d["success"]; print("\n".join(x["hostname"] for x in d["result"]))') \
  || { echo "Không đọc được custom domain của Worker (thiếu quyền Workers Scripts?)." >&2; exit 1; }
for h in "${HOSTS[@]}"; do grep -qxF "$h" <<<"$hien" && echo "  giữ  $h" || echo "  THÊM $h"; done
while IFS= read -r h; do
  [[ -z "$h" ]] && continue
  printf '%s\n' "${HOSTS[@]}" | grep -qxF "$h" || echo "  GỠ   $h  (không khai trong routes)" >&2
done <<<"$hien"
# Zone của mọi host phải nằm trong tài khoản (custom domain tự tạo DNS + chứng chỉ).
for h in "${HOSTS[@]}"; do
  zone=${h#*.}
  n=$(curl -fsS -H "Authorization: Bearer $CLOUDFLARE_API_TOKEN" "https://api.cloudflare.com/client/v4/zones?name=$zone&account.id=$CLOUDFLARE_ACCOUNT_ID" \
    | python3 -c 'import json,sys; print(len(json.load(sys.stdin)["result"]))') || n=0
  [[ "$n" == 1 ]] || { echo "Token không thấy zone $zone trong tài khoản - dừng." >&2; exit 1; }
done
echo "KIỂM ĐẠT."
[[ "$CHI_KIEM" == 1 ]] && exit 0

cd website
npm run deploy
cd ..

# Đo sau deploy (chứng chỉ mới có thể cần vài phút). Host chính (routes đầu tiên) phải trả 200; host cũ được phép
# 301/308 về đúng host chính (quy tắc chuyển hướng ở zone cũ, TSUMIND_MIGRATION A9: tên miền cũ chỉ còn 301).
CHINH=${HOSTS[0]}
LOI=0
for h in "${HOSTS[@]}"; do
  ma=000; dich=""
  for _ in $(seq 1 20); do
    read -r ma dich < <(curl -s -o /dev/null -w '%{http_code} %{redirect_url}\n' "https://$h/") || ma=000
    [[ "$ma" == 200 ]] && break
    [[ "$h" != "$CHINH" && ( "$ma" == 301 || "$ma" == 308 ) && "$dich" == "https://$CHINH/" ]] && break
    sleep 15
  done
  echo "  $h -> $ma${dich:+ -> $dich}"
  [[ "$ma" == 200 || ( "$h" != "$CHINH" && "$dich" == "https://$CHINH/" ) ]] || LOI=1
done
exit "$LOI"

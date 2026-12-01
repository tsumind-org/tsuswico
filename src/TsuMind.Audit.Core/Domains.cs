namespace TsuMind.Audit.Core;

/// <summary>
/// MOT cho cau hinh ten mien cua ung dung (TM7 B9, P4-T01) - moi URL toi website san pham, he sinh thai va tai khoan
/// lay tu day. Website co cho tuong ung o <c>website/src/lib/ten-mien.mjs</c>.
/// </summary>
public static class Domains
{
    /// <summary>Trang san pham (bat swico.tsumind.com 01/12/2026, phieu TMD1; host cu van phuc vu toi TM11).</summary>
    public const string ProductSite = "https://swico.tsumind.com";

    /// <summary>
    /// Trang chu he sinh thai (logo + "Thuoc he sinh thai TsuMIND"): ECOSYSTEM_IDENTITY 4.4 (v10.7.0) giu tsudev.com toi
    /// khi TM10 bat chuyen huong.
    /// </summary>
    public const string Ecosystem = "https://tsudev.com"; // TMNC-EXCEPTION: ECOSYSTEM_IDENTITY 4.4, cho TM10

    /// <summary>
    /// Tai khoan / OIDC / Pro / thanh toan: PRODUCT_POLICY 7.4 + AUTH_AND_ACCOUNT 14.3 (v10.7.0) ghi cung tsudev.com -
    /// doi cung issuer o TM5 (id.tsumind.com), KHONG doi rieng (token cu se khong con khop issuer).
    /// </summary>
    public const string Account = "https://tsudev.com"; // TMNC-EXCEPTION: issuer OIDC, cho TM5
}

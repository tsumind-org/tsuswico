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
    /// Trang chu he sinh thai (logo + "Thuoc he sinh thai TsuMIND"). Doi 25/12/2026: tsudev.com da chuyen 301 ve day.
    /// </summary>
    public const string Ecosystem = "https://tsumind.com";
}

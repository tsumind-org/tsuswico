namespace TsuMind.Audit.Core.Pro;

/// <summary>
/// Dinh danh chung cua TsuDEV Pro - chep NGUYEN VAN tu .standards/docs/PRODUCT_POLICY.md
/// muc 7.4 va AUTH_AND_ACCOUNT.md muc 14.3. MUST NOT tu dat khac (ADR-0002 muc 2.3).
/// </summary>
public static class ProContract
{
    public const string Issuer = "https://tsudev.com/oidc";
    public const string JwksUrl = "https://tsudev.com/oidc/jwks";
    public const string EntitlementsUrl = "https://tsudev.com/api/me/entitlements";

    /// <summary>
    /// Client OIDC native cua TsuSwico tren tsudev.com (tsudev#339, OWNER chen 20/11/2026). Cung la
    /// <c>aud</c> cua JWS quyen loi va tham so <c>app</c> cua trang Pro.
    /// </summary>
    public const string ClientId = "tsuswico";

    /// <summary>
    /// <c>offline_access</c> de nhan refresh token (luu DPAPI, ADR-0002 muc 2.3) - thieu no thi moi lan
    /// lay quyen loi phai mo trinh duyet. oidc-provider BO <c>offline_access</c> neu yeu cau khong kem
    /// <c>prompt=consent</c> (xem <see cref="AuthorizationRequest"/>).
    /// </summary>
    public const string Scope = "openid offline_access tsudev.entitlements"; // TMNC-EXCEPTION: scope do IdP dinh nghia, doi o TM5

    /// <summary>Duong callback da dang ky (<c>http://127.0.0.1/callback</c>, <c>http://[::1]/callback</c>, cong bat ky).</summary>
    public const string CallbackPath = "/callback";

    /// <summary>Header <c>typ</c> bat buoc cua JWS quyen loi.</summary>
    public const string EntitlementType = "tsu-ent+jwt";

    /// <summary>Thuat toan DUY NHAT duoc nhan.</summary>
    public const string Algorithm = "ES256";

    /// <summary><c>exp</c> &lt;= <c>iat</c> + 7 ngay - JWS song lau hon la sai hop dong, tu choi.</summary>
    public static readonly TimeSpan MaxLifetime = TimeSpan.FromDays(7);

    public const string InstallationHeader = "X-Tsu-Installation";

    /// <summary>
    /// Thu muc du lieu cuc bo (ADR-0002 muc 2.3): <c>%LOCALAPPDATA%\TsuMIND\TsuSwico\</c> (tu TM7; ban truoc o
    /// <see cref="LegacyStateDirectory"/>, chep sang bang <see cref="StateDirectoryMigration"/>).
    /// </summary>
    public static string DefaultStateDirectory() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TsuMIND", "TsuSwico");

    /// <summary>Thu muc du lieu cua ban truoc TM7 - chi DOC de chuyen + xoa khi dang xuat; giu toi TM11.</summary>
    public static string LegacyStateDirectory() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "tsudev", "tsuswico"); // TMNC-EXCEPTION: cho cu, doc de chuyen (TM11 go)

    /// <summary>Trang Pro cho ban ngoai cua hang (muc 7.3 "Kenh").</summary>
    public static string ProUrl(string clientId) => "https://tsudev.com/pro?app=" + Uri.EscapeDataString(clientId);
}

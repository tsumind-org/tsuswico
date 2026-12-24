using TsuMind.Audit.Core.Localization;
using System.Globalization;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text.Json;
using TsuMind.Audit.Core.Abstractions;
using TsuMind.Audit.Core.Updates;

namespace TsuMind.Audit.Windows;

/// <summary>
/// Doc ban phat hanh moi nhat tu GitHub Releases.
///
/// DAY LA LAN DUY NHAT TOAN BO CONG CU CHAM TOI INTERNET. Go gon vao mot lop
/// de nguoi ra soat bao mat kiem chung duoc dieu do trong vai giay - cung
/// nguyen tac voi viec moi lenh goi WMI/Registry nam gon trong WindowsAdapters.
///
/// Khong gui bat ky thong tin nao ve may duoc quet: chi mot yeu cau GET den
/// GitHub. GitHub, nhu moi may chu web, se thay dia chi IP va phien ban trong
/// chuoi User-Agent - dieu nay duoc noi ro trong PRIVACY.md.
/// </summary>
public sealed class GitHubUpdateFeed : IUpdateFeed
{
    private const string LatestReleaseApi =
        "https://api.github.com/repos/tsumind-org/tsuswico/releases/latest"; // GHLINK-MAY: hỏi phiên bản mới, tắt bằng --no-update-check

    private readonly TimeSpan _timeout;
    private readonly string _userAgent;

    public GitHubUpdateFeed(string currentVersion, TimeSpan? timeout = null)
    {
        // Thoi gian cho NGAN co chu dich: nguoi dung dang doi de quet may, khong
        // duoc bat ho ngoi nhin man hinh trong khi ta doi mot may chu co the
        // dang bi tuong lua chan im lang.
        _timeout = timeout ?? TimeSpan.FromSeconds(6);
        _userAgent = $"TsuSwico/{currentVersion}";
    }

    public ReleaseInfo? GetLatest(out string? failureReason)
    {
        failureReason = null;
        try
        {
            using var http = new HttpClient { Timeout = _timeout };
            http.DefaultRequestHeaders.Add("User-Agent", _userAgent);
            http.DefaultRequestHeaders.Add("Accept", "application/vnd.github+json");

            using var response = http.GetAsync(LatestReleaseApi).GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
            {
                failureReason = Loc.T($"GitHub trả về mã {(int)response.StatusCode}.", $"GitHub returned status {(int)response.StatusCode}.");
                return null;
            }

            var json = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            return GitHubReleaseParser.Parse(json, out failureReason);
        }
        catch (HttpRequestException ex) { failureReason = Loc.T($"Không kết nối được tới GitHub: {ex.Message}", $"Could not connect to GitHub: {ex.Message}"); }
        catch (TaskCanceledException) { failureReason = Loc.T($"Quá thời gian chờ ({_timeout.TotalSeconds:0} giây).", $"Timed out ({_timeout.TotalSeconds:0} seconds)."); }
        catch (JsonException ex) { failureReason = Loc.T($"Dữ liệu trả về không hợp lệ: {ex.Message}", $"Invalid response data: {ex.Message}"); }
        return null;
    }

}

/// <summary>
/// Xac dinh ban dang chay la ban DA CAI hay ban PORTABLE.
///
/// KHONG CHAM TOI MANG - chi mot phep kiem tra su ton tai cua mot tep tren dia.
/// De o day de moi thu lien quan toi cap nhat nam canh nhau; loi cam ket trong
/// PRIVACY.md la "moi ma CHAM MANG nam trong tep nay", khong phai chieu nguoc lai.
///
/// Cach nhan biet: Inno Setup luon dat trinh go cai <c>unins000.exe</c> canh
/// ung dung khi cai. Ban portable giai nen tu .zip thi khong co tep do.
///
/// Doan nham ve phia nao thi hong the nao:
/// - doan nham ban CAI thanh PORTABLE -> nguoi dung phai tu tai, phien hon
///   nhung khong hong gi;
/// - doan nham ban PORTABLE thanh CAI -> chay file setup, cai them mot ban vao
///   Program Files, ban tren USB van cu, va nguoi dung bi chan mai mai.
/// Nen khi khong chac chan, mac dinh la PORTABLE.
/// </summary>
[SupportedOSPlatform("windows")]
public static class InstallKindDetector
{
    /// <summary>Ten trinh go cai do Inno Setup sinh ra trong thu muc ung dung.</summary>
    public const string UninstallerName = "unins000.exe";

    public static InstallKind Detect()
    {
        try
        {
            var exe = Environment.ProcessPath;
            var dir = string.IsNullOrWhiteSpace(exe) ? null : Path.GetDirectoryName(exe);
            if (string.IsNullOrWhiteSpace(dir)) return InstallKind.Portable;

            return File.Exists(Path.Combine(dir, UninstallerName))
                ? InstallKind.Installed
                : InstallKind.Portable;
        }
        catch (IOException) { return InstallKind.Portable; }
        catch (UnauthorizedAccessException) { return InstallKind.Portable; }
    }
}

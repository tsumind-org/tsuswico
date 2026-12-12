using System.Text.RegularExpressions;
using Xunit;

namespace TsuMind.Audit.Tests;

/// <summary>
/// PRODUCT_POLICY 3.9 (GP1, HD-0099): CLI khong co nut Ung ho va KHONG co loi mo URL ra ngoai app. Canh bang van ban nguon
/// de mot loi mo URL moi (kem modal + danh sach trang) khong the lot vao im lang - them loi ra thi phai sua test nay co chu y.
/// </summary>
public class LoiRaNgoaiAppTests
{
    private static string RepoRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !Directory.Exists(Path.Combine(d.FullName, "src"))) d = d.Parent;
        return d?.FullName ?? throw new DirectoryNotFoundException("src");
    }

    private static IEnumerable<(string File, string Text)> Sources()
    {
        var src = Path.Combine(RepoRoot(), "src");
        foreach (var f in Directory.EnumerateFiles(src, "*.cs", SearchOption.AllDirectories))
        {
            if (f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") ||
                f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")) continue;
            yield return (Path.GetRelativePath(src, f), File.ReadAllText(f));
        }
    }

    // Tep duoc phep chua URL http(s): kiem tra phien ban (GitHub), hang so ten mien, namespace XML cua XLSX.
    private static readonly string[] UrlAllowed = { "UpdateAdapters.cs", "Domains.cs", "XlsxWriter.cs" };
    // Tep duoc phep goi Process.Start/ShellExecute: chay DISM/SFC..., cai ban cap nhat, mo bao cao cuc bo.
    private static readonly string[] ProcAllowed = { "WindowsAdapters.cs", "UpdateAdapters.cs", "SystemBrowser.cs" };

    private static string StripComments(string t)
        => Regex.Replace(Regex.Replace(t, @"/\*.*?\*/", "", RegexOptions.Singleline), @"(?<!:)//[^\n]*", "");

    [Fact]
    public void Chuoi_URL_http_chi_o_tep_duoc_phep()
    {
        var bad = Sources().Where(s => !UrlAllowed.Contains(Path.GetFileName(s.File)) &&
                                       Regex.IsMatch(StripComments(s.Text), @"https?://", RegexOptions.IgnoreCase))
                           .Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "URL moi ra ngoai app phai qua modal + danh sach trang (3.9) va duoc khai o day: " + string.Join(", ", bad));
    }

    [Fact]
    public void Process_Start_va_ShellExecute_chi_o_tep_duoc_phep()
    {
        var pat = new Regex(@"Process\.Start\s*\(|ShellExecute|new\s+ProcessStartInfo|Launcher\.Launch", RegexOptions.IgnoreCase);
        var bad = Sources().Where(s => !ProcAllowed.Contains(Path.GetFileName(s.File)) && pat.IsMatch(StripComments(s.Text)))
                           .Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "Mo tien trinh/URL ngoai danh sach tep duoc phep: " + string.Join(", ", bad));
    }

    [Fact]
    public void Khong_co_ham_mo_URL_o_tep_duoc_phep()
    {
        var pat = new Regex(@"\bOpen(Url|Uri|Link|Browser|Store)\w*\s*\(|static\s+\w+\s+Open\s*\(\s*(Uri|string\s+url)\b", RegexOptions.IgnoreCase);
        var bad = Sources().Where(s => pat.IsMatch(StripComments(s.Text))).Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "Ham mo URL: " + string.Join(", ", bad));
    }

    [Fact]
    public void Kenh_ung_ho_cua_CLI_khong_ton_tai()
    {
        // CLI khong co giao dien nguoi dung: nut Ung ho = na (PRODUCT_POLICY 3.7). Khong duoc co lien ket tsumind.com/ung-ho trong ma chay.
        var bad = Sources().Where(s => s.Text.Contains("/ung-ho", StringComparison.Ordinal)).Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "CLI khong co nut Ung ho: " + string.Join(", ", bad));
    }

    [Theory]
    [InlineData("login")]
    [InlineData("logout")]
    [InlineData("account")]
    public void Lenh_tai_khoan_da_go(string word)
        => Assert.Throws<ArgumentException>(() => TsuMind.Audit.Core.Cli.CliOptions.Parse(new[] { word }));
}

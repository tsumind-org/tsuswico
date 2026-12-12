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

    [Fact]
    public void Khong_co_ham_mo_Uri_ra_ngoai_app()
    {
        var bad = Sources().Where(s => Regex.IsMatch(s.Text, @"static\s+bool\s+Open\s*\(\s*Uri\b")).Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "Loi mo URL ra ngoai app phai qua modal + danh sach trang (3.9): " + string.Join(", ", bad));
    }

    [Fact]
    public void Process_Start_khong_nhan_URL_http_hoac_scheme_cua_hang()
    {
        var pat = new Regex(@"Process\.Start\([^;]*(https?://|ms-windows-store:|market:|itms-apps:|mailto:)", RegexOptions.IgnoreCase);
        var bad = Sources().Where(s => pat.IsMatch(s.Text)).Select(s => s.File).ToList();
        Assert.True(bad.Count == 0, "Process.Start voi URL: " + string.Join(", ", bad));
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

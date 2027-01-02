using System.Text.RegularExpressions;

namespace TsuMind.Audit.Tests;

/// <summary>Bo cai chi co tieng Viet (PRODUCT_POLICY.md muc 1, PACKAGING.md muc 3.2).</summary>
public class InstallerLanguageTests
{
    private static readonly string Dir = Path.Combine(FindRepoRoot(), "packaging", "innosetup");

    private static string FindRepoRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "packaging", "innosetup", "swico.iss"))) d = d.Parent;
        return d?.FullName ?? throw new InvalidOperationException("khong tim thay goc repo");
    }

    [Fact]
    public void Bo_cai_chi_khai_bao_tieng_Viet()
    {
        var iss = File.ReadAllText(Path.Combine(Dir, "swico.iss")).ReplaceLineEndings("\n");
        var languages = Regex.Matches(iss, "^Name: .*MessagesFile: .*$", RegexOptions.Multiline).Select(m => m.Value).ToArray();
        Assert.Equal("Name: \"vi\"; MessagesFile: \"Vietnamese.isl\"", Assert.Single(languages));
        Assert.DoesNotMatch(new Regex("^en\\.", RegexOptions.Multiline), iss);
    }

    [Fact]
    public void Ban_dich_co_BOM_va_nhan_nut_tieng_Viet()
    {
        var bytes = File.ReadAllBytes(Path.Combine(Dir, "Vietnamese.isl"));
        // Khong co BOM thi ISCC co the doc theo bang ma 1258 va lam hong dau tieng Viet.
        Assert.True(bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }), "Vietnamese.isl phai la UTF-8 co BOM");
        var isl = System.Text.Encoding.UTF8.GetString(bytes).ReplaceLineEndings("\n");
        foreach (var key in new[] { "ButtonNext", "ButtonBack", "ButtonInstall", "ButtonCancel", "ButtonFinish", "SetupAppTitle", "UninstallAppTitle" })
        {
            var value = Regex.Match(isl, "^" + key + "=(.+)$", RegexOptions.Multiline).Groups[1].Value;
            Assert.True(value.Any(c => c > 127), key + " chua phai tieng Viet: " + value);
        }
    }
}

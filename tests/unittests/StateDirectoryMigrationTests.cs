using TsuMind.Audit.Core.Pro;

namespace TsuMind.Audit.Tests;

/// <summary>
/// TM7 B8: chuyen thu muc du lieu <c>tsudev\tsuswico</c> -> <c>TsuMIND\TsuSwico</c> lan chay dau. Cho cu GIU (TM11 moi TMNC-EXCEPTION: ten/duong dan cu
/// go), cai dat/phien cu doc duoc o cho moi, hang C khong tao tep khi khong co gi de chuyen, dang xuat xoa ca hai.
/// </summary>
public sealed class StateDirectoryMigrationTests : IDisposable
{
    private readonly TempDir root = new();
    private string NewDir => Path.Combine(root.Path, "TsuMIND", "TsuSwico");
    private string OldDir => Path.Combine(root.Path, "tsudev", "tsuswico"); // TMNC-EXCEPTION: cho du lieu cu

    public void Dispose() => root.Dispose();

    private void SeedOld(params (string Name, string Text)[] files)
    {
        Directory.CreateDirectory(OldDir);
        foreach (var (name, text) in files) File.WriteAllText(Path.Combine(OldDir, name), text);
    }

    [Fact]
    public void Khong_co_cho_cu_thi_khong_tao_gi()
    {
        Assert.Equal(StateDirectoryMigration.Outcome.NoLegacy, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.False(Directory.Exists(root.Path));
    }

    [Fact]
    public void Chep_du_lieu_cu_sang_cho_moi_giu_cho_cu_va_danh_dau()
    {
        SeedOld((ProAccountStore.RefreshTokenFile, "ma-hoa"), (ProAccountStore.AccountFile, "{\"sub\":\"u1\"}"),
                (InstallationIdStore.FileName, "id-1"), (LocalStateStore.FileName, "{}"),
                (ProAccountStore.LockFile, ""), ("rac.tmp", "x"));

        Assert.Equal(StateDirectoryMigration.Outcome.Migrated, StateDirectoryMigration.Migrate(NewDir, OldDir));

        Assert.Equal("ma-hoa", File.ReadAllText(Path.Combine(NewDir, ProAccountStore.RefreshTokenFile)));
        Assert.Equal("id-1", File.ReadAllText(Path.Combine(NewDir, InstallationIdStore.FileName)));
        Assert.True(File.Exists(Path.Combine(NewDir, LocalStateStore.FileName)));
        Assert.False(File.Exists(Path.Combine(NewDir, ProAccountStore.LockFile)));   // tep khoa, tep la: khong chep
        Assert.False(File.Exists(Path.Combine(NewDir, "rac.tmp")));
        Assert.Empty(Directory.GetFiles(NewDir, "*.dang-chuyen"));
        // Cho cu con nguyen + co tep danh dau
        Assert.Equal("ma-hoa", File.ReadAllText(Path.Combine(OldDir, ProAccountStore.RefreshTokenFile)));
        Assert.True(File.Exists(Path.Combine(OldDir, StateDirectoryMigration.MarkerFile)));
    }

    [Fact]
    public void Phien_cu_doc_duoc_qua_store_o_cho_moi()
    {
        var protector = new FakeProtector();
        new ProAccountStore(OldDir, protector).SaveRefreshToken("rt-cu");
        StateDirectoryMigration.Migrate(NewDir, OldDir);
        var store = new ProAccountStore(NewDir, protector);
        Assert.True(store.HasSession);
        Assert.Equal("rt-cu", store.ReadRefreshToken());
    }

    [Fact]
    public void Cho_moi_da_co_du_lieu_thi_khong_dong_vao()
    {
        SeedOld((InstallationIdStore.FileName, "id-cu"));
        Directory.CreateDirectory(NewDir);
        File.WriteAllText(Path.Combine(NewDir, InstallationIdStore.FileName), "id-moi");

        Assert.Equal(StateDirectoryMigration.Outcome.NewInUse, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.Equal("id-moi", File.ReadAllText(Path.Combine(NewDir, InstallationIdStore.FileName)));
        Assert.False(File.Exists(Path.Combine(OldDir, StateDirectoryMigration.MarkerFile)));
    }

    [Fact]
    public void Da_danh_dau_thi_khong_chep_lai_sau_khi_cho_moi_bi_xoa()
    {
        SeedOld((InstallationIdStore.FileName, "id-1"));
        StateDirectoryMigration.Migrate(NewDir, OldDir);
        Directory.Delete(NewDir, recursive: true);

        Assert.Equal(StateDirectoryMigration.Outcome.AlreadyMigrated, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.False(Directory.Exists(NewDir));
    }

    [Fact]
    public void Lan_truoc_dut_giua_chung_thi_chep_tiep_phan_thieu_khong_ghi_de()
    {
        SeedOld((InstallationIdStore.FileName, "id-1"), (LocalStateStore.FileName, "{\"cu\":1}"));
        Directory.CreateDirectory(NewDir);                         // lan truoc: chep xong 1 tep + 1 tep tam do dang
        File.WriteAllText(Path.Combine(NewDir, InstallationIdStore.FileName), "id-1");
        File.WriteAllText(Path.Combine(NewDir, LocalStateStore.FileName + ".dang-chuyen"), "{");
        File.WriteAllText(Path.Combine(NewDir, StateDirectoryMigration.ProgressFile), "");

        Assert.Equal(StateDirectoryMigration.Outcome.Migrated, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.Equal("{\"cu\":1}", File.ReadAllText(Path.Combine(NewDir, LocalStateStore.FileName)));
        Assert.False(File.Exists(Path.Combine(NewDir, StateDirectoryMigration.ProgressFile)));
        Assert.True(File.Exists(Path.Combine(OldDir, StateDirectoryMigration.MarkerFile)));
    }

    [Fact]
    public void Cho_moi_rong_van_chuyen_duoc()
    {
        SeedOld((InstallationIdStore.FileName, "id-1"));
        Directory.CreateDirectory(NewDir);
        Assert.Equal(StateDirectoryMigration.Outcome.Migrated, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.Equal(new[] { InstallationIdStore.FileName }, Directory.GetFiles(NewDir).Select(Path.GetFileName).ToArray());
    }

    [Fact]
    public void Chi_co_tep_la_o_cho_cu_thi_coi_nhu_khong_co()
    {
        SeedOld(("ghi-chu.txt", "khong phai du lieu app"));
        Assert.Equal(StateDirectoryMigration.Outcome.NoLegacy, StateDirectoryMigration.Migrate(NewDir, OldDir));
        Assert.False(Directory.Exists(NewDir));
    }

    [Fact]
    public void Dang_xuat_xoa_ca_cho_cu_va_thu_muc_cha_rong()
    {
        SeedOld((ProAccountStore.RefreshTokenFile, "ma-hoa"), (InstallationIdStore.FileName, "id-1"));
        StateDirectoryMigration.Migrate(NewDir, OldDir);

        StateDirectoryMigration.ClearLegacy(OldDir);

        Assert.False(Directory.Exists(OldDir));
        Assert.False(Directory.Exists(Path.GetDirectoryName(OldDir)));
        Assert.True(File.Exists(Path.Combine(NewDir, InstallationIdStore.FileName)));   // cho moi do ClearAll lo
    }

    [Fact]
    public void Dang_xuat_giu_tep_la_cua_nguoi_dung_o_cho_cu()
    {
        SeedOld((InstallationIdStore.FileName, "id-1"), ("ghi-chu.txt", "cua nguoi dung"));
        StateDirectoryMigration.ClearLegacy(OldDir);
        Assert.True(File.Exists(Path.Combine(OldDir, "ghi-chu.txt")));
        Assert.False(File.Exists(Path.Combine(OldDir, InstallationIdStore.FileName)));
    }

    [Fact]
    public void Cho_moi_mac_dinh_la_TsuMIND_TsuSwico()
    {
        Assert.EndsWith(Path.Combine("TsuMIND", "TsuSwico"), ProContract.DefaultStateDirectory(), StringComparison.Ordinal);
        Assert.EndsWith(Path.Combine("tsudev", "tsuswico"), ProContract.LegacyStateDirectory(), StringComparison.Ordinal); // TMNC-EXCEPTION
    }

    private sealed class FakeProtector : ITokenProtector
    {
        public byte[] Protect(byte[] plaintext) => plaintext.Reverse().ToArray();
        public byte[]? Unprotect(byte[] ciphertext) => ciphertext.Reverse().ToArray();
    }
}

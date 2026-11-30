namespace TsuMind.Audit.Core.Pro;

/// <summary>
/// Buoc chuyen thu muc du lieu lan chay dau sau doi ten TsuDEV -> TsuMIND (TM7 B8, TSUMIND_MIGRATION muc 0.5): TMNC-EXCEPTION: ten/duong dan cu
/// <c>%LOCALAPPDATA%\tsudev\tsuswico\</c> (cu) -> <c>%LOCALAPPDATA%\TsuMIND\TsuSwico\</c> (moi). TMNC-EXCEPTION: ten/duong dan cu
///
/// Quy tac: cho moi TRONG va cho cu CO tep ⇒ CHEP (khong di chuyen) sang cho moi; cho cu giu nguyen toi TM11, chi
/// them tep danh dau <see cref="MarkerFile"/> de khong chep lai lan nua. Refresh token DPAPI chep sang van giai ma
/// duoc (cung tai khoan Windows, entropy khong doi).
///
/// BAT BIEN hang C (ProOfflineGuardTests): khong co cho cu ⇒ khong tao thu muc/tep nao. Chep vao thu muc tam canh
/// cho moi roi doi ten mot lan ⇒ dut giua chung khong de lai cho moi "co tep nhung thieu" (lan sau se thu lai).
/// </summary>
public static class StateDirectoryMigration
{
    /// <summary>Tep danh dau trong cho CU: da chep sang cho moi, khong chep lai.</summary>
    public const string MarkerFile = "DA-CHUYEN-SANG-TSUMIND.txt";

    private const string StagingSuffix = ".dang-chuyen";

    /// <summary>Ket qua buoc chuyen (ghi nhat ky, test).</summary>
    public enum Outcome
    {
        /// <summary>Cho moi da co du lieu - dung cho moi, khong dong vao cho cu.</summary>
        NewInUse,
        /// <summary>Khong co cho cu (cai moi / chua tung dang nhap) - khong tao gi.</summary>
        NoLegacy,
        /// <summary>Cho cu da danh dau chuyen roi (vd. nguoi dung dang xuat o ban moi) - khong chep lai.</summary>
        AlreadyMigrated,
        /// <summary>Da chep du lieu cu sang cho moi.</summary>
        Migrated,
        /// <summary>Loi doc/ghi dia - giu nguyen hien trang, lan chay sau thu lai.</summary>
        Failed
    }

    public static Outcome Migrate(string newDirectory, string legacyDirectory)
    {
        try
        {
            if (HasAnyFile(newDirectory)) return Outcome.NewInUse;
            if (!Directory.Exists(legacyDirectory)) return Outcome.NoLegacy;
            if (File.Exists(Path.Combine(legacyDirectory, MarkerFile))) return Outcome.AlreadyMigrated;

            var files = Directory.GetFiles(legacyDirectory).Where(IsDataFile).ToArray();
            if (files.Length == 0) return Outcome.NoLegacy;

            var staging = newDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + StagingSuffix;
            if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);   // lan truoc dut giua chung
            Directory.CreateDirectory(staging);
            foreach (var f in files) File.Copy(f, Path.Combine(staging, Path.GetFileName(f)));

            if (Directory.Exists(newDirectory)) Directory.Delete(newDirectory);   // rong (HasAnyFile = false)
            Directory.Move(staging, newDirectory);

            File.WriteAllText(Path.Combine(legacyDirectory, MarkerFile),
                "Du lieu da chep sang " + newDirectory + " (doi ten TsuDEV -> TsuMIND). Thu muc nay giu lai de tuong thich," + // TMNC-EXCEPTION: ten cu
                " se xoa o ban sau.\r\n");
            return Outcome.Migrated;
        }
        catch (IOException) { return Outcome.Failed; }
        catch (UnauthorizedAccessException) { return Outcome.Failed; }
    }

    /// <summary>
    /// "Dang xuat va xoa du lieu cuc bo" phai xoa CA cho cu: neu khong, ban sao refresh token o cho cu van nam tren
    /// dia sau khi nguoi dung tuong da xoa. Xoa moi tep du lieu cua app + tep danh dau, roi thu muc rong (ca cha
    /// <c>tsudev\</c> neu rong). TMNC-EXCEPTION: ten/duong dan cu
    /// </summary>
    public static void ClearLegacy(string legacyDirectory)
    {
        try
        {
            if (!Directory.Exists(legacyDirectory)) return;
            foreach (var f in Directory.GetFiles(legacyDirectory).Where(f => IsDataFile(f) || Path.GetFileName(f) == MarkerFile))
                File.Delete(f);
            DeleteIfEmpty(legacyDirectory);
            if (Path.GetDirectoryName(legacyDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)) is { } parent)
                DeleteIfEmpty(parent);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    /// <summary>Chi cac tep cua app (ProAccountStore + InstallationIdStore + LocalStateStore); bo tep khoa, tep tam.</summary>
    private static bool IsDataFile(string path) => Path.GetFileName(path) is
        ProAccountStore.RefreshTokenFile or ProAccountStore.EntitlementFile or ProAccountStore.JwksFile or
        ProAccountStore.AccountFile or InstallationIdStore.FileName or LocalStateStore.FileName;

    private static bool HasAnyFile(string dir) => Directory.Exists(dir) && Directory.EnumerateFiles(dir).Any();

    private static void DeleteIfEmpty(string dir)
    {
        if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any()) Directory.Delete(dir);
    }
}

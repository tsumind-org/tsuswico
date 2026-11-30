namespace TsuMind.Audit.Core.Pro;

/// <summary>
/// Buoc chuyen thu muc du lieu lan chay dau sau doi ten TsuDEV -> TsuMIND (TM7 B8, TSUMIND_MIGRATION muc 0.5): TMNC-EXCEPTION: ten/duong dan cu
/// <c>%LOCALAPPDATA%\tsudev\tsuswico\</c> (cu) -> <c>%LOCALAPPDATA%\TsuMIND\TsuSwico\</c> (moi). TMNC-EXCEPTION: ten/duong dan cu
///
/// Quy tac: cho moi TRONG va cho cu CO tep ⇒ CHEP (khong di chuyen) sang cho moi; cho cu giu nguyen toi TM11, chi
/// them tep danh dau <see cref="MarkerFile"/> de khong chep lai lan nua. Refresh token DPAPI chep sang van giai ma
/// duoc (cung tai khoan Windows, entropy khong doi).
///
/// BAT BIEN hang C (ProOfflineGuardTests): khong co cho cu ⇒ khong tao thu muc/tep nao. Tep danh dau chi ghi khi
/// da chep DU ⇒ dut giua chung thi lan sau chep tiep phan con thieu, khong ghi de tep da co.
/// </summary>
public static class StateDirectoryMigration
{
    /// <summary>Tep danh dau trong cho CU: da chep sang cho moi, khong chep lai.</summary>
    public const string MarkerFile = "DA-CHUYEN-SANG-TSUMIND.txt";

    private const string TempSuffix = ".dang-chuyen";

    /// <summary>Tep tien trinh trong cho MOI: co mat ⇒ lan chuyen truoc chua xong, duoc chep tiep.</summary>
    public const string ProgressFile = "DANG-CHUYEN-TU-BAN-CU.txt";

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

    /// <param name="onError">Nhan loi doc/ghi khi ket qua la <see cref="Outcome.Failed"/> (de ghi nhat ky).</param>
    public static Outcome Migrate(string newDirectory, string legacyDirectory, Action<Exception>? onError = null)
    {
        try
        {
            if (!Directory.Exists(legacyDirectory)) return HasAnyFile(newDirectory) ? Outcome.NewInUse : Outcome.NoLegacy;
            if (File.Exists(Path.Combine(legacyDirectory, MarkerFile))) return Outcome.AlreadyMigrated;

            var files = Directory.GetFiles(legacyDirectory).Where(IsDataFile).ToArray();
            if (files.Length == 0) return HasAnyFile(newDirectory) ? Outcome.NewInUse : Outcome.NoLegacy;
            // Cho moi da co du lieu ma KHONG co tep tien trinh: nguoi dung da dung ban moi tu truoc - khong tron du
            // lieu hai noi. Co tep tien trinh ⇒ lan chuyen truoc dut giua chung ⇒ chep tiep.
            var progress = Path.Combine(newDirectory, ProgressFile);
            if (HasAnyFile(newDirectory) && !File.Exists(progress)) return Outcome.NewInUse;

            // Chep TUNG tep: ghi tam roi doi ten (File.Move cung o dia), KHONG ghi de tep da co. Khong doi ten ca
            // thu muc (Directory.Move): tren Windows de that bai khi trinh diet virus dang giu tep vua ghi.
            Directory.CreateDirectory(newDirectory);
            File.WriteAllText(progress, "");
            foreach (var f in files)
            {
                var target = Path.Combine(newDirectory, Path.GetFileName(f));
                if (File.Exists(target)) continue;
                var tmp = target + TempSuffix;
                File.Copy(f, tmp, overwrite: true);
                File.Move(tmp, target);
            }

            File.WriteAllText(Path.Combine(legacyDirectory, MarkerFile),
                "Du lieu da chep sang " + newDirectory + " (doi ten TsuDEV -> TsuMIND). Thu muc nay giu lai de tuong thich," + // TMNC-EXCEPTION: ten cu
                " se xoa o ban sau.\r\n");
            File.Delete(progress);
            return Outcome.Migrated;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            onError?.Invoke(ex);
            return Outcome.Failed;
        }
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

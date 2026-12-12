; ============================================================================
;  TsuSwico - kich ban dong goi Inno Setup 6
;
;  Bien dich:
;     iscc /DAppVersion=26.8.1901 packaging\innosetup\swico.iss
;
;  Phien ban duoc TRUYEN VAO tu ben ngoai (/DAppVersion=...) chu khong viet
;  cung o day. Nguon su that duy nhat ve phien ban la Directory.Build.props;
;  script phat hanh doc tu do roi truyen sang. Viet cung se co ngay lech nhau.
; ============================================================================

#ifndef AppVersion
  #define AppVersion "26.8.1901"
#endif

#define AppName        "TsuSwico"
#define AppPublisher   "TsuMIND"
#define AppUrl         "https://github.com/tsumind-org/tsuswico"
#define AppExeName     "swico.exe"
#define SourceExe      "..\..\publish\" + AppExeName

[Setup]
; AppId KHONG BAO GIO duoc doi. Windows dua vao GUID nay de nhan ra ban cai
; cu khi nang cap va khi go cai dat. Doi GUID = tao ra mot san pham thu hai
; song song tren may nguoi dung.
AppId={{7C4E9B2A-5D31-4F86-9A0C-3E8B1D6F2A47}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL=https://swico.tsumind.com
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
VersionInfoVersion={#AppVersion}.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} Setup
VersionInfoCopyright=Copyright (C) 2026 {#AppPublisher}

; Cai THEO NGUOI DUNG vao nhom TsuMIND (INSTALL_LOCATIONS.md muc 1 + 3, GP/RI1): khong UAC khi cai/cap nhat.
; {userpf} = %LOCALAPPDATA%\Programs khi PrivilegesRequired=lowest.
DefaultDirName={userpf}\TsuMIND\{#AppName}
DefaultGroupName=TsuMIND
DisableProgramGroupPage=yes
AllowNoIcons=yes

; Bo cai KHONG can quyen Administrator (INSTALL_LOCATIONS.md muc 1). swico.exe tu doi quyen khi CHAY (app.manifest:
; requireAdministrator) de doc ban quyen/Defender/DISM - do la yeu cau cua cong cu, khong phai cua viec cai dat.
PrivilegesRequired=lowest
; "x64compatible" chi co tu Inno Setup 6.3 tro len; ban cu hon dung "x64".
; Runner cua GitHub co the mang bat ky ban 6.x nao, nen phai do phien ban thay
; vi gia dinh - viet cung mot trong hai gia tri se lam ISCC bao loi o ban kia.
#if Ver >= EncodeVer(6,3,0,0)
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#else
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
#endif
MinVersion=10.0

LicenseFile=..\..\EULA.txt
; Trinh cai dat hien file nay nhu VAN BAN THUAN. Dung .md o day se hien nguyen
; cac dau markdown, nen cho tro toi ban .txt sinh rieng cho trinh cai dat.
InfoAfterFile=SAU-KHI-CAI.txt
OutputDir=..\output
;  Ten file cai dat theo .standards/docs/DESIGN_SYSTEM.md muc 6:
;     {ten-app}_{YY}.{M}.{DD}{NN}_{arch}-setup.exe
;  Chuc nang tu cap nhat tim file cai dat THEO TEN, nen ten o day phai khop
;  voi ReleaseName.InstallerFileName trong ma nguon. Doi mot ben ma quen ben
;  kia thi cap nhat hong IM LANG - xem docs/VERSIONING.md.
OutputBaseFilename=tsuswico_{#AppVersion}_windows-x64-setup
; Icon + anh trinh thuat si SINH tu MOT anh goc boi website/scripts/brand-assets.mjs
; (assets/brand/, CI chay --check) - KHONG sua tay, KHONG cat tay (BRAND_ASSETS.md muc 14-15).
; Exe dung CHUNG app.ico (TsuMind.Audit.Cli.csproj) nen icon exe va icon bo cai khong the lech.
; Thieu tep thi DUNG bien dich: truoc day "#if FileExists" am tham bo icon/anh -> bo cai
; phat hanh ra mang icon mac dinh cua Inno ma khong cong nao bao.
#define Brand "..\..\assets\brand\app\"
#if !FileExists(AddBackslash(SourcePath) + Brand + "app.ico")
  #error Thieu assets/brand/app/app.ico - chay: node website/scripts/brand-assets.mjs
#endif
SetupIconFile={#Brand}app.ico

; Nhieu co cho man hinh HiDPI: Setup tu chon anh khop vung anh nhat. BMP 24-bit vi moi
; ban Inno 6.x deu doc; day co phu ca bang co truoc 6.6.0 lan tu 6.6.0 (brand.json "installer").
WizardImageFile={#Brand}wizard-large-164x314.bmp,{#Brand}wizard-large-202x386.bmp,{#Brand}wizard-large-269x515.bmp,{#Brand}wizard-large-336x643.bmp,{#Brand}wizard-large-430x824.bmp
WizardSmallImageFile={#Brand}wizard-small-58x58.bmp,{#Brand}wizard-small-77x77.bmp,{#Brand}wizard-small-97x97.bmp,{#Brand}wizard-small-124x124.bmp
; Payload (swico.exe) nay KHONG con duoc nen san ben trong nua - xem ghi chu
; trong TsuMind.Audit.Cli.csproj - nen buoc nen o day moi thuc su co tac dung.
; lzma2/max cham khi DONG GOI nhung giai nen nhanh nhu cac muc khac, ma nguoi
; dung chi cam nhan toc do giai nen.
Compression=lzma2/max
; KHONG nen solid: v26.11.2201 dung solid bi 2/74 engine hoc may (APEX, DeepInstinct) gan co nham tren VirusTotal trong
; khi swico.exe ben trong 0/70 va ban zip 0/74. tsucontact do 22/11/2026: lzma2/max khong solid = 0/74 (ISS-20261121-2340-3857
; trong AKB). Payload gan nhu chi mot tep exe nen solid hau nhu khong giam dung luong. docs/store/antivirus.md.
SolidCompression=no
WizardStyle=modern
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExeName}
CloseApplications=yes
RestartApplications=no

[Languages]
; Vietnamese.isl la ban dich DO CONG DONG DONG GOP, KHONG nam trong ban cai
; Inno Setup 6 mac dinh (chi tai rieng tu jrsoftware.org/files/istrans/).
; Vi vay file duoc kem thang trong repo - neu tro toi "compiler:Languages\..."
; thi ISCC se bao loi tren may sach va tren runner cua GitHub.
Name: "en"; MessagesFile: "compiler:Default.isl"
#if FileExists(AddBackslash(SourcePath) + "Vietnamese.isl")
Name: "vi"; MessagesFile: "Vietnamese.isl"
#endif

[CustomMessages]
vi.AddToPathTask=Thêm vào biến môi trường PATH (chạy được lệnh "swico" từ mọi thư mục)
en.AddToPathTask=Add to PATH environment variable (run "swico" from any directory)
vi.DesktopIconTask=Tạo lối tắt ngoài Màn hình nền
en.DesktopIconTask=Create a desktop shortcut
vi.LaunchAfterInstall=Chạy thử %1 ngay bây giờ
en.LaunchAfterInstall=Run %1 now
vi.OldMachineWideInstall=Phát hiện bản TsuSwico cũ cài cho cả máy (Program Files). Bản mới cài theo người dùng, không cần quyền quản trị.%n%nGỡ bản cũ ngay bây giờ? (Báo cáo đã quét không bị xoá.)
vi.ViewReadme=Xem hướng dẫn sử dụng
en.OldMachineWideInstall=An older machine-wide TsuSwico (Program Files) was found. The new version installs per user and needs no administrator rights.%n%nUninstall the old one now? (Scan reports are not deleted.)
en.ViewReadme=View the user guide

[Tasks]
Name: "addtopath"; Description: "{cm:AddToPathTask}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce
Name: "desktopicon"; Description: "{cm:DesktopIconTask}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceExe}";              DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\LICENSE";             DestDir: "{app}"; DestName: "LICENSE.txt";  Flags: ignoreversion
Source: "..\..\NOTICE";              DestDir: "{app}"; DestName: "NOTICE.txt";   Flags: ignoreversion
Source: "..\..\EULA.txt";            DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\PRIVACY.md";          DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\THIRD-PARTY-NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\README.md";           DestDir: "{app}"; Flags: ignoreversion
Source: "SAU-KHI-CAI.txt";           DestDir: "{app}"; Flags: ignoreversion

[InstallDelete]
; TM7 (30/11/2026): ten hien thi "Tsu Swico" -> "TsuSwico". Ban cu da tao loi tat ten cu; cai de len thi TMNC-EXCEPTION
; xoa chung de khong con hai loi tat trung nhau (AppId giu nguyen nen thu muc cai + nhom Start Menu cu van dung).
Type: files; Name: "{group}\Tsu Swico.lnk"
Type: files; Name: "{group}\Gỡ cài đặt Tsu Swico.lnk"
Type: files; Name: "{group}\Uninstall Tsu Swico.lnk"
Type: files; Name: "{autodesktop}\Tsu Swico.lnk"

[Icons]
Name: "{group}\{#AppName}";                 Filename: "{app}\{#AppExeName}"
Name: "{group}\{cm:ViewReadme}";            Filename: "{app}\README.md"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";           Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Registry]
; Them {app} vao PATH cua NGUOI DUNG (HKCU). Kiem tra truoc bang NeedsAddPath() de
; khong noi trung duong dan khi nguoi dung cai de len ban cu.
Root: HKCU; Subkey: "Environment"; \
    ValueType: expandsz; ValueName: "Path"; ValueData: "{olddata};{app}"; \
    Tasks: addtopath; Check: NeedsAddPath(ExpandConstant('{app}'))

[Run]
Filename: "{app}\{#AppExeName}"; Parameters: "--help"; \
    Description: "{cm:LaunchAfterInstall,{#AppName}}"; \
    Flags: postinstall nowait skipifsilent runascurrentuser

[UninstallDelete]
; Chi xoa thu muc rong con lai. TUYET DOI khong dong toi cac thu muc ket qua
; ra quet - do la du lieu cua nguoi dung, khong phai cua trinh cai dat.
Type: dirifempty; Name: "{app}"

[Code]
{ Kiem tra duong dan da co trong PATH chua. So sanh co bao boc dau cham phay
  va chu thuong hai dau de tranh khop nham voi duong dan chi trung mot phan. }
function NeedsAddPath(Param: string): Boolean;
var
  OrigPath: string;
begin
  if not RegQueryStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', OrigPath)
  then begin
    Result := True;
    Exit;
  end;
  Result := Pos(';' + Lowercase(Param) + ';', ';' + Lowercase(OrigPath) + ';') = 0;
end;

{ Go cai dat: rut duong dan khoi PATH de khong de lai rac. }
procedure RemoveFromPath(Param: string);
var
  OrigPath, NewPath: string;
  P: Integer;
begin
  if not RegQueryStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', OrigPath)
  then Exit;

  NewPath := ';' + OrigPath + ';';
  P := Pos(';' + Lowercase(Param) + ';', Lowercase(NewPath));
  if P = 0 then Exit;

  Delete(NewPath, P, Length(Param) + 1);
  NewPath := Copy(NewPath, 2, Length(NewPath) - 2);

  RegWriteExpandStringValue(HKEY_CURRENT_USER, 'Environment', 'Path', NewPath);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    RemoveFromPath(ExpandConstant('{app}'));
end;

{ Ban cu (truoc RI1) cai THEO MAY vao Program Files + HKLM. Bo cai theo nguoi dung KHONG nang cap duoc no (khong co quyen
  ghi), nen neu thay thi yeu cau go ban cu truoc - mot lan, roi cai ban moi theo nguoi dung. Du lieu bao cao nam o thu muc
  nguoi dung chon nen KHONG bi dong toi. Khong tim thay/khong go duoc thi van cai ban moi (hai ban song song vo hai, ban moi
  nam truoc trong PATH nguoi dung). }
function InitializeSetup(): Boolean;
var
  Key, Uninst: string;
  Code: Integer;
begin
  Result := True;
  Key := 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{7C4E9B2A-5D31-4F86-9A0C-3E8B1D6F2A47}_is1';
  if IsWin64 then
    if not RegQueryStringValue(HKLM64, Key, 'UninstallString', Uninst) then Uninst := '';
  if (Uninst = '') and not RegQueryStringValue(HKLM32, Key, 'UninstallString', Uninst) then Uninst := '';
  if (Uninst <> '') and not WizardSilent then
  begin
    if MsgBox(CustomMessage('OldMachineWideInstall'), mbConfirmation, MB_YESNO) = IDYES then
      ShellExec('runas', RemoveQuotes(Uninst), '/SILENT', '', SW_SHOW, ewWaitUntilTerminated, Code);
  end;
end;

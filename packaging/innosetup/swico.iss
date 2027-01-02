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
#define AppUrl         "https://swico.tsumind.com"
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
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/docs/
AppUpdatesURL={#AppUrl}/download/
VersionInfoVersion={#AppVersion}.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} - bộ cài
VersionInfoCopyright=Copyright (C) 2026 {#AppPublisher}

; Exe tu xin quyen quan tri (app.manifest) nen cai THEO MAY vao Program Files: thu muc nguoi dung ghi duoc cho phep ma
; doc thay tep roi cho lan UAC ke (INSTALL_LOCATIONS.md muc 1A). Ban cu cai de giu nguyen thu muc va nhom cu.
DefaultDirName={autopf}\TsuMIND\{#AppName}
DefaultGroupName=TsuMIND
DisableProgramGroupPage=yes
; Ba lan bam: tuy chon (co nut "Cài đặt") -> tien do -> huong dan ngan -> man cuoi (LO-0139, PACKAGING.md muc 3.3).
; Cai lai giu thu muc cu; muon doi cho thi chay bo cai kem /DIR="...".
DisableDirPage=yes
DisableReadyPage=yes
AllowNoIcons=yes

; Cong cu can quyen Administrator de doc ban quyen/Defender/DISM, nen cai dat
; cho TOAN MAY. Dat o day de Inno hien hop UAC ngay tu dau thay vi de nguoi
; dung cai xong roi moi phat hien khong chay duoc.
PrivilegesRequired=admin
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

; Dieu khoan dan bang dia chi o man tuy chon; EULA.txt van duoc chep vao thu muc cai.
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
; Chi tieng Viet (PRODUCT_POLICY.md muc 1). Thieu tep thi ISCC phai bao loi, khong duoc im lang ra bo cai tieng Anh.
Name: "vi"; MessagesFile: "Vietnamese.isl"

[Messages]
WizardSelectTasks=Cài {#AppName} lên máy này
SelectTasksDesc=Cài cho mọi người dùng, cần quyền quản trị
SelectTasksLabel2=Bấm "Cài đặt" là bạn đồng ý với điều khoản tại {#AppUrl}/terms/

[CustomMessages]
vi.AddToPathTask=Thêm vào biến môi trường PATH (chạy được lệnh "swico" từ mọi thư mục)
vi.DesktopIconTask=Tạo lối tắt ngoài Màn hình nền
vi.ViewReadme=Xem hướng dẫn sử dụng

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
; Ban cu cai bang tieng Anh: xoa loi tat ten tieng Anh de khong trung voi loi tat tieng Viet.
Type: files; Name: "{group}\Uninstall {#AppName}.lnk"
Type: files; Name: "{group}\{#AppName} - View the user guide.lnk"
; Loi tat huong dan truoc day khong co ten san pham. Chi xoa trong nhom rieng cua TsuSwico: nhom chung TsuMIND co the co
; loi tat trung ten cua san pham khac.
Type: files; Name: "{group}\Xem hướng dẫn sử dụng.lnk"; Check: NhomRieng
Type: files; Name: "{group}\View the user guide.lnk"; Check: NhomRieng
; Loi tat huong dan cu tro toi README.md (Windows khong mo duoc): thay bang Huong-dan.url.
Type: files; Name: "{group}\{#AppName} - Xem hướng dẫn sử dụng.lnk"

[Icons]
Name: "{group}\{#AppName}";                 Filename: "{app}\{#AppExeName}"
; Nhom TsuMIND dung chung cho nhieu san pham nen ten loi tat phai co ten san pham.
; Windows khong co chuong trinh mo .md mac dinh nen tro toi trang huong dan (tep .url tao o muc [INI]).
Name: "{group}\{#AppName} - {cm:ViewReadme}";            Filename: "{app}\Huong-dan.url"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}";           Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[INI]
Filename: "{app}\Huong-dan.url"; Section: "InternetShortcut"; Key: "URL"; String: "{#AppUrl}/docs/"

[Registry]
; Them {app} vao PATH cua toan may. Kiem tra truoc bang NeedsAddPath() de
; khong noi trung duong dan khi nguoi dung cai de len ban cu.
Root: HKLM; Subkey: "SYSTEM\CurrentControlSet\Control\Session Manager\Environment"; \
    ValueType: expandsz; ValueName: "Path"; ValueData: "{olddata};{app}"; \
    Tasks: addtopath; Check: NeedsAddPath(ExpandConstant('{app}'))

; Khong co muc [Run]: swico.exe la chuong trinh dong lenh, chay o day thi cua so den chi loe len roi tat, va neu
; quet loi thi thong bao bien mat cung cua so (LO-0139). Nguoi dung quet tu loi tat "TsuSwico" trong Start Menu.

[UninstallDelete]
; Chi xoa thu muc rong con lai. TUYET DOI khong dong toi cac thu muc ket qua
; ra quet - do la du lieu cua nguoi dung, khong phai cua trinh cai dat.
Type: files; Name: "{app}\Huong-dan.url"
Type: dirifempty; Name: "{app}"

; BOCAI-MAY: InfoAfterFile - chương trình dòng lệnh, màn này chỉ cách mở cửa sổ lệnh và gõ swico
; BOCAI-MAY: Run - chương trình dòng lệnh, màn hướng dẫn cuối chỉ cách chạy, không có cửa sổ để mở
[Code]
{ Nhom Start Menu la nhom rieng cua TsuSwico (ban cai cu), khong phai nhom chung TsuMIND. }
function NhomRieng: Boolean;
begin
  Result := CompareText(ExtractFileName(ExpandConstant('{group}')), 'TsuMIND') <> 0;
end;

{ Kiem tra duong dan da co trong PATH chua. So sanh co bao boc dau cham phay
  va chu thuong hai dau de tranh khop nham voi duong dan chi trung mot phan. }
function NeedsAddPath(Param: string): Boolean;
var
  OrigPath: string;
begin
  if not RegQueryStringValue(HKEY_LOCAL_MACHINE,
    'SYSTEM\CurrentControlSet\Control\Session Manager\Environment',
    'Path', OrigPath)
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
  if not RegQueryStringValue(HKEY_LOCAL_MACHINE,
    'SYSTEM\CurrentControlSet\Control\Session Manager\Environment',
    'Path', OrigPath)
  then Exit;

  NewPath := ';' + OrigPath + ';';
  P := Pos(';' + Lowercase(Param) + ';', Lowercase(NewPath));
  if P = 0 then Exit;

  Delete(NewPath, P, Length(Param) + 1);
  NewPath := Copy(NewPath, 2, Length(NewPath) - 2);

  RegWriteExpandStringValue(HKEY_LOCAL_MACHINE,
    'SYSTEM\CurrentControlSet\Control\Session Manager\Environment',
    'Path', NewPath);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usPostUninstall then
    RemoveFromPath(ExpandConstant('{app}'));
end;

// Đã tắt màn xác nhận thì Inno vẫn ghi "Tiếp theo" trên màn cuối trước khi cài: đổi thành "Cài đặt" cho đúng việc nút làm.
procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID = wpSelectTasks then
    WizardForm.NextButton.Caption := SetupMessage(msgButtonInstall);
end;

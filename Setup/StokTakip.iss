; ============================================================
;  StokTakip - Inno Setup kurulum betiği
;  Derlemek için: setup-olustur.bat dosyasını çalıştırın.
; ============================================================

#define UygAdi        "StokTakip"
#define UygTamAdi     "StokTakip - Envanter Yönetim Sistemi"
#define UygSurum      "1.0.0"
#define UygYayinci    "mehmetbztp123"
#define UygExe        "StokTakip.exe"
#define YayinKlasoru  "yayin"
#define LocalDbMsi    "redist\SqlLocalDB.msi"

[Setup]
AppId={{6B1E0E52-7C3A-4F7B-9D2E-5A9C3B1F2D41}
AppName={#UygTamAdi}
AppVersion={#UygSurum}
AppPublisher={#UygYayinci}
AppPublisherURL=https://github.com/mehmetbztp123/StokTakip
DefaultDirName={autopf}\{#UygAdi}
DefaultGroupName={#UygAdi}
UninstallDisplayIcon={app}\{#UygExe}
SetupIconFile=..\StokTakip.UI\Assets\logo.ico
OutputDir=Output
OutputBaseFilename=StokTakip_Kurulum_{#UygSurum}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
; Uygulamanın kendisi (.NET çalışma ortamı dahil, self-contained)
Source: "{#YayinKlasoru}\*"; DestDir: "{app}"; Excludes: "appsettings.json,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
; Ayar dosyası: örnek ayarlar kurulumda appsettings.json olarak kopyalanır (gizli bilgi içermez)
Source: "..\StokTakip.UI\appsettings.example.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: onlyifdoesntexist uninsneveruninstall
#ifexist LocalDbMsi
; SQL Server Express LocalDB kurulum paketi (yalnızca bilgisayarda yoksa kurulur)
Source: "{#LocalDbMsi}"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: not LocalDbKurulu
#endif

[Icons]
Name: "{group}\{#UygAdi}"; Filename: "{app}\{#UygExe}"
Name: "{group}\{#UygAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygAdi}"; Filename: "{app}\{#UygExe}"; Tasks: masaustu

[Run]
#ifexist LocalDbMsi
Filename: "msiexec.exe"; Parameters: "/i ""{tmp}\SqlLocalDB.msi"" /qn IACCEPTSQLLOCALDBLICENSETERMS=YES"; \
  StatusMsg: "SQL Server LocalDB kuruluyor (birkaç dakika sürebilir)..."; Flags: waituntilterminated; Check: not LocalDbKurulu
#endif
Filename: "{app}\{#UygExe}"; Description: "StokTakip'i şimdi başlat"; Flags: nowait postinstall skipifsilent

[Code]
{ Bilgisayarda SQL Server LocalDB kurulu mu? }
function LocalDbKurulu: Boolean;
var
  Surumler: TArrayOfString;
begin
  Result := RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Surumler)
            and (GetArrayLength(Surumler) > 0);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and (not LocalDbKurulu) then
    MsgBox('Uyarı: SQL Server LocalDB bu bilgisayarda bulunamadı.' + #13#10 +
           'Uygulamanın çalışması için LocalDB gereklidir. Microsoft''un sitesinden ' +
           '"SQL Server Express" kurulum programını indirip "Download Media > LocalDB" seçeneğiyle kurabilirsiniz.',
           mbInformation, MB_OK);
end;

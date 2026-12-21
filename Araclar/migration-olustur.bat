@echo off
chcp 65001 >nul
REM ============================================================
REM  EF Core Migration olusturma
REM  Kullanim: migration-olustur.bat [MigrationAdi]
REM  (Ad verilmezse "IlkSurum" kullanilir.)
REM  Cikti: Araclar\migration-log.txt
REM ============================================================
cd /d "%~dp0.."
set AD=%1
if "%AD%"=="" set AD=IlkSurum
set LOG=Araclar\migration-log.txt

echo Migration olusturuluyor: %AD% > %LOG%
echo. >> %LOG%

echo [1/3] EF Core araci hazirlaniyor...
if not exist dotnet-tools.json if not exist .config\dotnet-tools.json (
  dotnet new tool-manifest >> %LOG% 2>&1
)
dotnet tool install dotnet-ef --version 10.* >> %LOG% 2>&1
dotnet tool restore >> %LOG% 2>&1

echo [2/3] Proje derleniyor...
dotnet build StokTakip.DataAccess\StokTakip.DataAccess.csproj >> %LOG% 2>&1

echo [3/3] Migration olusturuluyor...
dotnet ef migrations add %AD% --project StokTakip.DataAccess --startup-project StokTakip.DataAccess --output-dir Migrations >> %LOG% 2>&1
if errorlevel 1 (
  echo SONUC: HATA >> %LOG%
  echo HATA olustu, ayrintilar: %LOG%
) else (
  echo SONUC: BASARILI >> %LOG%
  echo TAMAM: Migration StokTakip.DataAccess\Migrations klasorunde.
)
timeout /t 5

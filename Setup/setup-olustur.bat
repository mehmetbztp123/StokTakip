@echo off
chcp 65001 >nul
REM ============================================================
REM  StokTakip kurulum dosyasi (setup .exe) olusturma
REM  1) Uygulamayi Release modunda yayimlar (.NET dahil)
REM  2) Inno Setup ile Setup\Output\StokTakip_Kurulum_<surum>.exe olusturur
REM ============================================================
cd /d "%~dp0"

echo [1/2] Uygulama yayimlaniyor...
if exist yayin rmdir /s /q yayin
dotnet publish ..\StokTakip.UI\StokTakip.UI.csproj -c Release -r win-x64 --self-contained true -o yayin
if errorlevel 1 (
  echo HATA: Yayimlama basarisiz oldu.
  pause
  exit /b 1
)

echo [2/2] Kurulum dosyasi olusturuluyor...
set ISCC="%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist %ISCC% set ISCC="%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist %ISCC% set ISCC="%LocalAppData%\Programs\Inno Setup 6\ISCC.exe"
if not exist %ISCC% (
  echo HATA: Inno Setup bulunamadi. Kurmak icin: winget install JRSoftware.InnoSetup
  pause
  exit /b 1
)
%ISCC% StokTakip.iss
if errorlevel 1 (
  echo HATA: Kurulum dosyasi olusturulamadi.
  pause
  exit /b 1
)

echo.
echo TAMAM: Kurulum dosyasi Setup\Output klasorunde.
explorer Output
pause

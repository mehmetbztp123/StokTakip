@echo off
chcp 65001 >nul
REM ============================================================
REM  GitHub Release olusturma (GitHub CLI ile)
REM  Setup\Output\StokTakip_Kurulum_1.0.0.exe dosyasini v1.0.0
REM  surumune ek olarak yukler. Cikti: Araclar\release-log.txt
REM ============================================================
cd /d "%~dp0.."
set LOG=Araclar\release-log.txt
set GH=gh
where gh >nul 2>&1 || set GH="%ProgramFiles%\GitHub CLI\gh.exe"

echo GitHub Release olusturuluyor... > %LOG%
%GH% auth status >> %LOG% 2>&1
if errorlevel 1 (
  echo SONUC: GIRIS_YOK >> %LOG%
  echo GitHub CLI'da oturum acik degil. Once: gh auth login
  goto son
)

if not exist "Setup\Output\StokTakip_Kurulum_1.0.0.exe" (
  echo SONUC: EXE_YOK >> %LOG%
  echo Kurulum dosyasi bulunamadi. Once Setup\setup-olustur.bat calistirin.
  goto son
)

echo Kurulum dosyasi yukleniyor (175 MB, birkac dakika surebilir)...
%GH% release create v1.0.0 "Setup\Output\StokTakip_Kurulum_1.0.0.exe" --repo mehmetbztp123/StokTakip --target main --title "StokTakip v1.0.0" --notes-file Araclar\surum-notu.md >> %LOG% 2>&1
if errorlevel 1 (
  echo SONUC: HATA >> %LOG%
  echo HATA olustu, ayrintilar: %LOG%
) else (
  echo SONUC: BASARILI >> %LOG%
  echo TAMAM: https://github.com/mehmetbztp123/StokTakip/releases/tag/v1.0.0
)
:son
timeout /t 8

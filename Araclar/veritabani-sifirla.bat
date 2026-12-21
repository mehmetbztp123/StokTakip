@echo off
chcp 65001 >nul
REM ============================================================
REM  Veritabanini sifirlar: StokTakipDb silinir.
REM  Uygulama bir sonraki acilista veritabanini Migration ile
REM  yeniden olusturur ve ornek verileri yukler.
REM  (Demo oncesi temiz veri icin kullanilir. Eklenen kayitlar silinir!)
REM  Cikti: Araclar\sifirla-log.txt
REM ============================================================
cd /d "%~dp0.."
set LOG=Araclar\sifirla-log.txt
echo Veritabani sifirlaniyor... > %LOG%
dotnet tool restore >> %LOG% 2>&1
dotnet ef database drop --force --project StokTakip.DataAccess --startup-project StokTakip.DataAccess >> %LOG% 2>&1
if errorlevel 1 (
  echo SONUC: HATA >> %LOG%
  echo HATA olustu, ayrintilar: %LOG%
) else (
  echo SONUC: BASARILI >> %LOG%
  echo TAMAM: Veritabani silindi. Uygulamayi acinca ornek verilerle yeniden olusacak.
)
timeout /t 5

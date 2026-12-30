@echo off
REM Commitleri GitHuba gonderir. Cikti: Araclar\gonder-log.txt
cd /d "%~dp0.."
echo Gonderiliyor... > Araclar\gonder-log.txt
git push origin main >> Araclar\gonder-log.txt 2>&1
if errorlevel 1 (echo SONUC: HATA >> Araclar\gonder-log.txt) else (echo SONUC: BASARILI >> Araclar\gonder-log.txt)

@echo off
REM Cozumu Release modunda derler. Cikti: Araclar\derle-log.txt
cd /d "%~dp0.."
echo Derleniyor... > Araclar\derle-log.txt
dotnet build StokTakip.slnx -c Release -nologo >> Araclar\derle-log.txt 2>&1
if errorlevel 1 (echo SONUC: HATA >> Araclar\derle-log.txt) else (echo SONUC: BASARILI >> Araclar\derle-log.txt)

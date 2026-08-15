@echo off
chcp 65001 >nul
REM ============================================================
REM  Bilgi Islem Envanteri - HIZLI DUZELTME
REM  Guncellenmis dosyalari C:\inetpub\EnvanterApp'a kopyalar ve
REM  uygulamayi tazeler. Mevcut IIS sitesi/portu DEGISMEZ.
REM ============================================================

net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Yonetici izni isteniyor...
    powershell -Command "Start-Process '%~f0' -Verb RunAs"
    exit /b
)

setlocal
set "KAYNAK=%~dp0EnvanterApp"
set "HEDEF=C:\inetpub\EnvanterApp"

echo.
echo Dosyalar guncelleniyor (veriye DOKUNULMAZ)...
if not exist "%HEDEF%" mkdir "%HEDEF%"
REM App_Data (envanter.xml, kullanicilar, isleme gecmisi) HARIC kopyalanir;
REM boylece sunucuda eklenen cihazlar/islemler korunur. robocopy /XD ile
REM App_Data klasoru atlanir. robocopy 0-7 arasi cikis kodlari basaridir.
robocopy "%KAYNAK%" "%HEDEF%" /E /XD "%KAYNAK%\App_Data" /NFL /NDL /NJH /NJS /NC /NS /NP >nul
if %errorlevel% geq 8 ( echo HATA: Kopyalama basarisiz. & pause & exit /b )

REM Ilk kez calistiriliyorsa (hedefte veri yoksa) baslangic verisini BIR KEZ koy.
if not exist "%HEDEF%\App_Data" mkdir "%HEDEF%\App_Data"
if not exist "%HEDEF%\App_Data\envanter.xml" (
    if exist "%KAYNAK%\App_Data\envanter.xml" (
        echo    Ilk kurulum: baslangic verisi yerlestiriliyor...
        copy /Y "%KAYNAK%\App_Data\envanter.xml" "%HEDEF%\App_Data\envanter.xml" >nul
    )
)

echo Izinler veriliyor...
icacls "%HEDEF%" /grant "IIS_IUSRS:(OI)(CI)RX" >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "IIS_IUSRS:(OI)(CI)M" >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "Users:(OI)(CI)M" >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "NETWORK SERVICE:(OI)(CI)M" >nul 2>&1

echo Uygulama tazeleniyor...
REM Web.config degisikligi IIS'te uygulamayi otomatik yeniden baslatir.
copy /b "%HEDEF%\Web.config" +,, "%HEDEF%\Web.config" >nul 2>&1
%windir%\system32\inetsrv\appcmd recycle apppool /apppool.name:"Envanter" >nul 2>&1

echo.
echo ================================================
echo   GUNCELLEME TAMAM
echo ================================================
echo   Tarayicida sayfayi YENILEYIN (F5 / Ctrl+F5).
echo   Kullanici: admin
echo   Parola   : Kapibara.2026!Env
echo.
pause

@echo off
chcp 65001 >nul
REM ============================================================
REM  Bilgi Islem Envanteri - otomatik kurulum (IIS / Win Server 2012)
REM  Hazirlayan: Arda Duba
REM  Yonetici olarak calismasi gerekir; asagida kendini yukseltir.
REM ============================================================

REM --- Yonetici degilse yeniden yonetici olarak baslat ---
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Yonetici izni isteniyor...
    powershell -Command "Start-Process '%~f0' -Verb RunAs"
    exit /b
)

setlocal
set "KAYNAK=%~dp0EnvanterApp"
set "HEDEF=C:\inetpub\EnvanterApp"
set "HAVUZ=Envanter"
set "PORT=8080"

echo.
echo ================================================
echo   BILGI ISLEM ENVANTERI - KURULUM
echo ================================================
echo.

REM --- 1) ASP.NET 4.5 acik mi, degilse ac ---
echo [1/6] ASP.NET 4.5 kontrol ediliyor...
dism /online /enable-feature /featurename:IIS-ASPNET45 /all /quiet /norestart >nul 2>&1
dism /online /enable-feature /featurename:IIS-NetFxExtensibility45 /all /quiet /norestart >nul 2>&1

REM --- 2) Dosyalari kopyala ---
echo [2/6] Dosyalar kopyalaniyor...
if not exist "%HEDEF%" mkdir "%HEDEF%"
xcopy "%KAYNAK%\*" "%HEDEF%\" /E /I /Y /Q >nul
if %errorlevel% neq 0 ( echo HATA: Dosyalar kopyalanamadi. & pause & exit /b )

REM --- 3) Uygulama havuzu (.NET v4.0, Integrated) ---
echo [3/6] Uygulama havuzu olusturuluyor...
%windir%\system32\inetsrv\appcmd list apppool /name:"%HAVUZ%" >nul 2>&1
if %errorlevel% neq 0 (
    %windir%\system32\inetsrv\appcmd add apppool /name:"%HAVUZ%" /managedRuntimeVersion:"v4.0" /managedPipelineMode:"Integrated" >nul
) else (
    %windir%\system32\inetsrv\appcmd set apppool /apppool.name:"%HAVUZ%" /managedRuntimeVersion:"v4.0" /managedPipelineMode:"Integrated" >nul
)

REM --- 4) Web sitesi (port 8080) ---
echo [4/6] Web sitesi olusturuluyor (port %PORT%)...
%windir%\system32\inetsrv\appcmd list site /name:"%HAVUZ%" >nul 2>&1
if %errorlevel% neq 0 (
    %windir%\system32\inetsrv\appcmd add site /name:"%HAVUZ%" /physicalPath:"%HEDEF%" /bindings:"http/*:%PORT%:" >nul
    %windir%\system32\inetsrv\appcmd set app "%HAVUZ%/" /applicationPool:"%HAVUZ%" >nul
) else (
    echo    Site zaten var, yol guncelleniyor...
    %windir%\system32\inetsrv\appcmd set vdir "%HAVUZ%/" /physicalPath:"%HEDEF%" >nul
)

REM --- 5) Izinler: klasoru okuyabilsin, App_Data'ya yazabilsin ---
echo [5/6] Izinler veriliyor...
icacls "%HEDEF%" /grant "IIS AppPool\%HAVUZ%":(OI)(CI)RX >nul 2>&1
icacls "%HEDEF%" /grant "IIS_IUSRS:(OI)(CI)RX" >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "IIS AppPool\%HAVUZ%":(OI)(CI)M >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "Users:(OI)(CI)M" >nul 2>&1
icacls "%HEDEF%\App_Data" /grant "NETWORK SERVICE:(OI)(CI)M" >nul 2>&1

REM --- 6) Guvenlik duvari ---
echo [6/6] Guvenlik duvari kurali ekleniyor...
netsh advfirewall firewall show rule name="Envanter Web" >nul 2>&1
if %errorlevel% neq 0 (
    netsh advfirewall firewall add rule name="Envanter Web" dir=in action=allow protocol=TCP localport=%PORT% >nul
)

echo.
echo ================================================
echo   KURULUM TAMAM
echo ================================================
echo.
echo   Adres    : http://localhost:%PORT%
echo   Kullanici: admin
echo   Parola   : Kapibara.2026!Env
echo.
echo   Ilk giriste parola degistirmeniz istenecek.
echo.

REM --- Uygulamayi tazele (dosya degisiklikleri hemen etkili olsun) ---
%windir%\system32\inetsrv\appcmd recycle apppool /apppool.name:"%HAVUZ%" >nul 2>&1

REM --- Tarayicida ac ---
start http://localhost:%PORT%

pause

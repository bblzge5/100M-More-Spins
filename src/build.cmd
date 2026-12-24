@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
set "COMMON=/nologo /codepage:65001 /optimize+ /target:winexe /r:System.Numerics.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /win32icon:star.ico"
set "FILES=Art.cs Menu.cs Language.cs Parts.cs Kinetics.cs Gpu.cs Effects.cs Dashboard.cs Game.cs Grip.cs Magnitude.cs Pages.cs Rotor.cs Storage.cs Window.cs"
"%CSC%" %COMMON% /out:..\Starspin.exe %FILES%
if errorlevel 1 exit /b 1
"%CSC%" %COMMON% /out:..\Showcase.exe /main:Showcase %FILES% Showcase.cs
exit /b %errorlevel%

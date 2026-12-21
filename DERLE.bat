@echo off
cd /d "%~dp0"
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /nologo /target:winexe /optimize+ /out:Civciv.exe /win32icon:assets\civciv-logo.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll CivcivApp.cs
if %ERRORLEVEL% EQU 0 (
  echo Basariyla derlendi: Civciv.exe
) else (
  echo Derleme hatasi!
)
pause

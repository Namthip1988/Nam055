@echo off
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:BankAccountManager.exe /reference:System.Windows.Forms.dll,System.Drawing.dll *.cs
if %errorlevel% neq 0 (
    echo Build failed.
    pause
    exit /b %errorlevel%
)
echo Build succeeded. Running application...
start BankAccountManager.exe

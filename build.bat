@echo off
chcp 65001 >nul
dotnet build -c Release
if errorlevel 1 (
    echo 编译失败
    pause
    exit /b 1
)
echo 编译成功: bin\Release\net8.0-windows\ClipboardLinePaster.exe
pause

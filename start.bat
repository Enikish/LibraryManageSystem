@echo off
chcp 65001 >nul
title 图书借阅系统 - 启动中...

cd /d "%~dp0"

echo.
echo ============================================
echo    📚 图书借阅管理系统
echo ============================================
echo.
echo    [1/2] 启动后端 (http://localhost:5062) ...
echo    [2/2] 启动前端 (http://localhost:5173) ...
echo.
echo    默认账号: admin / Admin@123
echo ============================================
echo.

echo 正在检查 .NET SDK ...
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [错误] 未找到 dotnet，请先安装 .NET 8 SDK
    pause
    exit /b 1
)

echo 正在检查 Node.js ...
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [错误] 未找到 node，请先安装 Node.js
    pause
    exit /b 1
)

echo.
echo 启动后端服务...
start "图书借阅-后端" cmd /k "cd /d "%~dp0LibraryManageSystem\LibraryManageSystem.api" && dotnet run --launch-profile http"

echo 等待后端就绪 (约5秒)...
timeout /t 5 /nobreak >nul

echo 启动前端服务...
start "图书借阅-前端" cmd /k "cd /d "%~dp0LibraryManageSystem.web" && npm.cmd run dev"

echo.
echo ============================================
echo    后端: http://localhost:5062
echo    前端: http://localhost:5173
echo ============================================
echo.
echo 服务正在启动，稍后访问 http://localhost:5173
echo 关闭本窗口不会影响服务运行
echo 要停止服务请关闭"图书借阅-后端"和"图书借阅-前端"窗口
echo.

start "" http://localhost:5173

pause

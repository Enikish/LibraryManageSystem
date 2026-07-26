#!/usr/bin/env bash
set -e

echo "============================================"
echo "   📚 图书借阅管理系统"
echo "============================================"
echo ""
echo "  [1/2] 启动后端服务 (http://localhost:5062) ..."
echo "  [2/2] 启动前端服务 (http://localhost:5173) ..."
echo ""
echo "  启动完成后访问: http://localhost:5173"
echo "  默认账号: admin / Admin@123"
echo "  按 Ctrl+C 停止所有服务"
echo "============================================"
echo ""

cd "$(dirname "$0")"

# 启动后端
dotnet run --project LibraryManageSystem/LibraryManageSystem.api --launch-profile http &
BACKEND_PID=$!

# 启动前端
npm --prefix LibraryManageSystem.web run dev &
FRONTEND_PID=$!

echo ""
echo "服务已启动!"
echo "  后端: http://localhost:5062 (PID: $BACKEND_PID)"
echo "  前端: http://localhost:5173 (PID: $FRONTEND_PID)"
echo ""

# 等待任意子进程退出
wait -n $BACKEND_PID $FRONTEND_PID

# 清理
kill $BACKEND_PID $FRONTEND_PID 2>/dev/null
echo "服务已停止"

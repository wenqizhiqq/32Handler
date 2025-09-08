@echo off
echo 正在清理项目目录...

rem 删除编译生成文件
# rmdir /s /q bin
rmdir /s /q obj

rem 删除IDE临时文件
rmdir /s /q .vs

rem 删除NuGet包缓存（可选）
#rem rmdir /s /q packages

echo 目录清理完成！
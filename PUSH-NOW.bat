@echo off
echo ========================================
echo   Pushing DormitoryAPI to GitHub
echo ========================================
echo.

cd /d "c:\Users\rajak\Documents\DormitoryAPI"

echo Checking for Git...
where git >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: Git not found in PATH!
    echo Please run this from Git Bash or install Git from https://git-scm.com/download/win
    pause
    exit /b 1
)

echo Git found!
echo.

echo Staging all files...
git add .

echo.
echo Committing changes...
git commit -m "Initial commit - DormitoryAPI project" || echo No changes to commit or already committed

echo.
echo Pushing to GitHub...
git push -u origin master

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo   SUCCESS! Pushed to GitHub
    echo ========================================
    echo Repository: https://github.com/rajikumsa/Dormitory-API
) else (
    echo.
    echo ERROR: Push failed!
    echo Make sure you:
    echo   1. Created the repository at https://github.com/new
    echo   2. Named it: Dormitory-API
    echo   3. Did NOT initialize with README
)

echo.
pause

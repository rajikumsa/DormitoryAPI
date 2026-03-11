# Push to GitHub script for DormitoryAPI
# This script will stage, commit, and push your code to GitHub

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Push DormitoryAPI to GitHub" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Change to project directory
Set-Location "c:\Users\rajak\Documents\DormitoryAPI"

# Check if git is available
try {
    $gitVersion = git --version 2>&1
    Write-Host "Git found: $gitVersion" -ForegroundColor Green
} catch {
    Write-Host "ERROR: Git is not installed or not in PATH!" -ForegroundColor Red
    Write-Host "Please install Git from https://git-scm.com/download/win" -ForegroundColor Yellow
    Write-Host "Or use Git Bash, Visual Studio, or GitHub Desktop" -ForegroundColor Yellow
    exit 1
}

Write-Host "`nChecking git status..." -ForegroundColor Cyan
git status

Write-Host "`nStaging all changes..." -ForegroundColor Cyan
git add .

Write-Host "`nChecking if there are changes to commit..." -ForegroundColor Cyan
$status = git status --porcelain
if ([string]::IsNullOrWhiteSpace($status)) {
    Write-Host "No changes to commit. Checking if we need to push..." -ForegroundColor Yellow
} else {
    Write-Host "`nCommitting changes..." -ForegroundColor Cyan
    $commitMessage = "Update DormitoryAPI project files"
    git commit -m $commitMessage
    Write-Host "Changes committed successfully!" -ForegroundColor Green
}

Write-Host "`nPushing to GitHub (origin/master)..." -ForegroundColor Cyan
try {
    git push -u origin master
    Write-Host "`n========================================" -ForegroundColor Green
    Write-Host "  SUCCESS! Code pushed to GitHub" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "`nRepository: https://github.com/rajikumsa/Dormitory-API" -ForegroundColor Cyan
} catch {
    Write-Host "`nERROR: Failed to push to GitHub" -ForegroundColor Red
    Write-Host "Possible reasons:" -ForegroundColor Yellow
    Write-Host "  1. Repository doesn't exist yet - create it at https://github.com/new" -ForegroundColor Yellow
    Write-Host "  2. Authentication required - set up a Personal Access Token" -ForegroundColor Yellow
    Write-Host "  3. Network issues" -ForegroundColor Yellow
    Write-Host "`nTo create the repository:" -ForegroundColor Cyan
    Write-Host "  1. Go to: https://github.com/new" -ForegroundColor White
    Write-Host "  2. Repository name: Dormitory-API" -ForegroundColor White
    Write-Host "  3. Don't initialize with README/gitignore" -ForegroundColor White
    Write-Host "  4. Click 'Create repository'" -ForegroundColor White
    Write-Host "  5. Run this script again" -ForegroundColor White
    exit 1
}

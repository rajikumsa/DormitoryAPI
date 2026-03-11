# Push DormitoryAPI as New Repository to GitHub

## Quick Steps:

### 1. Create the repository on GitHub:
   - Go to: https://github.com/new
   - Repository name: `Dormitory-API`
   - Choose Public or Private
   - **IMPORTANT:** Do NOT check "Add a README file" or any other initialization options
   - Click "Create repository"

### 2. Push your code:
   Open Git Bash, PowerShell, or VS Code terminal and run:

```powershell
cd "c:\Users\rajak\Documents\DormitoryAPI"
git add .
git commit -m "Initial commit - DormitoryAPI project"
git push -u origin master
```

**OR** run the script:
```powershell
.\push-to-github.ps1
```

### 3. Verify:
   After pushing, check: https://github.com/rajikumsa/Dormitory-API

---

## If you get authentication errors:
   You may need to set up a Personal Access Token:
   1. Go to: https://github.com/settings/tokens
   2. Click "Generate new token (classic)"
   3. Give it a name and select `repo` scope
   4. Copy the token
   5. When git asks for password, use the token instead

@echo off
echo Installing pre-push hook...

REM Copy pre-push to .git\hooks folder
copy pre-push ..\..\.git\hooks\pre-push /Y

REM Make sure using LF instead of CRLF for Git Bash compatibility (optional)
REM Requires dos2unix to be installed
REM dos2unix .git\hooks\pre-push

echo Pre-push hook installed successfully.
pause

@echo off
cd /d "%~dp0"
if not exist main.py goto missing
if not exist "assets\alien.png" goto missing
if not exist "Bloom\Bloom.exe" call "Bloom\Build.cmd"
if not exist "Bloom\Bloom.exe" goto missing
if exist ".venv\Scripts\pythonw.exe" (
 start "" ".venv\Scripts\pythonw.exe" "StartBloom.pyw"
 exit /b
)
where pyw.exe >nul 2>&1
if errorlevel 1 goto missing
start "" pyw.exe -3 "StartBloom.pyw"
exit /b
:missing
echo Check Orbit 0.7.7, Python 3.14 and the Bloom folder. See Bloom/README.md.
pause

@echo off
setlocal
net session >nul 2>&1
if not %errorlevel%==0 (
  echo Please right-click this file and select "Run as administrator".
  pause
  exit /b 1
)
netsh http delete urlacl url=http://+:5357/ >nul 2>&1
netsh http add urlacl url=http://+:5357/ user="%USERDOMAIN%\%USERNAME%" listen=yes
if errorlevel 1 (
  echo Failed to register http://+:5357/.
  pause
  exit /b 1
)
echo API URL permission configured for %USERDOMAIN%\%USERNAME%.
netsh http show urlacl url=http://+:5357/
pause

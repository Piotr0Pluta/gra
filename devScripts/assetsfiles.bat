@echo off
pushd "%~dp0"
@echo script working
for /f %%i in ('powershell -NoProfile -Command "Get-Date -Format 'yyyy-MM-dd_HH-mm-ss-fff'"') do set "DATA=%%i"
cd ..
cd Assets
tree /f /a > "..\devScripts\temp\assetsFiles_%DATA%.txt"
@echo script done. created file: assetsFiles_%DATA%.txt
popd

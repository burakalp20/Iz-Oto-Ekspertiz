@echo off
cd /d "%~dp0"
if exist "Yayin\OtoEkspertizRandevuSistemi.dll" (
  cd Yayin
  dotnet OtoEkspertizRandevuSistemi.dll --self-test
) else (
  dotnet run --no-launch-profile -- --self-test
)
pause

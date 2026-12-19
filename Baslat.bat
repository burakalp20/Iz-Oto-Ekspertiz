@echo off
cd /d "%~dp0"
echo Tarayici adresi: http://localhost:5141
echo Ilk acilista yonetici parolasini bu pencereden kaydedin.
if exist "Yayin\OtoEkspertizRandevuSistemi.dll" (
  cd Yayin
  dotnet OtoEkspertizRandevuSistemi.dll --urls http://localhost:5141
) else (
  dotnet run --no-launch-profile --urls http://localhost:5141
)
pause

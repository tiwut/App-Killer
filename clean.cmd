@echo off
echo Cleaning App-Killer...
cd %~dp0AppKiller
dotnet clean
if exist bin rmdir /s /q bin
if exist obj rmdir /s /q obj
cd ..
if exist dist rmdir /s /q dist
echo Clean complete.
pause

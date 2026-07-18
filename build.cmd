@echo off
echo Building App-Killer to dist folder...
cd %~dp0AppKiller
dotnet publish -c Release -o ..\dist
pause

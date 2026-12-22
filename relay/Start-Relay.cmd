@echo off
setlocal
set "NODEEXE=%ProgramFiles%\nodejs\node.exe"
if not exist "%NODEEXE%" set "NODEEXE=node.exe"
"%NODEEXE%" "%~dp0relay.cjs"
if errorlevel 1 pause

@echo off

REM get all arguments
set args=%*

REM forward to powershell
powershell -Command "& ./_config/tools.ps1 %args%"

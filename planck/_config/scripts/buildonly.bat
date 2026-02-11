@echo off
REM Get argument values.  If not specified, use default values.
IF "%1"=="" ( SET "Config=Debug" ) ELSE ( SET "Config=%1" )
IF "%2"=="" ( SET "customMaxCPU=1" ) ELSE ( SET "customMaxCPU=%2" )

:BUILD
powershell -command "& { .\cdscripts\build.ps1 -ExecuteTarget Build-Only }; exit $LASTEXITCODE"
SET EXITLEVEL=%ERRORLEVEL%
echo %EXITLEVEL%
exit /B %EXITLEVEL%
pause

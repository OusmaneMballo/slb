@echo off
REM Get argument values.  If not specified, use default values.
IF "%1"=="" ( SET "component=1" ) ELSE ( SET component=%1 )
IF "%2"=="" ( SET "Config=Debug" ) ELSE ( SET "Config=%2" )
IF "%3"=="" ( SET "customMaxCPU=1" ) ELSE ( SET "customMaxCPU=%3" )
IF "%4"=="" ( SET "runtime=win-x64" ) ELSE ( SET "runtime=%4" )
IF "%5"=="" ( SET "downloadThirdPartyDependencies=false" ) ELSE ( SET "downloadThirdPartyDependencies=%5" )

set script=%~dp0%cdscripts\build.ps1
echo %script%

:BUILD
Powershell -command "& { %script% -ComponentPath %component% -ExecuteTarget FullBuild -BuildConfiguration '%Config%' -MaxCPUCount %customMaxCPU% -Runtime '%runtime%' -DownloadThirdPartyDependencies '%downloadThirdPartyDependencies%' }; exit $LASTEXITCODE"
SET EXITLEVEL=%ERRORLEVEL%
echo %EXITLEVEL%
exit /B %EXITLEVEL%
pause

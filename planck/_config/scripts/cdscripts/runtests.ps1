function Run-Tests($infoFile, $tfsAgentBuildDir, $sourceDir, $testSourceDir, $RunSettingsFile, $defaultTargetDir, $inParallel) {

    Enter-Section $MyInvocation.MyCommand

    if ($SkipUnitTests -eq $false) {

        # Wrapped due to a null array index exception. For cases when we don't have an installed the specified version.
        try {
            switch ($MSBuildVersion) {
                "14.0" {
                    $vsInstance = (Get-VSSetupInstance | Select-VSSetupInstance -Version '14.0')[-1].InstallationPath
                    $vsCodeCoverageExe = Join-Path "$vsInstance" "Team Tools\Dynamic Code Coverage Tools\CodeCoverage.exe"
                }
                "15.0" {
                    $vsInstance = (Get-VSSetupInstance | Select-VSSetupInstance -Version '15.0' | Where-Object { $_.InstallationPath.Contains("2017") })[-1].InstallationPath
                    $vsCodeCoverageExe = Join-Path "$vsInstance" "Team Tools\Dynamic Code Coverage Tools\CodeCoverage.exe"
                }
                "16" {
                    $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2019") })[-1].InstallationPath
                    $vsCodeCoverageExe = Join-Path "$vsInstance" "Team Tools\Dynamic Code Coverage Tools\CodeCoverage.exe"
                }
                "17" {
                    $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2022") })[-1].InstallationPath

                    $vsInstance2019 = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2019") })[-1].InstallationPath
                    $vsCodeCoverageExe = Join-Path "$vsInstance2019" "Team Tools\Dynamic Code Coverage Tools\CodeCoverage.exe"
                }
                Default {
                }
            }
        }
        catch {
            throw "Wasn't found the specified MSBuildVersion: $MSBuildVersion"
        }

        $vsToolsPath = Join-Path $vsInstance "Common7\IDE\CommonExtensions\Microsoft\TestWindow"
        Write-Host "vsToolsPath=$vsToolsPath"
        if ([String]::IsNullOrEmpty($vsToolsPath)) { Write-Error "Cannot find Visual Studio Test Console." }
        $vstestConsoleExe = Join-Path "$vsToolsPath" "vstest.console.exe"
        $tfsCollectionUri = $Env:SYSTEM_TEAMFOUNDATIONCOLLECTIONURI
        $tfsProjectName = $Env:SYSTEM_TEAMPROJECT
        $buildPlatForm = $Env:BUILDPLATFORM

        Write-Host "updating code coverage run settings ..."
        Update-CodeCoverageRunSettings $tfsAgentBuildDir $sourceDir $RunSettingsFile

        if (Test-Path Env:TestArguments ) { $TestArguments = $Env:TestArguments } else { $TestArguments = "" }
        $RunSettingsFile = Join-Path "$tfsAgentBuildDir" "TestAndCodeCoverage.runsettings"
        $vstestArgs = " /Settings:`"$($RunSettingsFile)`" /Enablecodecoverage /Logger:trx $TestArguments"
        if ($inParallel) {
            Write-Host "Tests will be run in parallel"
            $vstestArgs = " /Parallel $vstestArgs"
        }
        Write-Host "vstestArgs=$vstestArgs"
        Write-Host "testSourceDir=$testSourceDir"

        if (Test-Path "$testSourceDir") {
            $testDllsList = New-Object -TypeName "System.Text.StringBuilder"
            $testDlls = New-Object System.Collections.Generic.List[string]

            $unitTestDlls = Get-ChildItem -Path "$testSourceDir" -Include "*UnitTest.dll","*UnitTests.dll" -File -Recurse
            foreach ($dll in $unitTestDlls) {
                if ($dll.FullName.Contains("obj")) { Continue }
                $testDllsList.Append("`"$($dll.FullName)`" ") | Out-Null
                $testDlls.Add("`"$($dll.FullName)`"")
            }

            $testDllsText = $testDllsList.ToString()
            Write-Host "test dlls: $($testDllsText)"
            if (-Not([String]::IsNullOrEmpty($testDllsText))) {

                foreach ($testDll in $testDlls) {
                    Write-Host "command: `"$($vstestConsoleExe)`" $($testDll) $($vstestArgs)"
                    $runTestsReturnCode = [Proc.Tools.exec]::runCommand("$vstestConsoleExe", "$testDll $vstestArgs", "$tfsAgentBuildDir");
                    If ($runTestsReturnCode -ne 0) {
                        # Fail the build
                        if ($TestFailureFailsBuild -eq $true) {
                            Write-Error "VSTest.Console.exe failure for Run-Tests process!  Please inspect the log for the build error."
                            exit $runTestsReturnCode
                        }
                        else { Write-Warning "VSTest.Console.exe failure for Run-Tests process!  Please inspect the log for the build error." }
                    }
                }

                # publish test results
                if (Test-Path "$($tfsAgentBuildDir)\TestResults") {
                    Write-Host "About to check for Code Coverage report..."
                    $coverageBinaryFiles = Get-ChildItem -Path "$($tfsAgentBuildDir)\TestResults\*" -Filter *.coverage -File -Recurse |
                        Foreach-Object {
                        Write-Host "Coverting to CoverageXML = $($_.FullName)"
                        $dtTimeStamp = (Get-Date).ToString("yyyy-MM-dd_hh_mm_ss")
                        Write-Host "Output report = Report_$($dtTimeStamp).coveragexml"
                        $codeCoverageArgs = " analyze /output:`"$($tfsAgentBuildDir)\TestResults\\Report_$($dtTimeStamp).coveragexml`" `"$($_.FullName)`""
                        $codeCoverageConvReturnCode = [Proc.Tools.exec]::runCommand("$vsCodeCoverageExe", "$codeCoverageArgs", "$tfsAgentBuildDir");
                        If ($codeCoverageConvReturnCode -ne 0) {
                            # Fail the build
                            #Write-Error "CodeCoverage.exe failure for Run-Tests process!  Please inspect the log for the build error."
                        }
                    }
                }
                else { Write-Host "no test results to convert coverage report." }
            }
            else { Write-Host "no tests run, since no test dlls were found." }
        }
    }
    else { Write-Host "no tests run, since SkipUnitTests was set to TRUE." }

    Exit-Section $MyInvocation.MyCommand
}

function Update-CodeCoverageRunSettings($tfsAgentBuildDir, $srcDir, $runSettingsFile, $skip=$false) {

    if (!(Test-PathSafe "$srcDir")) { return }

    # fallback to shared runSettings file if given one doesn't exist
    if (-not (Test-PathSafe $runSettingsFile)) {
        $runSettingsFile = "$scriptRoot\Service\UnitTests\test.runSettings"
    }
    Write-Host "runSettingsFile: $runSettingsFile"

    $DllsList = New-Object System.Collections.ArrayList
    $csProj = Get-ChildItem -Path "$($srcDir)" -Include *.*csproj -File -Recurse
    $vcxProj = Get-ChildItem  -Path "$($srcDir)" -Include *.*vcxproj -File -Recurse

    $SrcProjects = @($csProj) # + @($vcxProj)   # skip c++ projects as sonarqube fails when aggregating c++ coverage
    Write-Host "found projects: $SrcProjects"
    $SrcProjects | Foreach-Object {

        Write-Host "processing: $($_.FullName)"
        $srcProjectInfo = Get-Project-Info "$($_.FullName)" $projects
        $srcProjectTargetFileName = $srcProjectInfo.TargetFileName
        if (-Not([String]::IsNullOrEmpty($srcProjectTargetFileName))) {
            $DllsList.Add($srcProjectTargetFileName) | Out-Null
        }
    }

    Write-Host "reading RunSettings file: $runSettingsFile"
    $runSettingsXmlDoc = [xml](Get-Content $runSettingsFile)

    Write-Host "count of found src dlls: $($DllsList.Count)"
    If (-Not($skip) -And $DllsList.Count -gt 0) {

        Write-Host "creating string of included dlls ... "
        $IncludeString = New-Object -TypeName "System.Text.StringBuilder"
        $IncludeString.Append("<Include>") | Out-Null
        $DllsList | ForEach-Object { $IncludeString.Append("<ModulePath>.*$($_)</ModulePath>") | Out-Null }
        $IncludeString.Append("</Include>") | Out-Null
        $newElementString = $IncludeString.ToString()

        Write-Host "modifying RunSettings file..."
        $xmlNode1 = [System.Xml.XmlNode]$runSettingsXmlDoc.RunSettings.DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.CodeCoverage.ModulePaths
        $xmlMergeNode = $xmlNode1.OwnerDocument.ImportNode(([xml]$newElementString).DocumentElement, $true)
        $runSettingsXmlDoc.RunSettings.DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.CodeCoverage.ModulePaths.AppendChild($xmlMergeNode)
    }

    $finalLocation_CodeCoverageRunSettingsFile = Join-Path "$tfsAgentBuildDir" "TestAndCodeCoverage.runsettings"
    Write-Host "saving merged RunSettings file to: $finalLocation_CodeCoverageRunSettingsFile"
    $runSettingsXmlDoc.Save("$finalLocation_CodeCoverageRunSettingsFile")
}
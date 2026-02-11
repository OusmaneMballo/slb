param(
    [string] $toolsfunc
)

# region include required files
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
try {
    . ("$ScriptDirectory\scripts\cdscripts\utils.ps1")
    . ("$ScriptDirectory\scripts\cdscripts\runtests.ps1")
    . ("$ScriptDirectory\scripts\cdscripts\Tools\nuget.ps1")
}
catch {
    Write-Host "Error while loading supporting PowerShell Scripts"
}

function Get-PlanckInfoFile {
    param
    (
        $planckInfoPath,
        $projectInfoPath = $null
    )
    $planckInfoFile = @{}
    if ([System.IO.File]::Exists($planckInfoPath)) {
        $obj = (Get-Content -Raw -Path $planckInfoPath | ConvertFrom-Json)
        $obj.psobject.properties | Foreach { $planckInfoFile[$_.Name] = $_.Value }
    }
    if ($projectInfoPath -and [System.IO.File]::Exists($projectInfoPath)) {
        $obj = (Get-Content -Raw -Path $projectInfoPath | ConvertFrom-Json)
        $obj.psobject.properties | Foreach { $planckInfoFile[$_.Name] = $_.Value }
    }
    return $planckInfoFile
}

function Templatize($str, $variables) {
    if ($str.contains("{{")) {
        Write-Host "replacing variables in $str"
        foreach ($v in $variables.GetEnumerator()) {
            $keyRepl = "{{" + $v.Name + "}}"
            if ($str.contains($keyRepl)) {
                Write-Host "$($v.Name): $($v.Value)"
                $str = $str.Replace($keyRepl, $v.Value)
            }
        }
        Write-Host "done ...$str"
    } else {
        Write-Host "nothing to replace in $str"
    }
    return $str
}

function Analyze {
    param(
        [string] $path
    )

    if (!(Test-Path $path)) {
        Write-Host "no test results found!"
        return
    }

    # overall totals
    $oTotal = 0
    $oExecuted = 0
    $oPassed = 0
    $oFailed = 0
    $oError = 0

    $good = $true
    Get-ChildItem ($path) -Filter *.trx | Foreach-Object {
        Write-Host "--------------------------------------"
        Write-Host "analyzing:" $_.FullName
        [xml] $xdoc = Get-Content -Path $_.FullName
        $xdoc.TestRun.Results.UnitTestResult | foreach {
            Write-Host $_.testName : $_.outcome
            if ($_.outcome -eq 'failed') {
                $good = $false
            }
        }

        # local totals
        $lTotal = $xdoc.TestRun.ResultSummary.Counters.total
        $lExecuted = $xdoc.TestRun.ResultSummary.Counters.executed
        $lPassed = $xdoc.TestRun.ResultSummary.Counters.passed
        $lFailed = $xdoc.TestRun.ResultSummary.Counters.failed
        $lError = $xdoc.TestRun.ResultSummary.Counters.error

        # local summary
        Write-Host "--------------------------------------"
        Write-Host "test summary:" $_.FullName
        Write-Host "total:" $lTotal
        Write-Host "executed:" $lExecuted
        Write-Host "passed:" $lPassed
        Write-Host "failed:" $lFailed
        Write-Host "error:" $lError
        Write-Host "--------------------------------------"

        $oTotal += $lTotal
        $oExecuted += $lExecuted
        $oPassed += $lPassed
        $oFailed += $lFailed
        $oError += $lError
    }

    # local summary
    Write-Host "--------------------------------------"
    Write-Host "overall test summary:"
    Write-Host "total:" $oTotal
    Write-Host "executed:" $oExecuted
    Write-Host "passed:" $oPassed
    Write-Host "failed:" $oFailed
    Write-Host "error:" $oError
    Write-Host "--------------------------------------"

    # if (-Not $good) { Write-Host "##vso[task.complete result=SucceededWithIssues;]" }
    if ($oFailed -gt 0) { Write-Host "##vso[task.complete result=Failed;]" }
}

function ApplyVersionToAssemblies {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $version = (Get-ChildItem env:PLNKCI_ASSEMBLY_VERSION).value
    $packageVersion = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value
    Write-Host $folder " : " $version " : " $packageVersion

    # update AssemblyInfo files
    $VersionRegex = "\d+\.\d+\.\d+\.\d+"
    $files = Get-ChildItem $folder -Recurse -include AssemblyInfo.*
    if ($files)
    {
        foreach ($file in $files) {
            $filecontent = Get-Content $file -encoding UTF8
            Set-ItemProperty $file -name IsReadOnly -value $false
            $filecontent -replace $VersionRegex, $version | Out-File $file
        }
    }

    # update csproj files
    $files = Get-ChildItem $folder -Recurse -include *.csproj
    if ($files)
    {
        foreach ($file in $files) {
            $content = Get-Content $file -encoding UTF8
			
            for ($li = 0; $li -lt $content.Length; $li++) {
                $line = $content[$li]
                if ($line.Contains("<Version>") -or $line.Contains("<AssemblyVersion>") -or $line.Contains("<FileVersion>")) {
                    $content[$li] = $line -replace $VersionRegex, $version
                }
            }
            
            Write-Host $content

            Set-ItemProperty $file -name IsReadOnly -value $false
            Set-Content -Path $file -Value $content -encoding UTF8
        }
    }

    # update plugin manifest files
    $timestamp = Get-Date -Format "o"
    $files = Get-ChildItem $folder -Recurse -include ('manifest.json', '*.manifest')
    if ($files)
    {
        foreach ($file in $files) {
            $original = [System.IO.File]::ReadAllText($file)
            $updated = $original.
                Replace('{{version}}', $packageVersion).
                Replace('{{date}}', $timestamp)
            
            if ($updated -eq $original) { continue }

            Write-Host $file
            Write-Host $updated
            Set-ItemProperty $file -name IsReadOnly -value $false
            [System.IO.File]::WriteAllText($file, $updated)
        }
    }
}

function ApplyVersionToManifest {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $version = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value

    $files = Get-ChildItem $folder -Recurse -include manifest.json
    if ($files)
    {
        foreach ($file in $files) {
            $filePath = $file.FullName

            $manifest = (Get-Content -Raw -Path $filePath | ConvertFrom-Json)
            $manifest.version = $version

            $manifestJson = ConvertTo-Json -Depth 10 $manifest
            [System.IO.File]::WriteAllLines($filePath, $manifestJson)
        }
    }
}

function ApplyVersionToNpmPackage {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $version = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value

    $packageJsonFilePath = Join-Path $folder "package.json" -Resolve

    if (-Not(Test-Path $packageJsonFilePath)){
        Write-Host "Missing package.json"
        return
    }

    $packageJsonFile = (Get-Content -Raw -Path $packageJsonFilePath | ConvertFrom-Json)
    $packageJsonFile.version = $version

    $packageJsonToJson = ConvertTo-Json $packageJsonFile
    [System.IO.File]::WriteAllLines($packageJsonFilePath, $packageJsonToJson)
}

function ApplyVersionToNpmPackages {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $version = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value
    $files = Get-ChildItem $folder -Recurse -include package.json
    if ($files)
    {
        foreach ($file in $files) 
        {
            Write-Host ("updating file: " + $file)
            $packageJsonFile = (Get-Content -Raw -Path $file | ConvertFrom-Json)
            $packageJsonFile.version = $version

            $packageJsonToJson = ConvertTo-Json $packageJsonFile
            [System.IO.File]::WriteAllLines($file, $packageJsonToJson)
        }
    }
}

function UpdateVersionProps {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $cwd = Get-Location
    Write-Host ("working dir: " + $cwd)

    $version = (Get-ChildItem env:PLNKCI_ASSEMBLY_VERSION).value
    Write-Host $folder ":" $version

    Get-ChildItem $folder -Filter version.props -File -Recurse | Foreach-Object {
        $c = ($_ | Get-Content | Out-String)
        $c = $c.ToString().Replace('$(VERSION)', $version)
        [System.IO.File]::WriteAllText($_.FullName, $c)
    }
}

function UpdateNuspec {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "Missing Folder"
        return
    }

    $cwd = Get-Location
    Write-Host ("working dir: " + $cwd)

    $version = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value
    Write-Host $folder ":" $version

    Get-ChildItem $folder -Filter *.nuspec -File -Recurse | Foreach-Object {
        $c = ($_ | Get-Content | Out-String)
        $c = $c.ToString().Replace('$version$', $version)
        [System.IO.File]::WriteAllText($_.FullName, $c)

        Write-Host `n$_
        Write-Host '-----------------'
        Write-Host $c
        Write-Host '-----------------'
    }
}

$componentCache = @{} # lookup cache for component (info.json) scanning
function Update-FileComponents {
    param(
        $set,
        [array] $files
    )
    Write-Output $files
    foreach ($file in $files) {

        $component = ""

        # determine location of path separators
        $separators = New-Object Collections.Generic.List[Int]
        for ($i = 0; $i -lt $file.Length; $i++) {
            if ($file[$i] -eq '/') {
                $separators.add($i)
            }
        }

        # scan for info.json files along folder hierarchy
        foreach ($index in $separators) {

            # extract folder path
            $folder = $file.Substring(0, $index)

            # check component cache
            if ($componentCache.ContainsKey($folder)) {
                if ($componentCache[$folder] -eq $true) {
                    $component = $folder
                }
            } else {
                # check for info.json / setup.cfg file
                if ((Test-Path ($folder + "/info.json")) -or (Test-Path ($folder + "/setup.cfg"))) {
                    $component = $folder
                }

                # update cache
                $componentCache[$folder] = (-Not [string]::IsNullOrWhiteSpace($component))
            }

            # break if we found a component for this file
            if (-Not [string]::IsNullOrWhiteSpace($component)) {
                break
            }
        }

        # did we find a component?
        if ([string]::IsNullOrWhiteSpace($component)) {
            continue
        }

        # yay!
        $null = $set.add($component)
    }
}

function Get-DocComponents {
    param(
        [array] $componentTouched,
        [string] $touch
    )

    Write-Host "Check if Doc Portal refresh needed."
    Write-Host "  touched components: $componentTouched"
    Write-Host "  requested touch: $touch"

    if($touch -eq '_docs') {
        return 'True'
    }

    if( $componentTouched.count -gt 0 )
    {
        # get the DocComponent list and compare it to touchedComponent list
        $docComponent = New-Object Collections.Generic.List[string]
        $docComponent = (Get-Content -path ${env:BUILD_SOURCESDIRECTORY}/_config/docs-components-triggers.txt).Split(' ')

        $componentTouched | ForEach-Object{
            for($index = 0; $index -lt $docComponent.length; $index++){        
                if ($_.Contains($docComponent[$index])) {
                    return 'True'
                }
            }
        }
    }

    return 'False'
}

function Optimize {
    param(
        [string] $commitId,
        [string] $buildId,
        [string] $touch
    )

    Write-Host ("touch: " + $touch)

    $parentBranch = 'master'  # <---- change to branch name on release! (e.g. 'release/20.10.0')
    Write-Output "parentBranch: $parentBranch"

    $components = ''

    $lastParentCommentCommand = 'git rev-parse origin/' + $parentBranch
    $lastParentCommit = Invoke-Expression $lastParentCommentCommand
    $currentBranchCommit = $commitId
    Write-Output "Last `"$parentBranch`" commit: $lastParentCommit"
    Write-Output "Last `"${env:BUILD_SOURCEBRANCHNAME}`" commit: $currentBranchCommit"

    $sourceBranch = Get-EnvironmentVariable "BUILD_SOURCEBRANCH" (git rev-parse --abbrev-ref HEAD)
    $branchParts = $sourceBranch.Split('/')

    $branchType = ''
    $targetBranch = 'n/a'
    if ($branchParts[1] -eq 'pull') {
        $branchType = 'merge'
        $pullRequestTargetBranch = Get-EnvironmentVariable "SYSTEM_PULLREQUEST_TARGETBRANCH" "refs/heads/master"
        $targetBranch = $pullRequestTargetBranch.Replace('refs/heads', 'origin')
    } else {
        $branchType = $branchParts[2]
        $targetBranch = $sourceBranch.Replace('refs/heads', 'origin')
    }

    # specify 'parent' branch
    if ($branchType -eq 'dev') {
        $targetBranch = 'origin/' + $parentBranch
    }

    Write-Host ("branchType: " + $branchType)
    Write-Host ("targetBranch: " + $targetBranch)

    # handle default
    if ($touch -eq 'auto') {
        $touch = ''
    }

    # check for components explicitly specified
    if (-not ([string]::IsNullOrWhiteSpace($touch))) {
        $components = $touch
    }
    elseif ($branchType -ne 'master' -and $branchType -ne 'release' -and $lastParentCommit -eq $currentBranchCommit) {
        # Skip build
        Write-Output "Nothing changed in `"${env:BUILD_SOURCEBRANCH}`" branch!"
        $components = ' '
    }
    else {
        $set = New-Object System.Collections.Generic.HashSet[string]

        $null = (git config diff.renameLimit 999999)

        # get file-differences with latest merge from 'parent' branch. If current commit is in 'parent' branch it returns empty
        if ($targetBranch -ne 'n/a') {
            $files = (git --no-pager diff --name-only $commitId $(git merge-base $commitId $targetBranch))
            Update-FileComponents $set $files
        }

        # if no commits found -> fallback to provided commit
        if ($set.Count -eq 0) {

            # include current / latest commit
            $commits = New-Object System.Collections.Generic.HashSet[string]
            $null = $commits.add($commitId)

            # determine components affected in commit
            $commits | ForEach-Object {
                Write-Output ("commit: " + $_)
                $files = (git diff --name-only $_^!)
                Write-Output ("files: " + $files)
                Update-FileComponents $set $files
            }
        }

        Write-Output "all commits: $commits"
        Write-Output "----------------------------------------------"

        if ($set.Count -ne 0) {
            $components = [string]::Join(' ', $set)
        }
    }

    # split -> tags & fenced
    $componentsFenced = ''
    $components.Split(' ') | ForEach-Object {
        $item = $_.Trim()
        if (-not ([string]::IsNullOrWhiteSpace($item))) {
            Write-Output "##vso[build.addbuildtag]$item"
            $componentsFenced += '|' + $item + '|'
        }
    }

    
    $buildDoc = Get-DocComponents $files $touch

    Write-Output "----------------------------------------------"
    Write-Output "Components: " $components
    Write-Output "Components Fenced: " $componentsFenced
    Write-Output "##vso[task.setvariable variable=Touched;isOutput=true]$components"
    Write-Output "##vso[task.setvariable variable=TouchedFenced;isOutput=true]$componentsFenced"
    Write-Output "##vso[task.setvariable variable=BranchType;isOutput=true]$branchType"
    Write-Output "##vso[task.setvariable variable=BuildDoc;isOutput=true]$buildDoc"
     
}

function Setup-GlobalEnv {
    param(
        [string] $codeSigning
    )

    # get branch name
    $branch = Get-EnvironmentVariable "BUILD_SOURCEBRANCHNAME" (git rev-parse --abbrev-ref HEAD)

    # treat 'release' branch as 'master' (for downstream versioning & artifact creation)
    $sourceBranch = Get-EnvironmentVariable "BUILD_SOURCEBRANCH" (git rev-parse --abbrev-ref HEAD)
    $branchParts = $sourceBranch.Split('/')
    if (($branchParts[2] -eq 'master') -or ($branchParts[2] -eq 'release')) {
        $branch = 'master'
    }

    # signing
    if ($branch -eq 'master') {
        $signPackagesDefault = $true
    } else {
        $signPackagesDefault = $false
    }

    Write-Output "codeSigning: $codeSigning"
    Switch ($codeSigning)
    {
        {$_ -match 'yes'} { $allowPackageSigning = $true }
        {$_ -match 'no'}  { $allowPackageSigning = $false }
        {$_ -match 'default'} { $allowPackageSigning = $signPackagesDefault }
        Default {
            Write-Output "-- default codeSigning!"
            $allowPackageSigning = $signPackagesDefault
        }
    }

    Write-Output "allowPackageSigning: $allowPackageSigning"

    # scanning
    $scanningEnabled = Get-EnvironmentVariableBool "P_SCAN" $false

    Write-Host "##vso[task.setvariable variable=ALLOWPACKAGESIGNING]$allowPackageSigning"
    Write-Host "##vso[task.setvariable variable=PLNKCI_SCAN]$scanningEnabled"
}

function Setup-Env {
    param()

    $component = (Get-ChildItem env:P_COMPONENT).value.Trim()
    $configuration = (Get-ChildItem env:P_CONFIGURATION).value.Trim()
    $maxcpu = (Get-ChildItem env:P_MAXCPU).value.Trim()
    $allowSonarQubeAnalysis = (Get-ChildItem env:P_SONARQUBE).value.Trim()
    $testArguments = (Get-ChildItem env:P_TESTARGS).value.Trim()
    $image = Get-EnvironmentVariable "P_IMAGE" $null
    $pluginStoreBaseUrl = Get-EnvironmentVariable "P_PLUGINSTORE_BASEURL" "default"
    $createPluginChoco = Get-EnvironmentVariableBool "P_CREATEPLUGINCHOCO" $false
    $homePath = (Get-Item -Path $Env:BUILD_SOURCESDIRECTORY).FullName

    # global override
    $allowSonarQubeAnalysis = Get-EnvironmentVariable "P_SONARQUBEOVERRIDE" $allowSonarQubeAnalysis

    # get branch name
    $branch = Get-EnvironmentVariable "BUILD_SOURCEBRANCHNAME" (git rev-parse --abbrev-ref HEAD)

    # treat 'release' branch as 'master' (for downstream versioning & artifact creation)
    $sourceBranch = Get-EnvironmentVariable "BUILD_SOURCEBRANCH" (git rev-parse --abbrev-ref HEAD)
    $branchParts = $sourceBranch.Split('/')
    if (($branchParts[2] -eq 'master') -or ($branchParts[2] -eq 'release')) {
        $branch = 'master'
    }

    # check component exists
    $infoPath = $component + "/info.json"
    if (Test-Path $infoPath) {
        $info = (Get-Content -Raw -Path $infoPath | ConvertFrom-Json)
        $assemblyVersion = $info.version
        $package = $info.serviceName
    } else {
        $component = '-skip-'
    }

    $planckInfoPath = Join-Path $homePath "planck-info.json"
    $variables = Get-PlanckInfoFile $planckInfoPath $infoPath
    $assemblyVersion = Templatize $assemblyVersion $variables
    if ($assemblyVersion.Contains("{{")) {
        Write-Host "unable to resolve all variables in assemblyVersion: $($assemblyVersion)"
        exit 1
    }

    # normalize
    if ([string]::IsNullOrWhitespace($assemblyVersion)) {
        $assemblyVersion = "0.0.0"
    }

    # determine build number
    $buildId = Get-EnvironmentVariable "BUILD_BUILDID" "001"

    # determine package version
    $packageVersion = $assemblyVersion
    $preRelease = "-"
    if ($branch -ne "master") {
        $preRelease = $branch.Replace("/", "-").Replace("_", "-").Replace(".", "-").Replace("~", "-").Replace("|", "-")
        $preRelease = $preRelease.subString(0, [System.Math]::Min(12, $preRelease.Length))
        # First character after the '-' cannot be a number
        $packageVersion = $packageVersion + "-v" + $preRelease + $buildId
    }

    # setup sonarqube settings for project
    if ($allowSonarQubeAnalysis) {

        $sonarPat = Get-EnvironmentVariable "P_SONAR_PAT" ""

        if (-not [string]::IsNullOrWhitespace($sonarPat)) {

            $pair = "$($sonarPat):"
            $encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes($pair))
            $basicAuthValue = "Basic $encodedCreds"
            $Headers = @{
                Authorization = $basicAuthValue
            }

            # setup sonarqube pr-decoration
            $POSTParams = @{
                almSetting="SWT_SLB1-SWT_PAT_PR"
                project="DrillOps.Rig.$($component)"
                projectName="Planck"
                repositoryName="planck"
                monorepo="true"
            }

            try {
                [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls -bor [Net.SecurityProtocolType]::Tls11 -bor [Net.SecurityProtocolType]::Tls12
                $ignore = Invoke-WebRequest -Method POST `
                    -Uri 'https://sonarqube.slb.com/api/alm_settings/set_azure_binding' `
                    -Headers $Headers `
                    -Body $POSTParams `
                    -ContentType 'application/x-www-form-urlencoded'
                Write-Host "sonar pr-decoration settings updated!"
            } catch {
                $_.Exception
            }

            # setup sonarqube new-code definition
            $POSTParams = @{                
                project="DrillOps.Rig.$($component)"
                type="NUMBER_OF_DAYS"
                value="60"
            }

            try {
                [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls -bor [Net.SecurityProtocolType]::Tls11 -bor [Net.SecurityProtocolType]::Tls12
                $ignore = Invoke-WebRequest -Method POST `
                    -Uri 'https://sonarqube.slb.com/api/new_code_periods/set' `
                    -Headers $Headers `
                    -Body $POSTParams `
                    -ContentType 'application/x-www-form-urlencoded'
                Write-Host "sonar new-code definition settings updated!"
            } catch {
                $_.Exception
            }
        }
    }

    Write-Host $component ':' $packageVersion
    Write-Host "##vso[task.setvariable variable=PLNKCI_ASSEMBLY_VERSION]$assemblyVersion"
    Write-Host "##vso[task.setvariable variable=PLNKCI_PACKAGE]$package"
    Write-Host "##vso[task.setvariable variable=PLNKCI_PACKAGE_VERSION]$packageVersion"
    Write-Host "##vso[task.setvariable variable=PLNKCI_BUILDID]$buildId"
    Write-Host "##vso[task.setvariable variable=PLNKCI_BRANCH]$branch"
    Write-Host "##vso[task.setvariable variable=PLNKCI_PRERELEASE]$preRelease"
    Write-Host "##vso[task.setvariable variable=ALLOWSONARQUBEANALYSIS]$allowSonarQubeAnalysis"
    Write-Host "##vso[task.setvariable variable=PLUGINSTORE_BASEURL]$pluginStoreBaseUrl"
    Write-Host "##vso[task.setvariable variable=TESTARGUMENTS]$testArguments"
    Write-Host "##vso[task.setvariable variable=PLNKCI_COMPONENT]$component"
    Write-Host "##vso[task.setvariable variable=PLNKCI_CONFIGURATION]$configuration"
    Write-Host "##vso[task.setvariable variable=PLNKCI_MAXCPU]$maxcpu"
    Write-Host "##vso[task.setvariable variable=PLNKCI_RUNTIME]$runtime"
    Write-Host "##vso[task.setvariable variable=CREATEPLUGINCHOCO]$createPluginChoco"
    if ($image) { Write-Host "##vso[task.setvariable variable=PLNKCI_IMAGE]$image" }
}

Function Run-Test-Coverage($sourceDir, $testSourceDir, $RunSettingsFile, $defaultTargetDir, $inParallel) {
    $PlanckComponent = $Env:PLNKCI_COMPONENT
    if (![System.IO.Path]::IsPathRooted($PlanckComponent)) {
        $path = (Get-Item -Path $Env:BUILD_SOURCESDIRECTORY).FullName
        $tfsAgentBuildDir = [io.path]::combine($path, $PlanckComponent)
    }
    Write-Host "tfsAgentBuildDir=$tfsAgentBuildDir"
    if ((-not $tfsAgentBuildDir) -or (-not (Test-Path "$tfsAgentBuildDir")) ) {
        Write-Host "invalid ComponentPath: $tfsAgentBuildDir"
        exit 1
    }

    $toolsDir = "$scriptRoot\scripts\cdscripts\Tools"
    Write-Host "toolsDir=$toolsDir"
    Import-Module -Name "$toolsDir\VSSetup\VSSetup.psd1"

    Write-Host "sourceDir=$sourceDir"
    Write-Host "testSourceDir=$testSourceDir"
    Write-Host "RunSettingsFile=$RunSettingsFile"
    Write-Host "defaultTargetDir=$defaultTargetDir"
    $SkipUnitTests = Get-EnvironmentVariableBool 'SkipUnitTests' $false

    $infoFile = Get-InfoFile $tfsAgentBuildDir

    $MSBuildVersion = if ([string]::IsNullOrEmpty($infoFile.MSBuildVersion)) {"14.0"} else {$infoFile.MSBuildVersion}
    Write-Host "MSBuildVersion=$MSBuildVersion"

    if ($MSBuildVersion -eq "15.0") {
        $vsInstance = (Get-VSSetupInstance | Select-VSSetupInstance -Version '15.0' | Where-Object { $_.InstallationPath.Contains("2017") })[-1].InstallationPath

        Write-Host "vsInstance.InstallationPath=$vsInstance"
        $MSBuildDll = Join-Path "$vsInstance" "MSBuild\15.0\Bin\Microsoft.Build.dll"
        Write-Host "MSBuildDll=`"$MSBuildDll`""
    }

    if ($MSBuildVersion -eq "14.0") {
        $MSBuildDll = Join-Path "${env:ProgramFiles(x86)}" "\Reference Assemblies\Microsoft\MSBuild\v14.0\Microsoft.Build.dll"
    }

    if (Test-PathSafe "$MSBuildDll") {
        $AssemblyToLoad = "$MSBuildDll"
    }

    if (-Not(Test-PathSafe "$AssemblyToLoad")) { Write-Error "Could not find $($AssemblyToLoad).  Load Visual Studio 2015 or 2017." }
    Add-Type -Path "$AssemblyToLoad"
    $ProjCollection = [Microsoft.Build.Evaluation.ProjectCollection]::GlobalProjectCollection

    $projects = @{}

    Run-Tests $infoFile $tfsAgentBuildDir $sourceDir $testSourceDir $RunSettingsFile $defaultTargetDir $inParallel
}

Function Sonar($start) {
    $sonarqubeProject = $Env:PLNKCI_COMPONENT
    $IsLocalBuild = if (Test-Path Env:BUILD_BUILDNUMBER) {$false} else {$true}
    Info "Localbuild: $($IsLocalBuild)"
    $IsMasterBranchBuild = IsOnMaster
    Info "OnMaster: $($IsMasterBranchBuild)"
    $AllowSonarQubeAnalysis = Get-EnvironmentVariableBool 'AllowSonarQubeAnalysis' $true
    if (![System.IO.Path]::IsPathRooted($sonarqubeProject)) {
        $path = (Get-Item -Path ".\").FullName
        $tfsAgentBuildDir = [io.path]::combine($path, $sonarqubeProject)
    }
    Write-Host "tfsAgentBuildDir=$tfsAgentBuildDir"
    if ((-not $tfsAgentBuildDir) -or (-not (Test-Path "$tfsAgentBuildDir")) ) {
        Write-Host "invalid ComponentPath: $tfsAgentBuildDir"
        exit 1
    }

    $toolsDir = "$scriptRoot\scripts\cdscripts\Tools"
    Write-Host "toolsDir=$toolsDir"
    if ($start) {
        Prepare-SonarQube $tfsAgentBuildDir $sonarqubeProject $toolsDir $IsLocalBuild $IsMasterBranchBuild $AllowSonarQubeAnalysis
    } else {
        Finalize-SonarQube $tfsAgentBuildDir $toolsDir $IsLocalBuild $IsMasterBranchBuild $AllowSonarQubeAnalysis
    }
}

function RenamePlx {
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "missing folder"
        return
    }

    $version = (Get-ChildItem env:PLNKCI_PACKAGE_VERSION).value

    $files = Get-ChildItem $folder -Recurse -include *.plx
    if ($files)
    {
        foreach ($file in $files) {
            $name = [System.IO.Path]::GetFileNameWithoutExtension($file.FullName) + "-" + $version + $file.Extension
            Write-Host "renaming: $file.Name -> $name"
            Rename-Item $file.FullName $name
        }
    }
}

function Publish-Plx{
    param(
        [string] $folder
    )

    if ([string]::IsNullOrWhitespace($folder)) {
        Write-Host "missing folder"
        return
    }

    $files = Get-ChildItem $folder -Recurse -include *.plx
    if ($files)
    {
        foreach ($file in $files) {
            Push-Plx -packagePath $file.FullName
        }
    }
}

function Run-Snyk-Scan-Unmanaged($PLNKCI_COMPONENT){
    Write-Host "in run snyk scan: " . $PLNKCI_COMPONENT

    $ProjectPath = "${env:BUILD_SOURCESDIRECTORY}\$PLNKCI_COMPONENT"

    $snyk_auth= Get-EnvironmentVariable 'SNYK_AUTH' ''
    if ([string]::IsNullOrEmpty($snyk_auth)) {
        Write-Error "snyk_auth is not defined!"
    }
    else {
        Write-Host "projectPath" . $ProjectPath
        Invoke-Expression "npm install snyk -g --silent" 2>&1>$null
        Invoke-Expression "snyk auth $Env:SNYK_AUTH"
        Set-Location $ProjectPath
        Invoke-Expression "snyk test --unmanaged"
        Invoke-Expression "snyk monitor --unmanaged"
        cmd.exe /c echo %done snyk scan for $PLNKCI_COMPONENT%
    }
}

$scriptRoot = Split-Path $MyInvocation.MyCommand.Path
Write-Host "scriptRoot=$scriptRoot"

Switch ($toolsfunc) {
    'Setup-Env' { Setup-Env }
    'Run-Snyk-Scan-Unmanaged' { Run-Snyk-Scan-Unmanaged $args[0] }
    'Setup-GlobalEnv' { Setup-GlobalEnv $args[0] }
    'Analyze' { Analyze $args[0] }
    'Optimize' { Optimize $args[0] $args[1] $args[2] }
    'Update-AssemblyInfo' { ApplyVersionToAssemblies $args[0] }
    'Update-VersionProps' { UpdateVersionProps $args[0] }
    'Update-Nuspec' { UpdateNuspec $args[0] }
    'Update-NpmPackageVersion' {ApplyVersionToNpmPackage $args[0] }
    'Update-NpmPackagesVersion' {ApplyVersionToNpmPackages $args[0] }
    'Update-ManifestVersion' {ApplyVersionToManifest $args[0] }
    'Rename-Plx' {RenamePlx $args[0] }
    'Publish-Plx' {Publish-Plx $args[0] $args[1] }
    'Push-NuGetPackages' { Push-NuGetPackages $args[0] $args[1]}
    'Push-NuGetPackagesX' { Push-NuGetPackagesX $args[0] $args[1] $args[2] }  # <- args[2] = true only works in pwsh
    'Push-NuGetPackage' { Push-NuGetPackage $args[0] $args[1] }
    'Test-Coverage' { Run-Test-Coverage $args[0] $args[1] $args[2] $args[3] $args[4] }
}

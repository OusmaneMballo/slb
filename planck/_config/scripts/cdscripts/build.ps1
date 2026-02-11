[CmdletBinding()]
param(
    [Parameter(Mandatory=$true, Position=0)]
    [string]$ComponentPath = "",

    [Parameter(Mandatory=$false, Position=1)]
    [string]$ExecuteTarget = "FullBuild",

    [Parameter(Mandatory=$false, Position=2)]
    [ValidateSet("Debug", "Release", IgnoreCase=$true)]
    [string]$BuildConfiguration = "Release",

    [Parameter(Mandatory=$false, Position=3)]
    [string]$MaxCPUCount = "1",

    [Parameter(Mandatory=$false, Position=4)]
    [ValidateSet("win-x64", "win-x86", "win10-x64", IgnoreCase=$true)]
    [string]$Runtime = "win-x64",

    [Parameter(Mandatory=$false, Position=5)]
    [ValidateSet("true", "false", IgnoreCase=$true)]
    [string]$DownloadThirdPartyDependencies = "false"
)

try {

# region include required files

$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
. ("$ScriptDirectory\utils.ps1")
. ("$ScriptDirectory\runtests.ps1")
. ("$ScriptDirectory\tools\nuget.ps1")
. ("$ScriptDirectory\..\..\..\tools.ps1")
. ("$ScriptDirectory\..\download-third-party-dependencies.ps1")

#endregion

function Test-PathSafe($path) {
    if ($path) { return Test-Path $path } else { return $false }
}

$ErrorActionPreference = "Stop"

[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12     # needed for artifactory saas api call

$IsLocalBuild = if (Test-Path Env:BUILD_BUILDNUMBER) {$false} else {$true}
Info "Localbuild: $($IsLocalBuild)"

# sanitize path
if (![System.IO.Path]::IsPathRooted($ComponentPath)) { 
    $path = (Get-Item -Path ".\").FullName
    $ComponentPath = [io.path]::combine($path, $ComponentPath)
}

if (-not (Test-PathSafe -Path $ComponentPath)) {
    Write-Host "invalid ComponentPath: $ComponentPath"
    exit 1
}

$ProjectRoot = $ComponentPath
Write-Host "ProjectRoot=$ProjectRoot"

$scriptRoot = Split-Path $MyInvocation.MyCommand.Path
Write-Host "scriptRoot=$scriptRoot"

# load default msbuild configuration
$msbLocator = [io.path]::combine($scriptRoot, 'Tools\MSBuildLocator.1.7.8\Microsoft.Build.Locator.dll')
Write-Host "msblocator=$msbLocator"
[void][System.Reflection.Assembly]::LoadFrom($msbLocator)
$instance = [Microsoft.Build.Locator.MSBuildLocator]::QueryVisualStudioInstances() | Sort-Object -Property Version | Select-Object -Last 1
#register the latest version
$instance;
[Microsoft.Build.Locator.MSBuildLocator]::RegisterInstance($instance)

$homeFolder       = (Get-Item Env:BUILD_SOURCESDIRECTORY).Value
$logsFolder       = Join-Path $homeFolder "_artifacts/logs"
$tfsAgentBuildDir = $ProjectRoot
$toolsDir         = "$scriptRoot\Tools"
$srcDir           = Join-Path $ProjectRoot "src"
$deployFolder     = Join-Path $ProjectRoot "deploy"
$packagesFolder   = Join-Path $ProjectRoot "packages"
$component        = $Env:PLNKCI_COMPONENT
$LocalAppPath     = [Environment]::GetFolderPath("LocalApplicationData")
$localNuGetRepo   = Join-Path $LocalAppPath "Planck\NuGet-file-system"
if (Test-Path Env:ARTIFACTORY_SAAS_URL) {
    $artUrl = $Env:ARTIFACTORY_SAAS_URL.trim('/')
} else {
    $artUrl = "https://us2204aartd.jfrog.io/artifactory"
}
$saasRemoteNuGetRepo = "$artUrl/nuget-dev-local"
$saasRemoteChocoRepo = "$artUrl/choco-dev-local"
$saasRemoteBinRepo = "$artUrl/binary-dev-local"

$nugetCoreDll     = Join-Path $toolsDir "NuGet\NuGet.Core.dll"
[void][System.Reflection.Assembly]::Loadfile($nugetCoreDll)
$NewtonsoftJsonDll = Join-Path $toolsDir "Json\Newtonsoft.Json.dll"
[void][System.Reflection.Assembly]::Loadfile($NewtonsoftJsonDll)

Import-Module -Name "$toolsDir\VSSetup\VSSetup.psd1"

function Get-InfoFile() {
    Write-Host $ProjectRoot
    $List = get-childitem -Path $ProjectRoot | where {$_.Name -eq "info.json"}
    switch ($List.Count) {
        0 {
            Write-Error "Could not find info.json file."
            exit 1
        }
        1 {
            Write-Host "Found 1 info.json file at: $($List[0].FullName)"
        }
        default {
            Write-Warning "Found more than one info.json file." 
            Write-Warning "Will assume first instance is correct."
        }
    }

    $infoPath = $List[0].FullName
    $infoFile = (Get-Content -Raw -Path $infoPath | ConvertFrom-Json)
    return $infoFile
}

function Snyk-Scan-Nuget() {

    $MessagesLibraryObjs = Get-ChildItem  -Path "$ProjectRoot\src\" -Include $include -File -Recurse | where {$_.Name -eq "project.assets.json" }
    Write-Host "Found Nuget libraries projects = $($MessagesLibraryObjs.Count)."

    if($MessagesLibraryObjs.Count -gt 0) {

        $snyk_auth= Get-EnvironmentVariable 'SNYK_AUTH' ''
            if ([string]::IsNullOrEmpty($snyk_auth)) {
                Write-Error "snyk_auth is not defined!"
            }

        cmd.exe /c npm install snyk -g
        cmd.exe /c snyk auth $Env:SNYK_AUTH
    }

    $MessagesLibraryObjs | Foreach-Object { 
        
        if (!$_.FullName.ToLower().Contains("unittest")) {
            Write-Host "Nuget project to scan - $($_.FullName)" 

            $snyk_project_name = $_.FullName.replace($ProjectRoot,"")
            $snyk_project_name_array =   $snyk_project_name.Split("\")
            $project_name=$component + "_" +$snyk_project_name_array[2]
            $file_to_scan_relative_path = $component + $snyk_project_name;

            invoke-expression "snyk test --file=$($file_to_scan_relative_path) --project-name=$($project_name)"

            if ($IsMasterBranchBuild) {
            invoke-expression "snyk monitor --file=$($file_to_scan_relative_path) --project-name=$($project_name)"
            }
            else { Write-Host 'Skipped monitoring Snyk scan result for ' $project_name ' from ' $Env:PLNKCI_BRANCH}

            cmd.exe /c echo %done snyk scan for $component - $project_name %
        }
    
    }
}

$BuildPlatform = if (Test-Path Env:BuildPlatform ) { $Env:BuildPlatform } else { "Any CPU" }
Write-Host "BuildPlatform=$BuildPlatform"

$infoFile = Get-InfoFile

$MSBuildVersion = if ([string]::IsNullOrEmpty($infoFile.MSBuildVersion)) {"14.0"} else {$infoFile.MSBuildVersion}
Write-Host "MSBuildVersion=$MSBuildVersion"
if (-Not([string]::IsNullOrEmpty($infoFile.ProjectType))) { 
    $hlProjectType = $infoFile.ProjectType 
} 
else {
    $hlProjectType = ""
}

switch ($MSBuildVersion) {
    "14.0" {
        $MSBuildDll = Join-Path "${env:ProgramFiles(x86)}" "\Reference Assemblies\Microsoft\MSBuild\v14.0\Microsoft.Build.dll"
    }
    "15.0" {
        $vsInstance = (Get-VSSetupInstance | Select-VSSetupInstance -Version '15.0' | Where-Object { $_.InstallationPath.Contains("2017") })[-1].InstallationPath
        Write-Host "vsInstance.InstallationPath=$vsInstance"
        $MSBuildDll = Join-Path "$vsInstance" "MSBuild\15.0\Bin\Microsoft.Build.dll"
        Write-Host "MSBuildDll=`"$MSBuildDll`""
    }
    "16" {
        $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2019") })[-1].InstallationPath
        Write-Host "vsInstance.InstallationPath=$vsInstance"
        $MSBuildDll = Join-Path "$vsInstance" "MSBuild\Current\Bin\Microsoft.Build.dll"
        Write-Host "MSBuildDll=`"$MSBuildDll`""
    }
    "17" {
        $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2022") })[-1].InstallationPath
        Write-Host "vsInstance.InstallationPath=$vsInstance"
        $MSBuildDll = Join-Path "$vsInstance" "MSBuild\Current\Bin\Microsoft.Build.dll"
        Write-Host "MSBuildDll=`"$MSBuildDll`""
    }
    Default {
    }
}

if (Test-PathSafe "$MSBuildDll") {
    $AssemblyToLoad = "$MSBuildDll"
}

if (-Not(Test-PathSafe "$AssemblyToLoad")) { Write-Error "Could not find $($AssemblyToLoad).  Load Visual Studio 2015 or 2017." }
Add-Type -Path "$AssemblyToLoad"
$ProjCollection = [Microsoft.Build.Evaluation.ProjectCollection]::GlobalProjectCollection

if (Test-Path Env:BuildConfiguration) { $BuildConfiguration = $Env:BuildConfiguration }
if (Test-Path Env:MaxCPUCount) { $MaxCPUCount = $Env:MaxCPUCount }
if (Test-Path Env:BUILD_BUILDNUMBER) { $tfFullBuildNumber = $Env:BUILD_BUILDNUMBER } else { $tfFullBuildNumber = "" }
if (Test-Path Env:AllowPush) { $AllowPush = $Env:AllowPush } else { $AllowPush = "" }

$AllowPublishArtifacts = Get-EnvironmentVariableBool 'AllowPublishArtifacts' $true
$AllowSonarQubeAnalysis = Get-EnvironmentVariableBool 'AllowSonarQubeAnalysis' $true
$AllowIndexSymbols = Get-EnvironmentVariableBool 'AllowIndexSymbols' $true
$TestFailureFailsBuild = Get-EnvironmentVariableBool 'TestFailureFailsBuild' $true
$SkipUnitTests = Get-EnvironmentVariableBool 'SkipUnitTests' $false
$CodeCoverageFailureFailsBuild = Get-EnvironmentVariableBool 'CodeCoverageFailureFailsBuild' $false
$AllowPackageSigning = Get-EnvironmentVariableBool 'ALLOWPACKAGESIGNING' $true

if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }

$version = Get-EnvironmentVariable 'PLNKCI_PACKAGE_VERSION' '0.0.0-local'
$gitVersionBranchName = $Env:PLNKCI_BRANCH
Info "Version: $($version)"

$IsMasterBranchBuild = IsOnMaster
# $IsMasterBranchBuild = $true
Info "OnMaster: $($IsMasterBranchBuild)"

$txtBuildOrderFile = "$ProjectRoot\buildorder.txt"
$txtBuildTestOrderFile = "$ProjectRoot\buildtestorder.txt"
$gitVersion = "GitVersion.exe"
$isServer = $false
$defaultSemVer = "0.0.0"

function Get-VersionNumber($InputString) {
    Write-Host "String to Parse version number: $($InputString)"
    $VersionRegex = "\d+\.\d+\.\d+|\d+\.\d+\.\d+\.\d+"
    $VersionData = [regex]::matches($InputString, $VersionRegex)
    Write-Host "Matched Regex: $($VersionData.Count)"
    if ($VersionData.Count -gt 0) {
        $parsedVersionNumber = $VersionData[0]
        Write-Host "parsedVersionNumber: $parsedVersionNumber"

        return $parsedVersionNumber
    }
    else {
        Write-Host "Did not extract version number from string: $($InputString)"
        return ""
    }
}

$projects = @{}
$sqCodeCoverage_Before=0
$sqLineCoverage_Before=0

function Get-MSBuild() {
    Enter-Section $MyInvocation.MyCommand

    $_decSep = [System.Threading.Thread]::CurrentThread.CurrentUICulture.NumberFormat.CurrencyDecimalSeparator;

    switch ($MSBuildVersion) {
        "14.0" {
            $obj1 = $(Get-ChildItem -Path "HKLM:\SOFTWARE\Wow6432Node\Microsoft\MSBuild\ToolsVersions\" | Where { $_.Name -match '\\\d+.\d+$' } | Sort-Object -property  @{Expression = {[System.Convert]::ToDecimal($_.Name.Substring($_.Name.LastIndexOf("\") + 1).Replace(".", $_decSep).Replace(",", $_decSep))}} -Descending | Select-Object -First 1)
            $MSBuildBaseDir = (Get-ItemProperty -Path Registry::$obj1).MSBuildToolsPath
            $MSBuildExec = Join-Path $MSBuildBaseDir "msbuild.exe"
        }
        "15.0" {
            if (!$vsInstance) {
                $vsInstance = (Get-VSSetupInstance | Select-VSSetupInstance -Version '15.0' | Where-Object { $_.InstallationPath.Contains("2017") })[-1].InstallationPath
            }
            Write-Host "vsInstance.InstallationPath=$($vsInstance)"
            $MSBuildExec = Join-Path "$($vsInstance)" "MSBuild\15.0\Bin\msbuild.exe"
            
        }
        "16" {
            $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2019") })[-1].InstallationPath
            $MSBuildExec = Join-Path $vsInstance 'MSBuild\Current\Bin\msbuild.exe'
        }
        "17" {
            $vsInstance = (Get-VSSetupInstance | Where-Object { $_.InstallationPath.Contains("2022") })[-1].InstallationPath
            $MSBuildExec = Join-Path $vsInstance 'MSBuild\Current\Bin\msbuild.exe'
        }
        Default {
        }
    }

    Exit-Section $MyInvocation.MyCommand
    return $MSBuildExec
}

# determine msbuild location information
$MSBuildExec = Get-MSBuild
$msBuildLocation = [System.IO.Path]::GetDirectoryName($MSBuildExec)
Write-Host "MSBuildExec: $MSBuildExec"
Write-Host "msBuildLocation: $msBuildLocation"

function Load-Project-Info($projectFile) {

    Write-Host "loading: $projectFile"

    $proj = [Microsoft.Build.Evaluation.Project] "$projectFile"
    $configurationProperty = $proj.SetProperty("Configuration", $BuildConfiguration)
    $proj.ReevaluateIfNecessary()
    $targetPath = $proj.GetPropertyValue("TargetPath")

    if (-Not([String]::IsNullOrEmpty("$($proj.GetPropertyValue("TargetPath"))"))) {
        $projectInfo = New-Object -TypeName PSObject -Property @{
            TargetDir          = $proj.GetPropertyValue("TargetDir")
            TargetPath         = $proj.GetPropertyValue("TargetPath")
            ProjectName        = $proj.GetPropertyValue("ProjectName")
            ProjectFileName    = $proj.GetPropertyValue("ProjectFileName")
            TargetName         = $proj.GetPropertyValue("TargetName")
            TargetFileName     = $proj.GetPropertyValue("TargetFileName")
            ProjectSdk         = $proj.xml.Sdk
            ProjectToolsVerion = $proj.ToolsVersion
            TargetFramework    = $proj.GetPropertyValue("TargetFramework")
			PluginId           = ""			
        }
    }
    else {
        $calcTargetDir = Join-Path $proj.DirectoryPath $proj.GetPropertyValue("OutputPath")
        if ($proj.GetPropertyValue("OutputType") -eq "Library") { $projFileType = ".dll" } else { $projFileType = ".exe" }
        $projTargetFileName = "$($proj.GetPropertyValue("AssemblyName"))$projFileType"

        # to get TargetPath, TargetDir + Loop tru TargetFrameworks + TargetFileName
        $projectInfo = New-Object -TypeName PSObject -Property @{
            TargetDir          = $calcTargetDir
            #TargetPath=$proj.GetPropertyValue("TargetPath")
            ProjectName        = (gci $proj.xml.FullPath).BaseName
            ProjectFileName    = (gci $proj.xml.FullPath).Name
            TargetName         = $proj.GetPropertyValue("AssemblyName")
            TargetFileName     = $projTargetFileName
            ProjectSdk         = $proj.xml.Sdk
            ProjectToolsVerion = $proj.ToolsVersion
            TargetFrameworks   = $proj.GetPropertyValue("TargetFrameworks")
			PluginId           = ""	
        }
    }

    $proj.ProjectCollection.UnloadProject($proj)
    $projects.Add($projectFile, $projectInfo)

    Write-Host $projectInfo

    return $projectInfo
}

function Get-Project-Info($projectFile) {

    if ($projects.ContainsKey("$projectFile")) {
        $projectInfo = $projects["$projectFile"]
    }
    else {
        $projectInfo = Load-Project-Info "$projectFile"
		$projectDir = [System.IO.Path]::GetDirectoryName($projectFile);
		$manifestFiles = [System.IO.Directory]::GetFiles($projectDir, "manifest.json", [System.IO.SearchOption]::AllDirectories);
		if ($manifestFiles.Length -gt 0)
		{
			$manifest = (Get-Content -Raw -Path $manifestFiles[0] | ConvertFrom-Json)
			$projectInfo.PluginId = $manifest.id;
		}
    }

    return $projectInfo
}

function Restore-NugetPackages() {
    
    Enter-Section $MyInvocation.MyCommand

    $slns = @();
    if (Test-PathSafe "$txtBuildOrderFile") {
        $slns = [System.IO.File]::ReadAllLines("$txtBuildOrderFile") | Foreach-Object { Join-Path "$ProjectRoot" $_ }
    }
    else {
        $slns = Get-ChildItem  -Path "$ProjectRoot" -Filter *.sln -Recurse | Foreach-Object { $_.FullName }
    }
    Write-Output "Restoring: '$($slns -join ",")'"
    $slns | 
        Where-Object { $_ } |
        Foreach-Object {
        if ($hlProjectType -eq "dotnetcorewebapp") {
            $command = "`"$_`" /t:Restore /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform=`"$BuildPlatform`" /m:$MaxCPUCount"
            Write-Host "Restore Command = `"$MSBuildExec`" $command"
            & "$MSBuildExec" "$_" /t:Restore /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform="$BuildPlatform" /m:$MaxCPUCount
            If ($LastExitCode -ne 0) {
                # Fail the build
                Write-Error "MSBuild failure for Restore-NugetPackages process!  Please inspect the log for the build error."
                exit $LastExitCode
            }
        }
        else {
            $nugetArgs = "restore `"$_`" -msbuildpath `"$msBuildLocation`""
            Write-Host "nugetArgs = $nugetArgs"
            nuget.exe restore "$_" -msbuildpath "$msBuildLocation"
        }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Clean-Project() {

    Enter-Section $MyInvocation.MyCommand
    
    Write-Host "About to Clean the Project..."
    if (Test-Path "$ProjectRoot\.sonarqube") {
        Remove-Item "$ProjectRoot\.sonarqube" -recurse
    }
    if (Test-Path "$ProjectRoot\deploy") {
        Remove-Item "$ProjectRoot\deploy" -recurse
    }
    if (Test-Path "$ProjectRoot\TestResults") {
        Remove-Item "$ProjectRoot\TestResults" -recurse
    }

    $slns = @();
    if (Test-PathSafe "$txtBuildOrderFile") {
        $slns = [System.IO.File]::ReadAllLines("$txtBuildOrderFile") | Foreach-Object { Join-Path "$ProjectRoot" $_ }
    }
    else {
        $slns = Get-ChildItem  -Path "$ProjectRoot" -Filter *.sln -Recurse | Foreach-Object { $_.FullName }
    }
    Write-Output "Cleaning: '$($slns -join ",")'"
    $slns | 
        Where-Object { $_ } |
        Foreach-Object {
            $buildCommand = "`"$_`" /t:Clean /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform=`"$BuildPlatform`" /m:$MaxCPUCount"
            Write-Host "Clean Command = `"$MSBuildExec`" $buildCommand"
            #Invoke-Command3 -program "$MSBuildExec" -argumentString "$buildCommand" -WorkingDirectory "$ProjectRoot"
            #&"$MSBuildExec" $buildCommand
            &"$MSBuildExec" "$_" /t:Clean /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform="$BuildPlatform" -verbosity:m /m:$MaxCPUCount
            If ($LastExitCode -ne 0) {
                # Fail the build
                Write-Error "MSBuild failure for Clean-Project process!  Please inspect the log for the build error."
                exit $LastExitCode
            }
        }

    if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }
    
    Exit-Section $MyInvocation.MyCommand
}

function Create-Packages() {

    Enter-Section $MyInvocation.MyCommand

    $include = "*.Messages.csproj", "*.Library.*c*proj","*.Library.vbproj"
    if ($infoFile.nugetPackages){
        $include = $include + $infoFile.nugetPackages
    }

    $MessagesLibraryObjs = Get-ChildItem  -Path "$ProjectRoot\src" -Include $include -File -Recurse
    Write-Host "Found Messages and Libraries projects = $($MessagesLibraryObjs.Count)."
    $MessagesLibraryObjs | Foreach-Object { Write-Host " - $($_.FullName)" }
    $MessagesLibraryObjs | Foreach-Object { Create-NuGetPackage $_.FullName }

    # Integration Tests
    if (Test-PathSafe "$ProjectRoot\test\IntegrationTests") {
        $IntegrationTestsObj = Get-ChildItem  -Path "$ProjectRoot\test\IntegrationTests" -Filter *.csproj -File -Recurse
        Write-Host "Found Integration Tests projects = $($IntegrationTestsObj.Count)."
        $IntegrationTestsObj | Foreach-Object { Write-Host " - $($_.FullName)" }
        if ($IntegrationTestsObj.Count -gt 0) {
            Create-IntTestChocoPackage "IntegrationTests"
        }
    }

    # Performance Tests
    if (Test-PathSafe "$ProjectRoot\test\PerformanceTests") {
        $PerformanceTestsObj = Get-ChildItem -Path "$ProjectRoot\test\PerformanceTests" -Filter *.csproj -File -Recurse
        Write-Host "Found Performance Tests projects = $($PerformanceTestsObj.Count)."
        $PerformanceTestsObj | Foreach-Object { Write-Host " - $($_.FullName)" }
        if ($PerformanceTestsObj.Count -gt 0) {
            Create-IntTestChocoPackage "PerformanceTests"
        }
    }

    # Services
    $ServicesObjs = Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.Service.csproj -File -Recurse
    Write-Host "Found Services projects = $($ServicesObjs.Count)."
    $ServicesObjs | Foreach-Object { Write-Host " - $($_.FullName)" }
    $ServicesObjs | Foreach-Object { Create-ChocoPackage $_.FullName }

    # WebApps
    $WebAppsObjs = Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.WebApp.csproj -File -Recurse
    Write-Host "Found WebApp projects = $($WebAppsObjs.Count)."
    $WebAppsObjs | Foreach-Object { Write-Host " - $($_.FullName)" }
    $WebAppsObjs | Foreach-Object { Create-ChocoWebAppPackage $_.FullName }

    # Plugins
    $PluginsObjs = Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.Plugin.csproj -File -Recurse
    Write-Host "Found Plugin projects = $($PluginsObjs.Count)."
    $PluginsObjs | Foreach-Object { Write-Host " - $($_.FullName)" }
    $PluginsObjs | Foreach-Object { Create-PluginPackage $_.FullName }

    Exit-Section $MyInvocation.MyCommand
}

function GetPackageIdMask($projectFile){
    $packageId = [System.IO.Path]::GetFileNameWithoutExtension($projectFile);
    $projectFilePath = Get-ChildItem  -Path "$ProjectRoot\src" -Include $projectFile -File -Recurse
    if ($projectFilePath){
        $packageId = Select-Xml -Path $projectFilePath -XPath '/Project/PropertyGroup/PackageId' | ForEach-Object { $_.Node.InnerXML }
    }

    $packageId = $packageId + ".*.nupkg";
    Write-Host "using package `"$packageId`" for $projectFile"
    return $packageId;
} 

function Deploy-Packages() {
    Enter-Section $MyInvocation.MyCommand

    if (Test-PathSafe "$deployFolder" ) {
        #This is for the normal Framework
        Write-Host "Finding packages in $deployFolder"
        $include = "*.Library.*.nupkg", "*.Messages.*.nupkg"
        if ($infoFile.nugetPackages){
            $pFiles = $infoFile.nugetPackages | % {GetPackageIdMask($_)}
            $include = $include + $pFiles
        }
        $libPackages = Get-ChildItem  -Path "$deployFolder\*" -Include $include
        Write-Host "Found Libary packages = $($libPackages.Count)."
        $servicePackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *.Service.*.nupkg -Exclude *IntegrationTest*.nupkg, *PerformanceTests*.nupkg
        Write-Host "Found Service packages = $($servicePackages.Count)."
        $webappPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *.WebApp.*.nupkg
        Write-Host "Found WebApp packages = $($webappPackages.Count)."
        $inttestPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *IntegrationTest*.nupkg
        Write-Host "Found IntegrationTests packages = $($inttestPackages.Count)."
        $perftestPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *PerformanceTests*.nupkg
        Write-Host "Found PerformanceTests packages = $($perftestPackages.Count)."
        $msiInstallerPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *.msi
        Write-Host "Found MSI installer packages = $($msiInstallerPackages.Count)."
        $pluginPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *.plx
        Write-Host "Found Plugin packages = $($pluginPackages.Count)."
        $pluginChocoPackages = Get-ChildItem  -Path "$deployFolder\*" -Filter *.Plugin.*.nupkg
        Write-Host "Found Plugin choco packages = $($pluginChocoPackages.Count)."

        $libPackages | ForEach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteNuGetRepo
            }
        }

        $servicePackages | Foreach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteChocoRepo
            }
        }

        $webappPackages | Foreach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteChocoRepo
            }
        }

        $inttestPackages | Foreach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteChocoRepo
            }
        }

        $perftestPackages | Foreach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteChocoRepo
            }
        }

        $msiInstallerPackages | Foreach-Object {
            Push-NuGetPackage $_.FullName $saasRemoteBinRepo
        }

        $pluginChocoPackages | Foreach-Object {
            if ($IsLocalBuild) {
                Push-NuGetPackage $_.FullName $localNuGetRepo
            } else {
                Push-NuGetPackage $_.FullName $saasRemoteChocoRepo
            }
        }

        Publish-Plx $deployFolder
    }
    else {
        Write-Host "Deploying is skipped because the Deploy folder doesn't exist."
    }

    Exit-Section $MyInvocation.MyCommand
}

function Rename-Packages() {
    # Rename first msi file found
    if ($infoFile.msiName) {
        $msiFile = Get-ChildItem $deployFolder\*.msi | Select-Object -First 1

        if ($msiFile) {
            $newName = "$($msiFile.DirectoryName)\$($infoFile.msiName)-$Env:PLNKCI_PACKAGE_VERSION.msi"
            if ([System.IO.File]::Exists($newName)) { Remove-Item $newName }
            Rename-Item $msiFile $newName
        }
    }
}

function Update-PackagesConfig($projectFilePath) {

    Enter-Section $MyInvocation.MyCommand

    Write-Host "projectFilePath = $projectFilePath"
    $projectDirPath = Split-Path $projectFilePath -Parent
    Write-Host "projectDirPath = $projectDirPath"
    $packgesConfigFile = Join-Path $projectDirPath "packages.config"
    Write-Host "packgesConfigFile = $packgesConfigFile"
    if (Test-PathSafe "$packgesConfigFile") {
        $xdoc = [xml](get-content "$packgesConfigFile")
        $packageNodes = $xdoc.SelectNodes("//packages/package")
        foreach ($package in $packageNodes) {
            $pkgName = $package.id
            $pkgVersion = $package.version
            $nugetPackageFiles = Get-ChildItem -Path "$deployFolder" -File -Recurse -include *.nupkg | % { $_.FullName }
            foreach ($File in $nugetPackageFiles) { 
                Write-Verbose "File to Process: $File"
                $depPkgId = Get-NuGetPackageId "$File"
                $depPkgVersion = (Get-NuGetPackageVersion "$File").ToString()

                if (("$pkgName" -eq "$depPkgId") -And ("$pkgVersion" -ne "$depPkgVersion")) {
                    Write-Host "Dependency is out of sync for: $pkgName . Version $pkgVersion versus $depPkgVersion ."
                    $upgradeArgs = "update $projectFilePath -Id $depPkgId -Prerelease -Verbose -FileConflictAction Overwrite"
                    Write-Host "upgradeArgs = $upgradeArgs"
                    Invoke-Command3 -program "nuget.exe" -argumentString "$upgradeArgs" -WorkingDirectory "$ProjectRoot"
                    #NuGetUpdateProject solutionDir upgradeArgs ("NuGet Package" + depPkgId + "updated") ("NuGet Package " + depPkgId + " update failed")
                }
            }
        }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Get-NuGetPackageId($packageFile) {
    $packageFileInfo = New-Object NuGet.OptimizedZipPackage($packageFile)
    return $packageFileInfo.Id
}

function Get-NuGetPackageVersion($packageFile) {
    $packageFileInfo = New-Object NuGet.OptimizedZipPackage($packageFile)
    return $packageFileInfo.Version
}

function Get-AssemblyName($projectPath) {

    [xml]$xml = Get-Content $projectPath
    $assmName = $xml.SelectSingleNode("//AssemblyName").InnerText
    if ($null -eq $assmName)
    {
        $namespaceMgr = New-Object System.Xml.XmlNamespaceManager($xml.NameTable)
        $namespaceMgr.AddNamespace("ms", "http://schemas.microsoft.com/developer/msbuild/2003")
        $assmName = $xml.SelectSingleNode("//ms:AssemblyName", $namespaceMgr).InnerText
    }
    return $assmName
}

function Copy-ApiHubNugetPackage($projectPath) {

    Enter-Section $MyInvocation.MyCommand

    Write-Host $projectPath
    [xml]$xml = Get-Content $projectPath
    $apiPackages = ""

    # multiple services
    if ($infoFile.services) {
        $assmName = Get-AssemblyName($projectPath)
        Write-Host "AssemblyName: $($assmName)"
        foreach ($s in $infoFile.services) {
            if ($s.serviceName -eq $assmName) {
                $apiPackages = $s.apiPackages
            }
        }
    }

    if ($apiPackages -eq "") {
        $apiPackages = $infoFile.ApiHubNugetPackage
    }

    Write-Host "About to include api package(s): $($apiPackages)"
    $apiPackages.Split(",") | ForEach-Object {

        Write-Host "About to include nuget package $($_.Trim()) for ApiHub reference package."
        if (-not (Test-Path "$($chocoTempFolder)\SubNuGet")) { 
            New-Item -Path "$($chocoTempFolder)\SubNuget" -ItemType "directory" | Out-Null 
        }

        # Find version of messages in aspnetcore projects
        if ($hlProjectType -eq "aspnetcoreapp") {
            Write-Host "Determining required message version ..."
            $refNode = $xml.SelectNodes("//PackageReference[@Include='$($_.Trim())']")
            if ($refNode.Count -gt 0) {
                $msgVer = "$($refNode.Version)"
                Write-Host "About to install message nuget version: $($msgVer)"
                nuget install $_.Trim() -Version $msgVer -OutputDirectory "$packagesFolder"
            }
        }

        Write-Host "Searching for $($_.Trim()) in 'deploy' folder"
        $NugetPackagePath = (Get-ChildItem "$(Join-Path $ProjectRoot "deploy")\$($_.Trim())*" | Select-Object -Last 1).FullName
        if (-Not([String]::IsNullOrEmpty("$NugetPackagePath"))) {

            Write-Host "Found ApiHub Package: $NugetPackagePath"

            #Create project level nuget.config if does not exist and add to it local folder source
            $projectNugetConfigPath = "$ProjectRoot\nuget.config"
            if (-not (Test-Path -path $projectNugetConfigPath))
            { 
                $nugetConfigTemplate = "<?xml version=""1.0"" encoding=""utf-8""?><configuration/>"
                Write-Host "Creating nuget.config at $projectNugetConfigPath"
                $nugetConfigTemplate | Out-File $projectNugetConfigPath -Encoding utf8
            }
            Write-Host "Adding local source as $deployFolder"
            nuget sources add -name localdeploy -source $deployFolder -configfile $projectNugetConfigPath

            nuget install $_.Trim() -OutputDirectory "$packagesFolder" -Version $version -SolutionDirectory $ProjectRoot
			If ($LastExitCode -ne 0) {
				# Fail the build
				Write-Error "nuget.exe failure for Copy-ApiHubNugetPackage process!  Please inspect the log for the build error."
				exit $LastExitCode
			}
			
            $NugetPackageDirName = [IO.Path]::GetFileNameWithoutExtension($NugetPackagePath)
            $NugetMessageDirPath = "$($packagesFolder)\$($NugetPackageDirName)"
            if (Test-Path $NugetMessageDirPath) {
                Write-Host "Found ApiHub Package: $NugetMessageDirPath"
                Copy-Item "$($NugetMessageDirPath)" "$($chocoTempFolder)\SubNuGet" -Recurse
            }
        } else {
            Write-Host "Searching for $($_.Trim()) in 'packages' folder"
            $NugetMessageDirPath = (Get-ChildItem "$($packagesFolder)\$($_.Trim())*" | Select-Object -Last 1).FullName
            if (Test-PathSafe $NugetMessageDirPath) {
                Write-Host "Found ApiHub Package: $NugetMessageDirPath"
                Copy-Item "$($NugetMessageDirPath)" "$($chocoTempFolder)\SubNuGet" -Recurse
            }
        }
    }

    if (Test-Path "$($chocoTempFolder)\SubNuGet") {

        # Create entry for Messages Nuget package, to be leveraged by ApiHub
        # Load the Nuspec document
        [xml]$nuspecXML = Get-Content "$nuspecTemplate"
        #find the root/package/files/file node to see if any file elements exist
        $fileElements = $nuspecXML.package.files.file

        $nugetFileElement = $nuspecXML.CreateElement("file")
        $nugetFileElement.SetAttribute("src", "$($chocoTempFolder)\SubNuGet\**")
        $nugetFileElement.SetAttribute("target", "SubNuget")
        $resultsOfAppend = $nuspecXML.package.files.AppendChild($nugetFileElement)

        $nuspecXML.Save("$nuspecTemplate")
    }
    Exit-Section $MyInvocation.MyCommand
}

function Create-NuGetPackage($projectPath) {
    
    Enter-Section $MyInvocation.MyCommand

    Write-Host "Create NuGet package for: $projectPath"
    $projectInfo = Get-Project-Info $projectPath
    $workingDir = Split-Path "$projectPath" -Parent
    #$projectName = Split-Path "$projectPath" -Leaf
    $projectFileName = $projectInfo.ProjectFileName
    $ProjectSdk = $projectInfo.ProjectSdk
    $currentPackageDir = "$($deployFolder)\."
    if (-Not($ProjectSdk -eq "Microsoft.NET.Sdk")) {
        $packArgs = "pack $($projectFileName) -IncludeReferencedProjects -Prop Configuration=$($BuildConfiguration) -OutputDirectory `"$($currentPackageDir)`" -version $version -Properties author=Schlumberger"
        #NuGet workingDir packArgs ("NuGet Package" + projectFileName + "created") ("NuGet Package " + projectFileName + " creation failed")
        Write-Host "Nuget package arguments: $packArgs"
        Sign-Folder $projectInfo.TargetDir
    }
    if ($ProjectSdk -eq "Microsoft.NET.Sdk") {
        # Generate nuspec file
        # Note: This msbuild command to generate .nuspec file overwrites the already-signed project output. As a 
        # quick fix, an additional call to "Sign-ProjectOutput" is added below
        $buildArgs = "`"$($_.FullName)`" /t:GenerateNuspec /m:$MaxCPUCount /nodeReuse:false /p:RestorePackages=false /p:Optimize=true  /p:DebugSymbols=true /p:Configuration=$BuildConfiguration -verbosity:m /p:PackageVersion=$version"
        Write-Host "Generate Nuspec target = `"$MSBuildExec`" $buildArgs"
        #Invoke-Command3 -program "$MSBuildExec" -argumentString "$buildArgs" -WorkingDirectory "$ProjectRoot"
        &"$MSBuildExec" "$($_.FullName)" /t:GenerateNuspec /m:$MaxCPUCount /nodeReuse:false /p:RestorePackages=false /p:Optimize=true  /p:DebugSymbols=true /p:Configuration=$BuildConfiguration /p:PackageVersion=$version
        If ($LastExitCode -ne 0) {
            # Fail the build
            Write-Error "GenerateNuspec failure!  Please inspect the log for the build error."
            exit $LastExitCode
        }
        Sign-ProjectOutput($projectPath)

        # Get Nuspec file path
        $loclNuspecFileDir = Join-Path (Join-Path $workingDir "obj") "$BuildConfiguration"
        $loclNuspecFilePath = (Get-ChildItem -Path "$loclNuspecFileDir" -Filter *.nuspec -File | Select-Object -First 1).FullName
    
        # Create package
        $packArgs = "pack $($loclNuspecFilePath) -OutputDirectory `"$($currentPackageDir)`""
        Write-Host "Nuget package arguments: $packArgs"
    }
    $nugetProc = Start-Process "nuget.exe" -ArgumentList "$packArgs"  -WorkingDirectory "$workingDir" -Wait -PassThru -NoNewWindow
    If ($nugetProc.ExitCode -ne 0) {
        # Fail the build
        Write-Error "nuget.exe failure for Create-NuGetPackage process!  Please inspect the log for the build error."
        exit $nugetProc.ExitCode
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Create-ChocoPackage($projectPath) {

    Enter-Section $MyInvocation.MyCommand

    $projectInfo = Get-Project-Info "$projectPath"
    $workingDir = Split-Path "$projectPath" -Parent
    $projectName = $projectInfo.ProjectName

    Write-Host "projectName=$projectName"
    $targetName = $projectInfo.TargetName
    Write-Host "targetName=$targetName"

    $infoFile = Get-InfoFile

    Load-ProjectReferences $projectPath
    $tags = Create-TagsFromReferences $projectPath
    $projectVersion = $version

    $chocoTempFolder = Join-Path $deployFolder "chocoTemp"
    Write-Host "Got chocoTempFolder=$chocoTempFolder"
    if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }

    if (Test-PathSafe "$deployFolder") {
        Write-Host "Deploy Folder for Choco Package creation does exist."

        if (Test-PathSafe "$chocoTempFolder") {
            Write-Host "Clean Choco Temp directory: $chocoTempFolder"
            do {
                $FilesToRemove = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse  | select -expandproperty FullName
                $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
            } while ($FilesToRemove.count -gt 0)
            If (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" }
        }

        Write-Host "Create and copy Choco template files..."
        if (-not (Test-PathSafe $chocoTempFolder)) { New-Item -Path $chocoTempFolder -ItemType "directory" | Out-Null }
        
        # copy common choco folder
        if ($infoFile.choco -eq "standard") {
            Write-Host "copying common choco folder!"
            Copy-Item "$scriptRoot\Service\Chocolatey\*" "$chocoTempFolder" -Force -Recurse
        }

        # overwrite with any custom choco files from component
        if (Test-PathSafe "$ProjectRoot\cdscripts\Service\Chocolatey") {
            Copy-Item "$ProjectRoot\cdscripts\Service\Chocolatey\*" "$chocoTempFolder" -Force -Recurse
        }
    
        $nuspecTemplate = Join-Path "$chocoTempFolder" "$($projectName).nuspec"
        $nuspecOrigTemplate = Join-Path "$chocoTempFolder" "service.nuspec.template"
        Rename-Item $nuspecOrigTemplate $nuspecTemplate -force
        $chocoBeforeModifyTemplate = Join-Path "$chocoTempFolder" "tools\chocolateybeforemodify.ps1"
        $chocoInstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyinstall.ps1"
        $chocoUninstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyuninstall.ps1"
        $serviceZipFile = "$($deployFolder)\$($targetName).zip"

        Write-Host "Now, find and replace Choco template files..."
        $TemplateFiles = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse -include *.nuspec, *.ps1 | select -expandproperty FullName
        $TemplateFiles | Foreach-Object { 
            $templateFile = $_
            Write-Host "Finding-and-Replaceing template: $templateFile"

            (Get-Content "$templateFile").replace('__ID__', $targetName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__VERSION__', $version) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TITLE__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__AUTHORS__', "SLB") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__URL__', "http://www.planck.slb.com") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TAGS__', $tags) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SUMMARY__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__DESCRIPTION__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TOOL_FILES_SOURCE__', "$($chocoTempFolder)\tools") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_SOURCE__', "$serviceZipFile") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_TARGET__', "service") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_NAME__', $targetName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_EXE__', "$($targetName).exe") | Set-Content "$templateFile"
        }

        # Get the name of the Message Nuget Package and copy into the Choco package
        if (-Not([String]::IsNullOrEmpty("$($infoFile.ApiHubNugetPackage)"))) {
            Copy-ApiHubNugetPackage $projectPath
        }

        # Find IntegrationTests zip file and mark Service package that accompanying
        # IntegrationTests package exists.
        Write-Host "NEED TO FIND IntegrationTests zip file!"
        $IntTestZipFile = "$($targetName).IntegrationTests.zip"
        Write-Host "IntTestZipFile=$IntTestZipFile"
        $IntTestZipFileCount = (gci "$deployFolder" -filter $IntTestZipFile | Measure-Object).Count
        Write-Host "IntTestZipFileCount=$IntTestZipFileCount"
        if ($IntTestZipFileCount -gt 0) {
            Write-Host "Need to modify nuspec file to add IntegrationTests.txt file."
            Set-Content "$chocoTempFolder\IntegrationTests.txt" "$($targetName).IntegrationTests:$($version)"
            [xml]$nuspecXML = Get-Content "$nuspecTemplate"
            $fileElements = $nuspecXML.package.files.file
            $nugetFileElement = $nuspecXML.CreateElement("file")
            $nugetFileElement.SetAttribute("src", "$($chocoTempFolder)\IntegrationTests.txt")
            $nugetFileElement.SetAttribute("target", "")
            $resultsOfAppend = $nuspecXML.package.files.AppendChild($nugetFileElement)
            $nuspecXML.Save("$nuspecTemplate")
        }

        # Find PerformanceTests zip file and mark Service package that accompanying
        # PerformanceTests package exists.
        Write-Host "NEED TO FIND PerformanceTests zip file!"
        $PerfTestZipFile = "$($targetName).PerformanceTests.zip"
        Write-Host "PerfTestZipFile=$PerfTestZipFile"
        $PerfTestZipFileCount = (gci "$deployFolder" -filter $PerfTestZipFile | Measure-Object).Count
        Write-Host "PerfTestZipFileCount=$PerfTestZipFileCount"
        if ($PerfTestZipFileCount -gt 0) {
            Write-Host "Need to modify nuspec file to add PerformanceTests.txt file."
            Set-Content "$chocoTempFolder\PerformanceTests.txt" "$($targetName).PerformanceTests:$($version)"
            [xml]$nuspecXML = Get-Content "$nuspecTemplate"
            $fileElements = $nuspecXML.package.files.file
            $nugetFileElement = $nuspecXML.CreateElement("file")
            $nugetFileElement.SetAttribute("src", "$($chocoTempFolder)\PerformanceTests.txt")
            $nugetFileElement.SetAttribute("target", "")
            $resultsOfAppend = $nuspecXML.package.files.AppendChild($nugetFileElement)
            $nuspecXML.Save("$nuspecTemplate")
        }

        Write-Host "Delete existing Choco Package..."
        Remove-Item "$chocoTempFolder\*.nupkg"

        Write-Host "Create the Choco package using $nuspecTemplate ..."
        #Invoke-Command3 "choco" "pack `"$($nuspecTemplate)`" -force" "$chocoTempFolder"
        Write-Host "Choco pack command to execute: choco.exe pack `"$($nuspecTemplate)`" --force --outputdirectory=`"$($deployFolder)`""
        choco.exe pack "$($nuspecTemplate)" --force --outputdirectory="$($deployFolder)"
        If ($LastExitCode -ne 0) {
            # Fail the build
            Write-Error "Choco failure for package process!  Please inspect the log for the build error."
            exit $LastExitCode
        }
    
        Write-Host "Move the Choco package to the Deploy folder..."
        Move-Item -Path "$chocoTempFolder\*.nupkg" -Destination "$deployFolder" -Force
        if (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" -Force -Recurse }
    }
    else { Write-Host "Create-ChocoPackage not executed: $deployFolder does not exist."}

    Exit-Section $MyInvocation.MyCommand
}

function Create-PluginPackage($projectPath) {

    Enter-Section $MyInvocation.MyCommand

    $projectInfo = Get-Project-Info $projectPath
    $projectDirPath = Split-Path $projectPath -Parent
    $projectTargetDir = $projectInfo.TargetDir
    $projectTargetName = $projectInfo.TargetName
	if (-Not [string]::IsNullOrEmpty($projectInfo.PluginId))
	{
		$projectTargetName = $projectInfo.PluginId;
	}
    $destZipFile = "$deployFolder\$($projectTargetName).plx"

    $runtimeForBuild = Get-Runtime $projectTargetName
    $projectBuildDir = Join-Path $projectTargetDir "\$runtimeForBuild\publish"
    Write-Host "projectBuildDir Path: $($projectBuildDir)"

    # If DownloadThirdPartyDependencies is enabled, call download-third-party-dependencies.ps1 to download .nupkgs into "\$runtimeForBuild\publish"
    if ($DownloadThirdPartyDependencies -eq "true") {
        Write-Host "DownloadThirdPartyDependencies is enabled, proceeding..."
        $manifestPath = Join-Path $projectTargetDir "\$runtimeForBuild\manifest.json"
        $destinationDirectory = Join-Path $projectTargetDir "\$runtimeForBuild\publish\dependencies"
        Write-Host "manifestPath Path: $($manifestPath)"
        Write-Host "destinationDirectory Path: $($destinationDirectory)"
        DownloadThirdPartyDependencies $manifestPath $destinationDirectory $Env:PUSHER_USER $Env:PUSHER_PASSWORD
    }

    Write-Host "creating plugin structure"
    $plxFolder = Join-Path $deployFolder "plxTemp"
    if (-not (Test-PathSafe $plxFolder)) {
        Write-Host "Creating $plxFolder"
        New-Item -Path "$($plxFolder)" -ItemType "directory" -Force | Out-Null 
    }

    Write-Host "plxFolder: $($plxFolder)"
    Copy-Item -Path "$($projectBuildDir)\*" -Destination "$($plxFolder)" -Recurse

    $pyApp = "$($Env:Agent_TempDirectory)/pyinstaller/bin"
    if (Test-PathSafe $pyApp) {
        Write-Host "Found $pyApp"
        New-Item -Path "$($plxFolder)/py-bin" -ItemType "directory" -Force | Out-Null
        Copy-Item -Path "$pyApp/*" -Destination "$($plxFolder)/py-bin/" -Recurse
    }

    Write-Host "signing files in folder: $($plxFolder)"
    Sign-Folder "$plxFolder"

    Write-Host "plugin target path: $($destZipFile)"
    ZipFiles "$destZipFile" "$plxFolder"

    $workingDir = $deployFolder

    $pluginPackages = Get-ChildItem -Path "$workingDir" -Recurse -Filter *.plx
    Write-Host "Found Plugin packages = $pluginPackages"

    # rename package (with version number)
    RenamePlx $workingDir

    $pluginPackages = Get-ChildItem -Path "$workingDir" -Recurse -Filter *.plx
    Write-Host "Renamed Plugin packages = $pluginPackages"

    #create plugin choco package if createPluginChoco variable is set to true
    $createPluginChoco = Get-EnvironmentVariableBool 'createPluginChoco' $false
    if($createPluginChoco)
    {    
        Create-PluginChocoPackage $projectInfo.TargetName $projectTargetName $workingDir
    }
    Exit-Section $MyInvocation.MyCommand
}

function Create-PluginChocoPackage($packageName, $pluginName, $plxDir) {
    Enter-Section $MyInvocation.MyCommand
    if ([string]::IsNullOrWhitespace($pluginName)) {
        Write-Host "missing plugin name"
        return
    }

    if ([string]::IsNullOrWhitespace($plxDir)) {
        Write-Host "missing plx directory"
        return
    }

    $chocoTempFolder = Join-Path $deployFolder "chocoTemp"
    Write-Host "Got chocoTempFolder=$chocoTempFolder"
    if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }
    
    if (Test-PathSafe "$deployFolder") {
        Write-Host "Deploy Folder for Choco Package creation does exist."

        if (Test-PathSafe "$chocoTempFolder") {
            Write-Host "Clean Choco Temp directory: $chocoTempFolder"
            do {
                $FilesToRemove = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse  | select -expandproperty FullName
                $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
            } while ($FilesToRemove.count -gt 0)
            If (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" }
        }

        Write-Host "Create and copy Choco template files..."
        if (-not (Test-PathSafe $chocoTempFolder)) { New-Item -Path $chocoTempFolder -ItemType "directory" | Out-Null }
        
        # copy common choco folder
        if ($infoFile.choco -eq "standard") {
            Write-Host "copying common choco folder!"            
            Copy-Item "$scriptRoot\Plugin\Chocolatey\*" "$chocoTempFolder" -Force -Recurse
        }

        $nuspecTemplate = Join-Path "$chocoTempFolder" "$($pluginName).nuspec"
        $nuspecOrigTemplate = Join-Path "$chocoTempFolder" "plugin.nuspec.template"
        Rename-Item $nuspecOrigTemplate $nuspecTemplate -force
                
        Write-Host "Now, find and replace Choco template files..."
        $TemplateFiles = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse -include *.nuspec, *.ps1 | select -expandproperty FullName
        $TemplateFiles | Foreach-Object { 
            $templateFile = $_
            Write-Host "Finding-and-Replaceing template: $templateFile"

            (Get-Content "$templateFile").replace('__ID__', $packageName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__VERSION__', $version) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TITLE__', $pluginName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__AUTHORS__', "SLB") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__URL__', "http://www.planck.slb.com") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TAGS__', $tags) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SUMMARY__', $pluginName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__DESCRIPTION__', $pluginName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TOOL_FILES_SOURCE__', "$($chocoTempFolder)\tools") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_SOURCE__', "$plxDir\*.plx") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_TARGET__', "plugin") | Set-Content "$templateFile"            
        }
      
        Write-Host "Delete existing Choco Package..."
        Remove-Item "$chocoTempFolder\*.nupkg"

        Write-Host "Create the Choco package using $nuspecTemplate ..."
        Write-Host "Choco pack command to execute: choco.exe pack `"$($nuspecTemplate)`" --force --outputdirectory=`"$($deployFolder)`""
        choco.exe pack "$($nuspecTemplate)" --force --outputdirectory="$($deployFolder)"
        If ($LastExitCode -ne 0) {
            # Fail the build
            Write-Error "Choco failure for package process!  Please inspect the log for the build error."
            exit $LastExitCode
        }
    
        Write-Host "Move the Choco package to the Deploy folder..."
        Move-Item -Path "$chocoTempFolder\*.nupkg" -Destination "$deployFolder" -Force
        if (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" -Force -Recurse }
    }
    else { Write-Host "Create-ChocoPackage not executed: $deployFolder does not exist."}

    Exit-Section $MyInvocation.MyCommand
}

function Create-ChocoWebAppPackage($projectPath) {
    
    Enter-Section $MyInvocation.MyCommand

    $projectInfo = Get-Project-Info "$projectPath"
    $workingDir = Split-Path "$projectPath" -Parent
    #$projectName = Split-Path "$projectPath" -Leaf
    $projectName = $projectInfo.ProjectName
    $targetName = $projectInfo.TargetName
    Load-ProjectReferences $projectPath
    $tags = Create-TagsFromReferences $projectPath
    #Write-Host "tags: $tags"
    $projectVersion = $version

    $chocoTempFolder = Join-Path $deployFolder "chocoTemp"
    Write-Host "Got chocoTempFolder=$chocoTempFolder"
    if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }
    #$chocoTempWorkingFolder = Join-Path $deployFolder "chocoTemp\Chocolatey"
    if (Test-PathSafe "$deployFolder") {
        Write-Host "Deploy Folder for Choco WebApp Package creation does exist."

        if (Test-PathSafe "$chocoTempFolder") {
            Write-Host "Clean Choco Temp directory: $chocoTempFolder"
            do {
                $FilesToRemove = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse  | select -expandproperty FullName
                $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
            } while ($FilesToRemove.count -gt 0)
            If (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" }
        }

        Write-Host "Create and copy Choco template files..."
        if (-not (Test-PathSafe $chocoTempFolder)) { New-Item -Path $chocoTempFolder -ItemType "directory" | Out-Null }
        Copy-Item "$ProjectRoot\cdscripts\Service\ChocoDNCWewbApp\*" "$chocoTempFolder" -Force -Recurse
    
        $nuspecTemplate = Join-Path "$chocoTempFolder" "$($projectName).nuspec"
        $nuspecOrigTemplate = Join-Path "$chocoTempFolder" "webapp.nuspec.template"
        Rename-Item $nuspecOrigTemplate $nuspecTemplate -force
        $chocoBeforeModifyTemplate = Join-Path "$chocoTempFolder" "tools\chocolateybeforemodify.ps1"
        $chocoInstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyinstall.ps1"
        $chocoUninstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyuninstall.ps1"
        $serviceZipFile = "$($deployFolder)\$($targetName).zip"

        $infoFile = Get-InfoFile
        # Get the name of the Message Nuget Package and copy into the Choco package
        if (-Not([String]::IsNullOrEmpty("$($infoFile.ApiHubNugetPackage)"))) {
            Copy-ApiHubNugetPackage $projectPath
        }
        
        Write-Host "Now, find and replace Choco template files..."
        $TemplateFiles = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse -include *.nuspec, *.ps1 | select -expandproperty FullName
        $TemplateFiles | Foreach-Object { 
            $templateFile = $_
            Write-Host "Finding-and-Replaceing template: $templateFile"

            (Get-Content "$templateFile").replace('__ID__', $targetName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__VERSION__', $version) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TITLE__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__AUTHORS__', "SLB") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__URL__', "http://www.planck.slb.com") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TAGS__', $tags) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SUMMARY__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__DESCRIPTION__', $projectName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__TOOL_FILES_SOURCE__', "$($chocoTempFolder)\tools") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_SOURCE__', "$serviceZipFile") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_FILES_TARGET__', "service") | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_NAME__', $targetName) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SERVICE_EXE__', "$($targetName).exe") | Set-Content "$templateFile"

            #(Get-Content "$nuspecTemplate").replace('__PROJECT_NAME__', $infoFile.serviceName) | Set-Content "$nuspecTemplate"
            #(Get-Content "$nuspecTemplate").replace('__TITLE__', $infoFile.WebAppSiteName) | Set-Content "$nuspecTemplate"
            #(Get-Content "$nuspecTemplate").replace('__PATH_TO_DIST__', "$distFolder\**") | Set-Content "$nuspecTemplate"
        
            (Get-Content "$templateFile").replace('__ROOT_FOLDER_ON_DISK__', $infoFile.RootFolderOnDisk) | Set-Content "$templateFile"
            (Get-Content "$templateFile").replace('__SITENAME__', $infoFile.WebAppSiteName) | Set-Content "$templateFile"
        }
    
        Write-Host "Delete existing Choco Package..."
        Remove-Item "$chocoTempFolder\*.nupkg"

        Write-Host "Create the Choco package using $nuspecTemplate ..."
        #Invoke-Command3 "choco" "pack `"$($nuspecTemplate)`" -force" "$chocoTempFolder"
        Write-Host "Choco pack command to execute: choco.exe pack `"$($nuspecTemplate)`" --force --outputdirectory=`"$($deployFolder)`""
        choco.exe pack "$($nuspecTemplate)" --force --outputdirectory="$($deployFolder)"
        If ($LastExitCode -ne 0) {
            # Fail the build
            Write-Error "Choco failure for WebApp package process!  Please inspect the log for the build error."
            exit $LastExitCode
        }
    
        Write-Host "Move the Choco WebApp package to the Deploy folder..."
        Move-Item -Path "$chocoTempFolder\*.nupkg" -Destination "$deployFolder" -Force
        if (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" -Force -Recurse }
    }
    else { Write-Host "Create-ChocoWebAppPackage not executed: $deployFolder does not exist."}

    Exit-Section $MyInvocation.MyCommand
}

function Create-IntTestChocoPackage($PackageType) {
    
    Enter-Section $MyInvocation.MyCommand

    $ZipFileToUse = "$($PackageType).zip"

    $ZipFileCount = (gci "$deployFolder" -filter $ZipFileToUse | Measure-Object).Count
    Write-Host "ZipFileCount=$ZipFileCount"
    if ($ZipFileCount -gt 0) {
        # Services
        $ServicesObjs = Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.Service.csproj -File -Recurse | select -expandproperty FullName
        Write-Host "Found Services projects = $($ServicesObjs.Count)."
        if ($ServicesObjs.Count -gt 0) {
            $ServiceProject = $ServicesObjs | Select-Object -First 1
            Write-Host "ServiceProject=$ServiceProject"
            $projectInfo = Get-Project-Info "$ServiceProject"  
            $projectName = "$($projectInfo.TargetName).$($PackageType)"
            Write-Host "projectName=$projectName"
        }
        else {
            $infoFile = Get-InfoFile
            $projectName = "$($infoFile.serviceName).$($PackageType)"
            Write-Host "projectName=$projectName"
        }
        $projectVersion = $version
        Write-Host "projectVersion=$projectVersion"
    
        $chocoTempFolder = Join-Path $deployFolder "chocoTemp"
        Write-Host "Got chocoTempFolder=$chocoTempFolder"
        if (-not (Test-PathSafe "$deployFolder")) { New-Item -Path "$deployFolder" -ItemType "directory" | Out-Null }
        #$chocoTempWorkingFolder = Join-Path $deployFolder "chocoTemp\Chocolatey"
        if (Test-PathSafe "$deployFolder") {
            Write-Host "Deploy Folder for Choco Package creation does exist."

            if (Test-PathSafe "$chocoTempFolder") {
                Write-Host "Clean Choco Temp directory: $chocoTempFolder"
                do {
                    $FilesToRemove = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse  | select -expandproperty FullName
                    $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
                } while ($FilesToRemove.count -gt 0)
                If (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" -Force -Recurse }
            }

            Write-Host "Create and copy Choco template files..."
            if (-not (Test-PathSafe $chocoTempFolder)) { New-Item -Path $chocoTempFolder -ItemType "directory" | Out-Null }
            Copy-Item "$ProjectRoot\cdscripts\Service\IntegrationTests\*" "$chocoTempFolder" -Force -Recurse

            $nuspecTemplate = Join-Path "$chocoTempFolder" "$($projectName).nuspec"
            $nuspecOrigTemplate = Join-Path "$chocoTempFolder" "inttest.nuspec.template"
            Rename-Item $nuspecOrigTemplate $nuspecTemplate -force

            $chocoBeforeModifyTemplate = Join-Path "$chocoTempFolder" "tools\chocolateybeforemodify.ps1"
            $chocoInstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyinstall.ps1"
            $chocoUninstallTemplate = Join-Path "$chocoTempFolder" "tools\chocolateyuninstall.ps1"
            $serviceOrigZipFile = "$($deployFolder)\$($ZipFileToUse)"
            if (Test-PathSafe "$serviceOrigZipFile") {
                $serviceZipFile = "$($deployFolder)\$($projectName).zip"
                # Rename IntegrationTests.zip to projectName
                Rename-Item $serviceOrigZipFile $serviceZipFile -force
            }


            Write-Host "Now, find and replace Choco template files..."
            $TemplateFiles = Get-ChildItem -Path "$chocoTempFolder" -File -Recurse -include *.nuspec, *.ps1 | select -expandproperty FullName
            $TemplateFiles | Foreach-Object { 
                $templateFile = $_
                Write-Host "Finding-and-Replaceing template: $templateFile"

                (Get-Content "$templateFile").replace('__ID__', $projectName) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__VERSION__', $version) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__TITLE__', $projectName) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__AUTHORS__', "SLB") | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__URL__', "http://www.planck.slb.com") | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__TAGS__', $tags) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__SUMMARY__', $projectName) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__DESCRIPTION__', $projectName) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__TOOL_FILES_SOURCE__', "$($chocoTempFolder)\tools") | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__SERVICE_FILES_SOURCE__', "$serviceZipFile") | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__SERVICE_FILES_TARGET__', "tests") | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__SERVICE_NAME__', $projectName) | Set-Content "$templateFile"
                (Get-Content "$templateFile").replace('__SERVICE_EXE__', "$($projectName).exe") | Set-Content "$templateFile"
            }

            Write-Host "Delete existing Choco Package..."
            Remove-Item "$chocoTempFolder\*.nupkg"
            
            Write-Host "Create the Choco package..."
            Invoke-Command3 "choco" "pack `"$($nuspecTemplate)`" -force" "$chocoTempFolder"

            Write-Host "Move the Choco package to the Deploy folder..."
            Move-Item -Path "$chocoTempFolder\*.nupkg" -Destination "$deployFolder" -Force
            if (Test-PathSafe "$chocoTempFolder" ) { Remove-Item "$chocoTempFolder" -Force -Recurse }
        }
        else { Write-Host "Create-ChocoPackage not executed: $deployFolder does not exist."}
    }
    else {
        Write-Warning "There are no $($ZipFileToUse) file found.  This means there are Integration Test projects, but they are not getting compiled."
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Get-PackagesConfigDeps($projectFilePath) {

    Enter-Section $MyInvocation.MyCommand

    $projectDirPath = Split-Path $projectFilePath -Parent
    $packgesConfigFile = Join-Path $projectDirPath "packages.config"
    Write-Host "About to process packages.config file = $packgesConfigFile"
    if (Test-PathSafe "$packgesConfigFile") {
        Write-Host "Reading $packgesConfigFile ..."
        $xdoc = [xml](get-content "$packgesConfigFile")
        $packageNodes = $xdoc.SelectNodes("//packages/package")
        Write-Host "Found Nodes: $($packageNodes.Count)"

        $list = New-Object 'Collections.Generic.List[[Tuple[string, string]]]'
        $cachePackagesConfigs.Add($projectFilePath, $list)
        foreach ($package in $packageNodes) {

            $list.Add((New-Object 'Tuple[string,string]' -ArgumentList "$($package.id)", "$($package.version)"))
        }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

$cachePackagesConfigs = New-Object 'Collections.Generic.Dictionary[string, [Collections.Generic.List[[Tuple[string, string]]]]]'
$cacheProjectReferences = New-Object 'Collections.Generic.Dictionary[string, [Collections.Generic.List[string]]]'
function Load-ProjectReferences {
    param(
        [Parameter(Mandatory=$true, Position=0)]
        [string]$ProjectFilePath
    )
    
    if($cacheProjectReferences.ContainsKey($ProjectFilePath)){
        return
    }

    Enter-Section $MyInvocation.MyCommand

    Write-Host "About to get Nuget Dependencies for: $ProjectFilePath"
    $LoadedProjFile = [Microsoft.Build.Evaluation.Project] "$ProjectFilePath"
    $configurationProperty = $LoadedProjFile.SetProperty("Configuration", $BuildConfiguration)
    $LoadedProjFile.ReevaluateIfNecessary()
    Get-PackagesConfigDeps $ProjectFilePath
    $ProjectDirectoryPath = $LoadedProjFile.DirectoryPath

    $localProjectReferences = $LoadedProjFile.Items | Where-Object { $_.ItemType -eq "ProjectReference" }
    $LoadedProjFile.ProjectCollection.UnloadProject($LoadedProjFile)

    $projectReferences = New-Object 'Collections.Generic.List[string]'
    $cacheProjectReferences.Add($ProjectFilePath, $projectReferences)

    $localProjectReferences | ForEach-Object {        
        # Now that we have a list of Project References, now load 
        $ProjectRelativePath = $_.EvaluatedInclude
        $ProjectFullPath = Join-Path $ProjectDirectoryPath $ProjectRelativePath
        $ProjectFullPath = [System.IO.Path]::GetFullPath($ProjectFullPath)
        if (-Not(Test-PathSafe "$ProjectFullPath")) { Write-Error " *** Project cannot be found: $ProjectFullPath" }
        else {
            Write-Host "Digging into references: $ProjectFullPath"
            $projectReferences.Add($ProjectFullPath)
            Load-ProjectReferences $ProjectFullPath
        }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Remove-DuplicateDependencies($DataTable) {
    Enter-Section $MyInvocation.MyCommand

    $NEWdependecyTable = New-Object system.Data.DataTable "Dependencies"
    $NEWdependecyTable = $DataTable.DefaultView.ToTable($true, "PkgName", "PkgVersion")
    $dvDepsTable = $NEWdependecyTable.DefaultView;
    $dvDepsTable.Sort = "PkgName Asc,PkgVersion Asc";
    $NEWdependecyTable = $dvDepsTable.ToTable()
    # Write Dependencies to json file
    $JsonDT = [Newtonsoft.Json.JsonConvert]::SerializeObject($NEWdependecyTable, [Newtonsoft.Json.Formatting]::Indented)
    $body = @"
    {
        "repo" : "$BUILD_REPOSITORY_NAME",
        "dependencies" : $JsonDT
    }
"@

    Set-Content -Path "$($deployFolder)\Dependencies.json" -Value $body 
    Exit-Section $MyInvocation.MyCommand
    return $NEWdependecyTable
}

function Get-ReferencedDependencies([string]$projectPath, [Collections.Generic.HashSet[[Tuple[string,string]]]]$set){
    [Collections.Generic.List[string]]$references = $null
    if($cacheProjectReferences.TryGetValue($projectPath, [ref] $references)){
        $references | ForEach-Object { Get-ReferencedDependencies $_ $set }
    }

    [Collections.Generic.List[[Tuple[string,string]]]]$dependencies = $null
    if($cachePackagesConfigs.TryGetValue($projectPath, [ref] $dependencies)){
        $dependencies | ForEach-Object { $null = $set.Add($_)}
    }
}

function Create-TagsFromReferences([string]$projectPath) {
    
    Enter-Section $MyInvocation.MyCommand

    $sb = New-Object 'System.Text.StringBuilder'
    $set = New-Object 'Collections.Generic.HashSet[[Tuple[string,string]]]'
    Get-ReferencedDependencies $projectPath $set
    $set | ForEach-Object { $sb.Append("$($_.Item1)_$($_.Item2) ") }
    
    Exit-Section $MyInvocation.MyCommand

    return $sb.ToString()
}

function Zip-Services() {

    Enter-Section $MyInvocation.MyCommand

    Get-ChildItem -Path "$ProjectRoot\src" -Include *.Service.csproj -File -Recurse | 
        Foreach-Object { Zip-ProjectOutput-Directory $_.FullName }

    Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.WebApp.csproj -File -Recurse | 
        Foreach-Object { Zip-ProjectOutput-Directory $_.FullName }

    Exit-Section $MyInvocation.MyCommand
}

function Zip-Messages() {
    
    Enter-Section $MyInvocation.MyCommand

    Get-ChildItem  -Path "$ProjectRoot\src" -Filter *.Messages.csproj, *.Library.csproj -File -Recurse | 
        Foreach-Object { Zip-ProjectOutput-Directory $_.FullName }
    
    Exit-Section $MyInvocation.MyCommand
}

function Zip-IntegrationTests() {
    if (!(Test-Path "$ProjectRoot\test\IntegrationTests")) { return }

    Enter-Section $MyInvocation.MyCommand

    $inttestProjects = Get-ChildItem  -Path "$ProjectRoot\test\IntegrationTests" -Filter *.csproj -File -Recurse | select -expandproperty FullName
    Write-Host "Found Integration Tests = $($inttestProjects.Count)"
    if ($inttestProjects.Count -gt 0) {
        # Create Temp Directory
        $tempZipSourceDir = "$($ProjectRoot)\test\IntegrationTests\temp"
        if (Test-PathSafe "$tempZipSourceDir") { Remove-Item "$tempZipSourceDir" -Force -Recurse }
        if (-not (Test-PathSafe "$tempZipSourceDir")) { New-Item -Path "$tempZipSourceDir" -ItemType "directory" | Out-Null }

        # Copy Output Directory into individual directories
        $inttestProjects | ForEach-Object {
            $projectInfo = Get-Project-Info "$_"
            $projectOutputDir = $projectInfo.TargetDir
            Write-Host "Project Source to include in ZIP-File -projectOutputDir=$projectOutputDir"
            $projectName = $projectInfo.TargetName
            Write-Host "projectName for temp zip dir - projectName=$projectName"
            $SubDirPath = Join-Path "$tempZipSourceDir" "$projectName"
            if (-not (Test-PathSafe "$SubDirPath")) { New-Item -Path "$SubDirPath" -ItemType "directory" | Out-Null }
            if (Test-PathSafe "$($projectOutputDir)") {
                Sign-Folder "$projectOutputDir"
                Copy-Item -Path "$projectOutputDir\*" -Destination "$tempZipSourceDir\$projectName" -Recurse -Force
            }
        }

        $ZipFileCount = gci "$tempZipSourceDir" -recurse |  ? { $_.PSIsContainer } | % { (gci "$($_.FullName)" | Measure-Object).Count }
        Write-Host "ZipFileCount=$ZipFileCount"
        if ($ZipFileCount -gt 0) {
            # Finally, create zip file
            $destZipFile = "$deployFolder\IntegrationTests.zip"
            ZipFiles "$destZipFile" "$tempZipSourceDir"
        }

        # Remove temp directory
        if (Test-PathSafe "$tempZipSourceDir") { Remove-Item "$tempZipSourceDir" -Force -Recurse }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Zip-PerformanceTests() {
    if (!(Test-Path "$ProjectRoot\test\PerformanceTests")) { return }

    Enter-Section $MyInvocation.MyCommand

    $perftestProjects = Get-ChildItem  -Path "$ProjectRoot\test\PerformanceTests" -Filter *.csproj -File -Recurse | select -expandproperty FullName
    Write-Host "Found Performance Tests = $($perftestProjects.Count)"
    if ($perftestProjects.Count -gt 0) {
        # Create Temp Directory
        $tempZipSourceDir = "$($ProjectRoot)\test\PerformanceTests\temp"
        if (Test-PathSafe "$tempZipSourceDir") { Remove-Item "$tempZipSourceDir" -Force -Recurse }
        if (-not (Test-PathSafe "$tempZipSourceDir")) { New-Item -Path "$tempZipSourceDir" -ItemType "directory" | Out-Null }

        # Copy Output Directory into individual directories
        $perftestProjects | ForEach-Object {
            $projectInfo = Get-Project-Info "$_"
            $projectOutputDir = $projectInfo.TargetDir
            Write-Host "Project Source to include in ZIP-File -projectOutputDir=$projectOutputDir"
            $projectName = $projectInfo.TargetName
            Write-Host "projectName for temp zip dir - projectName=$projectName"
            $SubDirPath = Join-Path "$tempZipSourceDir" "$projectName"
            if (-not (Test-PathSafe "$SubDirPath")) { New-Item -Path "$SubDirPath" -ItemType "directory" | Out-Null }
            if (Test-PathSafe "$($projectOutputDir)") {
                Sign-Folder "$projectOutputDir"
                Copy-Item -Path "$projectOutputDir\*" -Destination "$tempZipSourceDir\$projectName" -Recurse -Force
            }
        }

        $ZipFileCount = gci "$tempZipSourceDir" -recurse |  ? { $_.PSIsContainer } | % { (gci "$($_.FullName)" | Measure-Object).Count }
        Write-Host "ZipFileCount=$ZipFileCount"
        if ($ZipFileCount -gt 0) {
            # Finally, create zip file
            $destZipFile = "$deployFolder\PerformanceTests.zip"
            ZipFiles "$destZipFile" "$tempZipSourceDir"
        }

        # Remove temp directory
        if (Test-PathSafe "$tempZipSourceDir") { Remove-Item "$tempZipSourceDir" -Force -Recurse }
    }
    
    Exit-Section $MyInvocation.MyCommand
}

function Zip-ProjectOutput-Directory($projectFile) {

    Enter-Section $MyInvocation.MyCommand

    $project = Get-Project-Info $projectFile
    #return $project.Version

    $projectDirPath = Split-Path $projectFile -Parent
    $projectBuildDir = $project.TargetDir
    $projectTargetName = $project.TargetName
    $projectVersion = $Env:PLNKCI_PACKAGE_VERSION
    $destZipFile = "$deployFolder\$($projectTargetName).zip"
    Write-Host "Zipping directory: $($projectDirPath)"
    Write-Host "Zip Target Path: $($destZipFile)"
    if ($hlProjectType.EndsWith("webapp")) { 
        $projectBuildDir = "$($projectDirPath)\bin\$($BuildConfiguration)\PublishOutput" 
    } elseif ($hlProjectType -eq "aspnetcoreapp") {
        $runtimeForBuild = Get-Runtime $projectTargetName
        $projectBuildDir = Join-Path $projectBuildDir "\$runtimeForBuild\publish"
    }
    Write-Host "projectBuildDir Path: $($projectBuildDir)"

    Sign-Folder "$projectBuildDir"
    ZipFiles "$destZipFile" "$projectBuildDir"
    Exit-Section $MyInvocation.MyCommand
}

function ZipFiles( $zipfilename, $sourcedir ) {

    Enter-Section $MyInvocation.MyCommand

    [Reflection.Assembly]::LoadWithPartialName( "System.IO.Compression.FileSystem" )
    $compressionLevel = [System.IO.Compression.CompressionLevel]::Optimal
    [System.IO.Compression.ZipFile]::CreateFromDirectory( $sourcedir, $zipfilename, $compressionLevel, $false )

    Exit-Section $MyInvocation.MyCommand
}

function Compile-App() {

    Enter-Section $MyInvocation.MyCommand
    Write-Host "ProjectRoot=$ProjectRoot"
    Write-Output "MSBuildExec=$MSBuildExec"

    If (Test-PathSafe "$txtBuildOrderFile") {
        Write-Host "About to loop through $txtBuildOrderFile"

        if(-not $infoFile) {
            $infoFile = Get-InfoFile
        }
        foreach ($SlnFile in [System.IO.File]::ReadAllLines("$txtBuildOrderFile")) {
            Write-Host "About to Compile-App : $SlnFile"
            $SlnFullPath = Join-Path "$ProjectRoot" "$SlnFile"
            Write-Host "SlnFullPath=$SlnFullPath"
            $solutionName = [System.IO.Path]::GetFileNameWithoutExtension($SlnFullPath)
            Write-Host "solutionName=$solutionName"
            $solutionObj = [Microsoft.Build.Construction.SolutionFile] $SlnFullPath
            $ProjectsArray = $solutionObj.ProjectsInOrder | Where-Object {$_.ProjectType -eq "KnownToBeMSBuildFormat"}
            $ProjectsArray | Foreach-Object {
                Write-Host $_.AbsolutePath

                #$ProjCollection.UnloadAllProjects()
                $LoadedProjFile = [Microsoft.Build.Evaluation.Project] $_.AbSolutePath
                $configurationProperty = $LoadedProjFile.SetProperty("Configuration", $BuildConfiguration)
                $LoadedProjFile.ReevaluateIfNecessary()
                $projectPath = $LoadedProjFile.GetPropertyValue("ProjectPath")
                Write-Host "projectPath=$projectPath"
                $LoadedProjFile.ProjectCollection.UnloadProject($LoadedProjFile)
                #$ProjCollection.UnloadAllProjects()

                Write-Host "About to execute: Update-PackagesConfig $projectPath"
                Update-PackagesConfig "$($_.AbsolutePath)"
                Write-Host "ProjCollection.Count=$($ProjCollection.Count)"
            }

            Write-Host "About to compile Solution: $SlnFullPath"
            If (Test-PathSafe "$SlnFullPath") {
                Execute-MsBuild $component $SlnFullPath $MaxCPUCount $BuildConfiguration $BuildPlatform $logsFolder
            }
            else { Write-Host "Skipped compiling solution $SlnFullPath because it does not exist." }

            $projFile = "$($ProjectRoot)\src\$($solutionName)\$($solutionName).csproj"
            Write-Host "About to process Project File = $projFile"
            if (Test-PathSafe "$projFile") {
                Write-Host "About to package: $projFile"

                if ($projFile.EndsWith(".Service.csproj")) {
                    Write-Host "About to Zip service package."
                    Zip-ProjectOutput-Directory "$projFile"

                    Write-Host "About to create CHOCO service package."
                    Create-ChocoPackage "$projFile"
                }
                $matches = $projFile | Where-Object { $infoFile.nugetPackages -eq $_ }
                if ($matches -or $projFile.EndsWith(".Library.csproj") -or $projFile.EndsWith(".Library.vbproj") -or $projFile.EndsWith(".Messages.csproj")){
                    Write-Host "About to create NUGET library package."
                    Create-NuGetPackage "$projFile"
                }
            }
        }
    }
    else {
        Get-ChildItem -Path "$ProjectRoot" -Filter *.sln -File | Foreach-Object {

            Execute-MsBuild $component $($_.FullName) $MaxCPUCount $BuildConfiguration $BuildPlatform $logsFolder

            # publish website
            if ($hlProjectType -eq "dotnetcorewebapp") {
                $buildArgs = "`"$($_.FullName)`" /m:$MaxCPUCount /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform=`"$BuildPlatform`" /p:DeployOnBuild=true /p:PublishProfile=FolderProfile"
                Write-Host "Publish Command = `"$MSBuildExec`" $buildArgs"
                #Invoke-Command3 -program "$MSBuildExec" -argumentString "$buildArgs" -WorkingDirectory "$ProjectRoot"
                &"$MSBuildExec" "$($_.FullName)" /m:$MaxCPUCount /nodeReuse:false /p:Configuration=$BuildConfiguration /p:Platform="$BuildPlatform" /p:DeployOnBuild=true /p:PublishProfile=FolderProfile
                If ($LastExitCode -ne 0) {
                    # Fail the build
                    Write-Error "MSBuild publish failure!  Please inspect the log for the publish error."
                    exit $LastExitCode
                }
            }
        }
    }

    # publish aspnetcore app
    if ($hlProjectType -eq "aspnetcoreapp") {
        $serviceProjects = Get-ChildItem -Path "$ProjectRoot\src" -Include *.Service.csproj, *.Plugin.csproj -File -Recurse
        if ($serviceProjects.Count -gt 0){
                $serviceProjects | Foreach-Object { 
                $serviceProj = $_
                $projectInfo = Get-Project-Info $serviceProj
                $targetName = $projectInfo.TargetName
                $runtimeForBuild = Get-Runtime $targetName
                $dotnetArgs = "publish", "`"$($serviceProj.FullName)`"", "-r", "$runtimeForBuild", "-c", "`"$BuildConfiguration`"", "--no-self-contained"
                Write-Host "dotnet args:" $dotnetArgs
                &"dotnet" $dotnetArgs
            }
        } else {
            Write-Host "Service project not found"
        }
    }

    Write-Host "ProjCollection.Count=$($ProjCollection.Count)"
    Exit-Section $MyInvocation.MyCommand
}

function Verify-AssemblyVersions() {

    Enter-Section $MyInvocation.MyCommand

    $theProjects = Get-ChildItem -Path "$ProjectRoot\src" -Include *.csproj -File -Recurse
    $theProjects | Foreach-Object { 
        $theProjectInfo = Get-Project-Info $_

        $asmPath = $theProjectInfo.TargetPath
        if ([string]::IsNullOrWhiteSpace($asmPath)) {
            # search for the desired assemblies
            $matches = Get-ChildItem -Path $theProjectInfo.TargetDir -Include $theProjectInfo.TargetFileName -File -Recurse
            $asmPath = $matches[0].FullName     # there SHOULD be at least one!
        }
        
        Write-Host "verifying $($asmPath)"
        if ([System.IO.File]::Exists($asmPath)) {
            $verInfo = (Get-ChildItem $asmPath).VersionInfo
            if ([string]::IsNullOrWhiteSpace($verInfo.ProductVersion) -or ($verInfo.ProductVersionRaw.Major -le 1) -or [string]::IsNullOrWhiteSpace($verInfo.FileVersion) -Or ($verInfo.FileVersionRaw.Major -le 1)) { 
                Write-Host "##vso[task.logissue type=error]invalid version information in $($theProjectInfo.TargetName)"
                Write-Host "##vso[task.complete result=SucceededWithIssues;]invalid version information in $($theProjectInfo.TargetName)"
                Write-Host $verInfo
            }
        }
    }

    Exit-Section $MyInvocation.MyCommand
}

function Get-Runtime($serviceName) {
    # If there are multiple services in the info.json, use the runtime that is specified
    if ($infoFile.services) {
        foreach ($s in $infoFile.services) {
            if ($s.serviceName -eq $serviceName) {
                if (-Not([string]::IsNullOrEmpty($s.runtime))) { 
                    return $s.runtime
                }
            }
        }
    }

    return $Runtime
}

function Execute-MsBuild($component, $slnFullPath, $maxCPUCount, $buildConfiguration, $buildPlatform, $logsFolder) {

    $buildLogPath = Join-Path $logsFolder ($component + ".log")

    # The space in Any CPU sometimes causes problems. As it's the default value, remove it if that's the setting
    $platformArg = if ("Any CPU".ToLower().Equals($BuildPlatform.ToLower())) { "" } else { "/p:Platform=`"$BuildPlatform`"" }

    $buildArgs = @(
        "`"$($SlnFullPath)`"" 
        "-verbosity:m"
        "/t:Build"
        "/m:$MaxCPUCount"
        "/nodeReuse:false" 
        "/p:RestorePackages=false"
        "/p:Optimize=true" 
        "/p:DebugSymbols=true"
        "/p:Configuration=$BuildConfiguration"
        "$platformArg"
        "/fl"
        "/flp:logfile=`"$buildLogPath`""
    )
    if ($hlProjectType.EndsWith("webapp")) {
        $buildArgs += "/p:DeployOnBuild=true"
        $buildArgs += "/p:PublishProfile=FolderProfile"
    }

    Write-Host "Compile Command = `"$MSBuildExec`" $buildArgs"
    & "$MSBuildExec" $buildArgs

    # fail build on error
    If ($LastExitCode -ne 0) {
        Write-Error "MSBuild failure!  Please inspect the log for the build error."
        exit $LastExitCode
    }
}

# Install AzureSignTool and set $certSecret from environment variable CERT_SIGN_AZ_KV_SECRET
if (($IsLocalBuild -eq $false) -And ($AllowPackageSigning -eq $true)) {
    if (-not (Get-Command -Name AzureSignTool -ErrorAction SilentlyContinue)) {
        Write-Host "AzureSignTool is not found. Installing..."
        dotnet tool install --global AzureSignTool --version 4.0.1
    }

    $certSecret = [Environment]::GetEnvironmentVariable('CERT_SIGN_AZ_KV_SECRET')
}

function Sign-ProjectOutput($projectFile) {

    Enter-Section $MyInvocation.MyCommand

    if (($IsLocalBuild -eq $false) -And ($AllowPackageSigning -eq $true)) {
        Write-Host "Working on project: $projectFile"
        $projectObj = Get-Project-Info "$projectFile"
        Write-Host $projectObj
        $projectOutputBinDir = $projectObj.TargetDir
        Write-Host "projectOutputBinDir=$projectOutputBinDir"

        $TargetDirs = @()
        $projectTargetFrameworks = $projectObj.TargetFrameworks
        if ([String]::IsNullOrEmpty($projectTargetFrameworks)) {
            $TargetDirs += $projectObj.TargetDir
            if (Test-PathSafe "$($projectObj.TargetDir)") {
                $TargetDirs += Join-Path (Split-Path (Get-Item $projectObj.TargetDir) -Parent) "PublishOutput"
            }
        }
        else {
            $aryObj = $projectObj.TargetFrameworks -split ";"
            $aryObj | ForEach-Object { 
                $TargetDirs += Join-Path $projectObj.TargetDir $_
                if (Test-PathSafe "$($projectObj.TargetDir)") {
                    $TargetDirs += Join-Path (Split-Path (Get-Item $projectObj.TargetDir) -Parent) "PublishOutput"
                }
            }
        }

        Write-Host "folders to sign: $([string]::Join(`"; `", $TargetDirs))"
        $TargetDirs | ForEach-Object {
            Sign-Folder $_
        }
    }
    else {
        Write-Host "Sign-ProjectOutput was skipped."
    }

    Exit-Section $MyInvocation.MyCommand
}

function Sign-Folder {
    param (
        [string] $dir
    )

    if ($AllowPackageSigning -ne $true) {
        Write-Host "Signing process was skipped due to code signing parameter."
        return
    }

    $SignTool = "AzureSignTool.exe"

    Enter-Section $MyInvocation.MyCommand
    if (Test-PathSafe "$($dir)") {
        Write-Host "About to sign all binaries starting in path: $($dir)"
        $IgnoreDir1 = Join-Path "$($dir)" "amd64"
        $IgnoreDir2 = Join-Path "$($dir)" "x86"

        $listOfFiles = Get-ChildItem -Path "$($dir)" -Include *.exe, *.dll, *.ocx, *.cab, *.pyd -File -Recurse | ? { if (!((Split-Path $_).StartsWith("$IgnoreDir1"))) {$_} } | ? { if (!((Split-Path $_).StartsWith("$IgnoreDir2"))) {$_} }
        $listOfFilePaths = [string]::Join("`" `"", ($listOfFiles | where {
            (-not $_.FullName.Contains("scipy")) -and # Unexplainable failures when signing some scipy pyd's
            (-not $_.FullName.EndsWith("pyd")) -and 
            ((Get-AuthenticodeSignature "$($_.FullName)").Status -eq "NotSigned" ) -and 
            ((Split-Path $_.FullName -Leaf) -ne "Test.Messages.dll")
        }))
        if ([String]::IsNullOrEmpty($listOfFilePaths)) {
            Write-Host "Nothing to sign in foler $($dir)"
            return
        }
        $signArgs = (("sign --file-digest sha256 --no-page-hashing --timestamp-rfc3161 `"http://timestamp.digicert.com`" --timestamp-digest sha256 --azure-key-vault-url `"https://kv-we-prod-ear-939-priv.vault.azure.net/`" --azure-key-vault-client-id b251760b-7bf1-4ae5-afa4-f03e2264c9f3 --azure-key-vault-client-secret `"$certSecret`" --azure-key-vault-certificate `"ICRM-CodeSigning-Private`" --azure-key-vault-tenant-id 41ff26dc-250f-4b13-8981-739be8610c21 `"") + $listOfFilePaths + "`"")
        Write-Host "SignTool command:  `"$($SignTool)`" $($signArgs)"
        $LastExitCode = [Proc.Tools.exec]::runCommand("$($SignTool)", "$signArgs", "$ProjectRoot");
        If ($LastExitCode -ne 0) {
            # Fail the build
            Write-Error "SignTool.exe failure for Sign-Folder process!  Please inspect the log for the build error."
            exit $LastExitCode
        }
    }
    Exit-Section $MyInvocation.MyCommand
}

function Compile-Tests() {

    Enter-Section $MyInvocation.MyCommand
    Write-Host "ProjectRoot=$ProjectRoot"

    If (Test-PathSafe "$txtBuildTestOrderFile") {
        Write-Host "Made it inside Build Test Order File !"

        foreach ($line in [System.IO.File]::ReadAllLines("$txtBuildTestOrderFile")) {
            Write-Host $line
            $buildCommand = "`"$ProjectRoot\$line`" /t:ReBuild /m:$MaxCPUCount /nodeReuse:false /p:RestorePackages=false /p:Optimize=true  /p:DebugSymbols=true /p:Configuration=$BuildConfiguration /p:Platform=`"$BuildPlatform`" /p:UseSharedCompilation=false /p:GenerateResourceNeverLockTypeAssemblies=true"
            Write-Host "Compile Tests Command = `"$MSBuildExec`" $buildCommand"
            #Invoke-Command3 "$MSBuildExec" "$buildCommand" "$ProjectRoot"
            &"$MSBuildExec" "$ProjectRoot\$line" /t:ReBuild /m:$MaxCPUCount /nodeReuse:false /p:RestorePackages=false /p:Optimize=true  /p:DebugSymbols=true /p:Configuration=$BuildConfiguration /p:Platform="$BuildPlatform" /p:UseSharedCompilation=false /p:GenerateResourceNeverLockTypeAssemblies=true
            If ($LastExitCode -ne 0) {
                # Fail the build
                Write-Error "MSBuild failure during Compile-Tests!  Please inspect the log for the build error."
                exit $LastExitCode
            }
        }
    }

    Exit-Section $MyInvocation.MyCommand
}

function FullBuild() {
    Clean-Project
    Restore-NugetPackages
    Compile-App
    Verify-AssemblyVersions
    #Sign-Binaries - now we gonna call Sign-Folder for specific 'dir' during packaging (Zip-xxxx and Create-NuGetPackage steps) 
    Compile-Tests
    if ($Env:PLNKCI_SKIP_TESTS -eq "false") {
        $runSettingsFile = "$tfsAgentBuildDir\cdscripts\Service\UnitTests\test.runSettings"
        Run-Tests $infoFile $tfsAgentBuildDir $srcDir "$tfsAgentBuildDir\test\UnitTests" $runSettingsFile $false
    }
    # Snyk-Scan-Nuget
    Zip-Services
    Zip-IntegrationTests
    Zip-PerformanceTests
    Create-Packages
    Rename-Packages
    Deploy-Packages
    Write-Host "*** FullBuild process has completed successfully!!! ***"
}

function Default-Run-Tests(){
    $runSettingsFile = "$tfsAgentBuildDir\cdscripts\Service\UnitTests\test.runSettings"
    Run-Tests $infoFile $tfsAgentBuildDir $srcDir "$tfsAgentBuildDir\test\UnitTests" $runSettingsFile $false
}

Write-Host "ExecuteTarget=$ExecuteTarget"
Write-Host "BuildConfiguration=$BuildConfiguration"
Write-Host "MaxCPUCount=$MaxCPUCount"

invoke-expression  "$ExecuteTarget"


}
catch {
    Write-Host "##vso[task.logissue type=error;]$_"
    exit $?
}
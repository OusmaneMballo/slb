#
$arguments = @{}

# Default the values
$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"
$serviceFileName = "__SERVICE_EXE__"
$serviceName = "__SERVICE_NAME__"
$installationPath = "$env:chocolateyPackageFolder\service"
$fileToInstall = "__FILE_TO_INSTALL__"

if (Test-Path "$($currentDir)\customInstall.ps1") {
    . "$currentDir\customInstall.ps1"
    $CustomUninstallIsSourced = $true
}
else {
    Write-Host "Powershell script $($currentDir)\customInstall.ps1 not found."
    $CustomUninstallIsSourced = $false
}
Write-Host "Package Parameters: $packageParameters"

# configurable parameters
$isAutoStarted = $true
$skipHttpJson = $false
$config = @{ RestartPolicy = "standard" }

$configureCmd = Get-Command 'Get-Config' -Type Function -errorAction SilentlyContinue
if ($configureCmd) {
    Write-Host "executing Configure ..."
    Get-Config $config
    Write-Host "completed Configure!"
}

Write-Host "Config:"
Write-Host ($config | Out-String)

# Parse the $packageParameters with a regular expression
if ($packageParameters) {
    $regx_match_pattern = "\/(?<arg>([a-zA-Z]+)):(?<value>([`"'])?([a-zA-Z0-9- _\\:\.]+)([`"'])?)|\/(?<arg>([a-zA-Z]+))"
    $arg_name = 'arg'
    $value_name = 'value'

    if ($packageParameters -match $regx_match_pattern ){
        $results = $packageParameters | Select-String $regx_match_pattern -AllMatches
        $results.matches | % {
            $arguments.Add(
                $_.Groups[$arg_name].Value.Trim(),
                $_.Groups[$value_name].Value.Trim())
        }
    }
    else
    {
        Throw "Package Parameters were found but were invalid (REGEX Failure)"
    }

    if ($arguments.ContainsKey("InstallationPath")) {
        $installationPath = $arguments["InstallationPath"]
    }

    if ($arguments.ContainsKey("AutoStart")) {
        try {
            $isAutoStarted = [System.Convert]::ToBoolean($arguments["AutoStart"])
        }
        catch [FormatException]
        {
            $isAutoStarted = $false
        }
    }
    else {
    }
}
else {
    Write-Debug "No Package Parameters Passed in"
}

if ( Test-Path Env:\PLANCK_APP_DIR )
{
    # Look up ENV Variable:  PLANCK_APP_DIR
    $installationPath = $env:PLANCK_APP_DIR
    $installationPath = Join-Path $installationPath $serviceName
}

if ( Test-Path Env:\PLANCK_CONFIG_DIR ){
    $PlankConfigDirPath = $env:PLANCK_CONFIG_DIR
}
else {
    $PlankConfigDirPath = "C:\ProgramData\Schlumberger\Planck"
}

$ApiRegistryPath = Join-Path $PlankConfigDirPath "ApiRegistry"
$SubNugetDirPath = Join-Path (Join-Path $currentDir "..") "SubNuget"

if ($CustomUninstallIsSourced) { Pre-Install } else { Write-Host "Pre-Install function not found." }

if (Test-Path "$($SubNugetDirPath)")
{
    if (-Not(Test-Path "$ApiRegistryPath")) { New-Item -ItemType directory -Path "$ApiRegistryPath" | Out-null }
    Write-Host "About to deploy Messages assemblies and files to the ApiRegistry: $ApiRegistryPath"
    if ($skipHttpJson) { Copy-Item "$($SubNugetDirPath)\*" "$($ApiRegistryPath)" -Force -Recurse -Verbose -Exclude "*.http.json" }
    else { Copy-Item "$($SubNugetDirPath)\*" "$($ApiRegistryPath)" -Force -Recurse -Verbose }
}

$fileToInstall = [io.path]::combine($installationPath, $serviceFileName)
$deployZipFile = Join-Path (Join-Path $currentDir "..") (Join-Path "service" $serviceName)

# Create a log file to store the service installation location to be used during uninstall.
$chocoLogFileDir = $env:chocolateyPackageFolder
Add-Content $chocoLogFileDir\$serviceFileName.txt "$fileToInstall"

# Copy service files into service folder
Get-ChocolateyUnzip -FileFullPath "$deployZipFile.zip" -Destination $installationPath -PackageName $serviceName

# Copy Plugin Manifest file to PluginRegistry folder
$PluginManifestPath = Join-Path $installationPath ($serviceName + ".manifest")
if (Test-Path "$($PluginManifestPath)")
{
    $TargetManfestPath = [IO.Path]::Combine($PlankConfigDirPath, "PluginRegistry")
    New-Item -ItemType directory -Force -Path "$TargetManfestPath" | Out-null
    Write-Host "About to copy the plugin manifest to the PluginRegistry: $TargetManfestPath"
    Copy-Item "$($PluginManifestPath)" "$($TargetManfestPath)" -Force -Verbose
}

# Run Post-Install function
if ($CustomUninstallIsSourced) { Post-Install } else { Write-Host "Post-Install function not found." }

$onInstallCmd = Get-Command 'On-Install' -errorAction SilentlyContinue
if ($onInstallCmd) {
    Write-Host "executing on-install ..."
    On-Install
    Write-Host "completed on-install!"
} else {
    if ($isAutoStarted) {
        Write-Warning 'autostart'
        . $fileToInstall install start
    } else {
        Write-Warning 'start manual'
        . $fileToInstall install --manual
    }
}

if ($CustomUninstallIsSourced) { Post-Startup } else { Write-Host "Post-Startup function not found." }

if ($isAutoStarted){
    #change to Automatic (Delayed start)
    $scInstallArgs = "config {0} start= delayed-auto" -f $serviceName
    Start-ChocolateyProcessAsAdmin -ExeToRun (Get-Command "sc.exe").Path -Statements $scInstallArgs
}

if ($config.RestartPolicy -eq "standard") {
    $ScExeArgs = "failure {0} actions= restart/2000/restart/5000 reset= 600" -f $serviceName
    Start-ChocolateyProcessAsAdmin -ExeToRun (Get-Command "sc.exe").Path -Statements $ScExeArgs
}

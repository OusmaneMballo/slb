$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"

$pluginName = "__ID__"
$pluginVersion = "__VERSION__"
$txtFileName = "$pluginName-$pluginVersion.txt"
$fileToInstall = "__FILE_TO_INSTALL__"

Write-Host "pluginName=$pluginName"
Write-Host "pluginVersion=$pluginVersion"

$pluginDir = Join-Path (Join-Path $currentDir "..")  "plugin"
$plxFile = (Get-ChildItem -Path $pluginDir -Filter *.plx)
Write-Host "plxFileName=" $plxFile.Name

if ( Test-Path Env:\PLANCK_CONFIG_DIR ){
    $PlankConfigDirPath = $env:PLANCK_CONFIG_DIR
}
else {
    $PlankConfigDirPath = "C:\ProgramData\Schlumberger\Planck"
}

$PluginInstallationRootPath = Join-Path $PlankConfigDirPath "PluginRepo"
$fileToInstall = Join-Path $PluginInstallationRootPath $plxFile.Name

# Create a log file to store the plugin installation location to be used during uninstall.
$chocoLogFileDir = $env:chocolateyPackageFolder
Add-Content $chocoLogFileDir\$txtFileName "$fileToInstall"

# Copy plugin plx file into target folder
if (-Not(Test-Path "$PluginInstallationRootPath")) { New-Item -ItemType directory -Path "$PluginInstallationRootPath" | Out-null }

Copy-Item -Path $plxFile.FullName -Destination $PluginInstallationRootPath -Force -Verbose

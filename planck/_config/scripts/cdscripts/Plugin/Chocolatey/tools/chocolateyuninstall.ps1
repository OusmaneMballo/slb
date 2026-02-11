$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"

#This script only deletes the plx files that were put into PLANCK_CONFIG_DIR during the installation.
$pluginName = "__ID__"
$pluginVersion = "__VERSION__"
$txtFileName = "$pluginName-$pluginVersion.txt"
Write-Host "pluginName=$pluginName"
Write-Host "pluginVersion=$pluginVersion"

$packagelibPath=$env:chocolateyPackageFolder
$pluginFilePathLog = Join-Path $packagelibPath $txtFileName
Write-Host "pluginFilePathLog=$pluginFilePathLog"

if(Test-Path $pluginFilePathLog)
{
    $pluginFileContents=get-content $pluginFilePathLog
    foreach ($fileToDelete in $pluginFileContents) 
    {
        if($fileToDelete)
        {
            Write-Host "Removing $fileToDelete"
            Remove-Item "$fileToDelete" -ErrorAction SilentlyContinue
        }
    }
}

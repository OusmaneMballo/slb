$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"
#This script only deletes the files that were unzip during the installation.
#The Windows Service will be uninstalled as part of the chocolateybeforemodify.ps1 script
$serviceName = "__SERVICE_NAME__"

#Manually read in the Choco zip log file and delete the files instead of using Uninstall-ChocolateyZipPackage
#this is because of a bug that is caused by a blanck line in the log file which is not handled by the choco method properly.
#If this bug is fixed the following code can be replaced with the code
$packagelibPath=$env:chocolateyPackageFolder
$zipLogFile=(join-path $packagelibPath $serviceName) + ".zip.txt"
$zipLogFileContents=get-content $zipLogFile

if (Test-Path "$($currentDir)\customUninstall.ps1") {
    . "$($currentDir)\customUninstall.ps1"
    $CustomUninstallIsSourced = $true
}
else {
    Write-Host "Powershell script $($currentDir)\customUninstall.ps1 not found."
    $CustomUninstallIsSourced = $false
}

foreach ($fileToDelete in $zipLogFileContents) {
    if(($fileToDelete))
    {
        remove-item "$fileToDelete" -ErrorAction SilentlyContinue
    }
}

if ( Test-Path Env:\PLANCK_APP_DIR ){
    $PlankAppDirPath = $env:PLANCK_APP_DIR
    $PlankAppDirPath = Join-Path $PlankAppDirPath "$serviceName"
    if ( Test-Path "$($PlankAppDirPath)" ) { Remove-Item "$($PlankAppDirPath)" -Force -Recurse }
}

Write-Host "Finding ApiRegistry path..."

if ( Test-Path Env:\PLANCK_CONFIG_DIR ){
    $PlankConfigDirPath = $env:PLANCK_CONFIG_DIR
}
else {
    $PlankConfigDirPath = "C:\ProgramData\Schlumberger\Planck"
}

$ApiRegistryPath = Join-Path $PlankConfigDirPath "ApiRegistry"

if ($CustomUninstallIsSourced) { Pre-Uninstall } else { Write-Host "Pre-Uninstall function not found." }

Write-Host "Finding SubNuget path..."
$SubNugetDirPath = Join-Path "$($packagelibPath)" "SubNuget"
Write-Host "Evaluating if path exists: $SubNugetDirPath"
If(Test-Path "$($SubNugetDirPath)")
{
    Write-Host "$($SubNugetDirPath) exists, so finding package directory to delete..."
    $FoundPackages = Get-ChildItem -Path "$($SubNugetDirPath)" -Directory
    $FoundPackages | Foreach-Object {
        $PackageName = $_.Name
        $ApiRegistryNugetPackageDirPath = Join-Path "$($ApiRegistryPath)" $PackageName
        If(Test-Path "$($ApiRegistryNugetPackageDirPath)")
        {
            Write-Host "Deleting package $($PackageName) from ApiRegistry: $($ApiRegistryPath)"

            do {
                $FilesToRemove = Get-ChildItem -Path "$($ApiRegistryNugetPackageDirPath)" -File -Recurse | select -expandproperty FullName
                $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
            } while ($FilesToRemove.count -gt 0)
            
            if ( Test-Path "$($ApiRegistryNugetPackageDirPath)" ) { Remove-Item "$($ApiRegistryNugetPackageDirPath)" -Force -Recurse }
        }
    }
}

# Remove plugin manifest files
$PluginManifestPath = Join-Path (Join-Path $PlankConfigDirPath "PluginRegistry") ($serviceName + ".manifest")
if (Test-Path "$($PluginManifestPath)") {
    Write-Host "Deleting plugin manifest from the PluginRegistry: $PluginManifestPath"
    Remove-Item -Force "$($PluginManifestPath)"
}
$PluginManifestPath = [IO.Path]::Combine($PlankConfigDirPath, "PluginRegistry", $serviceName, $serviceName + ".manifest")
if (Test-Path "$($PluginManifestPath)") {
    Write-Host "Deleting plugin manifest from the PluginRegistry: $PluginManifestPath"
    Remove-Item -Force "$($PluginManifestPath)"
}

Write-Host "Removing last remnants of $packagelibPath ..."
do {
    $FilesToRemove = Get-ChildItem -Path "$packagelibPath" -File -Recurse | select -expandproperty FullName
    $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
} while ($FilesToRemove.count -gt 0)
if ( Test-Path "$packagelibPath" ) { Remove-Item "$packagelibPath" -Force -Recurse }

#Uninstall-ChocolateyZipPackage -PackageName $serviceName -ZipFileName "$serviceName.zip"

if ($CustomUninstallIsSourced) { Post-Uninstall } else { Write-Host "Post-Uninstall function not found." }

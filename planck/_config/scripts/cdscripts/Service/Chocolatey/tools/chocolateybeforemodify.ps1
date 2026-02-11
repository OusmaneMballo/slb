$serviceFileName = "__SERVICE_EXE__"
$serviceName = "__SERVICE_NAME__"

$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"

# retrieve the service to be unstalled from the installation log file.
$packagelibPath=$env:chocolateyPackageFolder
$serviceFilePathLog=(join-path $packagelibPath $serviceFileName) + ".txt"
$serviceFileContents=get-content $serviceFilePathLog

# include 'customBeforeModify.ps1' if present
if (Test-Path "$($currentDir)\customBeforeModify.ps1") {
    . "$currentDir\customBeforeModify.ps1"
}

# perform custom uninstall if available
$onUninstallCmd = Get-Command 'On-Uninstall' -errorAction SilentlyContinue
if ($onUninstallCmd) {
    Write-Host "executing on-uninstall ..."
    On-Uninstall
    Write-Host "completed on-uninstall!"
}
else {
    Write-Host "executing standard uninstall ..."
    foreach ($serviceFile in $serviceFileContents) {

        if (($serviceFile))
        {
            Write-Host "before modify:" $serviceFile
            . $serviceFile stop
            . $serviceFile uninstall
        }
    }
    Write-Host "completed standard uninstall!"
}

$serviceName= $serviceFileName.Remove($serviceFileName.Length - 4)
$zipLogFile=(join-path $packagelibPath $serviceName) + ".zip.txt"
If (Test-Path "$zipLogFile")
{
    $zipLogFileContents=get-content $zipLogFile
    foreach ($fileToDelete in $zipLogFileContents) {
        if(($fileToDelete))
        {
            remove-item "$fileToDelete" -ErrorAction SilentlyContinue
        }
    }
}

Write-Host "Finding ApiRegistry path..."
if ( Test-Path Env:\PLANCK_CONFIG_DIR ){
    $PlankConfigDirPath = $env:PLANCK_CONFIG_DIR
}
else {
    $PlankConfigDirPath = "C:\ProgramData\Schlumberger\Planck"
}

$ApiRegistryPath = Join-Path $PlankConfigDirPath "ApiRegistry"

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
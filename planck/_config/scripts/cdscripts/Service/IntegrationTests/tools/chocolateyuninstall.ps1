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

Write-Host "Finding ApiRegistry path..."
if ( Test-Path Env:\PLANCK_TEST_DIR ){
  $PlankTestDirPath = $env:PLANCK_TEST_DIR

if ($CustomUninstallIsSourced) { Pre-Uninstall } else { Write-Host "Pre-Uninstall function not found." }
  $PlankTestDirPath = Join-Path $PlankTestDirPath "$serviceName"
  Write-Host "Deleting testing binary files from: $($PlankTestDirPath)"
  do {
    $FilesToRemove = Get-ChildItem -Path "$($PlankTestDirPath)" -File -Recurse | select -expandproperty FullName
    $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
  } while ($FilesToRemove.count -gt 0)
  if ( Test-Path "$($PlankTestDirPath)" ) { Remove-Item "$($PlankTestDirPath)" -Force -Recurse }

}


Write-Host "Removing last remnants of $packagelibPath ..."
do {
  $FilesToRemove = Get-ChildItem -Path "$packagelibPath" -File -Recurse | select -expandproperty FullName
  $FilesToRemove | Foreach-Object { Remove-Item $_ -Force | out-null }
} while ($FilesToRemove.count -gt 0)
if ( Test-Path "$packagelibPath" ) { Remove-Item "$packagelibPath" -Force -Recurse }

#Uninstall-ChocolateyZipPackage -PackageName $serviceName -ZipFileName "$serviceName.zip"

if ($CustomUninstallIsSourced) { Post-Uninstall } else { Write-Host "Post-Uninstall function not found." }

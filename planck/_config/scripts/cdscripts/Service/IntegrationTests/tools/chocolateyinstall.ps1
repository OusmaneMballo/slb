#
$arguments = @{}

# Default the values
$currentDir = "$(Split-Path -parent $MyInvocation.MyCommand.Definition)"
Write-Host "currentDir=$currentDir"
$serviceFileName = "__SERVICE_EXE__"
$serviceName = "__SERVICE_NAME__"
$installationPath = "$env:chocolateyPackageFolder\tests"
if (Test-Path "$($currentDir)\customInstall.ps1") {
  . "$currentDir\customInstall.ps1"
  $CustomUninstallIsSourced = $true
}
else {
  Write-Host "Powershell script $($currentDir)\customInstall.ps1 not found."
  $CustomUninstallIsSourced = $false
}
Write-Host "Package Parameters: $packageParameters"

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
}
else {
      Write-Debug "No Package Parameters Passed in"
}

if ( Test-Path Env:\PLANCK_TEST_DIR )
{
  $installationPath = $env:PLANCK_TEST_DIR
  $installationPath = Join-Path $installationPath $serviceName
}


if ($CustomUninstallIsSourced) { Pre-Install } else { Write-Host "Pre-Install function not found." }

#$fileToInstall = [io.path]::combine($installationPath, $serviceFileName)
$deployZipFile = Join-Path (Join-Path $currentDir "..") (Join-Path "tests" "$serviceName")

#Create a log file to store the service installation location to be used during uninstall.
#$chocoLogFileDir = $env:chocolateyPackageFolder
#Add-Content $chocoLogFileDir\$serviceFileName.txt "$fileToInstall"

Write-Host "--installationPath=$installationPath"
Get-ChocolateyUnzip -FileFullPath "$($deployZipFile).zip" -Destination $installationPath -PackageName $serviceName
if ($CustomUninstallIsSourced) { Post-Install } else { Write-Host "Post-Install function not found." }

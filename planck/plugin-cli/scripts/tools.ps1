param(
    [string] $toolsfunc
)
Function Show-Host-Info {
    Write-Output "------------------------------------- OS -------------------------------------"
    Write-Output "Agent: $env:AGENT_NAME"
    Get-CimInstance Win32_OperatingSystem | Select-Object Caption, OSArchitecture, BuildNumber | ForEach-Object { $_.Caption + " " + $_.OSArchitecture + " Build " + $_.BuildNumber }
    Write-Output "---------------------------------- Network -----------------------------------"
    Get-CimInstance Win32_NetworkAdapterConfiguration -Filter IPEnabled=TRUE | Select-Object @{Name = 'IP Address'; Expression = { $_.IPAddress -join ', ' } }, Description | Format-Table -AutoSize
    Write-Output "---------------------------------- Versions ----------------------------------"
    Write-Output "PowerShell: $([string]$PSVersionTable.PSVersion)"
    python -VV
    git --version
    & "$env:JAVA_HOME\bin\java.exe" -version
    $VS_NAME = & "${Env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -products * -latest -property displayName
    $VS_VERSION = & "${Env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -products * -latest -property catalog_productDisplayVersion
    $VS_PATH = & "${Env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -products * -latest -property installationPath
    Write-Output "##vso[task.setvariable variable=VS_PATH]$VS_PATH"
    Write-Output "$VS_NAME $VS_VERSION"
    Write-Output "-------------------------------- Environment ---------------------------------"
    Get-ChildItem Env: | Format-Table -Wrap

    Write-Output "---------------------------------- Tools -------------------------------------"
    Get-ChildItem "$env:AGENT_TOOLSDIRECTORY"
}

Function Clean-Binaries {
    param
    (
        [string] $directory
    )
	
	if(Test-Path $directory){	
		Write-Output "Clean Folder: $directory"
		Remove-Item "$directory\*" -Recurse -Force
	}
	else {
		Write-Output "Folder '$directory' does not exist"
	}
}


# script entry point
$scriptRoot = Split-Path $MyInvocation.MyCommand.Path
Write-Host "scriptRoot= $scriptRoot"

Switch ($toolsfunc) {
    'Show-Host-Info' { Show-Host-Info }
    'Clean-Binaries' { Clean-Binaries  $args[0] }
}
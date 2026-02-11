param (
    [string]$Version = $env:PLNKCI_PACKAGE_VERSION,
    [string]$branchName = $env:Build.SourceBranch
)

if([string]::IsNullOrEmpty($Version)){
	$Version = '0.0.1'
}

if([string]::IsNullOrEmpty($branchName)){
	$branchName = 'master'
}

$scriptDir = split-path -parent $MyInvocation.MyCommand.Definition
$templateName = 'Slb.Planck.Template.Plugin'

# extract the RD version number from the given GIT branch
# accept only branches matching:
#  refs/heads/master 
#  refs/heads/release/x.y
function Get-RDVersion {
    param (
        [string] $branchName
    )
    
    $branchName = $branchName.Trim();
    if ($branchName -eq "refs/heads/master") {
        return "master"
    }

    $releaseBranch = "refs/heads/release/"
    if ( $branchName.StartsWith($releaseBranch) ) {
        $rdVersions = "rd"
        $branchName.Substring($releaseBranch.Length).Split('.').ForEach{ $rdVersions +="-" + $_ }

        return $rdVersions
    }
    # default packages are tests ones
    return "tests"
}

function Update-Id-In-Nuspec-File {
    param (
        [string] $nuspecFile
    )

    Write-Output "Inject ID in nuget file '$nuspecFile'."

    $lines = Get-Content -Path $nuspecFile
    $lines | ForEach-Object { $_.Replace('$templateID$', $templateFullName) } | Set-Content -path $nuspecFile
}

function Update-Id-In-Template-File {
    param (
        [string] $templateFile,
        [string] $rd
    )

    Write-Output "Inject ID in template file: '$templateFile'."

    $content = Get-Content -Raw $templateFile | ConvertFrom-Json

    $content.identity = $content.identity + ".$rd"
    $content.shortName = $content.shortName + "-$rd"
    $content.name = $content.name + " ($rd)"

    $content | ConvertTo-Json -depth 100 | Set-Content $templateFile -Encoding utf8
}

# nuget.exe needs to be on the path or aliased
function Reset-Templates{
    [cmdletbinding()]
    param(
        [string]$templateEngineUserDir = (join-path -Path $env:USERPROFILE -ChildPath .templateengine)
    )
    process{
        'resetting dotnet new templates. folder: "{0}"' -f $templateEngineUserDir | Write-host
        get-childitem -path $templateEngineUserDir -directory | Select-Object -ExpandProperty FullName | remove-item -recurse
        &dotnet new --debug:reinit
    }
}

function Clean(){
    [cmdletbinding()]
    param(
        [string]$rootFolder = $scriptDir
    )
    process{
        'Clean folder "{0}"' -f $rootFolder | write-host
        # delete folders that should not be included in the nuget package
        Get-ChildItem -path $rootFolder -include bin,obj,nupkg -Recurse -Directory | Select-Object -ExpandProperty FullName | Remove-item -recurse
    }
}

function Pack(){
    param (
        [string] $rd
    )

    Write-Output "------ inject ids --------"

    $templateFile = Join-Path $scriptDir "Content\Solution\.template.config\template.json"
    $nuspecFile = Join-Path $scriptDir "$templateName.nuspec"

    $templateFileBackup = Join-Path $scriptDir "Content\Solution\.template.config\template-json.00"
    $nuspecFileBackup = Join-Path $scriptDir "$templateName-nuspec.00"

    if($rd -eq "tests"){
        Write-Output ">> Local generation detected. Backup files"
        Copy-Item $templateFile $templateFileBackup
        Copy-Item $nuspecFile $nuspecFileBackup
    }

    Update-Id-In-Template-File $templateFile $rd   
    Update-Id-In-Nuspec-File $nuspecFile

    Write-Output "------ Create nuget package file --------"
	$outputPath = Join-Path $scriptDir deploy

	if(Test-Path $nuspecFile){		
		nuget.exe pack $nuspecFile -OutputDirectory $outputPath -NoDefaultExcludes -Version $Version
	}
	else{
		'ERROR: nuspec file not found at {0}' -f $nuspecFile | Write-Error
	}

    if($rd -eq "tests"){
        Write-Output "<< Restore files after local generation"
        Copy-Item $templateFileBackup $templateFile
        Copy-Item $nuspecFileBackup $nuspecFile 
        Remove-Item $templateFileBackup
        Remove-Item $nuspecFileBackup
    }
}

function Install(){
	$packagePath = "deploy/$templateFullName.$Version.nupkg"
	$pathtonupkg = join-path $scriptDir $packagePath
	if(test-path $pathtonupkg){   
		Reset-Templates
		'installing template with command "dotnet new --install {0}"' -f $pathtonupkg | write-host
		&dotnet new install $pathtonupkg
	}
	else{
		'Not installing template because it was not found at "{0}"' -f $pathtonupkg | Write-Error
	}
}

# Script starting point - main
Write-Output "-------- initialization ---------"

Write-Output "Current branch: $branchName"

# Build template name for current branch: Slb.Planck.Template.Plugin.master
$rd = Get-RDVersion($branchName)
$templateFullName = "$templateName.$rd"
Write-Output "Template id: $rd"
Write-Output "Template name: $templateFullName"

Write-Output "-------- clean area ---------"
Clean

# create nuget package
Pack $rd

# install nuget package (for dev purpose)
# Install

param(
    [string] $toolsfunc
)

$DOC_REPO_NAME = "planck-doc-portal"

function Check-Python-Version {
    param
    (
        [string] $pythonVersion
    )
    Write-Output $env:PATH
    $ver = $pythonVersion
    # set security protocol before calling Find-Package
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 
    $allVers = Find-Package -AllVersions -source https://nuget.org/api/v2/ -Name Python | ForEach-Object { $_.Version } | Where-Object { $_ -notlike '*-*' }
    if (@($allVers | % { $_ -eq $pythonVersion } | select-string True).count -gt 0) {
        $resolvedVer = $ver
    }
    else {
        $verSplit = $ver.split('.')
        $byMinor = @($allVers | % { if ($_.startswith($ver)) { $_ } else { } } )
        $resolvedVer = $byMinor[0]
    }
    $ver = $resolvedVer
    Write-Host "##[debug]Python version resolved to: $ver"
    Write-Host "##vso[task.setvariable variable=PYTHON_VER]$ver"
    Exit 0
}

function Install-Python {
    param
    (
        [string] $pythonVersion
    )
    Write-Output $env:PATH 
    $ver = $pythonVersion

    if (-not $(Test-Path "$env:AGENT_TOOLSDIRECTORY\python\$ver\x64")) {
        nuget.exe install python -Version  $ver -OutputDirectory "$env:AGENT_TOOLSDIRECTORY\python"
        Write-Output "---------------------------------- Tool Dir -------------------------------------"
        Get-ChildItem "$env:AGENT_TOOLSDIRECTORY\python" -Recurse -Filter python.exe

        # Move to the dir structure expected for UsePythonVersion@0 task below
        Rename-Item "$env:AGENT_TOOLSDIRECTORY\python\python.$ver" "$env:AGENT_TOOLSDIRECTORY\python\$ver"
        Rename-Item "$env:AGENT_TOOLSDIRECTORY\python\$ver\tools" "$env:AGENT_TOOLSDIRECTORY\python\$ver\x64"
        New-Item -ItemType File $env:AGENT_TOOLSDIRECTORY\python\$ver\x64.complete

        Write-Output "---------------------------------- Updated Tool Dir -------------------------------------"
        Get-ChildItem "$env:AGENT_TOOLSDIRECTORY\python" -Recurse -Filter python.exe
  
    }
    else {
        Write-Output "Version $ver already installed"
    }
    Exit 0
}

function Show-Host-Info {
    param
    (
        [string] $pythonVersion
    )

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

function Clone-Doc-Repo {
    param
    (
        [string] $workFolder,
        [string] $patDocPortal
    )

    Write-Output "------------------------------------- clone doc repo -------------------------"
    Write-Output "workFolder= $workFolder"

    if ( -not (Test-Path -Path $workFolder)) {
        Write-Output "##vso[task.complete result=Failed;] Folder does not exist $workFolder"
        Exit 0
    }
    Set-Location $workFolder

    $repoUrl = "https://$patDocPortal@dev.azure.com/slb1-swt/Planck/_git/$DOC_REPO_NAME"
    Write-Output "Clone repository repoUrl= $repoUrl"

    git config --global credential.useHttpPath true
    git clone --single-branch --branch master "$repoUrl"
}

function Push-To-Doc-Repo {
    param
    (
        [string] $workFolder,
        [string] $patDocPortal
    )
    Write-Output "------------------------------------- update doc repo -------------------------"
    Write-Output "workFolder= $workFolder"

    $gitFolder = Join-Path $workFolder $DOC_REPO_NAME
    if ( -not (Test-Path -Path $gitFolder)) {
        Write-Output "##vso[task.complete result=Failed;] Folder does not exist $gitFolder"
        Exit 0
    }

    Set-Location $gitFolder

    # commit the changes we have made to the doc portal repository (master branch)
    git add .
    git commit -m "update doc into $DOC_REPO_NAME"
    git config --global credential.useHttpPath true
    git push -u origin master
}

# Create an empty work folder for the doc generation
# if successful set the environment variable DOC_VERSION_NB with the current doc version to be built
function Prepare-Build-Area {
    param
    (
        [string] $workFolder,
        [string] $branchName
    )

    Write-Output "------------------------------------- Prepare Build Area -------------------------------------"
    Write-Output "workFolder= $workFolder"
    Write-Output "branchName= $branchName"

    $docVersion = Get-Version-Number($branchName)
    Write-Output "Version found: '$docVersion'."

    if ($docVersion) {
        Write-Output "Build will be done for branch: $docVersion"
        
        if (Test-Path -Path $workFolder) {
            Write-Output "$binFolder already exists! Clean it first"
            Remove-Item -Recurse -Force $workFolder
        }
        Write-Output "Create work area in: $workFolder"
        New-Item -ItemType "directory" -Path $workFolder

        Write-Output "##vso[task.setvariable variable=DOC_VERSION_NB]$docVersion"
    }
    else {
        Write-Output "##vso[task.setvariable variable=DOC_VERSION_NB]"
        Write-Output "##vso[task.logissue type=warning;] doc build not allowed for this branch ($branchName)."
        Write-Output "##vso[task.logissue type=warning;] next build steps will be skipped."
    }
}

# extract a version number from the given GIT branch
# accept only branches matching:
#  refs/heads/master 
#  refs/heads/release/x.y
function Get-Version-Number {
    param
    (       
        [string] $branchName
    )
    $branchName = $branchName.Trim();
    
    if ($branchName -eq "refs/heads/master") {
        return "master"
    }

    $releaseBranch = "refs/heads/release/"
    if ( $branchName.StartsWith($releaseBranch) ) {
        $version = $branchName.Substring($releaseBranch.Length)
        return $version
    }
    return ""
}

<#
Check if the given file has links to sharepoint documents
#>
function Check-Link-SharePoint {
    param
    (
        [string] $fileName
    )

    $badLines = ""
    Select-String -Path $fileName -Pattern 'https://slb001.sharepoint.com' | ForEach-Object {
        $badLines += $_
    } 

    return $badLines
}

<#Check and remove the [[TOC]] tags on the files#>
function SearchAndRemove-TocTags {
    param (
        [string] $fileName
    )

    $lines = Get-Content -Path $fileName
    $lines | ForEach-Object { $_.Replace("[[_TOC_]]", "") } | Set-Content -path $fileName
}


<#
Check if the given line is a md section.
if it is return the name of the section as a link (lowercase with -)
#>
function Extract-Title-As-Link {
    param
    (
        [string] $line
    )

    $match = Select-String '^#+ (.+)\Z' -InputObject $line.Trim()

    if($match){
        $link = $match.Matches.groups[1].value
        $link = $link.Trim().ToLower().Replace(' ', '-')
        return $link
    }

    return ''
}

<#
Check for orphan section link in the given md file
#>
function Check-Link-Section {
    param
    (
        [string] $fileName
    )

    $badLines = ""
    $lines = Get-Content -Path $fileName
    $lines.ForEach({
            $match = Select-String '\[([\w\d ]+)\]\((#[\w\d-./?=#]+)\)' -InputObject $_
            if ($match) {
                $linkName = $match.Matches.groups[2].value.Substring(1)
                $found = $false
                $lines.ForEach({
                    $title= Extract-Title-As-Link $_
                    if ($title -eq $linkName) {
                        $found= $true
                    }
                })
                if (!$found) {
                    $badlines += "section link '$linkName' note found in page '$fileName'\n"
                }
            }
        }
    )
    return $badLines
}

function File-Checker {
    param
    (
        [string] $fileName
    )
    $badLines = Check-Link-SharePoint $fileName
    $badLines += Check-Link-Section $fileName
    SearchAndRemove-TocTags $_.FullName
    
    return $badLines
}

function Check-Links {
    param
    (
        [string] $workFolder
    )

    $publicFolder = Join-Path $workFolder '_wiki/public'

    Write-Output "---------- Check Links ----------"

    if ( -not (Test-Path -Path $workFolder)) {
        Write-Output "##vso[task.complete result=Failed;] Folder does not exist $publicFolder"
        Exit 0
    }

    $errors = @()
    Get-ChildItem -Path $publicFolder -Recurse -Filter *.md | ForEach-Object {
        $result = File-Checker $_.FullName
        if ($result.Length -GT 0) {
            Write-Output $result
            $errors += $result
        }

    }
   
    if ($errors.Length -GT 0) {
        foreach ($err in $errors) {
            Write-Output $err
        }
        Write-Output "##vso[task.complete result=Failed;]unauthorized links found"
    }
    else {
        Write-Output "no bad links detected"
    }
}

# script entry point
$scriptRoot = Split-Path $MyInvocation.MyCommand.Path
Write-Host "scriptRoot= $scriptRoot"

Switch ($toolsfunc) {
    'Check-Python-Version' { Check-Python-Version  $args[0] }
    'Install-Python' { Install-Python  $args[0] }
    'Show-Host-Info' { Show-Host-Info  $args[0] }
    'Prepare-Build-Area' { Prepare-Build-Area  $args[0] $args[1] }
    'Clone-Doc-Repo' { Clone-Doc-Repo  $args[0] $args[1] }
    'Push-To-Doc-Repo' { Push-To-Doc-Repo $args[0] $args[1] }
    'Check-Links' { Check-Links $args[0] }
}
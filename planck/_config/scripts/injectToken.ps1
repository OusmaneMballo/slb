# region include required files
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
try {
    . ("$ScriptDirectory\cdscripts\utils.ps1")
}
catch {
    Write-Host "Error while loading supporting PowerShell Scripts"
}

function InjectTokenInNpmrcFile {
    Write-Host "updating npmrc file ..."

    $component= Get-EnvironmentVariable 'PLNKCI_COMPONENT' ''
    if ([string]::IsNullOrEmpty($component)) {
        Write-Error "PLNKCI_COMPONENT is not defined!"
        exit 1
    }
    
    $npmrcPath= Get-EnvironmentVariable 'NPMRC_PATH' ''
    if ([string]::IsNullOrEmpty($npmrcPath)) {
        Write-Error "NPMRC_PATH is not defined!"
        exit 1
    }
    
    $authKey= Get-EnvironmentVariable 'NPM_AUTH_KEY' ''
    if ([string]::IsNullOrEmpty($authKey)) {
        Write-Error "NPM_AUTH_KEY is not defined!"
        exit 1
    }
    
    $ProjectRoot = Split-Path $ScriptDirectory -Parent
    $ProjectRoot = Split-Path $ProjectRoot -Parent   
    $npmrcFile = [IO.Path]::Combine($ProjectRoot, $component, $npmrcPath)

    if(![System.IO.File]::Exists($npmrcFile)){
        Write-Error "cannot find npmrc file: $npmrcFile"
        exit 0 # let the process continue
    }

    $LastExitCode = 0
    $content = [System.IO.File]::ReadAllText($npmrcFile).Replace('${CEMOPS_NPM_TOKEN}', $authKey)
    [System.IO.File]::WriteAllText($npmrcFile, $content)
    If ($LastExitCode -ne 0) {
        Write-Error "file update failed ($LastExitCode)!"
        exit $LastExitCode
    }
    exit 0
}

InjectTokenInNpmrcFile
# region include required files
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
try {
    . ("$ScriptDirectory\cdscripts\utils.ps1")
}
catch {
    Write-Host "Error while loading supporting PowerShell Scripts"
}

Write-Info  "ScriptDirectory= $ScriptDirectory"

function Templatize($str, $variables) {

    # check for variables
    Write-Host "replacing variables in $($str)"
    if ($str.Contains("{{")) {
        foreach ($v in $variables.GetEnumerator()) {
            Write-Host "$($v.Name): $($v.Value)"
            $keyRepl = "{{" + $v.Name + "}}"
            $str = $str.Replace($keyRepl, $v.Value)
        }
    }
    Write-Host "done ... $($str)"

    return $str
}

function TemplatizeFile($filePath, $variables) {
    $content = [IO.File]::ReadAllText($filePath)
    $output = Templatize $content $variables
    $content = [IO.File]::WriteAllText($filePath, $output)
}


function InjectTokenInNpmrcFile {
    Write-Info "updating npmrc file ..."
    Write-Host "updating npmrc file ..."

    $authKey= Get-EnvironmentVariable 'NPM_AUTH_KEY' ''
    if ([string]::IsNullOrEmpty($authKey)) {
        Write-Error "NPM_AUTH_KEY is not defined!"
        exit 1
    }

    $LastExitCode = 0
    $content = [System.IO.File]::ReadAllText("$ProjectRoot\.npmrc").Replace('${CEMOPS_NPM_TOKEN}', $authKey)
    Write-Host "content>>  $content"
    [System.IO.File]::WriteAllText("$ProjectRoot\.npmrc", $content)
    If ($LastExitCode -ne 0) {
        Write-Error "npmrc file update failed ($LastExitCode)!"
        exit $LastExitCode
    }
    exit 0
}
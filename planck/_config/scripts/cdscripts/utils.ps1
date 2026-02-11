function Info() {
    Param
    (
        [Parameter(Mandatory = $true, Position = 0)]
        [string] $message
    )

    Write-Host $message -ForegroundColor Green
}

$sectionNesting = new-object System.Collections.Generic.List[string]
function Section() {
    Param
    (
        [Parameter(Mandatory = $true, Position = 0)]
        [string] $prefix,
        [Parameter(Mandatory = $true, Position = 1)]
        [string] $message
    )
    if ($sectionNesting.Length -gt 0) { 
        $nesting = " [" + ($sectionNesting -Join ", ") + "]"
    }
    Write-Host 
    Write-Host "---------------" $nesting $prefix":"  $message " ---------------" -ForegroundColor Yellow
    Write-Host 
}

function Enter-Section() {
    Param
    (
        [Parameter(Mandatory = $true, Position = 0)]
        [string] $message
    )

    Section "Begin" $message
    $sectionNesting.Add($message)
}

function Exit-Section() {
    Param
    (
        [Parameter(Mandatory = $true, Position = 0)]
        [string] $message
    )

    $r = $sectionNesting.Remove($message)
    Section "End" $message
}

function Get-EnvironmentVariableBool {
    param(
        [string] $name,
        [Boolean] $fallback
    )

    $var = $fallback
    if (Test-Path env:$name) {
        $str = (Get-ChildItem env:$name).value.Trim()

        try {
            $result = [System.Convert]::ToBoolean($str)
            $var = $result
        }
        catch [FormatException] {
        }
    }

    Info "$($name): $($var)"
    return $var
}

function Get-EnvironmentVariable {
    param(
        [string] $name,
        [string] $fallback
    )

    $var = $fallback
    if (Test-Path env:$name) {
        $var = (Get-ChildItem env:$name).value.Trim()
    }

    Info "$($name): $($var)"
    return $var
}

function IsOnMaster() {
    return ($Env:BUILD_SOURCEBRANCHNAME -eq 'master')
}

function Invoke-Command3() {
    param ( [string]$program = $(throw "Please specify a program" ),
        [string]$argumentString = "",
        [string]$WorkingDirectory = $ProjectRoot
    )

    Enter-Section $MyInvocation.MyCommand

    Write-Host "program=$program"
    Write-Host "argumentString=$argumentString"
    Write-Host "WorkingDirectory=$WorkingDirectory"

    $pinfo = New-Object System.Diagnostics.ProcessStartInfo
    $pinfo.WorkingDirectory = "$WorkingDirectory"
    $pinfo.FileName = "$program"
    $pinfo.CreateNoWindow = $true
    $pinfo.RedirectStandardError = $true
    $pinfo.RedirectStandardOutput = $true
    $pinfo.UseShellExecute = $false
    $pinfo.Arguments = "$argumentString"
    $p = New-Object System.Diagnostics.Process
    #$p.OutputDataReceived += process_OutputDataReceived
    $p.StartInfo = $pinfo
    $p.Start() | Out-Null
    $stdout = $p.StandardOutput.ReadToEnd()
    $stderr = $p.StandardError.ReadToEnd()
    $p.WaitForExit()

    if (-Not([String]::IsNullOrEmpty("$stdout"))) { Write-Host "stdout: $stdout" }
    if (-Not([String]::IsNullOrEmpty("$stderr"))) { Write-Host "stderr: $stderr" }
    Write-Host "exit code: $($p.ExitCode)"

    Exit-Section $MyInvocation.MyCommand

    return $p.ExitCode
}

$procTools = @"

using System;
using System.Diagnostics;

namespace Proc.Tools
{
    public static class exec
    {
        public static int runCommand(string executable, string args = "", string cwd = "", string verb = "runas") {

            //* Create your Process
            Process process = new Process();
            process.StartInfo.FileName = executable;
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            //* Optional process configuration
            if (!String.IsNullOrEmpty(args)) { process.StartInfo.Arguments = args; }
            if (!String.IsNullOrEmpty(cwd)) { process.StartInfo.WorkingDirectory = cwd; }
            if (!String.IsNullOrEmpty(verb)) { process.StartInfo.Verb = verb; }

            //* Set your output and error (asynchronous) handlers
            process.OutputDataReceived += new DataReceivedEventHandler(OutputHandler);
            process.ErrorDataReceived += new DataReceivedEventHandler(OutputHandler);

            //* Start process and handlers
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            process.WaitForExit();

            //* Return the commands exit code
            Console.WriteLine("runCommand Exit Code: " + process.ExitCode.ToString());
            return process.ExitCode;
        }

        public static void OutputHandler(object sendingProcess, DataReceivedEventArgs outLine) {
            //* Do your stuff with the output (write to console/log/StringBuilder)
            Console.WriteLine(outLine.Data);
        }
    }
}
"@

Add-Type -TypeDefinition $procTools -Language CSharp

function Test-PathSafe($path) {
    if ($path) { return Test-Path $path } else { return $false }
}

function Get-InfoFile($ProjectRoot) {
    Write-Host $ProjectRoot
    $List = get-childitem -Path $ProjectRoot | where {$_.Name -eq "info.json"}
    switch ($List.Count) {
        0 {
            Write-Error "Could not find info.json file."
            exit 1
        }
        1 {
            Write-Host "Found 1 info.json file at: $($List[0].FullName)"
        }
        default {
            Write-Warning "Found more than one info.json file." 
            Write-Warning "Will assume first instance is correct."
        }
    }

    $infoPath = $List[0].FullName
    $infoFile = (Get-Content -Raw -Path $infoPath | ConvertFrom-Json)
    return $infoFile
}

function Load-Project-Info($projectFile, $projects) {

    Enter-Section $MyInvocation.MyCommand

    Write-Host "Processing: $projectFile"

    $proj = [Microsoft.Build.Evaluation.Project] "$projectFile"
    $configurationProperty = $proj.SetProperty("Configuration", $BuildConfiguration)
    $proj.ReevaluateIfNecessary()
    $targetPath = $proj.GetPropertyValue("TargetPath")
    Write-Host "Target Path: $targetPath"

    if (-Not([String]::IsNullOrEmpty("$($proj.GetPropertyValue("TargetPath"))"))) {
        $projectInfo = New-Object -TypeName PSObject -Property @{
            TargetDir          = $proj.GetPropertyValue("TargetDir")
            TargetPath         = $proj.GetPropertyValue("TargetPath")
            ProjectName        = $proj.GetPropertyValue("ProjectName")
            ProjectFileName    = $proj.GetPropertyValue("ProjectFileName")
            TargetName         = $proj.GetPropertyValue("TargetName")
            TargetFileName     = $proj.GetPropertyValue("TargetFileName")
            ProjectSdk         = $proj.xml.Sdk
            ProjectToolsVerion = $proj.ToolsVersion
            TargetFramework    = $proj.GetPropertyValue("TargetFramework")
        }
    }
    else {
        $calcTargetDir = Join-Path $proj.DirectoryPath $proj.GetPropertyValue("OutputPath")
        if ($proj.GetPropertyValue("OutputType") -eq "Library") { $projFileType = ".dll" } else { $projFileType = ".exe" }
        $projTargetFileName = "$($proj.GetPropertyValue("AssemblyName"))$projFileType"

        # to get TargetPath, TargetDir + Loop tru TargetFrameworks + TargetFileName
        $projectInfo = New-Object -TypeName PSObject -Property @{
            TargetDir          = $calcTargetDir
            #TargetPath=$proj.GetPropertyValue("TargetPath")
            ProjectName        = (gci $proj.xml.FullPath).BaseName
            ProjectFileName    = (gci $proj.xml.FullPath).Name
            TargetName         = $proj.GetPropertyValue("AssemblyName")
            TargetFileName     = $projTargetFileName
            ProjectSdk         = $proj.xml.Sdk
            ProjectToolsVerion = $proj.ToolsVersion
            TargetFrameworks   = $proj.GetPropertyValue("TargetFrameworks")
        }
    }

    $proj.ProjectCollection.UnloadProject($proj)
    $projects.Add($projectFile, $projectInfo)

    Exit-Section $MyInvocation.MyCommand
    return $projectInfo
}

function Get-Project-Info($projectFile, $projects) {

    Enter-Section $MyInvocation.MyCommand

    if ($projects.ContainsKey("$projectFile")) {
        $projectInfo = $projects["$projectFile"]
    }
    else {
        $projectInfo = Load-Project-Info $projectFile $projects
    }

    Exit-Section $MyInvocation.MyCommand

    return $projectInfo
}


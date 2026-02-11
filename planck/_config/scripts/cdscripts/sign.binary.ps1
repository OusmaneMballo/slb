$scriptRoot = Split-Path $MyInvocation.MyCommand.Path
Write-Host "scriptRoot=$scriptRoot"
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
. ("$ScriptDirectory\utils.ps1")


# Installing AzureSignTool
if (-not (Get-Command -Name AzureSignTool -ErrorAction SilentlyContinue)) {
    Write-Host "AzureSignTool is not found. Installing..."
    dotnet tool install --global AzureSignTool --version 4.0.1
}

function Sign-Folder {
    param (
        [string] $dir
    )

    $SignTool = "AzureSignTool.exe"

    Write-Host "About to sign all binaries starting in path: $($dir)"
    $IgnoreDir1 = Join-Path "$($dir)" "amd64"
    $IgnoreDir2 = Join-Path "$($dir)" "x86"
    
    $listOfFiles = Get-ChildItem -Path "$($dir)" -Include *.exe, *.dll, *.ocx, *.cab, *.pyd -File -Recurse | ? { if (!((Split-Path $_).StartsWith("$IgnoreDir1"))) {$_} } | ? { if (!((Split-Path $_).StartsWith("$IgnoreDir2"))) {$_} }
    $listOfFiles | ForEach-Object {
        # Unexplainable failures when signing some scipy pyd's
        if ($_.FullName.Contains("scipy") -and $_.FullName.EndsWith("pyd")) {
            # no-op. 'continue' doesn't behave as expected in pwsh
        }
        elseif ((Get-AuthenticodeSignature "$($_.FullName)").Status -eq "NotSigned" ) {
            $FileNameOnly = Split-Path $_.FullName -Leaf
            If ( $FileNameOnly -ne "Test.Messages.dll" ) {
                $signArgs = "sign `"$($_.FullName)`" --file-digest sha256 --no-page-hashing --timestamp-rfc3161 `"http://timestamp.digicert.com`" --timestamp-digest sha256 --azure-key-vault-url `"https://kv-we-prod-ear-939-priv.vault.azure.net/`" --azure-key-vault-client-id b251760b-7bf1-4ae5-afa4-f03e2264c9f3 --azure-key-vault-client-secret `"$certSecret`" --azure-key-vault-certificate `"ICRM-CodeSigning-Private`" --azure-key-vault-tenant-id 41ff26dc-250f-4b13-8981-739be8610c21"
                Write-Host "SignTool command:  `"$($SignTool)`" $($signArgs)"
                $LastExitCode = [Proc.Tools.exec]::runCommand("$($SignTool)", "$signArgs", "$ProjectRoot");
                If ($LastExitCode -ne 0) {
                    # Fail the build
                    Write-Error "AzureSignTool.exe failure for Sign-Folder process!  Please inspect the log for the build error."
                    exit $LastExitCode
                }
            }
        }
    }
}

$certSecret = [Environment]::GetEnvironmentVariable('CERT_SIGN_AZ_KV_SECRET')

$param1=$args[0]
Write-Host($param1)
Sign-Folder $param1
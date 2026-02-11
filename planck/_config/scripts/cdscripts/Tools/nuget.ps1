param(
    [string] $func
)
# region include required files
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
try {
    . ( Join-Path "$ScriptDirectory" "..\utils.ps1" )
}
catch {
    Write-Host "Error while loading supporting PowerShell Scripts: $_" 
}
# endregion

$scriptRoot   = Split-Path $MyInvocation.MyCommand.Path
$nugetCoreDll = Join-Path $scriptRoot "NuGet\NuGet.Core.dll"
[void][System.Reflection.Assembly]::Loadfile($nugetCoreDll)

function CalculateSubFolder() {
    $branchName = $Env:PLNKCI_BRANCH
    Write-Host "branchName: $branchName"
    $prereleaseLabel = $Env:PLNKCI_PRERELEASE
    Write-Host "prereleaseLabel: $prereleaseLabel"

    $artifactorySubFolder = "misc"
    if ($branchName -eq 'master') { 
        $artifactorySubFolder = ""; 
    }

    if ($branchName -like 'tags/*' ) {
        $ExtractedVersion = Get-VersionNumber($branchName)
        if (-Not([String]::IsNullOrEmpty($ExtractedVersion))) {
            $artifactorySubFolder = ""; 
        }
    }

    if ($prereleaseLabel -eq 'ci') { 
        $artifactorySubFolder = "misc" 
    }

    Write-Host "final artifactorySubFolder: $artifactorySubFolder"
    return $artifactorySubFolder
}

$buildType = CalculateSubFolder
if (-Not([String]::IsNullOrEmpty($buildType))) {
    # Is NOT a release
    $IsReleaseBuild = $false
}
else {
    # Is a master branch build that is tagged.
    $IsReleaseBuild = $true
}

function Burn-ServicePoint($uri) {
    $servicePoint = [System.Net.ServicePointManager]::FindServicePoint($uri)
    $servicePoint.CloseConnectionGroup("")
}

function Push-NuGetPackages($packagesPath, $source) {
    Push-NuGetPackagesX -packagesPath $packagesPath -source $source -skipCert $false
}

function Push-NuGetPackagesX($packagesPath, $source, $skipCert = $false) {
    Get-ChildItem "$packagesPath\*.nupkg" | Foreach-Object {
        Push-NuGetPackageX -packagePath "$_" -source "$source" -skipCert $skipCert
    }
}

function Push-NuGetPackage($packagePath, $source) {
    Push-NuGetPackageX -packagePath $packagePath -source $source -skipCert $false
}

function ToLower($str) {

    if ($null -eq $str) {
        return $str
    }
    return $str.ToLower()
}

function Push-NuGetPackageX($packagePath, $source, $skipCert = $false) {
    Enter-Section $MyInvocation.MyCommand
    
    Write-Output "Pushing Pkg: $packagePath, Source: $source"

    # skip empty sources
    if ([String]::IsNullOrEmpty($source)) { return }

    Write-Host "packagePath=$packagePath"
    
    if ($source.Contains("binary-dev")) {
        $packageId = $Env:PLNKCI_PACKAGE
    }
    else {
        $packageId = Get-NuGetPackageId $packagePath
    }

    $packageSourceBranch = CalculateSubFolder
    Write-Host "SubBranch $packageSourceBranch"
    if (-Not([String]::IsNullOrEmpty($packageSourceBranch))) {
        $nugetSource = "$($source)/$($packageId)/$($packageSourceBranch)"
    }
    else {
        $nugetSource = "$($source)/$($packageId)"
    }

    Write-Host "nugetSource: $nugetSource"

    $pkg = Split-Path "$packagePath" -Leaf
    $user = $Env:PUSHER_USER
    $password = $Env:PUSHER_PASSWORD
    $pair = "$($user):$($password)"
    $encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes($pair))
    $basicAuthValue = "Basic $encodedCreds"
    $Headers = @{ Authorization = $basicAuthValue }
    $url = $nugetSource + "/" + $pkg
    $repl = "artifactory"
    $verifyUrl = $url.Replace("/$repl/", "/$repl/api/storage/")
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Write-Output "url:" $url
    Write-Output "verifyUrl:" $verifyUrl
    
    # verify package doesn't exist
    $code = ""
    try {
        if ($skipCert) {
            $resp = Invoke-WebRequest -uri $verifyUrl -Method Get -Headers $headers -SkipCertificateCheck
        } else {
            $resp = Invoke-WebRequest -uri $verifyUrl -Method Get -Headers $headers
        }
        $code = $resp.StatusDescription
    }
    catch { 
        $code = $_.Exception.Response.StatusCode
        Write-Output "[catch block] code: $code"
        if ($code -ne "NotFound") {
            Write-Warning "Error requesting package status: $_"
        } 
    }
    Burn-ServicePoint($verifyUrl)

    Write-Output "response: $resp"
    Write-Output "code: $code"

    if ($code -eq "NotFound") {
        try {
            Write-Output "pushing package:" $url
            if ($skipCert) {
                $response = Invoke-RestMethod -Verbose -uri $url -Method Put -InFile $packagePath -ContentType "multipart/form-data" -Headers $Headers -SkipCertificateCheck
            } else {
                $response = Invoke-RestMethod -Verbose -uri $url -Method Put -InFile $packagePath -ContentType "multipart/form-data" -Headers $Headers
            }
        }
        catch {
            Write-Warning "[catch block] error: $_"
            Write-Output "##vso[task.logissue type=error]Failed to push package"
        }
        Write-Output "response: " ($response | ConvertTo-Json)
        Burn-ServicePoint($url)

        # pause
        Start-Sleep -Seconds 20

        # update properties on services
        $developer = $Env:BUILD_REQUESTEDFOREMAIL
        $updatePropsUrl = $verifyUrl + "?properties=developer=" + [uri]::EscapeDataString($developer)
        Write-Output "updating properties:" $updatePropsUrl
        if ($skipCert) {
            $response = Invoke-WebRequest -uri $updatePropsUrl -Method Put -Headers $Headers -SkipCertificateCheck
        } else {
            $response = Invoke-WebRequest -uri $updatePropsUrl -Method Put -Headers $Headers
        }
        Write-Output "response: $($response.Content)"
        Write-Output "code: $($response.StatusCode)"
        Burn-ServicePoint($updatePropsUrl)
    }
    else {
        if ($code -eq "OK") {
            Write-Warning "Package already exists! Not deploying."
        }
        Write-Output "##vso[task.complete result=SucceededWithIssues;]"
    }

    Exit-Section $MyInvocation.MyCommand
}

function Get-NuGetPackageId($packageFile)
{
    $packageFileInfo = New-Object NuGet.OptimizedZipPackage($packageFile)
    return $packageFileInfo.Id
}

function Get-NuGetPackageVersion($packageFile)
{
    $packageFileInfo = New-Object NuGet.OptimizedZipPackage($packageFile)
    return $packageFileInfo.Version
}

function GetPrismToken($environment){
	$endpoint = "";
	$body = @{};
	if ($environment -eq 'prod'){
		$endpoint = (Get-Item Env:PRISM_PRD_TOKEN_ENDPOINT).Value
		$body = @{
			grant_type = 'client_credentials'; 
			client_id = (Get-Item Env:PRISM_PRD_CLIENT_ID).Value; 
			client_secret = (Get-Item Env:PRISM_PRD_CLIENT_SECRET).Value;
		}
	}else{
		$endpoint = (Get-Item Env:PRISM_P4D_TOKEN_ENDPOINT).Value
		$body = @{
			grant_type = 'client_credentials'; 
			client_id = (Get-Item Env:PRISM_P4D_CLIENT_ID).Value; 
			client_secret = (Get-Item Env:PRISM_P4D_CLIENT_SECRET).Value;
		}
	}

	Write-Host "Getting $environment PRISM token from $endpoint"

	$response = Invoke-WebRequest -Method POST -Uri $endpoint -body $body -ContentType 'application/x-www-form-urlencoded'
	if ($response.statuscode -eq '200') {
		$result = ConvertFrom-Json $response.Content
		return $result.access_token;
	}
	return ""
}

function PushBuildToFuse($manifest, $packageUrl)
{
	try {
		$sourceBranch = (Get-Item Env:BUILD_SOURCEBRANCHNAME).Value
		if (-not ($sourceBranch -eq 'master' -or $sourceBranch.StartsWith('release'))){
			Write-Output "Pushing build info to Fuse skipped for pre release branches"
			return
		}
		$devOpsProjectUrl = "https://dev.azure.com/slb1-swt/Planck/"
		$sourceVersion = (Get-Item Env:BUILD_SOURCEVERSION).Value
		$sourceVersionMsg = (Get-Item Env:BUILD_SOURCEVERSIONMESSAGE).Value
		$buildId = (Get-Item Env:BUILD_BUILDID).Value
		$buildNumber = (Get-Item Env:BUILD_BUILDNUMBER).Value
		
		$fuseEnv = (Get-Item Env:FUSE_ENVIRONMENT).Value
		$token = GetPrismToken $fuseEnv
		$headers = @{
			Authorization = 'Bearer ' + $token
		}
		$baseUrl = "https://api.evt.drillops.slb.com/intro"
		if ($fuseEnv -eq 'prod'){
			$baseurl = "https://api.nam2.drillops.slb.com/nam2ro"
		}
		$uri = "$baseUrl/Fuse/v1/api/build/"

		$manifestStr = $manifest | ConvertTo-Json;
		$request = @{
			buildId = $buildId;
			buildNumber = $buildNumber;
			sourceBranch = $sourceBranch;
			sourceVersion = $sourceVersion;
			sourceVersionMessage = $sourceVersionMsg;
			status = "New";
			buildUrl = "$($devOpsProjectUrl)_build/results?buildId=$($buildId)";
			commitUrl = "$($devOpsProjectUrl)_git/planck/commit/$($sourceVersion)/";
			packageUrl = $packageUrl;
			pluginId = $manifest.id;
			version = $manifest.version;
			name = $manifest.name;
			shortDescription = $manifest.description;
			icon = $manifest.icon;
			tags = $manifest.tags;
			deploymentTargets = $manifest.deploymentTargets;
			manifest = $manifestStr;
		} | ConvertTo-Json

		Write-Output "Pushing build info to Fuse: $uri"
        Write-Output "Request: $request"
		$response = Invoke-WebRequest -Uri $uri -Method POST -Body $request -Headers $headers -ContentType 'application/json'
		Write-Output "code: $($response.StatusCode)"

	}catch{
		Write-Warning "[catch block] error: $_"
		Write-Host "##vso[task.logissue type=warning]Failed to push to Fuse"
	}
}

function formatFeatures
{
    param (
            [psobject] $features
        ) 
    $separator = '|';
    $featuresWithDesc = @();
    foreach ($f in $features.PSObject.Properties.Where{-not $_.Value.isFeatureToggle -eq $true})
    {
        $featuresWithDesc +=  ($f.Name + $separator + $f.Value.Name + $separator + $f.Value.Description)
    }
    return $featuresWithDesc
}

function formatDependencies
{
    param (
            [psobject] $dependencies
        ) 
    $separator = '|';
    $dependenciesWithDesc = @();
    foreach ($d in $dependencies.PSObject.Properties)
    {
        $dependenciesWithDesc +=  ($d.Name + $separator + $d.Value.Version + $separator + $d.Value.Description)
    }
    return $dependenciesWithDesc
}

function Push-Plx($packagePath)
{
    Enter-Section $MyInvocation.MyCommand
    
    Write-Output "Pushing Pkg: $packagePath"

    # checks
    $packageFile = [System.IO.FileInfo]($packagePath)
    if (-Not($packageFile.Exists)) 
    {
        Write-Host "$packagePath not found!"
        return 
    }

    # verify plx
    if ($packageFile.Extension -ne ".plx")
    {
        Write-Host "$packagePath not a .plx!"
        return 
    }

    # determine package name & version
    [System.IO.Path]::GetFileNameWithoutExtension($packageFile.Name) -match "^(?<name>.+)\-(?<version>\d{1,}\.\d{1,}\.\d{1,}[\-\w]{0,})$"
    $packageName = $Matches["name"]
    $packageVersion = $Matches["version"]
    $preRelease = $packageVersion.Contains("-")
    Write-Host "Package: $packageName"
    Write-Host "PackageVersion: $packageVersion"

    # unzip archive (need to make a copy to a .zip extension)
    $zipFilename = $packageFile.FullName + ".zip"
    Copy-Item -Path $packageFile.FullName -Destination $zipFilename
    $zipFile = [System.IO.FileInfo]($zipFilename)
    $unzpd = [System.IO.Path]::Combine($zipFile.DirectoryName, "_unzpd/")
    Expand-Archive -Path $zipFile.FullName -DestinationPath $unzpd
    Write-Host "Unzpd: $unzpd"

    # grab some details from the manifest
    $name = ""
    $tags = ""
    $publisher = ""
    $title = $packageName
    $description = ""
    $icon = ""
    $id = $packageName
    $deploymentTargets = ""
    $features = $null;
    $serviceDependencies = $null;
    $pluginsDependencies = $null;
    $dockerDependencies = $null;

    $manifestFile = Get-ChildItem $unzpd -Recurse -Filter "manifest.json" | Select-Object -First 1
    if ($manifestFile)
    {
        $manifest = (Get-Content -Raw -Path $manifestFile.FullName | ConvertFrom-Json)
        # props
        if ($manifest.name) { $name = $manifest.name }
        if ($manifest.tags) { $tags = $manifest.tags | ForEach-Object -Process { ToLower($_) } }
        if ($manifest.publisher) { $publisher = $manifest.publisher }
        if ($manifest.title) { $title = $manifest.title }
        if ($manifest.description) { $description = $manifest.description }
        if ($manifest.icon) { $icon = $manifest.icon }
        if ($manifest.id) { $id = $manifest.id }
        if ($manifest.deploymentTargets) { $deploymentTargets = $manifest.deploymentTargets | ForEach-Object -Process { ToLower($_) } }
        if ($manifest.features) { $features = $manifest.features }
        if ($manifest.dependencies) {
			if ($manifest.dependencies.services) { $serviceDependencies = $manifest.dependencies.services }
			if ($manifest.dependencies.plugins) { $pluginsDependencies = $manifest.dependencies.plugins }
			if ($manifest.dependencies.docker) { $dockerDependencies = $manifest.dependencies.docker }
		}
    }

    # sub-folder
    $subFolder = CalculateSubFolder
    Write-Host "subFolder $subFolder"

    # plugin store baseurl
    $pluginStore = 'default'
    if (Test-Path Env:PLUGINSTORE_BASEURL) {
        $pluginStore = $Env:PLUGINSTORE_BASEURL.trim('/')
    }

    # get target url
    if ($pluginStore -eq 'default') {
        if (Test-Path Env:ARTIFACTORY_SAAS_URL) {
            $artUrl = $Env:ARTIFACTORY_SAAS_URL.trim('/')
        } else {
            $artUrl = "https://us2204aartd.jfrog.io/artifactory"
        }
        $targetBase = "$artUrl/extensions/$id"
    }
    else {
        $targetBase = "$pluginStore/$id"
    }
    
    if (-Not([String]::IsNullOrEmpty($subFolder))) { $targetBase = $targetBase + "/" + $subFolder }
    $url = $targetBase + "/" + $packageFile.Name
    $manifestUrl = $url + ".manifest"
    $repl = "artifactory"
    $verifyUrl = $url.Replace("/$repl/", "/$repl/api/storage/")
    $metaDataUrl = $url.Replace("/$repl/", "/$repl/api/metadata/")
    Write-Host "url:" $url
    Write-Host "verifyUrl:" $verifyUrl

    # credentials
    $user = $Env:PUSHER_USER
    $password = $Env:PUSHER_PASSWORD
    $pair = "$($user):$($password)"
    $encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes($pair))
    $basicAuthValue = "Basic $encodedCreds"

    # web request setup
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $Headers = @{ Authorization = $basicAuthValue }

    # verify package doesn't exist
    $code = ""
    try {
        $resp = Invoke-WebRequest -uri $verifyUrl -Method Get -Headers $headers
        $code = $resp.StatusDescription
    }
    catch { 
        $code = $_.Exception.Response.StatusCode
        Write-Host "[catch block] code: $code"
        if ($code -ne "NotFound") {
            Write-Warning "Error requesting package status: $_"
        } 
    }
    Burn-ServicePoint($verifyUrl)

    Write-Host "response: $resp"
    Write-Host "code: $code"
    if ($code -eq "NotFound") {
        try {
            Write-Host "pushing package:" $url
            $response = Invoke-RestMethod -uri $url -Method Put -InFile $packagePath -ContentType "multipart/form-data" -Headers $Headers
            Write-Host "response: " ($response | ConvertTo-Json)

            PushBuildToFuse -manifest $manifest -packageUrl $url
        }
        catch {
            Write-Warning "[catch block] error: $_"
            Write-Host "##vso[task.logissue type=error]Failed to push package"
        }
        Burn-ServicePoint($url)

        # pause
        Start-Sleep -Seconds 20

        # update properties
        $props = @{
            id = ToLower($id)
            name = $name
            description = $description
            developer = $Env:BUILD_REQUESTEDFOREMAIL
            package = $packageName
            version = $packageVersion
            preRelease = "$preRelease"
            publisher = $publisher
            title = $title
        }
        if (($icon.Length -gt 0) -and ($icon.Length -le 200)) { $props["icon"] = $icon }
        if ($tags.Length -gt 0) { $props["tags"] = $tags }
        if ($deploymentTargets.Length -gt 0) { $props["deploymentTargets"] = $deploymentTargets }
        if ($features) { $props["features"] = formatFeatures $features }
        if ($serviceDependencies) { $props["serviceDependencies"] = formatDependencies $serviceDependencies }
        if ($pluginsDependencies) { $props["pluginsDependencies"] = formatDependencies $pluginsDependencies }
        if ($dockerDependencies) { $props["dockerDependencies"] = formatDependencies $dockerDependencies }

        $request = @{ props = $props } | ConvertTo-Json
        Write-Host "update uri:" $metaDataUrl
        Write-Host "props:" $request

        $response = Invoke-RestMethod -uri $metaDataUrl -Method Patch -Headers $Headers -Body $request -ContentType "application/json"
        Write-Host "response: " ($response | ConvertTo-Json)
        Burn-ServicePoint($metaDataUrl)
    }
    else {
        if ($code -eq "OK") {
            Write-Warning "Package already exists! Not deploying."
        }
        Write-Host "##vso[task.complete result=SucceededWithIssues;]"
    }

    Exit-Section $MyInvocation.MyCommand
}

Switch ($func) {
    'Push-NuGetPackage'  { Push-NuGetPackage $args[0] $args[1]}
    'Push-NuGetPackages' { Push-NuGetPackages $args[0] $args[1]}
    'Push-Plx' { Push-Plx $args[0] }
}

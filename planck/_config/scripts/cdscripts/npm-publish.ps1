function GetFolderNames($folder) {
    $folders = Get-ChildItem -Directory $folder
    $folderNames = $folders -split " "
    return $folderNames
}

function GetEnvironmentVariable {
    param(
        [string] $name,
        [string] $fallback
    )

    $var = $fallback
    if (Test-Path env:$name) {
        $var = (Get-ChildItem env:$name).value.Trim()
    }

    return $var
}

function GetLatestVersion($name) {
    $PUBLISHED_PACKAGE_VERSION = "";	
    $result = ""
    try {
        $result = npm info $name version 2>&1      
    }
    catch {
        Write-Host $_
        throw "Failed to get latest version."        
    }

    if ($LASTEXITCODE -ne 0) {
        Write-Host $result;
        if (-Not ($result -like "*E404*")) {
            throw "Failed to get latest version: $LASTEXITCODE"  
        }
    }
    else {
        $PUBLISHED_PACKAGE_VERSION = $result;
    }
    return $PUBLISHED_PACKAGE_VERSION;
}

function GetVersionList($name) {
    $allversions = "";
    try {
        $result = npm info $name versions --json 2>&1
        if ($LASTEXITCODE -ne 0) {
            Write-Host $result;
            if (-Not ($result -like "*E404*")) {
                throw "Failed to get all versions."
            }
        }
        else {
            $allversions = $result;
        }
    }
    catch {
        if (-Not ($_.CategoryInfo -like "*E404*")) {
            throw "Failed to get all versions."
        }
    }
	
    $allversionsStr = -join $allversions
    $allversionsJson = ConvertFrom-Json $allversionsStr
    return $allversionsJson;
}

function NpmPublishPackage($distPath) {
    Write-Host "--Starting Npm-Publish-Package..."
    Write-Host "Distribution folder: $distPath"

    $artUrl = $Env:ARTIFACTORY_SAAS_URL.trim('/')
    $jsonPath = Join-Path $distPath "\package.json"

    $packageJsonFile = (Get-Content -Raw -Path $jsonPath | ConvertFrom-Json)
    $name = $packageJsonFile.name;

    $CURRENT_PACKAGE_VERSION = $packageJsonFile.version
    Write-Host "Current version: $CURRENT_PACKAGE_VERSION"

    $sourceBranch = GetEnvironmentVariable "BUILD_SOURCEBRANCHNAME" (git rev-parse --abbrev-ref HEAD)
    $branchParts = $sourceBranch.Split('/')

    Write-Host "Publishing packages from $sourceBranch"
    $tag = "--tag=dev"
    if ($sourceBranch -eq ("master")) {
        $tag = "--tag=latest"
    }
    elseif ($sourceBranch.Contains("release/")) {
        $tag = "--tag=release"
    }

    if ($sourceBranch -eq 'merge' -or $branchParts[1] -eq 'pull') {
        Write-Host "!	Skipping publishing npm package $name at version '$CURRENT_PACKAGE_VERSION' from Pull Request due to limited max amount of packages in the npm feed."
    }
    else {
        Write-Host "Publishing $name to drillops_npm with tag: $tag"
        npm publish --access public $distPath $tag --ignore-scripts
        if ($LASTEXITCODE -ne 0) {
            Write-Output "##vso[task.logissue type=warning;] Publishing npm package '$name' at version '$CURRENT_PACKAGE_VERSION' is FAILED"
            Write-Output "##vso[task.complete result=SucceededWithIssues;]"
        }

        Write-Host "Publishing $name to artifactory with tag: $tag"
        npm publish --access public $distPath --registry $artUrl/api/npm/npm-local $tag --ignore-scripts
    }
    Write-Host "--Completed Npm-Publish-Package."
}

function NpmPublishDistFolder($distFolder)
{
	Write-Host "distFolder : $distFolder"

	if (-not (Test-Path -Path $distFolder)) {
		Write-Host "Nothing to publish from libs"
	}
	else {
		$libs = GetFolderNames($distFolder);

		if ($libs.count -gt 0) {
			Write-Host "libs : $libs"
			foreach ($lib in $libs) {
				$currentLibPath = Join-Path $distFolder $lib
				Write-Host "About to publish : $lib"
				NpmPublishPackage($currentLibPath)
			}

			foreach ($lib in $libs) {
				$currentLibPath = Join-Path $distFolder $lib
				Set-Location $currentLibPath
				Write-Host "About to do npm pack for : $lib"
				npm pack
			}
		}
		else {
			Write-Host "Nothing to publish"
		}
	}
}
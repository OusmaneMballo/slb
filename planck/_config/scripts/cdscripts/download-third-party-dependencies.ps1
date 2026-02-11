function DownloadThirdPartyDependencies(){
	param(
		[string] $ManifestPath,
		[string] $DestinationDirectory,
		[string] $UserName,
		[string] $Password
	)

	$manifest = Get-Item -Path $manifestPath
	# Check if provided ManifestPath is valid
	if (Test-Path -Path $ManifestPath -PathType Leaf) {
		$expectedFileName = "manifest.json"
		$actualFileName = [System.IO.Path]::GetFileName($ManifestPath)

		if (($actualFileName -eq $expectedFileName)) {
			Write-Host "Manifest path is as expected: $ManifestPath"
		} else {
			Write-Host "Manifest path is not as expected: $ManifestPath"
		}
	} else {
		Write-Host "Manifest does not exist: $ManifestPath"
		exit 0
	}

	# Check if provided DestinationDirectory is valid
	if (-not (Test-Path -Path $DestinationDirectory -PathType Container)) {
		New-Item -Path $DestinationDirectory -ItemType Directory -Force
		Write-Host "Folder created: $DestinationDirectory"
	} else {
		Write-Host "Folder already exists: $DestinationDirectory"
	}

	# Get valid choco sources
	$sources = choco source list --allow-unofficial | Select-String -Pattern 'https?://[^ ]+' -AllMatches | ForEach-Object { $_.Matches.Value }
	$sources = $sources | Where-Object { $_ -ne "https://community.chocolatey.org/api/v2/" }

	# Parse the manifest into a powershell object
	$jsonContent = Get-Content -Path $manifest.FullName -Raw
	$object = $jsonContent | ConvertFrom-Json
	$packageAndVersion = @{}

	# All the depedencies listed in the manifest
	$propertyNames = $object.dependencies.services | Get-Member -MemberType NoteProperty -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Name -Unique

	# Build dictionary/hashtable with version listed in the manifest
	foreach ($propertyName in $propertyNames) {
		$version = $object.dependencies.services.$propertyName.version
		if (-not $packageAndVersion.ContainsKey($propertyName)) {
			$packageAndVersion.Add($propertyName, $version)
		}
	}

	# Credential object to hit artifactory
	$credential = New-Object System.Management.Automation.PSCredential($UserName, (ConvertTo-SecureString $Password -AsPlainText -Force))

	foreach ($entry in $packageAndVersion.GetEnumerator()) {
		$package = $entry.Key
		$version = $entry.Value
			
		foreach ($source in $sources) {
			$searchOutput = choco search $package --source $source --version $version -u $UserName -p $Password --exact --limit-output
			if ($searchOutput -eq "$package|$version") {
				Write-Host "Package '$package' version '$version' found in source '$source'"
				
				$packageUrl = "$source/$package/$package.$($version).nupkg"
				Write-Host "Proceeding to download .nupkg from: $packageUrl"

				$outputPath = Join-Path -Path $DestinationDirectory -ChildPath "$package.$($version).nupkg"

				$retryCount = 0
				$maxRetries = 3
				$delaySeconds = 5
				do {
					try {
						[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
						Invoke-WebRequest -Uri $packageUrl -Credential $credential -OutFile $outputPath
						break
					}
					catch {
						$retryCount++
						if ($retryCount -eq $maxRetries) {
							Write-Host "Max retries reached attemping to download package '$package' version '$version' found in source '$source'. Failing Build."
							Write-Error "DownloadThirdPartyDependencies failure!  Please inspect the log for the build error."
							$LastExitCode = 1
							exit $LastExitCode
						} else {
							Write-Host "Failed to download file."
							Write-Host $_
							Write-Host "Retrying... Attempt $retryCount of $maxRetries"
							Start-Sleep -Seconds $delaySeconds
						}
					}
				} while ($retryCount -lt $maxRetries)
				break
			}
		}
	}
}
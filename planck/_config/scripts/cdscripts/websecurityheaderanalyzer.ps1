[CmdletBinding()]
Param(

   [Parameter(Mandatory=$True,Position=1)]
   [string]$TestUrl,

   [Parameter(Mandatory=$True,Position=2)]
   [string]$ReportDirectory,

   [Parameter(Mandatory=$True,Position=3)]
   [string]$User,

   [Parameter(Mandatory=$True,Position=4)]
   [string]$Password,

    [Parameter(Mandatory=$False, Position=5)]
    [string]$component = "Main",
    
    [Parameter(Mandatory=$False, Position=6)]
    [ValidateSet("ON","OFF")]
    [String]$WebService="OFF"
 
 )

[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

Function AddComponentName( $c )
{
    if( $c -eq "Main")
    {
        return "";
    }
    else
    {
        return "-" + $c;
    }
}


$pair = "$($User):$($Password)"

$encodedCreds = [System.Convert]::ToBase64String([System.Text.Encoding]::ASCII.GetBytes($pair))

$basicAuthValue = "Basic $encodedCreds"

$Headers = New-Object "System.Collections.Generic.Dictionary[[String],[String]]"
$Headers.Add("cache-control", 'no-cache')

if( $User.Length -gt 0 -and $Password.Length -gt 0 )
{
    $Headers.Add("Authorization", $basicAuthValue)
}
$Headers.Add("User-Agent", 'powershellscript/4')
$Headers.Add("Accept", '*/*')
$Headers.Add("accept-encoding", 'gzip, deflate')

$outfile = "$($ReportDirectory)artifacts/SLBHeaderProtocolAnalyzer" + (AddComponentName($component)) +".html"
$id = "0bde6f1c-72c6-4f66-aca8-4bfab1531e87"
$qptype = "SAQP-WebSecurityHeaderAnalyzer"
$jsonFileOutput = "$($ReportDirectory)$($qptype)" + (AddComponentName($component)) +"-$($id).json"

Remove-Item -Path $outfile -Force -ErrorAction SilentlyContinue
Remove-Item -Path $jsonFileOutput -Force -ErrorAction SilentlyContinue

if( !(Test-Path -Path "$($ReportDirectory)artifacts"))
{
    Write-Output "Creating $($ReportDirectory)artifacts directory"
    New-Item -ItemType Directory -Force -Path "$($ReportDirectory)artifacts"
}

$Uri = "https://mongo.security.slb.com/portal/analyzehdr.cgi"

$PostParams = @{
	URL	       = $TestUrl;
	webservice = $WebService
}


$boundary = [guid]::NewGuid().ToString()
$LF = "`r`n"
$contenttype = "multipart/form-data; boundary=$($boundary)"

Write-Output "content-length: " $PostParams.length
Write-Output "Posting to $($Uri)"
Write-Output "Testing $($TestUrl)"
Write-Output "Outputing to $($outfile)"

$mandatoryIssues = ""
$stepsuccess = $TRUE

try
{
    if( (Get-Item -Path Env:AGENT_OS).Value -eq "Linux" )
    {   
        [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
        Invoke-WebRequest -Uri $Uri -Headers $Headers -usebasicparsing -Method POST -Body $PostParams -SkipHeaderValidation -OutFile $outfile

    }
    else
    {
        [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
        Invoke-WebRequest -Uri $Uri -Headers $Headers -usebasicparsing -Method POST -Body $PostParams -OutFile $outfile

    }
}
catch
{
    $mandatoryIssues = "[CATCH] Errors found during attempt:`n$_"
    Write-Warning $mandatoryIssues
}


if( !(Test-Path -Path $outfile) )
{
    Write-Output "Output not found: $($outfile)"
    $stepsuccess = $FALSE
}
else
{

    $responsecontent = [IO.File]::ReadAllText($outfile)

    $startindex = $responsecontent.IndexOf( "<li>Mandatory<ul>");
    $endindex =$responsecontent.IndexOf( "<li>Recommended<ul>");
    $noissueindex = $responsecontent.IndexOf( "<li>Mandatory<ul></ul></li>");

    
    $stepsuccess = $FALSE
    $mandatoryIssues = ""

    # no mandatory issues
    if( $noissueindex -gt 0 )
    {
        $stepsuccess = $TRUE
    } 
    else
    {
        if( $startindex -gt 0 -Or $endindex -gt 0 )
        {
            $mandatoryIssues = $responsecontent.Substring( $startindex, $endindex-$startindex )
        }
        else
        {
            $mandatoryIssues = "Cannot find the right html tag to parse."
        }
    }
}

##### Write Json Result ######
$outcome = "failed"
if( (Get-Item -Path Env:AGENT_OS).Value -eq "Linux" )
{   
    $startdate = Get-Date -f "MM/dd/yyyy HH:mm:ss"
}
else
{
    $cstzone = [System.TimeZoneInfo]::FindSystemTimeZoneById("Central Standard Time")
    $csttime = [System.TimeZoneInfo]::ConvertTimeFromUtc((Get-Date).ToUniversalTime(), $cstzone)
    $startdate = Get-Date $csttime.AddHours(-1) -f "MM/dd/yyyy HH:mm:ss"
}
$project = (Get-Item env:"QPAPP").Value
$version = (Get-Item env:"QPAPPVERSION").Value
$attachment = $outfile.ToLower().Replace($ReportDirectory.ToLower(), ".`\" ).Replace("`\", "`\`\" )
$toolUsed = "Mongo Header Analyzer"
$description = "Mongo Header Analyzer $($TestUrl)"
$errorcontent = $mandatoryIssues
$buildId = (Get-Item env:"BUILD_BUILDID").Value
$buildNumber = (Get-Item env:"BUILD_BUILDNUMBER").Value

if( $stepsuccess -eq $FALSE )
{
    $outcome = "failed"
}
else
{
    $outcome = "passed"
}
	
$arr = @()
$att += [pscustomobject]@{
    "URI"=$attachment
}

$rootJson = [pscustomobject]@{
       id=$id;
       state="completed";
       description=$description;
       outcome=$outcome;
       errorMessage=$errorcontent;
       startDate=$startdate;
       attachments=$att;
       toolUsed=$toolUsed;
       qpTestType=$qptype;
       project=$project;
       version=$version;
       buildId=$buildId;
       buildNumber=$buildNumber;

       component=$component;
}

$rootJson | ConvertTo-Json | Out-File $jsonFileOutput
###### end of Json Result #######

if( $stepsuccess -eq $FALSE )
{
    Write-Output "Error(s) found: " $mandatoryIssues
    exit 0
}
else
{
    exit 0
}
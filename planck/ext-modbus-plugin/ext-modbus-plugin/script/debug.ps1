<#
.SYNOPSIS
debug support for plugin development
.DESCRIPTION
mock the native plugin as a local service like plugin to support debug

Note: please run this script again when your local manifest.json updated
#>
[CmdletBinding()]
param (
    [Parameter()]
    $plugin = "Slb.Planck.Modbus.Plugin",
    [Parameter()]
    $manifest = "$PSScriptRoot\..\src\Modbus.Plugin\manifest.json",
    [Parameter()]
    $apiName = 'Modbus',
    [Parameter()]
    # need to set explicitly, otherwise can not be found in swagger
    $apiPort = 12321,
    [Parameter()]
    [switch]
    $Force
)

## env checking
$identityServiceName = 'Slb.Planck.Core.Identity.Service'
$idService = gsv $identityServiceName -ErrorAction Ignore

if (${idService}?.Status -ne 'Running') {
    write-error "$identityServiceName is not running ($(${idService}?.Status)), please start DrillOps, then run this script again!"
    return
}

## remove pluign's local-service-like manifest from PluginRegistry
$des = "$env:PLANCK_CONFIG_DIR\PluginRegistry\$plugin.manifest"
if((test-path $des) -and !$Force) {
    Write-Notice "the manifest file already there: $des"
    start "$env:PLANCK_CONFIG_DIR\PluginRegistry"
    return
}

Stop-Service $identityServiceName
# if it's there we can not delete the plugin: can not delete local service-like plugin!
Remove-Item $des -ErrorAction SilentlyContinue
Start-Service $identityServiceName


## remove the installed plugin if installed
$plugins = curl -X POST "http://localhost/api/identity/Plugins/getPlugins" -H "accept: text/plain" -H "Content-Type: application/json" -d "{}"
$plugins = $plugins | ConvertFrom-Json
$pl = $plugins.plugins | ? Name -eq $plugin
if ($pl) {
    # "http://localhost/api/identity/Plugins/disablePlugin"
    Write-Warning "Delete the plugin: $plugin!"
    $resp = curl -X POST "http://localhost/api/identity/Plugins/deletePlugin" -H "accept: text/plain" -H "Content-Type: application/json" -d "{ \`"name\`": \`"$plugin\`"}"
    $resp = $resp | ConvertFrom-Json
    if ($resp.exceptionTypeName) {
        write-error "can not delete $plugin, fix and rerun this script"
        return
    }
}
else {
    Write-Host "$plugin is not installed, continue..."
}

## prepare .manifest from .json: remove 'entryPoint' and replave port ? to $apiPort
## save to the PluginRegistry folder
gsv $identityServiceName | spsv; gps $plugin -ErrorAction Ignore | spps -f
$manifestContent = gc -Raw $manifest | ConvertFrom-Json | select -ExcludeProperty entryPoint -Property *
$manifestContent.implements.$apiName = @($manifestContent.implements.$apiName | % {$_ -replace '\?', $apiPort})
$manifestContent | ConvertTo-Json -Depth 10 | set-content -Path $des -Force
gsv $identityServiceName | sasv

write-host 'done!' -ForegroundColor Blue
if(gcm code) {
    code $des
}

## another way not tried:
# install the plugin and then stop it for 3 times then the identity service will not try to start it.

#gsv Slb.Planck.Core.Identity.Service|spsv;gps Slb.Planck.Modbus.Plugin|spps -f
#do{
#    "waiting for debugger..."
#	sleep 2
#	$Plugin = gps Slb.Planck.Modbus.Plugin -ErrorAction Ignore
#}while(-not $Plugin)
#gsv Slb.Planck.Core.Identity.Service|sasv
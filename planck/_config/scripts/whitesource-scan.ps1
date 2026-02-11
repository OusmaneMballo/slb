$AgentToolsDirectory = $args[0]

# Use Visual Studio 2022 Enterprise for dotnet/NuGet tools
Import-Module "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\Common7\Tools\Microsoft.VisualStudio.DevShell.dll"
Enter-VsDevShell 51d89c1e

nuget locals all -clear
Write-Output "JAVA_HOME = $Env:JAVA_HOME"
& "$Env:JAVA_HOME\bin\java.exe" -server -Xmx8g -jar $AgentToolsDirectory\wss-unified-agent.jar -c _config/wss-unified-agent.config -d $Env:PLNKCI_COMPONENT -project $Env:PLNKCI_COMPONENT
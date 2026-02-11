function Setup-Steps{
    ipconfig

    New-Item -ItemType Directory -Force -Path _artifacts/packages
    New-Item -ItemType Directory -Force -Path _artifacts/logs

    git config --system core.longpaths true
      
    _config/tools.ps1 Setup-GlobalEnv $codeSigning
    _config/tools.ps1 Setup-Env
}


$codeSigning=$args[0]
Write-Host("codeSigning =", $codeSigning)

Setup-Steps $codeSigning
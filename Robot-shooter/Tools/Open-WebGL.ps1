$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$buildRoot = Join-Path $projectRoot 'Builds\WebGL'
if (!(Test-Path -LiteralPath (Join-Path $buildRoot 'index.html'))) {
    $buildRoot = Join-Path (Split-Path $projectRoot -Parent) 'docs'
}
if (!(Test-Path -LiteralPath (Join-Path $buildRoot 'index.html'))) {
    throw 'The WebGL build is missing. Build Robot Shooter/Build WebGL Review in Unity first.'
}
$previewUrl = 'http://127.0.0.1:8088/'
function Test-Preview {
    try { return (Invoke-WebRequest -Uri $previewUrl -UseBasicParsing -TimeoutSec 2).StatusCode -eq 200 }
    catch { return $false }
}
if (!(Test-Preview)) {
    # Use Windows PowerShell so the launcher also works without Node installed.
    $serverScript = Join-Path $PSScriptRoot 'serve-webgl.ps1'
    Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', ('"' + $serverScript + '"'), '-Root', ('"' + $buildRoot + '"'), '-Port', '8088') -WorkingDirectory $projectRoot -WindowStyle Hidden
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        Start-Sleep -Milliseconds 250
        if (Test-Preview) { break }
    }
    if (!(Test-Preview)) { throw 'The preview server could not start on port 8088. Check whether another application uses that port.' }
}
Start-Process $previewUrl
Write-Host "Game opened at $previewUrl"

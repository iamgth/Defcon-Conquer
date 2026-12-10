$ErrorActionPreference = "Stop"

$releaseApiUrl = "https://api.github.com/repos/iamgth/Defcon-Conquer/releases/latest"
$appPath = Join-Path $env:LOCALAPPDATA "Programs\Conquer\Conquer.exe"
$versionPath = Join-Path $env:LOCALAPPDATA "Conquer\installed-version.txt"
$installerPath = $null

try {
  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
  $headers = @{
    Accept = "application/vnd.github+json"
    "User-Agent" = "Conquer-Windows-Launcher"
  }
  $release = Invoke-RestMethod -Uri $releaseApiUrl -Headers $headers
  $latestVersion = $release.tag_name.TrimStart("v")
  $installer = $release.assets | Where-Object { $_.name -match "^Conquer-Setup-.+\.exe$" } | Select-Object -First 1
  if (-not $installer) {
    throw "The latest GitHub release does not contain a Windows installer."
  }

  $installedVersion = ""
  if ((Test-Path -LiteralPath $appPath) -and (Test-Path -LiteralPath $versionPath)) {
    $installedVersion = (Get-Content -LiteralPath $versionPath -Raw).Trim()
  }

  if (-not (Test-Path -LiteralPath $appPath) -or $installedVersion -ne $latestVersion) {
    $installerPath = Join-Path $env:TEMP $installer.name
    Write-Host "Downloading Conquer $latestVersion..."
    Invoke-WebRequest -Uri $installer.browser_download_url -OutFile $installerPath -UseBasicParsing

    $installerProcess = Start-Process -FilePath $installerPath -ArgumentList "/S" -PassThru -Wait
    if ($installerProcess.ExitCode -ne 0) {
      throw "The Conquer installer exited with code $($installerProcess.ExitCode)."
    }
  }

  if (-not (Test-Path -LiteralPath $appPath)) {
    throw "The installer finished, but Conquer.exe was not found at the expected location."
  }
  New-Item -ItemType Directory -Path (Split-Path -Parent $versionPath) -Force | Out-Null
  Set-Content -LiteralPath $versionPath -Value $latestVersion -Encoding ASCII
} catch {
  if (Test-Path -LiteralPath $appPath) {
    Write-Warning "Could not check or install the latest version: $($_.Exception.Message)"
    Write-Warning "Starting the installed version instead."
  } else {
    Write-Host "Could not download or install Conquer: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
  }
} finally {
  if ($installerPath -and (Test-Path -LiteralPath $installerPath)) {
    Remove-Item -LiteralPath $installerPath -Force -ErrorAction SilentlyContinue
  }
}

try {
  Start-Process -FilePath $appPath
} catch {
  Write-Host "Conquer is installed, but Windows could not open it: $($_.Exception.Message)" -ForegroundColor Red
  exit 1
}

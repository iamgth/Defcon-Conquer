$ErrorActionPreference = "Stop"

$releaseApiUrl = "https://api.github.com/repos/iamgth/Defcon-Conquer/releases/latest"
$appPath = Join-Path $env:LOCALAPPDATA "Programs\Conquer\Conquer.exe"
$versionPath = Join-Path $env:LOCALAPPDATA "Conquer\installed-version.txt"
$installerPath = $null

function Get-NormalizedVersion {
  param([string]$Value)

  if ([string]::IsNullOrWhiteSpace($Value)) {
    return ""
  }

  $match = [regex]::Match($Value, "(?<!\d)v?(\d+\.\d+\.\d+)")
  if ($match.Success) {
    return $match.Groups[1].Value
  }
  return ""
}

function Get-InstalledVersion {
  if (Test-Path -LiteralPath $appPath) {
    $fileVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo($appPath)
    foreach ($candidate in @($fileVersion.ProductVersion, $fileVersion.FileVersion)) {
      $normalized = Get-NormalizedVersion $candidate
      if ($normalized) {
        return $normalized
      }
    }
  }

  if (Test-Path -LiteralPath $versionPath) {
    return Get-NormalizedVersion (Get-Content -LiteralPath $versionPath -Raw)
  }
  return ""
}

try {
  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
  $headers = @{
    Accept = "application/vnd.github+json"
    "User-Agent" = "Conquer-Windows-Launcher"
  }
  $release = Invoke-RestMethod -Uri $releaseApiUrl -Headers $headers
  $latestVersion = Get-NormalizedVersion $release.tag_name
  if (-not $latestVersion) {
    throw "The latest GitHub release has an invalid version tag."
  }

  $installer = $release.assets | Where-Object { $_.name -match "^Conquer-Setup-.+\.exe$" } | Select-Object -First 1
  if (-not $installer) {
    throw "The latest GitHub release does not contain a Windows installer."
  }

  $installedVersion = Get-InstalledVersion

  if (-not (Test-Path -LiteralPath $appPath) -or $installedVersion -ne $latestVersion) {
    $installerPath = Join-Path $env:TEMP ("Conquer-Setup-{0}.exe" -f [guid]::NewGuid().ToString("N"))
    if ($installedVersion) {
      Write-Host "Updating Conquer from $installedVersion to $latestVersion..."
    } else {
      Write-Host "Installing Conquer $latestVersion..."
    }
    Invoke-WebRequest -Uri $installer.browser_download_url -OutFile $installerPath -UseBasicParsing

    $download = Get-Item -LiteralPath $installerPath
    if ($download.Length -lt 1 -or ($installer.size -and $download.Length -ne [long]$installer.size)) {
      throw "The downloaded installer is incomplete."
    }
    if ($installer.digest -match "^sha256:([0-9a-fA-F]{64})$") {
      $actualDigest = (Get-FileHash -LiteralPath $installerPath -Algorithm SHA256).Hash
      if ($actualDigest -ine $Matches[1]) {
        throw "The downloaded installer failed its SHA-256 integrity check."
      }
    }

    $installerProcess = Start-Process -FilePath $installerPath -ArgumentList "/S" -PassThru -Wait
    if ($installerProcess.ExitCode -ne 0) {
      throw "The Conquer installer exited with code $($installerProcess.ExitCode)."
    }
  }

  if (-not (Test-Path -LiteralPath $appPath)) {
    throw "The installer finished, but Conquer.exe was not found at the expected location."
  }
  $verifiedVersion = Get-InstalledVersion
  if ($verifiedVersion -and $verifiedVersion -ne $latestVersion) {
    throw "The installed version ($verifiedVersion) does not match the release ($latestVersion)."
  }
  New-Item -ItemType Directory -Path (Split-Path -Parent $versionPath) -Force | Out-Null
  Set-Content -LiteralPath $versionPath -Value $latestVersion -Encoding ASCII
  Write-Host "Conquer $latestVersion is ready."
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

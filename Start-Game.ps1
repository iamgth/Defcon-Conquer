$ErrorActionPreference = "Stop"

$repositoryZipUrl = "https://codeload.github.com/iamgth/Defcon-Conquer/zip/refs/heads/main"
$installRoot = Join-Path $env:LOCALAPPDATA "Conquer"
$zipPath = Join-Path $installRoot "latest.zip"
$stagingPath = Join-Path $installRoot "staging"
$nextPath = Join-Path $installRoot "game-next"
$gamePath = Join-Path $installRoot "game"
$backupPath = Join-Path $installRoot "game-previous"
$indexPath = Join-Path $gamePath "index.html"

try {
  New-Item -ItemType Directory -Path $installRoot -Force | Out-Null
  [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

  Write-Host "Downloading the latest Conquer game files from GitHub..."
  Invoke-WebRequest -Uri $repositoryZipUrl -OutFile $zipPath -UseBasicParsing

  if (Test-Path -LiteralPath $stagingPath) {
    Remove-Item -LiteralPath $stagingPath -Recurse -Force
  }
  New-Item -ItemType Directory -Path $stagingPath -Force | Out-Null
  Expand-Archive -LiteralPath $zipPath -DestinationPath $stagingPath -Force

  $sourceDirectory = Get-ChildItem -LiteralPath $stagingPath -Directory | Select-Object -First 1
  if (-not $sourceDirectory -or -not (Test-Path -LiteralPath (Join-Path $sourceDirectory.FullName "index.html"))) {
    throw "The downloaded archive did not contain the game entry point."
  }

  if (Test-Path -LiteralPath $nextPath) {
    Remove-Item -LiteralPath $nextPath -Recurse -Force
  }
  New-Item -ItemType Directory -Path $nextPath -Force | Out-Null
  Get-ChildItem -LiteralPath $sourceDirectory.FullName | Copy-Item -Destination $nextPath -Recurse -Force | Out-Null

  if (Test-Path -LiteralPath $backupPath) {
    Remove-Item -LiteralPath $backupPath -Recurse -Force
  }
  if (Test-Path -LiteralPath $gamePath) {
    Move-Item -LiteralPath $gamePath -Destination $backupPath
  }
  try {
    Move-Item -LiteralPath $nextPath -Destination $gamePath
  } catch {
    if ((Test-Path -LiteralPath $backupPath) -and -not (Test-Path -LiteralPath $gamePath)) {
      Move-Item -LiteralPath $backupPath -Destination $gamePath
    }
    throw
  }
  if (Test-Path -LiteralPath $backupPath) {
    Remove-Item -LiteralPath $backupPath -Recurse -Force
  }

  Write-Host "Game files are up to date."
} catch {
  if (-not (Test-Path -LiteralPath $indexPath)) {
    Write-Host "Could not download or install Conquer: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
  }
  Write-Warning "Update failed: $($_.Exception.Message)"
  Write-Warning "Starting the last downloaded version instead."
} finally {
  if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force -ErrorAction SilentlyContinue
  }
  if (Test-Path -LiteralPath $stagingPath) {
    Remove-Item -LiteralPath $stagingPath -Recurse -Force -ErrorAction SilentlyContinue
  }
  if (Test-Path -LiteralPath $nextPath) {
    Remove-Item -LiteralPath $nextPath -Recurse -Force -ErrorAction SilentlyContinue
  }
}

try {
  Start-Process -FilePath $indexPath
} catch {
  Write-Host "Conquer files are installed, but the browser could not be opened: $($_.Exception.Message)" -ForegroundColor Red
  exit 1
}

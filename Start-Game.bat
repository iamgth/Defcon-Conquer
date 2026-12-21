@echo off
setlocal
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference = 'Stop'; [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12; $path = Join-Path $env:LOCALAPPDATA 'Conquer-Launcher.ps1'; $temp = Join-Path $env:LOCALAPPDATA ('Conquer-Launcher.' + [guid]::NewGuid().ToString('N') + '.tmp'); try { Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/iamgth/Defcon-Conquer/main/Start-Game.ps1' -OutFile $temp -UseBasicParsing; if ((Get-Item -LiteralPath $temp).Length -lt 1) { throw 'The launcher download is empty.' }; Move-Item -LiteralPath $temp -Destination $path -Force } finally { if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp -Force -ErrorAction SilentlyContinue } }"
if errorlevel 1 (
  if not exist "%LOCALAPPDATA%\Conquer-Launcher.ps1" (
    echo Could not download the Conquer launcher from GitHub.
    pause
    exit /b 1
  )
  echo Could not refresh the launcher. Using the cached launcher.
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%LOCALAPPDATA%\Conquer-Launcher.ps1"
if errorlevel 1 (
  echo.
  echo Conquer could not start. See the error above.
  pause
  exit /b 1
)
endlocal

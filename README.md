# Conquer

A Windows grand-strategy game spanning pre-colonial history, World War I,
World War II, and the modern world. The game opens in its own desktop app
window; it does not need a browser.

## Unity project

An optional full-screen Unity prototype is in `unity-project/`. See
[`unity-project/README.md`](unity-project/README.md) for setup instructions.

## Run

### Windows app

Download and run the latest `Conquer-Setup` installer from
[GitHub Releases](https://github.com/iamgth/Defcon-Conquer/releases). The game
opens in its own Windows app window and runs offline after installation.

To check for updates automatically, download `Start-Game.bat` from the
repository and double-click it. It installs the latest release, then starts
Conquer. The launcher checks the installed app's version, downloads and
validates a newer installer when available, and preserves the previous launcher
if its own update fails. If GitHub cannot be reached, it starts the installed
version.

### Build from source

Install Node.js 22 or newer, then run `npm ci`, `npm start` to launch the app,
or `npm run build:windows` to create a Windows installer in `dist/`.

Choose an era, search/filter its nation roster, and select a starting nation.
The modern roster includes all 195 UN member and observer states; earlier eras
have a curated starter roster.

Launching a campaign opens a full-screen, pannable and zoomable strategy map
with an era-specific palette, strategic routes, country inspection, a campaign
clock, and a campaign log. The pre-colonial, World War I, World War II, and
modern views have distinct thematic overlays; map colors and routes are
original schematic designs on present-day country outlines, not accurate
historical borders.

Manage an abstract treasury with tax policies and regional construction
projects for civilian industry, military industry, and infrastructure. Choose
between three strategic development regions for your country; these are
gameplay slots, not historic province boundaries. Declare war on another
playable nation to pay a mobilization cost and daily upkeep. War declarations
are recorded and shown on the map, but battles, territory changes, and peace
negotiations are not implemented. Economy values are generated for gameplay
and are not historical statistics.

Map boundaries are from [Natural Earth](https://www.naturalearthdata.com/),
public-domain data. Open `index.html` directly; no server or build step is
required.
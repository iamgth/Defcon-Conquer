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

The app also has a **Check updates** button. It checks the latest GitHub release
and opens the matching installer download when a newer version is available.

### Build from source

Install Node.js 22 or newer, then run `npm ci`, `npm start` to launch the app,
or `npm run build:windows` to create a Windows installer in `dist/`.

Choose an era, search/filter its nation roster, and select a starting nation.
The modern roster includes all 195 UN member and observer states; earlier eras
have a curated starter roster.

Launching a campaign opens a pannable and zoomable strategy map that can expand
to fill the app window. Map views include normal, era alliances/regions,
generated economy comparisons, and military status. The pre-colonial, World
War I, World War II, and modern views have distinct thematic overlays; borders
still use present-day country outlines, not historical borders or provinces.

Manage the treasury through taxes, factory upkeep, and daily food, steel, and
oil production and trade. Build civilian and military factories, infrastructure,
farms, or mines in one of five selectable strategic regions; regions have
building-slot limits, local output, and infrastructure-based construction
speeds. These generated gameplay regions are not historical province
boundaries or economic statistics. Declare war on another
playable nation to pay a mobilization cost and daily upkeep. War declarations
are recorded and shown on the map, but battles, territory changes, and peace
negotiations are not implemented. Economy values are generated for gameplay
and are not historical statistics.

Map boundaries are from [Natural Earth](https://www.naturalearthdata.com/),
public-domain data. Economy map colors are abstract generated indices, not
historical statistics. Open `index.html` directly; no server or build step is
required.
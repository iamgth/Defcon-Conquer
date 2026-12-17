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
Conquer; if an update cannot be reached, it starts the installed version.

### Build from source

Install Node.js 22 or newer, then run `npm ci`, `npm start` to launch the app,
or `npm run build:windows` to create a Windows installer in `dist/`.

Choose an era, search/filter its nation roster, and select a starting nation.
The modern roster includes all 195 UN member and observer states; earlier eras
have a curated starter roster.

Launching a campaign opens a full-screen, pannable and zoomable world map with
country inspection, a campaign clock, and a campaign log. Manage an abstract
treasury with tax policies and construction projects for civilian industry,
military industry, and infrastructure. Economy values are generated for
gameplay and are not historical statistics. Borders use present-day countries
in every era; province maps, warfare, and diplomacy are not implemented yet.
Recruit era-specific army units, train them on the campaign timeline, and
deploy or recall the national army across the world map. Army size and upkeep
are abstract gameplay values and do not represent real military forces.

Map boundaries are from [Natural Earth](https://www.naturalearthdata.com/),
public-domain data. Open `index.html` directly; no server or build step is
required.
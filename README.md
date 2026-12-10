# Conquer

A browser-based prototype for a grand-strategy game spanning pre-colonial
history, World War I, World War II, and the modern world.

## Unity project

An optional full-screen Unity prototype is in `unity-project/`. See
[`unity-project/README.md`](unity-project/README.md) for setup instructions.

## Run

### Windows launcher

Download `Start-Game.bat` from the repository and double-click it. The launcher
fetches its PowerShell helper and the latest game files from the `main` branch,
installs them under `%LOCALAPPDATA%\Conquer\game`, and opens the game in your
default browser. An internet connection is needed to download updates. If an
update fails, it will start the last downloaded version when available.

### Run from the source

Open `index.html` in a modern web browser. No install or build step is needed.

Choose an era, search/filter its nation roster, and select a starting nation.
The modern roster includes all 195 UN member and observer states; earlier eras
have a curated starter roster.

Launching a campaign opens a full-screen, pannable and zoomable world map with
country inspection, a campaign clock, and a campaign log. Manage an abstract
treasury with tax policies and construction projects for civilian industry,
military industry, and infrastructure. Economy values are generated for
gameplay and are not historical statistics. Borders use present-day countries
in every era; province maps, warfare, and diplomacy are not implemented yet.

Map boundaries are from [Natural Earth](https://www.naturalearthdata.com/),
public-domain data. Open `index.html` directly; no server or build step is
required.
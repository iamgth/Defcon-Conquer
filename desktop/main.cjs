const path = require("node:path");
const { pathToFileURL } = require("node:url");
const { app, BrowserWindow, ipcMain, Menu, shell } = require("electron");

const releaseApiUrl = "https://api.github.com/repos/iamgth/Defcon-Conquer/releases/latest";

function compareVersions(left, right) {
  const leftParts = left.split(".").map(Number);
  const rightParts = right.split(".").map(Number);
  for (let index = 0; index < 3; index += 1) {
    if (leftParts[index] !== rightParts[index]) {
      return leftParts[index] > rightParts[index] ? 1 : -1;
    }
  }
  return 0;
}

ipcMain.handle("updates:check", async () => {
  const response = await fetch(releaseApiUrl, {
    headers: {
      Accept: "application/vnd.github+json",
      "User-Agent": "Conquer-Windows-App"
    },
    signal: AbortSignal.timeout(15000)
  });
  if (!response.ok) {
    throw new Error(`GitHub returned HTTP ${response.status} while checking for updates.`);
  }

  const release = await response.json();
  const versionMatch = /^v?(\d+\.\d+\.\d+)$/.exec(release.tag_name || "");
  const releaseUrl = release.html_url;
  if (!versionMatch || !/^https:\/\/github\.com\/iamgth\/Defcon-Conquer\/releases\/tag\/v?\d+\.\d+\.\d+$/.test(releaseUrl || "")) {
    throw new Error("The latest release information is invalid.");
  }

  const latestVersion = versionMatch[1];
  const currentVersion = app.getVersion();
  const installer = (release.assets || []).find((asset) => /^Conquer-Setup-.+\.exe$/.test(asset.name || ""));
  return {
    currentVersion,
    latestVersion,
    updateAvailable: compareVersions(latestVersion, currentVersion) > 0,
    releaseUrl,
    installerUrl: installer && /^https:\/\/github\.com\/iamgth\/Defcon-Conquer\/releases\/download\//.test(installer.browser_download_url || "")
      ? installer.browser_download_url
      : null
  };
});

function openExternalLink(url) {
  if (url.startsWith("https://")) {
    void shell.openExternal(url);
  }
}

function createWindow() {
  const gameUrl = pathToFileURL(path.resolve(__dirname, "..", "index.html")).href;
  const window = new BrowserWindow({
    width: 1440,
    height: 900,
    minWidth: 760,
    minHeight: 520,
    show: false,
    backgroundColor: "#101821",
    autoHideMenuBar: true,
    webPreferences: {
      contextIsolation: true,
      nodeIntegration: false,
      sandbox: true,
      preload: path.join(__dirname, "preload.cjs")
    }
  });

  window.webContents.setWindowOpenHandler(({ url }) => {
    openExternalLink(url);
    return { action: "deny" };
  });
  window.webContents.on("will-navigate", (event, url) => {
    if (url === gameUrl) return;
    event.preventDefault();
    openExternalLink(url);
  });

  Menu.setApplicationMenu(null);
  window.once("ready-to-show", () => {
    window.maximize();
    window.show();
  });
  window.loadURL(gameUrl).catch((error) => {
    console.error("Could not load the game window:", error);
    app.quit();
  });
}

app.whenReady().then(createWindow).catch((error) => {
  console.error("Could not start Conquer:", error);
  app.exit(1);
});

app.on("activate", () => {
  if (BrowserWindow.getAllWindows().length === 0) createWindow();
});

app.on("window-all-closed", () => {
  if (process.platform !== "darwin") app.quit();
});

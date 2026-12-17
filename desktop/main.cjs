const path = require("node:path");
const { pathToFileURL } = require("node:url");
const { app, BrowserWindow, Menu, shell } = require("electron");

function openExternalLink(url) {
  if (url.startsWith("https://")) {
    void shell.openExternal(url);
  }
}

function createWindow() {
  const gameUrl = pathToFileURL(path.resolve(__dirname, "..", "index.html")).href;
  console.log(`Starting Conquer from ${gameUrl}`);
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
      sandbox: true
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
    console.log("Conquer window is ready");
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

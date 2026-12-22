const { contextBridge, ipcRenderer } = require("electron");

contextBridge.exposeInMainWorld("conquerDesktop", Object.freeze({
  checkForUpdates: () => ipcRenderer.invoke("updates:check")
}));

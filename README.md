# PowerControl for MediaPortal 1.39

Sleep, hibernate, shutdown, restart, log off or lock the computer.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\PowerControl.dll` to `<MediaPortal>\plugins\windows\PowerControl.dll`.
3. Use a skin that provides `PowerControl.xml` (the maintained MediaPortal 1.39
   skins do); the MPE1 installs only the plugin DLL.
4. Enable **PowerControl** in the MediaPortal plugins list.

## Keys

- `OK`: confirm and execute the selected action
- `BACK`: leave the window

## Skins

See `SKINNING.md` for control IDs. The window layout is maintained by the
skin projects; the plugin package ships no skin files.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (PowerControl, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![PowerControl - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![PowerControl - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![PowerControl - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![PowerControl - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |

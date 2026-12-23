# PowerControl for MediaPortal 1.39

Sleep, hibernate, shutdown, restart, log off or lock the computer.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\PowerControl.dll` to `<MediaPortal>\plugins\windows\PowerControl.dll`.
3. The MPE1 installs skin files for Backdrop, Titan and Apollo, per-skin
   layouts for all 26 selectable 1.39 skins, and a generic fallback for every
   other installed skin.
4. Enable **PowerControl** in the MediaPortal plugins list.

## Keys

- `OK`: confirm and execute the selected action
- `BACK`: leave the window

## Skins

See `SKINNING.md` for control IDs. The generic fallback uses bundled panel/focus
PNGs and `font12`, so the plugin also runs on skins without a dedicated layout.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.

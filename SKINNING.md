# Skinning PowerControl

The plugin loads `GUIGraphicsContext.Skin + "\PowerControl.xml"`.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`.

The generic fallback uses `font12`; missing fonts fall back to MediaPortal's
debug font. Bundled assets: `PowerControl_panel.png` and `PowerControl_focus.png`.

## Window ID

`3361`

## Controls

- `3` `listcontrol` – power actions
- `4` `label` – header
- `5` `label` – status

## Customising

Copy `Skins\Generic\PowerControl.xml` to the skin folder, adjust positions/fonts/textures,
and keep the control IDs and types unchanged.

# Skinning PowerControl

The plugin loads `GUIGraphicsContext.Skin + "\PowerControl.xml"`.

## Installation strategy

The plugin package ships only the plugin DLL and no `%Skin%` files. The
`PowerControl.xml` layouts are maintained by the skin projects; Titan,
DefaultWideHD, Backdrop, Apollo and the other maintained MediaPortal 1.39 skins
carry a layout.

Maintained layouts reference `PowerControl_panel.png` and
`PowerControl_focus.png` and use `font12`.

## Window ID

`3361`

## Controls

- `3` `listcontrol` – power actions
- `4` `label` – header
- `5` `label` – status

## Customising

Start from the `PowerControl.xml` of a maintained skin project (or write a
layout that follows the control contract above), adjust positions, fonts and
textures, and keep the control IDs and types unchanged.

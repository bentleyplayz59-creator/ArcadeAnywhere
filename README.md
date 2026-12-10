# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

On the vanilla inventory/player page, it injects a **Play Arcade** clickable component into the page's clickable-component list when the menu opens. SMAPI's `MenuChanged`, `RenderedActiveMenu`, and `ButtonPressed` events handle component setup, drawing, and activation. This uses no Harmony patches and does not involve the Settings or Options pages.

Selecting **Play Arcade** opens a separate launcher with both vanilla arcade games:

- **Junimo Kart** (Progress Mode)
- **Journey of the Prairie King**

The button is registered with the inventory page's clickable components for native component navigation, including gamepad snapping.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later

## Build and artifact layout

GitHub Actions builds the DLL from checked-in source using .NET 6 and the SMAPI ModBuildConfig package.

The workflow stages the installable folder at `_artifact/ArcadeAnywhere/` and uploads the `_artifact/` directory directly with `actions/upload-artifact`. It does not create a ZIP manually and does not upload the bare mod folder. The resulting artifact must contain exactly one top-level `ArcadeAnywhere/` folder with `manifest.json` and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

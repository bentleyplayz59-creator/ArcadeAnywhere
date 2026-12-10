# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

It adds one **Arcade Anywhere** entry to the in-game pause menu. Selecting it opens a separate launcher page with both vanilla arcade games:

- **Junimo Kart** (Progress Mode)
- **Journey of the Prairie King**

## Menu integration

- If **Better Game Menu** is installed and its API is available, Arcade Anywhere registers a top-level tab through the public `RegisterTab` API.
- Otherwise, Arcade Anywhere draws its button over the existing vanilla `GameMenu` using SMAPI's `RenderedActiveMenu` event.
- The vanilla button uses SMAPI's `CursorMoved` and `ButtonPressed` input events and suppresses the click when selected. It does not replace the vanilla pause menu, patch game methods, or use Harmony.
- Better Game Menu is optional. Its DLL is not bundled or hard-referenced.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later
- Better Game Menu is optional.

## Build and artifact layout

GitHub Actions builds the DLL from checked-in source using .NET 6 and the SMAPI ModBuildConfig package.

The workflow stages the installable folder at `_artifact/ArcadeAnywhere/` and uploads the `_artifact/` directory directly with `actions/upload-artifact`. It does not create a ZIP manually and does not upload the bare mod folder. The resulting artifact must contain exactly one top-level `ArcadeAnywhere/` folder with `manifest.json` and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

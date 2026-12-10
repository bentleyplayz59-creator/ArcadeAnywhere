# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

It adds one **Arcade Anywhere** button to the main in-game pause menu. Selecting it opens a separate launcher page with both vanilla arcade games:

- **Junimo Kart**
- **Journey of the Prairie King**

## Menu behavior

- With **Better Game Menu** installed, Arcade Anywhere registers as a top-level tab through its public API.
- Without Better Game Menu, a Harmony patch adds an Arcade Anywhere button to the vanilla pause-menu tab row. It is not placed inside the Options page.
- Selecting Arcade Anywhere opens a dedicated submenu containing both arcade machines.
- Each game launches its existing vanilla minigame implementation.
- Better Game Menu is optional. Its DLL is not bundled or hard-referenced.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later
- Better Game Menu is optional and is not supported on Android; Android uses the vanilla pause-menu button.

## Build

The GitHub Actions workflow builds the DLL from source with .NET 6 and the SMAPI ModBuildConfig package. The installable artifact contains exactly one top-level ArcadeAnywhere folder with manifest.json and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

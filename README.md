# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

It adds a **Play Junimo Kart** launcher to the active game-menu system automatically:

- If **Better Game Menu** is installed, loaded, and its API is available, Arcade Anywhere registers its own tab there.
- Otherwise, it adds the launcher to the vanilla Options page.
- The vanilla launcher is disabled when the Better Game Menu tab is registered, preventing duplicate buttons.
- Better Game Menu is optional. Arcade Anywhere does not require its DLL and does not change the normal vanilla menu when Better Game Menu is unavailable.
- The Better Game Menu integration uses its public API; the launcher page is created by Better Game Menu as needed.

## Features

- Launches the vanilla Junimo Kart minigame in Progress mode.
- Uses Stardew Valley's existing minigame implementation.
- Automatically chooses Better Game Menu or the vanilla Options page without player configuration.
- Standalone C# SMAPI DLL; Content Patcher is not required.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later
- Better Game Menu is optional and is not supported on Android; Android players use the vanilla Options page.

## Build

The GitHub Actions workflow builds the DLL from source with .NET 6 and the SMAPI ModBuildConfig package. The installable artifact contains exactly one top-level `ArcadeAnywhere` folder with `manifest.json` and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

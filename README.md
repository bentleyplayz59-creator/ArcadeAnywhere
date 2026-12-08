# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

It adds a **Play Junimo Kart** button to Stardew Valley's vanilla Options page. Open the pause menu, select Options, and launch Junimo Kart without travelling to the Stardrop Saloon.

## Current features

- Launches the vanilla Junimo Kart minigame in Progress mode.
- Uses the existing game minigame implementation rather than recreating the arcade game.
- Injects the launcher into each newly-created vanilla Options page only once.
- Standalone C# SMAPI DLL; Content Patcher is not required.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later

## Build

The GitHub Actions workflow builds the DLL from source with .NET 6 and the SMAPI ModBuildConfig package. The installable artifact contains exactly one top-level ArcadeAnywhere folder with manifest.json and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

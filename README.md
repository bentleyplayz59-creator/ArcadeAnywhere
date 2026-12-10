# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by Bentley Playz.

It adds one **Arcade Anywhere** entry to the in-game pause menu. Selecting it opens a separate launcher page with both vanilla arcade games:

- **Junimo Kart**
- **Journey of the Prairie King**

## Menu integration

- If **Better Game Menu** is installed and its API is available, Arcade Anywhere registers a top-level tab through the public `RegisterTab` API.
- Otherwise, Arcade Anywhere detects the vanilla `GameMenu` and replaces that instance with a compatible subclass that adds an Arcade Anywhere button to the existing top-level tab row.
- The vanilla integration uses SMAPI's update event and normal menu inheritance. It does not use Harmony or patch game methods.
- Better Game Menu is optional. Its DLL is not bundled or hard-referenced.

## Requirements

- Stardew Valley 1.6
- SMAPI 4.1.10 or later
- Better Game Menu is optional.

## Build

The GitHub Actions workflow builds the DLL from source with .NET 6 and the SMAPI ModBuildConfig package. The installable artifact contains exactly one top-level `ArcadeAnywhere` folder with `manifest.json` and the compiled DLL inside.

## Project

- Repository: https://github.com/bentleyplayz59-creator/ArcadeAnywhere
- Mod ID: BentleyPlayz.ArcadeAnywhere
- DLL: BentleyPlayz.ArcadeAnywhere.dll

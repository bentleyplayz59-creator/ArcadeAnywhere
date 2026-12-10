# Arcade Anywhere

**Arcade Anywhere** is a standalone SMAPI mod by **Bentley Playz** that puts a dedicated **ARCADE** button directly on Stardew Valley's vanilla inventory page. Select it to open a simple launcher for both of the game's original arcade minigames.

> **An original approach:** To the author's knowledge, Arcade Anywhere is the first Stardew Valley mod to add a dedicated arcade launcher button to the vanilla inventory page and provide one place to launch both built-in arcade games. This is an author-reported first-of-its-kind claim, not an independently verified exhaustive comparison of every published mod.

## Features

- Adds a clearly labeled **ARCADE** button to the vanilla inventory/player page.
- Opens a separate **PLAY ARCADE** launcher.
- Launches both vanilla arcade games:
  - **Junimo Kart** — Progress Mode.
  - **Journey of the Prairie King**.
- Uses responsive button sizing so the game names fit on narrower screens.
- Supports mouse/touch interaction and controller navigation for the inventory button.
- Uses SMAPI events and clickable components; it does not use Harmony patches.
- Does not replace the vanilla Options or Settings menu.

## Requirements

- Stardew Valley 1.6 or later.
- SMAPI 4.1.10 or later.

Arcade Anywhere is standalone. You do not need another menu mod to use it.

## Installation

1. Install Stardew Valley 1.6+ and SMAPI 4.1.10+.
2. Download the **Arcade Anywhere** release archive.
3. Extract the archive.
4. Place the resulting `ArcadeAnywhere` folder into your Stardew Valley `Mods` folder.
5. Confirm that `manifest.json` and `BentleyPlayz.ArcadeAnywhere.dll` are directly inside the `ArcadeAnywhere` folder.
6. Launch the game through SMAPI.

Your installed folder should look like this:

```text
Stardew Valley/
└── Mods/
    └── ArcadeAnywhere/
        ├── manifest.json
        └── BentleyPlayz.ArcadeAnywhere.dll
```

Do not place the ZIP itself in `Mods`, and do not put the DLL loose in the `Mods` directory.

### Android

On Android, install the extracted `ArcadeAnywhere` folder in the SMAPI Mods directory used by your Stardew Valley installation. The folder must have the same structure shown above.

## How to use

1. Load a save file.
2. Open the regular in-game menu and select the **inventory/player** tab.
3. Find the purple **ARCADE** button near the inventory controls.
4. Select **ARCADE** to open the game launcher.
5. Choose **Junimo Kart** or **Journey of the Prairie King**.

The arcade games are part of Stardew Valley itself; this mod provides a convenient launcher for them.

## Compatibility

- **Better Game Menu** — listed as a known compatible optional menu mod. It is not a requirement; Arcade Anywhere adds its own button to the vanilla inventory page and does not need Better Game Menu to function.
- **Harmony** — not required.
- Other mods that heavily alter the vanilla inventory page may affect where custom inventory controls appear.

If you encounter a conflict, include your SMAPI log when reporting it.

## Troubleshooting

- **The ARCADE button is missing:** Check that the mod folder is directly inside `Mods`, that both required files are present, and that SMAPI loaded the mod successfully.
- **The button appears but does not open the launcher:** Update to the latest release and attach a SMAPI log to a bug report. Include your platform and input method (mouse, touch, or controller).
- **A game does not launch:** Load a save first. The mod does not launch an arcade minigame while another minigame or an in-game event is active.

## For players and contributors

- **Mod ID:** `BentleyPlayz.ArcadeAnywhere`
- **Author:** Bentley Playz
- **Current project version:** 1.2.7
- **Source code:** https://github.com/bentleyplayz59-creator/ArcadeAnywhere

Bug reports and compatibility feedback are welcome. Please include your SMAPI log and the version of Stardew Valley and SMAPI you're using.

## Build and packaging

GitHub Actions builds the mod from source using .NET 6 and the SMAPI ModBuildConfig package.

The workflow stages the installable mod at `_artifact/ArcadeAnywhere/` and uploads the staging directory. The downloaded artifact should contain one top-level `ArcadeAnywhere/` folder with `manifest.json` and the compiled DLL inside. The workflow does not manually ZIP the folder, avoiding an extra nested archive layer.

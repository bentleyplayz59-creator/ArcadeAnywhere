# 🕹️ Arcade Anywhere

<p align="center">
  <img src="https://img.shields.io/badge/STARDEW%20VALLEY-ARCADE%20EXPANSION-8B5CF6?style=for-the-badge&logo=leaflet&logoColor=white" alt="Stardew Valley Arcade Anywhere" />
  <img src="https://img.shields.io/badge/SMAPI-Mod-2EA44F?style=for-the-badge" alt="SMAPI mod" />
  <img src="https://img.shields.io/badge/Version-1.2.7-2563EB?style=for-the-badge" alt="Version 1.2.7" />
</p>

<p align="center">
  <a href="https://nightly.link/bentleyplayz59-creator/ArcadeAnywhere/workflows/build/main/ArcadeAnywhere.zip"><img src="https://img.shields.io/badge/DOWNLOAD-Latest%20Build-16A34A?style=for-the-badge&logo=githubactions" alt="Download latest successful build artifact" /></a>
  <strong>Two classic arcade games. One convenient launcher. Right inside your inventory.</strong>
</p>

<p align="center">
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere/releases/latest">
    <img src="https://img.shields.io/badge/⬇%20DOWNLOAD%20ARCADE%20ANYWHERE-GET%20THE%20LATEST%20RELEASE-7C3AED?style=for-the-badge&logo=github&logoColor=white" alt="Download Arcade Anywhere from GitHub Releases" />
  </a>
</p>

<p align="center">
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere/releases">📦 All releases</a>
  &nbsp;•&nbsp;
  <a href="https://discord.gg/g88sJZpdq9">💬 Discord Support Server</a>
  &nbsp;•&nbsp;
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere/issues">🐛 Report a bug</a>
  &nbsp;•&nbsp;
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere">💻 Source code</a>
</p>

---

## ✨ What is Arcade Anywhere?

**Arcade Anywhere** is a standalone SMAPI mod by **Bentley Playz** that adds a dedicated purple **ARCADE** button directly to Stardew Valley's vanilla inventory/player page.

Select the button to open a simple launcher for both of the game's original arcade minigames. No need to walk over to the saloon arcade machines first.

> 🏆 **A distinctive first:** A review of publicly indexed Stardew Valley mods found no earlier mod matching this exact combination: a dedicated launcher button on the vanilla inventory/player page that opens both built-in arcade minigames. Other mods offer access to both games through different interfaces—for example, [Stardew Games Menu](https://www.nexusmods.com/stardewvalley/mods/41623) adds a button to the **title menu**, while [Meanwhile](https://www.nexusmods.com/stardewvalley/mods/53290) adds game buttons to the **multiplayer waiting screen**. Arcade Anywhere's distinction is bringing that two-game launcher directly into the in-game inventory page. This claim is based on the public mod listings reviewed, not a guarantee that no obscure, unpublished, or unindexed project exists.

## 🎮 The arcade lineup

| Game | What you can launch |
| --- | --- |
| 🐾 **Junimo Kart** | Junimo Kart in Progress Mode |
| 🤠 **Journey of the Prairie King** | The classic Prairie King arcade game |

## 🌟 Features

- 🟣 Adds a clearly labeled **ARCADE** button to the vanilla inventory/player page.
- 🕹️ Opens a dedicated **PLAY ARCADE** launcher.
- 🎯 Provides access to both built-in arcade games.
- 📱 Supports mouse and touch interaction.
- 🎮 Supports controller navigation for the inventory button.
- ↔️ Resizes launcher buttons so game names fit narrower screens.
- 🧩 Uses SMAPI events and clickable components; **Harmony patches are not used**.
- 🪶 Does not replace the vanilla Options or Settings menu.

## 📥 Download

**Get the mod from the repository's GitHub Releases tab.** The latest version is always available here:

<p align="center">
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere/releases/latest">
    <img src="https://img.shields.io/badge/OPEN%20LATEST%20RELEASE-DOWNLOAD%20ZIP-16A34A?style=for-the-badge&logo=github&logoColor=white" alt="Open latest release and download ZIP" />
  </a>
</p>

1. Open the [Releases page](https://github.com/bentleyplayz59-creator/ArcadeAnywhere/releases).
2. Select the latest version.
3. Under **Assets**, download `ArcadeAnywhere-x.x.x.zip`.
4. Extract the ZIP. It contains an `ArcadeAnywhere` folder.
5. Place that folder directly inside your Stardew Valley `Mods` folder.
6. Start the game through SMAPI.

### 📂 Correct folder structure

After extracting, make sure the files look like this:

```text
Stardew Valley/
└── Mods/
    └── ArcadeAnywhere/
        ├── manifest.json
        └── BentleyPlayz.ArcadeAnywhere.dll
```

Do not put the ZIP itself in `Mods`, and do not place the DLL loose in the `Mods` directory.

### 📱 Android installation

On Android, extract the downloaded ZIP and copy the complete `ArcadeAnywhere` folder into the SMAPI Mods directory used by your Stardew Valley installation. Keep the folder structure shown above.

## 🕹️ How to play

1. Load your save.
2. Open the regular in-game menu and select the **inventory/player** tab.
3. Find the purple **ARCADE** button near the inventory controls.
4. Select **ARCADE** to open the launcher.
5. Choose **Junimo Kart** or **Journey of the Prairie King**.

The arcade games are included in Stardew Valley itself. This mod provides a convenient launcher for them.

## 🧩 Compatibility

| Mod / component | Status |
| --- | --- |
| **SMAPI** | Required |
| **Better Game Menu** | Known compatible optional mod; not required |
| **Harmony** | Not required |
| Other inventory-menu mods | May affect custom button placement |

Arcade Anywhere adds its own button to the vanilla inventory page. It does not depend on Better Game Menu.

## 🔧 Troubleshooting

- **ARCADE button is missing:** Check that the `ArcadeAnywhere` folder is directly inside `Mods`, both required files are present, and SMAPI loaded the mod.
- **The launcher does not open:** Install the latest release and include your SMAPI log when reporting the issue.
- **A game does not launch:** Load a save first and make sure another minigame or in-game event is not already active.

Need help with installation or gameplay? Join the [Arcade Anywhere Discord Support Server](https://discord.gg/g88sJZpdq9). You can also report a problem here with your platform, Stardew Valley version, SMAPI version, and [SMAPI log](https://smapi.io/log).

## 📋 Project information

| Detail | Value |
| --- | --- |
| **Mod name** | Arcade Anywhere |
| **Mod ID** | `BentleyPlayz.ArcadeAnywhere` |
| **Author** | Bentley Playz |
| **Current version** | `1.2.7` |
| **Game requirement** | Stardew Valley 1.6+ |
| **Mod loader** | SMAPI 4.1.10+ |
| **License** | See repository files |

## 🛠️ Build and packaging

GitHub Actions builds the mod from source using .NET 6 and the SMAPI ModBuildConfig package. Version tags (`v*`) automatically publish a GitHub Release.

The release ZIP is packaged with exactly one top-level `ArcadeAnywhere/` folder containing `manifest.json` and the compiled DLL.

---

<p align="center">
  <strong>Made for the Stardew Valley community by Bentley Playz 💜</strong>
  <br />
  <a href="https://github.com/bentleyplayz59-creator/ArcadeAnywhere/releases/latest">⬇ Download the latest version</a>
</p>

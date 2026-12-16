# RedLife AdvancedDiagnostics 0.2.5 — preview

[Русский](README.md) · [Ready-to-install mod: Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases) · [Installation](docs/INSTALL.md) · [Known issues](docs/KNOWN-ISSUES.md)

Standalone vehicle diagnostics plugin. Ctrl+F7 opens a simple scrollable list of detected problems; Ctrl+F8 switches RU/EN, Ctrl+F12 rescans and Ctrl+End writes a detailed local JSON report. It reads native VehicleCondition, fasteners, MechanicCar.Snapshot and body damage. Empty slots and unknown values are omitted from the problem list.

![Vehicle diagnostics in game](docs/diagnostics-in-game.png)

The plugin never repairs or modifies a vehicle.

## Installation (Windows, step by step)

**BepInEx, Unity libraries and the actual mod are separate downloads.** GitHub's `Code → Download ZIP` downloads source code, not a ready-to-install mod.

1. In Steam, go to Library → Red Life → gear icon → Manage → Browse local files. This opens the folder containing `Red Life.exe`. Close the game.
2. Download [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Open the ZIP and **extract all its contents directly into the folder containing `Red Life.exe`**, without an extra nested folder. Skip this step if a compatible BepInEx installation is already present.
3. Download [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Create `unity-libs` inside `BepInEx` if needed. Move the downloaded ZIP into that folder **without extracting it**. Its filename must be `6000.3.23.zip`. No renaming is needed if the name is already correct; avoid `.zip.zip`. Skip downloading it again if it is already there.
4. Open [Releases — ready-to-install mod](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases), select release 0.2.5, expand **Assets**, and download the mod ZIP, not `Source code (zip)`. It contains the `BepInEx/plugins/RedLife.AdvancedDiagnostics` folder with the DLL. The mod DLL is not included in BepInEx, the Unity libraries, or the GitHub source-code ZIP.
5. Create `BepInEx/plugins/` if missing. Extract the mod archive directly into the game folder, merging the `BepInEx` folders, or copy its `RedLife.AdvancedDiagnostics` folder into the existing `BepInEx/plugins/` directory. Do not create `plugins/BepInEx/plugins`. When updating, back up old mod files outside plugins and keep only one copy of each plugin DLL.
6. Launch the game. The first BepInEx IL2CPP launch may take longer while interop assemblies are generated. Load the world and approach a car. Ctrl+F7 opens the problem list; Ctrl+F8 switches RU/EN; Ctrl+F12 rescans; Ctrl+End exports a local JSON report. Check the log for version 0.2.5. This preview does not repair the car.

### Expected folder layout

```text
Red Life/
├── Red Life.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx/
    ├── core/
    ├── unity-libs/
    │   └── 6000.3.23.zip
    └── plugins/
        └── RedLife.AdvancedDiagnostics/
            └── RedLife.AdvancedDiagnostics.dll
```

Only relevant installation files are shown. `winhttp.dll` and `doorstop_config.ini` must be beside the EXE, not inside an extra archive folder.

### Troubleshooting

- Missing DLL: make sure you downloaded the actual mod ZIP from Releases, not the source-code archive.
- Missing `BepInEx/LogOutput.log`: check the BepInEx extraction and the game folder.
- Mod not loading: share `BepInEx/LogOutput.log` and a screenshot of the plugins folder; check for duplicate DLLs and verify game-version compatibility.
- To uninstall, close the game. Delete only `BepInEx/plugins/RedLife.AdvancedDiagnostics/`. Do not remove BepInEx if other mods use it.

[Source on GitHub](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/tree/main/src) · [Dependencies](docs/DEPENDENCIES.md) · [Changelog](CHANGELOG.md) · [MIT license](LICENSE).

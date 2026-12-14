# RedLife AdvancedDiagnostics 0.2.5 — preview

[Русский](README.md) · [Ready-to-install mod: Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases) · [Installation](docs/INSTALL.md) · [Known issues](docs/KNOWN-ISSUES.md)

Standalone read-only vehicle diagnostics plugin. Ctrl+F7 opens a simple scrollable list of detected problems; Ctrl+F8 switches RU/EN, Ctrl+F12 rescans and Ctrl+End writes a detailed local JSON report. It reads native VehicleCondition, fasteners, MechanicCar.Snapshot and body damage. Empty slots and unknown values are omitted from the problem list. The unreliable missing-radiator finding is excluded until its game meaning is verified.

![Vehicle diagnostics in game](docs/diagnostics-in-game.png)

Screenshot of version 0.2.4; the 0.2.5 language switch has not yet been checked in game.

The installed interop's `VehicleCondition.All` wrapper has no accessible Count member, so nearest-vehicle selection uses the real `VehicleCondition.all` list with a 4096-entry scan bound. Version 0.2.5 has not been launched at the user's request; mechanic snapshot completeness, units and different vehicle models remain unverified. The plugin never repairs or modifies a vehicle.

Download the ready-to-install ZIP from Releases. Install [BepInEx 6 IL2CPP Windows x64](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) and save [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) as `BepInEx/unity-libs/6000.3.23.zip` without extracting it. Then copy the ZIP's `BepInEx/plugins/RedLife.AdvancedDiagnostics` folder to the game. This mod does not need the other mods. [Source on GitHub](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/tree/main/src) · [Dependencies](docs/DEPENDENCIES.md) · [Changelog](CHANGELOG.md) · [MIT license](LICENSE).

# Установка / Installation

Проверенная сборочная среда: Windows x64, Red Life на Unity 6000.3.23f1 IL2CPP, BepInEx 6.0.0-be.793. Другие версии игры пока не проверены.

1. Закройте игру. Сохраните копию старой `RedLife.AdvancedDiagnostics.dll`, если мод уже установлен.
2. Установите [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) рядом с `Red Life.exe`.
3. Сохраните [unity-libs 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) без распаковки как `BepInEx/unity-libs/6000.3.23.zip`.
4. Скачайте ZIP мода из [Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases). Скопируйте его папку `BepInEx/plugins/RedLife.AdvancedDiagnostics` в игру.
5. Убедитесь, что в `BepInEx/plugins` только одна копия `RedLife.AdvancedDiagnostics.dll`. После запуска проверьте версию `0.2.5` в `BepInEx/LogOutput.log`.

Управление: Ctrl+F7 — список проблем ближайшей машины; Ctrl+F8 — переключение RU/EN; Ctrl+F12 — повторный снимок; Ctrl+End — локальный JSON-отчёт. Конфигурация создаётся BepInEx при первом запуске. Для удаления закройте игру и уберите только папку `BepInEx/plugins/RedLife.AdvancedDiagnostics`.

**English:** Close the game and back up any previous plugin DLL. Install the linked BepInEx build next to `Red Life.exe`, save the Unity libraries ZIP at the exact path above without extracting it, then copy this mod's plugin folder from Releases. Keep only one copy of the DLL. Check `BepInEx/LogOutput.log` for version `0.2.5`. To uninstall, close the game and remove only this mod's plugin folder.

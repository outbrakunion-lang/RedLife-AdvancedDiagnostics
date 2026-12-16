# Установка / Installation

Проверенная среда: Windows x64, Red Life Unity 6000.3.23f1 IL2CPP, BepInEx 6.0.0-be.793. Другие версии не подтверждены. / Reference environment: Windows x64, Red Life Unity 6000.3.23f1 IL2CPP, BepInEx 6.0.0-be.793. Other versions are unverified.

## Установка (Windows, пошагово)

**BepInEx, Unity libraries и сам мод скачиваются отдельно.** Кнопка GitHub `Code → Download ZIP` скачивает исходники, а не готовый мод.

1. В Steam: Библиотека → Red Life → шестерёнка → Управление → Просмотреть локальные файлы. Откроется папка с `Red Life.exe`. Закройте игру.
2. Скачайте [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Откройте ZIP и извлеките **всё содержимое непосредственно в папку с `Red Life.exe`**, без дополнительной вложенной папки. Если совместимый BepInEx уже установлен, повторять этот шаг не нужно.
3. Скачайте [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Создайте внутри `BepInEx` папку `unity-libs`, если её нет. Переместите в неё скачанный ZIP **без распаковки**. Имя должно быть `6000.3.23.zip`. Если имя уже правильное, ничего не переименовывайте; избегайте `.zip.zip`. Если этот архив уже есть, повторно скачивать не нужно.
4. Откройте [Releases — готовый мод](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases), выберите релиз 0.2.5 и раскройте **Assets**. Скачайте ZIP мода, не `Source code (zip)`. В архиве находится папка `BepInEx/plugins/RedLife.AdvancedDiagnostics` с DLL. DLL мода не входит в архив BepInEx, Unity libraries или ZIP исходников.
5. Создайте `BepInEx/plugins/`, если папки нет. Распакуйте содержимое архива мода непосредственно в папку игры, объединив папки `BepInEx`, либо скопируйте папку `RedLife.AdvancedDiagnostics` из архива в существующую `BepInEx/plugins/`. Не создавайте `plugins/BepInEx/plugins`. При обновлении сохраните резервную копию старых файлов вне plugins; оставьте только одну копию каждой DLL мода.
6. Запустите игру. При первом запуске BepInEx IL2CPP генерирует interop-библиотеки, поэтому запуск может занять больше времени. Загрузите мир и подойдите к машине. Ctrl+F7 — список проблем; Ctrl+F8 — RU/EN; Ctrl+F12 — повторная диагностика; Ctrl+End — локальный JSON-отчёт. В журнале проверьте загрузку версии 0.2.5. Это предварительная версия, не ремонтирует машину.

### Итоговая структура папок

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

Показаны только относящиеся к установке файлы. `winhttp.dll` и `doorstop_config.ini` должны лежать рядом с EXE, а не во вложенной папке архива.

### Если не работает

- Нет DLL: проверьте, что скачали именно архив мода из Releases, а не исходники.
- Нет `BepInEx/LogOutput.log`: проверьте распаковку BepInEx и правильность пути к игре.
- Мод не загрузился: пришлите `BepInEx/LogOutput.log` и скриншот папки plugins; проверьте отсутствие дублирующихся DLL и соответствие версии игры.
- Для удаления закройте игру. Удалите только папку `BepInEx/plugins/RedLife.AdvancedDiagnostics/`. Не удаляйте BepInEx, если его используют другие моды.

---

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

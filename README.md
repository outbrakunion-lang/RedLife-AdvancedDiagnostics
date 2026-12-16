# RedLife AdvancedDiagnostics 0.2.5

[English](README.en.md) · [Готовый мод: Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases) · [Установка](docs/INSTALL.md) · [Известные ограничения](docs/KNOWN-ISSUES.md)

Независимый мод диагностики автомобиля. Ctrl+F7 открывает простой список обнаруженных проблем; Ctrl+F8 переключает RU/EN, Ctrl+F12 обновляет снимок, Ctrl+End сохраняет подробный локальный JSON-отчёт. Источники данных: `VehicleCondition`,`MechanicCar.Snapshot`. 

![Список неисправностей в игре](docs/diagnostics-in-game.png)

Мод не чинит и не изменяет машину.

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

Полные шаги и удаление — в [INSTALL.md](docs/INSTALL.md). [Исходники на GitHub](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/tree/main/src), [зависимости](docs/DEPENDENCIES.md), [проверки](docs/TEST-REPORT.md), [история изменений](CHANGELOG.md). Лицензия кода — [MIT](LICENSE).

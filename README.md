# RedLife AdvancedDiagnostics 0.2.5 — предварительная сборка

[English](README.en.md) · [Готовый мод: Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases) · [Установка](docs/INSTALL.md) · [Известные ограничения](docs/KNOWN-ISSUES.md)

Независимый мод диагностики автомобиля только на чтение. Ctrl+F7 открывает простой список обнаруженных проблем; Ctrl+F8 переключает RU/EN, Ctrl+F12 обновляет снимок, Ctrl+End сохраняет подробный локальный JSON-отчёт. Источники данных: `VehicleCondition`,`MechanicCar.Snapshot`. 

![Список неисправностей в игре](docs/diagnostics-in-game.png)

Мод не чинит и не изменяет машину.

## Установка готового мода

1. Скачайте ZIP со страницы **Releases**. Исходники GitHub скачивать для игры не нужно.
2. Установите [BepInEx 6 IL2CPP для Windows x64](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip).
3. Сохраните [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) без распаковки как `BepInEx/unity-libs/6000.3.23.zip`.
4. Из ZIP мода скопируйте папку `BepInEx/plugins/RedLife.AdvancedDiagnostics` в папку игры и запустите Red Life.

Полные шаги и удаление — в [INSTALL.md](docs/INSTALL.md). [Исходники на GitHub](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/tree/main/src), [зависимости](docs/DEPENDENCIES.md), [проверки](docs/TEST-REPORT.md), [история изменений](CHANGELOG.md). Лицензия кода — [MIT](LICENSE).

# RedLife AdvancedDiagnostics 0.2.5 — предварительная сборка

[English](README.en.md) · [Готовый мод: Releases](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/releases) · [Установка](docs/INSTALL.md) · [Известные ограничения](docs/KNOWN-ISSUES.md)

Независимый мод диагностики автомобиля только на чтение. Ctrl+F7 открывает простой список обнаруженных проблем; Ctrl+F8 переключает RU/EN, Ctrl+F12 обновляет снимок, Ctrl+End сохраняет подробный локальный JSON-отчёт. Источники данных: `VehicleCondition`, крепёж, `MechanicCar.Snapshot` и повреждения кузова. Пустые слоты и неизвестные значения не показываются как неисправности. Из-за ложного срабатывания «нет радиатора» это поле исключено из списка проблем до проверки его смысла в игре.

![Список неисправностей в игре](docs/diagnostics-in-game.png)

Снимок интерфейса версии 0.2.4; переключение языка в 0.2.5 ещё не проверено в игре.

Список `VehicleCondition.All` в текущем interop не предоставляет Count; выбор ближайшей машины использует фактическое поле `VehicleCondition.all` с пределом 4096 записей. Версия 0.2.5 собрана для Red Life build 27390923, но ещё не проверена в игре. Мод не чинит и не изменяет машину.

## Установка готового мода

1. Скачайте ZIP со страницы **Releases**. Исходники GitHub скачивать для игры не нужно.
2. Установите [BepInEx 6 IL2CPP для Windows x64](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip).
3. Сохраните [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) без распаковки как `BepInEx/unity-libs/6000.3.23.zip`.
4. Из ZIP мода скопируйте папку `BepInEx/plugins/RedLife.AdvancedDiagnostics` в папку игры и запустите Red Life.

Другие моды не требуются. Полные шаги и удаление — в [INSTALL.md](docs/INSTALL.md). [Исходники на GitHub](https://github.com/outbrakunion-lang/RedLife-AdvancedDiagnostics/tree/main/src), [зависимости](docs/DEPENDENCIES.md), [проверки](docs/TEST-REPORT.md), [история изменений](CHANGELOG.md). Лицензия кода — [MIT](LICENSE).

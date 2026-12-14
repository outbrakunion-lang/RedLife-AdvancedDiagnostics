# AdvancedDiagnostics tests

PASS: 58 shared logic assertions. AdvancedDiagnostics 0.2.4 Release compiled with zero C# warnings/errors against Red Life build 27390923 interop. Version 0.2.3 loaded but its panel failed at runtime because `GUI.BeginScrollView` was stripped; version 0.2.4 replaces that call.

NOT RUN: 0.2.4 game launch, scanning a real vehicle, different vehicle models, report export in game, scene changes and save/reload. The user asked that the game not be launched by the assistant.

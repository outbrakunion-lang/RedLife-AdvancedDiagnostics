# AdvancedDiagnostics limitations

- Earlier main-menu UI opened, but version 0.2.5 and its MechanicCar.Snapshot call have not been tested in game. Snapshot completeness, field semantics, units and model applicability need in-world validation. It cannot guarantee that every possible failure is represented by the native snapshot.
- No confirmed causal no-start diagnosis, history browser, realism modes or 3D outline. The simple list does not show object markers.
- The nearest-vehicle registry scan is capped at 4096 entries; a very large registry could omit a vehicle. Report export is bounded to 8 MiB and published atomically.
- Existing LooseBolts loads beside this plugin, but simultaneous bolt behavior in the game world is not yet tested.

# Changelog

## 0.2.5 — language switch
- Added Ctrl+F8 RU/EN toggle with persistent BepInEx configuration and immediate report rescan.
- Shows the active language in the panel.

## 0.2.4 — IL2CPP GUI fix
- Replaced `GUI.BeginScrollView`, which failed at runtime in the installed game, with bounded row rendering and mouse-wheel scrolling.
- Panel errors are logged once per session rather than every GUI event.

## 0.2.3 — Red Life build 27390923
- Added read-only alternator, belt, sump, valve, ignition timing and loose fastener fields exposed by the updated game.
- Removed unreliable radiator finding after a reported false positive.
- Replaced pages and selection controls with a scrollable list of detected problems; known part keys have readable names.
- Compiled against current IL2CPP interop. In-game verification is pending.

## 0.2.1 — publication preview
- Added native mechanic inspection snapshot, component and leak findings, body dent readings and bounded report lists.
- Prevented an absent fuel tank or radiator from being called a fault on vehicles without modelled physical parts.
- Rebuilt against installed IL2CPP interop; in-game behavior is not yet verified.

## 0.1.3
- Read-only vehicle scan, part slots, bolts, tyres and local JSON reports.

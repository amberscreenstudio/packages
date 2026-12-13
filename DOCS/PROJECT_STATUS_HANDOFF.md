# Project status handoff

Short status per package. Newest notes win.

## Registry

- **Registry v3** is current as of 2026-10-19 (`DOCS/REGISTRY.md`): one entry per package (includes / stays-in-games / interfaces / depends on).

## com.amberscreen.modelreview

- **0.1.7** on main (untagged); `modelreview/0.1.2` tagged on 8c16e404. 0.1.7: one target at a time, Play browse, Review Folder validate.

## com.amberscreen.phoneui

- **0.2.3** pushed (not tagged); `phoneui/0.2.2` tagged on 29b7213 and used by Twin Ticks 0.0.40. Awaiting Fabio's Sandbox check; Twin Ticks bumps in 0.0.41.

## com.amberscreen.llmchat

- **0.2.1** tagged (`llmchat/0.2.1` on 29b7213), used by Twin Ticks 0.0.40.

## com.amberscreen.meters

- **0.1.0** tagged (`meters/0.1.0`). Lifted from Snorkel & Sail `1a12b5b` with original script GUIDs.

## com.amberscreen.economy

- **0.1.0** pushed (not tagged). Lifted from LWN `Assets/Shared/Economy` (`f5a5eeb`). Temp save under `AmberScreen.Economy.TempSave`. Sandbox scene: `Assets/Scenes/EconomySandbox.unity`.

## com.amberscreen.devconsole

- **0.5.4** on main, untagged, awaiting Fabio's Sandbox check. Solid F2 HUD and F1 console backgrounds. Prior tag: `devconsole/0.5.3`.
- Namespace is `AmberScreen.Dev`. Gate gameplay on `BlocksGame` / `IsPointerOverConsole`. Keep game UI inside `DevHud.GameRect` clear of both rails.

## com.amberscreen.settings

- **0.3.0** on main, untagged, awaiting Fabio's Sandbox check. `AddCustomButton` action row with a live value label. Prior tag: `settings/0.2.0`.

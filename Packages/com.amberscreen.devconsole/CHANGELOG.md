# Changelog

All notable changes to `com.amberscreen.devconsole` are documented here.

## [0.5.4] - 2026-12-13

### Fixed

- The F2 Debug HUD background is solid dark like the F1 console (default `hudOpacity` 0.55 -> 1). `hudOpacity` still lowers it if a see-through rail is wanted.
- The F1 console background default is solid (alpha 0.94 -> 1), including the section window.

## [0.5.3] - 2026-12-01

### Fixed

- Parity demo: all readouts (open key, sort order, console open, paused, picked colour) are Debug HUD lines in a "Demo" section again, so F2 shows and hides a real panel. The demo box keeps only the controls (pause tickbox, Change open key, Sort order 1050), with no text, and stays where it sits with the HUD on, so F2 no longer moves it. New EditMode test checks the demo's HUD lines show and hide with F2.

## [0.5.2] - 2026-12-01

### Fixed

- The F1 console never paints over things on the left any more. In landscape the console rail and the section window (the window a section such as "Demo" opens in) now start right of the Debug HUD rail's real screen rect plus `railEdgeMargin`, and the rail shrinks rather than reaching into it. The F2 HUD off/on while the console is open re-lays the console out.
- Parity demo: the section window used to fill the whole space between the HUD and the console rail, so the demo box always ended up underneath it wherever it was moved. The box now tells the console where it is, and the console stays to its right. The box sits in the top-left corner again (or just right of the HUD rail when the HUD is showing) and does not move when F1 is pressed.
- Parity demo: removed the extra "Demo / Parity: ok" Debug HUD section that 0.5.1 added. It made a new panel appear on the left of the demo scene.

### Added

- `DevConsole.LeftReservePixels`: screen-pixel x up to which your own on-screen UI (for example an OnGUI box) sits on the left. In landscape the console rail and section window stay to the right of it. Defaults to 0.

### Tests

- New EditMode tests at 1920x1080 and 1280x720 compare the console rail, the section window, the HUD rail and the parity demo box in real screen pixels, each mapped through its own canvas. The 0.5.1 tests only compared the console with the HUD rail and never measured the demo box, so they passed while the box was covered.

## [0.5.1] - 2026-11-29

### Fixed

- Console rail / section window and Debug HUD no longer overlap: layout uses the scaler / SharedUiScaleFactor (World Space EditMode canvases were reading `canvas.scaleFactor` as 1 while the root was sized for portrait DPI), and the landscape rail's rect width once again equals the intended clamp (it was `width - railEdgeMargin`).
- F2 (`hudToggleKey`) toggles the Debug HUD whether the console is open or closed, including while the command line has focus (it previously returned early before the HUD key was read).
- `DevConsoleHost.Bootstrap` keeps settings from `ReloadCachedSettings` instead of always replacing them with the Resources asset (EditMode tests were running on Sandbox settings / remembered HUD visibility).
- `EnsureDiscovered` respects `DevConsoleHost.Settings` (so test / runtime `ReloadCachedSettings` can turn discovery off).
- Section-list `Count` labels stay inside the rail (they used full-stretch anchors with a negative `offsetMin` and spilled out).
- Parity demo control box moved clear of the console and HUD; shows `Debug HUD: ON/OFF (F2)`.

## [0.5.0] - 2026-11-15

### Added

- `DevConsole.OpenBlocked` (`Func<bool>`) and `IsOpenBlocked`: the game can stop the console opening (paused, loading). Applies to the open key, gestures, `Open`, `Toggle`, `OpenSection` and the remembered-open restore. Closing is never blocked. A throwing callback is logged and treated as not blocked.
- `DevConsole.RegisterMultilineReadout(section, label, value, refresh, maxLines)`: the row grows with the line count (wrapping, cut with "..." past `maxLines`). In grid layouts it sits full width under the grid. Pinned, it shows on one line.
- `DevConsole.RegisterChoice(section, label, options, onChanged, defaultIndex)`: a dropdown with no Go button that remembers the pick; `GetChoice` / `SetChoice`.
- `DevConsole.SetOpenKey`, `SetHudToggleKey`, `SetSortingOrder`, `ClearOverrides`, and read-only `OpenKey`, `HudToggleKey`, `SortingOrder`: session overrides on top of the settings asset. `Key.None` turns a key off.
- Demo scene menu: Tools > AmberScreen > Dev Console > Open Parity Demo Scene.

### Changed

- Dropdowns keep their pick across rebuilds and re-registration (they used to snap back to the first item).

### Fixed

- Rebuilding the rail, section window, quick buttons, pins or strip icons outside Play mode uses `DestroyImmediate` (it used `Destroy`, which logs an error in edit mode and failed about 40 EditMode tests in batch runs).

Defaults are unchanged (F1 / F2, sorting order from the settings asset, never blocked).

## [0.4.4] - 2026-11-13

### Fixed

- DevHud rail content scrolls vertically (mouse wheel and touch drag) when it is taller than the rail, instead of squashing rows. Viewport is stretched to the rail; content is top-stretched with a vertical preferred ContentSizeFitter.
- `DevConsoleHost.EnsureExists` only calls `DontDestroyOnLoad` while playing, so EditMode tests no longer throw.

Verified in Sandbox (Unity 6000.6.6f1): EditMode tests green, HUD rail scrolls when overflowing and rows keep their height. The scroll area only takes clicks while the rail overflows.

## [0.4.3] - 2026-11-03

### Fixed

- HUD titles and labels keep a minimum height so they no longer vanish when the rail overflows.

## [0.4.2] - 2026-10-21

### Added

- **DevHud redesign:** `DevHud.AddSection(id, title, tint, icon, startCollapsed, rememberCollapsed)` returns a `DevHudSectionHandle` (`AddRow`, `AddTable`, `SetPinned`, `SetCollapsed`, `Clear`). Rows hold `DevHudCell`s (label, value getter, weight). Headers are clickable; collapse is remembered in PlayerPrefs `AmberScreen.DevHud.Collapsed.{id}`.
- **Pinning:** `DevHudCell.Pin()` / `SectionHandle.SetPinned(true)` show items in an always-visible strip at the top of the HUD, even when sections are collapsed.
- **Key hints:** string keys via `SetKeyHints(mode, (key, label)...)` and `AddKeyHint(mode, key, label)` (also an `InputAction` overload); mixable per mode. A null `InputAction` hint now logs one warning.
- **Theme:** `hudPanelColor`, `hudSectionHeaderColor`, `hudLabelColor`, `hudValueColor`, `hudPinnedStripColor`, `hudOpacity`, `hudFont`, `hudHeaderFontSize`, `hudCellPadding`.
- **Console:** `RegisterSubHeader`, `Section/Sub` paths on Register*, `SetVisible(entryId, bool)`, optional `Func<bool> visiblePredicate`, `DevConsole.SetCommandLineEnabled(bool)`.
- Command buttons auto-size and flow left-to-right wrapping; dropdowns put the command name on its own row so labels/options are not clipped.

### Changed

- `SetLine` / `RemoveLine` / `ClearSection` / `SetSectionOrder` map onto sections (section name = id). The HUD canvas raycasts (headers are buttons) and keeps an EventSystem alive while collapsible headers are shown.
- `DevHud.Visible = false` hides everything, including pins and key hints.

### Fixed

- After a console command runs (e.g. locks the cursor / starts gameplay), the open console stays interactive (`KeepInteractiveWhileOpen`: EventSystem + cursor unlock).
- Placeholder GUIDs on `DevConsoleSettingsEditor.cs.meta` and `DevConsoleReopenButtonTests.cs.meta`.
- `AddRow(string rowId, …)` replaces an existing row (avoids duplicates on OnEnable / reload); `section.Clear()` documented.
- Section window button flow rebuilds once after layout settles when the viewport width was not ready at build time.
- Sandbox `DevConsoleSandbox.unity` tracked with its `.meta` and build-settings entry.

## [0.4.1] - 2026-10-21

### Added

- **Theme** (`DevConsoleTheme`): ScriptableObject skin for panel/rail/HUD/window colours, fonts, text colours, sizes, padding, and button states. Null theme keeps the built-in 0.4.0 look. `DevConsole.ApplyTheme(theme)` restyles the live UI.
- **Command line** (settings `commandLine`, off by default): `DevConsole.RegisterCommand`, quoted args, history, built-in `help`.
- **DevHud key hints:** `SetKeyHints` / `SetMode` / `ClearKeyHints` draw a Keys section for the active mode.
- HUD skips lines whose getter returns null/empty and hides sections with no visible lines.
- **Collapsed icon strip:** `railCollapsedWidth` (default 36); `DevConsole.SetSectionIcon`. **−** shrinks the rail to section icons (+ expand); **×** still closes. Portrait uses a single icon row under the HUD.

### Fixed

- **−** no longer looks like close: folds to the icon strip (not the old DEV RailTab). Remembered collapsed state restores via the view.
- Portrait layout test: console rail right edge accounts for `railEdgeMargin`.
- Settings Inspector shows all fields (custom editor: General / Layout / Rail / Command line / Theme).
- Command line input sits on the rail when `commandLine` is on; Enter / keypad Enter submits; `help` opens the log with listed commands.
- `showReopenButton` (was `showOnScreenDevButton`) gates the floating DEV button after ×; button anchors to the rail edge (bottom-right in portrait) and stays clear of the DevHud.

## [0.4.0] - 2026-10-20

### Added

- **Debug HUD rail** (`DevHud`): shared always-on HUD on the left edge (landscape) or a full-width top strip (portrait). Games register lines via `SetLine` / `ClearSection`; F2 toggles visibility. Own canvas under the console sorting order; throttled updates (`hudUpdateHz`); `GameRect` / `RailScreenRect` for layout.
- Settings: `hudShowOnStart`, `hudToggleKey`, `hudScreenFraction`, `hudMinWidth`, `hudMaxWidth`, `hudOpacity`, `hudFontSize`, `hudUpdateHz`, `hudPortraitHeightFraction` (default 0.18; was `hudPortraitMaxHeightFraction`). `rememberState` also stores HUD visibility.

### Changed

- Console rail stays on the right (as in 0.3.4); section windows open between the left HUD and the right console rail. Portrait: HUD is a top strip; rail/window use full width below it.
- At 16:9 or narrower the HUD overlays the game; wider than 16:9 it prefers the left margin outside a centred 16:9 `DevHud.GameRect`.
- Fix: console rail keeps full width when the HUD is visible; wide layouts shrink the HUD into the left margin when it fits; HUD refresh avoids per-tick sort/`ToString` GC.
- Fix: use `TMP_Text.textWrappingMode` instead of obsolete `enableWordWrapping` (CS0619).
- Fix: collapsed rail shows a visible control on the right edge to expand (superseded in 0.4.1 by the icon strip).

## [0.3.4] - 2026-10-19

### Fixed

- When TextMeshPro Essential Resources are missing, log a clear error and keep the host alive instead of failing silently on F1 (NRE in `CreateFontAsset`).
- Qualify `UnityEngine.Object` after adding `using System;` (CS0104 ambiguous `Object`).
- `InternalsVisibleTo` for `AmberScreen.DevConsole.Editor` so the TMP-missing prompt can reach `DevConsoleHost` (CS0122).

## [0.3.3] - 2026-10-19

### Fixed

- Section window now draws above the rail in portrait.

## [0.3.2] - 2026-10-19

### Fixed

- Added missing `DevConsoleRailLayoutTests.cs.meta`.
- README version / install tag / `BlocksGame` comment.
- Portrait and MobilePortrait use dpi-based `ConstantPixelSize` scaling (with `portraitUiScale`) so phone UI stays readable.

## [0.3.1] - 2026-10-19

### Fixed

- Rail content width, section window sized on open, layout containment tests.

## [0.3.0] - 2026-10-19

### Added

- **Rail** layout: right-edge column that stays open without blocking the game; section buttons open a large blocking window.
- API: `RegisterQuick`, `UnregisterQuick`, `PinReadout`, `OpenSection`, `CloseSection`, `OpenSectionName`, `IsRailOpen`, `IsPointerOverConsole`.
- `[DevButton(..., Quick = true)]` also appears in the rail quick grid.
- Settings: `railScreenFraction`, `railMinWidth`, `railMaxWidth`, `railEdgeMargin`, `windowMargin`, `rememberState` (PlayerPrefs).
- Sandbox: Rail defaults, quick/pin demos, Density fillers, tiny game-input label for blocking.

### Changed

- Default layout for new settings / Reset is **Rail**. Existing game assets keep their layout.
- Gate gameplay on `BlocksGame` (not `IsOpen`); skip world clicks when `IsPointerOverConsole` is true.
- Esc closes the section window first, then the rail. `pauseTimescaleWhileOpen` applies only while a window is open (Rail).

## [0.2.5] - 2026-10-19

### Fixed

- Test asmdef references TextMeshPro (and UnityEngine.UI for layout tests).

## [0.2.4] - 2026-10-19

### Fixed

- Title bar fixed height; chrome buttons are square and subtle (not tall blue action buttons).
- History toggle removed; history strip shows only when there are notes (max 4 lines).
- Inter loaded from package `Runtime/Resources/AmberScreenDevConsole/` via `Resources.Load` (no settings-asset refs).
- Logs `[DevConsole] Font: …` once when the console first opens.

## [0.2.3] - 2026-10-19

### Changed

- Compact defaults (`buttonHeight` 30, `fontSize` 16, `spacing` 4).
- Bundled Inter font (SIL OFL 1.1); SemiBold for title/section headers, Regular elsewhere.
- Floating / DockRight use screen-fraction panel sizing; landscape canvases use ConstantPixelSize scaled from 1080p height.
- Auto columns via `autoColumns` / `minEntryWidth`; MobilePortrait 2 columns when safe width ≥ 360 dp.
- Close moved to the title bar as **X**; history capped at 4 lines with a collapsible chevron.

### Added

- Settings: `floatingScreenFraction`, `dockRightScreenFraction`, `autoColumns`, `minEntryWidth`, `bundledRegular`, `bundledSemiBold`.

## [0.2.2] - 2026-10-19

### Fixed

- NullReferenceException building the collapsed header left an empty, unclosable panel on screen at startup.
- `BuildCollapsedHeader`: removed duplicate `AddImage` on the same GameObject as `AddButton` (Unity allows one Graphic per object).
- `DevConsoleUiUtil.AddImage` / `AddButton`: reuse existing Image; error and return null if another Graphic is present; null-check before use.
- `DevConsoleHost.Bootstrap`: catch UI build failures, log, destroy half-built canvases, leave console closed.

## [0.2.1] - 2026-10-19

### Fixed

- AssignDefaultActions on runtime-created InputSystemUIInputModule; warn on non-Input-System scene modules.

## [0.2.0] - 2026-10-19

### Changed

- Namespace renamed from `AmberScreen.DevConsole` to `AmberScreen.Dev` (MAJOR: compile fix for `AmberScreen.*` consumers; package/asmdef names unchanged).
- Replaced obsolete `FindFirstObjectByType` with `FindAnyObjectByType`.

### Fixed

- EventSystem ensured when the console or on-screen DEV button is shown; owned EventSystem cleaned up when neither needs it; reconcile via `FindObjectsByType`, not per frame.
- DEV button canvas uses matching CanvasScaler and dp sizing (min 48 dp) inside safe area.
- No per-frame UI work while closed; settings cached on the host.
- Selection: move off buttons about to become non-interactable; restore Close/Collapse after rebuild; scroll velocity cleared after follow-scroll.
- Header / padding / status sizes applied on first open after CanvasScaler updates.

### Docs

- Release-build define strip notes (Build Profiles, `Debug.isDebugBuild`, strip/restore log lines).

## [0.1.2] - 2026-10-19

### Fixed

- Fix duplicate TestRunner references in the test asmdef.

## [0.1.1] - 2026-10-19

### Fixed

- F1 open key (settings asset had RightMeta / 58; now Key.F1 = 94).
- Null-safe TMP font lookup with Resources fallback and one-time warning; view still builds without a font.
- Readout widgets refresh while open (`m_Readouts` wiring).
- On-screen DEV button uses its own canvas (visible while console is closed).
- Registry dirty flag: at most one rebuild per frame while open; selection restored after rebuild.
- MobilePortrait sizes in real dp; safe-area updates while open; single column.
- Esc / gamepad B ignored while DockRight is collapsed; `ConsumedCloseThisFrame` when the console handles close.
- Corner hold: touch-only (optional Editor mouse); opens only; uses safe-area corner.
- 3-finger tap: begin/end windows + movement threshold; fires on release.
- Collapsed header selects expand button; expand restores first entry.
- Scroll follows selection changes.
- Floating width from settings (height fits content, max ~80% screen); DockRight width scales.
- Note history scroll shows all 50 lines (newest first).
- ASCII section glyphs (`v` / `>`) for LiberationSans.
- Default Medium sizes: font 22, button height 44.
- EventSystem created on open under the host when missing.
- `SetCollapsed` no longer fires `OpenChanged`; added `BlocksGameChanged`.
- Availability / toggle refresh while open (0.25 s) without rebuild.
- Release builds strip `AMBERSCREEN_DEVCONSOLE` unless Keep in release builds is on.
- Discovery skips system/Unity assemblies; `[Preserve]` on `DevButtonAttribute`.
- `DestroyImmediate` for runtime-default settings outside Play mode.

### Docs

- IL2CPP Preserve / link.xml notes; re-register resets caption to label; events documented.

## [0.1.0] - 2026-10-19

### Added

- Initial package: floating / dock-right / mobile-portrait layouts.
- Public API: Register, RegisterToggle, RegisterDropdown, RegisterConfirm, RegisterReadout, Note, SetButtonCaption, SetSectionOrder, Unregister, ClearSection, Open/Close/Toggle, IsOpen, BlocksGame, OpenChanged.
- `[DevButton]` attribute and `IDevConsoleSectionProvider` discovery.
- Compile switch `AMBERSCREEN_DEVCONSOLE` (editor auto-define) and `Debug.isDebugBuild` gate.
- Domain-reload-off static reset via `SubsystemRegistration`.
- Sandbox scene and editor tests.

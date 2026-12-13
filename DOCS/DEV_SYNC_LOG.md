# Dev sync log

Newest entries first.

## 2026-12-13

- **devconsole 0.5.4 + settings 0.3.0 (untagged): solid F2 HUD and F1 console backgrounds; settings AddCustomButton action row with live value label**

## 2026-11-01

- **modelreview 0.1.7: one ModelReview_Target at a time (enforce + Sandbox Cube/Sphere/Cylinder prefabs); Play mode Next without stacking; Review Folder validate via assetGUIDs**
- Save: n/a

- **modelreview 0.1.6: EditMode tests never show Untitled save modal (SuppressSceneSavePrompts; clear dirty before NewScene; skip SaveCurrent… under tests)**
- Save: n/a

- **modelreview 0.1.5: menus never close Project window; sync clear Untitled dirtiness after Next/tone so Close Review Scene does not prompt save**
- Save: n/a

- **modelreview 0.1.4: EditMode isolation (ClearSessionState + SetUp/TearDown), close Project Browser before NewScene (Unity 6000 ExposablePopupMenu NRE under interactive Test Runner), null guards for Gather/BrowseRequested/tone/OnGUI**
- Save: n/a

## 2026-10-31

- **modelreview 0.1.3: asset browser (one model at a time), visible tone cycle (Off/Neutral/ACES), readouts, gamepad, waterline, zoom/pitch limits**
- Save: n/a

## 2026-10-28

- **phoneui 0.2.3: image viewer keeps aspect (AspectRatioFitter FitInParent), Seen/typing are last rows of the thread scroll content (scroll with messages, auto-scroll only when stuck), OpenThread lands at bottom; Sandbox 9:16 image + filler thread**
- Save: n/a

- **modelreview 0.1.2: Open Review Scene builds an untitled scene from package assets (works from git installs; marker-based detection, no save prompt), T tonemap profile fixed, scroll zoom proportional (`zoomSpeed`)**
- Save: n/a; git-install verified on `8c16e404a12db2c2a21817703a07a1a1c730b235` (`[MRGitVerify] PASS`)

- **modelreview 0.1.1: one preview instance at a time, destroyed on every exit (no leak into other scenes), Clay/Wire cover every renderer incl. legacy/null/multi/skinned, Grid shader fixed, right-drag pans, plain-word legend**
- Save: n/a

## 2026-10-27

- **modelreview 0.1.0: new package, ideal-conditions 3D model review scene (tuned URP profile switched in memory, studio lights, orbit/interior camera, Delivered/Clay/Wireframe, read-only material report); Sandbox manifest + test prop**
- Save: n/a

- **phoneui 0.2.2 + llmchat 0.2.1: composer placeholder/text stretched (stray descender), AA rounded icons via CircleClip `_CornerRadius` (no stencil), cross_repeat validator + LiveHistoryProvider final check; Sandbox icon tiles**
- Save: n/a

## 2026-10-26

- **phoneui 0.2.1 + llmchat 0.2.0: lifted from Twin Ticks 0.0.38 (bdbb8e6), GUIDs kept; circle-clip mat in Resources, atlas-safe UV1 circle, AA edge, PackageInfo tests, font cache invalidate; Sandbox PhoneUISandbox**
- Save: n/a

## 2026-10-21

- **devconsole 0.4.2 fix: track Sandbox scene; AddRow(rowId); flow rebuild; SetCommandLineEnabled docs**
- Save: n/a

- **devconsole 0.4.2: DevHud sections/rows/tables/pins; flowing buttons; SetVisible; SetCommandLineEnabled; GUID fixes**
- Save: n/a

- **economy 0.1.0: new package lifted from LWN Shared/Economy (f5a5eeb); Sandbox EconomySandbox scene**
- Save: n/a

- **devconsole 0.4.1 tagged (`devconsole/0.4.1` → 01de3af)**
- Save: n/a

- **devconsole 0.4.1 fix: reopen DEV button at rail edge (clear of HUD); command-line help Enter + log**
- Save: n/a

- **devconsole 0.4.1 fix: qualify UnityEditor.Editor in settings custom editor (namespace clash)**
- Save: n/a

- **devconsole 0.4.1 fix: settings inspector, showReopenButton, command line on rail**
- Save: n/a

- **devconsole 0.4.1 fix: − collapses to icon strip (not DEV RailTab); SetSectionIcon**
- Save: n/a

- **devconsole 0.4.1: theme, command line, empty HUD lines, key hints, collapse −**
- Save: n/a

## 2026-10-20

- **devconsole 0.4.0 fix3: HUD rail left, portrait top strip, collapse tab**
- Save: n/a

- **devconsole 0.4.0 fix2: TMP textWrappingMode (CS0619 enableWordWrapping)**
- Save: n/a

- **devconsole 0.4.0 fix1: console rail width with HUD visible, wide margin rule, refresh GC**
- Save: n/a

- **devconsole 0.4.0: shared Debug HUD rail (DevHud) + GameRect 16:9 rule**
- Save: n/a

## 2026-10-19

- **devconsole 0.3.4: InternalsVisibleTo Editor asmdef (CS0122 DevConsoleHost)**
- Save: n/a

- **devconsole 0.3.4: CS0104 fix — qualify UnityEngine.Object after using System**
- Save: n/a

- **devconsole 0.3.4: TMP Essentials missing guard (no silent F1 failure)**
- Save: n/a

- **meters 0.1.0: lifted from Snorkel & Sail 0.0.11 (1a12b5b) into the library**
- Save: n/a

- **2026-10-19, registry v3: one entry per package listing includes, stays-in-games, interfaces and dependencies; rule added for changing a package you don't own; added llmchat, IReplyClassifier and timeofday moon phase. Docs only.**
- Save: n/a

- **devconsole 0.3.3: section window draws above the rail in portrait**
- Save: n/a

- **devconsole 0.3.2: missing test .meta, README, dpi-based portrait scaling + portraitUiScale**
- Save: n/a

- **devconsole 0.3.1: rail content width, section window sized on open, layout containment tests**
- Save: n/a

- **devconsole 0.3.0: Rail layout + blocking section windows, RegisterQuick/PinReadout, rememberState**
- Save: n/a

- **devconsole 0.2.5: test asmdef references TextMeshPro**
- Save: n/a

- **devconsole 0.2.4: fixed-height title bar, history toggle removed, Inter from package Resources + font log**
- Save: n/a

- **devconsole 0.2.3: compact layout, bundled Inter font, screen-fraction panel, auto columns, Close in title bar**
- Save: n/a

- **devconsole 0.2.2: NullReferenceException on console UI build (collapsed header dual Graphic); Bootstrap catches build failures**
- Save: n/a

- **devconsole 0.2.1: UI input actions fix; Sandbox rebuilt by editor script instead of hand-written YAML**
- Save: n/a

- **devconsole 0.2.0: namespace renamed to AmberScreen.Dev (compile fix), EventSystem for the DEV button, DEV button scaling, no per-frame work while closed, selection nits**
- Save: n/a

- **devconsole 0.1.2: test asmdef duplicate refs fix + registry rows**
- Save: n/a

- **devconsole 0.1.1: review fixes (F1 key, TMP fallback, readouts, DEV button, selection, mobile dp, release strip) + Sandbox manifest + REGISTRY.md**
- Save: n/a

- **Sandbox manifest fix: removed com.unity.modules.vr, URP 17.6.0**
- Save: n/a

- **devconsole 0.1.0: initial package + Sandbox**
- Save: n/a

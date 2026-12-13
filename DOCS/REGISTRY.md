# Shared systems registry

Last updated: 2026-12-04. Kept by Packages. Every registered module is a package with exactly ONE owner (Fabio, 2026-10-19).


## Rules

**Claim before building.** Before prompting ANY new game system, a director checks with Packages. The answer is one of three:

- **reuse:** it exists or is claimed, so use it and send requirements to its owner through Packages
- **free:** it gets registered to you
- **game-specific:** go ahead

**One owner.** Only the owner writes a package. Other games are users and never keep a second copy.

**Package-ready from day one.** Build in `Assets/Shared/<Module>` with its own asmdef and the namespace `AmberScreen.<Module>`:

- no game references; hook the game in through interfaces or adapters
- settings in a ScriptableObject
- the game references the package, never the reverse
- a README
- existing modules get a readiness pass, one prompt each, and the game must behave exactly the same afterwards

**Changing a package you don't own.**

- The user sends what it needs to Packages, and Packages passes it to the owner. The user never edits the package or builds its own version.
- The owner adds the change generically. A user's game-specific look or feel stays in that game and reads the package's values through its interfaces.
- If the owner can't get to it in time, the user may use a small temporary stand-in in its own game code, marked "replace with \<package\>". It never forks the package.
- If two users want conflicting behaviour, the owner adds an option that covers both. If they still disagree, Fabio decides.

**Versions.** Versions are `0.MAJOR.MINOR`:

- **MAJOR** when a change renames or removes something users already use, or breaks saves. Packages warns every user first.
- **MINOR** for additions.

Games pin a tag, never `main`. Packages moves settled modules into this repo, tags them, and records the versions in `DOCS/USAGE.md`. Directors never edit this repo.

**Ownership principle.** The game furthest along owns the module.

## Packages

Each entry lists: **Includes** (what is in the package), **Stays in games** (what is deliberately NOT in it), **Interfaces** (the contract users code against), **Depends on**.

Shared packages are built only for needs no owned asset covers. A shared settings preset for an owned asset can be added later if two games configure it the same way.

### com.amberscreen.devconsole

- **Owner:** Packages | **State:** in library, `0.5.4` untagged (built, awaiting test); `0.5.3` tagged (`devconsole/0.5.3` on 4121007) | **Users:** LWN `devconsole/0.4.1`, Sand & Ink `devconsole/0.4.3`, Snorkel & Sail `devconsole/0.4.1`, Twin Ticks `devconsole/0.4.2`
- **Includes:** right-edge console rail (stays open without blocking), section windows (blocking), **Debug HUD** (`DevHud` — sections/rows/tables/pins/collapse; left-edge rail or portrait top strip), **Theme** (`DevConsoleTheme` + HUD colours/fonts), optional command line (`SetCommandLineEnabled`), key hints (InputAction + plain string), flowing auto-sized buttons, sub-headers, entry visibility predicates, quick buttons, pinned readouts, buttons/toggles/dropdowns (pick kept across rebuilds)/confirms/readouts, multi-line readouts, remembered-choice dropdowns (`RegisterChoice`), open blocking (`OpenBlocked`), per-session open key / HUD key / sort order overrides, filter, log window, saved state, portrait full-screen sheet with dpi scaling, open bindings (F1, F2 HUD, Select+Start, 3-finger tap, corner hold), release-build stripping, Inter font
- **Stays in games:** every game's own commands, sections, HUD *content*, theme assets, and command registrations
- **Interfaces:** DevConsole static API (`ApplyTheme`, `RegisterCommand`, `RegisterSubHeader`, `SetVisible`, `SetCommandLineEnabled`, …), `DevHud` static API (`AddSection`, `SetLine`, `SetKeyHints`, `GameRect`, …), `[DevButton]`, `IDevConsoleSectionProvider`, `BlocksGame`, `IsPointerOverConsole`, `ConsumedCloseThisFrame`, `OpenBlocked`, `RegisterMultilineReadout`, `RegisterChoice` / `GetChoice`, `SetOpenKey` / `SetHudToggleKey` / `SetSortingOrder`
- **Depends on:** TMP, uGUI, Input System
- **Queued:** confine console to a RectTransform (Twin Ticks)

### com.amberscreen.versioning

- **Owner:** Sand & Ink | **State:** settled, extract after S&I week-2 check | **Users:** all five
- **Includes:** `0.MAJOR.MINOR` version asset, version label, save-version compare (warn-but-load)
- **Stays in games:** each game's version number and release notes
- **Interfaces:** version asset + compare helper
- **Depends on:** nothing
- **Note:** Watchmaker's GameVersion is retired in favour of it

### com.amberscreen.save

- **Owner:** Watchmaker | **State:** in library, `0.1.0` tagged (`save/0.1.0` on fa396b1; latest, recommended) | **Users:** all five
- **Includes:** save slots, temp-file swap writes with `.bak` fallback, version stamp, `ISaveStateProvider` registry (unknown keys kept on re-save), per-field "known" flags, warn-but-load on a MAJOR version mismatch (`0.MAJOR.MINOR`, fixed to read MAJOR), legacy migration hook, `SaveSettings` loaded from Resources (`AmberScreenSaveSettings`) in builds
- **Stays in games:** what each game saves (its providers and data classes)
- **Interfaces:** `ISaveStateProvider`, `SaveRegistry`, `SaveStore`, `SaveSettings`, `LoadResult`
- **Depends on:** nothing for now (its own MAJOR compare, `SaveStore.IsMajorMismatch`, until `com.amberscreen.versioning` is extracted)
- **Note:** S&I's quick.json save is retired once it adopts; S&I requirements go in before Watchmaker's prompt

### com.amberscreen.timeofday

- **Owner:** Sand & Ink | **State:** in progress (S&I 0.1.7, moon in 0.1.9 prompt) | **Users:** all five
- **Includes:** core asmdef with `ITimeOfDay` (time, day, day length, events); optional driver asmdef (`TimeOfDay`, `DayCycleSettings`, curve-driven sun/light); moon: `MoonPhase` and `MoonIllumination` (0..1) on a 29.53-day cycle, moonrise/moonset shifted by phase
- **Stays in games:** sky/lighting look, how bright moonlight is, Enviro 3 hookup (S&S), shift rules (LWN), phone clock display (Twin Ticks)
- **Interfaces:** `ITimeOfDay`
- **Depends on:** nothing (driver: URP-agnostic lights only)

### com.amberscreen.vehicle

- **Owner:** Sand & Ink | **State:** built | **Users:** S&I, LWN, S&S (adapter only, boats)
- **Includes:** `IVehicleAdapter`, EVP5 adapter, SimDrivetrain, tyres, fuel, engine heat; optional asmdefs: chase camera, instruments (compass, odometer), surface grid (surface types, grip, `ISurfaceProvider`)
- **Stays in games:** vehicle input, teleport, state binder, headlights (S&I); every game's vehicle tuning assets
- **Interfaces:** `IVehicleAdapter`, `ISurfaceProvider`
- **Depends on:** EVP5 (adapter asmdef only)

### com.amberscreen.vehicleextras

- **Owner:** LWN | **State:** built (extract after LWN Gate B) | **Users:** LWN, S&S (enter/exit for boats)
- **Includes:** cargo bay, enter/exit and seat handover, parking zones, bump shake, van camera rig
- **Stays in games:** LWN's van model, job/cargo rules
- **Interfaces:** seat/enter-exit events
- **Depends on:** `com.amberscreen.vehicle` (`IVehicleAdapter`)

### com.amberscreen.floatingorigin

- **Owner:** Snorkel & Sail | **State:** built in both games, merging | **Users:** S&S, S&I
- **Includes:** floating origin (Double3 positions, recentre events), one streaming core for tiles and island scenes, distances as settings
- **Stays in games:** S&I's 2000 m 3x3 tile source and S&S's island scenes (both feed the core as streaming sources)
- **Interfaces:** recentre event, streaming source interface
- **Depends on:** nothing
- **Note:** S&I stops extending its own copy

### com.amberscreen.water

- **Owner:** Snorkel & Sail | **State:** dropped: use owned asset | **Users:** S&S, S&I later
- **Use instead:** KWS Water System (S&S already uses it); Oceanis Pro as an alternative
- **Includes:** `IWaterSurface` only (tiny core asmdef): height, normal, flow at a point
- **Stays in games:** KWS (or other water) adapter, water visuals
- **Interfaces:** `IWaterSurface`
- **Depends on:** nothing

### com.amberscreen.buoyancy

- **Owner:** Snorkel & Sail | **State:** dropped: use owned asset | **Users:** S&S
- **Use instead:** Dynamic Water Physics 2 (NWH)
- **Includes:** boat/object buoyancy points, drag, righting
- **Stays in games:** boat handling and sailing
- **Interfaces:** buoyancy settings asset
- **Depends on:** `com.amberscreen.water`

### com.amberscreen.swim

- **Owner:** Snorkel & Sail | **State:** in progress (S&S 0.0.8) | **Users:** S&S
- **Includes:** swim controller states (surface, underwater, wade), glide and drag, presets, handover to/from the walker
- **Stays in games:** diving/snorkel rules, breath vignette, forced surfacing
- **Interfaces:** swim state events, enable/disable handover
- **Depends on:** `com.amberscreen.water`, `com.amberscreen.meters`

### com.amberscreen.meters

- **Owner:** Snorkel & Sail | **State:** in library, `meters/0.1.0` | **Users:** S&S `meters/0.1.0`, S&I `meters/0.1.0`
- **Includes:** Meter (value, max/capacity, drain and regen/fill, named thresholds, warning/empty/full events, saveable state), CharacterMeters (one set for land and water)
- **Stays in games:** which meters exist and their numbers (stamina, breath, water, radiator), meter UI
- **Interfaces:** Meter, meter events, save state
- **Depends on:** nothing

### com.amberscreen.economy

- **Owner:** LWN | **State:** in library, `0.1.0` tagged (`economy/0.1.0` on cf4ded2); `0.2.0` built, awaiting test | **Users:** none
- **Includes:** `Money` / `EconomyCurrencySettings`, `IWallet` / `Wallet` (Balance, Available, Add, TrySpend, holds, transaction log), `EarningsRecord` / `EarningsLineType`, `WalletSaveState`; temporary `TempSave` (`ISaveStateProvider`, `JsonSaveBackend`); 0.2.0: optional `WalletSaveProvider` for `com.amberscreen.save` (compiles only when save is installed), negative money shown as "-$1.00"
- **Stays in games:** payout rules, job/auction calculators, currency assets, game-specific history
- **Interfaces:** `IWallet`, `Money`, earnings record types, wallet save provider
- **Depends on:** nothing (temp save is local to the package; the save bridge switches on when `com.amberscreen.save` 0.1.0+ is installed)

### com.amberscreen.feedback

- **Owner:** Packages | **State:** in library, `0.1.1` tagged (`feedback/0.1.1` on 5eafd08; latest, recommended) | **Users:** none
- **Includes:** `FeedbackPlayer` (`Play`, `Play(float)`, `Stop`) with a `[SerializeReference]` list of `Feedback` entries; time-scale ramp, hit-stop, camera shake, spring punch, squash and stretch, text pop, gamepad rumble, screen flash, audio one-shot; demo scene menu
- **Stays in games:** which players exist and their tuning
- **Interfaces:** `FeedbackPlayer`, `Feedback`, `IFeedbackClock`, `FeedbackTime`, `FeedbackAccess`
- **Depends on:** `com.unity.ugui` 2.0.0. Optional, each behind its own assembly so the runtime compiles without them: Input System (rumble), `com.amberscreen.settings` 0.2.0, `com.amberscreen.gameshell` 0.1.0, `com.amberscreen.devconsole` 0.5.x (demo HUD), Cinemachine, PrimeTween (`com.kyrylokuzyk.primetween`), TextMesh Pro, URP/HDRP Volume
- **Install:** `https://github.com/amberscreenstudio/packages.git?path=Packages/com.amberscreen.feedback#feedback/0.1.1`

### com.amberscreen.interaction

- **Owner:** Snorkel & Sail | **State:** dropped: use owned asset | **Users:** S&S, LWN, Watchmaker
- **Use instead:** Dialogue System's Selector / ProximitySelector / Usable components; NodeCanvas for logic
- **Includes:** `IInteractable` + interactor: FP ray and 3P proximity, per-object range, nearest target wins (optional priority), dynamic prompt label per state, `CanInteract` (unavailable but visible), focus gained/lost events, press, hold with progress, press and hold on one target, take control (event only), works while carrying, underwater and on moving decks, origin-recentre safe, settable interactor enabled state, global block predicate (dev console)
- **Stays in games:** prompt UI, what each interactable does
- **Interfaces:** `IInteractable`, interactor events
- **Depends on:** Input System (action supplied by the game); no UI or render pipeline

### com.amberscreen.props

- **Owner:** LWN | **State:** built | **Users:** LWN, S&S, Watchmaker
- **Includes:** hinged physics door, on-foot carrying (ParcelCarrier), item damage
- **Stays in games:** LWN's parcel rules and payouts, all prop art
- **Interfaces:** implements `IInteractable` once interaction exists
- **Depends on:** `com.amberscreen.interaction` (later)

### com.amberscreen.charactercontroller

- **Owner:** LWN | **State:** dropped: use owned asset | **Users:** LWN, S&S
- **Use instead:** Kinematic Character Controller (Philippe St-Amand); Unity First Person + Third Person Character Controllers
- **Includes:** the only on-foot walker (KCC), moving-deck support, origin-recentre safe, enable/disable handover API (to swim, vehicles), park and release at the helm
- **Stays in games:** camera feel presets, game input mapping
- **Interfaces:** handover API, movement events
- **Depends on:** Input System, `com.amberscreen.meters` (sprint)

### com.amberscreen.phoneui

- **Owner:** Twin Ticks | **State:** in library, `0.2.3` tagged (`phoneui/0.2.3` on c2af6a9) | **Users:** Twin Ticks `phoneui/0.2.3`
- **Includes:** phone frame, status bar, home screen, messaging, notifications, app host; theme (`PhoneUITheme`); image attachments + viewer; circle-clip avatars; AA rounded-icon clip (no stencil)
- **Stays in games:** every game's apps' content and chats; theme asset `Resources/PhoneUITheme`; fonts; avatars/icons; app ids/colours
- **Interfaces:** `IPhoneApp`, `IChatSource`, `IContactDirectory`, `IDeviceStatusProvider`
- **Depends on:** TMP/uGUI, Input System

### com.amberscreen.modelreview

- **Owner:** Packages | **State:** in library, `0.1.7` tagged (`modelreview/0.1.7` on c6e438d) | **Users:** LWN `modelreview/0.1.2`, Sand & Ink `modelreview/0.1.2`
- **Includes:** review studio built in code (untitled scene), asset browser (one model at a time), tone cycle, tuned URP profile, studio lights, orbit/interior/gamepad camera, waterline, Delivered/Clay/Wireframe, generic read-only material report
- **Stays in games:** the models themselves, game-specific checks
- **Interfaces:** menus, `ModelReviewRig`, `ModelMaterialReport.Build`
- **Depends on:** URP 17.6
- **Note:** supersedes game-local material report menus

### com.amberscreen.phonecamera

- **Owner:** LWN | **State:** built | **Users:** LWN, Twin Ticks
- **Includes:** photo camera as an `IPhoneApp` (capture, preview, gallery hook)
- **Stays in games:** LWN's proof-of-delivery photo rules
- **Interfaces:** `IPhoneApp`
- **Depends on:** `com.amberscreen.phoneui`

### com.amberscreen.dialogue

- **Owner:** Twin Ticks | **State:** dropped: use owned asset | **Users:** Twin Ticks, Watchmaker, LWN, S&I
- **Use instead:** Pixel Crushers Dialogue System for Unity (Love/Hate for relationships)
- **Includes:** thin Pixel Crushers Dialogue System wrapper: start conversations, localisation, save bridge
- **Stays in games:** all conversations and story content
- **Interfaces:** start/end conversation API, save bridge
- **Depends on:** Pixel Crushers Dialogue System, `com.amberscreen.save` (save bridge)
- **Note:** scripted dialogue only; LLM chat is `com.amberscreen.llmchat`

### com.amberscreen.llmclassifier

- **Owner:** Twin Ticks | **State:** in progress (Twin Ticks 0.0.20) | **Users:** Twin Ticks
- **Includes:** LLMUnity reply classifier, LoRA fine-tune pipeline, `IReplyClassifier` (text in, `ReplyClassification`: state, target, confidence out)
- **Stays in games:** Twin Ticks' reply states and training data
- **Interfaces:** `IReplyClassifier`, `ReplyClassification`
- **Depends on:** LLMUnity

### com.amberscreen.llmchat

- **Owner:** Twin Ticks | **State:** `0.2.1` tagged (`llmchat/0.2.1` on 29b7213) | **Users:** Twin Ticks `llmchat/0.2.1`
- **Includes:** LLM character chat runner: persona assets, history window, single final Chunk, seen/typing timing assets, runner events (seen, typing, chunk, done); reply validator; example picker; model ladder; cross-speaker repeat check, live-history validation
- **Stays in games:** conversation director, story beats, personas' content, pacing, the PhoneUI adapter onto `IChatSource`
- **Interfaces:** `ILLMChatBackend`, runner events
- **Depends on:** nothing in core; LLMUnity only in a separate backend asmdef (`LLMUnityChatBackend`). No phoneui reference.

### com.amberscreen.navigation

- **Owner:** Packages | **State:** in library, `0.4.0` tagged (`navigation/0.4.0`, reset to road) | **Users:** none
- **Includes:** opt-in heading/bearing compass strip, marker registry, ordered next-stop data (`NavigationRoute`, `RouteStop`), co-driver pace notes, optional route ribbon (`RoutePath`, `RouteRibbonUI`, `RouteRibbonWorld`), reset to road from 0.4.0 (`RoadResetter`: back on the nearest road or the last on-road point, stopped, facing along the road, with lift and lane offset); one global `NavigationHud.Visible` switch
- **Stays in games:** maps and route finding, EasyRoads (or other road-network) adapters, job/route content, marker choices, fonts, HUD placement, the player/vehicle reference transform
- **Interfaces:** `HeadingSource`, `MarkerRegistry`, `NavigationHud`, `NavigationRoute`, `RoutePath`, `PaceNoteFeed`, `RouteRibbonUI`, `RouteRibbonWorld`, `IRoadSource`, `RoadPolyline`, `RoadResetter`, `RoadReset`
- **Depends on:** uGUI (UnityEngine.UI.Text, not TMP)

### com.amberscreen.audio

- **Owner:** Watchmaker | **State:** dropped: use owned asset | **Users:** Watchmaker, LWN
- **Use instead:** SoundManagerPro 3, Ambient Sounds (Procedural Worlds), Universal Sound FX for content
- **Includes:** audio setup on Universal Sound FX: mixer groups, volume settings, one-shot and loop helpers
- **Stays in games:** all sound choices and music
- **Interfaces:** audio settings asset, play helpers
- **Depends on:** Universal Sound FX

### com.amberscreen.gameshell

- **Owner:** Watchmaker | **State:** in library, `0.1.0` tagged (`gameshell/0.1.0` on fa396b1; latest, recommended) | **Users:** all five
- **Includes:** `GameShell.Boot`, scene changes with fades and autosave (`SceneFlow`), pause menu (`PauseFrame`: pauses time and audio, cursor restore, clickable at timeScale 0, save/load slot pages, fit-to-screen panel, live text size, game buttons), version label with load warning, `BlocksGameplay` / blockers / escape guards, UI theme asset, Find Missing References editor tool
- **Stays in games:** menu content and art, the game's keys, what is saved, wiring to settings / inspect / dev console
- **Interfaces:** `GameShell` (boot, hooks, blocked check), `SceneFlow` API, `PauseFrame`, `GameShellTheme`, `GameShellSettings` (Resources `AmberScreenGameShellSettings`)
- **Depends on:** `com.amberscreen.save`, uGUI, Input System (no TMP)
- **Note:** the version label overlaps `com.amberscreen.versioning`; it moves there when versioning is extracted. The central key list stays in games for now (only the pause key is a setting).

### com.amberscreen.encounters

- **Owner:** Sand & Ink | **State:** dropped: use owned asset | **Users:** open
- **Use instead:** game-side logic; Core GameKit (spawning/pooling) and NodeCanvas available
- **Includes:** rule-based weighted encounter director
- **Stays in games:** the encounters themselves
- **Interfaces:** encounter rule assets, director events
- **Depends on:** nothing

### com.amberscreen.settings

- **Owner:** Packages | **State:** in library, `0.3.0` untagged (built, awaiting test); `0.2.0` tagged (`settings/0.2.0` on fa396b1); `0.1.1` still tagged | **Users:** Time & Tension `settings/0.1.1`; intended for all five
- **Includes:** graphics (quality level, resolution, display mode, vSync, frame limit), audio (master/music/effects through AudioMixer exposed parameters), controls (mouse sensitivity, invert Y, optional Input System rebinding), JSON save in persistentDataPath applied on startup, Steam Deck detection with a first-run low preset at 30 FPS (picked by quality name, default "Performant"), plain uGUI menu built in code (no TMP, pipeline neutral); 0.2.0: game-defined options saved with the rest, text size 75-160%, theme asset (colours, font, title), sort order 1010, Esc-consumed signal, one-time import of old prefs; 0.3.0: `AddCustomButton` action row with a live label
- **Stays in games:** the pause menu that opens it, what each game-defined option does, camera code that reads sensitivity/invert
- **Interfaces:** `GameSettings` static API (incl. `AddCustom*`, `TextScale`, `ImportLegacyOnce`), `SettingsProfile` (Resources `AmberScreenSettingsProfile`), `SettingsMenu` (`AnyOpen`, `ConsumedCloseThisFrame`), `SettingsMenuTheme`, `SteamDeckDetector`, `ISettingsApplier`
- **Depends on:** uGUI; Input System optional

### com.amberscreen.inspect

- **Owner:** Packages | **State:** in library, `0.1.0` tagged (`inspect/0.1.0`); `0.2.0` built, awaiting test | **Users:** Time & Tension `inspect/0.1.0`; any game with found objects or documents
- **Includes:** close-up inspection viewer: `Inspect(Transform)` to a hold point in front of the camera, drag/stick rotation, clamped zoom, `InspectHotspot` labelled spots with next/previous focus, exact restore of parent/pose/layers/physics; events for player controls and background dim; 0.2.0: hold/zoom distances from the object's size (`fitToBounds`), zoom-changed event, Esc-consumed signal (`AnyInspecting`, `ConsumedCloseThisFrame`)
- **Stays in games:** what can be inspected, pick-up prompts, spot texts, background dim/blur, game-only actions on the object
- **Interfaces:** `InspectViewer` API and events, `InspectHotspot`, `Inspectable`
- **Depends on:** nothing (Input System optional)

### com.amberscreen.vehiclewater

- **Owner:** Packages | **State:** in library, `0.1.0` tagged (`vehiclewater/0.1.0`) | **Users:** Sand & Ink, LWN (none yet)
- **Includes:** water ingress: intake depth stalls the engine, cabin floods over time (0..1), vehicle stopped with extra damping and braking, slow drain, restart only when drained and the game allows
- **Stays in games:** the water adapter (KWS etc.) and the vehicle adapter, sounds, effects, ignition prompt, what happens to a flooded vehicle
- **Interfaces:** `IWaterHeightProvider` (`FlatWaterPlane` default), `IVehicleEngineControl`, `VehicleWaterIngress` events, `WaterIngressModel`
- **Depends on:** nothing (no water or vehicle asset; adapters are README text only)

## Game-specific (no check needed)

- **Sand & Ink:** paper map, dead reckoning, map HUD and landmarks; surface debug view; vehicle input, teleport and the state binder; claims and recording; headlights; top-left debug overlay stack
- **Snorkel & Sail:** diving and snorkelling rules, sailing and boat handling, the dive shop economy and customers, the walkable cabin layout, the bunk sleep trigger, breath vignette and forced surfacing
- **LWN:** the job loop and job generator, payout, the doorstep ledger, delivery and photo rules
- **The Watchmaker Shop:** bench and tools, calibre profiles, the fault library, spares and billing, cleaning, oiling, the demagnetiser, regulation, casing, the final test, the counter room, the school
- **Twin Ticks:** the game master, the live-chat conversation director, reply states, relationship meters, personas and story content, demo chat and reply timing
- Every game's own console commands

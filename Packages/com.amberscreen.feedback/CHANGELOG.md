# Changelog

## 0.1.1

- Reduce shake and reduce flashes scale the effect (default 25%) instead of cutting it. `ReducedShakeStrength` and `ReducedFlashStrength` are settable in code. A reduced flash lasts at least 0.3 seconds.
- Creating the demo scene warns and returns when a loaded scene is dirty. It no longer opens a save dialog.
- Overlapping rumbles share the motors. The louder low and high values win, and the motors return to 0 when the last rumble stops.
- Use Impulse emits a Cinemachine impulse and leaves the transform still when an Impulse Source is found. With no source, the transform shakes and one warning is logged per player. The demo leaves Use Impulse off.

## 0.1.0

- Feedback player with a mixed list of effects. `Play()`, `Play(float intensity)` and `Stop()`.
- Replaceable clock. Hit-stop and slow-motion multiply, and a game that already owns `Time.timeScale` can keep it.
- Time-scale ramp, hit-stop, camera shake, spring punch, squash and stretch, text pop, gamepad rumble, screen flash and an audio one-shot.
- Optional bridges, compiled only when that package is installed: settings, gameshell pause, dev HUD, Input System, TextMesh Pro, URP/HDRP Volume, Cinemachine Impulse, PrimeTween.

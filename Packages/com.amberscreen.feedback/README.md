# Amber Screen Feedback

Small game-feel player. One component holds a list of effects. Games call `Play(float intensity)`. Nothing ticks while every player is idle.

This is presentation only. It does not change game rules. Time-scale changes go through `IFeedbackClock`, not through a feedback writing `Time.timeScale` itself.

## Add a player

1. Add `FeedbackPlayer` to an object.
2. Set intensity, initial delay, cooldown, chance (0–100) and the duration multiplier.
3. Add feedbacks. Each one has enabled, label, initial delay, duration, cooldown, chance, intensity and Unscaled (it may start and tick while paused).

```csharp
impact.Play();       // full intensity
impact.Play(0.5f);   // half amplitude, rumble, flash, punch and shake
impact.Stop();
```

`Play(0)` does nothing. The scale on an entry is player intensity × entry intensity × the value passed to `Play`.

## Clock

`FeedbackTime.Clock` is the default. It keeps the game's scale and writes:

`Time.timeScale = gameScale * product(feedback factors)`

Slow motion at 0.3 and a hit-stop at 0 multiply to 0. When the hit-stop ends, the scale returns to the slow motion, then to the game scale. Each effect clears its factor on `Stop()`, on disable and when it finishes.

The default clock does not write `Time.timeScale` while paused, so a pause menu that sets the scale to 0 is left alone.

A game that already owns time scale replaces the clock before play and applies the product itself:

```csharp
FeedbackTime.Clock = myClock;
float scale = myGameScale * FeedbackTime.Clock.FeedbackFactor;
```

## Pause and settings

Paused feedbacks do not start or advance unless Unscaled. Pause comes from `FeedbackAccess.IsPaused`, or from gameshell when that package is installed (`PauseFrame` / `GameShell.BlocksGameplay`).

These static hooks always exist:

- `FeedbackAccess.RumbleMultiplier` (0–1, default 1)
- `FeedbackAccess.ReduceScreenShake` and `FeedbackAccess.ReducedShakeStrength` (0–1, default 0.25)
- `FeedbackAccess.ReduceFlashes` and `FeedbackAccess.ReducedFlashStrength` (0–1, default 0.25)

With reduce shake on, shake amplitude (the local offset and a Cinemachine impulse) is multiplied by `ReducedShakeStrength`. With reduce flashes on, the flash alpha and the volume pulse are multiplied by `ReducedFlashStrength`, and a flash shorter than 0.3 seconds is stretched to 0.3 seconds so it does not strobe. Games can change both strengths in code. The settings toggles only switch the flags.

When settings is installed it also adds the slider `feedback.rumble` ("Rumble") and the toggles `feedback.reduceShake` and `feedback.reduceFlashes`.

## Optional packages

The runtime compiles with none of these. A bridge assembly turns on only when the package is installed.

- **PrimeTween** (`com.kyrylokuzyk.primetween`): punch uses PrimeTween. Without it, punch is a built-in damped spring.
- **Cinemachine**: a shake with Use Impulse calls `GenerateImpulse` when a `CinemachineImpulseSource` is on the target or a parent, and does not also move that transform. Impulse needs an Impulse Listener. If no source is found, the transform shakes and one warning is logged for that player. For a normal camera, shake a child rig rather than the camera controller. The demo leaves Use Impulse off.
- **Input System**: rumble uses `Gamepad.SetMotorSpeeds`. No package, or no gamepad, means the motors stay at rest.
- **TextMesh Pro**: text pop can fade TMP as well as `UnityEngine.UI.Text`.
- **URP / HDRP Volume**: a flash can pulse an assigned Volume weight. The default flash is a full-screen uGUI Image.
- **Dev console**: the demo writes a Feedback section on the HUD. F2 toggles that rail. There is no extra debug panel.

## Squash and stretch

Squash scales one axis and shrinks the other two so the volume stays the same. Target a child whose local scale is (1, 1, 1).

## Inspector

Player: intensity, initial delay, cooldown, chance, duration multiplier.

Every entry: enabled, label, initial delay, duration, cooldown, chance, intensity, Unscaled.

Shake: duration, amplitude, frequency, direction, curve, Use Impulse. A frequency of 0 holds the offset along the direction (useful for tests). The target falls back to `Camera.main`. Use Impulse skips that offset when a source receives the impulse.

Hit-stop: duration. The freeze is a clock factor of 0 (or a little above 0 when intensity is below 1) and it is counted in unscaled time so it can end while the game is frozen. It still will not start during pause unless Unscaled.

Ramp: target scale, ease in, hold, ease out, curves. Those three times are the timeline; the entry duration and the player duration multiplier scale them together. The ramp is one clock factor and it advances in unscaled time so it can finish during the slow motion it causes.

Flash: colour, peak alpha, duration, curve, optional Volume.

Rumble: duration, low curve, high curve. Overlapping rumbles share the motors and keep the louder low and high values. The motors return to 0 when the last rumble stops.

Punch: target, position and/or scale, strength, frequency, damping, axes. It settles back and restores the start pose on stop. RectTransforms punch `anchoredPosition`.

Squash: target, axis, strength, duration.

Text pop: target, punch strength, fade duration. Fades `Text`, a `CanvasGroup` on the same object, and TMP when that package is present.

Audio: clip, volume min/max, pitch min/max. No clip does nothing.

In play mode the player inspector has a Preview button.

## Roadmap

Not started. Later versions can add:

- **0.2.0 Camera:** zoom / FOV, ortho size, Cinemachine impulse, dutch and transitions, fade.
- **0.3.0 Lights and post-processing:** light intensity and colour, URP/HDRP Volume bloom, vignette, chromatic aberration, colour adjustments, depth of field, volume weight blend (SRP Volume only).
- **0.4.0 Audio:** AudioSource volume, pitch and pan tweens, mixer snapshot transition, filter tweens.
- **0.5.0 Sequencing:** pause and holding pause, looper, player chain, play other players, Unity events, random weighted events.
- **0.6.0 Objects and physics:** set active, enable a behaviour, instantiate, particles, VFX Graph, rigidbody and explosion force, float and property controller.
- **Later, as needed:** animator parameter, crossfade and speed, sprite-sheet animation.

Skipped: MMSoundManager items, Post Processing Stack v2 items, Lofelt haptic clips.

## Sandbox test

Close Unity if the Sandbox is open. Open `E:\Unity Projects\Packages\Sandbox` in Unity 6000.6.6f1 and wait until the spinner in the bottom-right corner stops. The Console tab at the bottom should show no red errors.

1. In the top menu bar, click **Window > General > Test Runner**. Click the **EditMode** tab, then **Run All**. Everything should be green. If anything is red, note which group.
2. Click **Tools > AmberScreen > Feedback > Create Feedback Demo Scene**, then press **Play** (the triangle at the top centre).
3. Press **F2** if the left debug rail is closed. A Feedback section shows on the left. The only other on-screen UI is the demo buttons.
4. Click **Impact**. The view shakes, and a connected gamepad rumbles. The HUD shows the values, then they return to rest.
5. Click **Hit-stop**. The cube freezes briefly, then continues. The HUD clock factor drops and returns.
6. Click **Slow motion**. The cube eases into and out of slow motion. Click **Hit-stop** during it: it freezes, then continues in slow motion (not full speed) until the ramp ends.
7. Click **Punch** and **Squash**. The cube overshoots and settles back. Click **Text pop**. The label punches and fades.
8. Click **Flash**. A colour overlay flashes and clears. Turn on **Reduce flashes** and the flash stays visible, dimmer, and at least 0.3 seconds. **Reduce shake** makes Impact smaller and still visible.
9. Click **Half impact**. Shake and rumble are clearly weaker than step 4.
10. Press **Play** to stop. The Console still has no red errors.

Keys 1–9 play the same buttons in order. `0` toggles reduce shake. `-` toggles reduce flashes.

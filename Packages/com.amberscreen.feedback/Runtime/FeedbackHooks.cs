using System;
using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Filled by optional assemblies (Input System, settings, gameshell, dev console,
    /// Cinemachine, PrimeTween, TMP, SRP Volume). Null means that package is not installed.
    /// </summary>
    public static class FeedbackHooks
    {
        public static Action<float, float> SetMotors;
        public static Func<bool> IsShellPaused;
        /// <summary>Returns true when an Impulse Source received the velocity.</summary>
        public static Func<Component, Vector3, bool> Impulse;
        public static Action<UnityEngine.Object, float> SetVolumeWeight;
        public static Func<UnityEngine.Object, float> GetVolumeWeight;
        public static Action<Component, float> SetTextAlpha;
        public static Func<Transform, Vector3, Vector3, float, float, bool> TryPrimePunch;
        public static Action<Transform> StopPrime;
        public static Action<string, string, Func<string>, int> HudSet;
        public static Action<string> HudClear;
        public static Func<string, bool> WasPressed;
    }
}

using System;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Static hooks that always exist, with or without the settings package.
    /// Settings (when installed) writes the rumble slider and the reduce toggles into these.
    /// </summary>
    public static class FeedbackAccess
    {
        /// <summary>0–1 multiplier on gamepad motors. Default 1.</summary>
        public static float RumbleMultiplier = 1f;

        public static bool ReduceScreenShake;
        public static bool ReduceFlashes;

        /// <summary>0–1. Shake amplitude while <see cref="ReduceScreenShake"/> is on. Default 0.25.</summary>
        public static float ReducedShakeStrength = 0.25f;

        /// <summary>0–1. Flash alpha and volume pulse while <see cref="ReduceFlashes"/> is on. Default 0.25.</summary>
        public static float ReducedFlashStrength = 0.25f;

        /// <summary>When set, this decides pause instead of the gameshell bridge.</summary>
        public static Func<bool> IsPaused;

        /// <summary>0–1. Tests replace this so chance is deterministic.</summary>
        public static Func<float> Random01 = () => UnityEngine.Random.value;

        /// <summary>Unscaled clock for cooldowns. Tests replace this.</summary>
        public static Func<float> NowUnscaled = () => UnityEngine.Time.unscaledTime;

        public static float LastRumbleLow { get; internal set; }
        public static float LastRumbleHigh { get; internal set; }

        internal static float Clamp01(float value)
        {
            if (value < 0f)
                return 0f;
            if (value > 1f)
                return 1f;
            return value;
        }

        public static void ApplyMotors(float low, float high)
        {
            LastRumbleLow = low;
            LastRumbleHigh = high;
            FeedbackHooks.SetMotors?.Invoke(low, high);
        }

        internal static void ResetForTests()
        {
            RumbleMultiplier = 1f;
            ReduceScreenShake = false;
            ReduceFlashes = false;
            ReducedShakeStrength = 0.25f;
            ReducedFlashStrength = 0.25f;
            RumbleFeedback.ResetMix();
            IsPaused = null;
            Random01 = () => UnityEngine.Random.value;
            NowUnscaled = () => UnityEngine.Time.unscaledTime;
            LastRumbleLow = 0f;
            LastRumbleHigh = 0f;
        }
    }
}

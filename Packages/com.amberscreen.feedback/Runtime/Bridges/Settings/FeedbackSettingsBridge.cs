using System;
using AmberScreen.Settings;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackSettingsBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            try
            {
                GameSettings.AddCustomSlider(
                    "feedback.rumble", "Rumble", 0f, 1f, 1f,
                    value => FeedbackAccess.RumbleMultiplier = value);
                GameSettings.AddCustomToggle(
                    "feedback.reduceShake", "Reduce screen shake", false,
                    value => FeedbackAccess.ReduceScreenShake = value, "Accessibility");
                GameSettings.AddCustomToggle(
                    "feedback.reduceFlashes", "Reduce flashes", false,
                    value => FeedbackAccess.ReduceFlashes = value, "Accessibility");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}

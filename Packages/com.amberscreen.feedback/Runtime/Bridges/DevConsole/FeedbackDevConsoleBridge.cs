using AmberScreen.Dev;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackDevConsoleBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.HudSet = (section, label, value, order) => DevHud.SetLine(section, label, value, order);
            FeedbackHooks.HudClear = section => DevHud.ClearSection(section);
        }
    }
}

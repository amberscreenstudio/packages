using AmberScreen.GameShell;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackGameShellBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.IsShellPaused = () =>
                PauseFrame.IsOpen || global::AmberScreen.GameShell.GameShell.BlocksGameplay;
        }
    }
}

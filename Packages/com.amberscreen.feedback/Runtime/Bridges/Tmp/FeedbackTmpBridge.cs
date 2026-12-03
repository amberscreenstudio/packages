using TMPro;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackTmpBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.SetTextAlpha = (component, alpha) =>
            {
                if (component is TMP_Text text)
                    text.alpha = alpha;
            };
        }
    }
}

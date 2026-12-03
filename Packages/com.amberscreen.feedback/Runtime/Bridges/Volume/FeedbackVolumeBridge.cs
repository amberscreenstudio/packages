using UnityEngine;
using UnityEngine.Rendering;

namespace AmberScreen.Feedback
{
    static class FeedbackVolumeBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.GetVolumeWeight = volume => volume is Volume typed ? typed.weight : 1f;
            FeedbackHooks.SetVolumeWeight = (volume, weight) =>
            {
                if (volume is Volume typed)
                    typed.weight = weight;
            };
        }
    }
}

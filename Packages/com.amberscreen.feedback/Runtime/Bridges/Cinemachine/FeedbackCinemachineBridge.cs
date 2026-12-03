using Unity.Cinemachine;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackCinemachineBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.Impulse = (component, velocity) =>
            {
                if (component == null)
                    return false;
                var source = component.GetComponent<CinemachineImpulseSource>();
                if (source == null)
                    source = component.GetComponentInParent<CinemachineImpulseSource>();
                if (source == null)
                    return false;
                source.GenerateImpulse(velocity);
                return true;
            };
        }
    }
}

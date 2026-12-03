using PrimeTween;
using UnityEngine;

namespace AmberScreen.Feedback
{
    static class FeedbackPrimeTweenBridge
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Install()
        {
            FeedbackHooks.TryPrimePunch = Punch;
            FeedbackHooks.StopPrime = transform => Tween.StopAll(transform);
        }

        static bool Punch(Transform target, Vector3 position, Vector3 scale, float frequency, float duration)
        {
            if (target == null)
                return false;
            float length = duration > 0.0001f ? duration : 0.25f;
            float cycles = frequency > 0.01f ? frequency : 8f;
            bool played = false;
            if (position.sqrMagnitude > 0.0000001f)
            {
                Tween.PunchLocalPosition(target, position, length, cycles);
                played = true;
            }

            if (scale.sqrMagnitude > 0.0000001f)
            {
                Tween.PunchScale(target, scale, length, cycles);
                played = true;
            }

            return played;
        }
    }
}

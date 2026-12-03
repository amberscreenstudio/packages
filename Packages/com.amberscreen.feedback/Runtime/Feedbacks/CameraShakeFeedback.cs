using System.Collections.Generic;
using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class CameraShakeFeedback : Feedback
    {
        public Transform target;
        public float amplitude = 0.25f;
        public float frequency = 18f;
        public Vector3 direction = Vector3.right;
        public AnimationCurve amplitudeCurve;
        public bool useImpulse;

        static readonly HashSet<FeedbackPlayer> s_WarnedPlayers = new HashSet<FeedbackPlayer>();

        Vector3 m_Base;
        bool m_HasBase;
        bool m_Local = true;
        float m_Time;
        Transform m_Resolved;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Local = true;
            m_HasBase = false;
            m_Resolved = Resolve();
            if (useImpulse)
            {
                bool sent = false;
                if (m_Resolved != null && FeedbackHooks.Impulse != null)
                    sent = FeedbackHooks.Impulse(m_Resolved, Direction() * ScaledAmplitude(scale, 1f));
                if (sent)
                {
                    m_Local = false;
                    return;
                }

                WarnOnce();
            }

            if (m_Resolved != null)
            {
                m_Base = m_Resolved.localPosition;
                m_HasBase = true;
            }
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            if (!m_Local)
                return false;

            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            float u = m_Time / length;
            if (u >= 1f)
            {
                Restore();
                return false;
            }

            if (m_Resolved == null || !m_HasBase)
                return true;

            float curve = amplitudeCurve != null && amplitudeCurve.length > 0 ? amplitudeCurve.Evaluate(u) : 1f;
            float amp = ScaledAmplitude(scale, curve);
            Vector3 offset = frequency <= 0.0001f
                ? Direction() * amp
                : Direction() * (amp * Mathf.Sin(m_Time * frequency * (Mathf.PI * 2f)));
            m_Resolved.localPosition = m_Base + offset;
            return true;
        }

        float ScaledAmplitude(float scale, float curve)
        {
            float amp = amplitude * scale * curve;
            if (FeedbackAccess.ReduceScreenShake)
                amp *= FeedbackAccess.Clamp01(FeedbackAccess.ReducedShakeStrength);
            return amp;
        }

        void WarnOnce()
        {
            if (!s_WarnedPlayers.Add(Owner))
                return;
            Debug.LogWarning("Camera shake asked for a Cinemachine Impulse, but no Impulse Source was found. Shaking the transform instead.", Owner);
        }

        protected override void OnStop() => Restore();

        void Restore()
        {
            if (m_HasBase && m_Resolved != null)
                m_Resolved.localPosition = m_Base;
            m_HasBase = false;
            m_Resolved = null;
        }

        Vector3 Direction()
        {
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.right;
        }

        Transform Resolve()
        {
            if (target != null)
                return target;
            var cam = Camera.main;
            return cam != null ? cam.transform : null;
        }
    }
}

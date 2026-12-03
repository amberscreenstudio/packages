using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class PunchFeedback : Feedback
    {
        public Transform target;
        public bool punchPosition = true;
        public bool punchScale = true;
        public Vector3 positionStrength = new Vector3(0.2f, 0.2f, 0f);
        public Vector3 scaleStrength = new Vector3(0.2f, 0.2f, 0.2f);
        public float frequency = 6f;
        public float damping = 0.5f;
        public Vector3 axes = Vector3.one;

        Vector3 m_BasePos;
        Vector3 m_BaseScale;
        bool m_Rect;
        bool m_HasBase;
        bool m_Prime;
        float m_Time;
        DampedSpring m_Pos;
        DampedSpring m_Scale;
        Transform m_Target;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Prime = false;
            m_Target = target != null ? target : (Owner != null ? Owner.transform : null);
            if (m_Target == null)
            {
                m_HasBase = false;
                return;
            }

            Capture();
            Vector3 pos = punchPosition ? Vector3.Scale(positionStrength * scale, axes) : Vector3.zero;
            Vector3 scl = punchScale ? Vector3.Scale(scaleStrength * scale, axes) : Vector3.zero;
            if (FeedbackHooks.TryPrimePunch != null &&
                FeedbackHooks.TryPrimePunch(m_Target, pos, scl, frequency, effectDuration))
            {
                m_Prime = true;
                return;
            }

            float hz = frequency < 0.01f ? 0.01f : frequency;
            float kick = hz * 4f;
            m_Pos.Kick(pos * kick, hz, damping);
            m_Scale.Kick(scl * kick, hz, damping);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float limit = Duration <= 0.05f ? 1f : Duration * 4f;
            if (m_Prime)
            {
                if (m_Time >= (Duration <= 0.0001f ? 0.25f : Duration))
                {
                    Restore();
                    return false;
                }

                return true;
            }

            m_Pos.Tick(dt);
            m_Scale.Tick(dt);
            ApplyOffsets();
            bool settled = m_Time > 0.02f && m_Pos.Settled(0.00001f) && m_Scale.Settled(0.00001f);
            if (settled || m_Time >= limit)
            {
                Restore();
                return false;
            }

            return true;
        }

        protected override void OnStop() => Restore();

        void Capture()
        {
            m_Rect = m_Target is RectTransform;
            m_BaseScale = m_Target.localScale;
            if (m_Rect)
            {
                Vector2 anchored = ((RectTransform)m_Target).anchoredPosition;
                m_BasePos = new Vector3(anchored.x, anchored.y, 0f);
            }
            else
            {
                m_BasePos = m_Target.localPosition;
            }

            m_HasBase = true;
        }

        void ApplyOffsets()
        {
            if (!m_HasBase || m_Target == null)
                return;
            if (m_Rect)
                ((RectTransform)m_Target).anchoredPosition = new Vector2(m_BasePos.x + m_Pos.value.x, m_BasePos.y + m_Pos.value.y);
            else
                m_Target.localPosition = m_BasePos + m_Pos.value;
            m_Target.localScale = m_BaseScale + m_Scale.value;
        }

        void Restore()
        {
            if (m_Prime && m_Target != null)
                FeedbackHooks.StopPrime?.Invoke(m_Target);
            if (m_HasBase && m_Target != null)
            {
                if (m_Rect)
                    ((RectTransform)m_Target).anchoredPosition = new Vector2(m_BasePos.x, m_BasePos.y);
                else
                    m_Target.localPosition = m_BasePos;
                m_Target.localScale = m_BaseScale;
            }

            m_HasBase = false;
            m_Prime = false;
        }
    }
}

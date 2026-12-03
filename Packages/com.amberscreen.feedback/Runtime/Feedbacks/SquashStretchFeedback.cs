using UnityEngine;

namespace AmberScreen.Feedback
{
    /// <summary>
    /// Scales one axis and shrinks the other two so the volume stays the same.
    /// Target a child whose local scale is (1, 1, 1).
    /// </summary>
    [System.Serializable]
    public sealed class SquashStretchFeedback : Feedback
    {
        public Transform target;
        public Vector3 axis = Vector3.up;
        public float strength = 0.35f;

        Vector3 m_Base = Vector3.one;
        bool m_HasBase;
        float m_Time;
        Transform m_Target;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Target = target != null ? target : (Owner != null ? Owner.transform : null);
            if (m_Target == null)
            {
                m_HasBase = false;
                return;
            }

            m_Base = m_Target.localScale;
            m_HasBase = true;
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            float u = m_Time / length;
            if (u >= 1f)
            {
                Restore();
                return false;
            }

            if (!m_HasBase || m_Target == null)
                return true;

            float k = 1f + strength * scale * Mathf.Sin(Mathf.PI * Mathf.Clamp01(u));
            if (k < 0.01f)
                k = 0.01f;
            float inv = 1f / Mathf.Sqrt(k);
            Vector3 n = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.up;
            float nx = n.x * n.x;
            float ny = n.y * n.y;
            float nz = n.z * n.z;
            var mul = new Vector3(
                Mathf.Lerp(inv, k, nx),
                Mathf.Lerp(inv, k, ny),
                Mathf.Lerp(inv, k, nz));
            m_Target.localScale = Vector3.Scale(m_Base, mul);
            return true;
        }

        protected override void OnStop() => Restore();

        void Restore()
        {
            if (m_HasBase && m_Target != null)
                m_Target.localScale = m_Base;
            m_HasBase = false;
            m_Target = null;
        }
    }
}

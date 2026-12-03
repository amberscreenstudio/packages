using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class TextPopFeedback : Feedback
    {
        public Component target;
        public float punchStrength = 0.25f;
        public float fadeDuration = 0.2f;

        Vector3 m_BaseScale = Vector3.one;
        float m_BaseAlpha = 1f;
        bool m_HasBase;
        float m_Time;
        DampedSpring m_Spring;
        Transform m_Transform;
        Text m_Text;
        CanvasGroup m_Group;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Text = null;
            m_Group = null;
            m_Transform = null;
            if (target != null)
            {
                m_Transform = target.transform;
                m_Text = target as Text;
                if (m_Text == null)
                    m_Text = target.GetComponent<Text>();
                m_Group = target as CanvasGroup;
                if (m_Group == null)
                    m_Group = target.GetComponent<CanvasGroup>();
            }

            if (m_Transform != null)
            {
                m_BaseScale = m_Transform.localScale;
                m_HasBase = true;
            }
            else
            {
                m_HasBase = false;
            }

            m_BaseAlpha = ReadAlpha();
            float hz = 6f;
            m_Spring.Kick(Vector3.one * (punchStrength * scale * hz * 4f), hz, 0.45f);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            if (m_Time >= length)
            {
                Restore();
                return false;
            }

            m_Spring.Tick(dt);
            if (m_HasBase && m_Transform != null)
                m_Transform.localScale = m_BaseScale + m_Spring.value;

            float fade = 0f;
            if (fadeDuration > 0.0001f)
            {
                float start = length - fadeDuration;
                if (start < 0f)
                    start = 0f;
                if (m_Time > start)
                    fade = fadeDuration <= 0.0001f ? 1f : (m_Time - start) / fadeDuration;
                if (fade > 1f)
                    fade = 1f;
            }

            WriteAlpha(Mathf.Lerp(m_BaseAlpha, 0f, fade));
            return true;
        }

        protected override void OnStop() => Restore();

        void Restore()
        {
            if (m_HasBase && m_Transform != null)
                m_Transform.localScale = m_BaseScale;
            WriteAlpha(m_BaseAlpha);
            m_HasBase = false;
        }

        float ReadAlpha()
        {
            if (m_Group != null)
                return m_Group.alpha;
            if (m_Text != null)
                return m_Text.color.a;
            return 1f;
        }

        void WriteAlpha(float alpha)
        {
            if (m_Group != null)
                m_Group.alpha = alpha;
            if (m_Text != null)
            {
                var color = m_Text.color;
                color.a = alpha;
                m_Text.color = color;
            }

            if (target != null)
                FeedbackHooks.SetTextAlpha?.Invoke(target, alpha);
        }
    }
}

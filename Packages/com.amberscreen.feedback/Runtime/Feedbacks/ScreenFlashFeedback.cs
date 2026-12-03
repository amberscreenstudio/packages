using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class ScreenFlashFeedback : Feedback
    {
        public Image image;
        public Color colour = Color.white;
        public float peakAlpha = 0.7f;
        public AnimationCurve alphaCurve;
        public Object volume;

        Color m_BaseColour;
        float m_BaseWeight = 1f;
        bool m_HasImage;
        bool m_HasWeight;
        float m_Time;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_HasImage = image != null;
            if (m_HasImage)
            {
                m_BaseColour = image.color;
                image.enabled = true;
            }

            m_HasWeight = volume != null && FeedbackHooks.GetVolumeWeight != null;
            if (m_HasWeight)
                m_BaseWeight = FeedbackHooks.GetVolumeWeight(volume);
            Write(0f, scale);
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

            Write(u, scale);
            return true;
        }

        protected override void OnStop() => Restore();

        void Write(float u, float scale)
        {
            float curve = alphaCurve != null && alphaCurve.length > 0
                ? alphaCurve.Evaluate(u)
                : (u < 0.2f ? u / 0.2f : (1f - u) / 0.8f);
            float alpha = peakAlpha * scale * curve;
            if (FeedbackAccess.ReduceFlashes || alpha < 0f)
                alpha = 0f;
            if (alpha > 1f)
                alpha = 1f;

            if (image != null)
            {
                var color = colour;
                color.a = alpha;
                image.color = color;
            }

            if (volume != null && FeedbackHooks.SetVolumeWeight != null)
            {
                float weight = m_HasWeight ? Mathf.Lerp(m_BaseWeight, Mathf.Max(m_BaseWeight, alpha), alpha) : alpha;
                FeedbackHooks.SetVolumeWeight(volume, weight);
            }
        }

        void Restore()
        {
            if (m_HasImage && image != null)
                image.color = m_BaseColour;
            if (m_HasWeight && volume != null)
                FeedbackHooks.SetVolumeWeight?.Invoke(volume, m_BaseWeight);
            m_HasImage = false;
            m_HasWeight = false;
        }
    }
}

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

        const float ReducedMinimum = 0.3f;

        Color m_BaseColour;
        float m_BaseWeight = 1f;
        bool m_HasImage;
        bool m_HasWeight;
        float m_Time;
        float m_Length;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Length = effectDuration <= 0.0001f ? 0.0001f : effectDuration;
            if (FeedbackAccess.ReduceFlashes && m_Length < ReducedMinimum)
                m_Length = ReducedMinimum;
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
            float length = m_Length <= 0.0001f ? 0.0001f : m_Length;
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
            if (alpha < 0f)
                alpha = 0f;
            if (FeedbackAccess.ReduceFlashes)
                alpha *= FeedbackAccess.Clamp01(FeedbackAccess.ReducedFlashStrength);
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
                float weight = m_HasWeight ? Mathf.Lerp(m_BaseWeight, 1f, alpha) : alpha;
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

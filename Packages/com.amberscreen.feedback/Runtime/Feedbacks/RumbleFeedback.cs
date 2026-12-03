using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class RumbleFeedback : Feedback
    {
        public AnimationCurve lowCurve;
        public AnimationCurve highCurve;

        float m_Time;
        bool m_Driving;

        protected override void OnPlay(float scale, float effectDuration)
        {
            m_Time = 0f;
            m_Driving = true;
            Write(0f, scale);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            float dt = unscaled ? unscaledDt : scaledDt;
            m_Time += dt;
            float length = Duration <= 0.0001f ? 0.0001f : Duration;
            float u = m_Time / length;
            if (u >= 1f)
                return false;
            Write(u, scale);
            return true;
        }

        protected override void OnStop()
        {
            if (!m_Driving)
                return;
            m_Driving = false;
            FeedbackAccess.ApplyMotors(0f, 0f);
        }

        void Write(float u, float scale)
        {
            float gain = scale * FeedbackAccess.RumbleMultiplier;
            float low = Sample(lowCurve, u) * gain;
            float high = Sample(highCurve, u) * gain;
            if (low < 0f) low = 0f;
            if (high < 0f) high = 0f;
            if (low > 1f) low = 1f;
            if (high > 1f) high = 1f;
            FeedbackAccess.ApplyMotors(low, high);
        }

        static float Sample(AnimationCurve curve, float u)
        {
            if (curve == null || curve.length == 0)
                return 1f;
            return curve.Evaluate(u);
        }
    }
}

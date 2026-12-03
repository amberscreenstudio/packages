using UnityEngine;

namespace AmberScreen.Feedback
{
    [System.Serializable]
    public sealed class TimeScaleRampFeedback : Feedback
    {
        public float targetScale = 0.3f;
        public float easeIn = 0.25f;
        public float hold = 0.5f;
        public float easeOut = 0.25f;
        public AnimationCurve easeInCurve;
        public AnimationCurve easeOutCurve;

        int m_Id;
        float m_Time;
        float m_EaseIn;
        float m_Hold;
        float m_EaseOut;
        float m_Total;
        float m_Aim;

        protected override void OnPlay(float scale, float effectDuration)
        {
            if (m_Id == 0)
                m_Id = FeedbackTime.RentId();
            m_Time = 0f;
            float authored = NonNeg(easeIn) + NonNeg(hold) + NonNeg(easeOut);
            m_Total = effectDuration > 0.0001f ? effectDuration : (authored > 0.0001f ? authored : 0.0001f);
            float mul = authored > 0.0001f ? m_Total / authored : 1f;
            m_EaseIn = NonNeg(easeIn) * mul;
            m_Hold = NonNeg(hold) * mul;
            m_EaseOut = NonNeg(easeOut) * mul;
            m_Aim = 1f + (targetScale - 1f) * scale;
            if (m_Aim < 0f)
                m_Aim = 0f;
            Push(0f);
        }

        protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
        {
            m_Time += unscaledDt;
            if (m_Time >= m_Total)
            {
                Clear();
                return false;
            }

            Push(m_Time);
            return true;
        }

        protected override void OnStop() => Clear();

        void Push(float t)
        {
            float factor;
            if (t <= m_EaseIn)
            {
                float u = m_EaseIn <= 0.0001f ? 1f : t / m_EaseIn;
                factor = Mathf.Lerp(1f, m_Aim, Sample(easeInCurve, u));
            }
            else if (t <= m_EaseIn + m_Hold)
            {
                factor = m_Aim;
            }
            else
            {
                float u = m_EaseOut <= 0.0001f ? 1f : (t - m_EaseIn - m_Hold) / m_EaseOut;
                factor = Mathf.Lerp(m_Aim, 1f, Sample(easeOutCurve, u));
            }

            FeedbackTime.Clock.SetFactor(m_Id, factor);
            FeedbackTime.Clock.Apply();
        }

        void Clear()
        {
            if (m_Id == 0)
                return;
            FeedbackTime.Clock.ClearFactor(m_Id);
            FeedbackTime.Clock.Apply();
        }

        static float Sample(AnimationCurve curve, float u)
        {
            if (curve == null || curve.length == 0)
                return Mathf.Clamp01(u);
            return curve.Evaluate(u);
        }

        static float NonNeg(float value) => value < 0f ? 0f : value;
    }
}
